using AcmeApi.Services;

namespace AcmeApi.Controllers;

public static class ProxyController
{
    public static async Task<IResult> Proxy(HttpRequest req, ProxyService svc)
    {
        var ctx = RequestContext.From(req);
        var url = req.Query["url"].ToString();
        var body = await svc.Fetch(ctx, url);
        return Results.Text(body);
    }
}
