using System.Runtime.InteropServices;
using System.Text;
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
    private readonly List<string> directories = [];

    [TestCleanup]
    public void Cleanup()
    {
        foreach (var directory in directories.Where(Directory.Exists))
            Directory.Delete(directory, recursive: true);
    }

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
    public void OpenRead_Rejects_File_When_Root_Was_Replaced_After_Its_Identity_Was_Captured()
    {
        var (root, outside) = CreateDirectories();
        File.WriteAllText(Path.Combine(root, "payload.json"), InTreeMarker);
        File.WriteAllText(Path.Combine(outside, "payload.json"), OutsideMarker);

        var identity = ConfinedFile.CaptureRoot(root);
        identity.Should().NotBeNull();

        // The bundle directory is exchanged for a link to another location after reading began
        Directory.Delete(root, recursive: true);
        CreateLink(() => Directory.CreateSymbolicLink(root, outside));

        var act = () => ConfinedFile.OpenRead(Path.Combine(root, "payload.json"), root, identity);

        act.Should().Throw<ReferenceResolutionException>().WithMessage("*outside the input document's directory*");
    }

    [TestMethod]
    public void OpenRead_Accepts_File_Under_Captured_Identity_Reached_Through_A_Link()
    {
        // A root that is itself reached through a link is the user's own choice, and its captured identity is
        // the real directory, so ordinary reads keep working
        var (root, outside) = CreateDirectories();
        var file = Path.Combine(root, "payload.json");
        File.WriteAllText(file, InTreeMarker);
        var linkedRoot = Path.Combine(outside, "linked-root");
        CreateLink(() => Directory.CreateSymbolicLink(linkedRoot, root));

        var identity = ConfinedFile.CaptureRoot(linkedRoot);

        using var reader = new StreamReader(ConfinedFile.OpenRead(Path.Combine(linkedRoot, "payload.json"), linkedRoot, identity));

        reader.ReadToEnd().Should().Be(InTreeMarker);
    }

    [TestMethod]
    public void OpenRead_Rejects_Root_Whose_Name_Is_Not_Valid_Utf8()
    {
        if (!RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
            Assert.Inconclusive("Only Linux file systems accept names that are not valid UTF-8.");

        // A name with an invalid byte must not decode to the same text as a different name, so the root is
        // reached through a link to a directory named "root" followed by byte 0xFF
        var (_, outside) = CreateDirectories();
        var invalid = Encoding.UTF8.GetBytes(Path.Combine(outside, "root")).Append((byte)0xFF).Append((byte)0).ToArray();
        Native.MakeDirectory(invalid, Convert.ToUInt32("755", 8)).Should().Be(0);
        var linkedRoot = Path.Combine(outside, "linked-root");
        Native.SymbolicLink(invalid, Encoding.UTF8.GetBytes(linkedRoot + "\0")).Should().Be(0);
        var file = Path.Combine(linkedRoot, "payload.json");
        File.WriteAllText(file, InTreeMarker);
        try
        {
            var act = () => ConfinedFile.OpenRead(file, linkedRoot);

            act.Should().Throw<ReferenceResolutionException>().WithMessage("Could not confirm*");
        }
        finally
        {
            // .NET cannot spell the invalid name to delete it, so it is emptied and removed here
            File.Delete(file);
            Native.RemoveDirectory(invalid);
        }
    }

    [TestMethod]
    [DataRow(null, "/root")]
    [DataRow("/root/payload.json", null)]
    public void Check_Rejects_Path_That_Could_Not_Be_Determined(string? opened, string? root)
    {
        var act = () => ConfinedFile.Check("payload.json", opened, root);

        act.Should().Throw<ReferenceResolutionException>().WithMessage("Could not confirm*");
    }

    [TestMethod]
    public void Check_Accepts_Path_Inside_Root()
    {
        var root = Path.Combine(Path.GetTempPath(), "root");

        var act = () => ConfinedFile.Check("payload.json", Path.Combine(root, "payload.json"), root);

        act.Should().NotThrow();
    }

    [TestMethod]
    public void IsInside_Compares_Names_Exactly()
    {
        var root = Path.Combine(Path.GetTempPath(), "work", "root");
        var sibling = Path.Combine(Path.GetTempPath(), "work", "ROOT", "secret.json");

        ConfinedFile.IsInside(root, Path.Combine(root, "schemas", "payload.json")).Should().BeTrue();
        ConfinedFile.IsInside(root + Path.DirectorySeparatorChar, root).Should().BeTrue();
        ConfinedFile.IsInside(root, sibling).Should().BeFalse();
        ConfinedFile.IsInside(root, root + "-other" + Path.DirectorySeparatorChar + "payload.json").Should().BeFalse();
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
        var writerError = 0;
        var writer = new Thread(() =>
        {
            while (Volatile.Read(ref stop) == 0)
            {
                if (Native.RenameAt2(Native.AtCurrentDirectory, child, Native.AtCurrentDirectory, swap, Native.RenameExchange) != 0)
                {
                    Volatile.Write(ref writerError, Marshal.GetLastPInvokeError());
                    return;
                }

                Interlocked.Increment(ref swaps);
            }
        })
        { IsBackground = true };

        var disclosed = false;
        var generated = 0;
        var rejected = 0;
        writer.Start();
        try
        {
            // The writer runs on its own thread, so the race is exercised even when the thread pool is busy
            SpinWait.SpinUntil(() => Volatile.Read(ref swaps) > 0 || Volatile.Read(ref writerError) != 0, TimeSpan.FromSeconds(10));
            if (Volatile.Read(ref writerError) is Native.InvalidArgument or Native.NotImplemented)
                Assert.Inconclusive("renameat2(RENAME_EXCHANGE) is not supported by this file system or C library.");

            var deadline = DateTime.UtcNow.AddSeconds(5);
            while (!disclosed && Volatile.Read(ref writerError) == 0 &&
                   (DateTime.UtcNow < deadline || generated == 0 || rejected == 0))
            {
                try
                {
                    disclosed = (await GenerateAsync(rootSpec)).Contains(OutsideMarker, StringComparison.Ordinal);
                    generated++;
                }
                catch (Exception ex) when (ex is ReferenceResolutionException or InvalidOperationException)
                {
                    // Rejections and reads of a half-swapped state are expected while the writer runs
                    rejected++;
                }

                if (DateTime.UtcNow > deadline.AddSeconds(55))
                    break;
            }
        }
        finally
        {
            Interlocked.Exchange(ref stop, 1);
            writer.Join();
        }

        writerError.Should().Be(0, "the exchange writer must keep running");
        swaps.Should().BePositive();
        generated.Should().BePositive("the race must include reads of the in-tree file");
        rejected.Should().BePositive("the race must include reads of the swapped link");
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

    private (string Root, string Outside) CreateDirectories()
    {
        var baseDirectory = Path.Combine(Path.GetTempPath(), "refitter-confined-" + Guid.NewGuid().ToString("N"));
        directories.Add(baseDirectory);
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
        internal const int InvalidArgument = 22; // EINVAL
        internal const int NotImplemented = 38; // ENOSYS

        [DllImport("libc", EntryPoint = "mkdir", SetLastError = true)]
        internal static extern int MakeDirectory(byte[] path, uint mode);

        [DllImport("libc", EntryPoint = "rmdir", SetLastError = true)]
        internal static extern int RemoveDirectory(byte[] path);

        [DllImport("libc", EntryPoint = "symlink", SetLastError = true)]
        internal static extern int SymbolicLink(byte[] target, byte[] linkPath);

        [DllImport("libc", EntryPoint = "renameat2", SetLastError = true)]
        internal static extern int RenameAt2(int oldDirectory, string oldPath, int newDirectory, string newPath, uint flags);
    }
}
