namespace EventReservation_BE.Services;

public interface IOrderService
{
    Task<Guid> CreateOrderFromBasketAsync(Guid basketId);
    Task<bool> DeleteOrderAsync(Guid id);
}