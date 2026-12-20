# Servicelogg

Logg för serviceproblem per avgång. Fiktivt case inspirerat av Stena Line, byggt på offentlig information. Företaget har inte beställt något.

## Del B – Appen

**Live:** https://servicelogg.onrender.com
**API:** https://servicelogg-api.onrender.com

> Appen körs på Renders gratisnivå. API:t somnar efter cirka 15 minuter utan besök, så första inloggningen kan ta upp till en minut.

### Testkonton

Alla konton har lösenordet `Servicelogg-test-2026`. Kontona och lösenordet är påhittade och finns bara i testdatan.

| E-post | Roll | Hör till | Kan |
|---|---|---|---|
| `oskar@servicelogg.test` | Besättning | M/S Nordvind | Se och logga problem på sitt fartyg, rätta egna problem under samma skift |
| `lena@servicelogg.test` | Hamnpersonal | Terminal Göteborg | Se och logga problem i sin terminal, rätta egna problem medan de är öppna |
| `maria@servicelogg.test` | Skiftledare | M/S Nordvind | Allt besättningen kan, plus stänga och ändra problem, skriva överlämning och publicera passagerarmeddelanden |
| `karin@servicelogg.test` | Skiftledare | Terminal Göteborg | Allt hamnpersonalen kan, plus stänga och ändra problem i terminalen |
| `johan@servicelogg.test` | Ruttansvarig | Hela rutten | Läsa alla problem på rutten, inget annat |

Den publika avgångssidan (ingen inloggning) öppnas från Marias vy **Passagerarmeddelanden → Visa publik sida**.

### Köra lokalt

Det här behövs: .NET 10 SDK, Node 24 och Docker Desktop.

1. **Databasen.** Skapa en fil `.env` i rotmappen med ett lösenord du väljer själv (filen ignoreras av git):
   ```
   POSTGRES_PASSWORD=välj-ett-lösenord
   ```
   Starta PostgreSQL 17 i Docker. Den körs på port **5433** så att den inte krockar med en lokal PostgreSQL på 5432:
   ```
   docker compose up -d
   ```
2. **Hemligheter för API:t** med user-secrets, så att de aldrig hamnar i repot:
   ```
   cd backend/src/Servicelogg.Api
   dotnet user-secrets set "ConnectionStrings:Default" "Host=localhost;Port=5433;Database=servicelogg;Username=servicelogg;Password=<samma lösenord som i .env>"
   dotnet user-secrets set "Jwt:Key" "<en slumpad nyckel på minst 32 tecken>"
   ```
3. **Starta API:t.** Migrering och testdata körs automatiskt vid start:
   ```
   dotnet run --launch-profile http
   ```
   API:t körs på http://localhost:5134.
4. **Starta React** i en ny terminal:
   ```
   cd frontend
   npm ci
   npm run dev
   ```
   Öppna http://localhost:5173.

### Tester

```
dotnet test
```
Docker Desktop måste vara igång. Integrationstesterna startar en egen PostgreSQL med Testcontainers, så de rör inte din lokala databas.

- **Enhetstester:** regler för sortering och validering (logga, stänga, överlämning, meddelanden).
- **Integrationstester (WebApplicationFactory):** acceptanskriterier och missbruksberättelser MB-1 till MB-8, till exempel 401 utan inloggning, 403 för fel roll och 404 för andras fartyg eller terminal.

CI i GitHub Actions bygger och testar backend och lintar och bygger frontend vid varje push och PR.

### Byggt i Del B

- **Must:** US-1.1, US-1.2, US-2.1, US-2.2, US-2.3, US-3.1, US-3.2, US-3.3, US-3.7, US-4.1, US-4.2 och MB-1 till MB-8
- **Should och Could** (byggda för att Must-stories krävde dem): US-1.3, US-1.4, US-3.8, US-5.1 och US-5.2

### GitHub Project

Skärmdumpar av boarden efter Del B finns i [docs/board/del-b](docs/board/del-b/).

### Demovideo

[Servicelogg – demo (Google Drive, cirka 5 min)](https://drive.google.com/file/d/1FPKc39h4JDU8yr2Bh7AMJ8Yssy5yasz4/view?usp=drivesdk)

## Del A – Förstå kunden
- [01 – Företaget](docs/01-foretaget.md)
- [02 – Kundfrågor](docs/02-kundfragor.md)
- [03 – Use cases](docs/03-use-cases.md)
- [04 – User stories](docs/04-user-stories.md)
- [05 – Design](docs/05-design/README.md)
- [06 – Teknisk plan](docs/06-teknisk-plan.md)
- [AI-logg](docs/ai-logg.md)

## Länkar
- Klickbar prototyp: https://pauline8712.github.io/Servicelogg/05-design/prototyp/
- GitHub Project: https://github.com/users/pauline8712/projects/13
  - Fälten Status, Priority, Size, Typ, Role och Iteration. Fältet heter **Typ** eftersom GitHub reserverar namnet "Type".
  - Vyer: Board, Tabell (per epic), Roadmap (per iteration) och Must. Skärmdumpar finns i [docs/board](docs/board/).
