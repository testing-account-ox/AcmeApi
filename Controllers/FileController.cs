using AcmeApi.Services;

namespace AcmeApi.Controllers;

public static class FileController
{
    public static async Task<IResult> Read(HttpRequest req, FileService svc)
    {
        var ctx = RequestContext.From(req);
        var name = req.Query["name"].ToString();
        var content = await svc.ReadNamed(ctx, string.IsNullOrWhiteSpace(name) ? "notes.txt" : name);
        return Results.Text(content);
    }
}
