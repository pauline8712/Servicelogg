# 03 – Use cases

## Aktörer
| Aktör | Beskrivning |
|---|---|
| Besättning | Personal ombord. Loggar problem och ser listan för sitt fartyg. |
| Hamnpersonal | Personal i terminalen. Loggar problem och ser listan för sin terminal. |
| Skiftledare | Ansvarar för ett fartyg eller en terminal under ett skift (ett skift är en avgång). Kan allt som besättningen eller hamnpersonalen kan, och dessutom ändra och stänga problem. Skiftledaren ombord skriver också överlämning och passagerarmeddelanden. |
| Ruttansvarig | Ser alla problem på rutten och vilka som återkommer, men kan bara läsa. |
| Passagerare | Loggar inte in. Ser passagerarmeddelanden på avgångens publika sida. |

## Use case-diagram
```mermaid
flowchart LR
    Besattning([👤 Besättning])
    Hamn([👤 Hamnpersonal])
    Skift([👤 Skiftledare])
    Rutt([👤 Ruttansvarig])
    Pass([👤 Passagerare])

    subgraph Servicelogg
        UC0((UC-0 Logga in))
        UC1((UC-1 Logga ett problem))
        UC2((UC-2 Se öppna problem))
        UC3((UC-3 Stänga ett problem))
        UC4((UC-4 Skriva överlämning))
        UC5((UC-5 Publicera passagerarmeddelande))
        UC6((UC-6 Se avgångens publika sida))
        UC7((UC-7 Rätta eller ändra ett problem))
        UC8((UC-8 Se återkommande problem))
        UC9((UC-9 Söka i arkivet))
    end

    Besattning --- UC0
    Besattning --- UC1
    Besattning --- UC2
    Besattning --- UC7
    Besattning --- UC9
    Hamn --- UC0
    Hamn --- UC1
    Hamn --- UC2
    Hamn --- UC7
    Hamn --- UC9
    Skift --- UC0
    Skift --- UC1
    Skift --- UC2
    Skift --- UC3
    Skift --- UC4
    Skift --- UC5
    Skift --- UC7
    Skift --- UC9
    Rutt --- UC0
    Rutt --- UC2
    Rutt --- UC8
    Rutt --- UC9
    Pass --- UC6
```

> UC-0 (Logga in) är ett förvillkor för alla use cases utom UC-6 och beskrivs inte i detalj här. Testanvändarna seedas, det finns ingen registrering.

---

## UC-1: Logga ett problem
- **Aktör:** Besättning, hamnpersonal eller skiftledare
- **Förvillkor:** Användaren är inloggad och kopplad till ett fartyg (besättning, skiftledare ombord) eller en terminal (hamnpersonal, skiftledare på terminalen).
- **Huvudflöde:**
  1. Användaren väljer "Nytt problem".
  2. Systemet visar ett formulär. Ombord är den aktuella avgången redan vald. I terminalen kopplas problemet till terminalen och inte till någon avgång.
  3. Användaren väljer kategori: Hytt, Restaurang/butik, Städ, Skyltning/hitta, Teknik/wifi eller Övrigt. Vid kategorivalet visas en tydlig hänvisning till säkerhetsrapporteringen för säkerhetsärenden.
  4. Användaren skriver plats i fritext (t.ex. "Däck 7, hytt 7312" eller "Väntehallen").
  5. Användaren väljer svårighetsgrad: Låg, Medel eller Hög.
  6. Användaren skriver en kort beskrivning av problemet.
  7. Användaren sparar.
  8. Systemet sparar problemet med status Öppen, tid och vem som loggade det. Om ett problem med samma kategori och plats har loggats på samma fartyg eller i samma terminal de senaste 30 dagarna markeras det som återkommande.
  9. Systemet visar problemet i listan över öppna problem.
- **Alternativa flöden:**
  - **3a. Säkerhetsärende:** Användaren inser att det är en säkerhetsfråga. Det finns ingen kategori för säkerhet, så användaren följer hänvisningen till säkerhetsrapporteringen i stället. Den som är osäker frågar skiftledaren.
  - **6a. Passagerarklagomål:** En passagerare har påpekat problemet. Användaren loggar det som vilket problem som helst och kan skriva i beskrivningen att det kommer från en passagerare.
  - **2a. Annan avgång:** Besättningen byter till en annan avgång för samma fartyg innan problemet sparas.
- **Felflöden:**
  - **7a. Obligatoriskt fält saknas:** Kategori, plats, svårighetsgrad eller beskrivning är tomt. Systemet sparar inte, markerar fältet och visar "Fyll i kategori, plats, svårighetsgrad och beskrivning".
  - **7b. Ingen uppkoppling:** Sparandet misslyckas. Systemet visar ett felmeddelande och behåller det användaren har skrivit så att det kan sparas igen.
  - **7c. Sessionen har gått ut:** Systemet skickar användaren till inloggningen.

---

