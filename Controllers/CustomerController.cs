using AcmeApi.Services;

namespace AcmeApi.Controllers;

public static class CustomerController
{
    public static async Task<IResult> Search(HttpRequest req, CustomerService svc)
    {
        var q = req.Query["q"].ToString();
        var ctx = RequestContext.From(req);
        var results = await svc.SearchCustomers(ctx, q);
        return Results.Ok(new { results });
    }
}
