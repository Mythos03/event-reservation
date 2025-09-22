// In: EventReservation.BE/DependencyInjection.cs

using EventReservation.Core.Data;
using EventReservation.Core.Data.Repositories;
using EventReservation.Core.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace EventReservation.Core;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services, 
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection");
        services.AddDbContext<ApplicationDbContext>(options => 
            options.UseNpgsql(connectionString));
        
        services.AddScoped<IEventRepository, EventRepository>();
        services.AddScoped<ISeatRepository, SeatRepository>();
        services.AddScoped<IReservationRepository, ReservationRepository>();
        services.AddScoped<IBasketRepository, BasketRepository>();
        services.AddScoped<IPaymentRepository, PaymentRepository>();
        services.AddScoped<IOrderRepository, OrderRepository>();
        services.AddScoped<IEventService, EventService>();
        services.AddScoped<ISeatService, SeatService>();
        services.AddScoped<IReservationService, ReservationService>();
        services.AddScoped<IBasketService, BasketService>();
        services.AddScoped<IPaymentService, PaymentService>();
        services.AddScoped<IOrderService, OrderService>();

        return services;
    }
}