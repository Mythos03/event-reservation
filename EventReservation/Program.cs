using EventReservation.Core;
using EventReservation.Core.Data;
using TickerQ.DependencyInjection;
using TickerQ.DependencyInjection.Hosting;
using TickerQ.EntityFrameworkCore.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddTickerQ(options =>
    {
        options.AddOperationalStore<ApplicationDbContext>(efOpt =>
        {
            efOpt.UseModelCustomizerForMigrations();
            efOpt.CancelMissedTickersOnAppStart();
        });
    }
);

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
TickerQHostExtensions.UseTickerQ(app);

app.MapControllers();

app.Run();