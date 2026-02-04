using BookingSystem.Domain.Entities;
using BookingSystem.Domain.Repositories;

namespace BookingSystem.Application.UseCases.Bookings;

/// <summary>
/// Use Case for retrieving all bookings
/// </summary>
public class GetBookingsUseCase
{
    private readonly IBookingRepository _bookingRepository;
    
    public GetBookingsUseCase(IBookingRepository bookingRepository)
    {
        _bookingRepository = bookingRepository;
    }
    
    public async Task<List<Booking>> ExecuteAsync()
    {
        return await _bookingRepository.GetAllAsync();
    }
}
