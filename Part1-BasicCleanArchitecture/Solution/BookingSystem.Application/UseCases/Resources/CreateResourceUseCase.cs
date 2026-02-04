using BookingSystem.Domain.Entities;
using BookingSystem.Domain.Repositories;

namespace BookingSystem.Application.UseCases.Resources;

/// <summary>
/// Use Case for creating a new resource
/// </summary>
public class CreateResourceUseCase
{
    private readonly IResourceRepository _resourceRepository;
    
    public CreateResourceUseCase(IResourceRepository resourceRepository)
    {
        _resourceRepository = resourceRepository;
    }
    
    public async Task<Resource> ExecuteAsync(Resource resource)
    {
        // Validate
        if (string.IsNullOrWhiteSpace(resource.Name))
            throw new InvalidOperationException("Resource name is required");
            
        return await _resourceRepository.AddAsync(resource);
    }
}
