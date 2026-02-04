# Booking System - Part 1 Solution

Tämä on mallitoteutus Vaiheen 1 Clean Architecture -sovelluksesta.

## Rakenne

```
BookingSystem/
├── BookingSystem.Domain/           # Domain Layer (Core)
│   ├── Entities/
│   │   ├── Resource.cs            # Resource entity with business logic
│   │   └── Booking.cs             # Booking entity with validation
│   └── Repositories/
│       ├── IResourceRepository.cs # Repository interface
│       └── IBookingRepository.cs  # Repository interface
│
├── BookingSystem.Application/      # Application Layer (Use Cases)
│   └── UseCases/
│       ├── Bookings/
│       │   ├── CreateBookingUseCase.cs
│       │   ├── GetBookingsUseCase.cs
│       │   ├── GetBookingByIdUseCase.cs
│       │   └── CancelBookingUseCase.cs
│       └── Resources/
│           ├── CreateResourceUseCase.cs
│           ├── GetResourcesUseCase.cs
│           └── GetResourceByIdUseCase.cs
│
├── BookingSystem.Infrastructure/   # Infrastructure Layer
│   └── Repositories/
│       ├── InMemoryResourceRepository.cs
│       └── InMemoryBookingRepository.cs
│
└── BookingSystem.API/              # Presentation Layer
    ├── Controllers/
    │   ├── BookingsController.cs
    │   └── ResourcesController.cs
    └── Program.cs                  # DI Configuration
```

## Clean Architecture Principles

### 1. Dependency Rule

Riippuvuudet osoittavat sisäänpäin:

```
API → Application → Domain
         ↑
   Infrastructure
```

- **Domain** ei riipu mistään (puhtain kerros)
- **Application** riippuu vain Domain:sta
- **Infrastructure** riippuu Domain:sta ja Application:sta
- **API** riippuu Application:sta ja Infrastructure:sta

### 2. Domain Layer (Core)

**Mitä sisältää:**
- Entities (`Booking`, `Resource`)
- Business rules (validoinnit Entity-luokissa)
- Repository interfaces (määritelmät)

**Ei sisällä:**
- EF Core -riippuvuuksia
- HTTP-kontekstia
- UI-logiikkaa

**Esimerkki:** `Booking.Validate()` metodi sisältää liiketoimintasäännöt

### 3. Application Layer (Use Cases)

**Mitä sisältää:**
- Use Cases (yksi per käyttötapaus)
- Application-logiikka (koordinointi)
- Orchestration (useiden repositoryjen käyttö)

**Esimerkki:** `CreateBookingUseCase` koordinoi:
1. Booking-validointi
2. Resource-olemassaolon tarkistus
3. Päällekkäisyyden tarkistus
4. Booking-luonti

### 4. Infrastructure Layer

**Mitä sisältää:**
- Repository-toteutukset
- Tietokanta-implementaatiot
- Ulkoiset palvelut

**Tässä:** InMemory-toteutukset (myöhemmin voidaan vaihtaa EF Core:en)

### 5. Presentation Layer (API)

**Mitä sisältää:**
- Controllers (ohuet, delegoivat Use Caseille)
- DTOs (tulee Vaiheessa 2)
- DI-konfiguraatio

## Käynnistäminen

### Vaatimukset

- .NET 8 SDK

### Käynnistys

```bash
cd BookingSystem.API
dotnet run
```

Sovellus käynnistyy osoitteeseen: `http://localhost:5000`

Swagger UI: `http://localhost:5000/swagger`

### Testaus

Käytä `BookingSystem.API.http` -tiedostoa testipyyntöihin (Visual Studio / VS Code REST Client).

## Toiminnallisuus

### Resurssit (Resources)

**GET /api/resources**
- Palauttaa kaikki resurssit
- Alkutilassa: 2 kokoushuonetta, 2 laitetta

**GET /api/resources/{id}**
- Palauttaa yksittäisen resurssin

**POST /api/resources**
- Luo uuden resurssin
- Validoi: nimi pakollinen

### Varaukset (Bookings)

**GET /api/bookings**
- Palauttaa kaikki varaukset

**GET /api/bookings/{id}**
- Palauttaa yksittäisen varauksen

**POST /api/bookings**
- Luo uuden varauksen
- Validoi:
  - EndTime > StartTime
  - BookedBy vähintään 2 merkkiä
  - Ei menneisyydessä
  - Max 8 tuntia
  - Ei päällekkäisiä varauksia

**DELETE /api/bookings/{id}**
- Peruuttaa varauksen

## Tärkeimmät opit

### 1. Separation of Concerns

Jokainen kerros vastaa yhdestä asiasta:
- **Domain:** Liiketoimintasäännöt
- **Application:** Käyttötapaukset
- **Infrastructure:** Tekninen toteutus
- **API:** HTTP-käsittely

### 2. Dependency Inversion

```csharp
// Domain määrittelee rajapinnan
public interface IBookingRepository { ... }

// Infrastructure toteuttaa
public class InMemoryBookingRepository : IBookingRepository { ... }

// Application käyttää abstraktiota
public class CreateBookingUseCase
{
    private readonly IBookingRepository _repository; // ← Interface!
}
```

### 3. Business Logic Domain-kerroksessa

```csharp
public class Booking
{
    public void Validate() { ... } // ← Liiketoimintasäännöt täällä!
    public void Cancel() { ... }
}
```

### 4. Use Case per toiminto

Jokainen käyttötapaus on oma luokkansa:
- `CreateBookingUseCase`
- `GetBookingsUseCase`
- `CancelBookingUseCase`

Helpottaa testaamista ja ylläpitoa.

### 5. Testattavuus

Domain-logiikka on testattavissa ilman infraa:

```csharp
[Fact]
public void Booking_Validate_ThrowsIfEndBeforeStart()
{
    var booking = new Booking
    {
        StartTime = DateTime.Now.AddHours(2),
        EndTime = DateTime.Now // ← Ennen starttia!
    };
    
    Assert.Throws<InvalidOperationException>(() => booking.Validate());
}
```


## Liiketoimintasäännöt

### Varaus (Booking)

1. ✅ **EndTime > StartTime**
2. ✅ **BookedBy vähintään 2 merkkiä**
3. ✅ **Ei menneisyydessä**
4. ✅ **Max 8 tuntia**
5. ✅ **Ei päällekkäisiä varauksia**

### Päällekkäisyyden logiikka

```csharp
// Kaksi aikaväliä ovat päällekkäin jos:
startTime < existing.EndTime && endTime > existing.StartTime

// Esimerkki:
// Existing: 10:00 - 12:00
// New:      11:00 - 13:00
// 11:00 < 12:00 && 13:00 > 10:00 = TRUE (päällekkäin!)
```

## Seuraavat askeleet

➡️ Jatka [Vaiheeseen 2: DTOs](../../Part2-DTOs/README.md)

---

