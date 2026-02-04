using BookingSystem.Domain.Entities;
using BookingSystem.Domain.Repositories;

namespace BookingSystem.Application.UseCases.Bookings;

/// <summary>
/// Use Case for retrieving a single booking by ID
/// </summary>
public class GetBookingByIdUseCase
{
    private readonly IBookingRepository _bookingRepository;
    
    public GetBookingByIdUseCase(IBookingRepository bookingRepository)
    {
        _bookingRepository = bookingRepository;
    }
    
    public async Task<Booking?> ExecuteAsync(int id)
    {
        return await _bookingRepository.GetByIdAsync(id);
    }
}
