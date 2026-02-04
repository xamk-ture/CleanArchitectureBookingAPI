# Teoriamateriaalilinkit

Tämä dokumentti sisältää linkit kaikkiin teoriamateriaalisivuihin, joita tässä tehtävässä tarvitaan.

## Arkkitehtuurimallit

### Clean Architecture
📖 **[Clean Architecture](https://github.com/xamk-mire/Xamk-wiki/blob/main/C%23/fin/04-Advanced/Architecture/Clean-Architecture.md)**

Keskeinen arkkitehtuurimalli tässä tehtävässä:
- Kerrosrakenne (Domain, Application, Infrastructure, Presentation)
- Dependency Inversion Principle
- Use Case -pohjainen arkkitehtuuri
- Repository Pattern

### Domain-Driven Design
📖 **[Domain-Driven Design](https://github.com/xamk-mire/Xamk-wiki/blob/main/C%23/fin/04-Advanced/Architecture/Domain-Driven-Design.md)**

DDD-periaatteet ja -käsitteet:
- Entities ja Value Objects
- Aggregates ja Aggregate Roots
- Ubiquitous Language
- Bounded Context
- Käytännön esimerkit

### Layered Architecture
📖 **[Layered Architecture](https://github.com/xamk-mire/Xamk-wiki/blob/main/C%23/fin/04-Advanced/Architecture/Layered-Architecture.md)**

Perusteet kerrosarkkitehtuurista (vertailua varten).

---

## Patterns ja Tekniikat

### DTOs (Data Transfer Objects)
📖 **[DTOs](https://github.com/xamk-mire/Xamk-wiki/blob/main/C%23/fin/04-Advanced/Architecture/DTOs.md)** ✨ *Uusi!*

Data Transfer Object -malli:
- Mikä on DTO ja miksi sitä käytetään?
- Input vs Output DTOs
- Over-posting ja Under-posting
- Mapping-strategiat (manuaalinen, Extension methods, AutoMapper)
- DTOs Clean Architecturessa
- Best Practices ja Anti-patterns

### Pagination
📖 **[Pagination Patterns](https://github.com/xamk-mire/Xamk-wiki/blob/main/C%23/fin/04-Advanced/Patterns/Pagination.md)** ✨ *Uusi!*

Paginaation toteutus:
- Miksi paginaatio on tärkeä?
- Offset-based pagination (Skip/Take)
- Cursor-based pagination
- PagedResult<T> pattern
- API Design (query parameters, response format)
- Performance-optimointi
- Best Practices

### Result Pattern
📖 **[Result Pattern](https://github.com/xamk-mire/Xamk-wiki/blob/main/C%23/fin/04-Advanced/Patterns/Result-Pattern.md)** ✨ *Uusi!*

Funktionaalinen virheenkäsittely:
- Ongelma: Exception-pohjainen virheenkäsittely
- Result Pattern perusidea
- Railway Oriented Programming
- Result<T> toteutus C#:ssa
- Result vs Exceptions
- Käytännön esimerkkejä
- Result Pattern -kirjastot (FluentResults, LanguageExt)

### Caching
📖 **[Caching](https://github.com/xamk-mire/Xamk-wiki/blob/main/C%23/fin/04-Advanced/Patterns/Caching.md)** ✨ *Uusi!*

Välimuistitus suorituskyvyn parantamiseksi:
- Miksi caching on tärkeä?
- Caching-strategiat (Cache-Aside, Read-Through, Write-Through)
- Cache Levels (In-Memory, Distributed, CDN)
- ASP.NET Core IMemoryCache
- Cache Invalidation
- Distributed Caching (Redis)
- Decorator Pattern cachingille
- Best Practices ja Anti-patterns

### Decorator Pattern
📖 **[Decorator Pattern](https://github.com/xamk-mire/Xamk-wiki/blob/main/C%23/fin/04-Advanced/Patterns/Decorator-Pattern.md)** ✨ *Uusi!*

Suunnittelumalli toiminnallisuuden lisäämiseen:
- Mikä on Decorator Pattern?
- Decorator vs Inheritance
- Toteutus C#:ssa
- Käytännön esimerkkejä (Caching, Logging, Retry)
- Ketjutetut decoratorit
- Best Practices
- Open/Closed Principle

---

## Suunnitteluperiaatteet

### SOLID-periaatteet
📖 **[Design Principles](https://github.com/xamk-mire/Xamk-wiki/blob/main/C%23/fin/04-Advanced/Design-Principles.md)**

SOLID ja muut suunnitteluperiaatteet:
- Single Responsibility Principle (SRP)
- Open/Closed Principle (OCP)
- Liskov Substitution Principle (LSP)
- Interface Segregation Principle (ISP)
- Dependency Inversion Principle (DIP) ← **Tärkeä Clean Architecturessa!**
- DRY, KISS, YAGNI

---

## Muut hyödylliset materiaalit

### Hexagonal Architecture
📖 **[Hexagonal Architecture](https://github.com/xamk-mire/Xamk-wiki/blob/main/C%23/fin/04-Advanced/Architecture/Hexagonal-Architecture.md)**

Ports and Adapters -malli (vaihtoehtoinen näkökulma).

### Arkkitehtuurin johdanto
📖 **[Johdanto ohjelmistoarkkitehtuuriin](https://github.com/xamk-mire/Xamk-wiki/blob/main/C%23/fin/04-Advanced/Architecture/Johdanto.md)**

Yleiskatsaus ohjelmistoarkkitehtuuriin:
- Historia
- Miksi arkkitehtuuria tarvitaan?
- Yleiset käsitteet
- Arkkitehdin rooli

### Design Patterns
📖 **[Design Patterns](https://github.com/xamk-mire/Xamk-wiki/blob/main/C%23/fin/04-Advanced/Design-Patterns.md)**

Suunnittelumallit:
- Creational Patterns (Factory, Singleton, Builder)
- Structural Patterns (Adapter, Decorator, Facade)
- Behavioral Patterns (Strategy, Observer, Command)

### Unit Testing
📖 **[Unit Testing](https://github.com/xamk-mire/Xamk-wiki/blob/main/C%23/fin/04-Advanced/UnitTesting/Unit-Testing.md)**

Yksikkötestauksen perusteet (bonusmateriaali).

---

## Ulkoiset resurssit

### Microsoft-dokumentaatio

**Clean Architecture:**
- [.NET Application Architecture](https://learn.microsoft.com/en-us/dotnet/architecture/)
- [Clean Architecture with ASP.NET Core](https://learn.microsoft.com/en-us/dotnet/architecture/modern-web-apps-azure/)

**API Best Practices:**
- [Web API Design](https://learn.microsoft.com/en-us/azure/architecture/best-practices/api-design)
- [Pagination in REST APIs](https://learn.microsoft.com/en-us/azure/architecture/best-practices/api-design#pagination)

### Kirjat

**Clean Architecture:**
- "Clean Architecture" by Robert C. Martin (Uncle Bob), 2017
- "Implementing Domain-Driven Design" by Vaughn Vernon, 2013
- "Domain-Driven Design" by Eric Evans, 2003

### Blogit ja artikkelit

**Clean Architecture:**
- [The Clean Architecture](https://blog.cleancoder.com/uncle-bob/2012/08/13/the-clean-architecture.html) - Uncle Bob
- [Clean Architecture with .NET](https://jasontaylor.dev/) - Jason Taylor

**Result Pattern:**
- [Railway Oriented Programming](https://fsharpforfunandprofit.com/rop/) - Scott Wlaschin
- [Functional Error Handling](https://enterprisecraftsmanship.com/posts/functional-c-handling-failures-input-errors/)

**DTOs:**
- [DTO Pattern](https://martinfowler.com/eaaCatalog/dataTransferObject.html) - Martin Fowler

### NuGet-kirjastot

**AutoMapper (DTO mapping):**
- [AutoMapper](https://automapper.org/)
- NuGet: `AutoMapper`

**FluentValidation (Validation):**
- [FluentValidation](https://fluentvalidation.net/)
- NuGet: `FluentValidation`

**FluentResults (Result Pattern):**
- [FluentResults](https://github.com/altmann/FluentResults)
- NuGet: `FluentResults`

**LanguageExt (Functional C#):**
- [LanguageExt](https://github.com/louthy/language-ext)
- NuGet: `LanguageExt.Core`

---

## Lukemisjärjestys tehtävää varten

### Ennen aloittamista (pakollinen):
1. [Clean Architecture](https://github.com/xamk-mire/Xamk-wiki/blob/main/C%23/fin/04-Advanced/Architecture/Clean-Architecture.md)
2. [Domain-Driven Design perusteet](https://github.com/xamk-mire/Xamk-wiki/blob/main/C%23/fin/04-Advanced/Architecture/Domain-Driven-Design.md) (vähintään johdanto)

### Vaihe 1 aikana:
- [Design Principles](https://github.com/xamk-mire/Xamk-wiki/blob/main/C%23/fin/04-Advanced/Design-Principles.md) (erityisesti DIP)

### Vaihe 2 aikana:
- [DTOs](https://github.com/xamk-mire/Xamk-wiki/blob/main/C%23/fin/04-Advanced/Architecture/DTOs.md) ✨

### Vaihe 3 aikana:
- [Pagination](https://github.com/xamk-mire/Xamk-wiki/blob/main/C%23/fin/04-Advanced/Patterns/Pagination.md) ✨

### Vaihe 4 aikana:
- [Result Pattern](https://github.com/xamk-mire/Xamk-wiki/blob/main/C%23/fin/04-Advanced/Patterns/Result-Pattern.md) ✨

### Vaihe 5 aikana:
- [Caching](https://github.com/xamk-mire/Xamk-wiki/blob/main/C%23/fin/04-Advanced/Patterns/Caching.md) ✨
- [Decorator Pattern](https://github.com/xamk-mire/Xamk-wiki/blob/main/C%23/fin/04-Advanced/Patterns/Decorator-Pattern.md) ✨

### Valinnainen syventävä materiaali:
- [Hexagonal Architecture](https://github.com/xamk-mire/Xamk-wiki/blob/main/C%23/fin/04-Advanced/Architecture/Hexagonal-Architecture.md)
- [Design Patterns](https://github.com/xamk-mire/Xamk-wiki/blob/main/C%23/fin/04-Advanced/Design-Patterns.md)
- [Unit Testing](https://github.com/xamk-mire/Xamk-wiki/blob/main/C%23/fin/04-Advanced/UnitTesting/Unit-Testing.md)

---

## Tärkeimmät käsitteet

### Arkkitehtuuri
- **Clean Architecture** - Kerrosrakenne riippuvuuksilla sisäänpäin
- **Domain Layer** - Liiketoimintalogiikka, ei riippuvuuksia
- **Application Layer** - Use Cases, orchestration
- **Infrastructure Layer** - Toteutukset (repositories, EF Core)
- **Presentation Layer** - API, Controllers

### Patterns
- **Repository Pattern** - Abstrahoi tietokantakäsittely
- **DTO Pattern** - Siirtää dataa kerroksien välillä
- **Result Pattern** - Funktionaalinen virheenkäsittely
- **PagedResult Pattern** - Paginoidut tulokset
- **Decorator Pattern** - Lisää toiminnallisuutta ilman alkuperäisen koodin muuttamista
- **Caching Pattern** - Välimuistitus suorituskyvyn parantamiseksi

### Periaatteet
- **Dependency Inversion** - Riippuvuudet osoittavat abstraktion suuntaan
- **Separation of Concerns** - Jokainen kerros vastaa yhdestä asiasta
- **Single Responsibility** - Yksi luokka, yksi vastuu
- **Don't Repeat Yourself (DRY)** - Älä toista koodia

---

**Onnea oppimismatkaasi!** 🚀

Jos jokin linkki ei toimi tai materiaali puuttuu, ilmoita opettajalle.
