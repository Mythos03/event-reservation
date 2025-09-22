using EventReservation.Core.DTOs;
using EventReservation.Core.Models;
using EventReservation.Core.Services;
using Microsoft.AspNetCore.Mvc;

namespace EventReservation.Be.Controllers;

[Route("api/[controller]")]
[ApiController]
public class SeatController : ControllerBase
{
    private readonly ISeatService _seatService;
    
    public SeatController(ISeatService seatService)
    {
        _seatService = seatService;
    }
    
    [HttpGet("{eventId}")]
    public async Task<ActionResult<IEnumerable<SeatResponseDto>>> GetSeatsByEventId(Guid eventId)
    {
        var seats = await _seatService.GetAllByEventIdAsync(eventId);
        return Ok(seats);
    }

    [HttpPost]
    public async Task<ActionResult<Seat>> PostSeat(SeatRequestDto seatRequestDto)
    {
        var createdSeat = await _seatService.CreateSeatAsync(seatRequestDto);
        return CreatedAtAction(nameof(GetSeatsByEventId), new {eventId = seatRequestDto.EventId}, createdSeat);
    }

    [HttpDelete("{id_guid}")]
    public async Task<IActionResult> DeleteSeat(Guid id)
    {
        await _seatService.DeleteSeatAsync(id);
        return NoContent();
    }
}