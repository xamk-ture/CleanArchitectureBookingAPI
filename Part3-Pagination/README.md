# Vaihe 3: Paginaatio

Tervetuloa kolmanteen vaiheeseen! Tässä vaiheessa opit miten paginaatio toteutetaan Clean Architecturessa ja miksi se on kriittinen osa tuotantovalmista API:a.

---

## Mikä on paginaatio?

**Paginaatio** (pagination, sivutus) on tekniikka, jossa **suuret datamäärät jaetaan pienempiin sivuihin** (pages). Sen sijaan että API palauttaisi kaikki 10,000 varausta kerralla, se palauttaa esimerkiksi 10 varausta per sivu.

**Esimerkki:**

```http
GET /api/bookings?page=1&pageSize=10  ← Sivu 1: varaukset 1-10
GET /api/bookings?page=2&pageSize=10  ← Sivu 2: varaukset 11-20
```

**Miksi paginaatio on tärkeä?**

Ilman paginaatiota API:si:
- ❌ Hidastuu eksponentiaalisesti datan kasvaessa
- ❌ Kuluttaa liikaa muistia (Out of Memory)
- ❌ Kaataa mobiililaitteet
- ❌ Toimii huonosti hitailla verkkoyhteyksillä

Paginaatiolla:
- ✅ Nopea lataus (0.1s vs 10s)
- ✅ Vakaa muistinkäyttö
- ✅ Skaalautuu miljooniin riveihin
- ✅ Parempi käyttäjäkokemus

---

## Missä tilassa ohjelma on nyt?

Olet suorittanut **Vaiheen 2**, jossa lisäsit DTO:t API:isi. API:si rakenne on nyt:

```
GET /api/bookings          → Palauttaa KAIKKI varaukset (ongelma!)
GET /api/bookings/{id}     → Palauttaa yhden varauksen
POST /api/bookings         → Luo varauksen
```

**Nykyinen ongelma:**

`GET /api/bookings` -endpoint palauttaa **kaikki varaukset kerralla**. Tämä toimii hyvin kehitysvaiheessa (10-100 varausta), mutta tuotannossa se aiheuttaa vakavia ongelmia.

### Mitä ongelmia tämä aiheuttaa?

**Skenaario: Järjestelmä kehityksessä vs tuotannossa**

| Tilanne | Kehitys (10 varausta) | Tuotanto (10,000 varausta) |
|---------|----------------------|---------------------------|
| **Latausaika** | 0.1s ✅ | 10s ❌ |
| **JSON size** | 2 KB ✅ | 2 MB ❌ |
| **Memory (server)** | 10 KB ✅ | 10 MB ❌ |
| **Mobile (3G)** | Toimii ✅ | 16s lataus ❌ |

### Ongelma 1: Server Performance

```csharp
// Hakee KAIKKI rivit
var bookings = await _context.Bookings.ToListAsync();
// → 10,000 riviä → 10s lataus, 10 MB memory, 2 MB JSON
```

| Rivejä | Latausaika | Memory |
|--------|-----------|--------|
| 100 | 0.5s | 100 KB |
| 10,000 | 10s | 10 MB |

**Seuraukset:**
- Server: 10 MB per request
- Client: 10,000 DOM-elementtiä → Browser jäätyy
- Mobile: Kaatuu (out of memory)

### Ongelma 2: Bandwidth

**Mobile-käyttäjä (3G ~125 KB/s):**
- 10 varausta (2 KB): 0.02s ✅
- 10,000 varausta (2 MB): 16s ❌

### Ongelma 3: Käyttäjäkokemus

**Ilman paginaatiota:**
- Odottaa 10s että kaikki latautuu
- 10,000 riviä → loputtomasti scrollausta
- Vaikea löytää etsimänsä

**Paginaatiolla:**
- 0.1s lataus
- 10 riviä kerralla (selkeä)
- "Showing 1-10 of 10,000"

### Ongelma 4: Database

**Ilman paginaatiota:**
```sql
SELECT * FROM Bookings;  -- Full table scan, 500ms
```

**Paginaatiolla:**
```sql
SELECT * FROM Bookings
ORDER BY CreatedAt DESC
OFFSET 0 ROWS FETCH NEXT 10 ROWS ONLY;  -- Index scan, 10ms (50× nopeampi!)
```

