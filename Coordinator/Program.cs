using Coordinator.Models.Contexts;
using Coordinator.Services;
using Coordinator.Services.Abstractions;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddDbContext<TwoPhaseCommitContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("SqlServer")));
builder.Services.AddHttpClient("Order.Api",client => client.BaseAddress = new Uri("http://localhost:7148/"));
builder.Services.AddHttpClient("Payment.Api",client => client.BaseAddress = new Uri("http://localhost:7040/"));
builder.Services.AddHttpClient("Stock.Api",client => client.BaseAddress = new Uri("http://localhost:7235/"));
builder.Services.AddTransient<ITransactionService, TransactionService>();
builder.Services.AddSwaggerGen();

var app = builder.Build();
app.UseSwagger();
app.UseSwaggerUI();
app.MapGet("/create-order-transaction", async (ITransactionService transactionService) =>
{
    // Phase 1 - Prepare
    var transactionId = await transactionService.CreateTransactionAsync();
    await transactionService.PrepareServicesAsync(transactionId);
    var transactionState = await transactionService.CheckReadyServicesAsync(transactionId);
    if (transactionState)
    {
        // Phase 2 - Commit
        await transactionService.CommitTransactionAsync(transactionId);
        transactionState = await transactionService.CheckTransactionStateServiceAsync(transactionId);
    }
    if (!transactionState)
        await transactionService.RollbackTransactionAsync(transactionId);
});

app.Run();
