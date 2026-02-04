using BookingSystem.Domain.Entities;
using BookingSystem.Domain.Repositories;

namespace BookingSystem.Infrastructure.Repositories;

/// <summary>
/// In-memory implementation of IBookingRepository (for development/testing)
/// </summary>
public class InMemoryBookingRepository : IBookingRepository
{
    private readonly List<Booking> _bookings = new();
    private int _nextId = 1;
    
    public Task<List<Booking>> GetAllAsync()
    {
        return Task.FromResult(_bookings.ToList());
    }
    
    public Task<Booking?> GetByIdAsync(int id)
    {
        var booking = _bookings.FirstOrDefault(b => b.Id == id);
        return Task.FromResult(booking);
    }
    
    public Task<List<Booking>> GetByResourceIdAsync(int resourceId)
    {
        var bookings = _bookings
            .Where(b => b.ResourceId == resourceId)
            .ToList();
        return Task.FromResult(bookings);
    }
    
    public Task<Booking> AddAsync(Booking booking)
    {
        booking.Id = _nextId++;
        booking.CreatedAt = DateTime.UtcNow;
        _bookings.Add(booking);
        return Task.FromResult(booking);
    }
    
    public Task<Booking> UpdateAsync(Booking booking)
    {
        var existing = _bookings.FirstOrDefault(b => b.Id == booking.Id);
        if (existing == null)
            throw new InvalidOperationException($"Booking {booking.Id} not found");
            
        existing.ResourceId = booking.ResourceId;
        existing.BookedBy = booking.BookedBy;
        existing.StartTime = booking.StartTime;
        existing.EndTime = booking.EndTime;
        existing.Status = booking.Status;
        
        return Task.FromResult(existing);
    }
    
    public Task DeleteAsync(int id)
    {
        var booking = _bookings.FirstOrDefault(b => b.Id == id);
        if (booking != null)
            _bookings.Remove(booking);
            
        return Task.CompletedTask;
    }
    
    /// <summary>
    /// Checks if there's an overlapping booking for the specified resource and time period
    /// Two time periods overlap if: (newStart < existingEnd) AND (newEnd > existingStart)
    /// </summary>
    public Task<bool> HasOverlappingBookingAsync(
        int resourceId, 
        DateTime startTime, 
        DateTime endTime, 
        int? excludeBookingId = null)
    {
        var hasOverlap = _bookings.Any(b =>
            b.ResourceId == resourceId &&
            b.Status != BookingStatus.Cancelled && // Ignore cancelled bookings
            (!excludeBookingId.HasValue || b.Id != excludeBookingId.Value) && // Exclude specific booking (for updates)
            startTime < b.EndTime && // New start is before existing end
            endTime > b.StartTime    // New end is after existing start
        );
        
        return Task.FromResult(hasOverlap);
    }
}
