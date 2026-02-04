# Vaihe 4: Result Pattern

Tervetuloa viimeiseen vaiheeseen! Tässä vaiheessa opit funktionaalisen virheenkäsittelyn Result Pattern -mallilla ja miksi se on parempi kuin exception-pohjainen virheenkäsittely.

---

## Mikä on Result Pattern?

**Result Pattern** on ohjelmointimalli, jossa **operaation tulos (onnistuminen tai epäonnistuminen) palautetaan eksplisiittisesti Result-oliona** sen sijaan että heitettäisiin exception.

**Perinteinen tapa (Exception):**
```csharp
public BookingResponseDto CreateBooking(CreateBookingDto dto)
{
    if (resource == null)
        throw new NotFoundException("Resource not found");  // ← Exception!
    
    return bookingDto;
}
```

**Result Pattern:**
```csharp
public Result<BookingResponseDto> CreateBooking(CreateBookingDto dto)
{
    if (resource == null)
        return Result.Failure<BookingResponseDto>("Resource not found");  // ← Result!
    
    return Result.Success(bookingDto);
}
```

**Miksi Result Pattern on parempi?**

Exceptioneilla:
- ❌ Ei näy methodin signaturesta että operaatio voi epäonnistua
- ❌ Kallista (stack trace, performance)
- ❌ Kontrollivirta epäselvä (koska exception heitetään?)
- ❌ Try-catch kaikkialla

Result Patternilla:
- ✅ Signatuurista näkyy että voi epäonnistua: `Result<T>`
- ✅ Nopea (normaali return, ei exception-overhead)
- ✅ Eksplisiittinen kontrollivirta
- ✅ Ei try-catch -lohkoja

**Railway Oriented Programming**

Result Pattern perustuu "Railway Oriented Programming" -konseptiin:

```
Success-rata:  ───────────────────────► Success
                    ↓ (virhe)
Failure-rata:  ───────────────────────► Failure
```

Jos mikä tahansa vaihe epäonnistuu, "hypätään" failure-raiteelle ja loppu ohitetaan.

---

## Missä tilassa ohjelma on nyt?

Olet suorittanut **Vaiheet 1-3**, jossa rakensit Clean Architecture API:n DTOilla ja paginaatiolla. Virheenkäsittely tapahtuu kuitenkin yhä **exceptioneilla**.

**Nykyinen toteutus:**

```csharp
// Use Case
public async Task<BookingResponseDto> ExecuteAsync(CreateBookingDto dto)
{
    var booking = new Booking { ... };
    
    booking.Validate();  // ← Throws InvalidOperationException!
    
    var resource = await _resourceRepository.GetByIdAsync(dto.ResourceId);
    if (resource == null)
        throw new NotFoundException("Resource not found");  // ← Exception!
    
    if (hasOverlap)
        throw new ConflictException("Already booked");  // ← Exception!
    
    return bookingDto;
}

// Controller
[HttpPost]
public async Task<ActionResult<BookingResponseDto>> Create([FromBody] CreateBookingDto dto)
{
    try
    {
        var result = await _createBookingUseCase.ExecuteAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }
    catch (NotFoundException ex)
    {
        return NotFound(new { error = ex.Message });
    }
    catch (ConflictException ex)
    {
        return Conflict(new { error = ex.Message });
    }
    catch (InvalidOperationException ex)
    {
        return BadRequest(new { error = ex.Message });
    }
}
```

**Nykyinen ongelma:**

Exception-pohjainen virheenkäsittely toimii, mutta se aiheuttaa ongelmia tuotannossa.

### Mitä ongelmia tämä aiheuttaa?

**Vertailu:**

| Aspekti | Exceptionit | Result Pattern |
|---------|-------------|----------------|
| **Signatuurista näkyvyys** | Ei näy että voi epäonnistua | `Result<T>` kertoo sen |
| **Performance** | Hidas (stack trace) | Nopea (normaali return) |
| **Kontrollivirta** | Epäselvä (missä throw?) | Eksplisiittinen |
| **Controller-koodi** | Try-catch kaikkialla | Ei try-catch |
| **Testattavuus** | Vaikea testata exceptioneita | Helppo testata Result |

