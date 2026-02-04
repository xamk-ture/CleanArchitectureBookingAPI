using BookingSystem.Application.UseCases.Bookings;
using BookingSystem.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace BookingSystem.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BookingsController : ControllerBase
{
    private readonly CreateBookingUseCase _createBookingUseCase;
    private readonly GetBookingsUseCase _getBookingsUseCase;
    private readonly GetBookingByIdUseCase _getBookingByIdUseCase;
    private readonly CancelBookingUseCase _cancelBookingUseCase;
    
    public BookingsController(
        CreateBookingUseCase createBookingUseCase,
        GetBookingsUseCase getBookingsUseCase,
        GetBookingByIdUseCase getBookingByIdUseCase,
        CancelBookingUseCase cancelBookingUseCase)
    {
        _createBookingUseCase = createBookingUseCase;
        _getBookingsUseCase = getBookingsUseCase;
        _getBookingByIdUseCase = getBookingByIdUseCase;
        _cancelBookingUseCase = cancelBookingUseCase;
    }
    
    /// <summary>
    /// Get all bookings
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<List<Booking>>> GetAll()
    {
        var bookings = await _getBookingsUseCase.ExecuteAsync();
        return Ok(bookings);
    }
    
    /// <summary>
    /// Get a specific booking by ID
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<Booking>> GetById(int id)
    {
        var booking = await _getBookingByIdUseCase.ExecuteAsync(id);
        if (booking == null)
            return NotFound($"Booking {id} not found");
            
        return Ok(booking);
    }
    
    /// <summary>
    /// Create a new booking
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<Booking>> Create([FromBody] Booking booking)
    {
        try
        {
            var created = await _createBookingUseCase.ExecuteAsync(booking);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
    
    /// <summary>
    /// Cancel a booking
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<ActionResult> Cancel(int id)
    {
        try
        {
            await _cancelBookingUseCase.ExecuteAsync(id);
            return NoContent();
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(new { error = ex.Message });
        }
    }
}
