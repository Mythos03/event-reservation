using System.ComponentModel.DataAnnotations;

namespace EventReservation.Core.Models;

public class Basket
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();
    
    public ICollection<Seat> Seats { get; set; } = new List<Seat>();
    
    public DateTime BasketCreationDate { get; set; }
}