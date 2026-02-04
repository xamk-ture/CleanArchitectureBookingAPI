# Vaihe 2: DTO:iden käyttöönotto

Tervetuloa toiseen vaiheeseen! Tässä vaiheessa opit miksi Domain-entiteettien palauttaminen suoraan API:sta on ongelma ja miten DTO:t (Data Transfer Objects) ratkaisevat tämän.

## 📚 Tavoitteet

Tämän vaiheen jälkeen:

- ✅ Ymmärrät mikä on DTO ja miksi sitä käytetään
- ✅ Osaat erottaa Input ja Output DTO:t
- ✅ Ymmärrät Over-posting ja Under-posting ongelmat
- ✅ Osaat toteuttaa mapping Domain ↔ DTO
- ✅ Näet konkreettisesti miten DTO:t parantavat arkkitehtuuria


##  Data Transfer Objects (DTOs)

### Mikä on DTO?

**DTO (Data Transfer Object)** on yksinkertainen olio, joka:
- Siirtää dataa kerrosten välillä
- Ei sisällä liiketoimintalogiikkaa
- Määritellään sopivaksi kullekin käyttötapaukselle

### DTO:iden sijoittaminen Clean Architecturessa

```
┌───────────────────────────────────────┐
│   API (Presentation)                  │
│   - Controllers                       │
│   - Ottaa vastaan Input DTOs          │ ← DTO:t täällä!
│   - Palauttaa Output DTOs             │
└───────────────────────────────────────┘
             ↓ ↑
         Mapping
             ↓ ↑
┌───────────────────────────────────────┐
│   Application Layer                   │
│   - DTOs (Input & Output)             │ ← Tai täällä!
│   - Use Cases (käyttää Domain)        │
└───────────────────────────────────────┘
             ↓ ↑
┌───────────────────────────────────────┐
│   Domain Layer                        │
│   - Entities (Domain logic)           │ ← Ei koskaan API:ssa!
└───────────────────────────────────────┘
```

**Kaksi vaihtoehtoa:**
1. **DTO:t Application-kerroksessa** ← Suositellaan, yleisempi vaihtoehto
2. **DTO:t API-kerroksessa** ← Myös ok

Tässä tehtävässä käytämme Application-kerroksen DTO:ita.

---


## 🎯 Ongelma: Domain-entiiteetit API:ssa

### Tilanne Vaiheessa 1

Vaiheen 1 toteutuksessa palautimme ja vastaanotimme **Domain-entiteettejä** suoraan API:ssa:

```csharp
[HttpPost]
public async Task<ActionResult<Booking>> Create([FromBody] Booking booking)
{
    var created = await _createBookingUseCase.ExecuteAsync(booking);
    return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
}
```

**Mitä ongelmia tässä on?**

### Ongelma 1: Over-posting (Mass Assignment)

**Mitä on Over-posting?**

Over-posting tarkoittaa tilannetta, jossa käyttäjä lähettää **enemmän dataa** kuin mitä API:n pitäisi hyväksyä. Kun vastaanotamme suoraan Domain-entiteetin, ASP.NET Core **automaattisesti** täyttää kaikki kentät joita käyttäjä lähettää.

#### Skenaario: Hyökkääjä yrittää manipuloida järjestelmää

**1. Normaali käyttäjä lähettää:**

```json
POST /api/bookings
{
  "resourceId": 1,
  "bookedBy": "Marko",
  "startTime": "2026-02-03T14:00:00",
  "endTime": "2026-02-03T16:00:00"
}
```

**2. Hyökkääjä lähettää ylimääräisiä kenttiä:**

```json
POST /api/bookings
{
  "resourceId": 1,
  "bookedBy": "Hacker",
  "startTime": "2026-02-03T14:00:00",
  "endTime": "2026-02-03T16:00:00",
  "status": "Confirmed",                  // ← Ohittaa validoinnin!
  "id": 999,                              // ← Asettaa oman ID:n!
  "createdAt": "2020-01-01T00:00:00"      // ← Vääristelee aikaleiman!
}
```

#### Mitä tapahtuu järjestelmässä?

```
1. ASP.NET Core vastaanottaa JSON:in
   ↓
2. Model Binding täyttää Booking-olion KAIKILLA kentillä
   ↓
   Booking {
     Id = 999,                    ← Käyttäjän asettama!
     ResourceId = 1,
     BookedBy = "Hacker",
     StartTime = ...,
     EndTime = ...,
     Status = Confirmed,          ← Käyttäjän asettama!
     CreatedAt = 2020-01-01       ← Käyttäjän asettama!
   }
   ↓
3. Tietokantaan menee VÄÄRÄ data!
```

#### Käytännön seuraukset

**Seuraus 1: Tietoturva-aukko**
```csharp
// Käyttäjä voi asettaa:
"id": 999  // ← Voi ylikirjoittaa toisen varauksen!
```

**Seuraus 2: Liiketoimintasääntöjen ohitus**
```csharp
// Normaali flow: Draft → Pending → Confirmed
// Hyökkääjä ohittaa: Suoraan Confirmed!
"status": "Confirmed"  // ← Ei käy läpi validointia!
```

**Seuraus 3: Audit trail -ongelmat**
```csharp
// Pitäisi olla: CreatedAt = DateTime.UtcNow
// Hyökkääjä asettaa: CreatedAt = 2020-01-01
"createdAt": "2020-01-01T00:00:00"  // ← Vääristää raportit!
```

#### Esimerkki: Oikea hyökkäys

Kuvittele että varausjärjestelmässä on:

