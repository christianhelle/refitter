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

        if (string.Equals(root, current, comparison) || IsUnder(root, current))
        {
            CheckBelowWorkingDirectory(current, root, comparison);
            return;
        }

        var physicalRoot = ResolvePhysicalDirectory(root);
        var physicalCurrent = ResolvePhysicalDirectory(current);
        if (string.Equals(physicalRoot, physicalCurrent, comparison) ||
            IsUnder(physicalRoot, physicalCurrent))
        {
            CheckAliasedDescendant(current, physicalRoot, comparison);
            return;
        }

        CheckAllAncestors(current, comparison);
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
        string directory,
        string physicalRoot,
        StringComparison comparison)
    {
        var rawRoot = Path.GetPathRoot(directory) ?? string.Empty;
        var physical = rawRoot;
        var raw = rawRoot;
        var entered = string.Equals(physical, physicalRoot, comparison) ||
                      IsUnder(physicalRoot, physical);
        var pending = new Queue<string>(
            directory.Substring(rawRoot.Length)
                .Split([Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar], StringSplitOptions.RemoveEmptyEntries));
        var hops = 0;
        while (pending.Count > 0)
        {
            var segment = pending.Dequeue();
            if (segment == ".")
                continue;

            if (segment == "..")
            {
                physical = Path.GetDirectoryName(Path.TrimEndingDirectorySeparator(physical)) ?? physical;
                raw = Path.GetDirectoryName(Path.TrimEndingDirectorySeparator(raw)) ?? raw;
                entered = entered || string.Equals(physical, physicalRoot, comparison) ||
                          IsUnder(physicalRoot, physical);
                continue;
            }

            var nextRaw = Path.Combine(raw, segment);
            var linkTarget = GetLinkTarget(nextRaw);
            if (linkTarget != null)
            {
                var targetPhysical = ResolvePhysicalFrom(physical, linkTarget, ref hops);
                var boundaryAlias = !entered &&
                                    (string.Equals(targetPhysical, physicalRoot, comparison) ||
                                     IsUnder(targetPhysical, physicalRoot));
                if (!boundaryAlias && !IsTrustedSystemAlias(nextRaw))
                    ThrowIfLinkedDirectory(nextRaw);

                physical = targetPhysical;
            }
            else
            {
                physical = Path.Combine(physical, segment);
            }

            raw = nextRaw;
            entered = entered || string.Equals(physical, physicalRoot, comparison) ||
                      IsUnder(physicalRoot, physical);
        }
    }

    private static string ResolvePhysicalDirectory(string path)
    {
        var fullPath = Path.GetFullPath(path);
        var root = Path.GetPathRoot(fullPath) ?? string.Empty;
        var hops = 0;
        return ResolvePhysicalFrom(root, fullPath.Substring(root.Length), ref hops);
    }

    private static string ResolvePhysicalFrom(string baseDirectory, string relativePath, ref int hops)
    {
        string current;
        string remaining;
        if (Path.IsPathRooted(relativePath))
        {
            current = Path.GetPathRoot(relativePath) ?? string.Empty;
            remaining = relativePath.Substring(current.Length);
        }
        else
        {
            current = baseDirectory;
            remaining = relativePath;
        }

        var pending = new Queue<string>(
            remaining.Split([Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar], StringSplitOptions.RemoveEmptyEntries));
        while (pending.Count > 0)
        {
            var segment = pending.Dequeue();
            if (segment == ".")
                continue;

            if (segment == "..")
            {
                current = Path.GetDirectoryName(Path.TrimEndingDirectorySeparator(current)) ?? current;
                continue;
            }

            var next = Path.Combine(current, segment);
            var linkTarget = GetLinkTarget(next);
            if (linkTarget != null)
            {
                if (++hops > 40)
                    throw new InvalidOperationException($"Refusing to resolve '{next}': too many symbolic links.");

                current = ResolvePhysicalFrom(current, linkTarget, ref hops);
                continue;
            }

            current = next;
        }

        return current;
    }

    private static string? GetLinkTarget(string path)
    {
        var directory = new DirectoryInfo(path);
        if (directory.LinkTarget != null)
            return directory.LinkTarget;

        var file = new FileInfo(path);
        return file.LinkTarget;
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
