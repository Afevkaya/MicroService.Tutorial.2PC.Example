using Coordinator.Enums;
using Coordinator.Models;
using Coordinator.Models.Contexts;
using Coordinator.Services.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace Coordinator.Services;

public class TransactionService(IHttpClientFactory httpClientFactory,TwoPhaseCommitContext context): ITransactionService
{
    private readonly HttpClient _orderApiClient = httpClientFactory.CreateClient("Order.Api");
    private readonly HttpClient _paymentApiClient = httpClientFactory.CreateClient("Payment.Api");
    private readonly HttpClient _stockApiClient = httpClientFactory.CreateClient("Stock.Api");
    
    public async Task<Guid> CreateTransactionAsync()
    {
        var transactionId = Guid.NewGuid();
        var nodes = await context.Nodes.ToListAsync();
        nodes.ForEach(node=> node.NodeStates = new List<NodeState>()
        {
            new(transactionId)
            {
                IsReady = Enums.ReadyType.Pending,
                TransactionState = Enums.TransactionState.Pending
            }
        });
        await context.SaveChangesAsync();
        return transactionId;
    }

    public async Task PrepareServicesAsync(Guid transactionId)
    {
        var transactionNodes = await context.NodeStates
            .Include(ns=>ns.Node)
            .Where(ns=>ns.TransactionId==transactionId)
            .ToListAsync();

        foreach (var transactionNode in transactionNodes)
        {
            try
            {
                var response = transactionNode.Node.Name switch
                {
                    "Order.Api" => await _orderApiClient.GetAsync($"ready"),
                    "Payment.Api" => await _paymentApiClient.GetAsync($"ready"),
                    "Stock.Api" => await _stockApiClient.GetAsync($"ready"),
                    _ => throw new Exception("Service not found!")
                };
                
                var result = bool.Parse(await response.Content.ReadAsStringAsync());
                transactionNode.IsReady = result ? ReadyType.Ready : ReadyType.Unready;
            }
            catch 
            {
                transactionNode.IsReady = ReadyType.Unready;
            }
        }
        await context.SaveChangesAsync();
    }

    public async Task<bool> CheckReadyServicesAsync(Guid transactionId)
    {
        return (await context.NodeStates
            .Where(ns=>ns.TransactionId==transactionId)
            .ToListAsync())
            .TrueForAll(ns=>ns.IsReady==ReadyType.Ready);
    }

    public async Task CommitTransactionAsync(Guid transactionId)
    {
        var transactionNodes = await context.NodeStates
            .Where(ns=>ns.TransactionId==transactionId)
            .Include(ns=>ns.Node)
            .ToListAsync();

        foreach (var transactionNode in transactionNodes)
        {
            try
            {
                var response = transactionNode.Node.Name switch
                {
                    "Order.Api" => await _orderApiClient.GetAsync($"commit"),
                    "Payment.Api" => await _paymentApiClient.GetAsync($"commit"),
                    "Stock.Api" => await _stockApiClient.GetAsync($"commit"),
                    _ => throw new Exception("Service not found!")
                };
                var result = bool.Parse(await response.Content.ReadAsStringAsync());
                transactionNode.TransactionState = result ? TransactionState.Done : TransactionState.Abort;
            }
            catch 
            {
                transactionNode.TransactionState = TransactionState.Abort;
            }
        }
        
        await context.SaveChangesAsync();
    }

    public async Task<bool> CheckTransactionStateServiceAsync(Guid transactionId)
    {
        return (await context.NodeStates.Where(ns=>ns.TransactionId==transactionId).ToListAsync())
            .TrueForAll(ns=>ns.TransactionState==TransactionState.Done);
    }

    public async Task RollbackTransactionAsync(Guid transactionId)
    {
        var transactionNodes = await context.NodeStates
            .Where(ns=>ns.TransactionId==transactionId)
            .Include(ns=>ns.Node)
            .ToListAsync();

        foreach (var transactionNode in transactionNodes)
        {
            try
            {
                if (transactionNode.TransactionState==TransactionState.Done)
                {
                    _ = transactionNode.Node.Name switch
                    {
                        "Order.Api" => await _orderApiClient.GetAsync("rollback"),
                        "Payment.Api" => await _paymentApiClient.GetAsync("rollback"),
                        "Stock.Api" => await _stockApiClient.GetAsync("rollback")
                    };
                    transactionNode.TransactionState = TransactionState.Abort;
                }
            }
            catch
            {
                transactionNode.TransactionState = TransactionState.Abort;
            }
        }
        await context.SaveChangesAsync();
    }
}