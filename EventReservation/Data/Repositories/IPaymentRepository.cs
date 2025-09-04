using EventReservation_BE.Models;

namespace EventReservation_BE.Data.Repositories;

public interface IPaymentRepository
{
    Task AddAsync(Payment? payment);
    
    Task UpdateAsync(Payment? payment);
    
    Task<Payment?> GetByIdAsync(Guid id);

    Task DeleteAsync(Payment payment);
}