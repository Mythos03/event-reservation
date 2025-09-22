using EventReservation.Core.Data.Repositories;
using EventReservation.Core.DTOs;
using EventReservation.Core.Enums;
using EventReservation.Core.Mappers;
using EventReservation.Core.Models;

namespace EventReservation.Core.Services;

public class ReservationService : IReservationService
{
    private readonly IReservationRepository _reservationRepository;
    private readonly ISeatService _seatService;
    
    public ReservationService(IReservationRepository reservationRepository, ISeatService seatService)
    {
        _reservationRepository = reservationRepository;
        _seatService = seatService;
    }
    
    public async Task<IEnumerable<ReservationResponseDto>> GetAllByEventIdAsync(Guid eventId)
    {
        var reservations = await _reservationRepository.GetAllByEventIdAsync(eventId);
        return reservations.Select(ReservationMapper.MapToReservationResponseDto);
    }

    public async Task<Reservation?> GetByIdAsync(Guid id)
    {
        return await _reservationRepository.GetByIdAsync(id);
    }

    public async Task<ReservationResponseDto> CreateReservationAsync(ReservationRequestDto reservationRequestDto)
    {
        var newReservation = ReservationMapper.MapToReservation(reservationRequestDto);
        
        var seat = await _seatService.GetSeatEntityByIdAsync(reservationRequestDto.SeatId);
        seat!.SeatStatus = SeatStatus.RESERVED;
        seat.BasketId = null;
        await _seatService.UpdateAsync(seat);
        
        await _reservationRepository.AddAsync(newReservation);
        return ReservationMapper.MapToReservationResponseDto(newReservation);
    }

    public async Task DeleteReservationAsync(Guid id)
    {
        var reservationToDelete = await _reservationRepository.GetByIdAsync(id);
        if (reservationToDelete != null) reservationToDelete.Seat.SeatStatus = SeatStatus.FREE;
    }
}