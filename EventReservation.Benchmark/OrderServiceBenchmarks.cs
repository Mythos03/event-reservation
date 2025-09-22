using BenchmarkDotNet.Attributes;
using EventReservation.Core;
using EventReservation.Core.Data;
using EventReservation.Core.DTOs;
using EventReservation.Core.Enums;
using EventReservation.Core.Models;
using EventReservation.Core.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace EventReservation.Benchmark;

[MemoryDiagnoser]
[MinColumn, MaxColumn, MeanColumn, MedianColumn]
public class OrderServiceBenchmarks
{
    private ServiceProvider _serviceProvider;
    private Guid _mainEventId;
    private List<Guid> _seatIds;

    // These are set in IterationSetup for each run
    private IOrderService _orderService;
    private Guid _basketId;

    // The number of seats to include in each test order
    [Params(1, 5, 10)] public int SeatsPerBasket;

    [GlobalSetup]
    public void GlobalSetup()
    {
        // 1. Set up configuration to read from appsettings.json
        var config = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build();

        // 2. Use the shared AddInfrastructure method for consistent DI setup
        var services = new ServiceCollection();
        services.AddInfrastructure(config);

        // Add any fakes or mocks needed for the benchmark
        services.AddScoped<IPaymentService, FakePaymentService>();

        _serviceProvider = services.BuildServiceProvider();

        // 3. Seed the database with initial data
        using var scope = _serviceProvider.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        // Ensure a clean slate for the benchmark run
        dbContext.Database.EnsureDeleted();
        dbContext.Database.EnsureCreated();

        // Create one Event for all tests to use
        var testEvent = new Event { Name = "Benchmark Concert", EventDate = DateTime.UtcNow.AddDays(30) };
        dbContext.Events.Add(testEvent);
        _mainEventId = testEvent.Id;

        // Create a pool of 500 seats for the event
        var seats = new List<Seat>();
        for (int i = 1; i <= 500; i++)
        {
            seats.Add(new Seat { EventId = _mainEventId, SeatNumber = i, SeatStatus = SeatStatus.FREE });
        }

        dbContext.Seats.AddRange(seats);
        dbContext.SaveChanges();

        // Store the IDs for use in each iteration
        _seatIds = seats.Select(s => s.Id).ToList();
    }

    // This runs before EACH benchmark iteration
    [IterationSetup]
    public void IterationSetup()
    {
        var scope = _serviceProvider.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        // Create a new basket
        var basket = new Basket { BasketCreationDate = DateTime.UtcNow };
        dbContext.Baskets.Add(basket);
        dbContext.SaveChanges();
        _basketId = basket.Id;

        // Find available seats and add them to the basket
        var seatsToReserve = dbContext.Seats.Where(s => s.EventId == _mainEventId && s.SeatStatus == SeatStatus.FREE)
            .Take(SeatsPerBasket)
            .ToList();

        if (seatsToReserve.Count < SeatsPerBasket)
        {
            throw new InvalidOperationException("Not enough free seats in the pool for the benchmark iteration!");
        }

        foreach (var seat in seatsToReserve)
        {
            seat.SeatStatus = SeatStatus.IN_BASKET;
            seat.BasketId = _basketId;
        }

        dbContext.SaveChanges();

        // Resolve a fresh service instance for this iteration
        _orderService = scope.ServiceProvider.GetRequiredService<IOrderService>();
    }

    [Benchmark]
    public async Task CreateOrderFromBasketAsync()
    {
        await _orderService.CreateOrderFromBasketAsync(_basketId);
    }

    [GlobalCleanup]
    public void GlobalCleanup()
    {
        // Clean up the service provider
        _serviceProvider.Dispose();
    }

    public class FakePaymentService : IPaymentService
    {
        public Task<Payment> CreatePaymentAsync()
        {
            return Task.FromResult(new Payment
            {
                Id = Guid.NewGuid(), PaymentStatus = PaymentStatus.Successful, PaymentDate = DateTime.UtcNow
            });
        }

        public Task UpdatePaymentAsync(PaymentRequestDto requestDto, Guid paymentId) => Task.CompletedTask;
        public Task<Payment?> GetByIdAsync(Guid id) => Task.FromResult<Payment?>(null);
        public Task DeletePaymentAsync(Guid id) => Task.CompletedTask;
    }
}