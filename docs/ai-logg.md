# AI-logg

Verktyg: Claude (Anthropic). Jag har läst igenom allt som AI tagit fram och kontrollerat det mot kundens svar och uppgiftens krav.

| Datum | Vad jag använde AI till | Vad jag själv gjorde och ändrade |
|---|---|---|
| 2026-12-01 | Feedback på mina kundfrågor. Skelett (rubriker) för docs-filerna, README och tabellen i 02-kundfragor. Instruktionsfil för att sätta upp GitHub Project (etiketter, milestones, docs-issues, fält och iterationer). | Skrev kundfrågorna själv och skickade dem till kunden. Skapade repot och Projectet. Satte upp vyerna och automatiseringarna i webbläsaren. |
| 2026-12-07 | Kontroll av hur långt jag kommit med Del A jämfört med kraven. | Skrev företagsbeskrivningen i 01 med egna ord och tog fram källor. Förde in kundens svar (Robin, 7 dec) i 02. |
| 2026-12-08 | **01-foretaget:** förklaring av begreppen intressenter, personas, problem i en mening och scope. AI skrev intressenter, personas, problemet i en mening och scope utifrån min text och kundens svar, och rättade språket i min text. | Skrev stycket om problemet och lade till källor själv. Bad om att personan Ahmed Karimi skulle byta namn, och den heter nu Oskar Nilsson överallt. Kontrollerade att rollerna stämmer med kundens svar. |
| 2026-12-08 | **02-kundfragor:** AI skrev kolumnen "Vad det ändrade" för alla tio svar. | Frågorna och svaren är mina och kundens. Uppdaterade formuleringen av fråga 8. |
| 2026-12-08 | **03-use-cases:** AI skrev aktörstabell, use case-diagram i Mermaid och sex use cases med flöden. | Läste igenom och kontrollerade att diagrammet visas på GitHub. |
| 2026-12-08 | **04-user-stories:** AI skrev 21 user stories med Givet/När/Så, MoSCoW-prioritering och sex missbruksberättelser utifrån use cases och kundens svar. | Kontrollerade prioriteringen mot kundens svar. Antagandet att ett skift är 12 timmar ska bekräftas med kunden. |
| 2026-12-08 | **05-design:** AI gjorde skisser, wireframes för sju vyer och den klickbara HTML-prototypen. Skisserna är AI-genererade i handritad stil, inte ritade av mig. | Klickade igenom prototypen. Slog på GitHub Pages så att prototypen har en länk. |
| 2026-12-08 | **06-teknisk-plan:** AI skrev ER-diagram, arkitekturskiss, API-endpoints, behörighetsmatris och två mätvärden. | Läste igenom planen. _(Fyll i om du ändrade något, t.ex. teknikval.)_ |
| 2026-12-08 | **GitHub Project:** AI kontrollerade Projectet mot kraven och rättade fältalternativ (Role, Won't, Bug), Roadmap-vyns datum, filtret i Must-vyn och gjorde Projectet publikt. AI skrev skriptet `scripts/skapa-issues.ps1` som skapade epics, stories och missbruksberättelser som issues. AI tog skärmdumparna i docs/board. | Körde skriptet själv. Epics, stories och missbruksberättelser skapades som issues den 8 december, alltså efter deadline för Del A. Innehållet fanns redan i docs/04. |

## Vad jag lärt mig
Jag har lärt mig att det lönar sig att förbereda sig ordentligt, och att kundens svar kan ändra hur man ska bygga och forma projektet. Till exempel fick jag fyra roller i stället för två efter Robins svar. Jag har också lärt mig vad en klickbar prototyp är, och att man kan publicera den som en länk direkt från GitHub med GitHub Pages. Det visste jag inte innan.
