using EventReservation_BE.Models;

namespace EventReservation_BE.Services;

public interface IEventService
{
    Task<IEnumerable<Event>> GetEventsAsync();
    
    Task<Event?> GetEventByIdAsync(int id);
    
    Task<Event> CreateEventAsync(Event @event);
}