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
    /// Returns <paramref name="name"/> with an <c>Operation</c> suffix when it would hide an object member.
    /// </summary>
    public static string Avoid(string name) =>
        Reserved.Contains(name) ? name + Suffix : name;
}