```csharp
public class Booking
{
    public int Id { get; set; }
    public bool IsVip { get; set; }        // ← VIP-varaukset menevät etusijalle
    public decimal DiscountPercent { get; set; }  // ← Alennus
    // ...
}
```

**Hyökkääjä lähettää:**
```json
{
  "resourceId": 1,
  "bookedBy": "Hacker",
  "startTime": "...",
  "endTime": "...",
  "isVip": true,           // ← Asettaa itsensä VIP:ksi!
  "discountPercent": 100   // ← 100% alennus!
}
```

**Tulos:** Hyökkääjä saa VIP-statuksen ja ilmaisen varauksen! 💰💸

#### Vertailu: Ilman ja kanssa DTO

**❌ ILMAN DTO:ta (haavoittuvainen):**

```csharp
[HttpPost]
public IActionResult Create([FromBody] Booking booking)  // ← Domain-entiteetti!
{
    // booking.Id voi olla 999
    // booking.Status voi olla Confirmed
    // booking.CreatedAt voi olla 2020
    _repository.Add(booking);
    return Ok();
}
```

**✅ DTO:LLA (turvallinen):**

```csharp
[HttpPost]
public IActionResult Create([FromBody] CreateBookingDto dto)  // ← DTO!
{
    // dto sisältää VAIN:
    //   - ResourceId
    //   - BookedBy
    //   - StartTime
    //   - EndTime
    // EI Id, Status, CreatedAt
    
    var booking = new Booking
    {
        ResourceId = dto.ResourceId,
        BookedBy = dto.BookedBy,
        StartTime = dto.StartTime,
        EndTime = dto.EndTime,
        Status = BookingStatus.Pending,    // ← Järjestelmä asettaa!
        CreatedAt = DateTime.UtcNow        // ← Järjestelmä asettaa!
    };
    // Id asetetaan tietokannassa automaattisesti
    
    _repository.Add(booking);
    return Ok();
}
```

#### Yhteenveto: Miksi tämä on ongelma?

| Kenttä | Pitäisi asettaa | Hyökkääjä voi asettaa | Seuraus |
|--------|-----------------|----------------------|---------|
| `Id` | Tietokanta | ✅ Kyllä | Voi ylikirjoittaa toisen varauksen |
| `Status` | Järjestelmä | ✅ Kyllä | Ohittaa validoinnin ja workflow:n |
| `CreatedAt` | Järjestelmä | ✅ Kyllä | Vääristää raportit ja audit trailin |
| `IsVip` | Admin | ✅ Kyllä | Saa oikeuksia joita ei pitäisi |
| `DiscountPercent` | Liiketoimintalogiikka | ✅ Kyllä | Taloudellinen tappio |

**Ratkaisu:** Käytä DTO:ita, jotka sisältävät **vain** ne kentät jotka käyttäjä saa lähettää!

### Ongelma 2: Exposing Internals (Sisäisten rakenteiden paljastaminen)

**Mitä on Exposing Internals?**

Kun palautat Domain-entiteetin suoraan API:sta, paljastat järjestelmäsi **sisäisen rakenteen** ulkomaailmalle. Tämä luo tiukan kytköksen (tight coupling) API:n ja Domain-mallin välille.

#### Skenaario: Domain-entiteetti API:ssa

**Domain-entiteetti sisältää paljon enemmän kuin API tarvitsee:**

```csharp
public class Booking
{
    // Perus propertyt - OK
    public int Id { get; set; }
    public int ResourceId { get; set; }
    public string BookedBy { get; set; }
    
    // ❌ Navigation properties - Paljastuu API:ssa!
    public Resource? Resource { get; set; }
    public Customer? Customer { get; set; }
    public List<BookingHistory> History { get; set; } = new();
    
    // ❌ Internal state - Ei pitäisi näkyä ulospäin!
    public string InternalNotes { get; set; }  // Admin-muistiinpanot
    public bool _isDirty { get; set; }         // EF Core tracking
    
    // ❌ Domain-metodit - Sekoittaa vastuualueet!
    public void Validate() { }
    public void Cancel() { }
    public void ApplyDiscount(decimal percent) { }
}
```

#### Mitä tapahtuu kun palautat tämän API:sta?

**1. JSON voi sisältää navigation propertyt:**

```json
GET /api/bookings/1
{
  "id": 1,
  "resourceId": 1,
  "bookedBy": "Marko",
  "resource": {                    // ← Navigation property!
    "id": 1,
    "name": "Kokoushuone A",
    "type": "Room",
    "isAvailable": true,
    "maintenanceSchedule": [...],  // ← Sisäistä dataa!
    "costPerHour": 50.00           // ← Liikesalaisuus!
  },
  "customer": {                    // ← Toinen navigation property!
    "id": 123,
    "name": "Marko Virtanen",
    "email": "marko@example.com",
    "creditCardNumber": "****",    // ← TIETOTURVAONGELMA!
    "address": "..."
  },
  "history": [...],                // ← Sisäinen historia!
  "internalNotes": "Customer complained about price", // ← EI pitäisi näkyä!
  "_isDirty": false                // ← Tekninen detail!
}
```

**Ongelmat:**
- 😱 Liikaa dataa → Hidastaa API:a
- 😱 Sisäisiä tietoja paljastuu → Tietoturva
- 😱 Navigation properties → N+1 query -ongelmat
- 😱 Liikesalaisuuksia → Kilpailijat näkevät hinnoittelun

#### 2. Tight Coupling (Tiukka kytkös)

**Jos muutat Domain-mallia, API hajoaa:**

```csharp
// Viikko 1: Domain-malli
public class Booking
{
    public int ResourceId { get; set; }
    public Resource Resource { get; set; }
}

// API palauttaa:
{
  "resourceId": 1,
  "resource": { ... }
}
```

