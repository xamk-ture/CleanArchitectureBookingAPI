using BookingSystem.Application.UseCases.Resources;
using BookingSystem.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace BookingSystem.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ResourcesController : ControllerBase
{
    private readonly CreateResourceUseCase _createResourceUseCase;
    private readonly GetResourcesUseCase _getResourcesUseCase;
    private readonly GetResourceByIdUseCase _getResourceByIdUseCase;
    
    public ResourcesController(
        CreateResourceUseCase createResourceUseCase,
        GetResourcesUseCase getResourcesUseCase,
        GetResourceByIdUseCase getResourceByIdUseCase)
    {
        _createResourceUseCase = createResourceUseCase;
        _getResourcesUseCase = getResourcesUseCase;
        _getResourceByIdUseCase = getResourceByIdUseCase;
    }
    
    /// <summary>
    /// Get all resources
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<List<Resource>>> GetAll()
    {
        var resources = await _getResourcesUseCase.ExecuteAsync();
        return Ok(resources);
    }
    
    /// <summary>
    /// Get a specific resource by ID
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<Resource>> GetById(int id)
    {
        var resource = await _getResourceByIdUseCase.ExecuteAsync(id);
        if (resource == null)
            return NotFound($"Resource {id} not found");
            
        return Ok(resource);
    }
    
    /// <summary>
    /// Create a new resource
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<Resource>> Create([FromBody] Resource resource)
    {
        try
        {
            var created = await _createResourceUseCase.ExecuteAsync(resource);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
}
