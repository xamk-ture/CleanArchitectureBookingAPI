# Vaihe 1: Perus Clean Architecture

Tervetuloa ensimmäiseen vaiheeseen! Tässä vaiheessa rakennat varausjärjestelmän perustan Clean Architecture -mallilla.

##  Tavoitteet

Tämän vaiheen jälkeen:

- ✅ Ymmärrät Clean Architecture kerrosrakenteen
- ✅ Osaat tunnistaa domain-käsitteet asiakkaan vaatimuksista
- ✅ Osaat soveltaa Dependency Inversion Principlea
- ✅ Osaat rakentaa sovelluksen neljällä kerroksella
- ✅ Ymmärrät Repository Pattern -mallin
- ✅ Osaat toteuttaa Use Case -pohjaisen arkkitehtuurin

## Mitä rakennat?

Rakennat **varausjärjestelmän API:n** Clean Architecture -mallilla. API:n kautta voi:
- Hallita resursseja (huoneet ja laitteet)
- Luoda ja hallita varauksia
- Estää päällekkäiset varaukset

## Esivaatimukset

**Lue ensin:**
1. [Clean Architecture teoria](https://github.com/xamk-mire/Xamk-wiki/blob/main/C%23/fin/04-Advanced/Architecture/Clean-Architecture.md)
2. [Domain-Driven Design perusteet](https://github.com/xamk-mire/Xamk-wiki/blob/main/C%23/fin/04-Advanced/Architecture/Domain-Driven-Design.md)
3. [Asiakkaan vaatimukset](CustomerRequirements.md) ⬅️ **TÄRKEÄ!**

**Varmista että sinulla on:**
- .NET 8 SDK asennettuna
- Visual Studio 2022 / VS Code / Rider
- Perustiedot C#:sta ja ASP.NET Coresta

---

## Vaihe 1A: Analysoi ja suunnittele 

Ennen kuin kirjoitat riviäkään koodia, sinun täytyy ymmärtää mitä rakennat.

### Tehtävä 1: Tunnista Domain-käsitteet

Lue [`CustomerRequirements.md`](CustomerRequirements.md) huolellisesti ja vastaa:

**❓ Mitkä ovat keskeiset domain-entiteetit?**

Kirjoita vastauksesi ylös. Mieti:
- Mitkä ovat "asioita" joita järjestelmä hallinnoi?
- Millä on identiteetti (Id)?
- Mikä on Entity ja mikä voisi olla Value Object?

<details>
<summary>💡 Vinkki 1</summary>

Etsi asiakkaan vaatimuksista substantiiveja ja "asioita":
- "kokoushuone", "laite", "varaus", "käyttäjä"...

</details>

<details>
<summary>💡 Vinkki 2</summary>

Mieti:
- Varaus JA Resurssi ovat molemmat tärkeitä
- Kummallakin on oma identiteetti
- Kumpikin elää itsenäisesti

</details>

---

### Tehtävä 2: Tunnista liiketoimintasäännöt

**❓ Mitä liiketoimintasääntöjä järjestelmässä on?**

Kirjoita lista. Mieti:
- Mitä EI saa tapahtua? (esim. päällekkäiset varaukset)
- Mitä validointeja tarvitaan?
- Mitkä säännöt ovat KRIITTISIÄ?

<details>
<summary>💡 Vinkki</summary>

Asiakkaan vaatimuksissa on kohta "Liiketoimintasäännöt". Listaa ne ja mieti:
- Mihin kerrokseen kukin sääntö kuuluu?
- Onko tämä Domain-logiikkaa vai Application-logiikkaa?

</details>

---

### Tehtävä 3: Hahmota kerrosarkkitehtuuri

**❓ Miten jakaisit sovelluksen Clean Architecture -kerroksiin?**

Piirrä kaavio (paperille tai DrawIO:lla):
```
┌─────────────────────────────────┐
│   Presentation (API)            │ ← Mikä tulee tänne?
│  ┌───────────────────────────┐  │
│  │   Application (Use Cases) │  │ ← Mikä tulee tänne?
│  │  ┌─────────────────────┐  │  │
│  │  │   Domain (Entities) │  │  │ ← Mikä tulee tänne?
│  │  └─────────────────────┘  │  │
│  └───────────────────────────┘  │
└─────────────────────────────────┘
        ↑
   Infrastructure
   (Repositories, EF Core)
```

<details>
<summary>💡 Vastaus (älä kurkkaa heti!)</summary>

**Domain Layer:**
- Booking entity
- Resource entity
- IBookingRepository interface
- IResourceRepository interface
- Liiketoimintasäännöt (validoinnit)

**Application Layer:**
- Use Cases (CreateBookingUseCase, GetBookingsUseCase, jne.)
- Application-logiikka

**Infrastructure Layer:**
- BookingRepository (toteutus)
- ResourceRepository (toteutus)
- DbContext (jos käytät EF Corea)

**Presentation Layer:**
- BookingsController
- ResourcesController
- Program.cs (startup)

</details>

---

## 💻 Vaihe 1B: Toteuta sovellus

Nyt kun ymmärrät mitä rakennat, on aika koodata!

### Askel 1: Luo projektit

Luo **4 projektia** (Class Library ja Web API):

```
BookingSystem.Domain          (Class Library)
BookingSystem.Application     (Class Library)
BookingSystem.Infrastructure  (Class Library)
BookingSystem.API             (ASP.NET Core Web API)
```

**Komennot:**

```bash
# Luo solution
dotnet new sln -n BookingSystem

# Luo projektit
dotnet new classlib -n BookingSystem.Domain
dotnet new classlib -n BookingSystem.Application
dotnet new classlib -n BookingSystem.Infrastructure
dotnet new webapi -n BookingSystem.API

# Lisää projektit solutioniin
dotnet sln add BookingSystem.Domain/BookingSystem.Domain.csproj
dotnet sln add BookingSystem.Application/BookingSystem.Application.csproj
dotnet sln add BookingSystem.Infrastructure/BookingSystem.Infrastructure.csproj
dotnet sln add BookingSystem.API/BookingSystem.API.csproj
```

---

### Askel 2: Aseta riippuvuudet

Clean Architecturessa **riippuvuudet osoittavat sisäänpäin**:

```
API → Application → Domain
         ↑
   Infrastructure
```

**Lisää project references:**

```bash
# Application riippuu Domain:sta
cd BookingSystem.Application
dotnet add reference ../BookingSystem.Domain/BookingSystem.Domain.csproj

# Infrastructure riippuu Application:sta ja Domain:sta
cd ../BookingSystem.Infrastructure
dotnet add reference ../BookingSystem.Domain/BookingSystem.Domain.csproj
dotnet add reference ../BookingSystem.Application/BookingSystem.Application.csproj

# API riippuu Application:sta ja Infrastructure:sta
cd ../BookingSystem.API
dotnet add reference ../BookingSystem.Application/BookingSystem.Application.csproj
dotnet add reference ../BookingSystem.Infrastructure/BookingSystem.Infrastructure.csproj
```

---

### Askel 3: Domain Layer

**Luo Domain-entiteetit:**

**📁 BookingSystem.Domain/Entities/Resource.cs**

```csharp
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
```

**📁 BookingSystem.Domain/Entities/Booking.cs**

```csharp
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
    
    // Navigation property (valinnainen)
    public Resource? Resource { get; set; }
    
    // Business logic methods
    public void Confirm()
    {
        if (Status == BookingStatus.Cancelled)
            throw new InvalidOperationException("Cannot confirm a cancelled booking");
            
        Status = BookingStatus.Confirmed;
    }
    
    public void Cancel()
    {
        if (Status == BookingStatus.Cancelled)
            throw new InvalidOperationException("Booking is already cancelled");
            
        Status = BookingStatus.Cancelled;
    }
}
```

**❓ Tehtävä: Lisää validointeja**

Lisää `Booking`-luokkaan metodi joka validoi liiketoimintasäännöt:

```csharp
public void Validate()
{
    // TODO: Toteuta validoinnit
    // 1. EndTime > StartTime
    // 2. BookedBy ei ole tyhjä ja vähintään 2 merkkiä
    // 3. Varaus ei ole menneisyydessä
    // 4. Varaus max 8 tuntia
}
```

<details>
<summary>💡 Ratkaisuehdotus</summary>

```csharp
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
```

</details>

---

**Luo Repository-rajapinnat Domain-kerroksessa:**

**📁 BookingSystem.Domain/Repositories/IResourceRepository.cs**

```csharp
namespace BookingSystem.Domain.Repositories;

public interface IResourceRepository
{
    Task<List<Resource>> GetAllAsync();
    Task<Resource?> GetByIdAsync(int id);
    Task<Resource> AddAsync(Resource resource);
    Task<Resource> UpdateAsync(Resource resource);
    Task DeleteAsync(int id);
}
```

**📁 BookingSystem.Domain/Repositories/IBookingRepository.cs**

```csharp
namespace BookingSystem.Domain.Repositories;

public interface IBookingRepository
{
    Task<List<Booking>> GetAllAsync();
    Task<Booking?> GetByIdAsync(int id);
    Task<List<Booking>> GetByResourceIdAsync(int resourceId);
    Task<Booking> AddAsync(Booking booking);
    Task<Booking> UpdateAsync(Booking booking);
    Task DeleteAsync(int id);
    Task<bool> HasOverlappingBookingAsync(int resourceId, DateTime startTime, DateTime endTime, int? excludeBookingId = null);
}
```

---

### Askel 4: Application Layer

**Luo Use Cases:**

**📁 BookingSystem.Application/UseCases/Bookings/CreateBookingUseCase.cs**

```csharp
using BookingSystem.Domain.Entities;
using BookingSystem.Domain.Repositories;

namespace BookingSystem.Application.UseCases.Bookings;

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
    
    public async Task<Booking> ExecuteAsync(Booking booking)
    {
        // Validate booking
        booking.Validate();
        
        // Check if resource exists and is available
        var resource = await _resourceRepository.GetByIdAsync(booking.ResourceId);
        if (resource == null)
            throw new InvalidOperationException($"Resource {booking.ResourceId} not found");
            
        if (!resource.IsAvailable)
            throw new InvalidOperationException($"Resource {resource.Name} is not available");
        
        // Check for overlapping bookings
        bool hasOverlap = await _bookingRepository.HasOverlappingBookingAsync(
            booking.ResourceId,
            booking.StartTime,
            booking.EndTime);
            
        if (hasOverlap)
            throw new InvalidOperationException(
                $"Resource {resource.Name} is already booked for the specified time period");
        
        // Create booking
        booking.Status = BookingStatus.Confirmed;
        booking.CreatedAt = DateTime.UtcNow;
        
        return await _bookingRepository.AddAsync(booking);
    }
}
```

**❓ Tehtävä: Luo muut Use Cases**

Luo seuraavat Use Cases:
- `GetBookingsUseCase` - Hae kaikki varaukset
- `GetBookingByIdUseCase` - Hae yksittäinen varaus
- `CancelBookingUseCase` - Peruuta varaus
- `CreateResourceUseCase` - Luo resurssi
- `GetResourcesUseCase` - Hae resurssit

<details>
<summary>💡 Esimerkki: GetBookingsUseCase</summary>

```csharp
public class GetBookingsUseCase
{
    private readonly IBookingRepository _bookingRepository;
    
    public GetBookingsUseCase(IBookingRepository bookingRepository)
    {
        _bookingRepository = bookingRepository;
    }
    
    public async Task<List<Booking>> ExecuteAsync()
    {
        return await _bookingRepository.GetAllAsync();
    }
}
```

</details>

---

### Askel 5: Infrastructure Layer

**Luo InMemory Repository-toteutukset:**

Aloitamme yksinkertaisella InMemory-toteutuksella. Myöhemmin voit vaihtaa EF Core:en.

**📁 BookingSystem.Infrastructure/Repositories/InMemoryResourceRepository.cs**

```csharp
using BookingSystem.Domain.Entities;
using BookingSystem.Domain.Repositories;

namespace BookingSystem.Infrastructure.Repositories;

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
            Name = "Kannettava 1", 
            Type = ResourceType.Equipment,
            Description = "Dell Latitude 5530",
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
```

**❓ Tehtävä: Toteuta InMemoryBookingRepository**

Toteuta `InMemoryBookingRepository` joka toteuttaa `IBookingRepository`-rajapinnan.

**Tärkeintä:** Toteuta `HasOverlappingBookingAsync`-metodi oikein!

<details>
<summary>💡 Vinkki: Päällekkäisyyden tarkistus</summary>

Kaksi aikaväliä ovat päällekkäin jos:
```
(newStart < existingEnd) AND (newEnd > existingStart)
```

Esimerkki:
- Existing: 10:00 - 12:00
- New: 11:00 - 13:00
- 11:00 < 12:00 AND 13:00 > 10:00 = TRUE (päällekkäin!)

</details>

---

### Askel 6: Presentation Layer (API)

**Luo Controllers:**

**📁 BookingSystem.API/Controllers/BookingsController.cs**

```csharp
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
    
    [HttpGet]
    public async Task<ActionResult<List<Booking>>> GetAll()
    {
        var bookings = await _getBookingsUseCase.ExecuteAsync();
        return Ok(bookings);
    }
    
    [HttpGet("{id}")]
    public async Task<ActionResult<Booking>> GetById(int id)
    {
        var booking = await _getBookingByIdUseCase.ExecuteAsync(id);
        if (booking == null)
            return NotFound($"Booking {id} not found");
            
        return Ok(booking);
    }
    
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
            return BadRequest(ex.Message);
        }
    }
    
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
            return NotFound(ex.Message);
        }
    }
}
```

**❓ Tehtävä: Luo ResourcesController**

Luo vastaava controller resursseille.

---

### Askel 7: Dependency Injection

**Konfiguroi DI Container:**

**📁 BookingSystem.API/Program.cs**

```csharp
using BookingSystem.Application.UseCases.Bookings;
using BookingSystem.Application.UseCases.Resources;
using BookingSystem.Domain.Repositories;
using BookingSystem.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Register Repositories
builder.Services.AddSingleton<IResourceRepository, InMemoryResourceRepository>();
builder.Services.AddSingleton<IBookingRepository, InMemoryBookingRepository>();

// Register Use Cases
builder.Services.AddScoped<CreateBookingUseCase>();
builder.Services.AddScoped<GetBookingsUseCase>();
builder.Services.AddScoped<GetBookingByIdUseCase>();
builder.Services.AddScoped<CancelBookingUseCase>();
builder.Services.AddScoped<CreateResourceUseCase>();
builder.Services.AddScoped<GetResourcesUseCase>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
```

---

### Askel 8: Testaa!

**Käynnistä sovellus:**

```bash
cd BookingSystem.API
dotnet run
```

**Testaa Swagger UI:ssa tai käyttäen HTTP pyyntöjä:**

```http
### Get all resources
GET https://localhost:5001/api/resources

### Create a booking
POST https://localhost:5001/api/bookings
Content-Type: application/json

{
  "resourceId": 1,
  "bookedBy": "Marko Virtanen",
  "startTime": "2026-02-03T14:00:00",
  "endTime": "2026-02-03T16:00:00"
}

### Try overlapping booking (should fail!)
POST https://localhost:5001/api/bookings
Content-Type: application/json

{
  "resourceId": 1,
  "bookedBy": "Liisa Korhonen",
  "startTime": "2026-02-03T15:00:00",
  "endTime": "2026-02-03T17:00:00"
}

### Get all bookings
GET https://localhost:5001/api/bookings
```

---

## ✅ Vaihe 1C: Vertaa malliratkaisuun (30 min)

Kun olet toteuttanut oman versiosi:

1. **Katso malliratkaisua** [`Solution/`](Solution/) -kansiosta
2. **Vertaa** omaa ratkaisuasi malliratkaisuun
3. **Tunnista erot:**
   - Mitä teit eri tavalla?
   - Mikä ratkaisu on parempi ja miksi?
   - Mitä voisit parantaa omassa ratkaisussasi?

### Tärkeimmät tarkistuskohdat:

✅ **Kerrosjako:**
- Onko Domain layer riippumaton muista?
- Onko riippuvuudet oikein päin?

✅ **Liiketoimintalogiikka:**
- Onko validoinnit Domain-kerroksessa?
- Onko päällekkäisyyden tarkistus oikein?

✅ **Repository Pattern:**
- Onko rajapinta Domain-kerroksessa?
- Onko toteutus Infrastructure-kerroksessa?

✅ **Use Cases:**
- Onko jokainen käyttötapaus oma luokkansa?
- Onko Application-logiikka Use Caseissa?

✅ **API:**
- Ovatko HTTP status koodit oikein?
- Onko virheenkäsittely kunnossa?

---

## 🎓 Mitä opit?

Tässä vaiheessa opit:

1. **Clean Architecture kerrosrakenteen:**
   - Domain (sisimpänä, puhtain)
   - Application (use cases)
   - Infrastructure (toteutukset)
   - Presentation (API)

2. **Dependency Inversion Principle:**
   - Riippuvuudet osoittavat sisäänpäin
   - Rajapinnat Domain-kerroksessa
   - Toteutukset Infrastructure-kerroksessa

3. **Repository Pattern:**
   - Abstrahoi tietokannan
   - Helpottaa testaamista
   - Mahdollistaa toteutuksen vaihdon

4. **Use Case -pohjainen arkkitehtuuri:**
   - Jokainen käyttötapaus oma luokkansa
   - Selkeä vastuu
   - Helppo testata

5. **Liiketoimintalogiikan sijoittaminen:**
   - Validoinnit ja säännöt Domain-kerroksessa
   - Koordinointi Application-kerroksessa

---


##  Seuraavaksi

Hienoa! Olet saanut perustan valmiiksi. Mutta...

**Ongelma:**  
Huomasitko että `Booking` ja `Resource` entiteetit menevät suoraan API:iin? Jos asiakas lähettää ylimääräisiä kenttiä, ne menevät suoraan Domain-malliin. Tämä on tietoturva- ja suunnitteluongelma!

**Ratkaisu:** DTO:t (Data Transfer Objects)

➡️ **Jatka:** [Vaihe 2 - DTO:iden käyttöönotto](../Part2-DTOs/README.md)

---

##  Lisämateriaali

**Teoriamateriaalit:**
- [Clean Architecture](https://github.com/xamk-mire/Xamk-wiki/blob/main/C%23/fin/04-Advanced/Architecture/Clean-Architecture.md)
- [Domain-Driven Design](https://github.com/xamk-mire/Xamk-wiki/blob/main/C%23/fin/04-Advanced/Architecture/Domain-Driven-Design.md)
- [Design Principles (SOLID)](https://github.com/xamk-mire/Xamk-wiki/blob/main/C%23/fin/04-Advanced/Design-Principles.md)

**Ulkoiset linkit:**
- [Clean Architecture - Uncle Bob](https://blog.cleancoder.com/uncle-bob/2012/08/13/the-clean-architecture.html)
- [Microsoft: Common web application architectures](https://learn.microsoft.com/en-us/dotnet/architecture/modern-web-apps-azure/common-web-application-architectures)