**Viikko 2: Refaktoroit Domain-mallin:**

```csharp
// Muutat Resource → BookableResource
public class Booking
{
    public int BookableResourceId { get; set; }  // ← Uudelleennimetty!
    public BookableResource BookableResource { get; set; }
}

// API muuttuu automaattisesti → BREAKING CHANGE!
{
  "bookableResourceId": 1,        // ← Eri kenttä!
  "bookableResource": { ... }     // ← Eri kenttä!
}
```

**Seuraus:** Kaikki clientit (mobiilisovellus, web-frontend) hajoavat! 💥

#### 3. Ei voi optimoida

**Domain-malli on yksi, mutta tarpeita on monta:**

```csharp
// Sama Booking-entiteetti käytetään kaikkialla:

// List-näkymä (tarvitsee vain nimen ja ajan)
GET /api/bookings  
→ Palauttaa KAIKKI kentät (turha data)

// Detail-näkymä (tarvitsee kaiken)
GET /api/bookings/1
→ Palauttaa KAIKKI kentät (tämä OK)

// Mobile API (hidas yhteys)
GET /api/mobile/bookings
→ Palauttaa KAIKKI kentät (liian iso payload!)
```

**Et voi optimoida koska olet sidottu Domain-malliin!**

#### Käytännön esimerkki

**Skenaario:** Lisäät Domain-malliin audit-tietoja

```csharp
public class Booking
{
    // Uudet kentät audit trailiin
    public string CreatedBy { get; set; }
    public string LastModifiedBy { get; set; }
    public DateTime LastModifiedAt { get; set; }
    public string ModificationReason { get; set; }
    public int Version { get; set; }  // Optimistic locking
}
```

**Nyt API palauttaa automaattisesti:**
```json
{
  "id": 1,
  "resourceId": 1,
  "bookedBy": "Marko",
  "createdBy": "system",           // ← Uusi kenttä (ehkä ei haluta?)
  "lastModifiedBy": "admin",       // ← Uusi kenttä
  "lastModifiedAt": "...",         // ← Uusi kenttä
  "modificationReason": "Fixed bug", // ← Sisäinen tieto!
  "version": 5                      // ← Tekninen detail!
}
```

**Ongelmat:**
- ❌ Clientit eivät tiedä uusista kentistä (voivat hajota)
- ❌ Sisäisiä tietoja paljastuu (modificationReason)
- ❌ Teknisiä detaljeja näkyy (version)

#### Vertailu: Ilman ja kanssa DTO

**❌ ILMAN DTO:ta (paljastavaa):**

```csharp
[HttpGet("{id}")]
public async Task<Booking> GetBooking(int id)  // ← Domain-entiteetti!
{
    // Include kaikki navigation propertyt
    return await _context.Bookings
        .Include(b => b.Resource)
        .Include(b => b.Customer)
        .Include(b => b.History)
        .FirstOrDefaultAsync(b => b.Id == id);
    
    // Palauttaa KAIKEN (100+ kenttiä!)
}
```

**✅ DTO:LLA (kontrolloitu):**

```csharp
[HttpGet("{id}")]
public async Task<BookingResponseDto> GetBooking(int id)  // ← DTO!
{
    var booking = await _context.Bookings
        .Include(b => b.Resource)  // Haetaan data
        .FirstOrDefaultAsync(b => b.Id == id);
    
    // Palauta VAIN mitä client tarvitsee
    return new BookingResponseDto
    {
        Id = booking.Id,
        ResourceId = booking.ResourceId,
        ResourceName = booking.Resource.Name,  // ← Vain nimi, ei kaikkea!
        BookedBy = booking.BookedBy,
        StartTime = booking.StartTime,
        EndTime = booking.EndTime,
        Status = booking.Status.ToString()
        // Ei: InternalNotes, History, Customer-tietoja, jne.
    };
}
```

#### Yhteenveto: Miksi tämä on ongelma?

| Aspekti | Domain suoraan API:ssa | DTO:lla |
|---------|------------------------|---------|
| **Tietoturva** | Kaikki kentät näkyvät | Vain valitut kentät |
| **Suorituskyky** | Navigation propertyt → paljon dataa | Optimoitu payload |
| **Coupling** | Tiukka kytkös | Löyhä kytkös |
| **Muutettavuus** | Domain-muutos → API breaking change | Domain voi muuttua vapaasti |
| **Versiointi** | Vaikeaa | Helppo (eri DTO-versiot) |

**Ratkaisu:** Käytä DTO:ita jotka määrittävät **tarkasti** mitä API palauttaa!

### Ongelma 3: Eri tarpeet eri konteksteissa

**Mitä on kontekstien ero?**

Sama data tarvitsee **eri muodon** eri tilanteissa. Input-data (mitä käyttäjä lähettää) on erilaista kuin Output-data (mitä käyttäjä saa takaisin). Domain-entiteetti on kuitenkin yksi, eikä se voi olla sopiva molempiin!

#### Skenaario: Create vs Response

**1. CREATE - Mitä käyttäjä lähettää:**

```json
POST /api/bookings
{
  "resourceId": 1,
  "bookedBy": "Marko",
  "startTime": "2026-02-03T14:00:00",
  "endTime": "2026-02-03T16:00:00"
}
```

**Käyttäjä EI lähetä:**
- ❌ `id` - Tietokanta luo
- ❌ `status` - Järjestelmä asettaa
- ❌ `createdAt` - Järjestelmä asettaa
- ❌ `resourceName` - Tulee tietokannasta

**2. RESPONSE - Mitä käyttäjä saa takaisin:**

