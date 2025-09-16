using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Columns;
using EventReservation_BE.Data;
using EventReservation_BE.Data.Repositories;
using EventReservation_BE.Enums;
using EventReservation_BE.Models;
using EventReservation_BE.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace EventReservation_BE.Benchmarks;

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
    [Params(1, 5, 10)]
    public int SeatsPerBasket;

    [GlobalSetup]
    public void GlobalSetup()
    {
        var services = new ServiceCollection();

        // 1. Recreate your DI container setup from Program.cs
        var connectionString = "Host=localhost;Port=5433;Database=event-reservation-db;Username=event-reservation;Password=event-reservation;";
        services.AddDbContext<ApplicationDbContext>(options => options.UseNpgsql(connectionString));

        services.AddScoped<IEventRepository, EventRepository>();
        services.AddScoped<IEventService, EventService>();
        services.AddScoped<ISeatRepository, SeatRepository>();
        services.AddScoped<ISeatService, SeatService>();
        services.AddScoped<IReservationRepository, ReservationRepository>();
        services.AddScoped<IReservationService, ReservationService>();
        services.AddScoped<IBasketRepository, BasketRepository>();
        services.AddScoped<IBasketService, BasketService>();
        services.AddScoped<IPaymentRepository, PaymentRepository>();
        services.AddScoped<IPaymentService, PaymentService>(); // Using the real service
        services.AddScoped<IOrderRepository, OrderRepository>();
        services.AddScoped<IOrderService, OrderService>();

        _serviceProvider = services.BuildServiceProvider();

        // 2. Seed the database with initial data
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
            seats.Add(new Seat
            {
                EventId = _mainEventId,
                SeatNumber = i,
                SeatStatus = SeatStatus.FREE
            });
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
        var seatsToReserve = dbContext.Seats
            .Where(s => s.EventId == _mainEventId && s.SeatStatus == SeatStatus.FREE)
            .Take(SeatsPerBasket)
            .ToList();

        if (seatsToReserve.Count < SeatsPerBasket)
        {
            throw new Exception("Not enough free seats in the pool for the benchmark iteration!");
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
}