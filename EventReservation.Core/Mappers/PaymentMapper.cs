using EventReservation.Core.DTOs;
using EventReservation.Core.Models;

namespace EventReservation.Core.Mappers;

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