```json
{
  "id": 1,                          // ← Nyt tarvitaan!
  "resourceId": 1,
  "resourceName": "Kokoushuone A",  // ← Käyttäjä haluaa nimen, ei vain ID!
  "bookedBy": "Marko",
  "startTime": "2026-02-03T14:00:00",
  "endTime": "2026-02-03T16:00:00",
  "status": "Confirmed",            // ← Nyt tarvitaan!
  "createdAt": "2026-02-02T10:30:00", // ← Nyt tarvitaan!
  "durationMinutes": 120            // ← Laskettu arvo!
}
```

**Käyttäjä haluaa:**
- ✅ `id` - Että voi viitata varaukseen
- ✅ `resourceName` - Ei halua tehdä toista API-kutsua
- ✅ `status` - Nähdäkseen tilan
- ✅ `durationMinutes` - Laskettu näppärä tieto

#### Ongelma: Yksi entiteetti, monta käyttötilannetta

**Jos käytät yhtä Domain-entiteettiä kaikkeen:**

```csharp
public class Booking
{
    public int Id { get; set; }                    // Ei CREATE:ssa, On RESPONSE:ssa
    public int ResourceId { get; set; }            // Molemmissa
    public string ResourceName { get; set; }       // Ei Domain:ssa, On RESPONSE:ssa
    public string BookedBy { get; set; }           // Molemmissa
    public DateTime StartTime { get; set; }        // Molemmissa
    public DateTime EndTime { get; set; }          // Molemmissa
    public string Status { get; set; }             // Ei CREATE:ssa, On RESPONSE:ssa
    public DateTime CreatedAt { get; set; }        // Ei CREATE:ssa, On RESPONSE:ssa
    public int DurationMinutes { get; set; }       // Ei Domain:ssa, On RESPONSE:ssa
}
```

**Tulokset:**

**CREATE:ssa:**
```csharp
[HttpPost]
public IActionResult Create([FromBody] Booking booking)
{
    // ❌ booking.Id on 0 (tyhjä)
    // ❌ booking.ResourceName on null/tyhjä
    // ❌ booking.Status on null/tyhjä
    // ❌ booking.CreatedAt on DateTime.MinValue
    // ❌ booking.DurationMinutes on 0
    
    // Joudut täyttämään puuttuvat:
    booking.Status = "Pending";
    booking.CreatedAt = DateTime.UtcNow;
    // Mutta ResourceName ja DurationMinutes eivät kuulu Domain:iin!
}
```

**RESPONSE:ssa:**
```csharp
[HttpGet("{id}")]
public IActionResult Get(int id)
{
    var booking = _repository.GetById(id);
    
    // ❌ booking.ResourceName ei ole Domain:ssa
    // ❌ booking.DurationMinutes ei ole Domain:ssa
    
    // Joudut lisäämään ne manuaalisesti:
    booking.ResourceName = _resourceRepository.GetById(booking.ResourceId).Name;
    booking.DurationMinutes = (booking.EndTime - booking.StartTime).TotalMinutes;
    
    // Mutta nyt muokkasit Domain-entiteettiä!
    return Ok(booking);
}
```

#### Käytännön esimerkkejä: Monipuoliset tarpeet

**Eri näkymät tarvitsevat eri dataa:**

**1. List-näkymä (kevyt):**
```json
GET /api/bookings
[
  {
    "id": 1,
    "resourceName": "Kokoushuone A",
    "bookedBy": "Marko",
    "startTime": "2026-02-03T14:00:00"
    // EI: EndTime, Status, CreatedAt (turha data listassa)
  }
]
```

**2. Detail-näkymä (täysi):**
```json
GET /api/bookings/1
{
  "id": 1,
  "resourceId": 1,
  "resourceName": "Kokoushuone A",
  "resourceType": "Room",
  "resourceCapacity": 12,
  "bookedBy": "Marko Virtanen",
  "bookedByEmail": "marko@example.com",
  "startTime": "2026-02-03T14:00:00",
  "endTime": "2026-02-03T16:00:00",
  "durationMinutes": 120,
  "status": "Confirmed",
  "createdAt": "2026-02-02T10:30:00",
  "canCancel": true,
  "cancellationDeadline": "2026-02-03T12:00:00"
}
```

**3. Calendar-näkymä (optimoitu):**
```json
GET /api/bookings/calendar?date=2026-02-03
[
  {
    "id": 1,
    "title": "Marko - Kokoushuone A",  // ← Yhdistetyä dataa!
    "start": "2026-02-03T14:00:00",
    "end": "2026-02-03T16:00:00",
    "color": "#4CAF50"  // ← UI-spesifinen!
  }
]
```

**4. Update-näkymä (muokkaus):**
```json
PUT /api/bookings/1
{
  "startTime": "2026-02-03T15:00:00",  // Vain muutettavat kentät
  "endTime": "2026-02-03T17:00:00"
  // EI: id, status, createdAt (ei saa muuttaa)
}
```

**Domain-entiteetti ei voi olla kaikki nämä samanaikaisesti!**

#### Vertailu: Ilman ja kanssa DTO

**❌ ILMAN DTO:ta (sekava):**

```csharp
[HttpPost]
public IActionResult Create([FromBody] Booking booking)  // ← Sama entiteetti
{
    // Mitä kenttiä on täytetty? Mitä puuttuu?
    // Pitääkö validoida Id? ResourceName? Status?
    // Onko CreatedAt asetettu vai pitääkö asettaa?
}

[HttpGet("{id}")]
public IActionResult Get(int id)  // ← Sama entiteetti
{
    var booking = _repository.GetById(id);
    // Pitääkö lisätä ResourceName? DurationMinutes?
    return Ok(booking);  // Mitä tämä sisältää?
}
```