### Ongelma 1: Exceptionit ovat kalliita

**Mitä tapahtuu kun heitetään exception:**

```csharp
throw new InvalidOperationException("Resource not found");
```

1. **Stack trace** luodaan (kaikki method callit)
2. **Stack unwinding** (palataan stack:ia taaksepäin)
3. **Try-catch haku** (etsitään sopiva catch)
4. **Performance-kustannus** (10-100× hitaampi kuin return)

**Benchmarkki:**

| Operaatio | Aika |
|-----------|------|
| Normal return | 0.001ms |
| Exception + catch | 0.1ms (100× hitaampi!) |

**Ongelma:** Jos API:si heittää tuhansia exceptioneita sekunnissa (esim. validation-virheitä), se hidastaa merkittävästi.

### Ongelma 2: Try-catch kaikkialla

**Controller täynnä virheenkäsittelyä:**

```csharp
[HttpPost]
public async Task<ActionResult> Create([FromBody] CreateBookingDto dto)
{
    try { /* ... */ }
    catch (NotFoundException ex) { return NotFound(...); }
    catch (ConflictException ex) { return Conflict(...); }
    catch (ValidationException ex) { return BadRequest(...); }
    catch (UnauthorizedException ex) { return Unauthorized(...); }
}

[HttpPut("{id}")]
public async Task<ActionResult> Update(int id, [FromBody] UpdateBookingDto dto)
{
    try { /* ... */ }
    catch (NotFoundException ex) { return NotFound(...); }
    catch (ConflictException ex) { return Conflict(...); }
    catch (ValidationException ex) { return BadRequest(...); }
}

[HttpDelete("{id}")]
public async Task<ActionResult> Cancel(int id)
{
    try { /* ... */ }
    catch (NotFoundException ex) { return NotFound(...); }
    catch (InvalidOperationException ex) { return BadRequest(...); }
}
```

**Ongelma:** 
- Toistuva koodi joka endpointissa
- Vaikea ylläpitää
- Helppo unohtaa jokin exception-tyyppi

### Ongelma 3: Epäselvä kontrollivirta

**Signaturesta ei näy että operaatio voi epäonnistua:**

```csharp
// Metodin signatuurista ei näy että tämä voi heittää exceptionin
public async Task<BookingResponseDto> CreateBooking(CreateBookingDto dto)
{
    // Jossain täällä voi tulla exception... mutta missä? mikä tyyppi?
}
```

**Kutsujan on pakko:**
1. Lukea koko metodin koodi
2. Arvata mitä exceptioneita tulee
3. Muistaa käyttää try-catch

**Vs. Result Pattern:**

```csharp
// Signatuurista NÄKYY että tämä voi epäonnistua
public async Task<Result<BookingResponseDto>> CreateBooking(CreateBookingDto dto)
{
    // Kutsuja TIETÄÄ että pitää tarkistaa IsSuccess/IsFailure
}
```

### Ongelma 4: Custom Exception -tyyppien hallinta

**Joudut luomaan custom exceptioneita:**

```csharp
public class NotFoundException : Exception { }
public class ConflictException : Exception { }
public class ValidationException : Exception { }
public class UnauthorizedException : Exception { }
```

**Ongelma:**
- Paljon boilerplate-koodia
- Pitää muistaa oikea exception-tyyppi
- Controllerissa pitää mappata jokainen tyyppi HTTP status codeen

### Ongelma 5: Vaikea testata

**Testaaminen exceptioneilla:**

```csharp
[Fact]
public async Task CreateBooking_ResourceNotFound_ThrowsException()
{
    // Arrange
    var useCase = new CreateBookingUseCase(...);
    
    // Act & Assert
    await Assert.ThrowsAsync<NotFoundException>(() => 
        useCase.ExecuteAsync(dto));
}
```

**Testaaminen Result Patternilla:**

