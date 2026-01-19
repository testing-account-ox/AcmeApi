using AcmeApi.Util;

namespace AcmeApi.Services;

public sealed class OpsService
{
    public async Task<string> Diagnose(RequestContext _ctx, string target)
    {
        var host = SoftSanitize.SoftHost(target); // insufficient
        // INTENTIONAL: command injection risk behind wrapper
        return await ProcWrap.ExecOne($"ping -n 1 {host}");
    }
}