### Ongelma 5: Skalautuvuus

**100 samanaikaista käyttäjää:**
- Ilman: 1,000,000 riviä, 1 GB memory → Kaatuu ❌
- Paginaatiolla: 1,000 riviä, 1 MB memory → OK ✅

---

## Miten lisätään paginaatio?

Seuraavaksi lisäät paginaation API:isi vaihe vaiheelta. Jokaisessa vaiheessa selitetään **miksi** se tehdään ja **miten** se tehdään.

### Tavoite

Muutat nykyisen endpointin:
```
GET /api/bookings → Palauttaa KAIKKI varaukset
```

Uudeksi paginoiduksi endpointiksi:
```
GET /api/bookings/paged?page=1&pageSize=10 → Palauttaa 10 varausta kerralla
```

### Mitä tarvitset?

Paginaatio vaatii neljä komponenttia:

1. **PagedResult<T>** - Wrapper joka sisältää tulokset + meta-datan
2. **PaginationRequest** - Input-validointi (estää DoS-hyökkäykset)
3. **Repository-metodi** - Tietokannan paginoitu haku
4. **Use Case + Controller** - Liimataan kaikki yhteen

Toteutat nämä järjestyksessä, sillä jokainen riippuu edellisestä.

---

## Vaihe 1: Luo PagedResult<T> wrapper

### Miksi tämä vaihe?

Nykyinen endpointisi palauttaa vain listan:

```csharp
[HttpGet]
public List<BookingResponseDto> GetAll() 
{
    return bookings;  // ← Client ei tiedä: Montako sivua on? Onko lisää?
}
```

**Ongelma:** Client ei saa tarvitsemaansa meta-dataa:
- ❓ Montako sivua on yhteensä?
- ❓ Onko seuraava sivu olemassa?
- ❓ Millä sivulla olen nyt?

**Ratkaisu:** Luo wrapper joka palauttaa **sekä datan että meta-datan**.

### Mitä tehdään?

Luo uusi luokka `PagedResult<T>` joka wrappaa tulokset:

**📁 BookingSystem.Application/Common/PagedResult.cs**

```csharp
namespace BookingSystem.Application.Common;

/// <summary>
/// Paginoidun haun tulos: data + meta-data
/// </summary>
public class PagedResult<T>
{
    // Data
    public List<T> Items { get; set; } = new();
    
    // Meta-data
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalCount { get; set; }
    public int TotalPages { get; set; }
    
    // Apurit navigointiin
    public bool HasPreviousPage => Page > 1;
    public bool HasNextPage => Page < TotalPages;
    
    public PagedResult()
    {
    }
    
    public PagedResult(List<T> items, int page, int pageSize, int totalCount)
    {
        Items = items;
        Page = page;
        PageSize = pageSize;
        TotalCount = totalCount;
        
        // Laske sivujen määrä: Ceiling(totalCount / pageSize)
        // Esim: 25 varausta, pageSize 10 → 3 sivua
        TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize);
    }
}
```

**Miksi kukin kenttä:**

| Kenttä | Miksi | Client käyttää |
|--------|-------|----------------|
| `Items` | Sivun tulokset | Renderöi listan |
| `Page` | Nykyinen sivu | "Sivu 2/10" |
| `PageSize` | Rivejä per sivu | "10 per sivu" |
| `TotalCount` | Kaikkien määrä | "1000 varausta" |
| `TotalPages` | Sivujen määrä | Sivunumerot 1,2,3... |
| `HasPreviousPage` | Onko edellinen? | Disabloi Previous-nappi |
| `HasNextPage` | Onko seuraava? | Disabloi Next-nappi |

**Miksi generic `<T>`?**

Sama wrapper toimii kaikille listauksille:
```csharp
PagedResult<BookingResponseDto>   // Varaukset
PagedResult<ResourceResponseDto>  // Resurssit
PagedResult<UserDto>              // Käyttäjät
```

---

## Vaihe 2: Luo PaginationRequest validointi

### Miksi tämä vaihe?

Client voi lähettää mitä tahansa arvoja:

```http
GET /api/bookings/paged?page=-5&pageSize=999999999
```

