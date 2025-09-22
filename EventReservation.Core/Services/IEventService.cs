using EventReservation.Core.DTOs;
using EventReservation.Core.Models;

namespace EventReservation.Core.Services;

public interface IEventService
{
    Task<IEnumerable<Event>> GetEventsAsync();
    
    Task<EventResponseDto?> GetEventByIdAsync(Guid id);
    
    Task<EventResponseDto> CreateEventAsync(EventRequestDto @event);
    
    Task DeleteEventAsync(Guid id);
}