# Clean Architecture API: Varausjärjestelmä

Tervetuloa progressiiviseen Clean Architecture -oppimisharjoitukseen! Tässä tehtävässä rakennat varausjärjestelmän (booking system) API:n ja parannat sitä vaiheittaisesti oppien samalla modernin ohjelmistokehityksen parhaita käytäntöjä.

## Tavoitteet

Tämän tehtävän jälkeen osaat:

- ✅ Rakentaa sovelluksen Clean Architecture -mallilla alusta loppuun
- ✅ Soveltaa Dependency Inversion Principlea käytännössä
- ✅ Käyttää DTO:ita (Data Transfer Objects) kerroksien välisessä kommunikaatiossa
- ✅ Toteuttaa paginaation suurille datamäärille
- ✅ Soveltaa Result Pattern -mallia virheenkäsittelyyn
- ✅ Toteuttaa caching:in API:n suorituskyvyn parantamiseksi
- ✅ Ymmärtää **miksi** kukin parannus on tärkeä (ei vain miten)

## Mitä rakennat?

Rakennat **varausjärjestelmän**, jossa käyttäjät voivat:
- Varata kokoushuoneita ja laitteita
- Tarkastella varauksia
- Peruuttaa varauksia
- Hallita resursseja (huoneet, laitteet)

Järjestelmä estää päällekkäiset varaukset ja varmistaa liiketoimintasäännöt.

## Tehtävän rakenne

Tehtävä on jaettu viiteen progressiiviseen vaiheeseen:

### Vaihe 1: Perus Clean Architecture

[`Part1-BasicCleanArchitecture/`](Part1-BasicCleanArchitecture/README.md)

**Mitä teet:**
- Luet asiakkaan vaatimukset
- Tunnista domain-käsitteet ja liiketoimintasäännöt
- Rakenna sovellus Clean Architecture -mallilla (4 projektia)
- Toteuta perus CRUD-toiminnot

**Mitä opit:**
- Clean Architecture kerrosrakenne
- Dependency Inversion Principle
- Repository Pattern
- Use Case -pohjainen arkkitehtuuri