## UC-2: Se öppna problem
- **Aktör:** Besättning, hamnpersonal, skiftledare eller ruttansvarig
- **Förvillkor:** Användaren är inloggad.
- **Huvudflöde:**
  1. Användaren öppnar listan över öppna problem.
  2. Systemet hämtar de öppna problem som användaren får se: besättning och skiftledare ombord ser sitt fartyg, hamnpersonal och skiftledare på terminalen ser sin terminal, och ruttansvarig ser hela rutten. Olösta problem från tidigare avgångar följer med fartyget och finns med.
  3. Systemet sorterar listan med svårighetsgrad Hög först, sedan Medel och Låg, och inom varje nivå det äldsta först.
  4. Systemet visar kategori, plats, beskrivning, svårighetsgrad, avgång eller terminal och när problemet loggades.
  5. Användaren väljer ett problem och ser detaljerna.
- **Alternativa flöden:**
  - **3a. Problem som legat för länge:** Ett problem med Hög har följt med till minst en avgång till utan att stängas. Systemet visar en tydlig markering på det i skiftledarens lista.
  - **3b. Återkommande problem:** Ett problem är markerat som återkommande. Markeringen syns för ruttansvarig.
  - **2a. Ruttansvarig filtrerar:** Ruttansvarig väljer ett visst fartyg eller en viss terminal för att se bara dess problem.
  - **2b. Inga öppna problem:** Systemet visar "Inga öppna problem".
- **Felflöden:**
  - **2c. Listan kan inte hämtas:** Systemet visar ett felmeddelande och en knapp för att försöka igen.
  - **5a. Problem utanför användarens fartyg eller terminal:** Användaren försöker öppna ett problem via en länk eller ett id som hör till ett annat fartyg eller en annan terminal. Systemet svarar 404 och visar inga uppgifter.

---

## UC-3: Stänga ett problem
- **Aktör:** Skiftledare
- **Förvillkor:** Skiftledaren är inloggad. Problemet är öppet och hör till skiftledarens fartyg eller terminal.
- **Huvudflöde:**
  1. Skiftledaren öppnar ett problem från listan.
  2. Skiftledaren väljer "Stäng".
  3. Skiftledaren väljer status: Åtgärdad eller Kan inte åtgärdas ombord.
  4. Skiftledaren skriver kort vad som gjordes.
  5. Skiftledaren bekräftar.
  6. Systemet sparar statusen, vad som gjordes, tid och vem som stängde.
  7. Problemet försvinner ur listan över öppna problem och finns i arkivet (UC-9).
- **Alternativa flöden:**
  - **5a. Skiftledaren ångrar sig:** Skiftledaren väljer "Avbryt", och problemet förblir öppet.
- **Felflöden:**
  - **4a. Vad som gjordes saknas:** Systemet stänger inte och visar "Skriv kort vad som gjordes".
  - **2a. Fel roll:** Besättning, hamnpersonal eller ruttansvarig ser ingen "Stäng"-knapp. Om de ändå försöker stänga via API:et nekar systemet med 403.
  - **6a. Problemet är redan stängt:** En annan skiftledare har redan stängt det. Systemet visar "Problemet är redan stängt" och uppdaterar listan.
  - **6b. Sparandet misslyckas:** Systemet visar ett felmeddelande och problemet förblir öppet.

---

## UC-4: Skriva överlämning
- **Aktör:** Skiftledare ombord
- **Förvillkor:** Skiftledaren är inloggad och har ett pågående skift, alltså en avgång, på sitt fartyg.
- **Huvudflöde:**
  1. Skiftledaren väljer "Skriv överlämning" i slutet av avgången.
  2. Systemet visar alla öppna problem på fartyget, med Hög först.
  3. Skiftledaren skriver en kommentar till nästa skift.
  4. Skiftledaren sparar överlämningen.
  5. Systemet sparar överlämningen med tid och vem som skrev den, och markerar avgången som avslutad. Öppna problem följer med fartyget till nästa avgång.
  6. När nästa skiftledare loggar in visar systemet den senaste överlämningen och de öppna problemen överst, med Hög först.
- **Alternativa flöden:**
  - **2a. Inga öppna problem:** Systemet visar "Inga öppna problem". Skiftledaren kan ändå skriva en kommentar.
- **Felflöden:**
  - **4a. Kommentaren är tom:** Systemet sparar inte och visar "Skriv en kommentar till nästa skift".
  - **5a. Sparandet misslyckas:** Systemet visar ett felmeddelande och behåller texten.
  - **1a. Fel roll:** Besättning, hamnpersonal och ruttansvarig har inte tillgång till överlämningen. Systemet nekar.

---

## UC-5: Publicera passagerarmeddelande
- **Aktör:** Skiftledare ombord
- **Förvillkor:** Skiftledaren är inloggad. Det finns en aktuell avgång för skiftledarens fartyg.
- **Huvudflöde:**
  1. Skiftledaren väljer "Nytt passagerarmeddelande" för en avgång.
  2. Skiftledaren skriver meddelandet, högst 200 tecken, till exempel "Restaurangen öppnar 30 minuter senare".
  3. Skiftledaren förhandsgranskar hur det ser ut på den publika sidan.
  4. Skiftledaren publicerar.
  5. Systemet sparar meddelandet och visar det på avgångens publika sida (UC-6).
