using EventReservation.Core.Enums;
using EventReservation.Core.Models;
using EventReservation.Core.Services;
using TickerQ.Utilities.Base;
using TickerQ.Utilities.Models;

namespace EventReservation.Core.Tickers;

public class FreeSeatsInBasketTicker
{
    private readonly ISeatService _seatService;
    private readonly IBasketService _basketService;

    public FreeSeatsInBasketTicker(ISeatService seatService, IBasketService basketService)
    {
        _seatService = seatService;
        _basketService = basketService;
    }

    [TickerFunction(functionName: "FreeSeatsInBasket")]
    public async Task Process(TickerFunctionContext<Guid> context, CancellationToken ct)
    {
        var basketId = context.Request;

        var basketDto = await _basketService.GetBasketAsync(basketId);
        if (basketDto is null) return;
        
        var expired = basketDto.BasketCreationDate.AddMinutes(10) <= DateTime.UtcNow;
        if (!expired) return;

        var seatIdsToUpdate = basketDto.Seats
            .Where(s => s.SeatStatus == SeatStatus.IN_BASKET)
            .Select(s => s.Id)
            .ToList();
        if (seatIdsToUpdate.Count == 0) return;

        var entities = new List<Seat>(seatIdsToUpdate.Count);
        foreach (var seatId in seatIdsToUpdate)
        {
            var seat = await _seatService.GetSeatEntityByIdAsync(seatId);
            if (seat == null) continue;
            seat.SeatStatus = SeatStatus.FREE;
            entities.Add(seat);
        }

        if (entities.Count != 0)
            await _seatService.UpdateRangeAsync(entities);
    }
}
