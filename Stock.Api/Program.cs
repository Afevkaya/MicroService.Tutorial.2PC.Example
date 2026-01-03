var builder = WebApplication.CreateBuilder(args);

var app = builder.Build();

app.MapGet("/ready", () =>
{
    Console.WriteLine("Stock.Api is ready");
    return "true";
});
app.MapGet("/commit", () =>
{
    Console.WriteLine("Stock.Api is commited");
    return "true";
});
app.MapGet("/rollback", () =>
{
    Console.WriteLine("Stock.Api is rollbacked");
});

app.Run();