using System.ComponentModel.DataAnnotations;

namespace EventReservation.Core.Models;

public class Reservation
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();
    
    public DateTime ReservationDate { get; set; }
    
    public Guid SeatId { get; set; }
    public Seat Seat { get; set; }
    
    public Guid OrderId { get; set; }
    public Order Order { get; set; }
}