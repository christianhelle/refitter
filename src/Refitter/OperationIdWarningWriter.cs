using Refitter.Core;

namespace Refitter;

internal static class OperationIdWarningWriter
{
    public static void Write(IReadOnlyList<string> warnings, string prefix)
    {
        if (warnings.Count == 0)
            return;

        foreach (string warning in warnings)
            Console.WriteLine(prefix + ConsoleOutputSanitizer.SanitizeLine(warning));

        Console.WriteLine();
    }
}
