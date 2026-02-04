using BookingSystem.Domain.Entities;

namespace BookingSystem.Domain.Repositories;

/// <summary>
/// Repository interface for Booking entity
/// </summary>
public interface IBookingRepository
{
    Task<List<Booking>> GetAllAsync();
    Task<Booking?> GetByIdAsync(int id);
    Task<List<Booking>> GetByResourceIdAsync(int resourceId);
    Task<Booking> AddAsync(Booking booking);
    Task<Booking> UpdateAsync(Booking booking);
    Task DeleteAsync(int id);
    
    /// <summary>
    /// Checks if there's an overlapping booking for the given resource and time period
    /// </summary>
    /// <param name="resourceId">Resource ID to check</param>
    /// <param name="startTime">Start time of the booking</param>
    /// <param name="endTime">End time of the booking</param>
    /// <param name="excludeBookingId">Optional booking ID to exclude (for updates)</param>
    /// <returns>True if overlap exists, false otherwise</returns>
    Task<bool> HasOverlappingBookingAsync(
        int resourceId, 
        DateTime startTime, 
        DateTime endTime, 
        int? excludeBookingId = null);
}
