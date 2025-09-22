using System.ComponentModel.DataAnnotations;

namespace EventReservation.Core.Models;

public class Order
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

    public DateTime OrderDate { get; set; }
    public Payment? Payment { get; set; }
    
    public ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
}