```csharp
[Fact]
public async Task CreateBooking_ResourceNotFound_ReturnsFailure()
{
    // Arrange
    var useCase = new CreateBookingUseCase(...);
    
    // Act
    var result = await useCase.ExecuteAsync(dto);
    
    // Assert
    Assert.True(result.IsFailure);
    Assert.Contains("not found", result.Error);
}
```

→ Helpompaa ja luettavampaa!

---

## Miten lisätään Result Pattern?

Seuraavaksi refaktoroit API:n käyttämään Result Pattern -mallia vaihe vaiheelta. Jokaisessa vaiheessa selitetään **miksi** se tehdään ja **miten** se tehdään.

### Tavoite

Muutat nykyisen virheenkäsittelyn:
```csharp
// Use Case: Heittää exceptioneita
throw new NotFoundException("...");

// Controller: Try-catch kaikkialla
try { ... } catch { return NotFound(...); }
```

Result Pattern -pohjaiseksi:
```csharp
// Use Case: Palauttaa Result
return Result.Failure("...");

// Controller: Ei try-catch
if (result.IsFailure) return NotFound(result.Error);
```

### Mitä tarvitset?

Result Pattern vaatii kolme vaihetta:

1. **Result<T> luokat** - Result ja Result<T> wrapperit
2. **Use Case refaktorointi** - Muuta throw → return Result
3. **Controller päivitys** - Poista try-catch, mappaa Result → HTTP

---

## Vaihe 1: Luo Result<T> luokat

### Miksi tämä vaihe?

Tarvitset wrapper-luokan joka kuvaa operaation tuloksen (onnistuminen tai epäonnistuminen).

**Mitä Result sisältää:**
- **IsSuccess** - Onnistuiko operaatio?
- **IsFailure** - Epäonnistuiko operaatio?
- **Value** - Palautusarvo (jos onnistui)
- **Error** - Virheviesti (jos epäonnistui)

### Mitä tehdään?

**Vaihe 1A: Luo Result (non-generic)**

**📁 BookingSystem.Application/Common/Result.cs**

```csharp
namespace BookingSystem.Application.Common;

/// <summary>
/// Operaation tulos (ei palautusarvoa)
/// </summary>
public class Result
{
    public bool IsSuccess { get; protected set; }
    public bool IsFailure => !IsSuccess;
    public string Error { get; protected set; } = string.Empty;
    
    protected Result(bool isSuccess, string error)
    {
        // Validoi että Success ei voi sisältää erroria
        if (isSuccess && !string.IsNullOrEmpty(error))
            throw new InvalidOperationException("Success result cannot have error");
        
        // Validoi että Failure pitää sisältää errorin
        if (!isSuccess && string.IsNullOrEmpty(error))
            throw new InvalidOperationException("Failure result must have error");
        
        IsSuccess = isSuccess;
        Error = error;
    }
    
    // Factory methods (helpottavat käyttöä)
    public static Result Success() => new Result(true, string.Empty);
    public static Result Failure(string error) => new Result(false, error);
    
    // Factory methods geneeriselle Result<T>:lle
    public static Result<T> Success<T>(T value) => new Result<T>(value, true, string.Empty);
    public static Result<T> Failure<T>(string error) => new Result<T>(default, false, error);
}
```

**Vaihe 1B: Luo Result<T> (generic)**

```csharp
/// <summary>
/// Operaation tulos joka palauttaa arvon
/// </summary>
public class Result<T> : Result
{
    public T? Value { get; }
    
    public Result(T? value, bool isSuccess, string error) 
        : base(isSuccess, error)
    {
        Value = value;
    }
}
```

**Miksi kaksi luokkaa:**

| Luokka | Käyttö | Esimerkki |
|--------|--------|-----------|
| `Result` | Ei palautusarvoa | `Delete()` → Success/Failure |
| `Result<T>` | Palauttaa arvon | `GetById()` → Success(booking) / Failure |

**Factory methods:**

```csharp
// Success ilman arvoa
Result.Success()

// Success arvolla
Result.Success(bookingDto)

// Failure
Result.Failure("Resource not found")
Result.Failure<BookingResponseDto>("Resource not found")
```

**Miksi validointi constructorissa?**

Estää virheellisen Result:in luomisen:

