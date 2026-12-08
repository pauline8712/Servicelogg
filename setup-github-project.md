# Instruktioner till Claude Code: sätt upp resten av GitHub Project

Repo: `pauline8712/Servicelogg`
Project: "Servicelogg" (användarprojekt hos `pauline8712`)

Fälten är redan skapade i projektet: Status, Priority, Size, Typ, Role, Iteration.
Obs: fältet heter **Typ** (inte Type), eftersom "Type" är reserverat av GitHub.

Använd `gh` CLI. Om projekt-scope saknas, kör först:
`gh auth refresh -s project,read:project`

Fråga mig innan du tar bort något. Stoppa och rapportera om ett steg misslyckas
i stället för att gissa. Skapa INGA epics eller user stories – de skapas efter
kundsvaren på torsdag.

## 1. Etiketter (i repot)

Se till att exakt de här finns:
`story`, `security`, `use-case`, `design`, `docs`, `bug`, `frontend`, `backend`, `infra`

- `bug` finns troligen redan.
- Byt namn på `documentation` till `docs` om den finns (`gh label edit`).
- Skapa de som saknas (`gh label create`).
- Lista övriga standardetiketter och FRÅGA mig innan du tar bort dem.

## 2. Milestones (i repot)

Skapa via `gh api repos/pauline8712/Servicelogg/milestones`:
- "Del A – Förstå kunden", due_on 2026-12-06T22:59:00Z
- "Del B – Bygg och leverera", due_on 2026-12-13T22:59:00Z

## 3. Iterationer

Kontrollera med `gh project field-list` att Iteration-fältet har två
iterationer: start 2026-11-30 och 2026-12-07, längd 7 dagar, med namnen
"Del A – v49" och "Del B – v50". Om namnen inte stämmer och du inte kan
ändra dem via API: säg till, så gör jag det manuellt i webbläsaren.

## 4. Docs-issues för Del A

Skapa följande issues i repot. Alla får milestone "Del A – Förstå kunden".

| Titel | Etikett | Typ | Size |
|---|---|---|---|
| Skriv docs/01-foretaget | docs | Docs | M |
| Skriv docs/02-kundfragor | docs | Docs | S |
| Skriv docs/03-use-cases | docs, use-case | Docs | M |
| Skriv docs/04-user-stories | docs, story | Docs | L |
| Skapa skisser, wireframes och prototyp (docs/05-design) | design | Design | L |
| Skriv docs/06-teknisk-plan | docs | Docs | M |
| Uppdatera README med länkar | docs | Docs | XS |
| Fyll i AI-logg | docs | Docs | XS |
| Sätt upp GitHub Project | docs | Task | S |
| Skärmdumpar av vyerna till docs/board | docs | Docs | XS |

Varje issue-body ska kort beskriva vad som ska finnas i filen (se
uppgiftens krav) och en checklista med `- [ ]` för delarna.

## 5. Lägg till i projektet och sätt fält

För varje issue ovan:
- Lägg till i projektet (`gh project item-add`) om auto-add inte redan gjort det.
- Hämta fält- och options-id med `gh project field-list --format json`.
- Sätt med `gh project item-edit`:
  - Priority: Must
  - Size: enligt tabellen
  - Typ: enligt tabellen
  - Iteration: Del A – v49
  - Status: Backlog (Done för "Sätt upp GitHub Project" när allt är klart)
  - Role: lämna tomt (gäller bara stories)

## 6. Rapportera

Avsluta med en lista över vad som skapades och vad som eventuellt misslyckades.

## Görs manuellt i webbläsaren (går inte via API)

- **Vyer**: Board (per Status), Tabell grupperad per Parent issue med
  Priority/Size/Role/Iteration, Roadmap per Iteration, "Must" (filter
  `priority:Must`, grupperad/sorterad per Parent issue).
- **Workflows**: "Item added to project" → Backlog, "Pull request merged"
  → Done, "Auto-add to project" för repot.