**✅ DTO:LLA (selkeä):**

```csharp
// CREATE - Selkeästi vain input-kentät
[HttpPost]
public IActionResult Create([FromBody] CreateBookingDto dto)  // ← Input DTO
{
    // dto sisältää VAIN:
    //   - ResourceId, BookedBy, StartTime, EndTime
    // Selkeä mitä käyttäjä lähettää!
}

// LIST - Kevyt versio
[HttpGet]
public IActionResult GetAll()
{
    return Ok(_service.GetAll());  // ← BookingListItemDto
    // Sisältää vain oleellisen listaukseen
}

// DETAIL - Täysi versio
[HttpGet("{id}")]
public IActionResult Get(int id)
{
    return Ok(_service.GetById(id));  // ← BookingDetailDto
    // Sisältää kaiken + lasketut arvot
}

// UPDATE - Vain muokattavat
[HttpPut("{id}")]
public IActionResult Update(int id, [FromBody] UpdateBookingDto dto)  // ← Update DTO
{
    // dto sisältää VAIN muokattavat kentät
}
```

#### Yhteenveto: Miksi yksi malli ei toimi?

| Tilanne | Tarvittavat kentät | Domain-entiteetti |
|---------|-------------------|-------------------|
| **Create (Input)** | ResourceId, BookedBy, Times | Sisältää myös Id, Status, CreatedAt (tyhjinä) |
| **Response (Output)** | Kaikki + ResourceName, Duration | Ei sisällä ResourceName, Duration |
| **List (Output)** | Id, ResourceName, BookedBy, StartTime | Sisältää liikaa (turhia kenttiä) |
| **Update (Input)** | Vain muokattavat (Times) | Sisältää muuttumattomat (Id, Status) |
| **Calendar (Output)** | Id, Title (yhdistetty), Times, Color | Ei sisällä Title, Color |

**Ratkaisu:** Luo **eri DTO jokaiseen käyttötapaukseen!**

```csharp
CreateBookingDto        // Input: Vain tarvittavat
BookingResponseDto      // Output: Kaikki + johdetut
BookingListItemDto      // Output: Kevyt listalle
UpdateBookingDto        // Input: Vain muokattavat
BookingCalendarDto      // Output: Optimoitu kalenteriin
```

### Ongelma 4: Ylläpidettävyys ja Breaking Changes

**Mitä on Breaking Change?**

Breaking Change tarkoittaa muutosta API:ssa, joka **rikkoo olemassa olevat clientit** (mobiilisovellus, web-frontend, kolmannen osapuolen integraatiot). Kun Domain-entiteetti on suoraan API:ssa, **jokainen Domain-muutos** aiheuttaa riskin breaking changesta.

#### Skenaario: Domain-malli kehittyy

**Viikko 1 - Alkuperäinen malli:**

```csharp
public class Booking
{
    public int Id { get; set; }
    public int ResourceId { get; set; }
    public string BookedBy { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
}
```

**API palauttaa:**
```json
{
  "id": 1,
  "resourceId": 1,
  "bookedBy": "Marko",
  "startTime": "2026-02-03T14:00:00",
  "endTime": "2026-02-03T16:00:00"
}
```

**Viikko 2 - Lisäät kommentteja:**

```csharp
public class Booking
{
    public int Id { get; set; }
    public int ResourceId { get; set; }
    public string BookedBy { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    
    // ⚠️ Lisäät uuden kentän Domain-malliin
    public List<Comment> Comments { get; set; } = new();
}
```

**API palauttaa nyt automaattisesti:**
```json
{
  "id": 1,
  "resourceId": 1,
  "bookedBy": "Marko",
  "startTime": "2026-02-03T14:00:00",
  "endTime": "2026-02-03T16:00:00",
  "comments": [                        // ← Uusi kenttä ilmestyi!
    {
      "id": 1,
      "text": "Late arrival",
      "createdBy": "admin",
      "createdAt": "..."
    }
  ]
}
```

**Seuraukset:**

**1. Odottamaton payload:**
- Clientit eivät odota `comments`-kenttää
- Voi aiheuttaa parsing-ongelmia
- Lisää datan kokoa (hidastaa)

**2. Tiukasti tyypitetyt clientit hajoavat:**

```typescript
// Frontend (TypeScript)
interface Booking {
    id: number;
    resourceId: number;
    bookedBy: string;
    startTime: string;
    endTime: string;
    // Ei comments-kenttää!
}

// Kun haetaan data:
const booking: Booking = await api.getBooking(1);
// Runtime error: Unknown property 'comments'
```

**3. Kolmannen osapuolen integraatiot:**
```csharp
// Partnerin koodi odottaa tiettyä JSON-rakennetta
var response = await httpClient.GetStringAsync("/api/bookings/1");
var booking = JsonConvert.DeserializeObject<PartnerBookingModel>(response);
// ⚠️ Comments-kenttä aiheuttaa deserialization errorin!
```

#### Lisää esimerkkejä Breaking Changeista

**Esimerkki 1: Uudelleennimetään kenttä**

```csharp
// ENNEN
public class Booking
{
    public string BookedBy { get; set; }  // ← Vanha nimi
}

// JÄLKEEN - Muutat domain-mallia
public class Booking
{
    public string BookerName { get; set; }  // ← Uusi nimi
}
```

**API muuttuu:**
```json
// ENNEN
{
  "bookedBy": "Marko"
}

// JÄLKEEN
{
  "bookerName": "Marko"  // ← ERI KENTTÄ!
}
```

**💥 KAIKKI CLIENTIT HAJOAVAT!**

**Esimerkki 2: Muutat tietotyypin**

