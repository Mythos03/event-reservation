namespace EventReservation.Core.DTOs;

public class EventRequestDto
{
    public string Name { get; set; }
    public string? Description { get; set; }
    
    public DateTime EventDate { get; set; }
    
    public int? SeatsToCreate { get; set; }
}