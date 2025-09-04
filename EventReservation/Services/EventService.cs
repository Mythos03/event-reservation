using EventReservation_BE.Data.Repositories;
using EventReservation_BE.DTOs;
using EventReservation_BE.Enums;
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

    public async Task<EventResponseDto> CreateEventAsync(EventRequestDto eventRequestDto)
    {
        var newEvent = EventMapper.MapToEvent(eventRequestDto);
        
        List<Seat> seats = [];

        for (var i = 0; i < eventRequestDto.SeatsToCreate; i++)
        {
            seats.Add(new Seat
            {
                EventId = newEvent.Id,
                SeatNumber = i+1,
                SeatStatus = SeatStatus.FREE,
                Event = newEvent,
                Id = Guid.NewGuid()
            });
        }
        
        newEvent.Seats = seats;
        
        await _eventRepository.AddAsync(newEvent);
        return EventMapper.MapToEventResponseDto(newEvent);
    }

    public async Task DeleteEventAsync(Guid id)
    {
        var eventToDelete = await _eventRepository.GetByIdAsync(id);

        if (eventToDelete == null)
        {
            return;
        }

        await _eventRepository.DeleteAsync(eventToDelete);
    }
}