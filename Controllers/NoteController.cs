using AcmeApi.Models;
using AcmeApi.Services;

namespace AcmeApi.Controllers;

public static class NoteController
{
    public static async Task<IResult> Ingest(HttpRequest req, NoteService svc, NoteIngestRequest body)
    {
        var ctx = RequestContext.From(req);
        await svc.StoreNote(ctx, body.Note ?? "");
        return Results.Ok(new { stored = true });
    }

    public static async Task<IResult> Report(HttpRequest req, NoteService svc)
    {
        var ctx = RequestContext.From(req);
        var report = await svc.GenerateReport(ctx);
        return Results.Ok(new { report });
    }
}
