using BookingSystem.Domain.Repositories;

namespace BookingSystem.Application.UseCases.Bookings;

/// <summary>
/// Use Case for cancelling a booking
/// </summary>
public class CancelBookingUseCase
{
    private readonly IBookingRepository _bookingRepository;
    
    public CancelBookingUseCase(IBookingRepository bookingRepository)
    {
        _bookingRepository = bookingRepository;
    }
    
    public async Task ExecuteAsync(int id)
    {
        var booking = await _bookingRepository.GetByIdAsync(id);
        if (booking == null)
            throw new InvalidOperationException($"Booking {id} not found");
        
        // Use domain logic to cancel
        booking.Cancel();
        
        await _bookingRepository.UpdateAsync(booking);
    }
}
