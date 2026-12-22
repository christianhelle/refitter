using Refitter.Core;
using System.Diagnostics.CodeAnalysis;

namespace Refitter;

/// <summary>
/// Writes planned files to disk and reports progress via <see cref="IGenerationReporter"/>.
/// </summary>
public class CliFileWriter : IFileWriter
{
    private readonly IGenerationReporter _reporter;

    /// <summary>
    /// Initializes a new instance of the <see cref="CliFileWriter"/> class.
    /// </summary>
    /// <param name="reporter">The generation reporter for progress reporting.</param>
    public CliFileWriter(IGenerationReporter reporter)
    {
        _reporter = reporter ?? throw new ArgumentNullException(nameof(reporter));
    }

    /// <inheritdoc />
    public async Task WriteAsync(PlannedFile file, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        await WriteSafelyAsync(file.Path, file.Content, cancellationToken);

        _reporter.ReportFileWritten(file.Path);
    }

    /// <summary>
    /// Writes a file without following symbolic links at the file path or in its directory chain.
    /// Shared by generated code and the <c>.refitter</c> settings file. See GHSA-7q2f-m7jf-3gp6.
    /// </summary>
    internal static async Task WriteSafelyAsync(string path, string content, CancellationToken cancellationToken)
    {
        var dir = Path.GetDirectoryName(Path.GetFullPath(path));
        EnsureNoLinkedDirectories(dir);

        if (!string.IsNullOrWhiteSpace(dir) && !Directory.Exists(dir))
            Directory.CreateDirectory(dir);

        // Never write through a symbolic link: a pre-existing link at the output path (for example one
        // that ships in a cloned repository) would redirect the write to an arbitrary file.
        // See GHSA-7q2f-m7jf-3gp6.
        var target = new FileInfo(path);
        if (target.LinkTarget != null)
            throw new InvalidOperationException($"Refusing to write '{path}': it is a symbolic link.");

        // Write to a temporary file and rename it over the target, so that a link created after the
        // check above is replaced instead of followed. The temporary name is short and fixed-length so
        // it cannot exceed filesystem filename limits when the output filename is long.
        var tempPath = Path.Combine(
            string.IsNullOrWhiteSpace(dir) ? Directory.GetCurrentDirectory() : dir,
            "." + Guid.NewGuid().ToString("N") + ".tmp");
        try
        {
            await File.WriteAllTextAsync(tempPath, content, cancellationToken);
            File.Move(tempPath, path, overwrite: true);
        }
        finally
        {
            if (File.Exists(tempPath))
                File.Delete(tempPath);
        }
    }

    /// <summary>
    /// Refuses to proceed when an existing directory in the chain below the output root is a symbolic link.
    /// The output root is the current working directory, and components above it are deliberately not
    /// checked because users may work inside a linked home or checkout. For a target outside the working
    /// directory every existing ancestor is checked, since a directory link from an imported bundle can
    /// redirect an explicit absolute output path to a file outside the selected output tree. See
    /// GHSA-c3mf-ff5h-wx5f.
    /// </summary>
    private static void EnsureNoLinkedDirectories(string? directory)
    {
        if (string.IsNullOrWhiteSpace(directory))
            return;

        var root = Path.TrimEndingDirectorySeparator(Path.GetFullPath(Directory.GetCurrentDirectory()));
        var current = Path.TrimEndingDirectorySeparator(directory);
        var comparison = OperatingSystem.IsWindows() ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;

        var physicalRoot = ResolvePhysicalDirectory(root);
        var physicalCurrent = ResolvePhysicalDirectory(current);
        if (string.Equals(physicalRoot, physicalCurrent, comparison) ||
            IsUnder(physicalRoot, physicalCurrent))
        {
            CheckAliasedDescendant(current, physicalRoot, physicalCurrent);
            return;
        }

        if (!string.Equals(root, current, comparison) && !IsUnder(root, current))
        {
            CheckAllAncestors(current, comparison);
            return;
        }

        CheckBelowWorkingDirectory(current, root, comparison);
    }

    private static void CheckAllAncestors(string current, StringComparison comparison)
    {
        while (!string.IsNullOrEmpty(current))
        {
            if (!IsTrustedSystemAlias(current))
                ThrowIfLinkedDirectory(current);
            var parent = Path.GetDirectoryName(current);
            if (string.IsNullOrEmpty(parent) || string.Equals(parent, current, comparison))
                break;

            current = parent;
        }
    }

    private static void CheckBelowWorkingDirectory(string current, string root, StringComparison comparison)
    {
        while (!string.Equals(current, root, comparison))
        {
            ThrowIfLinkedDirectory(current);
            var parent = Path.GetDirectoryName(current);
            if (string.IsNullOrEmpty(parent))
                break;

            current = parent;
        }
    }

    private static void CheckAliasedDescendant(
        string current,
        string physicalRoot,
        string physicalCurrent)
    {
        var relative = physicalCurrent.Substring(physicalRoot.Length)
            .Trim(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
        var levels = relative.Length == 0
            ? 0
            : relative.Split([Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar], StringSplitOptions.RemoveEmptyEntries).Length;
        for (var i = 0; i < levels && !string.IsNullOrEmpty(current); i++)
        {
            ThrowIfLinkedDirectory(current);
            var parent = Path.GetDirectoryName(current);
            if (string.IsNullOrEmpty(parent))
                break;
            current = parent;
        }
    }

    private static string ResolvePhysicalDirectory(string path)
    {
        var fullPath = Path.GetFullPath(path);
        var root = Path.GetPathRoot(fullPath) ?? string.Empty;
        var current = root;
        var segments = fullPath.Substring(root.Length)
            .Split([Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar], StringSplitOptions.RemoveEmptyEntries);
        foreach (var segment in segments)
        {
            var next = Path.Combine(current, segment);
            if (Directory.Exists(next))
            {
                var info = new DirectoryInfo(next);
                if (info.LinkTarget != null && info.ResolveLinkTarget(true) is { } target)
                {
                    current = Path.TrimEndingDirectorySeparator(target.FullName);
                    continue;
                }
            }

            current = next;
        }

        return current;
    }

    [SuppressMessage("Major Code Smell", "S5443:Use a directory that is not publicly writable", Justification = "Only compares known OS alias paths; it does not use a temporary directory.")]
    private static bool IsTrustedSystemAlias(string path)
    {
        if (OperatingSystem.IsWindows())
            return false;

        var normalized = Path.TrimEndingDirectorySeparator(Path.GetFullPath(path));
        return normalized is "/tmp" or "/var" or "/etc";
    }

    /// <summary>
    /// Returns true when <paramref name="path"/> is a strict descendant of <paramref name="root"/>.
    /// </summary>
    internal static bool IsUnder(string root, string path)
    {
        var comparison = OperatingSystem.IsWindows() ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;
        // A filesystem root ("/" or "C:\") keeps its separator when trimmed, so append one only if missing.
        var trimmed = Path.TrimEndingDirectorySeparator(root);
        var prefix = trimmed.Length > 0 && Path.EndsInDirectorySeparator(trimmed)
            ? trimmed
            : trimmed + Path.DirectorySeparatorChar;
        return path.StartsWith(prefix, comparison);
    }

    private static void ThrowIfLinkedDirectory(string directory)
    {
        var info = new DirectoryInfo(directory);
        if (info.Exists && info.LinkTarget != null)
            throw new InvalidOperationException(
                $"Refusing to write below '{directory}': it is a symbolic link to a directory.");
    }
}
