# Asiakkaan vaatimukset: Varausjärjestelmä

## Tausta

**Asiakas:** XAMK Facilities Management Oy  
**Päivämäärä:** 2.2.2026  
**Projekti:** Varausjärjestelmän kehittäminen

---

## Tilanne

XAMK Facilities Management Oy:llä on käytössä vanha Excel-pohjainen järjestelmä kokoushuoneiden ja laitteiden varaamiseen. Järjestelmä on osoittautunut tehottomaksi ja virhealttiiksi. Päällekkäisiä varauksia syntyy, varauksia katoaa, ja kukaan ei tiedä mikä huone on vapaana milloinkin.

**Asiakkaan sanat:**

> "Meillä on 15 kokoushuonetta ja 30 laitetta (kannettavia, projektoreita jne.) joita työntekijät varaavat. Nyt käytämme Exceliä ja sähköpostia, mikä on täysi kaaos! 
>
> Tarvitsemme yksinkertaisen järjestelmän, jossa:
> - Työntekijä voi varata huoneen tai laitteen tietylle ajanjaksolle
> - Näemme helposti mikä on varattuna ja milloin
> - Järjestelmä estää päällekkäiset varaukset automaattisesti
> - Voimme lisätä, muokata ja poistaa varauksia
> - Voimme hallinnoida resursseja (lisätä uusia huoneita/laitteita)
>
> Toistaiseksi tarvitsemme vain backend-API:n. Frontend tulee myöhemmin."

---

## Yksityiskohtaiset vaatimukset

### 1. Resurssien hallinta

**Resurssityyppit:**
- Kokoushuoneet (Meeting Rooms)
- Laitteet (Equipment)

**Resurssin tiedot:**
- Nimi (esim. "Kokoushuone A", "Kannettava 1")
- Tyyppi (Huone / Laite)
- Kuvaus (valinnainen)
- Saatavuustila (käytettävissä / pois käytöstä)

**Toiminnot:**
- Listaa kaikki resurssit
- Hae yksittäinen resurssi
- Lisää uusi resurssi
- Päivitä resurssin tiedot
- Poista resurssi

---

### 2. Varausten hallinta

**Varauksen tiedot:**
- Resurssi (mikä huone/laite)
- Varaaja (nimi)
- Alkamisaika
- Päättymisaika
- Varauksen tila (Odottaa / Vahvistettu / Peruttu)
- Luontiaika

**Toiminnot:**
- Listaa kaikki varaukset
- Hae yksittäinen varaus
- Luo uusi varaus
- Päivitä varausta (varaajan nimi, ajat)
- Peruuta varaus
- Hae tietyn resurssin varaukset
- Hae tietyn päivämäärän varaukset

---

### 3. Liiketoimintasäännöt

**Kriittiset säännöt (PAKOLLISIA):**

1. **Ei päällekkäisiä varauksia:**
   - Sama resurssi ei voi olla varattuna samaan aikaan kahdelle eri henkilölle
   - Varaus "klo 10:00-12:00" estää uuden varauksen "klo 11:00-13:00" samalle resurssille

2. **Ajanjakson validointi:**
   - Päättymisaika täytyy olla alkamisajan jälkeen
   - Varaus ei voi olla menneisyydessä
   - Varauksen maksimipituus on 8 tuntia

3. **Resurssin saatavuus:**
   - Vain käytettävissä olevaa resurssia voi varata
   - Jos resurssi poistetaan käytöstä, sen olemassa olevat varaukset säilyvät

4. **Varaajan tiedot:**
   - Varaajan nimi on pakollinen
   - Nimen tulee olla vähintään 2 merkkiä pitkä

---

### 4. Tekniset vaatimukset

**API:**
- RESTful API
- JSON-muotoinen data
- HTTP status koodit oikein (200, 201, 400, 404, 409 jne.)

**Virheenkäsittely:**
- Selkeät virheilmoitukset
- Validointivirheet palautetaan ymmärrettävästi

**Tietokanta:**
- Toistaiseksi voi käyttää InMemory-tietokantaa
- Myöhemmin siirretään oikeaan tietokantaan (SQL Server / PostgreSQL)

---

## Käyttötapaukset (Use Cases)

### Use Case 1: Kokoushuoneen varaaminen

**Skenario:**
Marko haluaa varata Kokoushuone A:n huomiseksi klo 14:00-16:00 tiimipalaveria varten.

**Vaiheet:**
1. Marko tarkistaa että Kokoushuone A on vapaana haluttuna aikana
2. Marko luo varauksen:
   - Resurssi: Kokoushuone A
   - Aika: 3.2.2026 klo 14:00-16:00
   - Varaaja: Marko Virtanen
3. Järjestelmä tarkistaa että:
   - Aikajaksossa ei ole päällekkäisyyksiä
   - Huone on käytettävissä
   - Varaus on max 8 tuntia
4. Järjestelmä luo varauksen tilassa "Vahvistettu"
5. Marko saa vahvistuksen varauksesta

---

### Use Case 2: Päällekkäisen varauksen esto

**Skenario:**
Liisa yrittää varata saman huoneen osittain päällekkäiselle ajalle.

