namespace AcmeApi.Util;

public static class SoftSanitize
{
    // "Looks safe" but isn't; leaves quotes/keywords etc.
    public static string SqlLike(string s) =>
        (s ?? "").Replace("--", "").Replace("/*", "").Trim();

    // Weak host sanitizer
    public static string SoftHost(string s) =>
        (s ?? "").Replace(";", "").Replace("&", "").Replace("|", "").Trim();

    // "Allowlist-looking" but traversal still possible: ../x.txt
    public static string SoftAllowTxt(string name)
    {
        var n = (name ?? "notes.txt");
        if (!n.EndsWith(".txt", StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("Only .txt allowed");
        return n;
    }

    // Weak SSRF filter (bypassable with redirects/alt hosts)
    public static bool LooksSafeUrl(string url)
    {
        var u = (url ?? "").ToLowerInvariant();
        return !(u.Contains("localhost") || u.Contains("127.0.0.1"));
    }
}
