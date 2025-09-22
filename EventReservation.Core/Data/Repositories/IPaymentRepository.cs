using EventReservation.Core.Models;

namespace EventReservation.Core.Data.Repositories;

public interface IPaymentRepository
{
    Task AddAsync(Payment? payment);
    
    Task UpdateAsync(Payment? payment);
    
    Task<Payment?> GetByIdAsync(Guid id);

    Task DeleteAsync(Payment payment);
}