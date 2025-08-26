using EventReservation_BE.Models;

namespace EventReservation_BE.Data.Repositories;


public class PaymentRepository : IPaymentRepository
{
    private readonly ApplicationDbContext _context;
    
    public PaymentRepository(ApplicationDbContext context)
    {
        _context = context;
    }
    
    public Task<IEnumerable<Payment>> GetAllByReservationIdAsync()
    {
        throw new NotImplementedException();
    }

    public async Task AddAsync(Payment payment)
    {
        await _context.Payments.AddAsync(payment);
    }
}