using BookingSystem.Domain.Entities;
using BookingSystem.Domain.Repositories;

namespace BookingSystem.Application.UseCases.Resources;

/// <summary>
/// Use Case for retrieving a single resource by ID
/// </summary>
public class GetResourceByIdUseCase
{
    private readonly IResourceRepository _resourceRepository;
    
    public GetResourceByIdUseCase(IResourceRepository resourceRepository)
    {
        _resourceRepository = resourceRepository;
    }
    
    public async Task<Resource?> ExecuteAsync(int id)
    {
        return await _resourceRepository.GetByIdAsync(id);
    }
}
