using EventReservation_BE.Data.Repositories;
using EventReservation_BE.DTOs;
using EventReservation_BE.Enums;
using EventReservation_BE.Mappers;
using EventReservation_BE.Models;

namespace EventReservation_BE.Services;

public class BasketService : IBasketService
{
    private readonly IBasketRepository _basketRepository;
    private readonly ISeatService _seatService;
    private readonly IReservationService _reservationService;
    
    public BasketService(IBasketRepository basketRepository, ISeatService seatService, IReservationService reservationService)
    {
        _basketRepository = basketRepository;
        _seatService = seatService;
        _reservationService = reservationService;
    }
    
    public async Task<BasketResponseDto?> GetBasketAsync(Guid id)
    {
        var resBasket = await _basketRepository.GetBasketAsync(id);
        return resBasket == null ? null : BasketMapper.MapToBasketResponseDto(resBasket);
    }

    public async Task<BasketResponseDto> CreateBasketAsync(BasketRequestDto basketRequestDto)
    {
        var newBasket = BasketMapper.MapToBasket(basketRequestDto);
        
        var seats = new List<Seat>();

        foreach (var seatId in basketRequestDto.SeatIds)
        {
            var seat = await _seatService.GetByIdAsync(seatId);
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
        
        return BasketMapper.MapToBasketResponseDto(newBasket);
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
            var seat = await _seatService.GetByIdAsync(seatId);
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

    public async Task<List<ReservationResponseDto>> ReserveSeatsInBasket(Guid basketId)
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
    }
}