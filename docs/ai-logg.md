# AI-logg

Verktyg: Claude (Anthropic).


## Logg
| Datum | Vad AI gjorde | Vad jag själv gjorde och bestämde |
|---|---|---|
| 1 dec | Gav feedback på mina kundfrågor. Skrev rubriker för docs-filerna, README och tabellen i 02. Skrev en instruktionsfil för att sätta upp GitHub Project. | Skrev kundfrågorna och skickade dem till kunden. Skapade repot och Projectet och satte upp vyer och automatiseringar. |
| 7 dec | Jämförde det jag hade gjort med kraven för Del A. | Skrev företagsbeskrivningen i 01 med egna ord och källor. Förde in kundens svar i 02. |
| 8 dec | **01:** Förklarade begreppen intressenter, personas, problem i en mening och scope. Gav mig feedback, rättade språket i min text och utvecklade texten. | Skrev kortfattat personas, intressenter och problemen. |
| 8 dec | **02:** Förklarade mina tio svar. | Frågorna är mina. Ändrade formuleringen av fråga 8. |
| 8 dec | **03, 04, 06:** Skrev use cases, user stories och missbruksberättelser utifrån sammanfattning| Läste igenom. Ändrade inget i sak. |
| 8 dec | **05:** Gjorde skisser, wireframes och den klickbara prototypen. | Klickade igenom prototypen och slog på GitHub Pages. |
| 8 dec | **GitHub Project:** Kontrollerade Projectet mot kraven, rättade fält och vyer. Gav förslag på issues och use cases| Kontrollerade och gjorde ändringar |
| 8 dec | **AI-logg:** Skrev ett första utkast till loggen och putsade min text om vad jag lärt mig. | Skrev "Vad jag lärt mig" själv. |
| 11 dec | **02:** Förklarade feedbacken, jämförde hela kundtråden med min lösning och listade skillnaderna med källa.| Läste kundtråden. Bestämde att rätta alla skillnader, inte bara de fyra läraren nämnde. Bestämde numreringen T1–T15 och att mina rader 1–10 bara ska handla om mina egna svar. Såg att "Före …" lät som att kunden hade ändrat sig och bad om omformulering. Valde seedning i stället för admin. |
| 11 dec | **04:** Skrev om user stories enligt feedbacken och kundtråden, och lade till nya stories och missbruksberättelser. | Bestämde MoSCoW (logga och överlämning Must, mönster Should, passagerarmeddelanden Could), den nya epicen "Mönster", var säkerhetshänvisningen ska ligga och att skiftledaren är samma roll ombord och på terminalen. |
| 11–13 dec | **Del B, planering och grund:** Gjorde en planering för Del B och förklarade upplägget från vecka 4 (lager, Identity, JWT, Testcontainers). Skapade filerna för entiteter, DbContext, seed, inloggning och CI efter att jag godkänt koden. | Bestämde att satsa på G, PostgreSQL och Render, lager som i vecka 4 och att koden skrivs utan å, ä och ö. Körde alla kommandon själv (projekt, paket, migrering, user-secrets, git). |
| 13–19 dec | **Del B, stories:** Bollade kod med mig och förklarade systemet och flödet, till exempel hur token och roller fungerar och när API:t ska svara 401, 403 eller 404. Föreslog koden steg för steg och skapade filerna efter att jag godkänt varje steg: backend, React, enhetstester och integrationstester. | Läste och godkände varje steg innan filerna skapades. Fattade besluten där underlaget saknades, till exempel att ruttansvarig ser hela rutten, maxlängder på texter, att skiftledaren får ändra stängda problem och vilka Should/Could-stories som skulle byggas. Testade i webbläsaren, körde testerna, committade, pushade och gjorde PR:erna. |
| 18 dec | **Render och boarden:** Satte upp databasen, API:t och React-sidan i Render. Tog skärmdumpar av boarden för Del B och skrev README för Del B. | Gav Render åtkomst till GitHub och skrev själv in anslutningssträngen och JWT-nyckeln. Godkände README:n. |
| 20 dec | **Demovideo:** Föreslog ett manus. Förkortade videon till under 5 minuter (snabbare tempo), höjde ljudet, förstorade bilden, komprimerade filen och lade upp den på Google Drive. Återställde testdatan på Render inför inspelningen. | Bestämde att videon bara ska visa hur appen fungerar. Spelade in videon själv och pratade. |


## Vad jag lärt mig
Jag har lärt mig att det lönar sig att förbereda sig ordentligt, och att kundens svar kan ändra hur man ska bygga och forma projektet. Till exempel fick jag fler roller än jag trodde efter Robins svar. Jag har också lärt mig vad en klickbar prototyp är, och att man kan publicera den som en länk direkt från GitHub med GitHub Pages. Det visste jag inte innan.

Efter feedbacken lärde jag mig att läsa hela kundtråden, inte bara svaren på mina egna frågor, eftersom kunden svarar alla som har samma case. Jag lärde mig också att inte låta AI gissa när information saknas, utan att själv bestämma eller fråga kunden.
