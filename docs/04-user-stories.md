# 04 – User stories

## Prioritering (MoSCoW)
- **Must** – måste finnas för att lösningen ska lösa kundens problem
- **Should** – viktigt, byggs om det inte hotar Must
- **Could** – bra att ha, byggs om tid finns
- **Won't** – medvetet bortvalt i den här versionen

Prioriteringen följer kundens svar (se T14 i [02-kundfragor](02-kundfragor.md)): att logga och lämna över problem mellan skift är viktigast och är Must. Mönster (återkommande problem) kommer i andra hand och är Should. Passagerarmeddelanden kommer sist och är Could.

## Begrepp
- **Skift:** ett skift är en avgång (se T6 i 02). "Öppet mer än ett skift" betyder att problemet har följt med till minst en avgång till.
- **Skiftledare:** samma roll ombord och på terminalen. Skiftledaren ombord hör till ett fartyg, skiftledaren på terminalen hör till en terminal (se T7 i 02).
- **Problem ombord** hör till fartyget och en avgång. **Problem i terminalen** hör till terminalen och inte till någon avgång (se T7 i 02).
- **Status:** Öppen, Åtgärdad eller Kan inte åtgärdas ombord (se T5 i 02).
- **Kategorier:** Hytt, Restaurang/butik, Städ, Skyltning/hitta, Teknik/wifi, Övrigt. Det finns ingen kategori för säkerhet (se T1 och T2 i 02).

## Vyer som stories hänvisar till
| Id | Vy |
|---|---|
| V-1 | Inloggning |
| V-2 | Lista över öppna problem |
| V-3 | Nytt problem (formulär) |
| V-4 | Problemdetalj |
| V-5 | Överlämning |
| V-6 | Passagerarmeddelanden (skiftledare) |
| V-7 | Avgångens publika sida |
| V-8 | Återkommande problem (ruttansvarig) |
| V-9 | Arkiv och sökning |

> V-8 och V-9 samt UC-7, UC-8 och UC-9 är nya och har lagts till i 05-design och 03-use-cases.

---

## Epic 1: Inloggning och behörighet

### US-1.1: Logga in
**Som** anställd **vill jag** logga in med mitt konto **så att** jag bara ser och gör det min roll får.
- **Prioritet:** Must
- **Use case:** UC-0
- **Vy:** V-1
- **Acceptanskriterier:**
  - Givet att jag har ett konto, När jag loggar in med rätt e-post och lösenord, Så kommer jag till listan över öppna problem för mitt fartyg eller min terminal.
  - Givet att jag skriver fel lösenord, När jag försöker logga in, Så visas "Fel e-post eller lösenord" utan att det framgår vilket av dem som var fel.

### US-1.2: Se bara mitt fartyg eller min terminal
**Som** besättning eller hamnpersonal **vill jag** bara se problem för mitt fartyg eller min terminal **så att** listan bara visar det som rör mig.
- **Prioritet:** Must
- **Use case:** UC-2
- **Vy:** V-2
- **Acceptanskriterier:**
  - Givet att jag är besättning på fartyg A, När jag öppnar listan, Så ser jag bara problem som hör till fartyg A.
  - Givet att jag är hamnpersonal i terminal Göteborg, När jag öppnar listan, Så ser jag bara problem som hör till terminal Göteborg.

### US-1.3: Läsa alla problem på rutten
**Som** ruttansvarig **vill jag** se alla problem på min rutt, både ombord och i terminalerna, **så att** jag får en samlad bild av vad som återkommer.
- **Prioritet:** Should
- **Use case:** UC-2
- **Vy:** V-2, V-4
- **Acceptanskriterier:**
  - Givet att jag är ruttansvarig, När jag öppnar listan, Så ser jag problem från alla fartyg och terminaler på rutten Göteborg–Frederikshavn.
  - Givet att jag är ruttansvarig, När jag öppnar ett problem, Så finns inga knappar för att ändra eller stänga det.

### US-1.4: Logga ut
**Som** anställd **vill jag** kunna logga ut **så att** ingen annan kan använda mitt konto.
- **Prioritet:** Should
- **Use case:** UC-0
- **Vy:** V-2
- **Acceptanskriterier:**
  - Givet att jag är inloggad, När jag väljer "Logga ut", Så kommer jag till inloggningssidan och kan inte gå tillbaka till listan utan att logga in igen.

---

## Epic 2: Logga problem