**Mitä tapahtuu:**
```csharp
Skip((-5 - 1) * 999999999)  // ← Negatiivinen → Exception!
Take(999999999)              // ← 1 miljardi riviä → Out of Memory!
```

**Server kaatuu!** ❌

**Ratkaisu:** Validoi ja sanitoi input-arvot ennen käyttöä.

### Mitä tehdään?

Luo `PaginationRequest` joka validoi parametrit:

**📁 BookingSystem.Application/Common/PaginationRequest.cs**

```csharp
namespace BookingSystem.Application.Common;

/// <summary>
/// Paginaatiopyynnön parametrit + validointi
/// </summary>
public class PaginationRequest
{
    public int Page { get; set; } = 1;         // Default: 1
    public int PageSize { get; set; } = 10;    // Default: 10
    
    /// <summary>
    /// Validoi ja korjaa virheelliset arvot
    /// </summary>
    public void Validate()
    {
        // Estä negatiiviset/nolla sivut
        if (Page < 1)
            Page = 1;
        
        // Estä negatiiviset/nolla koot
        if (PageSize < 1)
            PageSize = 10;
        
        // Estä liian suuret koot (DoS-suojaus!)
        if (PageSize > 100)
            PageSize = 100;
    }
}
```

**Miksi validointi:**

| Tarkistus | Miksi | Ilman mitä tapahtuisi |
|-----------|-------|----------------------|
| `Page < 1 → 1` | Skip-laskenta | `Skip(-10)` → Exception |
| `PageSize < 1 → 10` | Take-laskenta | `Take(-5)` → Exception |
| `PageSize > 100 → 100` | DoS-suojaus | 1M riviä → Out of Memory |

**Käytännön esimerkki - DoS-hyökkäys:**

```http
GET /api/bookings/paged?pageSize=999999999
```

**Ilman validointia:**
```csharp
Take(999999999);  // ← Server kaatuu!
```

**Validoinnilla:**
```csharp
request.Validate();  // pageSize = 999999999 → 100
Take(100);           // ← Max 100 riviä, server OK!
```

---

## Vaihe 3: Päivitä Repository

### Miksi tämä vaihe?

Nykyinen repository palauttaa kaikki rivit:

```csharp
Task<List<Booking>> GetAllAsync();  // ← Ei rajoja!
```

**Ongelma:** Use Case tarvitsee kaksi tietoa:
1. **Sivun tulokset** (esim. rivit 11-20)
2. **Kokonaismäärän** (esim. 1000 varausta) → Lasketaan `TotalPages`

**Ratkaisu:** Uusi metodi joka palauttaa molemmat yhdessä Tuplessa.

### Mitä tehdään?

**Vaihe 3A: Lisää interface-metodi**

**📁 BookingSystem.Domain/Repositories/IBookingRepository.cs**

```csharp
public interface IBookingRepository
{
    // Vanhat metodit...
    Task<List<Booking>> GetAllAsync();
    Task<Booking?> GetByIdAsync(int id);
    // ...
    
    // UUSI: Paginoitu haku
    /// <summary>
    /// Hakee paginoidut varaukset
    /// </summary>
    /// <returns>Tuple: (Sivun rivit, Kaikkien määrä)</returns>
    Task<(List<Booking> Items, int TotalCount)> GetPagedAsync(int page, int pageSize);
}
```

**Miksi Tuple?**

Yksi tietokantakutsu, kaksi palautusarvoa:

```csharp
// ❌ Huono: Kaksi kutsua
var items = await GetPagedAsync(page, pageSize);
var count = await GetTotalCountAsync();  // ← Toinen kysely!

// ✅ Hyvä: Yksi kutsu
var (items, count) = await GetPagedAsync(page, pageSize);
```

**Vaihe 3B: Toteuta In-Memory versio**

**📁 BookingSystem.Infrastructure/Repositories/InMemoryBookingRepository.cs**

