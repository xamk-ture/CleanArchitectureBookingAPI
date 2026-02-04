namespace BookingSystem.Domain.Entities;

public enum ResourceType
{
    Room,
    Equipment
}

public class Resource
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public ResourceType Type { get; set; }
    public string? Description { get; set; }
    public bool IsAvailable { get; set; } = true;
}