### US-2.1: Logga ett problem
**Som** besättning eller hamnpersonal **vill jag** logga ett problem med kategori, plats, svårighetsgrad och beskrivning **så att** det inte glöms bort.
- **Prioritet:** Must
- **Use case:** UC-1
- **Vy:** V-3
- **Acceptanskriterier:**
  - Givet att jag är inloggad, När jag väljer kategori, fyller i plats, svårighetsgrad och beskrivning och sparar, Så sparas problemet med status Öppen, tid och mitt namn och syns i listan.
  - Givet att kategori, plats, svårighetsgrad eller beskrivning saknas, När jag sparar, Så sparas inget och det tomma fältet markeras.
  - Givet att jag väljer kategori, När listan med kategorier visas, Så finns Hytt, Restaurang/butik, Städ, Skyltning/hitta, Teknik/wifi och Övrigt, men ingen kategori för säkerhet.
  - Givet att jag väljer kategori, När listan med kategorier visas, Så visas en tydlig hänvisning till säkerhetsrapporteringen för säkerhetsärenden.
  - Givet att sparandet misslyckas, När felmeddelandet visas, Så finns det jag skrev kvar i formuläret.

### US-2.2: Ange plats i fritext
**Som** besättning **vill jag** skriva platsen i fritext, till exempel "Däck 7, hytt 7312" eller "Bildäck", **så att** jag snabbt kan beskriva var problemet finns.
- **Prioritet:** Must
- **Use case:** UC-1
- **Vy:** V-3
- **Acceptanskriterier:**
  - Givet att jag loggar ett problem, När jag skriver en plats i fritext, Så sparas platsen precis som jag skrev den och visas i listan.

### US-2.3: Logga ett passagerarklagomål
**Som** besättning **vill jag** logga ett klagomål från en passagerare som ett vanligt problem **så att** det inte bara hamnar på en lapp och glöms bort.
- **Prioritet:** Must
- **Use case:** UC-1 (alternativt flöde 6a)
- **Vy:** V-3
- **Acceptanskriterier:**
  - Givet att en passagerare påpekar ett problem, När jag loggar det, Så hanteras det i samma lista och med samma kategorier och svårighetsgrader som andra problem.
  - Givet att jag loggar ett passagerarklagomål, När jag sparar, Så sparas inga personuppgifter om passageraren.

### US-2.4: Problemet kopplas till rätt avgång eller terminal
**Som** besättning eller hamnpersonal **vill jag** att problemet automatiskt kopplas till rätt avgång eller terminal **så att** det hamnar på rätt ställe.
- **Prioritet:** Should
- **Use case:** UC-1 (alternativt flöde 2a)
- **Vy:** V-3
- **Acceptanskriterier:**
  - Givet att jag är besättning, När jag öppnar formuläret, Så är den aktuella avgången för mitt fartyg förvald, och jag kan bara välja avgångar för mitt fartyg.
  - Givet att jag är hamnpersonal, När jag loggar ett problem, Så kopplas det till min terminal och inte till någon avgång.

---

## Epic 3: Följa upp problem

### US-3.1: Se öppna problem med Hög först
**Som** skiftledare **vill jag** se alla öppna problem på mitt fartyg eller min terminal sorterade med Hög först **så att** jag tar hand om det allvarligaste först.
- **Prioritet:** Must
- **Use case:** UC-2
- **Vy:** V-2
- **Acceptanskriterier:**
  - Givet att det finns öppna problem med olika svårighetsgrad, När jag öppnar listan, Så visas Hög först, sedan Medel och sist Låg, och inom varje nivå det äldsta först.
  - Givet att det inte finns några öppna problem, När jag öppnar listan, Så visas "Inga öppna problem".

### US-3.2: Se detaljer om ett problem
**Som** anställd **vill jag** öppna ett problem och se alla detaljer **så att** jag förstår vad som behöver göras.
- **Prioritet:** Must
- **Use case:** UC-2
- **Vy:** V-4
- **Acceptanskriterier:**
  - Givet att jag väljer ett problem i listan, När detaljvyn öppnas, Så ser jag kategori, plats, beskrivning, svårighetsgrad, avgång eller terminal, status, vem som loggade det och när.
  - Givet att problemet är stängt, När detaljvyn öppnas, Så ser jag också vad som gjordes, vem som stängde det och när.

