# 05 – Design

## Skisser
Grova skisser av de viktigaste vyerna, med anteckningar om vilka kundsvar som styrde designen.

### Skiss 1 – Lista och nytt problem (besättning)
![Skiss 1](skisser/skiss-1-lista-och-nytt-problem.png)

### Skiss 2 – Skiftledarens vy och stänga problem
![Skiss 2](skisser/skiss-2-skiftledare.png)

### Skiss 3 – Överlämning och publik avgångssida
![Skiss 3](skisser/skiss-3-overlamning-och-publik-sida.png)

## Wireframes
Wireframes för nio vyer. Vy-id:n (V-1 till V-9) är samma som i [04 – User stories](../04-user-stories.md).

| Id | Vy | Roll | Stories | Bild |
|---|---|---|---|---|
| V-1 | Inloggning | Alla anställda | US-1.1 | [V-1](wireframes/V-1-inloggning.png) |
| V-2 | Lista över öppna problem | Alla anställda | US-1.2, US-1.3, US-1.4, US-3.1, US-3.4, US-3.5, US-3.7, US-4.2, US-7.1 | [Skiftledare](wireframes/V-2-lista-skiftledare.png), [Ruttansvarig](wireframes/V-2-lista-ruttansvarig.png) |
| V-3 | Nytt problem | Besättning, hamnpersonal, skiftledare | US-2.1, US-2.2, US-2.3, US-2.4 | [V-3](wireframes/V-3-nytt-problem.png), [Felmeddelande](wireframes/V-3-nytt-problem-fel.png) |
| V-4 | Problemdetalj, ändra och stänga | Alla anställda (stänga: skiftledare) | US-1.3, US-3.2, US-3.3, US-3.6, US-3.8 | [V-4](wireframes/V-4-problemdetalj.png), [Stänga](wireframes/V-4-stang-bekraftelse.png) |
| V-5 | Överlämning | Skiftledare | US-4.1, US-4.2 | [V-5](wireframes/V-5-overlamning.png) |
| V-6 | Passagerarmeddelanden | Skiftledare | US-5.1, US-5.3 | [V-6](wireframes/V-6-passagerarmeddelanden.png) |
| V-7 | Avgångens publika sida | Passagerare (ingen inloggning) | US-5.2 | [V-7](wireframes/V-7-publik-sida.png) |
| V-8 | Återkommande problem | Ruttansvarig | US-7.1, US-7.2 | [V-8](wireframes/V-8-aterkommande.png) |
| V-9 | Arkiv och sökning | Alla anställda | US-3.9 | [V-9](wireframes/V-9-arkiv.png) |

### V-1 Inloggning
![V-1](wireframes/V-1-inloggning.png)

### V-2 Lista över öppna problem
Skiftledaren ser överlämningen överst och en markering på problem med Hög som varit öppna längre än ett skift. Ruttansvarig kan filtrera men inte logga eller ändra, och ser markeringen "Återkommande".

![V-2 skiftledare](wireframes/V-2-lista-skiftledare.png)
![V-2 ruttansvarig](wireframes/V-2-lista-ruttansvarig.png)

### V-3 Nytt problem
Kategori är obligatorisk, och under den står hänvisningen till säkerhetsrapporteringen. Hamnpersonal väljer ingen avgång, deras problem kopplas till terminalen. Samma formulär används när ett problem rättas eller ändras (US-3.8).

![V-3](wireframes/V-3-nytt-problem.png)
![V-3 fel](wireframes/V-3-nytt-problem-fel.png)

### V-4 Problemdetalj
Skiftledaren stänger med status Åtgärdad eller Kan inte åtgärdas ombord och skriver vad som gjordes. Den som loggade kan ändra under samma skift, skiftledaren kan alltid ändra.

![V-4](wireframes/V-4-problemdetalj.png)
![V-4 stäng](wireframes/V-4-stang-bekraftelse.png)

### V-5 Överlämning
![V-5](wireframes/V-5-overlamning.png)

### V-6 Passagerarmeddelanden
![V-6](wireframes/V-6-passagerarmeddelanden.png)

### V-7 Avgångens publika sida
![V-7](wireframes/V-7-publik-sida.png)

### V-8 Återkommande problem
Topp fem återkommande problem per fartyg de senaste 30 dagarna. Samma kategori och plats räknas som samma problem.

![V-8](wireframes/V-8-aterkommande.png)

### V-9 Arkiv och sökning
Stängda problem ett år bakåt. Man kan söka på plats, kategori och beskrivning.

![V-9](wireframes/V-9-arkiv.png)

## Klickbar prototyp
**Länk:** https://pauline8712.github.io/Servicelogg/05-design/prototyp/

Prototypen är en HTML-sida ([källkod](prototyp/index.html)). Till vänster finns en guide med huvudflödet för varje roll och en knapp för att starta det. Ingen data sparas, allt nollställs när sidan laddas om.

| Roll | Huvudflöde i prototypen |
|---|---|
| Besättning (Oskar) | Logga in → se öppna problem på fartyget → Nytt problem → välj kategori → Spara → öppna problemet → Ändra |
| Hamnpersonal (Lena) | Logga in → se bara terminalens problem → Nytt problem (ingen avgång) → Spara |
| Skiftledare (Maria) | Logga in → läs överlämningen → öppna problemet markerat "Öppet > 1 skift" → Stäng med status och vad som gjordes → Passagerarmeddelanden → Publicera → Visa publik sida → Skriv överlämning → Spara |
| Ruttansvarig (Johan) | Logga in → se alla problem på rutten → filtrera på fartyg/terminal → Återkommande problem → Arkiv |
| Passagerare | Öppna avgångens publika sida → läs meddelanden |
