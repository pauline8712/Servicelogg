# 06 – Teknisk plan

## Domänmodell (ER-diagram)
```mermaid
erDiagram
    RUTT ||--o{ FARTYG : "trafikeras av"
    RUTT ||--o{ TERMINAL : "har"
    RUTT ||--o{ AVGANG : "har"
    FARTYG ||--o{ AVGANG : "kör"
    TERMINAL ||--o{ AVGANG : "avgår från"
    AVGANG ||--o{ PROBLEM : "har"
    AVGANG ||--o{ PASSAGERARMEDDELANDE : "har"
    FARTYG ||--o{ OVERLAMNING : "har"
    ANVANDARE ||--o{ PROBLEM : "loggar"
    ANVANDARE ||--o{ OVERLAMNING : "skriver"
    ANVANDARE ||--o{ PASSAGERARMEDDELANDE : "publicerar"
    FARTYG |o--o{ ANVANDARE : "arbetar på"
    TERMINAL |o--o{ ANVANDARE : "arbetar i"

    RUTT {
        int Id PK
        string Namn "Göteborg–Kiel"
    }
    FARTYG {
        int Id PK
        int RuttId FK
        string Namn
    }
    TERMINAL {
        int Id PK
        int RuttId FK
        string Namn
    }
    AVGANG {
        int Id PK
        int RuttId FK
        int FartygId FK
        int TerminalId FK "avgångsterminal"
        datetime Avgangstid
        string Fran
        string Till
    }
    ANVANDARE {
        int Id PK
        string Namn
        string Epost "unik"
        string LosenordHash
        string Roll "Besattning, Hamnpersonal, Skiftledare, Ruttansvarig"
        int FartygId FK "om besättning/skiftledare"
        int TerminalId FK "om hamnpersonal"
        int RuttId FK "om ruttansvarig"
    }
    PROBLEM {
        int Id PK
        int AvgangId FK
        int FartygId FK "satt om loggat ombord"
        int TerminalId FK "satt om loggat i terminal"
        string Plats "fritext"
        string Beskrivning
        string Svarighetsgrad "Lag, Medel, Hog"
        string Status "Oppen, Stangd"
        datetime Skapad
        int SkapadAvId FK
        datetime Stangd "null om öppen"
        int StangdAvId FK
        string Kommentar "vad som gjordes"
        int TilldeladId FK "Could, US-3.6"
    }
    OVERLAMNING {
        int Id PK
        int FartygId FK
        string Text
        datetime Skapad
        int SkapadAvId FK
    }
    PASSAGERARMEDDELANDE {
        int Id PK
        int AvgangId FK
        string Text "max 500 tecken"
        datetime Publicerad
        int SkapadAvId FK
        bool Borttagen
    }
```

**Viktiga regler i modellen**
- Ett problem hör till **antingen** ett fartyg **eller** en terminal (kundfråga 1 och 7). Det sätts automatiskt utifrån den som loggar, inte av användaren.
- Ett problem tas aldrig bort. Det byter bara status från Öppen till Stängd (kundfråga 3).
- "Öppet längre än ett skift" sparas inte, utan räknas ut: `Svarighetsgrad = Hog` och `Status = Oppen` och `Skapad` är äldre än 12 timmar (antagande, se 04).
- Passagerare finns inte i modellen. De loggar inte in och inga personuppgifter om dem sparas (kundfråga 9 och 10).

## Arkitektur
```mermaid
flowchart LR
    subgraph Klient["Webbläsare (mobil och dator)"]
        SPA["Personalapp<br/>React (V-1 till V-6)"]
        PUB["Publik avgångssida<br/>(V-7, ingen inloggning)"]
    end

    subgraph Server["ASP.NET Core Web API"]
        AUTH["Inloggning<br/>JWT i httpOnly-cookie"]
        CTRL["Controllers<br/>/api/..."]
        POL["Behörighet<br/>roll + fartyg/terminal"]
        SVC["Services<br/>affärsregler"]
        PUBAPI["Publik endpoint<br/>/api/public/..."]
    end

    DB[("SQL Server<br/>via EF Core")]

    SPA -- "HTTPS, JSON" --> AUTH
    SPA -- "HTTPS, JSON" --> CTRL
    CTRL --> POL --> SVC --> DB
    PUB -- "HTTPS, JSON<br/>bara läsning" --> PUBAPI --> DB
```

