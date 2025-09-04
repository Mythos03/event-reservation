using EventReservation_BE.DTOs;
using EventReservation_BE.Models;

namespace EventReservation_BE.Services;

public interface IPaymentService
{
    Task<Payment> CreatePaymentAsync();
    
    Task UpdatePaymentAsync(PaymentRequestDto requestDto, Guid paymentId);
    
    Task<Payment?> GetByIdAsync(Guid id);
    
    Task DeletePaymentAsync(Guid id);
}