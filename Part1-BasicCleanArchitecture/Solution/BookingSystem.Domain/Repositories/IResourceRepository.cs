using BookingSystem.Domain.Entities;

namespace BookingSystem.Domain.Repositories;

/// <summary>
/// Repository interface for Resource entity
/// </summary>
public interface IResourceRepository
{
    Task<List<Resource>> GetAllAsync();
    Task<Resource?> GetByIdAsync(int id);
    Task<Resource> AddAsync(Resource resource);
    Task<Resource> UpdateAsync(Resource resource);
    Task DeleteAsync(int id);
}