```csharp
// ❌ Ei sallittu
new Result(true, "Error message")  // Success ei voi sisältää erroria

// ❌ Ei sallittu  
new Result(false, "")  // Failure pitää sisältää error

// ✅ OK
Result.Success()
Result.Failure("Error message")
```

---

## Vaihe 2: Refaktoroi Use Case

### Miksi tämä vaihe?

Nykyinen Use Case heittää exceptioneita. Muutat sen palauttamaan Result:in.

**Ennen:**
```csharp
public async Task<BookingResponseDto> ExecuteAsync(CreateBookingDto dto)
{
    if (resource == null)
        throw new NotFoundException("Resource not found");  // ← Exception
    
    return bookingDto;
}
```

**Jälkeen:**
```csharp
public async Task<Result<BookingResponseDto>> ExecuteAsync(CreateBookingDto dto)
{
    if (resource == null)
        return Result.Failure<BookingResponseDto>("Resource not found");  // ← Result
    
    return Result.Success(bookingDto);
}
```

### Mitä tehdään?

**Esimerkki: CreateBookingUseCase**

**📁 BookingSystem.Application/UseCases/Bookings/CreateBookingUseCase.cs**

```csharp
public class CreateBookingUseCase
{
    private readonly IBookingRepository _bookingRepository;
    private readonly IResourceRepository _resourceRepository;
    
    public CreateBookingUseCase(
        IBookingRepository bookingRepository,
        IResourceRepository resourceRepository)
    {
        _bookingRepository = bookingRepository;
        _resourceRepository = resourceRepository;
    }
    
    public async Task<Result<BookingResponseDto>> ExecuteAsync(CreateBookingDto dto)
    {
        // 1. Map DTO → Domain
        var booking = new Booking
        {
            ResourceId = dto.ResourceId,
            BookedBy = dto.BookedBy,
            StartTime = dto.StartTime,
            EndTime = dto.EndTime
        };
        
        // 2. Validoi (käsittele exception → Result)
        try
        {
            booking.Validate();
        }
        catch (InvalidOperationException ex)
        {
            return Result.Failure<BookingResponseDto>(ex.Message);
        }
        
        // 3. Tarkista että resurssi on olemassa
        var resource = await _resourceRepository.GetByIdAsync(booking.ResourceId);
        if (resource == null)
            return Result.Failure<BookingResponseDto>(
                $"Resource {booking.ResourceId} not found");
        
        // 4. Tarkista että resurssi on saatavilla
        if (!resource.IsAvailable)
            return Result.Failure<BookingResponseDto>(
                $"Resource {resource.Name} is not available");
        
        // 5. Tarkista päällekkäisyydet
        bool hasOverlap = await _bookingRepository.HasOverlappingBookingAsync(
            booking.ResourceId,
            booking.StartTime,
            booking.EndTime);
        
        if (hasOverlap)
            return Result.Failure<BookingResponseDto>(
                $"Resource {resource.Name} is already booked for the specified time");
        
        // 6. Luo varaus
        booking.Status = BookingStatus.Confirmed;
        booking.CreatedAt = DateTime.UtcNow;
        
        var created = await _bookingRepository.AddAsync(booking);
        
        // 7. Map Domain → DTO
        var responseDto = new BookingResponseDto
        {
            Id = created.Id,
            ResourceId = created.ResourceId,
            ResourceName = resource.Name,
            BookedBy = created.BookedBy,
            StartTime = created.StartTime,
            EndTime = created.EndTime,
            Status = created.Status.ToString(),
            CreatedAt = created.CreatedAt
        };
        
        // 8. Palauta Success
        return Result.Success(responseDto);
    }
}
```

**Muutokset:**

| Ennen | Jälkeen |
|-------|---------|
| `Task<BookingResponseDto>` | `Task<Result<BookingResponseDto>>` |
| `throw new Exception(...)` | `return Result.Failure<T>(...)` |
| `return bookingDto;` | `return Result.Success(bookingDto);` |

**Railway Oriented Programming toiminnassa:**

