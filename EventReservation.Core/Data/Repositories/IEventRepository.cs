using EventReservation.Core.Models;

namespace EventReservation.Core.Data.Repositories;

public interface IEventRepository
{
    Task<IEnumerable<Event>> GetAllAsync();
    
    Task<Event?> GetByIdAsync(Guid id);
    
    Task AddAsync(Event @event);
    
    Task DeleteAsync(Event @event);
}