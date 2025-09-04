using EventReservation_BE.DTOs;
using EventReservation_BE.Models;
using EventReservation_BE.Services;
using Microsoft.AspNetCore.Mvc;

namespace EventReservation_BE.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ReservationController : ControllerBase
{
    private readonly IReservationService _reservationService;
    
    public ReservationController(IReservationService reservationService)
    {
        _reservationService = reservationService;
    }
    
    [HttpGet("{eventId}")]
    public async Task<ActionResult<IEnumerable<ReservationResponseDto>>> GetReservationsByEventId(Guid eventId)
    {
        var reservations = await _reservationService.GetAllByEventIdAsync(eventId);
        return Ok(reservations);
    }
    
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ReservationResponseDto>> GetReservationById(Guid id)
    {
        var reservation = await _reservationService.GetByIdAsync(id);
        
        if (reservation == null)
        {
            return NotFound();
        }
        
        return Ok(reservation);
    }

    [HttpPost]
    public async Task<ActionResult<ReservationResponseDto>> CreateReservation(ReservationRequestDto reservationRequestDto)
    {
        var createdReservation = await _reservationService.CreateReservationAsync(reservationRequestDto);
        return CreatedAtAction(nameof(GetReservationById), new {id = createdReservation.Id}, createdReservation);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteReservation(Guid id)
    {
        await _reservationService.DeleteReservationAsync(id);
        return NoContent();
    }
}