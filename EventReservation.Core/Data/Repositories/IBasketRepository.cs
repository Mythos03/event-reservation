using EventReservation.Core.Models;

namespace EventReservation.Core.Data.Repositories;

public interface IBasketRepository
{
    Task<Basket?> GetBasketAsync(Guid id);
    
    Task AddBasketAsync(Basket basket);
    
    Task UpdateBasketAsync(Basket basket);
    
    Task DeleteBasketAsync(Basket basket);
}