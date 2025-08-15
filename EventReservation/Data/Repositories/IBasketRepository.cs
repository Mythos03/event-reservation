using EventReservation_BE.Models;

namespace EventReservation_BE.Data.Repositories;

public interface IBasketRepository
{
    Task<Basket?> GetBasketAsync(Guid id);
    
    Task AddBasketAsync(Basket basket);
    
    Task UpdateBasketAsync(Basket basket);
    
    Task DeleteBasketAsync(Basket basket);
}