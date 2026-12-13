# 01 – Företaget

## Om företaget
Stena Line är ett familjeägt färjerederi som grundades 1962 och har sitt huvudkontor i Göteborg. Företaget är ett av världens största inom färjetrafik, med över 35 000 avgångar per år på ett tjugotal rutter i norra Europa, både för passagerare och frakt. Stena Line har sina rötter i Sverige men är ett internationellt bolag med över 8 750 anställda från närmare 45 länder, organiserat efter sina rutter i sju affärsregioner. Bolagets uppdrag är att vara en pålitlig länk mellan människor, platser och samhällen, och allt arbete bygger på kärnvärdena passion, hållbarhet och omtanke. Säkerhet, pålitlighet och minskad miljöpåverkan är viktiga för Stena Line, och kunderna kan boka och hantera sina resor digitalt, till exempel i appen Mina Resor.

Personal ombord och i hamn hanterar problem som rör service, till exempel trasiga hytter, köer eller klagomål från passagerare. Oftast hinner man inte lösa alla problem under ett skift, vilket leder till att de skjuts upp eller glöms bort. Företaget behöver därför ett loggningssystem där de anställda själva kan logga problem och där man alltid har koll på vilka problem som är öppna och hur allvarliga de är.

### Källor
- Instruktioner från Learnpoint: https://nbi-handelsakademin.learnpoint.se/GroupForms/Group_LearningContent_Item.aspx?Id=5945&ItemId=26129
- Stena Line, om företaget: https://stenaline.com/about-us/our-company/
- Kundens svar på mina frågor (Robin, 7 dec), se [02-kundfragor](02-kundfragor.md)
- Kundens svar på andras frågor i kundtråden, se T1–T15 i [02-kundfragor](02-kundfragor.md)

## Intressenter
| Intressent | Intresse / vad de vill | Påverkan |
|---|---|---|
| Skiftledare ombord och i terminalen | Se alla öppna problem på sitt fartyg eller i sin terminal och stänga dem. Skiftledaren ombord skriver också överlämning och passagerarmeddelanden | Hög – huvudanvändare med mest ansvar i systemet |
| Besättning ombord | Snabbt kunna logga ett problem och se listan över öppna problem på sitt fartyg | Hög – loggar de flesta problemen |
| Hamnpersonal | Logga problem i sin terminal (skyltar, incheckning, väntehall) och bara se den terminalens problem | Medel – användare med andra problem och annan behörighet än ombord |
| Ruttansvarig | Överblick över alla problem på rutten, utan att ändra något | Medel – läser allt, beslutar om förbättringar |
| Passagerare | Att problem de påpekar blir lösta och att de får information om avgången | Indirekt – loggar inget själva men ser meddelanden på avgångens publika sida |
| Tekniker | Veta vilka problem som behöver åtgärdas av dem | Låg – åtgärdar ibland problem men använder inte systemet i första versionen |
| Robin (kunden) / Stena Line | Att färre problem glöms bort och att servicen blir bättre | Hög – beställer och godkänner lösningen |

## Personas
En persona per användarroll som loggar in i systemet.

### Persona 1: Maria Lindqvist – Skiftledare ombord
- **Bakgrund:** 44 år, har jobbat på Stena Line i 14 år och är skiftledare på ett fartyg på rutten Göteborg–Frederikshavn.
- **Arbetssituation:** Rör sig hela tiden mellan receptionen, restaurangen och hyttavdelningarna. Får problem rapporterade muntligt och via radio. Har mobilen i fickan men sällan tid att sitta vid en dator.
- **Mål:** Se alla öppna problem på fartyget med de allvarligaste (Hög) först, stänga det som är löst och skriva en överlämning så att nästa skift vet vad som återstår. Kunna informera passagerarna om något påverkar avgången.
- **Frustrationer:** Problem som rapporteras muntligt glöms bort vid skiftbytet. Hon märker inte när ett allvarligt problem har legat olöst sedan förra skiftet.

### Persona 2: Oskar Nilsson – Besättning ombord
- **Bakgrund:** 27 år, servicevärd sedan två år, arbetar i hyttavdelningen och receptionen.
- **Arbetssituation:** Möter passagerarna direkt och är ofta den som först får höra klagomålen, till exempel att duschen i hytt 7214 inte fungerar. Har mycket att göra under på- och avstigning.
- **Mål:** Logga ett problem på under en minut med kategori, plats (däck och hyttnummer eller område), beskrivning och svårighetsgrad, och sedan gå vidare med sitt arbete.
- **Frustrationer:** Han skriver ner klagomål på lappar som försvinner. Han vet inte om ett problem redan är rapporterat, och passagerare frågar varför ingenting har hänt.