| Del | Val | Varför |
|---|---|---|
| Frontend | React (SPA), mobilanpassad | Personalen använder mobilen ombord (persona Maria och Oskar). |
| Backend | ASP.NET Core Web API (C#) | REST-API som frontend anropar. All behörighet kontrolleras här, aldrig bara i frontend. |
| Databas | SQL Server med Entity Framework Core | Relationsdata (avgång, fartyg, problem) passar bra i tabeller. |
| Inloggning | E-post och lösenord, lösenord hashas, JWT i httpOnly-cookie | Varje anrop vet vem användaren är, vilken roll den har och vilket fartyg eller vilken terminal den hör till. |
| Publik sida | Egen endpoint utan inloggning som bara returnerar avgångsinfo och meddelanden | Passagerare ska inte kunna nå interna data (MB-4). |

## API-endpoints
| Metod | Endpoint | Beskrivning | Roll | Story |
|---|---|---|---|---|
| POST | `/api/auth/login` | Logga in, sätter cookie | Alla anställda | US-1.1 |
| POST | `/api/auth/logout` | Logga ut, tar bort cookie | Alla anställda | US-1.4 |
| GET | `/api/me` | Inloggad användare: namn, roll, fartyg/terminal | Alla anställda | US-1.1 |
| GET | `/api/problems?status=open` | Öppna problem, filtrerade på användarens fartyg/terminal, sorterade Hög först. Innehåller flaggan `overdue`. | Alla anställda | US-1.2, US-3.1, US-3.4 |
| GET | `/api/problems?status=open&fartygId=1` | Ruttansvarig filtrerar på fartyg eller terminal (`terminalId`) | Ruttansvarig | US-1.3, US-3.5 |
| GET | `/api/problems/{id}` | Ett problem. 404 om det inte hör till användarens fartyg/terminal. | Alla anställda | US-3.2 |
| POST | `/api/problems` | Logga ett problem (avgångId, plats, beskrivning, svårighetsgrad) | Besättning, hamnpersonal, skiftledare | US-2.1, US-2.2, US-2.3 |
| POST | `/api/problems/{id}/close` | Stäng ett problem, valfri kommentar. 409 om det redan är stängt. | Skiftledare | US-3.3 |
| PATCH | `/api/problems/{id}/assignee` | Tilldela en person (Could) | Skiftledare | US-3.6 |
| GET | `/api/departures` | Avgångar för användarens fartyg/terminal (till formuläret) | Besättning, hamnpersonal, skiftledare | US-2.4 |
| GET | `/api/handovers/latest` | Senaste överlämningen för skiftledarens fartyg | Skiftledare | US-4.2 |
| POST | `/api/handovers` | Spara en överlämning | Skiftledare | US-4.1 |
| GET | `/api/departures/{id}/messages` | Passagerarmeddelanden för en avgång | Skiftledare | US-5.1 |
| POST | `/api/departures/{id}/messages` | Publicera ett meddelande (max 500 tecken) | Skiftledare | US-5.1 |
| DELETE | `/api/messages/{id}` | Ta bort ett meddelande (markeras som borttaget) | Skiftledare | US-5.3 |
| GET | `/api/public/departures/{id}` | Publik: avgångsinfo och publicerade meddelanden. Inget annat. | Alla, ingen inloggning | US-5.2 |

**Felkoder som används**
- **400:** valideringsfel, t.ex. tomt fält eller för långt meddelande
- **401:** inte inloggad
- **403:** rätt fartyg eller terminal men fel roll (MB-1, MB-3, MB-5)
- **404:** problemet finns inte eller hör till ett annat fartyg eller en annan terminal (MB-2). Servern svarar 404 i stället för 403 så att man inte kan gissa sig till vilka id:n som finns.
- **409:** problemet är redan stängt

## Behörighetsmatris

### Vad får varje roll göra?
| Åtgärd | Besättning | Hamnpersonal | Skiftledare | Ruttansvarig | Passagerare |
|---|---|---|---|---|---|
| Logga in | ✅ | ✅ | ✅ | ✅ | – |
| Logga ett problem | ✅ eget fartyg | ✅ egen terminal | ✅ eget fartyg | ❌ | ❌ |
| Se lista över öppna problem | ✅ eget fartyg | ✅ egen terminal | ✅ eget fartyg | ✅ hela rutten | ❌ |
| Se problemdetaljer | ✅ eget fartyg | ✅ egen terminal | ✅ eget fartyg | ✅ hela rutten | ❌ |
| Stänga ett problem | ❌ | ❌ | ✅ eget fartyg | ❌ | ❌ |
| Tilldela ett problem (Could) | ❌ | ❌ | ✅ eget fartyg | ❌ | ❌ |
| Se markering "Öppet > 1 skift" | ❌ | ❌ | ✅ | ❌ | ❌ |
| Läsa överlämning | ❌ | ❌ | ✅ eget fartyg | ❌ | ❌ |
| Skriva överlämning | ❌ | ❌ | ✅ eget fartyg | ❌ | ❌ |
| Publicera/ta bort passagerarmeddelande | ❌ | ❌ | ✅ eget fartygs avgångar | ❌ | ❌ |
| Se avgångens publika sida | ✅ | ✅ | ✅ | ✅ | ✅ |

### Vilken data ser varje roll?
| Data | Besättning | Hamnpersonal | Skiftledare | Ruttansvarig | Passagerare |
|---|---|---|---|---|---|
| Problem på eget fartyg | ✅ | ❌ | ✅ | ✅ | ❌ |
| Problem på andra fartyg | ❌ | ❌ | ❌ | ✅ (egen rutt) | ❌ |
| Problem i egen terminal | ❌ | ✅ | ❌ | ✅ | ❌ |
| Problem i andra terminaler | ❌ | ❌ | ❌ | ✅ (egen rutt) | ❌ |
| Vem som loggat/stängt ett problem | ✅ | ✅ | ✅ | ✅ | ❌ |
| Överlämningar | ❌ | ❌ | ✅ eget fartyg | ❌ | ❌ |
| Passagerarmeddelanden | ✅ (publik sida) | ✅ (publik sida) | ✅ | ✅ (publik sida) | ✅ |
| Andra användares e-post och lösenord | ❌ | ❌ | ❌ | ❌ | ❌ |

> Behörigheten kontrolleras alltid i API:et utifrån inloggningen, inte utifrån vad frontend visar. Fartyg eller terminal tas från användarens konto och aldrig från det som skickas i anropet.

## Mätvärden
Två mätvärden som visar om lösningen löser problemet i en mening: att serviceproblem glöms bort vid skiftbyten.

### Mätvärde 1: Andel allvarliga problem som stängs inom ett skift
- **Vad:** Andelen problem med svårighetsgrad Hög som stängs inom 12 timmar från att de loggades.
- **Hur det mäts:** Ur databasen: problem med `Svarighetsgrad = Hog` där `Stangd − Skapad ≤ 12 h`, delat med alla problem med Hög. Räknas per vecka och fartyg.
- **Utgångsläge:** Okänt i dag, eftersom inget loggas. De första två veckorna blir nollmätning.
- **Mål:** Minst 80 % efter tre månader.
- **Varför:** Robin vill att det allvarligaste tas om hand först (kundfråga 3 och 4). Om andelen ökar fungerar sorteringen med Hög först och markeringen av gamla problem.

### Mätvärde 2: Andel loggade problem som blir stängda
- **Vad:** Andelen av alla loggade problem som faktiskt stängs, i stället för att bli liggande och glömmas.
- **Hur det mäts:** Ur databasen: problem med `Status = Stangd` inom 48 timmar, delat med alla problem som loggats under perioden. Räknas per vecka.
- **Utgångsläge:** I dag "skriver personalen ner det, eller glömmer det" (kundfråga 10), så problem försvinner utan spår.
- **Mål:** Minst 90 % av problemen stängs inom 48 timmar, och andelen ska öka vecka för vecka.
- **Varför:** Det mäter direkt kundens problem, att saker glöms bort. Om problem loggas och sedan stängs syns det att överlämningen fungerar och att inget faller mellan skiften.
