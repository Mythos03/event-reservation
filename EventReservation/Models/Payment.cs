using System.ComponentModel.DataAnnotations;
using EventReservation_BE.Enums;

namespace EventReservation_BE.Models;

public class Payment
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();
        
    public DateTime PaymentDate { get; set; }
        
    public PaymentStatus PaymentStatus { get; set; }
    
    public Guid OrderId { get; set; }
    public Order Order { get; set; }
}