```
Start
  ↓
Validate ──────────────► Success
  ↓ (error)               ↓
  └─────────────►       Check Resource Exists ──────► Success
                  ↓ (error)                            ↓
                  └───────────────►                  Check Available ──► Success
                                    ↓ (error)                          ↓
                                    └──────────────►                 Check Overlap ──► Success
                                                      ↓ (error)                        ↓
                                                      └─────────────►                Create ──► Success
                                                                       ↓ (error)              ↓
                                                                       └──────────────►      Return Result
```

Jos mikä tahansa vaihe epäonnistuu, loput vaiheet ohitetaan ja palautetaan Failure.

**Refaktoroi myös muut Use Caset:**

**GetBookingByIdUseCase:**

```csharp
public async Task<Result<BookingResponseDto>> ExecuteAsync(int id)
{
    var booking = await _bookingRepository.GetByIdAsync(id);
    
    if (booking == null)
        return Result.Failure<BookingResponseDto>($"Booking {id} not found");
    
    var resource = await _resourceRepository.GetByIdAsync(booking.ResourceId);
    
    var dto = new BookingResponseDto
    {
        Id = booking.Id,
        ResourceId = booking.ResourceId,
        ResourceName = resource?.Name ?? "Unknown",
        BookedBy = booking.BookedBy,
        StartTime = booking.StartTime,
        EndTime = booking.EndTime,
        Status = booking.Status.ToString(),
        CreatedAt = booking.CreatedAt
    };
    
    return Result.Success(dto);
}
```

**CancelBookingUseCase:**

```csharp
public async Task<Result> ExecuteAsync(int id)  // ← Ei palautusarvoa, käytä Result
{
    var booking = await _bookingRepository.GetByIdAsync(id);
    
    if (booking == null)
        return Result.Failure($"Booking {id} not found");
    
    try
    {
        booking.Cancel();
    }
    catch (InvalidOperationException ex)
    {
        return Result.Failure(ex.Message);
    }
    
    await _bookingRepository.UpdateAsync(booking);
    
    return Result.Success();
}
```

---

## Vaihe 3: Päivitä Controller

### Miksi tämä vaihe?

Controller pitää päivittää käyttämään Result:ia exceptionien sijaan.

**Ennen:**
```csharp
try
{
    var result = await useCase.ExecuteAsync(dto);
    return Ok(result);
}
catch (NotFoundException ex) { return NotFound(...); }
```

**Jälkeen:**
```csharp
var result = await useCase.ExecuteAsync(dto);

if (result.IsFailure)
    return NotFound(new { error = result.Error });

return Ok(result.Value);
```

**Ei enää try-catch!** ✅

### Mitä tehdään?

**📁 BookingSystem.API/Controllers/BookingsController.cs**

```csharp
[ApiController]
[Route("api/[controller]")]
public class BookingsController : ControllerBase
{
    private readonly CreateBookingUseCase _createBookingUseCase;
    private readonly GetBookingByIdUseCase _getBookingByIdUseCase;
    private readonly GetBookingsPagedUseCase _getBookingsPagedUseCase;
    private readonly CancelBookingUseCase _cancelBookingUseCase;
    
    public BookingsController(
        CreateBookingUseCase createBookingUseCase,
        GetBookingByIdUseCase getBookingByIdUseCase,
        GetBookingsPagedUseCase getBookingsPagedUseCase,
        CancelBookingUseCase cancelBookingUseCase)
    {
        _createBookingUseCase = createBookingUseCase;
        _getBookingByIdUseCase = getBookingByIdUseCase;
        _getBookingsPagedUseCase = getBookingsPagedUseCase;
        _cancelBookingUseCase = cancelBookingUseCase;
    }
    
    /// <summary>
    /// Luo uusi varaus
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<BookingResponseDto>> Create([FromBody] CreateBookingDto dto)
    {
        var result = await _createBookingUseCase.ExecuteAsync(dto);
        
        if (result.IsFailure)
            return BadRequest(new { error = result.Error });
        
        return CreatedAtAction(
            nameof(GetById), 
            new { id = result.Value!.Id }, 
            result.Value);
    }
    
    /// <summary>
    /// Hae varaus ID:llä
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<BookingResponseDto>> GetById(int id)
    {
        var result = await _getBookingByIdUseCase.ExecuteAsync(id);
        
        if (result.IsFailure)
            return NotFound(new { error = result.Error });
        
        return Ok(result.Value);
    }
    
    /// <summary>
    /// Hae paginoidut varaukset
    /// </summary>
    [HttpGet("paged")]
    public async Task<ActionResult<PagedResult<BookingResponseDto>>> GetPaged(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10)
    {
        var request = new PaginationRequest { Page = page, PageSize = pageSize };
        var result = await _getBookingsPagedUseCase.ExecuteAsync(request);
        
        return Ok(result);  // PagedResult ei tarvitse Result-wrappausta (bonus: voit lisätä)
    }
    
    /// <summary>
    /// Peruuta varaus
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<ActionResult> Cancel(int id)
    {
        var result = await _cancelBookingUseCase.ExecuteAsync(id);
        
        if (result.IsFailure)
            return BadRequest(new { error = result.Error });
        
        return NoContent();
    }
}
```

