using BookingSystem.Domain.Entities;
using BookingSystem.Domain.Repositories;

namespace BookingSystem.Application.UseCases.Bookings;

/// <summary>
/// Use Case for creating a new booking
/// </summary>
public class CreateBookingUseCase
{
    private readonly IBookingRepository _bookingRepository;
    private readonly IResourceRepository _resourceRepository;
    
    public CreateBookingUseCase(
        IBookingRepository bookingRepository,
        IResourceRepository resourceRepository)
    {
        _bookingRepository = bookingRepository;
        _resourceRepository = resourceRepository;
    }
    
    public async Task<Booking> ExecuteAsync(Booking booking)
    {
        // Validate booking (business rules in Domain)
        booking.Validate();
        
        // Check if resource exists and is available
        var resource = await _resourceRepository.GetByIdAsync(booking.ResourceId);
        if (resource == null)
            throw new InvalidOperationException($"Resource {booking.ResourceId} not found");
            
        if (!resource.IsAvailable)
            throw new InvalidOperationException($"Resource {resource.Name} is not available");
        
        // Check for overlapping bookings (critical business rule)
        bool hasOverlap = await _bookingRepository.HasOverlappingBookingAsync(
            booking.ResourceId,
            booking.StartTime,
            booking.EndTime);
            
        if (hasOverlap)
            throw new InvalidOperationException(
                $"Resource {resource.Name} is already booked for the specified time period");
        
        // Create booking
        booking.Status = BookingStatus.Confirmed;
        booking.CreatedAt = DateTime.UtcNow;
        
        return await _bookingRepository.AddAsync(booking);
    }
}