### US-3.3: Stänga ett problem
**Som** skiftledare **vill jag** stänga ett problem som Åtgärdad eller Kan inte åtgärdas ombord **så att** listan bara visar det som återstår och det syns vad som hände.
- **Prioritet:** Must
- **Use case:** UC-3
- **Vy:** V-4
- **Acceptanskriterier:**
  - Givet att jag är skiftledare och problemet är öppet på mitt fartyg eller i min terminal, När jag väljer Åtgärdad eller Kan inte åtgärdas ombord, skriver vad som gjordes och bekräftar, Så får problemet den statusen med tid och mitt namn och försvinner ur listan över öppna problem.
  - Givet att jag inte har skrivit vad som gjordes, När jag försöker stänga problemet, Så stängs det inte och "Skriv kort vad som gjordes" visas.
  - Givet att problemet redan har stängts av någon annan, När jag försöker stänga det, Så visas "Problemet är redan stängt".

### US-3.4: Se problem som legat för länge
**Som** skiftledare **vill jag** se en markering på problem med Hög som har varit öppna mer än ett skift **så att** inget allvarligt blir liggande.
- **Prioritet:** Should
- **Use case:** UC-2 (alternativt flöde 3a)
- **Vy:** V-2
- **Acceptanskriterier:**
  - Givet att ett problem med Hög har följt med till minst en avgång till utan att stängas, När jag öppnar listan, Så har det en tydlig markering.
  - Givet att ett problem har Medel eller Låg, När det har följt med till en ny avgång, Så visas ingen markering.
  - Givet att ett problem blir markerat, När det händer, Så skickas ingen e-post.

### US-3.5: Filtrera på fartyg eller terminal
**Som** ruttansvarig **vill jag** filtrera listan på ett visst fartyg eller en viss terminal **så att** jag kan jämföra dem.
- **Prioritet:** Could
- **Use case:** UC-2 (alternativt flöde 2a)
- **Vy:** V-2
- **Acceptanskriterier:**
  - Givet att jag är ruttansvarig, När jag väljer fartyg A i filtret, Så visas bara problem för fartyg A.

### US-3.6: Tilldela ett problem till en person
**Som** skiftledare **vill jag** tilldela ett problem till en viss person **så att** det är tydligt vem som ska åtgärda det.
- **Prioritet:** Could
- **Use case:** –
- **Vy:** V-4
- **Acceptanskriterier:**
  - Givet att jag är skiftledare, När jag väljer en person i besättningen för ett problem, Så visas personens namn på problemet i listan.

### US-3.7: Olösta problem följer med fartyget
**Som** skiftledare **vill jag** att olösta problem följer med fartyget till nästa avgång **så att** inget försvinner vid skiftbytet.
- **Prioritet:** Must
- **Use case:** UC-2, UC-4
- **Vy:** V-2
- **Acceptanskriterier:**
  - Givet att ett problem på fartyget fortfarande är öppet när avgången avslutas, När nästa avgång börjar, Så finns problemet kvar i fartygets lista över öppna problem.
  - Givet att nästa skift börjar, När skiftledaren öppnar listan, Så visas de öppna problemen överst, med Hög först.
  - Givet att ett problem hör till en terminal, När en avgång avslutas, Så ligger problemet kvar i terminalens lista tills det stängs.

### US-3.8: Rätta eller ändra ett problem
**Som** den som loggade ett problem, eller som skiftledare, **vill jag** kunna rätta ett problem **så att** uppgifterna stämmer.
- **Prioritet:** Should
- **Use case:** UC-7
- **Vy:** V-4
- **Acceptanskriterier:**
  - Givet att jag skapade problemet och avgången inte är avslutad och överlämnad, När jag ändrar och sparar, Så sparas ändringen.
  - Givet att jag skapade problemet men avgången är avslutad och överlämnad, När jag försöker ändra det, Så går det inte och "Problemet kan bara rättas under samma skift" visas.
  - Givet att jag är hamnpersonal och skapade problemet i terminalen, När jag ändrar det medan det är öppet, Så sparas ändringen. När problemet är stängt går det inte att ändra.
  - Givet att jag är skiftledare för fartyget eller terminalen, När jag ändrar ett problem och sparar, Så sparas ändringen.
  - Givet att jag vill bli av med ett problem, När jag tittar efter ett sätt att ta bort det, Så finns inget sådant val. Problem tas aldrig bort, de arkiveras när de stängs.

### US-3.9: Söka i arkivet
**Som** anställd **vill jag** söka fram stängda problem **så att** jag kan se vad som hänt tidigare.
- **Prioritet:** Should
- **Use case:** UC-9
- **Vy:** V-9
- **Acceptanskriterier:**
  - Givet att ett problem har stängts, När jag söker i arkivet, Så finns det med, minst ett år bakåt.
  - Givet att jag söker, När resultatet visas, Så ser jag bara problem för mitt fartyg eller min terminal (ruttansvarig ser hela rutten).