### Persona 3: Lena Johansson – Hamnpersonal
- **Bakgrund:** 35 år, arbetar i terminalen i Göteborg med incheckning och ombordstigning.
- **Arbetssituation:** Arbetar på land med flera avgångar per dag. Hennes problem handlar om skyltar, incheckningen och väntehallen, inte om hytter.
- **Mål:** Logga problem i terminalen med kategori, plats, beskrivning och svårighetsgrad, och se en lista med bara sin terminals problem, utan att behöva sålla bland fartygens problem.
- **Frustrationer:** Problem i terminalen faller mellan stolarna eftersom ingen samlad lista finns. Hon får sällan veta om något hon rapporterat har åtgärdats.

### Persona 4: Johan Berg – Ruttansvarig
- **Bakgrund:** 51 år, ansvarar för rutten Göteborg–Frederikshavn med både fartyg och terminaler.
- **Arbetssituation:** Sitter mest på kontoret och följer verksamheten på avstånd. Behöver underlag för att prioritera förbättringar.
- **Mål:** Kunna läsa alla problem på rutten, både ombord och i terminalerna, och se de fem vanligaste återkommande problemen per fartyg de senaste 30 dagarna.
- **Frustrationer:** Han får bara höra om problem i efterhand och har ingen samlad bild. Han vill inte ändra i det personalen loggat, bara se det.

### Persona 5: Karin Ek – Skiftledare i terminalen
- **Bakgrund:** 39 år, skiftledare i Terminal Göteborg sedan fyra år.
- **Arbetssituation:** Ansvarar för incheckning, väntehall och skyltning under sitt skift och har hamnpersonalen under sig. Rör sig mellan disken och väntehallen.
- **Mål:** Se alla öppna problem i terminalen med Hög först, stänga det som är åtgärdat och skriva vad som gjordes (T7).
- **Frustrationer:** Problem i terminalen hamnar mellan stolarna eftersom ingen har haft ansvar för att stänga dem.
- **Varför en egen persona:** Skiftledare är samma roll ombord och i terminalen, men Karin hör till en terminal och har inte överlämning eller passagerarmeddelanden.

## Problemet i en mening
Personal ombord och i hamn saknar ett gemensamt sätt att logga och följa upp serviceproblem per avgång, vilket gör att problem glöms bort vid skiftbyten och att passagerarna får sämre service.

## Scope

### Med
- Logga ett problem med kategori (Hytt, Restaurang/butik, Städ, Skyltning/hitta, Teknik/wifi, Övrigt), plats i fritext (däck, hyttnummer eller område), beskrivning och svårighetsgrad (Låg, Medel, Hög)
- Problem ombord kopplas till fartyget och en avgång, problem i terminalen kopplas till terminalen och inte till någon avgång
- Ingen kategori för säkerhet. Formuläret hänvisar säkerhetsärenden till säkerhetsrapporteringen
- Passagerarnas klagomål loggas som vilka problem som helst
- Lista över öppna problem, sorterad med Hög först
- Problem försvinner inte förrän de stängs. Olösta problem ombord följer med fartyget till nästa avgång
- Skiftledaren ombord eller i terminalen stänger problem med status Åtgärdad eller Kan inte åtgärdas ombord och skriver kort vad som gjordes
- Skiftledaren ombord skriver överlämning till nästa skift
- Den som loggat ett problem kan rätta det under samma skift, skiftledaren kan alltid rätta. Problem tas aldrig bort
- Markering i appen när ett problem med Hög har varit öppet längre än ett skift (ett skift är en avgång)
- Problem med samma kategori och plats inom 30 dagar markeras som återkommande, och ruttansvarig ser de fem vanligaste per fartyg
- Stängda problem arkiveras och går att söka i minst ett år bakåt
- Skiftledaren skriver passagerarmeddelanden som visas på avgångens publika sida för alla som reser, max 200 tecken
- Inloggning med roller och behörighet: besättning och skiftledare ombord ser sitt fartyg, hamnpersonal och skiftledare i terminalen ser sin terminal, ruttansvarig ser allt men kan bara läsa

### Bra att ha (om tid finns)
- Tilldela ett problem till en viss person

### Inte med
- Säkerhetsarbete
- Städscheman
- Beställningar av reservdelar
- E-postaviseringar (markeringen i appen räcker)
- Utvalda meddelanden till enskilda passagerare
- Bokning och biljetter (finns redan i Mina Resor)
