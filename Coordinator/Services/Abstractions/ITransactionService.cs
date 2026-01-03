namespace Coordinator.Services.Abstractions;

public interface ITransactionService
{
    Task<Guid> CreateTransactionAsync();
    Task PrepareServicesAsync(Guid transactionId);
    Task<bool> CheckReadyServicesAsync(Guid transactionId);
    Task CommitTransactionAsync(Guid transactionId);
    Task<bool> CheckTransactionStateServiceAsync(Guid transactionId);
    Task RollbackTransactionAsync(Guid transactionId);
}