**Teoriamateriaalit:**
- [Clean Architecture](https://github.com/xamk-mire/Xamk-wiki/blob/main/C%23/fin/04-Advanced/Architecture/Clean-Architecture.md)
- [Domain-Driven Design](https://github.com/xamk-mire/Xamk-wiki/blob/main/C%23/fin/04-Advanced/Architecture/Domain-Driven-Design.md)

---

### Vaihe 2: DTO:iden käyttöönotto

[`Part2-DTOs/`](Part2-DTOs/README.md)

**Ongelma:**
"Domain-entitiettisi menevät suoraan API:iin... Mitä jos asiakas lähettää väärää dataa? Mitä jos haluat piilottaa sisäisiä kenttiä?"

**Mitä teet:**
- Ymmärrät miksi Domain-entiteettien palauttaminen API:sta on ongelma
- Luot Input ja Output DTO:t
- Refaktoroit sovellusta käyttämään DTO:ita
- Vertaat tilannetta ennen ja jälkeen

**Mitä opit:**
- Mikä on DTO ja miksi sitä käytetään?
- Over-posting ja under-posting ongelmat
- Mapping-strategiat
- Separation of Concerns

**Teoriamateriaalit:**
- [DTOs (Data Transfer Objects)](https://github.com/xamk-mire/Xamk-wiki/blob/main/C%23/fin/04-Advanced/Architecture/DTOs.md) (TODO)

---

### Vaihe 3: Paginaation lisääminen

[`Part3-Pagination/`](Part3-Pagination/README.md)

**Ongelma:**
"Asiakas soitti: 'Sovellus hidastuu kun varauksia on satoja! Kaikki latautuu kerralla...'"

**Mitä teet:**
- Ymmärrät miksi kaikkien tulosten palauttaminen on ongelma
- Toteutat `PagedResult<T>` -wrapperin
- Lisäät paginaation repositoryyn ja use caseihin
- Testaat eri sivuilla navigointia

**Mitä opit:**
- Offset-based pagination (Skip/Take)
- PagedResult pattern
- Query parametrit API:ssa
- Performance-optimointi

**Teoriamateriaalit:**
- [Pagination Patterns](https://github.com/xamk-mire/Xamk-wiki/blob/main/C%23/fin/04-Advanced/Patterns/Pagination.md) (TODO)

---

### Vaihe 4: Result Pattern

[`Part4-ResultPattern/`](Part4-ResultPattern/README.md)

**Ongelma:**
"Controllerisi on täynnä try-catch -lohkoja... Exceptionit lentävät joka suuntaan... Virheenkäsittely on sekavaa..."

**Mitä teet:**
- Ymmärrät Exception-pohjaisen virheenkäsittelyn ongelmat
- Toteutat `Result<T>` ja `Result` -luokat
- Refaktoroit use caseja palauttamaan Result-tyyppejä
- Muutat controllerin käsittelemään Result → HTTP status code

**Mitä opit:**
- Result Pattern ja Railway Oriented Programming
- Funktionaalinen virheenkäsittely
- Selkeämpi kontrollivuo
- Result vs Exception -vertailu

**Teoriamateriaalit:**
- [Result Pattern](https://github.com/xamk-mire/Xamk-wiki/blob/main/C%23/fin/04-Advanced/Patterns/Result-Pattern.md) (TODO)

---

### Vaihe 5: Caching

[`Part5-Caching/`](Part5-Caching/README.md)

**Ongelma:**
"API tekee samoja database-kyselyitä yhä uudelleen... Voiko tätä optimoida? Vastausajat ovat hitaat korkealla kuormituksella..."

**Mitä teet:**
- Ymmärrät miksi toistuvat database-kyselyt ovat ongelma
- Toteutat caching:in Decorator Pattern -mallilla
- Lisäät `IMemoryCache`:n BookingRepository:lle ja ResourceRepository:lle
- Toteutat cache invalidation -strategian
- Mittaat performance-parannuksen (10-100× nopeampi)

**Mitä opit:**
- Caching-strategiat (Absolute/Sliding expiration)
- Decorator Pattern
- Cache invalidation
- Performance-optimointi
- IMemoryCache vs IDistributedCache (Redis)

**Teoriamateriaalit:**
- [Caching Strategies](https://github.com/xamk-mire/Xamk-wiki/blob/main/C%23/fin/04-Advanced/Patterns/Caching.md) (TODO)
- [Decorator Pattern](https://github.com/xamk-mire/Xamk-wiki/blob/main/C%23/fin/04-Advanced/Patterns/Decorator-Pattern.md) (TODO)

---

## Miten aloitan?

### Esivaatimukset

- .NET 8 SDK
- Visual Studio 2022 / VS Code / Rider
- Perustiedot C#:sta ja ASP.NET Core:sta
- Ymmärrys OOP-käsitteistä

### Aloitusohjeet

1. **Lue teoriamateriaali:**
   - Aloita lukemalla [Clean Architecture](https://github.com/xamk-mire/Xamk-wiki/blob/main/C%23/fin/04-Advanced/Architecture/Clean-Architecture.md)
   - Tutustu [Domain-Driven Design](https://github.com/xamk-mire/Xamk-wiki/blob/main/C%23/fin/04-Advanced/Architecture/Domain-Driven-Design.md) -periaatteisiin

2. **Aloita Vaihe 1:**
   - Siirry kansioon [`Part1-BasicCleanArchitecture/`](Part1-BasicCleanArchitecture/)
   - Lue asiakkaan vaatimukset [`CustomerRequirements.md`](Part1-BasicCleanArchitecture/CustomerRequirements.md)
   - Seuraa [`README.md`](Part1-BasicCleanArchitecture/README.md) -ohjetta

3. **Etene vaiheittain:**
   - Älä hyppää yli vaiheiden!
   - Jokainen vaihe rakentuu edellisen päälle
   - Vertaa omaa ratkaisuasi malliratkaisuun

4. **Kysy apua tarvittaessa:**
   - Tarkista teoriamateriaali
   - Katso malliratkaisut
   - Kysy opettajalta tai kavereilta

## Pedagoginen lähestymistapa

Tämä tehtävä on **johdettu tutoriaali** - opit tekemällä!

Jokaisessa vaiheessa:

1. **Konteksti:** Esitellään todellinen ongelma
2. **Teoria:** Lyhyt intro ratkaisuun
3. **Suunnittele itse:** Yritä ratkaista ongelma itse ensin
4. **Toteuta:** Ohjeet toteutukseen
5. **Vertaa:** Mallitoteutus + selitys
6. **Reflektoi:** Mitä opit? Miksi tämä on parempi?

**Älä vain kopioi koodia!** Yritä itse ensin, sitten vertaa ja opi eroista.

## Arviointiperusteet

### Hyväksytty (1-2)
- ✅ Vähintään 4 ensimmäistä vaihetta toteutettu
- ✅ Koodi kääntyy ja toimii
- ✅ Perus Clean Architecture -rakenne
- ✅ CRUD-toiminnot toimivat

### Hyvä (3-4)
- ✅ Selkeä kerrosjako ja riippuvuudet oikein
- ✅ DTO:t käytössä oikein (Input vs Output)
- ✅ Paginaatio toimii ja on toteutettu oikein
- ✅ Result Pattern käytössä johdonmukaisesti
- ✅ Liiketoimintalogiikka Domain-kerroksessa
- ✅ Koodi on siistiä ja luettavaa

### Kiitettävä (5)
- ✅ Kaikki 5 vaihetta toteutettu (sis. Caching)
- ✅ Erinomainen arkkitehtuuri
- ✅ Kattava virheenkäsittely
- ✅ Caching toteutettu oikein (Decorator Pattern)
- ✅ Yksikkötestit (bonus)
- ✅ Validoinnit kunnossa
- ✅ Omat parannukset/lisäominaisuudet
- ✅ Syvällinen ymmärrys periaatteista

## Bonushaasteet (vapaaehtoisia)

Jos haluat haastaa itseäsi lisää:

1. **Yksikkötestit:**
   - Testaa Domain-entiteettejä
   - Testaa Use Cases -toiminnallisuutta
   - Mock:aa riippuvuudet

2. **Lisäominaisuuksia:**
   - Suodatus (filtteröinti) varauksille (päivämäärä, resurssi)
   - Varauksen muokkaaminen
   - Varaushistoria
   - Resurssin saatavuustarkistus ennen varausta

3. **Teknisiä parannuksia:**
   - FluentValidation käyttöön
   - AutoMapper mappingiin
   - MediatR CQRS-mallille
   - Swagger-dokumentaatio

4. **Domain Events:**
   - `BookingCreated`, `BookingCancelled` -tapahtumat
   - Event Handler:it (esim. sähköpostinotifikaatiot)

## Palauttaminen

Palauta seuraavat:

1. **Kaikki vaiheiden koodi (vähintään 1-4, bonus: 5):**
   - BookingSystem.Domain
   - BookingSystem.Application
   - BookingSystem.Infrastructure
   - BookingSystem.API

2. **Dokumentaatio:**
   - README.md juuressa, joka selittää rakenteen
   - [`Questions.md`](Questions.md) - **Täytetty vastauksineen** (pakollinen!)

3. **Testausohjeet:**
   - Miten sovellus käynnistetään?
   - Esimerkkipyynnöt API:lle

**Varmista että:**
- ✅ Koodi kääntyy ja toimii
- ✅ Vähintään vaiheet 1-4 toteutettu (5 on bonus)
- ✅ README.md juuressa, joka selittää rakenteen
- ✅ Questions.md täytetty omilla vastauksilla

## Teknologiat

Käytä seuraavia teknologioita:

- **.NET 8/9** - Uusin LTS-versio
- **ASP.NET Core Web API** - REST API
- **Entity Framework Core** - ORM (tai InMemory-provider aluksi)

## Hyödylliset linkit

### Teoriamateriaalit (Wiki)
- [Clean Architecture](https://github.com/xamk-mire/Xamk-wiki/blob/main/C%23/fin/04-Advanced/Architecture/Clean-Architecture.md)
- [Domain-Driven Design](https://github.com/xamk-mire/Xamk-wiki/blob/main/C%23/fin/04-Advanced/Architecture/Domain-Driven-Design.md)
- [Layered Architecture](https://github.com/xamk-mire/Xamk-wiki/blob/main/C%23/fin/04-Advanced/Architecture/Layered-Architecture.md)
- [Design Principles](https://github.com/xamk-mire/Xamk-wiki/blob/main/C%23/fin/04-Advanced/Design-Principles.md)

### Ulkoiset resurssit
- [Microsoft: Architect modern web applications with ASP.NET Core and Azure](https://learn.microsoft.com/en-us/dotnet/architecture/modern-web-apps-azure/)
- [Clean Architecture - Uncle Bob](https://blog.cleancoder.com/uncle-bob/2012/08/13/the-clean-architecture.html)
- [.NET Clean Architecture Solution Template](https://github.com/jasontaylordev/CleanArchitecture)

### Video-opetukset
- [Clean Architecture with ASP.NET Core](https://www.youtube.com/results?search_query=clean+architecture+asp.net+core)

## 💬 Tuki ja kysymykset

Jos tarvitset apua:

1. **Tarkista teoriamateriaali** - Vastaus voi löytyä wiki-sivuilta
2. **Katso malliratkaisut** - Solution-kansiot jokaisessa vaiheessa
3. **Kysy kavereilta** - Keskustelkaa ratkaisuista
4. **Kysy opettajalta** - Olemme auttamassa!

## Vinkkejä onnistumiseen

1. **Älä kiirehtele** - Ymmärrä jokainen konsepti ennen jatkamista
2. **Lue teoriamateriaali huolellisesti** - Se säästää aikaa myöhemmin
3. **Yritä itse ensin** - Älä katso heti malliratkaisua
4. **Vertaa ja opi** - Kun olet yrittänyt, vertaa malliratkaisuun
5. **Kysy kysymyksiä** - Ei ole tyhmiä kysymyksiä!
6. **Testaa usein** - Varmista että koodi toimii jokaisen muutoksen jälkeen
7. **Commit usein** - Käytä Git:iä, jotta voit palata takaisin
8. **Vastaa kysymyksiin** - Täytä [`Questions.md`](Questions.md) jokaisen vaiheen jälkeen (auttaa ymmärtämään)

## 🚦 Vaiheittainen eteneminen

```
┌─────────────────────────────────────────────────────────┐
│  Vaihe 1: Clean Architecture Foundation (3-4h)          │
│  ✓ Asiakkaan vaatimukset                                │
│  ✓ Domain-mallinnus                                     │
│  ✓ 4 projektia                                          │
│  ✓ CRUD-toiminnot                                       │
└─────────────────────────────────────────────────────────┘
                           ↓
┌─────────────────────────────────────────────────────────┐
│  Vaihe 2: DTOs (1-2h)                                   │
│  ✓ Input/Output DTOs                                    │
│  ✓ Mapping                                              │
│  ✓ Refaktorointi                                        │
└─────────────────────────────────────────────────────────┘
                           ↓
┌─────────────────────────────────────────────────────────┐
│  Vaihe 3: Pagination (1-2h)                             │
│  ✓ PagedResult<T>                                       │
│  ✓ Query parameters                                     │
│  ✓ Repository updates                                   │
└─────────────────────────────────────────────────────────┘
                           ↓
┌─────────────────────────────────────────────────────────┐
│  Vaihe 4: Result Pattern (2-3h)                         │
│  ✓ Result<T> class                                      │
│  ✓ Use Case refactoring                                 │
│  ✓ Controller updates                                   │
└─────────────────────────────────────────────────────────┘
                           ↓
┌─────────────────────────────────────────────────────────┐
│  Vaihe 5: Caching (1-2h) [BONUS - Kiitettävään]         │
│  ✓ IMemoryCache                                         │
│  ✓ Decorator Pattern                                    │
│  ✓ Cache invalidation                                   │
│  ✓ Performance optimization                             │
└─────────────────────────────────────────────────────────┘
                           ↓
                    ✨ VALMIS! ✨
```

## 📈 Mitä seuraavaksi?

Kun olet suorittanut vaiheet 1-5, voit jatkaa:

1. **CQRS Pattern** - Erottele komennot ja kyselyt (seuraava luonnollinen vaihe!)
2. **MediatR** - Mediator-malli Use Caseille
3. **Redis** - Distributed caching monelle serverille
4. **Domain Events** - Tapahtumapohjainen arkkitehtuuri
5. **Event Sourcing** - Tallenna tapahtumat
6. **Microservices** - Jaa sovellus pienempiin palveluihin

---

**Onnea matkaan! Opit paljon tämän tehtävän aikana.**

**Muista:** Hyvä arkkitehtuuri ei synny yhdessä yössä. Se on jatkuva oppimisprosessi!
