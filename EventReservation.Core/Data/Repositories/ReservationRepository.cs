using EventReservation.Core.Enums;
using EventReservation.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace EventReservation.Core.Data.Repositories;

public class ReservationRepository : IReservationRepository
{
    private readonly ApplicationDbContext _context;
    
    public ReservationRepository(ApplicationDbContext context)
    {
        _context = context;
    }
    
    public async Task<IEnumerable<Reservation>> GetAllByEventIdAsync(Guid eventId)
    {
        return await _context.Reservations.Where(r => r.Seat.EventId == eventId).ToListAsync();
    }

    public async Task<Reservation?> GetByIdAsync(Guid id)
    {
        return await _context.Reservations.FindAsync(id);
    }

    public async Task AddAsync(Reservation reservation)
    {
        await _context.Reservations.AddAsync(reservation);
        await _context.SaveChangesAsync();
    }

    public async Task<List<Reservation>> GetUnpaidReservationsCloseToEventStart(TimeSpan beforeStart)
    {
        var reservations = await _context.Reservations
            .Include(r => r.Seat)
            .Where(r => r.Order.Payment != null &&
                        r.Order.Payment.PaymentStatus == PaymentStatus.Error && 
                        r.Seat.Event.EventDate <= DateTime.UtcNow.Add(beforeStart) &&
                        r.Seat.Event.EventDate >= DateTime.UtcNow)
            .ToListAsync();

        return reservations;
    }

    public async Task DeleteRangeAsync(IEnumerable<Reservation> reservations)
    {
        _context.Reservations.RemoveRange(reservations);
        await _context.SaveChangesAsync();
    }

    public Task DeleteAsync(Reservation reservation)
    {
        _context.Reservations.Remove(reservation);
        return _context.SaveChangesAsync();
    }
}