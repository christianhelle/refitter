using System.Diagnostics.CodeAnalysis;
using System.Runtime.InteropServices;
using System.Text;
using Microsoft.Win32.SafeHandles;

namespace Refitter.Core;

/// <summary>
/// Opens a file that must lie inside a directory and confirms, from the open handle, that it does. Checking a
/// path for links and then opening it by name leaves a window in which the file can be replaced by a link to a
/// file outside the directory, so the check is repeated on what was actually opened.
/// </summary>
internal static class ConfinedFile
{
    /// <summary>
    /// Opens <paramref name="path"/> for reading and verifies that the opened file lies inside
    /// <paramref name="rootDirectory"/>, after every link on the way to either has been resolved. On platforms
    /// where the path of an open file cannot be determined (other than Windows, Linux and macOS) the file is
    /// opened without this verification.
    /// </summary>
    /// <exception cref="ReferenceResolutionException">The opened file is outside the directory, or its location
    /// could not be determined.</exception>
    public static FileStream OpenRead(string path, string rootDirectory, string? rootIdentity = null)
    {
        var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
        try
        {
            OpenedPath.Verify(path, stream.SafeFileHandle, rootIdentity ?? CaptureRoot(rootDirectory));
            return stream;
        }
        catch
        {
            stream.Dispose();
            throw;
        }
    }

    /// <summary>
    /// Captures the real path of an input directory so every later check compares against the directory that
    /// was chosen when reading began. Resolving the root path again at check time would compare against
    /// whichever directory occupies that name then, so a directory swapped for a link to another location
    /// between the root read and a reference read would be accepted. See GHSA-jrxp-hj8v-5m39.
    /// </summary>
    public static string? CaptureRoot(string rootDirectory) => OpenedPath.OfDirectory(rootDirectory);

    /// <summary>
    /// Throws unless <paramref name="opened"/>, the real path of the opened file, lies inside
    /// <paramref name="root"/>, the real path of the input directory. A null path means it could not be determined.
    /// </summary>
    internal static void Check(string path, string? opened, string? root)
    {
        if (opened == null || root == null)
        {
            throw new ReferenceResolutionException(
                $"Could not confirm that the file \"{path}\" opened for '$ref' resolution is inside the input " +
                "document's directory tree.");
        }

        if (!IsInside(root, opened))
        {
            throw new ReferenceResolutionException(
                $"The file \"{path}\" resolved to a location outside the input document's directory tree when " +
                "it was opened, for example because it was replaced by a symbolic link after it was checked. " +
                "Refitter does not follow links in referenced files.");
        }
    }

    // Both paths come from the same operating system call, which spells every name the way it is stored, so
    // they are compared exactly. Folding case would accept a sibling such as "ROOT" next to "root" in a
    // case-sensitive directory
    internal static bool IsInside(string root, string path)
    {
        var trimmed = root.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
        return path.Equals(trimmed, StringComparison.Ordinal) ||
               path.StartsWith(trimmed + Path.DirectorySeparatorChar, StringComparison.Ordinal);
    }

    /// <summary>
    /// Finds the canonical path of open files and directories through the operating system. Each platform's calls
    /// only run on that platform, so they are covered by the reference confinement workflow on macOS and Windows
    /// rather than by the Linux coverage run.
    /// </summary>
    [ExcludeFromCodeCoverage]
    internal static class OpenedPath
    {
        private const int BufferSize = 4096;

        // Invalid bytes are rejected rather than replaced, since replacing them could make two different names
        // decode to the same text. Paths whose names are not valid UTF-8 therefore cannot be confirmed
        private static readonly Encoding StrictUtf8 = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false, throwOnInvalidBytes: true);

        private static readonly bool IsWindows = RuntimeInformation.IsOSPlatform(OSPlatform.Windows);
        private static readonly bool IsLinux = RuntimeInformation.IsOSPlatform(OSPlatform.Linux);
        private static readonly bool IsMacOS = RuntimeInformation.IsOSPlatform(OSPlatform.OSX);

