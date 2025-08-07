using EventReservation_BE.Data.Repositories;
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

    public async Task CreateAsync(Seat seat)
    {
        await _seatRepository.AddAsync(seat);
    }

    public async Task CreateRangeAsync(IEnumerable<Seat> seats)
    {
        await _seatRepository.AddRangeAsync(seats);
    }

    public async Task UpdateAsync(Seat seat)
    {
        await _seatRepository.UpdateAsync(seat);
    }
}