```csharp
public async Task<(List<Booking> Items, int TotalCount)> GetPagedAsync(
    int page, 
    int pageSize)
{
    // 1. Laske kokonaismäärä (tarvitaan TotalPages:iin)
    var totalCount = _bookings.Count;
    
    // 2. Hae VAIN tämän sivun rivit
    var items = _bookings
        .OrderByDescending(b => b.CreatedAt)  // Uusimmat ensin
        .Skip((page - 1) * pageSize)          // Hyppää aikaisemmat sivut
        .Take(pageSize)                        // Ota tämän sivun rivit
        .ToList();
    
    // 3. Palauta molemmat
    return (items, totalCount);
}
```

**Skip/Take -laskenta:**

```
Kaava: Skip((page - 1) * pageSize)

Sivu 1, pageSize 10: Skip(0)  → Rivit 1-10
Sivu 2, pageSize 10: Skip(10) → Rivit 11-20
Sivu 3, pageSize 10: Skip(20) → Rivit 21-30
```

**Visualisaatio:**

```
Tietokanta (järjestetty):
[1][2][3][4][5][6][7][8][9][10][11][12][13][14][15]...

Sivu 1: Skip(0), Take(10)
[1][2][3][4][5][6][7][8][9][10]

Sivu 2: Skip(10), Take(10)
                           [11][12][13][14][15]...
```

---

## Vaihe 4: Luo Use Case

### Miksi tämä vaihe?

Use Case orkesteroi logiikan:
1. **Validoi** input
2. **Hae** data repositorysta
3. **Mappi** Domain → DTO
4. **Wrappaa** PagedResult:iin

**Miksi uusi Use Case eikä päivitä vanhaa?**

- Vanha: Palauttaa `List<DTO>`
- Uusi: Palauttaa `PagedResult<DTO>`
- Eri palautustyyppi → eri Use Case (Single Responsibility)
- Vanhat clientit toimivat edelleen (backward compatibility)

### Mitä tehdään?

**📁 BookingSystem.Application/UseCases/Bookings/GetBookingsPagedUseCase.cs**

```csharp
using BookingSystem.Application.Common;
using BookingSystem.Application.DTOs.Bookings;
using BookingSystem.Domain.Repositories;

namespace BookingSystem.Application.UseCases.Bookings;

public class GetBookingsPagedUseCase
{
    private readonly IBookingRepository _bookingRepository;
    private readonly IResourceRepository _resourceRepository;
    
    public GetBookingsPagedUseCase(
        IBookingRepository bookingRepository,
        IResourceRepository resourceRepository)
    {
        _bookingRepository = bookingRepository;
        _resourceRepository = resourceRepository;
    }
    
    public async Task<PagedResult<BookingResponseDto>> ExecuteAsync(
        PaginationRequest request)
    {
        // 1. VALIDOI input
        request.Validate();
        
        // 2. HAE data repositorysta
        var (bookings, totalCount) = await _bookingRepository.GetPagedAsync(
            request.Page, 
            request.PageSize);
        
        // 3. MAPPI Domain → DTO
        var dtos = new List<BookingResponseDto>();
        foreach (var booking in bookings)
        {
            var resource = await _resourceRepository.GetByIdAsync(booking.ResourceId);
            
            dtos.Add(new BookingResponseDto
            {
                Id = booking.Id,
                ResourceId = booking.ResourceId,
                ResourceName = resource?.Name ?? "Unknown",
                BookedBy = booking.BookedBy,
                StartTime = booking.StartTime,
                EndTime = booking.EndTime,
                Status = booking.Status.ToString(),
                CreatedAt = booking.CreatedAt
            });
        }
        
        // 4. WRAPPAA PagedResult:iin
        return new PagedResult<BookingResponseDto>(
            dtos,
            request.Page,
            request.PageSize,
            totalCount);  // ← TotalPages lasketaan automaattisesti!
    }
}
```

**Vaihe vaiheelta:**

| Vaihe | Miksi |
|-------|-------|
| **Validate** | Estää virheelliset arvot → Ei kaadu |
| **Fetch** | Repository palauttaa (rivit, määrä) |
| **Map** | Domain → DTO, lisää ResourceName |
| **Wrap** | PagedResult laskee TotalPages yms. |

---

## Vaihe 5: Lisää Controller endpoint

### Miksi tämä vaihe?

Tarvitset **uuden endpointin** paginaatiolle. Älä muuta vanhaa!

**Miksi ei muuta vanhaa?**

