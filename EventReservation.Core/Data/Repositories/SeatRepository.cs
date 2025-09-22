using EventReservation.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace EventReservation.Core.Data.Repositories;

public class SeatRepository : ISeatRepository
{
    private readonly ApplicationDbContext _context;
    
    public SeatRepository(ApplicationDbContext context)
    {
        _context = context;
    }
    
    public async Task<IEnumerable<Seat>> GetAllByEventIdAsync(Guid eventId)
    {
        return await _context.Seats.Where(s => s.EventId == eventId).ToListAsync();
    }

    public async Task<Seat?> GetByIdAsync(Guid id)
    {
        return await _context.Seats.FindAsync(id);
    }

    public async Task AddAsync(Seat seat)
    {
        await _context.Seats.AddAsync(seat);
        await _context.SaveChangesAsync();
    }

    public async Task AddRangeAsync(IEnumerable<Seat> seats)
    {
        await _context.Seats.AddRangeAsync(seats);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Seat seat)
    {
        _context.Seats.Update(seat);
        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            throw new InvalidOperationException("Seat was already taken");
        }
    }

    public async Task UpdateRangeAsync(IEnumerable<Seat> seats)
    {
        _context.Seats.UpdateRange(seats);
        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            throw new InvalidOperationException("Seat was already taken");
        }
    }

    public async Task DeleteAsync(Seat seat)
    {
        _context.Seats.Remove(seat);
        await _context.SaveChangesAsync();
    }

    public async Task<List<Seat>> GetSeatsByIdsAsync(List<Guid> seatIds)
    {
        return await _context.Seats.Where(s => seatIds.Contains(s.Id)).ToListAsync();
    }
}