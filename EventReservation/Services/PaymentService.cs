using EventReservation_BE.Data.Repositories;
using EventReservation_BE.DTOs;
using EventReservation_BE.Enums;
using EventReservation_BE.Models;

namespace EventReservation_BE.Services;

public class PaymentService : IPaymentService
{
    private readonly IPaymentRepository _paymentRepository;

    public PaymentService(IPaymentRepository paymentRepository)
    {
        _paymentRepository = paymentRepository;
    }

    public async Task<Payment> CreatePaymentAsync()
    {
        var payment = new Payment
        {
            PaymentDate = DateTime.UtcNow,
            PaymentStatus = new Random().NextDouble() < 0.6 ? PaymentStatus.Successful : PaymentStatus.Error
        };
            
        await _paymentRepository.AddAsync(payment);
        return payment;
    }

    public async Task UpdatePaymentAsync(PaymentRequestDto requestDto, Guid paymentId)
    {
        var payment = _paymentRepository.GetByIdAsync(paymentId);

        if (payment.Result != null)
        {
            payment.Result.PaymentStatus = requestDto.PaymentStatus;

            await _paymentRepository.UpdateAsync(payment.Result);
        }
    }

    public Task<Payment?> GetByIdAsync(Guid id)
    {
        var payment = _paymentRepository.GetByIdAsync(id);
        return payment;
    }

    public async Task DeletePaymentAsync(Guid id)
    {
        var paymentToDelete = await _paymentRepository.GetByIdAsync(id);
        if (paymentToDelete == null)
        {
            return;
        }
        await _paymentRepository.DeleteAsync(paymentToDelete);
        
    }
}