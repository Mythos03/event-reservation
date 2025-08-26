using EventReservation_BE.Models;

namespace EventReservation_BE.Data.Repositories;

public interface IPaymentRepository
{
    Task<IEnumerable<Payment>> GetAllByReservationIdAsync();
    
    Task AddAsync(Payment payment);
}