**Vertailu:**

| Aspekti | Ennen (Exception) | Jälkeen (Result) |
|---------|-------------------|------------------|
| **Koodirivejä** | 20+ riviä try-catch | 4 riviä if-check |
| **Luettavuus** | Epäselvä | Selkeä |
| **Testattavuus** | Vaikea | Helppo |
| **Performance** | Hidas | Nopea |

**Miksi kukin HTTP status code:**

```csharp
// Create (POST) - Jos onnistuu
return CreatedAtAction(...)  // 201 Created

// Create (POST) - Jos epäonnistuu (validointi, conflict)
return BadRequest(...)       // 400 Bad Request

// GetById (GET) - Jos ei löydy
return NotFound(...)         // 404 Not Found

// Cancel (DELETE) - Jos onnistuu
return NoContent()           // 204 No Content
```

---

## Vaihe 4 (Bonus): Parempi Error Mapping

### Miksi tämä vaihe?

Nykyinen toteutus palauttaa kaikki virheet BadRequest(400):na. Olisi parempi jos:
- "Not found" → 404
- "Conflict" (overlap) → 409
- "Validation" → 400

**Ratkaisu:** Lisää ErrorType Result:iin.

### Mitä tehdään?

**Vaihe 4A: Lisää ErrorType enum**

**📁 BookingSystem.Application/Common/ErrorType.cs**

```csharp
namespace BookingSystem.Application.Common;

public enum ErrorType
{
    Validation,      // 400 Bad Request
    NotFound,        // 404 Not Found
    Conflict,        // 409 Conflict
    Unauthorized     // 401 Unauthorized
}
```

**Vaihe 4B: Päivitä Result-luokat**

```csharp
public class Result
{
    public bool IsSuccess { get; protected set; }
    public bool IsFailure => !IsSuccess;
    public string Error { get; protected set; } = string.Empty;
    public ErrorType ErrorType { get; protected set; }  // ← UUSI
    
    protected Result(bool isSuccess, string error, ErrorType errorType = ErrorType.Validation)
    {
        // ... validointi ...
        IsSuccess = isSuccess;
        Error = error;
        ErrorType = errorType;
    }
    
    // Päivitetyt factory methods
    public static Result Success() => new Result(true, string.Empty);
    
    public static Result Failure(string error, ErrorType errorType = ErrorType.Validation) 
        => new Result(false, error, errorType);
    
    public static Result<T> Success<T>(T value) 
        => new Result<T>(value, true, string.Empty);
    
    public static Result<T> Failure<T>(string error, ErrorType errorType = ErrorType.Validation) 
        => new Result<T>(default, false, error, errorType);
}

public class Result<T> : Result
{
    public T? Value { get; }
    
    public Result(T? value, bool isSuccess, string error, ErrorType errorType = ErrorType.Validation) 
        : base(isSuccess, error, errorType)
    {
        Value = value;
    }
}
```

**Vaihe 4C: Käytä ErrorType Use Caseissa**

