using EventReservation.Core.Data.Repositories;
using EventReservation.Core.DTOs;
using EventReservation.Core.Mappers;
using EventReservation.Core.Models;

namespace EventReservation.Core.Services;

public class SeatService : ISeatService
{
    private readonly ISeatRepository _seatRepository;
    
    public SeatService(ISeatRepository seatRepository)
    {
        _seatRepository = seatRepository;
    }
    
    public async Task<IEnumerable<SeatResponseDto>> GetAllByEventIdAsync(Guid eventId)
    {
        var seats = await _seatRepository.GetAllByEventIdAsync(eventId);
        
        return seats.Select(SeatMapper.MapToSeatResponseDto);
    }

    public async Task<SeatResponseDto?> GetByIdAsync(Guid id)
    {
        var seat = await _seatRepository.GetByIdAsync(id);
        
        return seat == null ? null : SeatMapper.MapToSeatResponseDto(seat);
    }
    
    public async Task<Seat?> GetSeatEntityByIdAsync(Guid id)
    {
        return await _seatRepository.GetByIdAsync(id);
    }

    public async Task<Seat> CreateSeatAsync(SeatRequestDto seatRequestDto)
    {
        var newSeat = SeatMapper.MapToSeat(seatRequestDto);
        await _seatRepository.AddAsync(newSeat);
        return newSeat;
    }

    public async Task CreateSeatRangeAsync(IEnumerable<Seat> seats)
    {
        await _seatRepository.AddRangeAsync(seats);
    }

    public async Task UpdateAsync(Seat seat)
    {
        await _seatRepository.UpdateAsync(seat);
    }

    public async Task UpdateRangeAsync(IEnumerable<Seat> seats)
    {
        await _seatRepository.UpdateRangeAsync(seats);
    }

    public async Task DeleteSeatAsync(Guid id)
    {
        var seatToDelete = await _seatRepository.GetByIdAsync(id);

        if (seatToDelete != null) await _seatRepository.DeleteAsync(seatToDelete);
    }
}