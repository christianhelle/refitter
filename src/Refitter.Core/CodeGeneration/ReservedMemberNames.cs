namespace Refitter.Core;

/// <summary>
/// Keeps an operation from taking the name of a member every C# object already has. A generated method called
/// <c>GetType</c>, <c>ToString</c> or <c>GetHashCode</c> is never called: the compiler binds the call to the
/// member inherited from <c>object</c>. A generated <c>Dispose</c> or <c>DisposeAsync</c> is worse: it is called
/// implicitly at the end of a <c>using</c> or <c>await using</c> scope, so the request is sent without the caller
/// asking for it. See GHSA-98pc-cjj6-8cxg and GHSA-qhfp-rq4p-9vh3.
/// </summary>
internal static class ReservedMemberNames
{
    private const string Suffix = "Operation";

    private static readonly HashSet<string> Reserved = new(StringComparer.Ordinal)
    {
        "Equals",
        "Finalize",
        "GetHashCode",
        "GetType",
        "MemberwiseClone",
        "ReferenceEquals",
        "ToString",
        "Dispose",
        "DisposeAsync",
    };

    /// <summary>
    /// Whether the identifier spells a member every C# object already has. The <c>@</c> that escapes a
    /// keyword is not part of the identifier, so it is ignored when matching.
    /// </summary>
    public static bool IsReserved(string name) => Reserved.Contains(Identifier(name));

    /// <summary>
    /// Returns <paramref name="name"/> with an <c>Operation</c> suffix when it would hide an object member,
    /// otherwise the name unchanged. A suffixed name is also kept clear of every name in
    /// <paramref name="taken"/>: renaming must not collide with an operation that is already called
    /// <c>GetTypeOperation</c>, including the extra overload an optional parameter produces.
    /// </summary>
    public static string Avoid(string name, IReadOnlyCollection<string> taken)
    {
        if (!IsReserved(name))
            return name;

        var escape = name.StartsWith("@", StringComparison.Ordinal) ? "@" : string.Empty;
        var renamed = Identifier(name) + Suffix;
        var candidate = renamed;
        var counter = 2;
        while (taken.Contains(escape + candidate, StringComparer.Ordinal))
            candidate = renamed + counter++;

        return escape + candidate;
    }

    private static string Identifier(string name) =>
        name.StartsWith("@", StringComparison.Ordinal) ? name.Substring(1) : name;
}
