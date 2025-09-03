using EventReservation_BE.Data.Repositories;
using EventReservation_BE.Enums;
using EventReservation_BE.Models;
using TickerQ.Utilities.Base;
using TickerQ.Utilities.Models;

namespace EventReservation_BE.Tickers;

public class FreeSeatsIfPaymentNotValid
{
    private readonly IReservationRepository _reservationRepository;
    private readonly ISeatRepository _seatRepository;
    public FreeSeatsIfPaymentNotValid(
        IReservationRepository reservationRepository, 
        ISeatRepository seatRepository)
    {
        _reservationRepository = reservationRepository;
        _seatRepository = seatRepository;
    }
    
    [TickerFunction("FreeSeatsIfPaymentNotValid", "* * * * *")]
    public async Task RunAsync(TickerFunctionContext<string> ctx)
    {
        var twoHours = TimeSpan.FromMinutes(2);
        
        List<Reservation> reservations = await _reservationRepository.GetUnpaidReservationsCloseToEventStart(twoHours);

        if (!reservations.Any()) return;

        foreach (var res in reservations)
        {
            res.Seat.SeatStatus = SeatStatus.FREE;
        }

        await _seatRepository.UpdateRangeAsync(reservations.Select(r => r.Seat));
        await _reservationRepository.DeleteRangeAsync(reservations);
        
    }
}