```csharp
// ENNEN
public class Booking
{
    public string Status { get; set; }  // ← String
}

// JÄLKEEN - Muutat Enum:ksi
public class Booking
{
    public BookingStatus Status { get; set; }  // ← Enum
}

public enum BookingStatus
{
    Pending = 1,
    Confirmed = 2,
    Cancelled = 3
}
```

**API muuttuu:**
```json
// ENNEN
{
  "status": "Confirmed"  // ← String
}

// JÄLKEEN
{
  "status": 2  // ← Number!
}
```

**💥 CLIENTIT HAJOAVAT!** (Odottivat stringiä, saivat numeron)

**Esimerkki 3: Muutat relaation**

```csharp
// ENNEN - Yksinkertainen ID
public class Booking
{
    public int ResourceId { get; set; }
}

// JÄLKEEN - Muutat monimutkaiseimaksi
public class Booking
{
    public List<int> ResourceIds { get; set; }  // ← Nyt monta resurssia!
}
```

**API muuttuu:**
```json
// ENNEN
{
  "resourceId": 1  // ← Yksittäinen numero
}

// JÄLKEEN
{
  "resourceIds": [1, 2, 3]  // ← Array!
}
```

**💥 CLIENTIT HAJOAVAT!** (Odottivat numeroa, saivat arrayn)

#### Käytännön ongelma: Mobile App

**Tilanne:**
1. Julkaiset mobiilisovelluksen App Storeen (v1.0)
2. Sovellus käyttää API:a joka palauttaa Domain-entiteetin
3. Viikko myöhemmin muutat Domain-mallia
4. API muuttuu automaattisesti
5. **App v1.0 hajoaa!** 💥

```csharp
// Server - Muutat Domain-mallia
public class Booking
{
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    
    // Muutat näistä yhdeksi TimeRange-objektiksi
    public TimeRange TimeRange { get; set; }  // ← Uusi rakenne
}

// API palauttaa nyt:
{
  "timeRange": {
    "start": "2026-02-03T14:00:00",
    "end": "2026-02-03T16:00:00"
  }
  // Ei enää: startTime, endTime
}
```

**Mobiiliapp (v1.0):**
```swift
// Swift - odottaa vanhaa rakennetta
struct Booking: Codable {
    let startTime: Date
    let endTime: Date
}

// Kun hakee datan:
let booking = try decoder.decode(Booking.self, from: data)
// 💥 CRASH! Kenttiä startTime ja endTime ei löydy!
```

**Ongelma:** Et voi pakottaa kaikkia käyttäjiä päivittämään app:ia heti!

#### Vertailu: Ilman ja kanssa DTO

**❌ ILMAN DTO:ta (riski):**

```csharp
// Domain-malli muuttuu → API muuttuu
public class Booking
{
    public int Id { get; set; }
    public int ResourceId { get; set; }
    // ...
    
    // Viikon päästä lisäät:
    public List<Attachment> Attachments { get; set; }  // ← Breaking change!
    
    // Kuukauden päästä uudelleennimeät:
    public string ReservedBy { get; set; }  // ← oli "BookedBy", BREAKING CHANGE!
}

// API muuttuu automaattisesti → Clientit hajoavat
```

**✅ DTO:LLA (turvallinen):**

```csharp
// Domain-malli voi muuttua vapaasti
public class Booking
{
    public int Id { get; set; }
    public int ResourceId { get; set; }
    // ...
    
    // Lisäät mitä haluat:
    public List<Attachment> Attachments { get; set; }
    public List<Comment> Comments { get; set; }
    public BookingMetadata Metadata { get; set; }
    public string InternalCode { get; set; }
    
    // Uudelleennimeät:
    public string ReservedBy { get; set; }  // oli "BookedBy"
}

// DTO pysyy samana → API ei muutu!
public class BookingResponseDto
{
    public int Id { get; set; }
    public int ResourceId { get; set; }
    public string BookedBy { get; set; }  // ← Pysyy samana!
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    // Ei Attachments, Comments, Metadata, InternalCode
}

// Mapping
return new BookingResponseDto
{
    // ...
    BookedBy = booking.ReservedBy  // ← Mappi uudesta nimestä vanhaan
};
```

**API pysyy stabiilina vaikka Domain muuttuu!**

#### Versiointi DTO:illa

**Kun tarvitset breaking changea, tee uusi versio:**

```csharp
// V1 - Vanha (pidetään toiminnassa)
public class BookingResponseDtoV1
{
    public int Id { get; set; }
    public string BookedBy { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
}

// V2 - Uusi (uudet clientit)
public class BookingResponseDtoV2
{
    public int Id { get; set; }
    public string BookerName { get; set; }  // ← Uusi nimi
    public TimeRange TimeRange { get; set; }  // ← Uusi rakenne
    public List<string> Attachments { get; set; }  // ← Uusi kenttä
}

// Endpoints
[HttpGet("v1/bookings/{id}")]  // ← Vanhat clientit
public BookingResponseDtoV1 GetV1(int id) { ... }

[HttpGet("v2/bookings/{id}")]  // ← Uudet clientit
public BookingResponseDtoV2 GetV2(int id) { ... }
```

**Molemmat toimivat rinnakkain!** Vanhat clientit eivät hajoa.

#### Yhteenveto: Miksi ylläpidettävyys on ongelma?

| Aspekti | Domain suoraan | DTO:lla |
|---------|----------------|---------|
| **Domain-muutos** | → API muuttuu | → API pysyy samana |
| **Breaking change** | Helposti vahingossa | Kontrolloitu |
| **Versiointi** | Vaikea | Helppo (V1, V2, V3) |
| **Clientit** | Hajoavat muutoksissa | Pysyvät toiminnassa |
| **Takaisinyhteensopivuus** | Ei mahdollista | Mahdollista |
| **Mobile apps** | Jokainen muutos = uusi release | Vanhat versiot toimivat |

