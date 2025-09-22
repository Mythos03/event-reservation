using EventReservation.Core.Models;

namespace EventReservation.Core.Data.Repositories;


public class PaymentRepository : IPaymentRepository
{
    private readonly ApplicationDbContext _context;
    
    public PaymentRepository(ApplicationDbContext context)
    {
        _context = context;
    }
    

    public async Task AddAsync(Payment? payment)
    {
        await _context.Payments.AddAsync(payment);
    }

    public async Task UpdateAsync(Payment? payment)
    {
        _context.Payments.Update(payment);
        await _context.SaveChangesAsync();
    }

    public async Task<Payment?> GetByIdAsync(Guid id)
    {
        return await _context.Payments.FindAsync(id);
    }

    public async Task DeleteAsync(Payment payment)
    {
        _context.Payments.Remove(payment);
        await _context.SaveChangesAsync();
    }
}