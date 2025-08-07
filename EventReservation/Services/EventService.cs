using EventReservation_BE.Data.Repositories;
using EventReservation_BE.DTOs;
using EventReservation_BE.Mappers;
using EventReservation_BE.Models;

namespace EventReservation_BE.Services;

public class EventService : IEventService
{
    private readonly IEventRepository _eventRepository;

    public EventService(IEventRepository eventRepository)
    {
        _eventRepository = eventRepository;
    }
    
    public async Task<IEnumerable<Event>> GetEventsAsync()
    {
        return await _eventRepository.GetAllAsync();
    }

    public async Task<Event?> GetEventByIdAsync(Guid id)
    {
        return await _eventRepository.GetByIdAsync(id);
    }

    public async Task<Event> CreateEventAsync(EventRequestDto eventRequestDto)
    {
        var @event = EventMapper.MapToEvent(eventRequestDto);
        await _eventRepository.AddAsync(@event);
        return @event;
    }
}