namespace EventReservation.Core.DTOs;

public class BasketResponseDto
{
    public Guid Id { get; set; }
    
    public IEnumerable<SeatResponseDto> Seats { get; set; }

    public DateTime BasketCreationDate { get; set; }
}