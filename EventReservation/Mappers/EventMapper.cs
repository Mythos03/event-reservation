namespace EventReservation_BE.Mappers;

using EventReservation_BE.DTOs;
using EventReservation_BE.Models;

public class EventMapper
{
    public static Event MapToEvent(EventRequestDto dto)
    {
        return new Event
        {
            Name = dto.Name,
            Description = dto.Description,
            EventDate = dto.EventDate,
            EventCreationDate = DateTime.UtcNow,
        };
    }
    
    public static EventResponseDto MapToEventResponseDto(Event @event)
    {
        return new EventResponseDto
        {
            Id = @event.Id,
            Name = @event.Name,
            Description = @event.Description,
            EventDate = @event.EventCreationDate,
            Seats = @event.Seats.Select(SeatMapper.MapToSeatResponseDto)
        };
    }
}