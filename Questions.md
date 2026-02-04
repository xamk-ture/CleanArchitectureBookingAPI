# Clean Architecture API - Reflektiokysymykset

Vastaa seuraaviin kysymyksiin omien sanojesi mukaan. Kirjoita vastauksesi kysymyksen alle. Rehellisyys on tärkeämpää kuin "oikeat" vastaukset - tavoitteena on syventää ymmärrystäsi.

---

## Vaihe 1: Clean Architecture

### 1. Mikä on Clean Architecture ja miksi sitä käytetään?

**Vastaus:**
```
[Kirjoita vastauksesi tähän]
```

### 2. Selitä Dependency Inversion Principle (DIP) omilla sanoillasi. Miksi se on tärkeä Clean Architecturessa?

**Vastaus:**
```
[Kirjoita vastauksesi tähän]
```

### 3. Mitkä ovat Clean Architecturen neljä pääkerrosta sovelluksessasi? Mikä on kunkin kerroksen vastuu?

**Vastaus:**
```
Domain:

Application:

Infrastructure:

API/Presentation:
```

### 4. Miksi Domain-kerros ei saa riippua muista kerroksista?

**Vastaus:**
```
[Kirjoita vastauksesi tähän]
```

### 5. Mikä on Repository Pattern ja mitä ongelmaa se ratkaisee?

**Vastaus:**
```
[Kirjoita vastauksesi tähän]
```

### 6. Mikä on Use Case (Application Service) ja miten se eroaa Controllerista?

**Vastaus:**
```
[Kirjoita vastauksesi tähän]
```


---

## Vaihe 2: DTOs (Data Transfer Objects)

### 8. Mikä on DTO ja miksi sitä käytetään?

**Vastaus:**
```
[Kirjoita vastauksesi tähän]
```

### 9. Selitä Over-posting -ongelma konkreettisella esimerkillä. Miten DTO ratkaisee sen?

**Vastaus:**
```
[Kirjoita vastauksesi tähän]
```

### 10. Mikä ero on Input DTO:lla ja Output DTO:lla? Anna esimerkki kummastakin sovelluksestasi.

**Vastaus:**
```
Input DTO:

Output DTO:
```

### 11. Miksi Domain-entiteettejä ei pidä palauttaa suoraan API:sta?

**Vastaus:**
```
[Kirjoita vastauksesi tähän]
```

### 13. Millaisia ongelmia DTO:t voivat aiheuttaa? Mitkä ovat niiden haitat?

**Vastaus:**
```
[Kirjoita vastauksesi tähän]
```

---

## Vaihe 3: Paginaatio

### 14. Miksi paginaatio on tärkeä? Mitä ongelmia se ratkaisee?

**Vastaus:**
```
[Kirjoita vastauksesi tähän]
```

### 15. Selitä Offset-based pagination (Skip/Take). Miten se toimii?

**Vastaus:**
```
[Kirjoita vastauksesi tähän]
```

### 16. Mikä on PagedResult<T> ja miksi se on parempi kuin palauttaa vain lista?

**Vastaus:**
```
[Kirjoita vastauksesi tähän]
```

### 17. Mitä tietoja PagedResult sisältää ja miksi juuri nämä tiedot ovat tärkeitä?

**Vastaus:**
```
[Kirjoita vastauksesi tähän]
```


### 19. Mitkä ovat Offset-based pagination:in rajoitukset? Milloin Cursor-based olisi parempi?

**Vastaus:**
```
[Kirjoita vastauksesi tähän]
```

---

## Vaihe 4: Result Pattern

### 20. Mikä on Result Pattern ja miksi sitä käytetään?

**Vastaus:**
```
[Kirjoita vastauksesi tähän]
```

### 21. Mitkä ovat Exception-pohjaisen virheenkäsittelyn ongelmat?

**Vastaus:**
```
[Kirjoita vastauksesi tähän]
```

### 22. Selitä Railway Oriented Programming -konsepti omilla sanoillasi.

**Vastaus:**
```
[Kirjoita vastauksesi tähän]
```

### 23. Mikä ero on Result<T>:llä ja Result:lla (ilman T:tä)? Anna esimerkki kummankin käytöstä.

**Vastaus:**
```
Result<T>:

Result (ilman T):
```

---

## Vaihe 5: Caching 

### 26. Mikä on caching ja miksi se parantaa suorituskykyä?

**Vastaus:**
```
[Kirjoita vastauksesi tähän]
```

### 27. Selitä Decorator Pattern. Miksi se on hyvä tapa toteuttaa caching?

**Vastaus:**
```
[Kirjoita vastauksesi tähän]
```

### 28. Mikä on cache invalidation ja miksi se on vaikeaa? 

**Vastaus:**
```
[Kirjoita vastauksesi tähän]
```


### 30. Mitä dataa kannattaa cachettaa ja mitä ei? Miksi?

**Vastaus:**
```
Kannattaa cachettaa:

Ei kannata cachettaa:
```

---


## Palauta tämä tiedosto osana tehtävääsi!

Rehellisyys on tärkeää. Vastaukset auttavat sekä sinua että opettajaa ymmärtämään missä olet onnistunut ja missä tarvitset vielä tukea.

**Hyvä vastaus:**
- On omilla sanoilla kirjoitettu
- Sisältää konkreettisia esimerkkejä
- Osoittaa ymmärrystä "miksi", ei vain "miten"
- On rehellinen (esim. "En vieläkään ymmärrä täysin...")

**Huono vastaus:**
- Kopioi suoraan teoriamateriaaleista
- On liian lyhyt ("Joo, ymmärsin")
- Ei liity omaan toteutukseen
