using AcmeApi.Util;

namespace AcmeApi.Services;

public sealed class ProxyService
{
    private static readonly HttpClient _http = new HttpClient(new HttpClientHandler
    {
        // Default follows redirects (important for SSRF bypass discussions)
        AllowAutoRedirect = true
    });

    public async Task<string> Fetch(RequestContext _ctx, string url)
    {
        // "Looks safe" check: blocks localhost but bypassable with redirects, alt hostnames, etc.
        if (!SoftSanitize.LooksSafeUrl(url)) throw new InvalidOperationException("blocked");
        return await _http.GetStringAsync(url);
    }
}
