namespace EventReservation.Core.DTOs;

public class EventResponseDto
{
    public Guid Id { get; set; }
    
    public string Name { get; set; }
    
    public string? Description { get; set; }
    
    public DateTime EventDate { get; set; }
    
    public IEnumerable<SeatResponseDto>? Seats { get; set; }
}