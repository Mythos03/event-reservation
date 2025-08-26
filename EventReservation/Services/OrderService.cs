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
        private readonly IReservationRepository _reservationRepository;
        private readonly ISeatRepository _seatRepository;
        private readonly ApplicationDbContext _context; // For transactions

        public OrderService(
            IBasketRepository basketRepository,
            IOrderRepository orderRepository,
            IPaymentService paymentService,
            IReservationRepository reservationRepository,
            ISeatRepository seatRepository,
            ApplicationDbContext context)
        {
            _basketRepository = basketRepository;
            _orderRepository = orderRepository;
            _paymentService = paymentService;
            _reservationRepository = reservationRepository;
            _seatRepository = seatRepository;
            _context = context;
        }

        public async Task<Guid> CreateOrderFromBasketAsync(Guid basketId)
        {
            // Find the basket with its seats
            var basket = await _basketRepository.GetBasketAsync(basketId);
            if (basket == null || basket.Seats.Count == 0)
            {
                throw new ArgumentException("Basket not found or is empty.", nameof(basketId));
            }

            // Start a database transaction
            await using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                // 1. Create a Payment
                var payment = await _paymentService.CreatePaymentAsync();

                // 2. Create the Order
                var order = new Order
                {
                    OrderDate = DateTime.UtcNow,
                    Payment = payment,
                };
                await _orderRepository.AddAsync(order);

                // 3. Create Reservations and update seats
                foreach (var seat in basket.Seats)
                {
                    var reservation = new Reservation
                    {
                        ReservationDate = DateTime.UtcNow,
                        SeatId = seat.Id,
                        Order = order
                    };
                    
                    // Update seat status
                    seat.SeatStatus = SeatStatus.RESERVED;
                    seat.BasketId = null;
                }
                
                // Tell EF to track the seat updates
                await _seatRepository.UpdateRangeAsync(basket.Seats);
                
                // 4. Delete the basket
                await _basketRepository.DeleteBasketAsync(basket);

                // 5. Save all changes within the transaction
                await _context.SaveChangesAsync();
                
                // 6. Commit the transaction
                await transaction.CommitAsync();

                return order.Id;
            }
            catch (Exception)
            {
                // If anything fails, roll back all changes
                await transaction.RollbackAsync();
                throw; // Re-throw the exception to be handled by the controller
            }
        }
    }