- **Alternativa flöden:**
  - **4a. Ta bort ett meddelande:** Skiftledaren tar bort ett meddelande som inte längre gäller, och det försvinner från den publika sidan.
- **Felflöden:**
  - **4b. Meddelandet är tomt eller längre än 200 tecken:** Systemet publicerar inte och visar vad som behöver ändras.
  - **4c. Fel roll:** Andra roller kan inte publicera meddelanden. Systemet nekar med 403.
  - **5a. Publiceringen misslyckas:** Systemet visar ett felmeddelande och meddelandet syns inte på den publika sidan.

---

## UC-6: Se avgångens publika sida
- **Aktör:** Passagerare
- **Förvillkor:** Ingen inloggning krävs. Passageraren har länken till avgången.
- **Huvudflöde:**
  1. Passageraren öppnar avgångens publika sida.
  2. Systemet visar avgångens information (rutt, datum, tid) och publicerade passagerarmeddelanden, med det senaste först.
- **Alternativa flöden:**
  - **2a. Inga meddelanden:** Systemet visar "Inga meddelanden för den här avgången".
- **Felflöden:**
  - **1a. Avgången finns inte:** Systemet visar "Avgången hittades inte".
  - **2b. Interna uppgifter:** Den publika sidan visar aldrig interna problem, personalens namn eller överlämningar, oavsett vad som skickas i adressen.

---

## UC-7: Rätta eller ändra ett problem
- **Aktör:** Den som loggade problemet, eller skiftledare
- **Förvillkor:** Användaren är inloggad. Problemet hör till användarens fartyg eller terminal.
- **Huvudflöde:**
  1. Användaren öppnar ett problem.
  2. Användaren väljer "Ändra".
  3. Systemet visar formuläret med problemets uppgifter.
  4. Användaren ändrar och sparar.
  5. Systemet sparar ändringen med tid och vem som ändrade.
- **Alternativa flöden:**
  - **2a. Skiftledare:** Skiftledaren kan ändra alla problem på sitt fartyg eller i sin terminal, oavsett vem som loggade dem och när.
- **Felflöden:**
  - **2b. Skiftet är slut:** Den som loggade problemet försöker ändra det efter att avgången är avslutad och överlämnad. Systemet nekar och visar "Problemet kan bara rättas under samma skift". I terminalen finns ingen avgång, så där får hamnpersonal rätta sitt eget problem så länge det är öppet. När det är stängt nekar systemet.
  - **2c. Någon annans problem:** Besättning eller hamnpersonal försöker ändra ett problem som någon annan har loggat. Systemet nekar med 403.
  - **2d. Ta bort:** Det finns inget sätt att ta bort ett problem. Ett försök via API:et nekas, och problemet finns kvar.

---

## UC-8: Se återkommande problem
- **Aktör:** Ruttansvarig
- **Förvillkor:** Ruttansvarig är inloggad.
- **Huvudflöde:**
  1. Ruttansvarig öppnar vyn för återkommande problem.
  2. Systemet visar de fem vanligaste återkommande problemen för varje fartyg de senaste 30 dagarna.
  3. Ruttansvarig väljer ett problem och ser de problem som har loggats med samma kategori och plats.
- **Alternativa flöden:**
  - **2a. Färre än fem:** Ett fartyg har färre än fem återkommande problem. Systemet visar bara de som finns.
  - **2b. Inga återkommande problem:** Systemet visar "Inga återkommande problem de senaste 30 dagarna".
- **Felflöden:**
  - **1a. Fel roll:** Någon annan än ruttansvarig försöker öppna vyn. Systemet nekar med 403.
  - **2c. Statistiken kan inte hämtas:** Systemet visar ett felmeddelande och en knapp för att försöka igen.

---

## UC-9: Söka i arkivet
- **Aktör:** Besättning, hamnpersonal, skiftledare eller ruttansvarig
- **Förvillkor:** Användaren är inloggad.
- **Huvudflöde:**
  1. Användaren öppnar arkivet.
  2. Användaren skriver ett sökord, till exempel en plats eller en kategori.
  3. Systemet visar stängda problem som matchar, minst ett år bakåt, för användarens fartyg eller terminal (ruttansvarig ser hela rutten).
  4. Användaren väljer ett problem och ser detaljerna, också vad som gjordes.
- **Alternativa flöden:**
  - **2a. Inget sökord:** Systemet visar de senast stängda problemen.
  - **3a. Inga träffar:** Systemet visar "Inga problem hittades".
- **Felflöden:**
  - **3b. Sökningen misslyckas:** Systemet visar ett felmeddelande och en knapp för att försöka igen.
