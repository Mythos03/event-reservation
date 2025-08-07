using EventReservation_BE.Data.Repositories;
using EventReservation_BE.DTOs;
using EventReservation_BE.Mappers;
using EventReservation_BE.Models;

namespace EventReservation_BE.Services;

public class EventService : IEventService
{
    private readonly IEventRepository _eventRepository;
    private readonly ISeatService _seatService;

    public EventService(IEventRepository eventRepository, ISeatService seatService)
    {
        _eventRepository = eventRepository;
        _seatService = seatService;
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
        
        List<Seat> seats = new();

        for (int i = 0; i <= eventRequestDto.SeatsToCreate; i++)
        {
            seats.Add(new Seat
            {
                EventId = @event.Id,
                SeatNumber = i+1,
                IsReserved = false,
                Event = @event,
                Id = Guid.NewGuid()
            });
        }
        
        await _eventRepository.AddAsync(@event);
        await _seatService.CreateRangeAsync(seats);
        return @event;
    }
}