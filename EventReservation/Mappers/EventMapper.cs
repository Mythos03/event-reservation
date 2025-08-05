namespace EventReservation_BE.Mappers;

using EventReservation_BE.DTOs;
using EventReservation_BE.Models;

public class EventMapper
{
    public static Event MapToEvent(EventRequestDto dto)
    {
        return new Event
        {
            Id = Guid.NewGuid(),
            Name = dto.Name,
            EventDate = dto.EventDate,
            Description = dto.Description
        };
    }
}