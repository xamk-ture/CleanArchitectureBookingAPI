using BookingSystem.Domain.Entities;
using BookingSystem.Domain.Repositories;

namespace BookingSystem.Application.UseCases.Resources;

/// <summary>
/// Use Case for retrieving all resources
/// </summary>
public class GetResourcesUseCase
{
    private readonly IResourceRepository _resourceRepository;
    
    public GetResourcesUseCase(IResourceRepository resourceRepository)
    {
        _resourceRepository = resourceRepository;
    }
    
    public async Task<List<Resource>> ExecuteAsync()
    {
        return await _resourceRepository.GetAllAsync();
    }
}
