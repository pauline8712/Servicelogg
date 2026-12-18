# 06 – Teknisk plan

## Domänmodell (ER-diagram)
![ER-diagram för Servicelogg](06-er-diagram.png)

Diagrammet är ritat i Lucidchart ("Servicelogg ER-diagram").

### Tabellerna
| Tabell | Vad den innehåller |
|---|---|
| RUTT | Rutten Göteborg–Frederikshavn (T4 i 02). |
| FARTYG, TERMINAL | Fartygen och terminalerna på rutten. |
| AVGÅNG | En avgång har fartyg, datum och tid och rutt (Seid 7 i kundtråden). `Avslutad` sätts när avgången är avslutad och överlämnad. |
| AppUser | Testanvändarna. Klassen ärver `IdentityUser` från ASP.NET Core Identity, som i vecka 4. `Id` (string), `Email` och `PasswordHash` kommer från Identity. Själv lägger jag till `Namn`, `FartygId`, `TerminalId` och `RuttId`. Besättning hör till ett fartyg, hamnpersonal till en terminal, skiftledaren till ett fartyg eller en terminal, och ruttansvarig till rutten. |
| IdentityRole | Rollerna Besättning, Hamnpersonal, Skiftledare och Ruttansvarig. Tabellen skapas av Identity, och kopplingen mellan användare och roll (N–N) sköts av Identity. |
| PROBLEM | Det som loggas. |
| ÖVERLÄMNING | Skiftledarens överlämning. Hör till en avgång, eftersom ett skift är en avgång (T6). |
| PASSAGERARMEDDELANDE | Meddelanden på avgångens publika sida. |

### Viktiga regler i modellen
- **Ett skift är en avgång** (T6 i 02).
- **Problem ombord** hör till ett fartyg och den avgång där det loggades. **Problem i terminalen** hör till en terminal och har ingen avgång (`AvgångId` är tomt) (T7). Fartyg, terminal och avgång sätts automatiskt utifrån den som loggar, inte av användaren.
- **Fasta värden:**
  - `Kategori`: Hytt, Restaurang/butik, Städ, Skyltning/hitta, Teknik/wifi, Övrigt. Ingen kategori för säkerhet (T1, T2).
  - `Svårighetsgrad`: Låg, Medel, Hög.
  - `Status`: Öppen, Åtgärdad, Kan inte åtgärdas ombord (T5).
- **Stänga:** När ett problem får status Åtgärdad eller Kan inte åtgärdas ombord måste `VadSomGjordes` fyllas i (T5).
- **Följer med fartyget:** Ett öppet problem ombord ligger kvar i fartygets lista när avgången avslutas och visas för nästa skift (T8).
- **"Öppet mer än ett skift"** sparas inte, utan räknas ut: `Svårighetsgrad = Hög`, `Status = Öppen` och problemets avgång är avslutad. Då har problemet följt med till minst en avgång till (T6, US-3.4).
- **Återkommande:** `ÄrÅterkommande` sätts när problemet loggas, om ett annat problem med samma `Kategori` och samma `Plats` har loggats på samma fartyg eller i samma terminal de senaste 30 dagarna. Platsen jämförs utan hänsyn till stora eller små bokstäver och mellanslag i början eller slutet (T9).
- **Inget raderas.** Ett stängt problem är arkiverat och går att söka fram minst ett år bakåt (T11). Det behövs ingen egen arkivtabell. Ett meddelande som tas bort markeras med `Borttagen`.
- **Ändringar:** `Ändrad` och `ÄndradAvId` visar vem som senast ändrade ett problem (T12).
- **Användar-id är text:** Identity använder `string` som id. Därför är `SkapadAvId`, `ÄndradAvId`, `StängdAvId` och `TilldeladId` av typen `string`.
- **Passagerare** finns inte i modellen. De loggar inte in och inga personuppgifter om dem sparas.

### Seedning
Det finns ingen admin. När databasen skapas seedas (T13 i 02):
- rutten Göteborg–Frederikshavn med fartyg och terminaler
- avgångar, med datum som räknas fram från dagens datum så att de inte blir gamla
- testanvändare, minst en per roll, med påhittade namn och lösenord