---

## Epic 4: Överlämning

### US-4.1: Skriva överlämning
**Som** skiftledare ombord **vill jag** skriva en överlämning i slutet av skiftet **så att** nästa skiftledare vet vad som återstår.
- **Prioritet:** Must
- **Use case:** UC-4
- **Vy:** V-5
- **Acceptanskriterier:**
  - Givet att jag är skiftledare, När jag öppnar överlämningen, Så ser jag alla öppna problem på fartyget med Hög först och ett fält för en kommentar.
  - Givet att jag har skrivit en kommentar, När jag sparar, Så sparas överlämningen med tid och mitt namn.
  - Givet att kommentaren är tom, När jag sparar, Så sparas inget och "Skriv en kommentar till nästa skift" visas.

### US-4.2: Läsa överlämningen när skiftet börjar
**Som** skiftledare ombord som börjar ett nytt skift **vill jag** se den senaste överlämningen och de öppna problemen direkt **så att** jag vet var jag ska börja.
- **Prioritet:** Must
- **Use case:** UC-4 (steg 6)
- **Vy:** V-5, V-2
- **Acceptanskriterier:**
  - Givet att det finns en överlämning för mitt fartyg, När jag loggar in, Så visas den senaste överlämningen överst tillsammans med de öppna problemen med Hög först.

---

## Epic 5: Passagerarmeddelanden

### US-5.1: Publicera ett passagerarmeddelande
**Som** skiftledare ombord **vill jag** publicera ett meddelande på avgångens publika sida **så att** alla som reser får samma information.
- **Prioritet:** Could
- **Use case:** UC-5
- **Vy:** V-6
- **Acceptanskriterier:**
  - Givet att jag är skiftledare, När jag skriver ett meddelande och publicerar det, Så syns det på avgångens publika sida.
  - Givet att meddelandet är tomt eller längre än 200 tecken, När jag publicerar, Så publiceras det inte och jag får veta vad som är fel.

### US-5.2: Se meddelanden som passagerare
**Som** passagerare **vill jag** se meddelanden för min avgång utan att logga in **så att** jag vet om något påverkar resan.
- **Prioritet:** Could
- **Use case:** UC-6
- **Vy:** V-7
- **Acceptanskriterier:**
  - Givet att det finns publicerade meddelanden, När jag öppnar avgångens publika sida, Så ser jag dem med det senaste först.
  - Givet att det inte finns några meddelanden, När jag öppnar sidan, Så visas "Inga meddelanden för den här avgången".

### US-5.3: Ta bort ett passagerarmeddelande
**Som** skiftledare ombord **vill jag** ta bort ett meddelande som inte längre gäller **så att** passagerarna inte får fel information.
- **Prioritet:** Could
- **Use case:** UC-5 (alternativt flöde 4a)
- **Vy:** V-6
- **Acceptanskriterier:**
  - Givet att ett meddelande är publicerat, När jag tar bort det, Så syns det inte längre på den publika sidan.

---

## Epic 6: Medvetet bortvalt

### US-6.1: E-post när ett problem legat för länge
**Som** skiftledare **vill jag** få e-post när ett problem med Hög legat för länge.
- **Prioritet:** Won't – Robin sa att en markering i appen räcker (kundfråga 4).

### US-6.2: Meddelanden till utvalda passagerare
**Som** skiftledare **vill jag** skicka ett meddelande till vissa passagerare.
- **Prioritet:** Won't – alla på avgången ser samma meddelande, kunden väljer inte ut passagerare (kundfråga 9).

---

## Epic 7: Mönster

### US-7.1: Markera återkommande problem
**Som** ruttansvarig **vill jag** att problem som kommer tillbaka markeras som återkommande **så att** jag ser vad som inte blir lagat på riktigt.
- **Prioritet:** Should
- **Use case:** UC-8
- **Vy:** V-8, V-2
- **Acceptanskriterier:**
  - Givet att ett problem har samma kategori och samma plats som ett annat problem inom 30 dagar, När det loggas, Så markeras det som "återkommande".
  - Givet att platsen skrivs med andra stora eller små bokstäver eller med mellanslag i början eller slutet ("Hytt 7312" och "hytt 7312 "), När systemet jämför platserna, Så räknas de som samma plats.
  - Givet att platsen är stavad annorlunda ("Hyt 7312"), När systemet jämför platserna, Så räknas de inte som samma plats.
  - Givet att ett problem är markerat som återkommande, När jag är ruttansvarig och öppnar listan, Så syns markeringen.

