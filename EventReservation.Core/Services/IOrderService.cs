namespace EventReservation.Core.Services;

public interface IOrderService
{
    Task<Guid> CreateOrderFromBasketAsync(Guid basketId);
    Task<bool> DeleteOrderAsync(Guid id);
}