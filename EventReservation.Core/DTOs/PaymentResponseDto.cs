using EventReservation.Core.Enums;

namespace EventReservation.Core.DTOs;

public class PaymentResponseDto
{
    public Guid Id { get; set; }
    public DateTime PaymentDate { get; set; }
    public PaymentStatus PaymentStatus { get; set; }
    public Guid ReservationId { get; set; }
}