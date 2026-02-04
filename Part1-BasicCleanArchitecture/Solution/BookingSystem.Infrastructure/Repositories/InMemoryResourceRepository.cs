using BookingSystem.Domain.Entities;
using BookingSystem.Domain.Repositories;

namespace BookingSystem.Infrastructure.Repositories;

/// <summary>
/// In-memory implementation of IResourceRepository (for development/testing)
/// </summary>
public class InMemoryResourceRepository : IResourceRepository
{
    private readonly List<Resource> _resources = new();
    private int _nextId = 1;
    
    public InMemoryResourceRepository()
    {
        // Seed initial data
        _resources.Add(new Resource 
        { 
            Id = _nextId++, 
            Name = "Kokoushuone A", 
            Type = ResourceType.Room,
            Description = "Iso kokoushuone, 12 henkilöä",
            IsAvailable = true
        });
        _resources.Add(new Resource 
        { 
            Id = _nextId++, 
            Name = "Kokoushuone B", 
            Type = ResourceType.Room,
            Description = "Pieni kokoushuone, 4 henkilöä",
            IsAvailable = true
        });
        _resources.Add(new Resource 
        { 
            Id = _nextId++, 
            Name = "Kannettava 1", 
            Type = ResourceType.Equipment,
            Description = "Dell Latitude 5530",
            IsAvailable = true
        });
        _resources.Add(new Resource 
        { 
            Id = _nextId++, 
            Name = "Projektori 1", 
            Type = ResourceType.Equipment,
            Description = "Epson EB-2250U",
            IsAvailable = true
        });
    }
    
    public Task<List<Resource>> GetAllAsync()
    {
        return Task.FromResult(_resources.ToList());
    }
    
    public Task<Resource?> GetByIdAsync(int id)
    {
        var resource = _resources.FirstOrDefault(r => r.Id == id);
        return Task.FromResult(resource);
    }
    
    public Task<Resource> AddAsync(Resource resource)
    {
        resource.Id = _nextId++;
        _resources.Add(resource);
        return Task.FromResult(resource);
    }
    
    public Task<Resource> UpdateAsync(Resource resource)
    {
        var existing = _resources.FirstOrDefault(r => r.Id == resource.Id);
        if (existing == null)
            throw new InvalidOperationException($"Resource {resource.Id} not found");
            
        existing.Name = resource.Name;
        existing.Type = resource.Type;
        existing.Description = resource.Description;
        existing.IsAvailable = resource.IsAvailable;
        
        return Task.FromResult(existing);
    }
    
    public Task DeleteAsync(int id)
    {
        var resource = _resources.FirstOrDefault(r => r.Id == id);
        if (resource != null)
            _resources.Remove(resource);
            
        return Task.CompletedTask;
    }
}
