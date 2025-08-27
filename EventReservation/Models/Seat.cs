using System.ComponentModel.DataAnnotations;
using EventReservation_BE.Enums;

namespace EventReservation_BE.Models;

public class Seat
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();
    
    public int SeatNumber { get; set; }
    public SeatStatus SeatStatus { get; set; }
    
    public Guid EventId { get; set; }
    
    public Event Event { get; set; }
    
    public Guid? BasketId { get; set; }
    
    public Basket? Basket { get; set; }
    
    [Timestamp]
    public byte[] RowVersion { get; set; } = Array.Empty<byte>();
}