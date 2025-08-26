using EventReservation_BE.Models;

namespace EventReservation_BE.Data.Repositories;

public interface IOrderRepository
{
    Task AddAsync(Order order);
}