## Arkitektur
```mermaid
flowchart LR
    subgraph Klient["Webbläsare (mobil och dator)"]
        SPA["Personalapp<br/>React (V-1 till V-6, V-8, V-9)"]
        PUB["Publik avgångssida<br/>(V-7, ingen inloggning)"]
    end

    subgraph Server[".NET Web API"]
        AUTH["Inloggning<br/>Identity + JWT (Bearer)"]
        CTRL["Controllers<br/>/api/..."]
        POL["Behörighet<br/>roll + fartyg/terminal"]
        SVC["Services<br/>affärsregler"]
        PUBAPI["Publik endpoint<br/>/api/public/..."]
    end

    DB[("PostgreSQL<br/>via EF Core<br/>seedad testdata")]

    SPA -- "HTTPS, JSON" --> AUTH
    SPA -- "HTTPS, JSON" --> CTRL
    CTRL --> POL --> SVC --> DB
    PUB -- "HTTPS, JSON<br/>bara läsning" --> PUBAPI --> DB
```

| Del | Val | Varför |
|---|---|---|
| Frontend | React (SPA), mobilanpassad | Personalen använder mobilen ombord (persona Maria och Oskar). |
| Backend | .NET Web API (C#) | REST-API som frontend anropar. All behörighet kontrolleras här, aldrig bara i frontend. |
| Databas | PostgreSQL med Entity Framework Core (Npgsql) och migreringar | Relationsdata (avgång, fartyg, problem) passar bra i tabeller. Appen driftsätts på Render, som har PostgreSQL men inte SQL Server. Testdata seedas. |
| Inloggning | E-post och lösenord med ASP.NET Core Identity (bara kärnan, `AddIdentityCore`), som i vecka 4. Lösenord hashas med salt (PBKDF2), minst 12 tecken, och kontot låses efter 5 felförsök. Vid inloggning får användaren en JWT som skickas i headern `Authorization: Bearer …` och slutar gälla efter 15 minuter. Signeringsnyckeln ligger i `dotnet user-secrets` lokalt och i en miljövariabel på Render, aldrig i repot. | Varje anrop vet vem användaren är, vilken roll den har och vilket fartyg eller vilken terminal den hör till. Token är signerad av servern och går inte att ändra. |
| Publik sida | Egen endpoint utan inloggning som bara returnerar avgångsinfo och meddelanden | Passagerare ska inte kunna nå interna data (MB-4). |

## API-endpoints
| Metod | Endpoint | Beskrivning | Roll | Story |
|---|---|---|---|---|
| POST | `/api/auth/login` | Logga in, returnerar en JWT. Fel e-post och fel lösenord ger samma 401. | Alla anställda | US-1.1 |
| GET | `/api/me` | Inloggad användare: namn, roll, fartyg/terminal | Alla anställda | US-1.1 |
| GET | `/api/problems?status=open` | Öppna problem för användarens fartyg eller terminal, Hög först och äldst först. Innehåller flaggorna `overdue` och `recurring`. | Alla anställda | US-1.2, US-3.1, US-3.4, US-3.7, US-7.1 |
| GET | `/api/problems?status=open&fartygId=1` | Ruttansvarig filtrerar på fartyg eller terminal (`terminalId`) | Ruttansvarig | US-1.3, US-3.5 |
| GET | `/api/problems/{id}` | Ett problem. 404 om det inte hör till användarens fartyg eller terminal. | Alla anställda | US-3.2 |
| POST | `/api/problems` | Logga ett problem (kategori, plats, svårighetsgrad, beskrivning). Ombord: avgångId. I terminalen: ingen avgång. | Besättning, hamnpersonal, skiftledare | US-2.1–2.4 |
| PUT | `/api/problems/{id}` | Ändra ett problem. Den som skapade det får rätta det samma skift, skiftledaren får alltid ändra. Annars 403. | Den som skapade, skiftledare | US-3.8 |
| DELETE | `/api/problems/{id}` | Ta bort ett problem. Nekas alltid med 403, eftersom problem aldrig tas bort. | Ingen roll | MB-8 |
| POST | `/api/problems/{id}/close` | Stäng ett problem med status Åtgärdad eller Kan inte åtgärdas ombord och vad som gjordes. 400 om vad som gjordes saknas, 409 om det redan är stängt. | Skiftledare (eget fartyg eller egen terminal) | US-3.3 |
| PATCH | `/api/problems/{id}/assignee` | Tilldela en person (Could) | Skiftledare | US-3.6 |
| GET | `/api/problems/archive?q=hytt` | Sök bland stängda problem, minst ett år bakåt | Alla anställda | US-3.9 |
| GET | `/api/statistics/recurring` | De fem vanligaste återkommande problemen per fartyg de senaste 30 dagarna | Ruttansvarig | US-7.2 |
| GET | `/api/departures` | Avgångar för användarens fartyg (till formuläret) | Besättning, skiftledare | US-2.4 |
| GET | `/api/departures/current` | Den aktuella avgången för skiftledarens fartyg (id, fartyg, tid), så att React vet var ett meddelande ska publiceras | Skiftledare (fartyg) | US-5.1 |
| GET | `/api/handovers/latest` | Senaste överlämningen för skiftledarens fartyg | Skiftledare (fartyg) | US-4.2 |
| POST | `/api/handovers` | Spara en överlämning för avgången. Avgången markeras som avslutad. | Skiftledare (fartyg) | US-4.1 |
| GET | `/api/departures/{id}/messages` | Passagerarmeddelanden för en avgång (ej byggt: vyn läser via den publika endpointen) | Skiftledare (fartyg) | US-5.1 |
| POST | `/api/departures/{id}/messages` | Publicera ett meddelande (max 200 tecken) | Skiftledare (fartyg) | US-5.1 |
| DELETE | `/api/messages/{id}` | Ta bort ett meddelande (markeras som borttaget) (ej byggt: US-5.3 är Could) | Skiftledare (fartyg) | US-5.3 |
| GET | `/api/public/departures/{id}` | Publik: rutt, fartyg, avgångstid och publicerade meddelanden. Inget annat. Visas i React på adressen `?avgang={id}`. | Alla, ingen inloggning | US-5.2 |

Det finns ingen endpoint för att logga ut. Servern sparar inga tokens, så React loggar ut genom att slänga token och visa inloggningssidan (US-1.4).

Problem tas aldrig bort, de arkiveras (T11, T12). `DELETE /api/problems/{id}` finns bara för att neka: den svarar alltid 403 och ingenting tas bort (MB-8).

**Felkoder som används**
- **400:** valideringsfel, t.ex. tomt fält, kategori saknas, vad som gjordes saknas eller meddelande längre än 200 tecken
- **401:** inte inloggad, eller en token som är ändrad eller har gått ut
- **403:** rätt fartyg eller terminal men fel roll, eller försök att ändra efter skiftet eller ta bort ett problem (MB-1, MB-3, MB-5, MB-7, MB-8)
- **404:** problemet finns inte eller hör till ett annat fartyg eller en annan terminal (MB-2). Servern svarar 404 i stället för 403 så att man inte kan gissa sig till vilka id:n som finns.
- **409:** problemet är redan stängt

## Behörighetsmatris
Skiftledaren är samma roll ombord och på terminalen, men visas i två kolumner eftersom behörigheten gäller olika platser.

### Vad får varje roll göra?
| Åtgärd | Besättning | Hamnpersonal | Skiftledare ombord | Skiftledare terminal | Ruttansvarig | Passagerare |
|---|---|---|---|---|---|---|
| Logga in | ✅ | ✅ | ✅ | ✅ | ✅ | – |
| Logga ett problem | ✅ eget fartyg | ✅ egen terminal | ✅ eget fartyg | ✅ egen terminal | ❌ | ❌ |
| Se lista över öppna problem | ✅ eget fartyg | ✅ egen terminal | ✅ eget fartyg | ✅ egen terminal | ✅ hela rutten | ❌ |
| Se problemdetaljer | ✅ eget fartyg | ✅ egen terminal | ✅ eget fartyg | ✅ egen terminal | ✅ hela rutten | ❌ |
| Rätta sitt eget problem samma skift | ✅ | ✅ | ✅ | ✅ | ❌ | ❌ |
| Ändra alla problem | ❌ | ❌ | ✅ eget fartyg | ✅ egen terminal | ❌ | ❌ |
| Stänga ett problem | ❌ | ❌ | ✅ eget fartyg | ✅ egen terminal | ❌ | ❌ |
| Ta bort ett problem | ❌ | ❌ | ❌ | ❌ | ❌ | ❌ |
| Tilldela ett problem (Could) | ❌ | ❌ | ✅ eget fartyg | ✅ egen terminal | ❌ | ❌ |
| Se markering "Öppet > 1 skift" | ❌ | ❌ | ✅ | ✅ | ❌ | ❌ |
| Se markering "återkommande" | ❌ | ❌ | ❌ | ❌ | ✅ | ❌ |
| Se topp fem återkommande problem | ❌ | ❌ | ❌ | ❌ | ✅ hela rutten | ❌ |
| Söka i arkivet | ✅ eget fartyg | ✅ egen terminal | ✅ eget fartyg | ✅ egen terminal | ✅ hela rutten | ❌ |
| Läsa och skriva överlämning | ❌ | ❌ | ✅ eget fartyg | ❌ | ❌ | ❌ |
| Publicera/ta bort passagerarmeddelande | ❌ | ❌ | ✅ eget fartygs avgångar | ❌ | ❌ | ❌ |
| Se avgångens publika sida | ✅ | ✅ | ✅ | ✅ | ✅ | ✅ |

> **Rätta i terminalen:** ett problem i terminalen har ingen avgång, så "samma skift" går inte att använda där. Hamnpersonal får därför rätta sitt eget problem i terminalen så länge det är öppet. När skiftledaren har stängt det går det inte längre. Robin svarade inte på det här, så det är mitt eget beslut.

### Vilken data ser varje roll?
| Data | Besättning | Hamnpersonal | Skiftledare ombord | Skiftledare terminal | Ruttansvarig | Passagerare |
|---|---|---|---|---|---|---|
| Problem på eget fartyg | ✅ | ❌ | ✅ | ❌ | ✅ | ❌ |
| Problem på andra fartyg | ❌ | ❌ | ❌ | ❌ | ✅ (egen rutt) | ❌ |
| Problem i egen terminal | ❌ | ✅ | ❌ | ✅ | ✅ | ❌ |
| Problem i andra terminaler | ❌ | ❌ | ❌ | ❌ | ✅ (egen rutt) | ❌ |
| Stängda problem i arkivet | ✅ eget fartyg | ✅ egen terminal | ✅ eget fartyg | ✅ egen terminal | ✅ (egen rutt) | ❌ |
| Vem som loggat, ändrat eller stängt ett problem | ✅ | ✅ | ✅ | ✅ | ✅ | ❌ |
| Statistik över återkommande problem | ❌ | ❌ | ❌ | ❌ | ✅ (egen rutt) | ❌ |
| Överlämningar | ❌ | ❌ | ✅ eget fartyg | ❌ | ❌ | ❌ |
| Passagerarmeddelanden | ✅ (publik sida) | ✅ (publik sida) | ✅ | ✅ (publik sida) | ✅ (publik sida) | ✅ |
| Andra användares e-post och lösenord | ❌ | ❌ | ❌ | ❌ | ❌ | ❌ |

> Behörigheten kontrolleras alltid i API:et utifrån inloggningen, inte utifrån vad frontend visar. Fartyg eller terminal tas från användarens konto och aldrig från det som skickas i anropet.

## Mätvärden
Mätvärdena bygger på Robins svar på vad som ska ha förändrats om en månad (Klas, fråga 10 i kundtråden): *"Att inget olöst problem försvinner vid skiftbytet, och att samma hytt inte anmäls tio gånger utan att någon gör något."*

### Mätvärde 1: Andel avgångar med överlämning
- **Vad:** Andelen avslutade avgångar där skiftledaren har skrivit en överlämning till nästa skift.
- **Hur det mäts:** Ur databasen: antal avgångar med `Avslutad` satt och minst en rad i `ÖVERLÄMNING`, delat med alla avslutade avgångar. Räknas per vecka och fartyg.
- **Utgångsläge:** I dag sker överlämningen muntligt och på papperslappar, och det som inte hann åtgärdas tappas bort (Klas, fråga 1).
- **Mål:** 100 % av avgångarna har en överlämning, så att inget olöst problem försvinner vid skiftbytet.
- **Varför:** Det mäter Robins första punkt. När varje avgång har en överlämning och de öppna problemen följer med fartyget (T8) vet nästa skift vad som är kvar.

### Mätvärde 2: Återkommande problem per fartyg
- **Vad:** Antalet problem som markeras som återkommande (`ÄrÅterkommande`) per fartyg de senaste 30 dagarna, och hur många gånger samma kategori och plats har loggats.
- **Hur det mäts:** Ur databasen: antal problem med `ÄrÅterkommande = true` per fartyg och 30 dagar, och det högsta antalet loggningar för samma kategori och plats under samma period. Samma uppgifter som ruttansvarig ser i topp fem (US-7.2).
- **Utgångsläge:** I dag loggas ungefär 5–15 problem per avgång, och hytter och skyltar kommer tillbaka oftast (Klas, fråga 9).
- **Mål:** Antalet återkommande problem ska minska från månad till månad, och ingen kategori och plats ska loggas tio gånger inom 30 dagar.
- **Varför:** Det mäter Robins andra punkt, att samma hytt inte ska anmälas tio gånger utan att någon gör något. När ruttansvarig ser topp fem kan en riktig lagning beställas, och då ska antalet sjunka.
