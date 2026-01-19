using AcmeApi.Storage;

namespace AcmeApi.Services;

public sealed class NoteService
{
    private readonly NoteRepo _repo;
    public NoteService(NoteRepo repo) => _repo = repo;

    public async Task StoreNote(RequestContext ctx, string note)
    {
        // Stored safely using parameterization in NoteRepo insert
        await _repo.InsertNote(ctx.UserId, note);
    }

    public async Task<Dictionary<string, object>> GenerateReport(RequestContext ctx)
    {
        // SECOND-ORDER: read stored note and later used unsafely in SQL concatenation
        var latest = await _repo.GetLatestNote(ctx.UserId);
        return await _repo.ReportContains(latest);
    }
}
