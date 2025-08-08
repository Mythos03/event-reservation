using EventReservation_BE.DTOs;
using EventReservation_BE.Models;
using EventReservation_BE.Services;
using Microsoft.AspNetCore.Mvc;

namespace EventReservation_BE.Controllers;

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
    public async Task<ActionResult<IEnumerable<Seat>>> GetSeatsByEventId(Guid eventId)
    {
        var seats = await _seatService.GetAllByEventIdAsync(eventId);
        return Ok(seats);
    }

    [HttpPost]
    public async Task<ActionResult<Seat>> PostSeat(SeatRequestDto seatRequestDto)
    {
        Seat createdSeat = await _seatService.CreateSeatAsync(seatRequestDto);
        return CreatedAtAction(nameof(GetSeatsByEventId), new {eventId = seatRequestDto.EventId}, createdSeat);
    }
}