```csharp
// Vanha
[HttpGet]  // GET /api/bookings
public List<BookingResponseDto> GetAll()  // ← Palauttaa listan

// Jos muutat paginoiduksi:
public PagedResult<BookingResponseDto> GetAll()  // ← Breaking change!
```

**Ongelma:** Vanhat clientit hajoavat (odottavat listaa, saavat wrapperin).

**Ratkaisu:** Uusi endpoint `/api/bookings/paged`.

### Mitä tehdään?

**Vaihe 5A: Päivitä Controller**

**📁 BookingSystem.API/Controllers/BookingsController.cs**

```csharp
[ApiController]
[Route("api/[controller]")]
public class BookingsController : ControllerBase
{
    private readonly GetBookingsUseCase _getBookingsUseCase;
    private readonly GetBookingsPagedUseCase _getBookingsPagedUseCase;
    
    public BookingsController(
        GetBookingsUseCase getBookingsUseCase,
        GetBookingsPagedUseCase getBookingsPagedUseCase)
    {
        _getBookingsUseCase = getBookingsUseCase;
        _getBookingsPagedUseCase = getBookingsPagedUseCase;
    }
    
    /// <summary>
    /// Hae kaikki varaukset (vanha, ei paginaatiota)
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<List<BookingResponseDto>>> GetAll()
    {
        var result = await _getBookingsUseCase.ExecuteAsync();
        return Ok(result);
    }
    
    /// <summary>
    /// Hae paginoidut varaukset (SUOSITELTU)
    /// </summary>
    [HttpGet("paged")]
    public async Task<ActionResult<PagedResult<BookingResponseDto>>> GetPaged(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10)
    {
        var request = new PaginationRequest 
        { 
            Page = page, 
            PageSize = pageSize 
        };
        
        var result = await _getBookingsPagedUseCase.ExecuteAsync(request);
        return Ok(result);
    }
}
```

**Miksi kullakin:**

| Elementti | Miksi |
|-----------|-------|
| `[HttpGet("paged")]` | URL: `/api/bookings/paged` (ei rikko vanhaa) |
| `[FromQuery]` | Parametrit URL:sta: `?page=2&pageSize=20` |
| `page = 1, pageSize = 10` | Default-arvot (toimii ilman parametreja) |
| `ActionResult<PagedResult<T>>` | Voit palauttaa eri HTTP status codet |

**Vaihe 5B: Rekisteröi DI**

**📁 BookingSystem.API/Program.cs**

```csharp
// Use Cases
builder.Services.AddScoped<GetBookingsUseCase>();       // Vanha
builder.Services.AddScoped<GetBookingsPagedUseCase>();  // UUSI
```

**Miksi `AddScoped`?**
- Yksi instanssi per HTTP request
- Turvallinen concurrent requesteille

---

## Vaihe 6: Testaa!

### Miksi testaus?

Varmistat että:
- ✅ Skip/Take laskenta toimii (oikeat rivit)
- ✅ Meta-data on oikein (totalPages, hasNextPage)
- ✅ Validointi suojaa (ei kaadu)
- ✅ Edge caset toimivat (tyhjä sivu, viimeinen sivu)

### Mitä tehdään?

**Luo testit:** `BookingSystem.API/BookingSystem.API.http`

```http
### 1. Ensimmäinen sivu (default)
GET http://localhost:5000/api/bookings/paged?page=1&pageSize=10

### 2. Toinen sivu
GET http://localhost:5000/api/bookings/paged?page=2&pageSize=10

### 3. Default-arvot (ei parametreja)
GET http://localhost:5000/api/bookings/paged

### 4. Invalid page (validointi)
GET http://localhost:5000/api/bookings/paged?page=-5&pageSize=10

### 5. DoS-suojaus
GET http://localhost:5000/api/bookings/paged?page=1&pageSize=9999

### 6. Tyhjä sivu
GET http://localhost:5000/api/bookings/paged?page=999&pageSize=10
```

**Odotettu vastaus (sivu 1):**

```json
{
  "items": [
    { "id": 1, "resourceName": "Kokoushuone A", "bookedBy": "Marko" },
    // ... 9 riviä lisää
  ],
  "page": 1,
  "pageSize": 10,
  "totalCount": 25,
  "totalPages": 3,              // ← Ceiling(25/10) = 3
  "hasPreviousPage": false,     // ← Sivu 1 → ei edellistä
  "hasNextPage": true           // ← 1 < 3 → on seuraava
}
```

