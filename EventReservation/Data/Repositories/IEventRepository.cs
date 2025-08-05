using EventReservation_BE.Models;

namespace EventReservation_BE.Data.Repositories;

public interface IEventRepository
{
    Task<IEnumerable<Event>> GetAllAsync();
    
    Task<Event?> GetByIdAsync(int id);
    
    Task AddAsync(Event @event);
}