```csharp
public async Task<Result<BookingResponseDto>> ExecuteAsync(CreateBookingDto dto)
{
    // Validointi → ErrorType.Validation (default)
    if (booking.StartTime >= booking.EndTime)
        return Result.Failure<BookingResponseDto>("Start time must be before end time");
    
    // Not found → ErrorType.NotFound
    if (resource == null)
        return Result.Failure<BookingResponseDto>(
            $"Resource {booking.ResourceId} not found", 
            ErrorType.NotFound);
    
    // Conflict → ErrorType.Conflict
    if (hasOverlap)
        return Result.Failure<BookingResponseDto>(
            $"Resource is already booked", 
            ErrorType.Conflict);
    
    return Result.Success(bookingDto);
}
```

**Vaihe 4D: Mappaa ErrorType → HTTP Status Controllerissa**

```csharp
[HttpPost]
public async Task<ActionResult<BookingResponseDto>> Create([FromBody] CreateBookingDto dto)
{
    var result = await _createBookingUseCase.ExecuteAsync(dto);
    
    if (result.IsFailure)
    {
        return result.ErrorType switch
        {
            ErrorType.NotFound => NotFound(new { error = result.Error }),
            ErrorType.Conflict => Conflict(new { error = result.Error }),
            ErrorType.Validation => BadRequest(new { error = result.Error }),
            ErrorType.Unauthorized => Unauthorized(new { error = result.Error }),
            _ => BadRequest(new { error = result.Error })
        };
    }
    
    return CreatedAtAction(
        nameof(GetById), 
        new { id = result.Value!.Id }, 
        result.Value);
}
```

**Edut:**
- ✅ Oikeat HTTP status codet
- ✅ Selkeä semantiikka
- ✅ Helppo lisätä uusia error-tyyppejä

---

## Vaihe 5: Testaa!

### Miksi testaus?

Varmistat että:
- ✅ Ei exceptioneita
- ✅ Result palauttaa oikean tilan (Success/Failure)
- ✅ HTTP status codet oikein
- ✅ Virheviestit selkeitä

### Mitä tehdään?

**Luo testit:** `BookingSystem.API/BookingSystem.API.http`

```http
### 1. Valid booking (pitäisi onnistua)
POST http://localhost:5000/api/bookings
Content-Type: application/json

{
  "resourceId": 1,
  "bookedBy": "Marko",
  "startTime": "2026-02-03T14:00:00",
  "endTime": "2026-02-03T16:00:00"
}

### Odotettu: 201 Created
{
  "id": 1,
  "resourceName": "Kokoushuone A",
  "bookedBy": "Marko",
  ...
}

### 2. Resource not found
POST http://localhost:5000/api/bookings
Content-Type: application/json

{
  "resourceId": 999,
  "bookedBy": "Test",
  "startTime": "2026-02-03T14:00:00",
  "endTime": "2026-02-03T16:00:00"
}

### Odotettu: 404 Not Found (jos käytät ErrorType)
{
  "error": "Resource 999 not found"
}

### 3. Overlap (conflict)
POST http://localhost:5000/api/bookings
Content-Type: application/json

{
  "resourceId": 1,
  "bookedBy": "Anna",
  "startTime": "2026-02-03T14:00:00",
  "endTime": "2026-02-03T16:00:00"
}

### Odotettu: 409 Conflict (jos käytät ErrorType)
{
  "error": "Resource is already booked"
}

### 4. Invalid time (validation)
POST http://localhost:5000/api/bookings
Content-Type: application/json

{
  "resourceId": 1,
  "bookedBy": "Test",
  "startTime": "2026-02-03T16:00:00",
  "endTime": "2026-02-03T14:00:00"
}

### Odotettu: 400 Bad Request
{
  "error": "Start time must be before end time"
}

### 5. Get booking by ID (onnistuu)
GET http://localhost:5000/api/bookings/1

### Odotettu: 200 OK
{
  "id": 1,
  "resourceName": "Kokoushuone A",
  ...
}

### 6. Get non-existent booking
GET http://localhost:5000/api/bookings/999

### Odotettu: 404 Not Found
{
  "error": "Booking 999 not found"
}
```

