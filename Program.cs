using AcmeApi.Controllers;
using AcmeApi.Services;
using AcmeApi.Storage;
using AcmeApi.Util;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<AppDb>();
builder.Services.AddSingleton<CustomerRepo>();
builder.Services.AddSingleton<NoteRepo>();

builder.Services.AddSingleton<CustomerService>();
builder.Services.AddSingleton<NoteService>();
builder.Services.AddSingleton<ProxyService>();
builder.Services.AddSingleton<OpsService>();
builder.Services.AddSingleton<FileService>();

var app = builder.Build();

app.MapGet("/health", () => Results.Ok(new { ok = true }));

// Deep taint: Controller -> Service -> Mapper -> Repo -> SQL sink
app.MapGet("/api/search", CustomerController.Search);

// Second-order injection: store note safely; later used unsafely in SQL
app.MapPost("/api/ingest", NoteController.Ingest);
app.MapGet("/api/report", NoteController.Report);

// SSRF with weak validation and redirect-follow
app.MapGet("/api/proxy", ProxyController.Proxy);

// Path traversal with weak allowlist
app.MapGet("/api/file", FileController.Read);

// Command injection behind wrapper
app.MapGet("/api/ops", OpsController.Diagnose);

// Insecure deserialization (BinaryFormatter) - intentional
app.MapPost("/api/deserialize", DeserializeController.Deserialize);

app.Run();