### US-7.2: Se de fem vanligaste återkommande problemen
**Som** ruttansvarig **vill jag** se de fem vanligaste återkommande problemen per fartyg de senaste 30 dagarna **så att** jag kan beställa en riktig lagning.
- **Prioritet:** Should
- **Use case:** UC-8
- **Vy:** V-8
- **Acceptanskriterier:**
  - Givet att jag är ruttansvarig, När jag öppnar vyn för återkommande problem, Så ser jag de fem vanligaste återkommande problemen för varje fartyg de senaste 30 dagarna.
  - Givet att ett fartyg har färre än fem återkommande problem, När vyn visas, Så visas bara de som finns.
  - Givet att jag inte är ruttansvarig, När jag försöker öppna vyn, Så nekas jag.

---

## Sammanställning
| Prioritet | Stories |
|---|---|
| Must | US-1.1, US-1.2, US-2.1, US-2.2, US-2.3, US-3.1, US-3.2, US-3.3, US-3.7, US-4.1, US-4.2 |
| Should | US-1.3, US-1.4, US-2.4, US-3.4, US-3.8, US-3.9, US-7.1, US-7.2 |
| Could | US-3.5, US-3.6, US-5.1, US-5.2, US-5.3 |
| Won't | US-6.1, US-6.2 |

---

## Missbruksberättelser

### MB-1: Besättning försöker stänga ett problem
**Som** inloggad besättning **försöker jag** stänga ett problem genom att anropa API:et direkt, fast knappen inte visas för mig.
- **Ska nekas:** Givet att jag har rollen besättning, När jag skickar en begäran om att stänga ett problem, Så svarar servern 403 och problemet förblir öppet.

### MB-2: Läsa problem på ett annat fartyg
**Som** besättning på fartyg A **försöker jag** öppna ett problem som hör till fartyg B genom att ändra id:t i adressen.
- **Ska nekas:** Givet att problemet hör till fartyg B, När jag begär det, Så svarar servern 404 och inga uppgifter om problemet visas. Detsamma gäller hamnpersonal som försöker läsa problem från en annan terminal eller från ett fartyg, och skiftledare som försöker läsa eller stänga problem utanför sitt fartyg eller sin terminal.

### MB-3: Ruttansvarig försöker ändra
**Som** ruttansvarig **försöker jag** ändra, stänga eller logga ett problem, fast jag bara har läsrätt.
- **Ska nekas:** Givet att jag har rollen ruttansvarig, När jag skickar en begäran om att skapa, ändra eller stänga ett problem, Så svarar servern 403 och ingenting ändras.

### MB-4: Se interna problem via den publika sidan
**Som** utomstående utan inloggning **försöker jag** se interna problem, personalens namn eller överlämningar genom att ändra adressen till den publika sidan eller anropa API:et direkt.
- **Ska nekas:** Givet att jag inte är inloggad, När jag begär något annat än en avgångs publicerade meddelanden, Så svarar servern 401 och inga interna uppgifter skickas.

### MB-5: Fel roll publicerar passagerarmeddelande
**Som** besättning eller hamnpersonal **försöker jag** publicera ett meddelande på avgångens publika sida.
- **Ska nekas:** Givet att jag inte är skiftledare, När jag skickar en begäran om att publicera ett meddelande, Så svarar servern 403 och inget publiceras.

### MB-6: Skadlig kod i ett meddelande
**Som** inloggad skiftledare med dåliga avsikter **försöker jag** publicera ett meddelande som innehåller `<script>`-kod för att köra kod hos passagerarna.
- **Ska nekas:** Givet att meddelandet innehåller HTML eller skript, När det visas på den publika sidan, Så visas det som vanlig text och ingen kod körs.

### MB-7: Ändra ett problem efter skiftet eller någon annans problem
**Som** besättning **försöker jag** ändra ett problem som någon annan har loggat, eller mitt eget problem efter att avgången är avslutad och överlämnad, genom att anropa API:et direkt.
- **Ska nekas:** Givet att jag inte är skiftledare och antingen inte skapade problemet eller avgången redan är avslutad och överlämnad, När jag skickar en begäran om att ändra problemet, Så svarar servern 403 och ingenting ändras.

### MB-8: Ta bort ett problem
**Som** inloggad anställd **försöker jag** ta bort ett problem genom att anropa API:et direkt.
- **Ska nekas:** Givet att problem aldrig får tas bort, När jag skickar en begäran om att ta bort ett problem, Så svarar servern 403 och problemet finns kvar.
