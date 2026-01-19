using AcmeApi.Storage;
using AcmeApi.Util;

namespace AcmeApi.Services;

public sealed class CustomerService
{
    private readonly CustomerRepo _repo;
    public CustomerService(CustomerRepo repo) => _repo = repo;

    public Task<List<CustomerRow>> SearchCustomers(RequestContext ctx, string q)
    {
        // Layer 1: weak sanitizer
        var a = SoftSanitize.SqlLike(q);
        // Layer 2: mapper hop
        var b = TermMapper.Map(ctx, a);
        // Layer 3: repo call -> sink
        return _repo.SearchByNameOrEmail(b);
    }
}