        public static bool IsSupported => IsWindows || IsLinux || IsMacOS;

        public static void Verify(string path, SafeFileHandle handle, string? resolvedRoot)
        {
            if (IsSupported)
                Check(path, OfFile(handle), resolvedRoot);
        }

        public static string? OfFile(SafeFileHandle handle)
        {
            try
            {
                if (IsWindows)
                    return Windows.FinalPath(handle);

                return IsLinux ? Linux.PathOf(handle) : MacOS.PathOf(handle);
            }
            catch (Exception ex) when (IsUnavailable(ex))
            {
                return null;
            }
        }

        public static string? OfDirectory(string path)
        {
            try
            {
                // macOS reads the root through the same call as the file, so both paths spell names the same way
                if (IsMacOS)
                    return MacOS.PathOfDirectory(path);

                if (IsLinux)
                    return Unix.RealPath(path);

                using var handle = Windows.OpenDirectory(path);
                return handle.IsInvalid ? null : Windows.FinalPath(handle);
            }
            catch (Exception ex) when (IsUnavailable(ex))
            {
                return null;
            }
        }

        private static bool IsUnavailable(Exception ex) =>
            ex is DllNotFoundException or EntryPointNotFoundException or DecoderFallbackException;

        private static string Decode(byte[] buffer, int length) => StrictUtf8.GetString(buffer, 0, length);

        private static int Terminator(byte[] buffer)
        {
            var length = Array.IndexOf(buffer, (byte)0);
            return length < 0 ? buffer.Length : length;
        }

        [ExcludeFromCodeCoverage]
        private static class Unix
        {
            [DllImport("libc", EntryPoint = "readlink", SetLastError = true)]
            private static extern IntPtr NativeReadLink(string path, byte[] buffer, IntPtr size);

            [DllImport("libc", EntryPoint = "realpath", SetLastError = true)]
            private static extern IntPtr NativeRealPath(string path, byte[] resolved);

            public static string? ReadLink(string path)
            {
                var buffer = new byte[BufferSize];
                var length = NativeReadLink(path, buffer, (IntPtr)buffer.Length).ToInt64();
                return length <= 0 || length >= buffer.Length ? null : Decode(buffer, (int)length);
            }

            public static string? RealPath(string path)
            {
                var buffer = new byte[BufferSize];
                return NativeRealPath(path, buffer) == IntPtr.Zero ? null : Decode(buffer, Terminator(buffer));
            }
        }

        [ExcludeFromCodeCoverage]
        private static class Linux
        {
            private const int DuplicateCloseOnExec = 1030; // F_DUPFD_CLOEXEC

            [DllImport("libc", EntryPoint = "fcntl", SetLastError = true)]
            private static extern int Fcntl(SafeFileHandle fd, int command, int argument);

            [DllImport("libc", EntryPoint = "close", SetLastError = true)]
            private static extern int Close(int fd);

            // The descriptor number is only available by duplicating the handle; the duplicate refers to the
            // same open file and is closed again straight away
            public static string? PathOf(SafeFileHandle handle)
            {
                var duplicate = Fcntl(handle, DuplicateCloseOnExec, 0);
                if (duplicate < 0)
                    return null;

                try
                {
                    return Unix.ReadLink("/proc/self/fd/" + duplicate);
                }
                finally
                {
                    Close(duplicate);
                }
            }
        }

        [ExcludeFromCodeCoverage]
        private static class MacOS
        {
            private const int GetPath = 50; // F_GETPATH
            private const int MaxPathLength = 1024; // MAXPATHLEN
            private const int SearchCloseOnExec = 0x41100000; // O_SEARCH | O_CLOEXEC
            private const int ReadOnlyCloseOnExec = 0x1000000; // O_RDONLY | O_CLOEXEC

            // open is variadic, but its mode argument is only read when a file is created
            [DllImport("libc", EntryPoint = "open", SetLastError = true)]
            private static extern int Open(string path, int flags);

