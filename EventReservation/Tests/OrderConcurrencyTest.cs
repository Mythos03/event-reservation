using Microsoft.EntityFrameworkCore;
using Xunit;
using Xunit.Abstractions;
using Microsoft.Extensions.Configuration;
using EventReservation_BE.Data;
using EventReservation_BE.Models;
using EventReservation_BE.Enums;
using EventReservation_BE.Services;
using EventReservation_BE.Data.Repositories;
using EventReservation_BE.DTOs;

namespace EventReservation_BE.Tests
{
    public class OrderConcurrencyTests
    {
        private readonly ITestOutputHelper _testOutputHelper;
        private readonly DbContextOptions<ApplicationDbContext> _options;

        public OrderConcurrencyTests(ITestOutputHelper testOutputHelper)
        {
            _testOutputHelper = testOutputHelper;
            
            var config = new ConfigurationBuilder()
                .AddJsonFile("appsettings.json")
                .Build();

            var connectionString = config.GetConnectionString("DefaultConnection");
            if (string.IsNullOrEmpty(connectionString))
            {
                throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
            }

            _options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseNpgsql(connectionString)
                .Options;
        }

        [Fact]
        public async Task OnlyOneOrderShouldSucceed_WhenMultipleClientsReserveSameSeat()
        {
            var parentEvent = new Event 
            { 
                Id = Guid.NewGuid(),
                Name = "Test Concurrency Event",
                Description = "This is a test event for concurrency testing.",
                EventDate = DateTime.UtcNow,
                EventCreationDate = DateTime.UtcNow,
            };
            var seat = new Seat { SeatNumber = 999, SeatStatus = SeatStatus.FREE, Event = parentEvent };
            var basket = new Basket { Seats = new List<Seat> { seat } };

            await using (var setupContext = new ApplicationDbContext(_options))
            {
                setupContext.Events.Add(parentEvent);
                setupContext.Seats.Add(seat);
                setupContext.Baskets.Add(basket);
                await setupContext.SaveChangesAsync();
                _testOutputHelper.WriteLine($"Setup complete. Created Seat ID: {seat.Id}, Basket ID: {basket.Id}");
            }

            try
            {
                var tasks = Enumerable.Range(1, 5).Select(clientId =>
                    AttemptToPlaceOrder(clientId, basket.Id)
                ).ToList();

                var results = await Task.WhenAll(tasks);
                
                _testOutputHelper.WriteLine("\n--- Test Run Summary ---");
                foreach (var r in results)
                {
                    string exceptionType = r.Exception?.GetType().Name ?? "None";
                    _testOutputHelper.WriteLine($"Client {r.ClientId}: Success = {r.Success}, Exception = {exceptionType}");
                }
                _testOutputHelper.WriteLine("------------------------\n");

                
                var successfulTasks = results.Count(r => r.Success);
                Assert.Equal(1, successfulTasks);
                
                var failedTasks = results.Where(r => !r.Success).ToList();
                Assert.Equal(4, failedTasks.Count);
                
                Assert.All(failedTasks, result => Assert.IsAssignableFrom<DbUpdateException>(result.Exception));
                _testOutputHelper.WriteLine("Assertions passed: 1 success, 4 specific failures as expected.");
            }
            finally
            {
                await using (var cleanupContext = new ApplicationDbContext(_options))
                {
                    var dbBasket = await cleanupContext.Baskets.Include(b => b.Seats).FirstOrDefaultAsync(b => b.Id == basket.Id);
                    if (dbBasket != null)
                    {
                        cleanupContext.Seats.RemoveRange(dbBasket.Seats);
                        cleanupContext.Baskets.Remove(dbBasket);
                    }
                    
                    var dbEvent = await cleanupContext.Events.FindAsync(parentEvent.Id);
                    if (dbEvent != null)
                    {
                        cleanupContext.Events.Remove(dbEvent);
                    }
                    await cleanupContext.SaveChangesAsync();
                    _testOutputHelper.WriteLine($"Cleanup complete. Removed Event, Seat, and Basket.");
                }
            }
        }
        
        private async Task<(int ClientId, bool Success, Exception? Exception)> AttemptToPlaceOrder(int clientId, Guid basketId)
        {
            try
            {
                await using var ctx = new ApplicationDbContext(_options);

                var seatRepo = new SeatRepository(ctx);
                var orderRepo = new OrderRepository(ctx);
                var basketRepo = new BasketRepository(ctx);
                var paymentService = new FakePaymentService();

                var orderService = new OrderService(basketRepo, orderRepo, paymentService, seatRepo, ctx);

                await orderService.CreateOrderFromBasketAsync(basketId);

                return (clientId, true, null);
            }
            catch (DbUpdateException ex)
            {
                return (clientId, false, ex);
            }
            catch (Exception ex)
            {
                return (clientId, false, ex);
            }
        }
    }
    
    public class FakePaymentService : IPaymentService
    {
        public Task<Payment> CreatePaymentAsync()
        {
            return Task.FromResult(new Payment
            {
                Id = Guid.NewGuid(),
                PaymentStatus = PaymentStatus.Successful,
                PaymentDate = DateTime.UtcNow
            });
        }
        public Task UpdatePaymentAsync(PaymentRequestDto requestDto, Guid paymentId) => Task.CompletedTask;
        public Task<Payment?> GetByIdAsync(Guid id) => Task.FromResult<Payment?>(null);
        public Task DeletePaymentAsync(Guid id) => Task.CompletedTask;
    }
}