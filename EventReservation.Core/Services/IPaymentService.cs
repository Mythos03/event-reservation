using EventReservation.Core.DTOs;
using EventReservation.Core.Models;

namespace EventReservation.Core.Services;

public interface IPaymentService
{
    Task<Payment> CreatePaymentAsync();
    
    Task UpdatePaymentAsync(PaymentRequestDto requestDto, Guid paymentId);
    
    Task<Payment?> GetByIdAsync(Guid id);
    
    Task DeletePaymentAsync(Guid id);
}