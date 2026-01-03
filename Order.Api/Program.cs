var builder = WebApplication.CreateBuilder(args);

var app = builder.Build();

app.MapGet("/ready", () =>
{
    Console.WriteLine("Order.Api is ready");
    return "true";
});
app.MapGet("/commit", () =>
{
    Console.WriteLine("Order.Api is commited");
    return "true";
});
app.MapGet("/rollback", () =>
{
    Console.WriteLine("Order.Api is rollbacked");
});

app.Run();
