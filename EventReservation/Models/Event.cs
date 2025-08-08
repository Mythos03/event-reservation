using System.ComponentModel.DataAnnotations;

namespace EventReservation_BE.Models;

public class Event
{
    [Key]
    public Guid Id { get; set; }
    
    [Required]
    public string Name { get; set; }
    
    public DateTime EventDate = DateTime.Now;
    
    public string? Description { get; set; }
    
    public ICollection<Seat> Seats { get; set; } = new List<Seat>();
}