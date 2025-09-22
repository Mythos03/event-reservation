using EventReservation.Core.Data.Repositories;
using EventReservation.Core.DTOs;
using EventReservation.Core.Enums;
using EventReservation.Core.Mappers;
using EventReservation.Core.Models;
using EventReservation.Core.DTOs;
using TickerQ.Utilities;
using TickerQ.Utilities.Interfaces.Managers;
using TickerQ.Utilities.Models.Ticker;

namespace EventReservation.Core.Services;

public class BasketService : IBasketService
{
    private readonly IBasketRepository _basketRepository;
    private readonly ISeatService _seatService;
    private readonly IReservationService _reservationService;
    private readonly ITimeTickerManager<TimeTicker> _timeTickerManager;
    
    public BasketService(IBasketRepository basketRepository, ISeatService seatService, IReservationService reservationService, ITimeTickerManager<TimeTicker> timeTickerManager)
    {
        _basketRepository = basketRepository;
        _seatService = seatService;
        _reservationService = reservationService;
        _timeTickerManager = timeTickerManager;
    }
    
    public async Task<BasketResponseDto?> GetBasketAsync(Guid id)
    {
        var resBasket = await _basketRepository.GetBasketAsync(id);
        return resBasket == null ? null : BasketMapper.MapBasketToBasketResponseDto(resBasket);
    }

    public async Task<BasketResponseDto> CreateBasketAsync(BasketRequestDto basketRequestDto)
    {
        var newBasket = BasketMapper.MapBasketRequestDtoToBasket(basketRequestDto);
        
        var seats = new List<Seat>();

        foreach (var seatId in basketRequestDto.SeatIds)
        {
            var seat = await _seatService.GetSeatEntityByIdAsync(seatId);
            if (seat == null)
            {
                continue;
            }
            seat.BasketId = newBasket.Id;
            seat.SeatStatus = SeatStatus.IN_BASKET;
            seats.Add(seat);
        }
        
        newBasket.Seats = seats;

        await _basketRepository.AddBasketAsync(newBasket);
        
        await _seatService.UpdateRangeAsync(seats);
        
        await _timeTickerManager.AddAsync(new TimeTicker
        {
            Function = "FreeSeatsInBasket",
            ExecutionTime = DateTime.UtcNow.AddMinutes(10),
            Request = TickerHelper.CreateTickerRequest<Guid>(newBasket.Id),
            Retries = 0,
            RetryIntervals = []
        });
        
        return BasketMapper.MapBasketToBasketResponseDto(newBasket);
    }

    public async Task AddSeatsToBasketAsync(AddSeatsToBasketDto addSeatsToBasketDto)
    {
        var basket = await _basketRepository.GetBasketAsync(addSeatsToBasketDto.BasketId);

        if (basket == null)
        {
            throw new ArgumentException("Basket not found", nameof(addSeatsToBasketDto.BasketId));
        }

        foreach (var seatId in addSeatsToBasketDto.SeatIds)
        {
            var seat = await _seatService.GetSeatEntityByIdAsync(seatId);
            if (seat == null)
            {
                continue;
            }
            
            seat.SeatStatus = SeatStatus.IN_BASKET;
            await _seatService.UpdateAsync(seat);
            
            basket.Seats.Add(seat);
        }
        await _basketRepository.UpdateBasketAsync(basket);
    }

    /*public async Task<List<ReservationResponseDto>> ReserveSeatsInBasket(Guid basketId)
    {
        var basket = await _basketRepository.GetBasketAsync(basketId);

        if (basket == null)
        {
            throw new ArgumentException("Basket not found", nameof(basketId));
        }

        var createdReservations = new List<ReservationResponseDto>();
        
        var seatsToReserve = basket.Seats.ToList();

        foreach (var seat in seatsToReserve)
        {
            var reservationRequest = new ReservationRequestDto
            {
                SeatId = seat.Id,
            };
            
            var newReservation = await _reservationService.CreateReservationAsync(reservationRequest);
            createdReservations.Add(newReservation);
            
            seat.BasketId = null;
            seat.SeatStatus = SeatStatus.RESERVED;
            await _seatService.UpdateAsync(seat);
        }
        
        await _basketRepository.DeleteBasketAsync(basket);

        return createdReservations;
    }*/
}