**Testauschecklista:**

**Perustoiminnallisuus:**
- ✅ `items` sisältää oikean määrän varauksia
- ✅ `page` vastaa pyydettyä
- ✅ `totalPages` = `Ceiling(totalCount / pageSize)`
- ✅ `hasPreviousPage` = false kun page = 1
- ✅ `hasNextPage` = true kun page < totalPages

**Validointi:**
- ✅ `page < 1` → korjataan `1`
- ✅ `pageSize < 1` → korjataan `10`
- ✅ `pageSize > 100` → korjataan `100`

**Edge caset:**
- ✅ Default-arvot toimivat (ei parametreja)
- ✅ Viimeinen sivu (vähemmän riviä)
- ✅ Tyhjä sivu ei kaada

**Yleiset virheet:**

**1. TotalPages väärin**

```csharp
// ❌ Väärin (integer division)
TotalPages = totalCount / pageSize;  // 25/10 = 2

// ✅ Oikein (ceiling)
TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize);  // 3
```

**2. Skip väärin**

```csharp
// ❌ Väärin
.Skip(page * pageSize)  // Sivu 2 → Skip(20) → Aloittaa rivistä 21!

// ✅ Oikein
.Skip((page - 1) * pageSize)  // Sivu 2 → Skip(10) → Rivistä 11
```

---

## Yhteenveto

### Mitä teit?

Lisäsit paginaation API:isi seuraavilla komponenteilla:

1. ✅ **PagedResult<T>** - Wrapper (data + meta-data)
2. ✅ **PaginationRequest** - Validointi (DoS-suojaus)
3. ✅ **Repository.GetPagedAsync** - Skip/Take-haku
4. ✅ **GetBookingsPagedUseCase** - Orkestrointi
5. ✅ **Controller endpoint** - `/api/bookings/paged`

### Mitä opit?

- **Offset-based pagination:** `Skip((page-1) × pageSize).Take(pageSize)`
- **Meta-data:** totalPages, hasNextPage, hasPreviousPage
- **Validointi:** Estä DoS-hyökkäykset (pageSize > 100 → 100)
- **Tuple-palautus:** `(Items, TotalCount)` yhdessä kyselyssä
- **Backward compatibility:** Uusi endpoint, vanhat toimivat

### API ennen ja jälkeen

**Ennen:**
```
GET /api/bookings → 10,000 riviä, 10s, 10 MB ❌
```

**Jälkeen:**
```
GET /api/bookings/paged?page=1&pageSize=10 → 10 riviä, 0.1s, 10 KB ✅
```

**Performance-parannus:**
- 100× nopeampi lataus
- 1000× vähemmän muistia
- Skaalautuu miljooniin riveihin

---

## Seuraavaksi

Hienoa! API:si skaalautuu nyt paremmin. Mutta...

**Ongelma:**
Virheenkäsittely on sekavaa. Exceptionit lentävät joka suuntaan, ja controllerissa on try-catch -lohkoja kaikkialla.

**Ratkaisu:** Result Pattern

➡️ **Jatka:** [Vaihe 4 - Result Pattern](../Part4-ResultPattern/README.md)

---

## Lisämateriaali

**Teoriamateriaalit:**
- [Pagination Patterns](https://github.com/xamk-mire/Xamk-wiki/blob/main/C%23/fin/04-Advanced/Patterns/Pagination.md)

**Ulkoiset linkit:**
- [Microsoft: Pagination in REST APIs](https://learn.microsoft.com/en-us/azure/architecture/best-practices/api-design#pagination)

---

**Onneksi olkoon!** Olet suorittanut Vaiheen 3!

- ✅ Toteuttaa Offset-based pagination (Skip/Take)
- ✅ Luoda `PagedResult<T>` wrapperin
- ✅ Validoida pagination-parametrit (DoS-suojaus)
- ✅ Käyttää query parametreja API:ssa
- ✅ Laskea sivujen määrän oikein
- ✅ Ymmärrät miksi paginaatio on kriittinen tuotannossa

---

