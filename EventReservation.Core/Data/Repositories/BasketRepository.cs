using EventReservation.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace EventReservation.Core.Data.Repositories;

public class BasketRepository : IBasketRepository
{
    private readonly ApplicationDbContext _context;
    
    public BasketRepository(ApplicationDbContext context)
    {
        _context = context;
    }
    
    public async Task<Basket?> GetBasketAsync(Guid id)
    {
        return await _context.Baskets
            .Include(b => b.Seats)
            .FirstOrDefaultAsync(b => b.Id == id);
    }

    public async Task AddBasketAsync(Basket basket)
    {
       await _context.Baskets.AddAsync(basket);
       await _context.SaveChangesAsync();
    }

    public async Task UpdateBasketAsync(Basket basket)
    {
        _context.Baskets.Update(basket);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteBasketAsync(Basket basket)
    {
        _context.Baskets.Remove(basket);
        await _context.SaveChangesAsync();
    }
}