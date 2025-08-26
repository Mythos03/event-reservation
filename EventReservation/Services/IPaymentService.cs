using EventReservation_BE.Models;

namespace EventReservation_BE.Services;

public interface IPaymentService
{
    Task<Payment> CreatePaymentAsync();

}