            [DllImport("libc", EntryPoint = "fcntl", SetLastError = true)]
            private static extern int Fcntl(SafeFileHandle fd, int command, byte[] buffer);

            // fcntl is variadic. On Apple arm64 variadic arguments are passed on the stack, so the eight argument
            // registers are filled first to place the buffer where fcntl reads it
            [DllImport("libc", EntryPoint = "fcntl", SetLastError = true)]
            private static extern int FcntlArm64(
                SafeFileHandle fd,
                int command,
                IntPtr unused2,
                IntPtr unused3,
                IntPtr unused4,
                IntPtr unused5,
                IntPtr unused6,
                IntPtr unused7,
                byte[] buffer);

            public static string? PathOf(SafeFileHandle fd)
            {
                var buffer = new byte[MaxPathLength];
                var result = RuntimeInformation.ProcessArchitecture == Architecture.Arm64
                    ? FcntlArm64(fd, GetPath, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero, buffer)
                    : Fcntl(fd, GetPath, buffer);
                return result == -1 ? null : Decode(buffer, Terminator(buffer));
            }

            // A search-only handle needs no permission to list the directory, only to look up names in it, as
            // reading a file by its path does. Versions of macOS without O_SEARCH reject it, so the directory is
            // then opened for reading instead
            public static string? PathOfDirectory(string path)
            {
                var fd = Open(path, SearchCloseOnExec);
                if (fd < 0)
                    fd = Open(path, ReadOnlyCloseOnExec);
                if (fd < 0)
                    return null;

                using var handle = new SafeFileHandle((IntPtr)fd, ownsHandle: true);
                return PathOf(handle);
            }
        }

        [ExcludeFromCodeCoverage]
        private static class Windows
        {
            private const uint ReadAttributes = 0x80; // FILE_READ_ATTRIBUTES
            private const uint ShareAll = 0x7; // FILE_SHARE_READ | FILE_SHARE_WRITE | FILE_SHARE_DELETE
            private const uint OpenExisting = 3;
            private const uint BackupSemantics = 0x02000000; // FILE_FLAG_BACKUP_SEMANTICS, required for directories
            private const string ExtendedPrefix = @"\\?\";
            private const string ExtendedUncPrefix = @"\\?\UNC\";

            [DllImport("kernel32.dll", EntryPoint = "CreateFileW", CharSet = CharSet.Unicode, SetLastError = true)]
            private static extern SafeFileHandle CreateFile(
                string fileName,
                uint desiredAccess,
                uint shareMode,
                IntPtr securityAttributes,
                uint creationDisposition,
                uint flagsAndAttributes,
                IntPtr templateFile);

            [DllImport("kernel32.dll", EntryPoint = "GetFinalPathNameByHandleW", CharSet = CharSet.Unicode, SetLastError = true)]
            private static extern uint GetFinalPathNameByHandle(SafeFileHandle file, char[] path, uint length, uint flags);

            public static SafeFileHandle OpenDirectory(string path) =>
                CreateFile(path, ReadAttributes, ShareAll, IntPtr.Zero, OpenExisting, BackupSemantics, IntPtr.Zero);

            public static string? FinalPath(SafeFileHandle handle)
            {
                var buffer = new char[BufferSize];
                var length = GetFinalPathNameByHandle(handle, buffer, (uint)buffer.Length, 0);

                // When the buffer is too small the required size is returned, so retry once with that size
                if (length >= buffer.Length)
                {
                    buffer = new char[length];
                    length = GetFinalPathNameByHandle(handle, buffer, (uint)buffer.Length, 0);
                }

                if (length == 0 || length >= buffer.Length)
                    return null;

                var path = new string(buffer, 0, (int)length);
                if (path.StartsWith(ExtendedUncPrefix, StringComparison.Ordinal))
                    return @"\\" + path.Substring(ExtendedUncPrefix.Length);

                return path.StartsWith(ExtendedPrefix, StringComparison.Ordinal)
                    ? path.Substring(ExtendedPrefix.Length)
                    : path;
            }
        }
    }
}
