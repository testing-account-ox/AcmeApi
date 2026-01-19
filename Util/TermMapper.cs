namespace AcmeApi.Util;

public static class TermMapper
{
    public static string Map(RequestContext ctx, string term)
    {
        // extra hop (common in real code)
        if (ctx.UserId == "anon") return term;
        return (term ?? "").Replace("\t", " ").Replace("\r", " ").Replace("\n", " ");
    }
}
