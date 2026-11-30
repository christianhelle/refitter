using System.Runtime.InteropServices;
using AwesomeAssertions;
using Refitter.Core;

namespace Refitter.Tests.OpenApi;

/// <summary>
/// Regression coverage for GHSA-h355-g483-xc92: a referenced file that is swapped for a link to a file outside
/// the input directory after it was checked, but before it was opened, must not be read.
/// </summary>
[TestClass]
public class ConfinedFileTests
{
    private const string InTreeMarker = "InTreeControlCanary";
    private const string OutsideMarker = "OutOfTreeRaceDisclosureCanary";

    [TestMethod]
    public void OpenRead_Reads_Regular_File_Inside_Root()
    {
        var (root, _) = CreateDirectories();
        var file = Path.Combine(root, "schemas", "payload.json");
        Directory.CreateDirectory(Path.GetDirectoryName(file)!);
        File.WriteAllText(file, InTreeMarker);

        using var reader = new StreamReader(ConfinedFile.OpenRead(file, root));

        reader.ReadToEnd().Should().Be(InTreeMarker);
    }

    [TestMethod]
    public void OpenRead_Rejects_File_Link_To_Outside_Root()
    {
        var (root, outside) = CreateDirectories();
        var target = Path.Combine(outside, "secret.json");
        File.WriteAllText(target, OutsideMarker);
        var link = Path.Combine(root, "payload.json");
        CreateLink(() => File.CreateSymbolicLink(link, target));

        var act = () => ConfinedFile.OpenRead(link, root);

        act.Should().Throw<ReferenceResolutionException>().WithMessage("*outside the input document's directory*");
    }

    [TestMethod]
    public void OpenRead_Rejects_File_Through_Directory_Link_To_Outside_Root()
    {
        var (root, outside) = CreateDirectories();
        File.WriteAllText(Path.Combine(outside, "payload.json"), OutsideMarker);
        var linkedDirectory = Path.Combine(root, "schemas");
        CreateLink(() => Directory.CreateSymbolicLink(linkedDirectory, outside));

        var act = () => ConfinedFile.OpenRead(Path.Combine(linkedDirectory, "payload.json"), root);

        act.Should().Throw<ReferenceResolutionException>().WithMessage("*outside the input document's directory*");
    }

    [TestMethod]
    public void OpenRead_Allows_Root_Reached_Through_A_Link()
    {
        // The input location is the user's own choice, so links above the root are followed
        var (root, outside) = CreateDirectories();
        var file = Path.Combine(root, "payload.json");
        File.WriteAllText(file, InTreeMarker);
        var linkedRoot = Path.Combine(outside, "linked-root");
        CreateLink(() => Directory.CreateSymbolicLink(linkedRoot, root));

        using var reader = new StreamReader(ConfinedFile.OpenRead(Path.Combine(linkedRoot, "payload.json"), linkedRoot));

        reader.ReadToEnd().Should().Be(InTreeMarker);
    }

    [TestMethod]
    [Timeout(120_000, CooperativeCancellation = true)]
    public async Task Concurrent_Link_Exchange_Does_Not_Disclose_Outside_Schema()
    {
        if (!RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
            Assert.Inconclusive("The race is driven with renameat2(RENAME_EXCHANGE), which is Linux only.");

        var (root, outside) = CreateDirectories();
        var rootSpec = Path.Combine(root, "openapi.json");
        var child = Path.Combine(root, "schemas", "v3", "payload.json");
        var swap = Path.Combine(root, "schemas", "v3", "swap.json");
        var outsideSchema = Path.Combine(outside, "payload.json");
        Directory.CreateDirectory(Path.GetDirectoryName(child)!);
        await File.WriteAllTextAsync(rootSpec, RaceSpec);
        await File.WriteAllTextAsync(child, Schema(InTreeMarker));
        await File.WriteAllTextAsync(outsideSchema, Schema(OutsideMarker));
        File.CreateSymbolicLink(swap, outsideSchema);

        var stable = await GenerateAsync(rootSpec);
        stable.Should().Contain(InTreeMarker, "the stable in-tree control must generate");

        var stop = 0;
        var swaps = 0;
        var writer = Task.Run(() =>
        {
            while (Volatile.Read(ref stop) == 0)
            {
                if (Native.RenameAt2(Native.AtCurrentDirectory, child, Native.AtCurrentDirectory, swap, Native.RenameExchange) != 0)
                    return Marshal.GetLastPInvokeError();
                Interlocked.Increment(ref swaps);
            }

            return 0;
        });

        var disclosed = false;
        try
        {
            for (var attempt = 0; attempt < 300 && !disclosed; attempt++)
            {
                try
                {
                    disclosed = (await GenerateAsync(rootSpec)).Contains(OutsideMarker, StringComparison.Ordinal);
                }
                catch (Exception)
                {
                    // Rejections and reads of a half-swapped state are expected while the writer runs
                }
            }
        }
        finally
        {
            Interlocked.Exchange(ref stop, 1);
        }

        (await writer).Should().Be(0, "the exchange writer must keep running");
        swaps.Should().BePositive();
        disclosed.Should().BeFalse("a file swapped for an outside link after the check must not be read");
    }

    private const string RaceSpec =
        """
        {
          "openapi": "3.0.3",
          "info": { "title": "Race probe", "version": "1.0" },
          "paths": {
            "/race": {
              "get": {
                "operationId": "GetRace",
                "responses": {
                  "200": {
                    "description": "ok",
                    "content": {
                      "application/json": {
                        "schema": { "$ref": "schemas/v3/payload.json#/components/schemas/Payload" }
                      }
                    }
                  }
                }
              }
            }
          }
        }
        """;

    private static string Schema(string marker) =>
        $$"""
        {
          "openapi": "3.0.3",
          "info": { "title": "Referenced payload", "version": "1.0" },
          "paths": {},
          "components": {
            "schemas": {
              "Payload": {
                "type": "object",
                "properties": { "{{marker}}": { "type": "string" } }
              }
            }
          }
        }
        """;

    private static async Task<string> GenerateAsync(string rootSpec)
    {
        var generator = await RefitGenerator.CreateAsync(new RefitGeneratorSettings
        {
            OpenApiPath = rootSpec,
            Namespace = "RaceProbe",
            AllowRemoteReferences = false,
        });
        return generator.Generate();
    }

    private static (string Root, string Outside) CreateDirectories()
    {
        var baseDirectory = Path.Combine(Path.GetTempPath(), "refitter-confined-" + Guid.NewGuid().ToString("N"));
        var root = Path.Combine(baseDirectory, "root");
        var outside = Path.Combine(baseDirectory, "outside");
        Directory.CreateDirectory(root);
        Directory.CreateDirectory(outside);
        return (root, outside);
    }

    private static void CreateLink(Action create)
    {
        try
        {
            create();
        }
        catch (Exception ex) when (ex is UnauthorizedAccessException or IOException)
        {
            Assert.Inconclusive("Symbolic links cannot be created here: " + ex.Message);
        }
    }

    private static class Native
    {
        internal const int AtCurrentDirectory = -100;
        internal const uint RenameExchange = 2;

        [DllImport("libc", EntryPoint = "renameat2", SetLastError = true)]
        internal static extern int RenameAt2(int oldDirectory, string oldPath, int newDirectory, string newPath, uint flags);
    }
}
