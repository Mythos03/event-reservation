using EventReservation_BE.Models;
using Microsoft.EntityFrameworkCore;

namespace EventReservation_BE.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {}
    
    public DbSet<Event> Events { get; set; }
    
    public DbSet<Seat> Seats { get; set; }
    
    public DbSet<Reservation> Reservations { get; set; }
    
    public DbSet<Basket> Baskets { get; set; }
    
    public DbSet<Payment?> Payments { get; set; }
    
    public DbSet<Order> Orders { get; set; }
}