**Ratkaisu:** Käytä DTO:ita joilla on **stabiili API contract** riippumaton Domain-mallin muutoksista!

---


## 💻 Tehtävä: Refaktoroi sovellus käyttämään DTO:ita

### Vaihe 2A: Suunnittele DTOs (15 min)

**❓ Mitä DTO:ita tarvitset?**

Mieti:
- Mitä Input DTO:ita (käyttäjä lähettää)?
- Mitä Output DTO:ita (palautat käyttäjälle)?
- Pitääkö sama DTO toimia molempiin?

**Varaukset (Bookings):**

<details>
<summary>💡 Vinkki</summary>

**Input (Create):**
- `CreateBookingDto`
- Kentät: ResourceId, BookedBy, StartTime, EndTime
- EI: Id, Status, CreatedAt (järjestelmä asettaa)

**Output (Response):**
- `BookingResponseDto`
- Kentät: Kaikki mitä haluat palauttaa
- Bonus: ResourceName (ei Domain-entiteetissä!)

</details>

**Resurssit (Resources):**

<details>
<summary>💡 Vinkki</summary>

**Input (Create):**
- `CreateResourceDto`

**Output (Response):**
- `ResourceResponseDto`

</details>

---

### Vaihe 2B: Luo DTO:t (30 min)

Luo DTO-luokat Application-kerrokseen.

