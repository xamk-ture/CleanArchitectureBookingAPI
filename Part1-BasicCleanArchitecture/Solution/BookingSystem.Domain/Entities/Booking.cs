namespace BookingSystem.Domain.Entities;

public enum BookingStatus
{
    Pending,
    Confirmed,
    Cancelled
}

public class Booking
{
    public int Id { get; set; }
    public int ResourceId { get; set; }
    public string BookedBy { get; set; } = string.Empty;
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public BookingStatus Status { get; set; } = BookingStatus.Confirmed;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    // Navigation property
    public Resource? Resource { get; set; }
    
    /// <summary>
    /// Validates the booking according to business rules
    /// </summary>
    public void Validate()
    {
        if (EndTime <= StartTime)
            throw new InvalidOperationException("End time must be after start time");
            
        if (string.IsNullOrWhiteSpace(BookedBy) || BookedBy.Length < 2)
            throw new InvalidOperationException("BookedBy must be at least 2 characters");
            
        if (StartTime < DateTime.UtcNow)
            throw new InvalidOperationException("Cannot create booking in the past");
            
        var duration = EndTime - StartTime;
        if (duration.TotalHours > 8)
            throw new InvalidOperationException("Booking cannot be longer than 8 hours");
    }
    
    /// <summary>
    /// Confirms the booking
    /// </summary>
    public void Confirm()
    {
        if (Status == BookingStatus.Cancelled)
            throw new InvalidOperationException("Cannot confirm a cancelled booking");
            
        Status = BookingStatus.Confirmed;
    }
    
    /// <summary>
    /// Cancels the booking
    /// </summary>
    public void Cancel()
    {
        if (Status == BookingStatus.Cancelled)
            throw new InvalidOperationException("Booking is already cancelled");
            
        Status = BookingStatus.Cancelled;
    }
}
