namespace AcmeApi.Util;

public record RequestContext(string RequestId, string UserId)
{
    public static RequestContext From(HttpRequest req)
    {
        var rid = req.Headers["X-Request-Id"].ToString();
        if (string.IsNullOrWhiteSpace(rid)) rid = "local";
        var uid = req.Headers["X-User-Id"].ToString();
        if (string.IsNullOrWhiteSpace(uid)) uid = "anon";
        return new RequestContext(rid, uid);
    }
}
