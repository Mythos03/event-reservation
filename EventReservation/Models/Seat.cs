using System.ComponentModel.DataAnnotations;

namespace EventReservation_BE.Models;

public class Seat
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();
    
    public int SeatNumber { get; set; }
    public bool IsReserved { get; set; }
    
    public Guid EventId { get; set; }
    
    public Event Event { get; set; }
}