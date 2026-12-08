# 03 – Use cases

## Aktörer
| Aktör | Beskrivning |
|---|---|
| Besättning | Personal ombord. Loggar problem och ser listan för sitt fartyg. |
| Hamnpersonal | Personal i terminalen. Loggar problem och ser listan för sin terminal. |
| Skiftledare | Ansvarar för ett fartyg under ett skift. Kan allt som besättningen kan, och dessutom stänga problem, skriva överlämning och passagerarmeddelanden. |
| Ruttansvarig | Ser alla problem på rutten men kan bara läsa. |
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
    end

    Besattning --- UC0
    Besattning --- UC1
    Besattning --- UC2
    Hamn --- UC0
    Hamn --- UC1
    Hamn --- UC2
    Skift --- UC0
    Skift --- UC1
    Skift --- UC2
    Skift --- UC3
    Skift --- UC4
    Skift --- UC5
    Rutt --- UC0
    Rutt --- UC2
    Pass --- UC6
```

> UC-0 (Logga in) är ett förvillkor för alla use cases utom UC-6 och beskrivs inte i detalj här.

---

## UC-1: Logga ett problem
- **Aktör:** Besättning, hamnpersonal eller skiftledare
- **Förvillkor:** Användaren är inloggad och kopplad till ett fartyg (besättning, skiftledare) eller en terminal (hamnpersonal). Det finns en aktuell avgång.
- **Huvudflöde:**
  1. Användaren väljer "Nytt problem".
  2. Systemet visar ett formulär där avgången redan är vald utifrån användarens fartyg eller terminal.
  3. Användaren skriver plats i fritext (t.ex. "Däck 7, hytt 7214" eller "Väntehallen").
  4. Användaren skriver en beskrivning av problemet.
  5. Användaren väljer svårighetsgrad: Låg, Medel eller Hög.
  6. Användaren sparar.
  7. Systemet sparar problemet med status Öppen, tid och vem som loggade det.
  8. Systemet visar problemet i listan över öppna problem.
- **Alternativa flöden:**
  - **3a. Passagerarklagomål:** En passagerare har påpekat problemet. Användaren loggar det som vilket problem som helst och kan skriva i beskrivningen att det kommer från en passagerare.
  - **2a. Fel avgång:** Användaren byter till en annan avgång för samma fartyg eller terminal innan problemet sparas.
- **Felflöden:**
  - **6a. Obligatoriskt fält saknas:** Plats, beskrivning eller svårighetsgrad är tomt. Systemet sparar inte, markerar fältet och visar "Fyll i plats, beskrivning och svårighetsgrad".
  - **6b. Ingen uppkoppling:** Sparandet misslyckas. Systemet visar ett felmeddelande och behåller det användaren har skrivit så att det kan sparas igen.
  - **6c. Sessionen har gått ut:** Systemet skickar användaren till inloggningen.

---

## UC-2: Se öppna problem
- **Aktör:** Besättning, hamnpersonal, skiftledare eller ruttansvarig
- **Förvillkor:** Användaren är inloggad.
- **Huvudflöde:**
  1. Användaren öppnar listan över öppna problem.
  2. Systemet hämtar de öppna problem som användaren får se: besättning och skiftledare ser sitt fartyg, hamnpersonal ser sin terminal och ruttansvarig ser hela rutten.
  3. Systemet sorterar listan med svårighetsgrad Hög först, sedan Medel och Låg.
  4. Systemet visar plats, beskrivning, svårighetsgrad, avgång och när problemet loggades.
  5. Användaren väljer ett problem och ser detaljerna.
- **Alternativa flöden:**
  - **3a. Problem som legat för länge:** Ett problem med Hög har varit öppet längre än ett skift. Systemet visar en tydlig markering på det i skiftledarens lista.
  - **2a. Ruttansvarig filtrerar:** Ruttansvarig väljer ett visst fartyg eller en viss terminal för att se bara dess problem.
  - **2b. Inga öppna problem:** Systemet visar "Inga öppna problem".
- **Felflöden:**
  - **2c. Listan kan inte hämtas:** Systemet visar ett felmeddelande och en knapp för att försöka igen.
  - **5a. Problem utanför användarens fartyg eller terminal:** Användaren försöker öppna ett problem via en länk eller ett id som hör till ett annat fartyg eller en annan terminal. Systemet nekar och visar "Du har inte behörighet".

---

## UC-3: Stänga ett problem
- **Aktör:** Skiftledare
- **Förvillkor:** Skiftledaren är inloggad. Problemet är öppet och hör till skiftledarens fartyg.
- **Huvudflöde:**
  1. Skiftledaren öppnar ett problem från listan.
  2. Skiftledaren väljer "Stäng".
  3. Systemet ber skiftledaren bekräfta och kan ta emot en kort kommentar om vad som gjordes.
  4. Skiftledaren bekräftar.
  5. Systemet sätter status Stängd och sparar tid och vem som stängde.
  6. Problemet försvinner ur listan över öppna problem.
- **Alternativa flöden:**
  - **4a. Skiftledaren ångrar sig:** Skiftledaren väljer "Avbryt", och problemet förblir öppet.
- **Felflöden:**
  - **2a. Fel roll:** Besättning, hamnpersonal eller ruttansvarig ser ingen "Stäng"-knapp. Om de ändå försöker stänga via API:et nekar systemet med 403.
  - **5a. Problemet är redan stängt:** En annan skiftledare har redan stängt det. Systemet visar "Problemet är redan stängt" och uppdaterar listan.
  - **5b. Sparandet misslyckas:** Systemet visar ett felmeddelande och problemet förblir öppet.

---

## UC-4: Skriva överlämning
- **Aktör:** Skiftledare
- **Förvillkor:** Skiftledaren är inloggad och har ett pågående skift på sitt fartyg.
- **Huvudflöde:**
  1. Skiftledaren väljer "Skriv överlämning" i slutet av skiftet.
  2. Systemet visar alla öppna problem på fartyget, med Hög först.
  3. Skiftledaren skriver en kommentar till nästa skift.
  4. Skiftledaren sparar överlämningen.
  5. Systemet sparar överlämningen med tid och vem som skrev den.
  6. När nästa skiftledare loggar in visar systemet den senaste överlämningen och de öppna problemen, med Hög först.
- **Alternativa flöden:**
  - **2a. Inga öppna problem:** Systemet visar "Inga öppna problem". Skiftledaren kan ändå skriva en kommentar.
  - **4a. Spara utkast:** Skiftledaren sparar och fortsätter skriva senare under samma skift.
- **Felflöden:**
  - **4b. Kommentaren är tom:** Systemet sparar inte och visar "Skriv en kommentar till nästa skift".
  - **5a. Sparandet misslyckas:** Systemet visar ett felmeddelande och behåller texten.
  - **1a. Fel roll:** Besättning och hamnpersonal har inte tillgång till överlämningen. Systemet nekar.

---

## UC-5: Publicera passagerarmeddelande
- **Aktör:** Skiftledare
- **Förvillkor:** Skiftledaren är inloggad. Det finns en aktuell avgång för skiftledarens fartyg.
- **Huvudflöde:**
  1. Skiftledaren väljer "Nytt passagerarmeddelande" för en avgång.
  2. Skiftledaren skriver meddelandet, till exempel "Restaurangen öppnar 30 minuter senare".
  3. Skiftledaren förhandsgranskar hur det ser ut på den publika sidan.
  4. Skiftledaren publicerar.
  5. Systemet sparar meddelandet och visar det på avgångens publika sida (UC-6).
- **Alternativa flöden:**
  - **4a. Ta bort ett meddelande:** Skiftledaren tar bort ett meddelande som inte längre gäller, och det försvinner från den publika sidan.
- **Felflöden:**
  - **4b. Meddelandet är tomt eller för långt:** Systemet publicerar inte och visar vad som behöver ändras.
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
