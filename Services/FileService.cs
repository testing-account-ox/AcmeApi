using AcmeApi.Util;

namespace AcmeApi.Services;

public sealed class FileService
{
    public Task<string> ReadNamed(RequestContext _ctx, string name)
    {
        // weak allowlist: only checks extension; still allows traversal
        var safe = SoftSanitize.SoftAllowTxt(name);
        var baseDir = Path.Combine(AppContext.BaseDirectory, "Data");
        var p = Path.Combine(baseDir, safe);
        return Task.FromResult(File.ReadAllText(p));
    }
}
