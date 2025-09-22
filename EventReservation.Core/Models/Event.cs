using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace EventReservation.Core.Models;

public class Event
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();
    
    [Required]
    public string Name { get; set; }
    
    public string? Description { get; set; }
    
    public DateTime EventDate { get; set; }
    
    public ICollection<Seat> Seats { get; set; } = new List<Seat>();
    
    public DateTime EventCreationDate { get; set; }
}