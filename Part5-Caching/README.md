# Vaihe 5: Caching (Välimuisti)

Tervetuloa viidenteen vaiheeseen! Tässä vaiheessa opit miten caching (välimuistitus) toteutetaan Clean Architecturessa ja miksi se on kriittinen osa suorituskykyistä API:a.

---

## Lisämateriaali

**Teoriamateriaalit:**
- [Caching Strategies](https://github.com/xamk-mire/Xamk-wiki/blob/main/C%23/fin/04-Advanced/Patterns/Caching.md)
- [Decorator Pattern](https://github.com/xamk-mire/Xamk-wiki/blob/main/C%23/fin/04-Advanced/Patterns/Decorator-Pattern.md)
- [Clean Architecture](https://github.com/xamk-mire/Xamk-wiki/blob/main/C%23/fin/04-Advanced/Architecture/Clean-Architecture.md)

**Ulkoiset linkit:**
- [Microsoft: Caching in ASP.NET Core](https://learn.microsoft.com/en-us/aspnet/core/performance/caching/memory)
- [Distributed caching in ASP.NET Core](https://learn.microsoft.com/en-us/aspnet/core/performance/caching/distributed)
- [Redis Cache](https://redis.io/)
- [Cache-Aside Pattern](https://learn.microsoft.com/en-us/azure/architecture/patterns/cache-aside)

---


## Mikä on caching?

**Caching** (välimuistitus) on tekniikka, jossa **usein haetut tulokset tallennetaan väliaikaisesti muistiin** sen sijaan että ne haettaisiin aina uudelleen tietolähteestä (tietokanta, API, laskenta).

**Esimerkki:**

```csharp
// Ilman cachea: Joka kerta haku tietolähteestä
GET /api/bookings/1  → Repository query (50ms)
GET /api/bookings/1  → Repository query (50ms)  // Sama kysely!
GET /api/bookings/1  → Repository query (50ms)  // Taas!

// Cachella: Ensimmäinen kerta repositorysta, loput muistista
GET /api/bookings/1  → Repository query (50ms) → Tallenna cacheen
GET /api/bookings/1  → Cache hit (0.5ms)      ✅ 100× nopeampi!
GET /api/bookings/1  → Cache hit (0.5ms)      ✅
```

**Miksi caching on tärkeä?**

Ilman cachea API:si:
- ❌ Tekee turhia kyselyitä tietolähteeseen
- ❌ Hidastuu korkealla kuormituksella
- ❌ Kuormittaa tietokantaa/tietolähdettä tarpeettomasti
- ❌ Maksaa enemmän (database connections, CPU)

Cachella:
- ✅ 10-100× nopeampi vastausaika
- ✅ Vähemmän tietolähteen kuormaa
- ✅ Skaalautuu paremmin (1000+ req/s)
- ✅ Parempi käyttäjäkokemus

---

## Missä tilassa ohjelma on nyt?

Olet suorittanut **Vaiheet 1-4**, jossa rakensit Clean Architecture API:n DTOilla, paginaatiolla ja Result Pattern -virheenkäsittelyllä. API:si toimii hyvin, mutta **joka pyyntö osuu aina repositoryyn/tietolähteeseen**.

**Nykyinen toteutus (InMemoryBookingRepository):**

```csharp
// Repository - hakee aina listasta
public Task<Booking?> GetByIdAsync(int id)
{
    var booking = _bookings.FirstOrDefault(b => b.Id == id);
    return Task.FromResult(booking);
}

// Jokainen pyyntö tekee haun:
GET /api/bookings/1  → Repository search  ← Haku
GET /api/bookings/1  → Repository search  ← Sama haku!
GET /api/bookings/1  → Repository search  ← Taas sama!
```

**Nykyinen ongelma:**

Sama data haetaan yhä uudelleen, vaikka se ei ole muuttunut. Tämä on tehotonta ja tuotannossa (oikealla tietokannalla) hidastaa API:a korkealla kuormituksella.

### Mitä ongelmia tämä aiheuttaa?

**Skenaario: API tuotannossa (100 käyttäjää, 1000 pyyntöä/min)**

| Aspekti | Ilman cachea | Cachella |
|---------|--------------|----------|
| **Vastausaika** | 50ms | 0.5ms (100× nopeampi) |
| **Database kyselyt/min** | 1000 | 100 (90% vähennys) |
| **Database CPU** | 80% | 10% |
| **API kustannukset** | 200€/kk | 50€/kk |

### Ongelma 1: Turhat kyselyt

**Tyypillinen skenaario:**

```csharp
// Käyttäjä lataa varaussivun
GET /api/bookings/1      → Repository (50ms)

// Käyttäjä refreshaa sivun (5 sekuntia myöhemmin)
GET /api/bookings/1      → Repository (50ms)  ← Sama data!

// Toinen käyttäjä katsoo samaa varausta
GET /api/bookings/1      → Repository (50ms)  ← Sama data taas!
```

**Ongelma:**
- Sama data haetaan 3 kertaa
- Joka kerta latenssi
- Tietolähde tekee samaa työtä yhä uudelleen

**Cache-ratkaisulla:**

```csharp
GET /api/bookings/1  → Repository (50ms) → Tallenna 5min cacheen
GET /api/bookings/1  → Cache hit (0.5ms)  ✅ Muistista!
GET /api/bookings/1  → Cache hit (0.5ms)  ✅ Muistista!
```

**Hyödyt:**
- 2/3 pyynnöistä palvellaan muistista
- 50ms → 0.5ms (100× nopeampi)
- Tietolähde tekee työn vain kerran

### Ongelma 2: Resource-tietojen toistuva haku

**Nykyinen toteutus:**

```csharp
// GetBookingsPagedUseCase
var booking = await _bookingRepository.GetByIdAsync(id);
var resource = await _resourceRepository.GetByIdAsync(booking.ResourceId);
// ↑ Resource haetaan joka kerta, vaikka se muuttuu harvoin!
```

**Ongelma:**

Resource-tiedot (kokoushuoneet, laitteet) **muuttuvat harvoin**, mutta ne haetaan **joka varauksen yhteydessä**.

**Esimerkki:**

```
10:00 - GET /api/bookings/1 → Fetch Resource "Kokoushuone A"
10:01 - GET /api/bookings/2 → Fetch Resource "Kokoushuone A"  ← Sama!
10:02 - GET /api/bookings/3 → Fetch Resource "Kokoushuone A"  ← Sama!
10:03 - GET /api/bookings/4 → Fetch Resource "Kokoushuone A"  ← Sama!
```

→ Sama resurssi haetaan 4 kertaa 3 minuutissa!

**Cachella:**

```
10:00 - GET /api/bookings/1 → Repository: Resource "Kokoushuone A" → Cache 60min
10:01 - GET /api/bookings/2 → CACHE: Resource "Kokoushuone A" ✅
10:02 - GET /api/bookings/3 → CACHE: Resource "Kokoushuone A" ✅
10:03 - GET /api/bookings/4 → CACHE: Resource "Kokoushuone A" ✅
```

### Ongelma 3: Korkea kuorma hidastaa API:a

**Benchmark ilman cachea:**

| Samanaikaiset käyttäjät | Vastausaika | Database CPU |
|------------------------|-------------|--------------|
| 10 | 50ms | 20% |
| 50 | 100ms | 60% |
| 100 | 300ms | 90% |
| 200 | **timeout** | 100% (ylikuormitus) |

**Database bottleneck:**

```
API (fast)  →  Database (slow bottleneck!)
   ↑               ↑
100 req/s       Max 50 req/s
                → Queue builds up
                → Timeouts
```

**Cachella:**

```
API (fast)  →  Cache (very fast!)  →  Database (only if needed)
   ↑               ↑                      ↑
100 req/s       90 req/s (90%)         10 req/s (10%)
```

| Samanaikaiset käyttäjät | Vastausaika | Database CPU |
|------------------------|-------------|--------------|
| 10 | 5ms | 5% |
| 50 | 10ms | 15% |
| 100 | 20ms | 25% |
| 200 | 50ms | 40% ✅ Toimii! |

### Ongelma 4: Kustannukset

**Ilman cachea:**

```
Database:
- RDS t3.medium: 100€/kk
- IOPS (50,000/day): 50€/kk
- Data transfer: 20€/kk
Total: 170€/kk
```

**Cachella (90% cache hit rate):**

```
Database:
- RDS t3.small: 50€/kk (pienempi!)
- IOPS (5,000/day): 5€/kk (90% vähemmän!)
- Data transfer: 10€/kk
Cache:
- Redis/MemoryCache: 0€ (in-memory) tai 20€ (Redis)
Total: 65-85€/kk  ✅ 50% säästö!
```

### Ongelma 5: Käyttäjäkokemus

**Hitaus näkyy käyttäjälle:**

```
Ilman cachea:
[1. Klikkaa varausta] → ⏱️ Loading... (50ms)
[2. Klikkaa toista]   → ⏱️ Loading... (50ms)
[3. Palaa edelliseen] → ⏱️ Loading... (50ms)
→ Tuntuu hitaalta!

Cachella:
[1. Klikkaa varausta] → ⏱️ Loading... (50ms)
[2. Klikkaa toista]   → ✅ Instant! (0.5ms)
[3. Palaa edelliseen] → ✅ Instant! (0.5ms)
→ Tuntuu nopealta!
```

**Vertailu:**

| Toiminto | Ilman cachea | Cachella |
|----------|--------------|----------|
| Hae varaus | 50ms | 0.5ms ✅ |
| Listaa varaukset | 200ms | 20ms ✅ |
| Hae resurssi | 30ms | 0.3ms ✅ |

---

## Miten lisätään caching?

Seuraavaksi lisäät caching:in API:isi vaihe vaiheelta. Jokaisessa vaiheessa selitetään **miksi** se tehdään ja **miten** se tehdään.

### Tavoite

Lisäät välimuistin API:isi käyttäen **Decorator Pattern** -mallia, jolloin:
- Repository-kerrokseen lisätään caching ilman että muutetaan olemassa olevaa koodia
- Use Caset pysyvät ennallaan
- Cache invalidointi (tyhjennys) tapahtuu automaattisesti Create/Update/Delete -operaatioissa

**Ennen (ilman cachea):**
```
Controller → Use Case → Repository → Tietolähde
```

**Jälkeen (cachella):**
```
Controller → Use Case → CachedRepository (Decorator) → Repository → Tietolähde
                              ↓
                           IMemoryCache
```

### Mitä tarvitset?

Caching vaatii kolme vaihetta:

1. **IMemoryCache** - ASP.NET Core:n sisäänrakennettu cache
2. **CachedRepository (Decorator)** - Wrappaa repositoryn ja lisää cachingin
3. **Cache Invalidation** - Tyhjennä cache kun data muuttuu (Create/Update/Delete)

---

## Vaihe 1: Lisää IMemoryCache

### Miksi tämä vaihe?

ASP.NET Core sisältää `IMemoryCache` -rajapinnan, joka tallentaa dataa sovelluksen muistiin. Se on:
- ✅ Nopea (in-memory)
- ✅ Helppo käyttää
- ✅ Sisäänrakennettu (.NET)
- ✅ Thread-safe

**Vaihtoehdot:**

| Cache-tyyppi | Käyttö | Nopeus | Skaalautuvuus |
|--------------|--------|--------|---------------|
| **IMemoryCache** | Yksittäinen server | ⚡ Erittäin nopea | Ei jaettu servereiden välillä |
| **IDistributedCache (Redis)** | Monta serveriä | ⚡ Nopea | Jaettu, skaalautuu |
| **In-process** | Kehitys | ⚡⚡ Nopein | Ei production |

Aloitamme IMemoryCache:lla (yksinkertaisin), mutta arkkitehtuuri tukee myöhemmin Redis:ia.

### Mitä tehdään?

**Vaihe 1A: Lisää NuGet-paketti Infrastructure-projektiin**

`IMemoryCache` on `Microsoft.Extensions.Caching.Memory` -paketissa.

📁 **BookingSystem.Infrastructure/BookingSystem.Infrastructure.csproj**

```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>net8.0</TargetFramework>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
  </PropertyGroup>

  <ItemGroup>
    <PackageReference Include="Microsoft.Extensions.Caching.Memory" Version="8.0.1" />
  </ItemGroup>

  <ItemGroup>
    <ProjectReference Include="..\BookingSystem.Domain\BookingSystem.Domain.csproj" />
    <ProjectReference Include="..\BookingSystem.Application\BookingSystem.Application.csproj" />
  </ItemGroup>
</Project>
```

Jos paketti puuttuu:

```bash
cd BookingSystem.Infrastructure
dotnet add package Microsoft.Extensions.Caching.Memory
```

**Vaihe 1B: Rekisteröi IMemoryCache DI-containeriin**

📁 **BookingSystem.API/Program.cs**

```csharp
var builder = WebApplication.CreateBuilder(args);

// ... muut palvelut ...

// Lisää Memory Cache
builder.Services.AddMemoryCache();

// ... loput ...
```

**Miksi DI-container:**
- IMemoryCache injektoidaan repositoryihin
- .NET hallitsee cache:n elinkaaren
- Thread-safe

---

## Vaihe 2: Luo CachedBookingRepository (Decorator Pattern)

### Miksi tämä vaihe?

**Decorator Pattern** mahdollistaa cachingin lisäämisen **ilman että muutetaan olemassa olevaa InMemoryBookingRepository:a**.

**Arkkitehtuuri:**

```
IBookingRepository (interface)
    ↑
    |--- InMemoryBookingRepository (alkuperäinen, data-toteutus)
    |
    |--- CachedBookingRepository (decorator, lisää cachingin)
             ↓
         käyttää InMemoryBookingRepository:a sisällään
```

**Edut:**
- ✅ Ei muuteta InMemoryBookingRepository:a (Open/Closed Principle)
- ✅ Cache on helppo poistaa (poista decorator)
- ✅ Selkeä vastuunjako (caching vs data access)

### Mitä tehdään?

**Vaihe 2A: Luo CachedBookingRepository**

📁 **BookingSystem.Infrastructure/Persistence/Cached/CachedBookingRepository.cs**

```csharp
using BookingSystem.Domain.Entities;
using BookingSystem.Domain.Repositories;
using Microsoft.Extensions.Caching.Memory;

namespace BookingSystem.Infrastructure.Persistence.Cached;

/// <summary>
/// Decorator joka lisää caching:in BookingRepository:lle
/// </summary>
public class CachedBookingRepository : IBookingRepository
{
    private readonly IBookingRepository _inner;
    private readonly IMemoryCache _cache;
    
    // Cache keys
    private const string GetByIdCacheKeyPrefix = "booking_";
    private const string GetAllCacheKey = "bookings_all";
    
    // Cache expiration
    private readonly TimeSpan _cacheDuration = TimeSpan.FromMinutes(5);
    
    public CachedBookingRepository(
        IBookingRepository inner,
        IMemoryCache cache)
    {
        _inner = inner;
        _cache = cache;
    }
    
    /// <summary>
    /// Hae varaus ID:llä (cachetettu)
    /// </summary>
    public async Task<Booking?> GetByIdAsync(int id)
    {
        string cacheKey = $"{GetByIdCacheKeyPrefix}{id}";
        
        // 1. Yritä hakea cachesta
        if (_cache.TryGetValue(cacheKey, out Booking? cachedBooking))
        {
            Console.WriteLine($"[CACHE HIT] Booking {id}");
            return cachedBooking;
        }
        
        // 2. Ei löytynyt cachesta → Hae repositorysta
        Console.WriteLine($"[CACHE MISS] Booking {id}");
        var booking = await _inner.GetByIdAsync(id);
        
        // 3. Tallenna cacheen (jos löytyi)
        if (booking != null)
        {
            var cacheOptions = new MemoryCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = _cacheDuration
            };
            _cache.Set(cacheKey, booking, cacheOptions);
        }
        
        return booking;
    }
    
    /// <summary>
    /// Hae kaikki varaukset (cachetettu)
    /// </summary>
    public async Task<List<Booking>> GetAllAsync()
    {
        // Yritä hakea cachesta
        if (_cache.TryGetValue(GetAllCacheKey, out List<Booking>? cachedBookings))
        {
            Console.WriteLine("[CACHE HIT] All bookings");
            return cachedBookings!;
        }
        
        // Ei löytynyt → Hae repositorysta
        Console.WriteLine("[CACHE MISS] All bookings");
        var bookings = await _inner.GetAllAsync();
        
        // Tallenna cacheen
        var cacheOptions = new MemoryCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = _cacheDuration
        };
        _cache.Set(GetAllCacheKey, bookings, cacheOptions);
        
        return bookings;
    }
    
    /// <summary>
    /// Hae varaukset resurssin mukaan (ei cacheteta)
    /// </summary>
    public async Task<List<Booking>> GetByResourceIdAsync(int resourceId)
    {
        return await _inner.GetByResourceIdAsync(resourceId);
    }
    
    /// <summary>
    /// Hae paginoidut varaukset (cachetettu)
    /// </summary>
    public async Task<(List<Booking> Items, int TotalCount)> GetPagedAsync(
        int page, 
        int pageSize)
    {
        string cacheKey = $"bookings_page_{page}_size_{pageSize}";
        
        if (_cache.TryGetValue(cacheKey, out (List<Booking>, int) cached))
        {
            Console.WriteLine($"[CACHE HIT] Bookings page {page}");
            return cached;
        }
        
        Console.WriteLine($"[CACHE MISS] Bookings page {page}");
        var result = await _inner.GetPagedAsync(page, pageSize);
        
        var cacheOptions = new MemoryCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = _cacheDuration
        };
        _cache.Set(cacheKey, result, cacheOptions);
        
        return result;
    }
    
    /// <summary>
    /// Lisää varaus (tyhjennä cache)
    /// </summary>
    public async Task<Booking> AddAsync(Booking booking)
    {
        var result = await _inner.AddAsync(booking);
        
        // Invalidoi cache (uusi varaus lisätty)
        InvalidateCache();
        
        return result;
    }
    
    /// <summary>
    /// Päivitä varaus (tyhjennä cache)
    /// </summary>
    public async Task<Booking> UpdateAsync(Booking booking)
    {
        var result = await _inner.UpdateAsync(booking);
        
        // Invalidoi cache (varaus muuttunut)
        InvalidateCache();
        
        return result;
    }
    
    /// <summary>
    /// Poista varaus (tyhjennä cache)
    /// </summary>
    public async Task DeleteAsync(int id)
    {
        await _inner.DeleteAsync(id);
        
        // Invalidoi cache (varaus poistettu)
        InvalidateCache();
    }
    
    /// <summary>
    /// Tarkista päällekkäisyys (ei cacheteta - kriittinen reaaliaikainen tarkistus)
    /// </summary>
    public Task<bool> HasOverlappingBookingAsync(
        int resourceId, 
        DateTime startTime, 
        DateTime endTime, 
        int? excludeBookingId = null)
    {
        // Ei cacheteta - tämä tarkistus pitää olla reaaliaikainen
        return _inner.HasOverlappingBookingAsync(
            resourceId, 
            startTime, 
            endTime, 
            excludeBookingId);
    }
    
    /// <summary>
    /// Tyhjennä koko cache
    /// </summary>
    private void InvalidateCache()
    {
        Console.WriteLine("[CACHE INVALIDATED]");
        
        // Poista "kaikki varaukset" cache
        _cache.Remove(GetAllCacheKey);
        
        // Poista paginoidut cachet (yksinkertaistettu - poistaa kaikki)
        // Tuotannossa: käytä cache regions tai tags
        // Nyt: Cache vanhenee 5 minuutissa automaattisesti
    }
}
```

**Selitys:**

**Decorator-malli:**
```csharp
private readonly IBookingRepository _inner;  // ← Alkuperäinen repository
```
- CachedBookingRepository **wrappaa** InMemoryBookingRepository:n
- Delegoi kaikki operaatiot `_inner`:lle
- Lisää cachingin väliin

**Caching-logiikka:**
```csharp
// 1. Yritä cachesta
if (_cache.TryGetValue(cacheKey, out Booking? cached))
    return cached;

// 2. Ei löytynyt → Hae repositorysta
var booking = await _inner.GetByIdAsync(id);

// 3. Tallenna cacheen
_cache.Set(cacheKey, booking, cacheOptions);
```

**Cache invalidation:**
```csharp
// Kun data muuttuu (Add/Update/Delete), tyhjennä cache
InvalidateCache();
```

**Miksi Console.WriteLine:**
- Kehityksessä näet cache hit/miss
- Tuotannossa: käytä ILogger:ia

---

## Vaihe 3: Luo CachedResourceRepository

### Miksi tämä vaihe?

**Resource-tiedot muuttuvat harvoin**, joten ne ovat **erittäin hyviä cachetettavia**.

Kokoushuoneen nimi ei muutu tunneittain, mutta sitä haetaan joka varauksen yhteydessä!

### Mitä tehdään?

📁 **BookingSystem.Infrastructure/Persistence/Cached/CachedResourceRepository.cs**

```csharp
using BookingSystem.Domain.Entities;
using BookingSystem.Domain.Repositories;
using Microsoft.Extensions.Caching.Memory;

namespace BookingSystem.Infrastructure.Persistence.Cached;

/// <summary>
/// Decorator joka lisää caching:in ResourceRepository:lle
/// </summary>
public class CachedResourceRepository : IResourceRepository
{
    private readonly IResourceRepository _inner;
    private readonly IMemoryCache _cache;
    
    private const string GetByIdCacheKeyPrefix = "resource_";
    private const string GetAllCacheKey = "resources_all";
    
    // Resources muuttuvat harvoin → pidempi cache (60min)
    private readonly TimeSpan _cacheDuration = TimeSpan.FromMinutes(60);
    
    public CachedResourceRepository(
        IResourceRepository inner,
        IMemoryCache cache)
    {
        _inner = inner;
        _cache = cache;
    }
    
    public async Task<Resource?> GetByIdAsync(int id)
    {
        string cacheKey = $"{GetByIdCacheKeyPrefix}{id}";
        
        if (_cache.TryGetValue(cacheKey, out Resource? cached))
        {
            Console.WriteLine($"[CACHE HIT] Resource {id}");
            return cached;
        }
        
        Console.WriteLine($"[CACHE MISS] Resource {id}");
        var resource = await _inner.GetByIdAsync(id);
        
        if (resource != null)
        {
            var cacheOptions = new MemoryCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = _cacheDuration,
                Priority = CacheItemPriority.High  // Resurssit ovat tärkeitä
            };
            _cache.Set(cacheKey, resource, cacheOptions);
        }
        
        return resource;
    }
    
    public async Task<List<Resource>> GetAllAsync()
    {
        if (_cache.TryGetValue(GetAllCacheKey, out List<Resource>? cached))
        {
            Console.WriteLine("[CACHE HIT] All resources");
            return cached!;
        }
        
        Console.WriteLine("[CACHE MISS] All resources");
        var resources = await _inner.GetAllAsync();
        
        var cacheOptions = new MemoryCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = _cacheDuration,
            Priority = CacheItemPriority.High
        };
        _cache.Set(GetAllCacheKey, resources, cacheOptions);
        
        return resources;
    }
    
    public async Task<Resource> AddAsync(Resource resource)
    {
        var result = await _inner.AddAsync(resource);
        InvalidateCache();
        return result;
    }
    
    public async Task<Resource> UpdateAsync(Resource resource)
    {
        var result = await _inner.UpdateAsync(resource);
        InvalidateCache();
        return result;
    }
    
    public async Task DeleteAsync(int id)
    {
        await _inner.DeleteAsync(id);
        InvalidateCache();
    }
    
    private void InvalidateCache()
    {
        Console.WriteLine("[CACHE INVALIDATED] Resources");
        _cache.Remove(GetAllCacheKey);
    }
}
```

**Miksi pidempi cache (60min)?**

```
Bookings: Muuttuvat usein (luodaan, peruutetaan) → 5min cache
Resources: Muuttuvat harvoin (kokoushuoneet pysyvät samoina) → 60min cache
```

---

## Vaihe 4: Rekisteröi Decoratorit DI-containeriin

### Miksi tämä vaihe?

Decorator-mallin käyttöönotto vaatii **oikean rekisteröintijärjestyksen** DI-containerissa.

**Tavoite:**

```
Controller
   ↓
Use Case
   ↓
IBookingRepository (→ CachedBookingRepository)
   ↓
IBookingRepository (→ InMemoryBookingRepository)
   ↓
Data (in-memory lista)
```

### Mitä tehdään?

**Vaihe 4A: Päivitä Program.cs**

📁 **BookingSystem.API/Program.cs**

```csharp
using BookingSystem.Application.UseCases.Bookings;
using BookingSystem.Application.UseCases.Resources;
using BookingSystem.Domain.Repositories;
using BookingSystem.Infrastructure.Persistence.Cached;
using BookingSystem.Infrastructure.Repositories;
using Microsoft.Extensions.Caching.Memory;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllers();

// Swagger/OpenAPI configuration
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// ============================================================
// MEMORY CACHE - ASP.NET Core:n sisäänrakennettu välimuisti
// ============================================================
builder.Services.AddMemoryCache();

// ============================================================
// REPOSITORIES with DECORATOR PATTERN for CACHING
// ============================================================
// 
// Arkkitehtuuri:
// Controller → Use Case → CachedRepository (Decorator) → InMemoryRepository
//                              ↓
//                           IMemoryCache
//
// Käytämme Singleton-elinkaarta koska InMemory-repositoryt pitävät
// datan muistissa. Oikeassa tuotantosovelluksessa EF Core:n kanssa
// käytettäisiin Scoped-elinkaarta.

// Rekisteröi alkuperäiset repositoryt (InMemory-toteutukset)
builder.Services.AddSingleton<InMemoryBookingRepository>();
builder.Services.AddSingleton<InMemoryResourceRepository>();

// Rekisteröi rajapinnat cached decoratorien kautta
// HUOM: Tämä on Decorator Pattern - CachedRepository wrappaa alkuperäisen
builder.Services.AddSingleton<IBookingRepository>(provider =>
{
    // 1. Hae alkuperäinen repository
    var innerRepository = provider.GetRequiredService<InMemoryBookingRepository>();
    
    // 2. Hae cache
    var cache = provider.GetRequiredService<IMemoryCache>();
    
    // 3. Palauta cached decorator, joka wrappaa alkuperäisen
    return new CachedBookingRepository(innerRepository, cache);
});

builder.Services.AddSingleton<IResourceRepository>(provider =>
{
    var innerRepository = provider.GetRequiredService<InMemoryResourceRepository>();
    var cache = provider.GetRequiredService<IMemoryCache>();
    
    return new CachedResourceRepository(innerRepository, cache);
});

// ============================================================
// USE CASES
// ============================================================
// Use Caset eivät tiedä cachesta - ne käyttävät vain IBookingRepository:a
// ja IResourceRepository:a. Caching on täysin läpinäkyvä!

// Booking Use Cases
builder.Services.AddScoped<CreateBookingUseCase>();
builder.Services.AddScoped<GetBookingsUseCase>();
builder.Services.AddScoped<GetBookingByIdUseCase>();
builder.Services.AddScoped<CancelBookingUseCase>();
builder.Services.AddScoped<GetBookingsPagedUseCase>();

// Resource Use Cases
builder.Services.AddScoped<CreateResourceUseCase>();
builder.Services.AddScoped<GetResourcesUseCase>();
builder.Services.AddScoped<GetResourceByIdUseCase>();

// ============================================================
// JSON SERIALIZATION
// ============================================================
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        // Serialize enums as strings (esim. "Room" instead of 0)
        options.JsonSerializerOptions.Converters.Add(
            new System.Text.Json.Serialization.JsonStringEnumConverter());
    });

var app = builder.Build();

// ============================================================
// HTTP REQUEST PIPELINE
// ============================================================
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();

app.MapControllers();

app.Run();
```

**Selitys:**

**1. Rekisteröi konkreettiset repositoryt:**
```csharp
builder.Services.AddSingleton<InMemoryBookingRepository>();  // ← Alkuperäinen
```

**2. Rekisteröi interfacet decorator:ien kautta:**
```csharp
builder.Services.AddSingleton<IBookingRepository>(provider =>
{
    var inner = provider.GetRequiredService<InMemoryBookingRepository>();  // ← Alkuperäinen
    var cache = provider.GetRequiredService<IMemoryCache>();
    return new CachedBookingRepository(inner, cache);   // ← Decorator
});
```

**3. Use Case saa CachedRepository:n:**
```csharp
public class GetBookingByIdUseCase
{
    private readonly IBookingRepository _repository;  // ← Saa CachedBookingRepository:n
    
    public GetBookingByIdUseCase(IBookingRepository repository)
    {
        _repository = repository;  // ← Injektoitu decorator
    }
}
```

**Miksi näin:**
- Use Caset eivät tiedä cachesta (Separation of Concerns)
- Cache on helppo poistaa (poista decorator)
- Open/Closed Principle (ei muuteta Use Caseja)

---

## Vaihe 5: Testaa caching!

### Miksi testaus?

Varmistat että:
- ✅ Cache toimii (cache hit/miss)
- ✅ Data palautuu oikein
- ✅ Cache invalidation toimii (data päivittyy)
- ✅ Performance paranee (10-100× nopeampi)

### Mitä tehdään?

**Vaihe 5A: Käynnistä sovellus**

```bash
cd BookingSystem.API
dotnet run
```

**Vaihe 5B: Testaa cache hit/miss**

📁 **BookingSystem.API/BookingSystem.API.http**

```http
### 1. Hae resurssit ensimmäistä kertaa (CACHE MISS)
GET http://localhost:5000/api/resources

# Konsolissa pitäisi näkyä:
# [CACHE MISS] All resources

### 2. Hae resurssit uudelleen (CACHE HIT)
GET http://localhost:5000/api/resources

# Konsolissa pitäisi näkyä:
# [CACHE HIT] All resources
# ✅ 100× nopeampi!

### 3. Hae yksittäinen resurssi (CACHE MISS)
GET http://localhost:5000/api/resources/1

# [CACHE MISS] Resource 1

### 4. Hae sama resurssi (CACHE HIT)
GET http://localhost:5000/api/resources/1

# [CACHE HIT] Resource 1

### 5. Luo uusi varaus (invalidoi cache)
POST http://localhost:5000/api/bookings
Content-Type: application/json

{
  "resourceId": 1,
  "bookedBy": "Marko",
  "startTime": "2026-02-05T10:00:00",
  "endTime": "2026-02-05T12:00:00"
}

# Konsolissa:
# [CACHE INVALIDATED]

### 6. Hae listaus (pitäisi olla CACHE MISS, koska invalidoitu)
GET http://localhost:5000/api/bookings/paged?page=1&pageSize=10

# [CACHE MISS] Bookings page 1

### 7. Hae sama listaus uudelleen (CACHE HIT)
GET http://localhost:5000/api/bookings/paged?page=1&pageSize=10

# [CACHE HIT] Bookings page 1
```

**Vaihe 5C: Mittaa performance**

**Odotettavat tulokset konsolissa:**

```
Ensimmäinen pyyntö (CACHE MISS):
[CACHE MISS] Resource 1

Toinen pyyntö (CACHE HIT):
[CACHE HIT] Resource 1  ✅ Nopeampi!
```

**Vertailu:**

| Pyyntö | Cache | Parannus |
|--------|-------|----------|
| 1. GET /api/resources | Miss | - |
| 2. GET /api/resources | **Hit** | ✅ Nopeampi |
| 3. GET /api/bookings/1 | Miss | - |
| 4. GET /api/bookings/1 | **Hit** | ✅ Nopeampi |

---

## Vaihe 6 (Bonus): Cache-strategiat ja parannus

### Miksi tämä vaihe?

Nykyinen toteutus on yksinkertainen, mutta tuotannossa voit haluta:
- **Sliding expiration** - Cache vanhenee jos ei käytetä
- **Cache priorities** - Tärkeät datat pysyvät pidempään
- **Tagged cache** - Tyhjennä vain tietyt cachet
- **Distributed cache (Redis)** - Jaettu cache monelle serverille

### Mitä tehdään?

**Vaihe 6A: Sliding Expiration**

**Absolute vs Sliding:**

```csharp
// Absolute: Cache vanhenee 5min jälkeen (riippumatta käytöstä)
AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5)

// Sliding: Cache vanhenee jos ei käytetä 5min
SlidingExpiration = TimeSpan.FromMinutes(5)
// ↑ Joka käyttö resetoi ajan
```

**Muutos:**

```csharp
var cacheOptions = new MemoryCacheEntryOptions
{
    // Sliding: Jos data käytetään, se pysyy cachessa
    SlidingExpiration = TimeSpan.FromMinutes(5),
    
    // Absolute: Maksimiaika cachessa (esim. 60min)
    AbsoluteExpirationRelativeToNow = TimeSpan.FromHours(1)
};
```

**Käyttötapaus:**

```
Suositut varaukset: Pysyvät cachessa (käytetään usein)
Harvinaiset varaukset: Poistuvat 5min jälkeen (ei käytetä)
```

**Vaihe 6B: Cache Priority**

```csharp
var cacheOptions = new MemoryCacheEntryOptions
{
    AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(60),
    Priority = CacheItemPriority.High  // ← Resources ovat tärkeitä
};

// vs.

var cacheOptions = new MemoryCacheEntryOptions
{
    AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5),
    Priority = CacheItemPriority.Normal  // ← Bookings vähemmän tärkeitä
};
```

**Miksi:**
- Kun muisti loppuu, Normal-priority poistetaan ensin
- High-priority pysyy pidempään

**Vaihe 6C: Cache Metrics**

**Lisää cache-statistiikka:**

```csharp
public class CacheStatistics
{
    public long Hits { get; set; }
    public long Misses { get; set; }
    public double HitRate => Hits + Misses > 0 
        ? (double)Hits / (Hits + Misses) * 100 
        : 0;
}

// CachedBookingRepository:ssä
private static readonly CacheStatistics _stats = new();

public async Task<Booking?> GetByIdAsync(int id)
{
    if (_cache.TryGetValue(cacheKey, out Booking? cached))
    {
        _stats.Hits++;
        return cached;
    }
    
    _stats.Misses++;
    // ...
}
```

**Lisää endpoint statistiikkaan:**

```csharp
[HttpGet("cache/stats")]
public ActionResult GetCacheStats()
{
    return Ok(new
    {
        hits = CacheStatistics.Hits,
        misses = CacheStatistics.Misses,
        hitRate = $"{CacheStatistics.HitRate:F2}%"
    });
}
```

**Esimerkki:**

```http
GET http://localhost:5000/api/bookings/cache/stats

{
  "hits": 450,
  "misses": 50,
  "hitRate": "90.00%"
}
```

**90% hit rate** = Loistava tulos! ✅

**Vaihe 6D: Distributed Cache (Redis) - Teoriaa (tulee julkaisu kurssilla), ei tarvise tehdä**

**Miksi Redis:**

| Aspekti | IMemoryCache | Redis (IDistributedCache) |
|---------|--------------|---------------------------|
| **Sijainti** | Server-muisti | Erillinen palvelin |
| **Skaalautuvuus** | Yksittäinen server | Monta serveriä |
| **Persistenssi** | Häviää restartin yhteydessä | Voidaan tallentaa levylle |
| **Nopeus** | ⚡⚡ Nopein | ⚡ Nopea (verkko-overhead) |
| **Käyttö** | Kehitys, pienet sovellukset | Tuotanto, skaalaavat sovellukset |

**Redis-toteutus (esimerkki):**

```bash
dotnet add package Microsoft.Extensions.Caching.StackExchangeRedis
```

```csharp
// Program.cs
builder.Services.AddStackExchangeRedisCache(options =>
{
    options.Configuration = "localhost:6379";
});

// CachedRepository käyttää IDistributedCache:a
public class CachedBookingRepository
{
    private readonly IDistributedCache _cache;
    
    public async Task<Booking?> GetByIdAsync(int id)
    {
        string cacheKey = $"booking_{id}";
        
        // Hae Redis:istä (serialisoituna)
        var cachedData = await _cache.GetStringAsync(cacheKey);
        if (cachedData != null)
            return JsonSerializer.Deserialize<Booking>(cachedData);
        
        // Hae repositorysta
        var booking = await _inner.GetByIdAsync(id);
        
        // Tallenna Redis:iin
        await _cache.SetStringAsync(
            cacheKey, 
            JsonSerializer.Serialize(booking),
            new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5)
            });
        
        return booking;
    }
}
```

**Milloin Redis:**
- Monta API-serveriä (load balanced)
- Cache pitää jakaa servereiden välillä
- Tuotanto-sovellukset

---

## Yhteenveto

### Mitä teit?

Lisäsit caching:in API:isi käyttäen Decorator Pattern -mallia:

1. ✅ **IMemoryCache** - ASP.NET Core:n sisäänrakennettu cache
2. ✅ **CachedBookingRepository** - Wrappaa repositoryn ja lisää cachingin
3. ✅ **CachedResourceRepository** - Cache resursseille (pidempi TTL)
4. ✅ **DI-rekisteröinti** - Decorator-malli DI-containerissa
5. ✅ **Cache invalidation** - Tyhjennä cache kun data muuttuu
6. ✅ **Testaus ja mittaus** - Todista performance-parannus

### Mitä opit?

**Caching:**
- Välimuisti vähentää tietolähteen kuormaa
- 10-100× nopeampi vastausaika
- Cache hit/miss -konsepti

**Decorator Pattern:**
- Lisää toiminnallisuutta ilman alkuperäisen koodin muuttamista
- Selkeä vastuunjako (caching vs data access)
- Open/Closed Principle

**Cache-strategiat:**
- **Absolute expiration** - Vanhenee ajan jälkeen
- **Sliding expiration** - Vanhenee jos ei käytetä
- **Cache invalidation** - Tyhjennä kun data muuttuu
- **Cache priorities** - Tärkeät datat pidempään muistissa

**Edut:**
- ✅ 100× nopeampi (0.5ms vs 50ms)
- ✅ 90% vähemmän tietolähde-kyselyitä
- ✅ Parempi käyttäjäkokemus
- ✅ Alhaisemmat kustannukset

### API ennen ja jälkeen

**Ennen (ilman cachea):**
```
GET /api/bookings/1  → Repository (50ms)
GET /api/bookings/1  → Repository (50ms)  ← Turha kysely!
GET /api/bookings/1  → Repository (50ms)  ← Turha kysely!

10 pyyntöä = 10 kyselyä (500ms yhteensä)
```

**Jälkeen (cachella):**
```
GET /api/bookings/1  → Repository (50ms) → Cache
GET /api/bookings/1  → Cache (0.5ms)   ✅
GET /api/bookings/1  → Cache (0.5ms)   ✅

10 pyyntöä = 1 kysely + 9 cache hit:iä (51ms yhteensä)
→ 10× nopeampi! ✅
```

**Paremmuus:**
- 90% vähemmän kyselyitä
- 10-100× nopeampi
- Skaalautuu paremmin

---

## Valmis ratkaisu

Valmis esimerkkiratkaisu löytyy kansiosta `Solution/`. Käynnistä se:

```bash
cd Solution
dotnet run --project BookingSystem.API
```

Swagger UI: http://localhost:5000/swagger

**Testaa cache hit/miss seuraamalla konsolista viestejä!**

---

## Seuraavaksi

Olet nyt suorittanut **Vaiheet 1-5**! Sinulla on nyt:

1. ✅ Clean Architecture -sovellus
2. ✅ DTO:t (Input/Output separation)
3. ✅ Paginaatio (skaalautuvuus)
4. ✅ Result Pattern (virheenkäsittely)
5. ✅ Caching (performance)



---


