# 04 – User stories

## Prioritering (MoSCoW)
- **Must** – måste finnas för att lösningen ska lösa kundens problem
- **Should** – viktigt, byggs om det inte hotar Must
- **Could** – bra att ha, byggs om tid finns
- **Won't** – medvetet bortvalt i den här versionen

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

> Antagande: ett skift är 12 timmar. Det används i US-3.4 och behöver bekräftas med Robin.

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
  - Givet att jag är ruttansvarig, När jag öppnar listan, Så ser jag problem från alla fartyg och terminaler på rutten.
  - Givet att jag är ruttansvarig, När jag öppnar ett problem, Så finns inga knappar för att ändra eller stänga det.

### US-1.4: Logga ut
**Som** anställd **vill jag** kunna logga ut **så att** ingen annan kan använda mitt konto på en delad enhet.
- **Prioritet:** Should
- **Use case:** UC-0
- **Vy:** V-2
- **Acceptanskriterier:**
  - Givet att jag är inloggad, När jag väljer "Logga ut", Så kommer jag till inloggningssidan och kan inte gå tillbaka till listan utan att logga in igen.

---

## Epic 2: Logga problem

### US-2.1: Logga ett problem
**Som** besättning eller hamnpersonal **vill jag** logga ett problem med plats, beskrivning och svårighetsgrad **så att** det inte glöms bort.
- **Prioritet:** Must
- **Use case:** UC-1
- **Vy:** V-3
- **Acceptanskriterier:**
  - Givet att jag är inloggad, När jag fyller i plats, beskrivning och svårighetsgrad och sparar, Så sparas problemet med status Öppen, tid och mitt namn och syns i listan.
  - Givet att plats, beskrivning eller svårighetsgrad saknas, När jag sparar, Så sparas inget och det tomma fältet markeras.
  - Givet att sparandet misslyckas, När felmeddelandet visas, Så finns det jag skrev kvar i formuläret.

### US-2.2: Ange plats i fritext
**Som** besättning **vill jag** skriva platsen i fritext, till exempel "Däck 7, hytt 7214" eller "Bildäck", **så att** jag snabbt kan beskriva var problemet finns.
- **Prioritet:** Must
- **Use case:** UC-1
- **Vy:** V-3
- **Acceptanskriterier:**
  - Givet att jag loggar ett problem, När jag skriver en plats i fritext, Så sparas platsen precis som jag skrev den och visas i listan.

### US-2.3: Logga ett passagerarklagomål
**Som** besättning **vill jag** logga ett klagomål från en passagerare som ett vanligt problem **så att** det inte bara hamnar på en lapp och glöms bort.
- **Prioritet:** Must
- **Use case:** UC-1 (alternativt flöde 3a)
- **Vy:** V-3
- **Acceptanskriterier:**
  - Givet att en passagerare påpekar ett problem, När jag loggar det, Så hanteras det i samma lista och med samma svårighetsgrader som andra problem.
  - Givet att jag loggar ett passagerarklagomål, När jag sparar, Så sparas inga personuppgifter om passageraren.

### US-2.4: Välja avgång
**Som** besättning eller hamnpersonal **vill jag** att den aktuella avgången redan är vald, men kunna byta, **så att** problemet kopplas till rätt avgång.
- **Prioritet:** Should
- **Use case:** UC-1 (alternativt flöde 2a)
- **Vy:** V-3
- **Acceptanskriterier:**
  - Givet att jag öppnar formuläret, När det visas, Så är den aktuella avgången för mitt fartyg eller min terminal förvald.
  - Givet att jag byter avgång, När listan med avgångar visas, Så finns bara avgångar för mitt fartyg eller min terminal.

---

## Epic 3: Följa upp problem

### US-3.1: Se öppna problem med Hög först
**Som** skiftledare **vill jag** se alla öppna problem på mitt fartyg sorterade med Hög först **så att** jag tar hand om det allvarligaste först.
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
  - Givet att jag väljer ett problem i listan, När detaljvyn öppnas, Så ser jag plats, beskrivning, svårighetsgrad, avgång, status, vem som loggade det och när.

### US-3.3: Stänga ett problem
**Som** skiftledare **vill jag** stänga ett problem som är löst **så att** listan bara visar det som återstår.
- **Prioritet:** Must
- **Use case:** UC-3
- **Vy:** V-4
- **Acceptanskriterier:**
  - Givet att jag är skiftledare och problemet är öppet på mitt fartyg, När jag väljer "Stäng" och bekräftar, Så får problemet status Stängd med tid och mitt namn, och försvinner ur listan över öppna problem.
  - Givet att problemet redan har stängts av någon annan, När jag försöker stänga det, Så visas "Problemet är redan stängt".
  - Givet att ett problem inte har stängts, När ett nytt skift börjar, Så syns det fortfarande som öppet.

