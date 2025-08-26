using EventReservation_BE.DTOs;
using EventReservation_BE.Models;

namespace EventReservation_BE.Mappers;

public class PaymentMapper
{
    public static Payment MapToPayment(PaymentRequestDto dto)
    {
        return new Payment
        {
            PaymentDate = DateTime.UtcNow,
            PaymentStatus = dto.PaymentStatus,
        };
    }
}