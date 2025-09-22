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
    // --- Corrected Field Initializations ---
    private ServiceProvider _serviceProvider = null!;
    private Guid _mainEventId; // Guid is a value type and cannot be null
    private List<Guid> _seatIds = null!;
    private IOrderService _orderService = null!;
    private Guid _basketId;

    [Params(1, 5, 10)]
    public int SeatsPerBasket;

    [GlobalSetup]
    public void GlobalSetup()
    {
        var config = new ConfigurationBuilder()
            .AddJsonFile("appsettings.json")
            .Build();

        var services = new ServiceCollection();
        services.AddInfrastructure(config);
        services.AddScoped<IPaymentService, FakePaymentService>(); 

        _serviceProvider = services.BuildServiceProvider();

        using var scope = _serviceProvider.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        dbContext.Database.EnsureDeleted();
        dbContext.Database.EnsureCreated();

        var testEvent = new Event { Name = "Benchmark Concert", EventDate = DateTime.UtcNow.AddDays(30) };
        dbContext.Events.Add(testEvent);
        _mainEventId = testEvent.Id;

        var seats = new List<Seat>();
        for (int i = 1; i <= 500; i++)
        {
            seats.Add(new Seat { EventId = _mainEventId, SeatNumber = i, SeatStatus = SeatStatus.FREE });
        }
        dbContext.Seats.AddRange(seats);
        dbContext.SaveChanges();

        _seatIds = seats.Select(s => s.Id).ToList();
    }

    [IterationSetup]
    public void IterationSetup()
    {
        using var scope = _serviceProvider.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        var basket = new Basket { BasketCreationDate = DateTime.UtcNow };
        dbContext.Baskets.Add(basket);
        dbContext.SaveChanges();
        _basketId = basket.Id;

        var seatsToReserve = dbContext.Seats
            .Where(s => s.EventId == _mainEventId && s.SeatStatus == SeatStatus.FREE)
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
        _serviceProvider.Dispose();
    }
}

// Moved FakePaymentService outside the main class for better organization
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