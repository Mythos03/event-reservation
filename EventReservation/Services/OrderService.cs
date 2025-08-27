using EventReservation_BE.Data;
using EventReservation_BE.Data.Repositories;
using EventReservation_BE.Enums;
using EventReservation_BE.Models;

namespace EventReservation_BE.Services;

public class OrderService : IOrderService
    {
        private readonly IBasketRepository _basketRepository;
        private readonly IOrderRepository _orderRepository;
        private readonly IPaymentService _paymentService;
        private readonly ISeatRepository _seatRepository;
        private readonly ApplicationDbContext _context; // For transactions

        public OrderService(
            IBasketRepository basketRepository,
            IOrderRepository orderRepository,
            IPaymentService paymentService,
            ISeatRepository seatRepository,
            ApplicationDbContext context)
        {
            _basketRepository = basketRepository;
            _orderRepository = orderRepository;
            _paymentService = paymentService;
            _seatRepository = seatRepository;
            _context = context;
        }

        public async Task<Guid> CreateOrderFromBasketAsync(Guid basketId)
        {
            var basket = await _basketRepository.GetBasketAsync(basketId);
            if (basket == null || basket.Seats.Count == 0)
            {
                throw new ArgumentException("Basket not found or is empty.", nameof(basketId));
            }
            
            await using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var payment = await _paymentService.CreatePaymentAsync();
                
                var order = new Order
                {
                    OrderDate = DateTime.UtcNow,
                    Payment = payment,
                };
                await _orderRepository.AddAsync(order);
                
                foreach (var seat in basket.Seats)
                {
                    var reservation = new Reservation
                    {
                        ReservationDate = DateTime.UtcNow,
                        SeatId = seat.Id,
                        Order = order
                    };
                    
                    seat.SeatStatus = SeatStatus.RESERVED;
                    seat.BasketId = null;
                }
                
                await _seatRepository.UpdateRangeAsync(basket.Seats);
                
                await _basketRepository.DeleteBasketAsync(basket);
                
                await _context.SaveChangesAsync();
                
                await transaction.CommitAsync();

                return order.Id;
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();
                throw;
            }
        }
    }