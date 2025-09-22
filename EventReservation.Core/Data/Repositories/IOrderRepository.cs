using EventReservation.Core.Models;

namespace EventReservation.Core.Data.Repositories;

public interface IOrderRepository
{
    Task AddAsync(Order order);
    Task<Order?> GetByIdAsync(Guid id);
    Task<bool> DeleteAsync(Guid id);
}