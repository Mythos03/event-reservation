using EventReservation_BE.Data.Repositories;
using EventReservation_BE.DTOs;
using EventReservation_BE.Mappers;
using EventReservation_BE.Models;

namespace EventReservation_BE.Services;

public class SeatService : ISeatService
{
    private readonly ISeatRepository _seatRepository;
    
    public SeatService(ISeatRepository seatRepository)
    {
        _seatRepository = seatRepository;
    }
    
    public async Task<IEnumerable<Seat>> GetAllByEventIdAsync(Guid eventId)
    {
        return await _seatRepository.GetAllByEventIdAsync(eventId);
    }

    public async Task<Seat?> GetByIdAsync(Guid id)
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