**Testauschecklista:**

**Perustoiminnallisuus:**
- ✅ Onnistuneet operaatiot palauttavat 200/201
- ✅ Epäonnistuneet operaatiot palauttavat oikean status coden
- ✅ Virheviestit ovat selkeitä

**Ei exceptioneita:**
- ✅ Ei 500 Internal Server Error
- ✅ Ei stack traceja vastauksissa

**HTTP Status codet (jos käytät ErrorType):**
- ✅ Validation → 400 Bad Request
- ✅ Not Found → 404 Not Found
- ✅ Conflict → 409 Conflict

---

## Yhteenveto

### Mitä teit?

Refaktoroit API:n exception-pohjaisesta Result Pattern -pohjaiseksi:

1. ✅ **Result<T> luokat** - Success/Failure wrapperit
2. ✅ **Use Case refaktorointi** - `throw` → `return Result`
3. ✅ **Controller päivitys** - Poistit try-catch, lisäsit if-checkit
4. ✅ **ErrorType (bonus)** - Oikeat HTTP status codet

### Mitä opit?

**Result Pattern:**
- Eksplisiittinen virheenkäsittely
- Signatuurista näkyy että operaatio voi epäonnistua
- Nopeampi kuin exceptionit

**Railway Oriented Programming:**
- Success/Failure radat
- Jos operaatio epäonnistuu, loput ohitetaan
- Selkeä kontrollivirta

**Edut:**
- ✅ Selkeämpi koodi (ei try-catch)
- ✅ Nopeampi (ei exception-overhead)
- ✅ Testattavampi
- ✅ Tyyppiturvallisuus (kompilaattori pakottaa tarkistamaan)

### API ennen ja jälkeen

**Ennen (Exception):**
```csharp
try {
    var result = await useCase.ExecuteAsync(dto);
    return Ok(result);
}
catch (NotFoundException ex) { return NotFound(...); }
catch (ConflictException ex) { return Conflict(...); }
catch (ValidationException ex) { return BadRequest(...); }
```

**Jälkeen (Result Pattern):**
```csharp
var result = await useCase.ExecuteAsync(dto);

if (result.IsFailure)
    return BadRequest(result.Error);

return Ok(result.Value);
```

**Paremmuus:**
- 75% vähemmän koodia
- Ei exceptioneita
- Selkeämpi logiikka

---

## Onnittelut!

Olet suorittanut kaikki 4 vaihetta! Olet nyt rakentanut:

1. ✅ **Clean Architecture sovelluksen** - Kerrosjako, dependency inversion
2. ✅ **DTO:t** - Erottaa API:n ja Domain:in
3. ✅ **Paginaation** - Skaalautuu miljooniin riveihin
4. ✅ **Result Pattern** - Funktionaalinen virheenkäsittely

### Mitä seuraavaksi?

**Jatko-oppimista:**

1. **CQRS** - Command Query Responsibility Segregation
2. **MediatR** - Mediator-malli Use Caseille
3. **Domain Events** - Tapahtumapohjaisuus
4. **FluentValidation** - Elegantimpi validointi
5. **Unit Testing** - Testaa Use Cases ja Domain-logiikka

---

## Lisämateriaali

**Teoriamateriaalit:**
- [Result Pattern](https://github.com/xamk-mire/Xamk-wiki/blob/main/C%23/fin/04-Advanced/Patterns/Result-Pattern.md)
- [Clean Architecture](https://github.com/xamk-mire/Xamk-wiki/blob/main/C%23/fin/04-Advanced/Architecture/Clean-Architecture.md)

**Ulkoiset linkit:**
- [Railway Oriented Programming](https://fsharpforfunandprofit.com/rop/)
- [FluentResults Library](https://github.com/altmann/FluentResults)
- [LanguageExt (C# Functional)](https://github.com/louthy/language-ext)

---

**Onneksi olkoon!** Olet suorittanut koko tehtävän!

**Jatka oppimista ja sovella näitä periaatteita omissa projekteissasi!**
