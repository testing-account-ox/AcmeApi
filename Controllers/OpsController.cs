using AcmeApi.Services;

namespace AcmeApi.Controllers;

public static class OpsController
{
    public static async Task<IResult> Diagnose(HttpRequest req, OpsService svc)
    {
        var ctx = RequestContext.From(req);
        var target = req.Query["target"].ToString();
        var outp = await svc.Diagnose(ctx, string.IsNullOrWhiteSpace(target) ? "127.0.0.1" : target);
        return Results.Text(outp);
    }
}