### US-3.4: Se problem som legat för länge
**Som** skiftledare **vill jag** se en markering på problem med Hög som har varit öppna längre än ett skift **så att** inget allvarligt blir liggande.
- **Prioritet:** Should
- **Use case:** UC-2 (alternativt flöde 3a)
- **Vy:** V-2
- **Acceptanskriterier:**
  - Givet att ett problem med Hög har varit öppet i mer än 12 timmar, När jag öppnar listan, Så har det en tydlig markering.
  - Givet att ett problem har Medel eller Låg, När det har varit öppet i mer än 12 timmar, Så visas ingen markering.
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

---

## Epic 4: Överlämning

### US-4.1: Skriva överlämning
**Som** skiftledare **vill jag** skriva en överlämning i slutet av skiftet **så att** nästa skiftledare vet vad som återstår.
- **Prioritet:** Must
- **Use case:** UC-4
- **Vy:** V-5
- **Acceptanskriterier:**
  - Givet att jag är skiftledare, När jag öppnar överlämningen, Så ser jag alla öppna problem på fartyget med Hög först och ett fält för en kommentar.
  - Givet att jag har skrivit en kommentar, När jag sparar, Så sparas överlämningen med tid och mitt namn.
  - Givet att kommentaren är tom, När jag sparar, Så sparas inget och "Skriv en kommentar till nästa skift" visas.

### US-4.2: Läsa överlämningen när skiftet börjar
**Som** skiftledare som börjar ett nytt skift **vill jag** se den senaste överlämningen och de öppna problemen direkt **så att** jag vet var jag ska börja.
- **Prioritet:** Must
- **Use case:** UC-4 (steg 6)
- **Vy:** V-5, V-2
- **Acceptanskriterier:**
  - Givet att det finns en överlämning för mitt fartyg, När jag loggar in, Så visas den senaste överlämningen överst tillsammans med de öppna problemen med Hög först.

---

## Epic 5: Passagerarmeddelanden

### US-5.1: Publicera ett passagerarmeddelande
**Som** skiftledare **vill jag** publicera ett meddelande på avgångens publika sida **så att** alla som reser får samma information.
- **Prioritet:** Should
- **Use case:** UC-5
- **Vy:** V-6
- **Acceptanskriterier:**
  - Givet att jag är skiftledare, När jag skriver ett meddelande och publicerar det, Så syns det på avgångens publika sida.
  - Givet att meddelandet är tomt eller längre än 500 tecken, När jag publicerar, Så publiceras det inte och jag får veta vad som är fel.

### US-5.2: Se meddelanden som passagerare
**Som** passagerare **vill jag** se meddelanden för min avgång utan att logga in **så att** jag vet om något påverkar resan.
- **Prioritet:** Should
- **Use case:** UC-6
- **Vy:** V-7
- **Acceptanskriterier:**
  - Givet att det finns publicerade meddelanden, När jag öppnar avgångens publika sida, Så ser jag dem med det senaste först.
  - Givet att det inte finns några meddelanden, När jag öppnar sidan, Så visas "Inga meddelanden för den här avgången".

### US-5.3: Ta bort ett passagerarmeddelande
**Som** skiftledare **vill jag** ta bort ett meddelande som inte längre gäller **så att** passagerarna inte får fel information.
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

## Sammanställning
| Prioritet | Stories |
|---|---|
| Must | US-1.1, US-1.2, US-2.1, US-2.2, US-2.3, US-3.1, US-3.2, US-3.3, US-4.1, US-4.2 |
| Should | US-1.3, US-1.4, US-2.4, US-3.4, US-5.1, US-5.2 |
| Could | US-3.5, US-3.6, US-5.3 |
| Won't | US-6.1, US-6.2 |

---

## Missbruksberättelser

### MB-1: Besättning försöker stänga ett problem
**Som** inloggad besättning **försöker jag** stänga ett problem genom att anropa API:et direkt, fast knappen inte visas för mig.
- **Ska nekas:** Givet att jag har rollen besättning, När jag skickar en begäran om att stänga ett problem, Så svarar servern 403 och problemet förblir öppet.

### MB-2: Läsa problem på ett annat fartyg
**Som** besättning på fartyg A **försöker jag** öppna ett problem som hör till fartyg B genom att ändra id:t i adressen.
- **Ska nekas:** Givet att problemet hör till fartyg B, När jag begär det, Så svarar servern 404 och inga uppgifter om problemet visas. Detsamma gäller hamnpersonal som försöker läsa problem från en annan terminal eller från ett fartyg.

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