**📁 BookingSystem.Application/DTOs/Bookings/**

**CreateBookingDto.cs:**
```csharp
namespace BookingSystem.Application.DTOs.Bookings;

/// <summary>
/// DTO for creating a new booking (Input)
/// </summary>
public class CreateBookingDto
{
    public int ResourceId { get; set; }
    public string BookedBy { get; set; } = string.Empty;
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
}
```

**❓ Tehtävä:** Luo `BookingResponseDto`

Mieti:
- Mitä kenttiä palautat?
- Haluatko palauttaa myös resurssin nimen?
- Millä kentillä JSON:issa pitäisi olla?

<details>
<summary>💡 Ratkaisuehdotus</summary>

```csharp
namespace BookingSystem.Application.DTOs.Bookings;

/// <summary>
/// DTO for booking response (Output)
/// </summary>
public class BookingResponseDto
{
    public int Id { get; set; }
    public int ResourceId { get; set; }
    public string ResourceName { get; set; } = string.Empty;
    public string BookedBy { get; set; } = string.Empty;
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public string Status { get; set; } = string.Empty; // Enum as string
    public DateTime CreatedAt { get; set; }
}
```

</details>

**❓ Tehtävä:** Luo vastaavat DTO:t resursseille
- `CreateResourceDto`
- `ResourceResponseDto`

---

### Vaihe 2C: Mapping (30 min)

Nyt sinun täytyy muuntaa:
- **DTO → Domain Entity** (kun luot)
- **Domain Entity → DTO** (kun palautat)

**Kaksi vaihtoehtoa:**

#### Vaihtoehto 1: Manuaalinen mapping (Yksinkertaisin)

```csharp
// DTO → Domain
var booking = new Booking
{
    ResourceId = dto.ResourceId,
    BookedBy = dto.BookedBy,
    StartTime = dto.StartTime,
    EndTime = dto.EndTime
};

// Domain → DTO
var response = new BookingResponseDto
{
    Id = booking.Id,
    ResourceId = booking.ResourceId,
    BookedBy = booking.BookedBy,
    // ...
};
```

#### Vaihtoehto 2: Mapping-metodit Use Casessa

```csharp
public class CreateBookingUseCase
{
    public async Task<BookingResponseDto> ExecuteAsync(CreateBookingDto dto)
    {
        // Map DTO → Domain
        var booking = MapToDomain(dto);
        
        // Business logic...
        
        // Map Domain → DTO
        return await MapToResponseDto(booking);
    }
    
    private Booking MapToDomain(CreateBookingDto dto)
    {
        return new Booking
        {
            ResourceId = dto.ResourceId,
            BookedBy = dto.BookedBy,
            StartTime = dto.StartTime,
            EndTime = dto.EndTime
        };
    }
    
    private async Task<BookingResponseDto> MapToResponseDto(Booking booking)
    {
        // Hae myös resurssin nimi
        var resource = await _resourceRepository.GetByIdAsync(booking.ResourceId);
        
        return new BookingResponseDto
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
    }
}
```

**❓ Tehtävä:** Refaktoroi Use Cases käyttämään DTO:ita

Muuta:
- `CreateBookingUseCase` ottaa vastaan `CreateBookingDto` ja palauttaa `BookingResponseDto`
- `GetBookingsUseCase` palauttaa `List<BookingResponseDto>`
- `GetBookingByIdUseCase` palauttaa `BookingResponseDto?`

---

### Vaihe 2D: Päivitä Controllers (20 min)

Nyt Controllers ottavat vastaan ja palauttavat DTO:ita:

```csharp
[HttpPost]
public async Task<ActionResult<BookingResponseDto>> Create(
    [FromBody] CreateBookingDto dto)  // ← DTO!
{
    try
    {
        var response = await _createBookingUseCase.ExecuteAsync(dto);
        return CreatedAtAction(nameof(GetById), 
            new { id = response.Id }, 
            response);  // ← DTO!
    }
    catch (InvalidOperationException ex)
    {
        return BadRequest(new { error = ex.Message });
    }
}
```

**❓ Tehtävä:** Päivitä kaikki controller-metodit käyttämään DTO:ita

---

### Vaihe 2E: Testaa! (15 min)

```bash
cd BookingSystem.API
dotnet run
```

**Testaa HTTP pyyntöjä:**

```http
### Create booking (huomaa: ei Id, Status, CreatedAt)
POST http://localhost:5000/api/bookings
Content-Type: application/json

{
  "resourceId": 1,
  "bookedBy": "Marko Virtanen",
  "startTime": "2026-02-03T14:00:00",
  "endTime": "2026-02-03T16:00:00"
}

### Get bookings (huomaa: response sisältää resourceName!)
GET http://localhost:5000/api/bookings
```

**Testaa Over-posting (pitäisi jättää huomiotta):**

```http
POST http://localhost:5000/api/bookings
Content-Type: application/json

{
  "resourceId": 1,
  "bookedBy": "Hacker",
  "startTime": "2026-02-03T14:00:00",
  "endTime": "2026-02-03T16:00:00",
  "status": "Confirmed",    // ← Jätetään huomiotta!
  "id": 999                  // ← Jätetään huomiotta!
}
```

**Varmista että:**
- ✅ Varauksen `Id` ja `Status` asetetaan järjestelmän toimesta (ei käyttäjän)
- ✅ Response sisältää `resourceName`-kentän
- ✅ Over-posting ylimääräiset kentät jätetään huomiotta

---

## ✅ Vaihe 2F: Vertaa malliratkaisuun (20 min)

Kun olet toteuttanut oman versiosi, vertaa [`Solution/`](Solution/) -kansioon.

### Tärkeimmät tarkistuskohdat:

✅ **DTOs Application-kerroksessa:**
- `CreateBookingDto`, `BookingResponseDto`
- `CreateResourceDto`, `ResourceResponseDto`

✅ **Use Cases käyttävät DTO:ita:**
- Input: DTO
- Output: DTO
- Sisäisesti: Domain-entiteetit

✅ **Controllers käyttävät DTO:ita:**
- `[FromBody]` ottaa vastaan DTO:n
- Palautustyyppi on DTO

✅ **Mapping-logiikka:**
- DTO → Domain (kun luot)
- Domain → DTO (kun palautat)
- ResourceName haetaan ja lisätään responssiin

✅ **Over-posting estetty:**
- Ylimääräiset kentät jätetään huomiotta
- Sisäiset kentät asetetaan Use Casessa

---

## 🎓 Mitä opit?

### 1. Mikä on DTO?

**Data Transfer Object:**
- Siirtää dataa kerrosten välillä
- Ei liiketoimintalogiikkaa
- Suunniteltu tiettyä käyttötapausta varten

### 2. Miksi DTO:ita käytetään?

**Turvallisuus:**
- Estää Over-posting
- Estää Sisäisten kenttien paljastumisen

**Separation of Concerns:**
- API:n contract erillään Domain-mallista
- Domain voi muuttua ilman että API hajoaa

**Joustavuus:**
- Eri Input ja Output mallit
- Voit lisätä/poistaa kenttiä vapaasti

**Selkeys:**
- Näet mitä API ottaa vastaan
- Näet mitä API palauttaa

### 3. Input vs Output DTOs

**Input DTO (CreateBookingDto):**
- Mitä käyttäjä lähettää
- Vain tarvittavat kentät
- Ei Id, Status, CreatedAt

**Output DTO (BookingResponseDto):**
- Mitä palautat käyttäjälle
- Kaikki relevantit kentät
- Voi sisältää laskettuja/johdettuja kenttiä (esim. ResourceName)

### 4. Mapping

**Mapping on tarkoituksellinen:**
- Eksplisiittinen kontrolli mitä kenttiä kopioidaan
- Mahdollisuus transformaatioille
- Mahdollisuus rikastuttaa dataa (esim. ResourceName)

---

## 🤔 Reflektio

Vastaa itsellesi:

1. **Mitä ongelmia DTO:t ratkaisivat?**
2. **Miksi Input ja Output DTO:t ovat erilliset?**
3. **Missä kerroksessa DTO:t ovat ja miksi?**
4. **Onko DTO:issa haittoja?** (Enemmän koodia, mapping-logiikka)

---

## 🚀 Seuraavaksi

Hienoa! Nyt API:si on turvallisempi ja selkeämpi. Mutta...

**Ongelma:**  
Kun varauksia on satoja tai tuhansia, `GET /api/bookings` palauttaa KAIKKI varaukset kerralla. Tämä hidastuu nopeasti!

**Ratkaisu:** Paginaatio (Pagination)

➡️ **Jatka:** [Vaihe 3 - Paginaation lisääminen](../Part3-Pagination/README.md)

---

## 📚 Lisämateriaali

**Teoriamateriaalit:**
- [DTOs (Data Transfer Objects)](https://github.com/xamk-mire/Xamk-wiki/blob/main/C%23/fin/04-Advanced/Architecture/DTOs.md) (TODO)
- [Clean Architecture](https://github.com/xamk-mire/Xamk-wiki/blob/main/C%23/fin/04-Advanced/Architecture/Clean-Architecture.md)

**Ulkoiset linkit:**
- [Martin Fowler: DTO](https://martinfowler.com/eaaCatalog/dataTransferObject.html)
- [AutoMapper](https://automapper.org/) - Jos haluat automatisoida mappingin

---

**Onneksi olkoon!** Olet suorittanut Vaiheen 2! 🎉

**Keskeiset opit:**
- DTO:t erottavat API:n ja Domain:n
- Estävät Over-posting hyökkäykset
- Mahdollistavat joustavamman API-suunnittelun
