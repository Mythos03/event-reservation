using EventReservation_BE.DTOs;
using EventReservation_BE.Models;

namespace EventReservation_BE.Services;

public interface IEventService
{
    Task<IEnumerable<Event>> GetEventsAsync();
    
    Task<Event?> GetEventByIdAsync(Guid id);
    
    Task<EventResponseDto> CreateEventAsync(EventRequestDto @event);
    
    Task DeleteEventAsync(Guid id);
}