**Vaiheet:**
1. Kokoushuone A on varattu klo 14:00-16:00
2. Liisa yrittää varata Kokoushuone A:n klo 15:00-17:00
3. Järjestelmä havaitsee päällekkäisyyden (15:00-16:00)
4. Järjestelmä estää varauksen ja palauttaa virheen:
   - "Resurssi on jo varattu tälle ajanjaksolle"

---

### Use Case 3: Varausten listaaminen

**Skenario:**
Admin haluaa nähdä kaikki tämän viikon varaukset.

**Vaiheet:**
1. Admin hakee kaikki varaukset
2. Järjestelmä palauttaa listan varauksista sisältäen:
   - Varauksen ID
   - Resurssityyppi ja nimi
   - Varaajan nimi
   - Alkamis- ja päättymisaika
   - Tila
3. Admin voi suodattaa päivämäärän mukaan (tuleva ominaisuus)

---

### Use Case 4: Resurssin poistaminen käytöstä

**Skenario:**
Kannettava 1 on rikki ja pitää poistaa käytöstä.

**Vaiheet:**
1. Admin merkitsee Kannettava 1:n pois käytöstä
2. Olemassa olevat varaukset säilyvät
3. Uusia varauksia ei voi tehdä tälle laitteelle
4. Kun laite korjataan, admin voi ottaa sen takaisin käyttöön

---

## Ensimmäisen version scope

**Mitä toteutetaan nyt (MVP - Minimum Viable Product):**

✅ Resurssien CRUD-operaatiot  
✅ Varausten CRUD-operaatiot  
✅ Päällekkäisyyden tarkistus  
✅ Perus validoinnit  
✅ RESTful API  

**Mitä EI toteuteta nyt (tulee myöhemmin):**

❌ Käyttäjien hallinta / autentikaatio  
❌ Sähköposti-notifikaatiot  
❌ Kalenterinäkymä  
❌ Raportointi  
❌ Suodatus ja haku (advanced)  
❌ Recurring varaukset (toistuva varaus)  

---

## API Endpoints (ehdotus)

### Resurssit:
```
GET    /api/resources          - Hae kaikki resurssit
GET    /api/resources/{id}     - Hae yksittäinen resurssi
POST   /api/resources          - Luo uusi resurssi
PUT    /api/resources/{id}     - Päivitä resurssi
DELETE /api/resources/{id}     - Poista resurssi
```

### Varaukset:
```
GET    /api/bookings           - Hae kaikki varaukset
GET    /api/bookings/{id}      - Hae yksittäinen varaus
POST   /api/bookings           - Luo uusi varaus
PUT    /api/bookings/{id}      - Päivitä varaus
DELETE /api/bookings/{id}      - Peruuta varaus
GET    /api/bookings/resource/{resourceId}  - Hae resurssin varaukset
```

---

## Esimerkkidataa

### Resurssit:

```json
[
  {
    "id": 1,
    "name": "Kokoushuone A",
    "type": "Room",
    "description": "Iso kokoushuone, 12 henkilöä",
    "isAvailable": true
  },
  {
    "id": 2,
    "name": "Kannettava 1",
    "type": "Equipment",
    "description": "Dell Latitude 5530",
    "isAvailable": true
  }
]
```

### Varaus:

```json
{
  "id": 1,
  "resourceId": 1,
  "bookedBy": "Marko Virtanen",
  "startTime": "2026-02-03T14:00:00",
  "endTime": "2026-02-03T16:00:00",
  "status": "Confirmed",
  "createdAt": "2026-02-02T10:30:00"
}
```

---

## Yhteenveto

**Asiakkaan tärkeimmät tarpeet:**

1. **Estä päällekkäiset varaukset** - Kriittisin ominaisuus!
2. **Yksinkertainen hallinta** - CRUD-toiminnot resursseille ja varauksille
3. **Validoinnit** - Järkevät liiketoimintasäännöt
4. **API-pohjainen** - Frontend tulee erikseen

**Menestyksen mittarit:**

- Päällekkäisiä varauksia EI synny
- Kaikki varaukset tallennetaan oikein
- API on yksinkertainen ja selkeä käyttää
- Virheet raportoidaan ymmärrettävästi

---

## Sinun tehtäväsi

Olet kehittäjä, joka sai tämän projektin. Tehtäväsi on:

1. **Analysoida** asiakkaan vaatimukset
2. **Tunnistaa** domain-käsitteet ja entiteetit
3. **Mallintaa** liiketoimintalogiikka
4. **Suunnitella** arkkitehtuuri
5. **Toteuttaa** järjestelmä Clean Architecture -mallia noudattaen

**Seuraava askel:** Siirry lukemaan [`README.md`](README.md) ja aloita suunnittelu

---

**Vinkki:** Kun luet näitä vaatimuksia, mieti:
- Mitkä ovat **domain-käsitteitä** (entiteettejä)?
- Mitkä ovat **liiketoimintasääntöjä**?
- Miten nämä tulisi mallintaa koodissa?
- Miten Clean Architecture auttaa tässä?
