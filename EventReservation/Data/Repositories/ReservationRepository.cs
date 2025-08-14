using EventReservation_BE.Models;
using Microsoft.EntityFrameworkCore;

namespace EventReservation_BE.Data.Repositories;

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
}