using EventReservation.Core.DTOs;
using EventReservation.Core.Models;
using EventReservation.Core.Services;
using Microsoft.AspNetCore.Mvc;

namespace EventReservation.Be.Controllers;

[Route("api/[controller]")]
[ApiController]
public class EventController : ControllerBase
{
    private readonly IEventService _eventService;

    public EventController(IEventService eventService)
    {
        _eventService = eventService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Event>>> GetEvents()
    {
        var events = await _eventService.GetEventsAsync();
        return Ok(events);
    }
    
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<EventResponseDto>> GetEvent(Guid id)
    {
        var @event = await _eventService.GetEventByIdAsync(id);

        if (@event == null)
        {
            return NotFound();
        }
        
        return Ok(@event);
    }
    
    [HttpPost]
    public async Task<ActionResult<EventResponseDto>> PostEvent(EventRequestDto @event)
    {
        var createdEvent = await _eventService.CreateEventAsync(@event);
        return CreatedAtAction(nameof(GetEvent), new {id = createdEvent.Id}, createdEvent);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteEvent(Guid id)
    {
        await _eventService.DeleteEventAsync(id);
        return NoContent();
    }

}