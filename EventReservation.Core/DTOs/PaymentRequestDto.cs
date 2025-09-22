using EventReservation.Core.Enums;

namespace EventReservation.Core.DTOs;

public class PaymentRequestDto
{
    public PaymentStatus PaymentStatus { get; set; }
}