using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Servicelogg.Api.Domain;

namespace Servicelogg.Api.Data;

// Fyller en tom databas med påhittad testdata (Task #59).
// Körs när API:t startar, men bara om det inte finns någon rutt än.
public static class Seed
{
    // Påhittat testlösenord. Står också i README, som uppgiften kräver.
    public const string TestLosenord = "Servicelogg-test-2026";

    public const string Besattning = "Besattning";
    public const string Hamnpersonal = "Hamnpersonal";
    public const string Skiftledare = "Skiftledare";
    public const string Ruttansvarig = "Ruttansvarig";

    public static async Task RunAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

        // Bara för demon: om Seed:Reset är true töms databasen och fylls med testdata på nytt.
        // Sätts tillfälligt som miljövariabel (Seed__Reset=true) i Render och tas bort direkt efteråt.
        var config = scope.ServiceProvider.GetRequiredService<IConfiguration>();
        if (config.GetValue<bool>("Seed:Reset"))
            await db.Database.ExecuteSqlRawAsync("DROP SCHEMA public CASCADE; CREATE SCHEMA public;");

        await db.Database.MigrateAsync();

        if (await db.Rutter.AnyAsync())
        {
            await SakerstallAvgangarAsync(db);
            return;
        }

        // Rutt, fartyg och terminaler
        var rutt = new Rutt { Namn = "Göteborg–Frederikshavn" };
        db.Rutter.Add(rutt);
        await db.SaveChangesAsync();

        var nordvind = new Fartyg { Namn = "M/S Nordvind", RuttId = rutt.Id };
        var havsorn = new Fartyg { Namn = "M/S Havsörn", RuttId = rutt.Id };
        var kattegatt = new Fartyg { Namn = "M/S Kattegatt", RuttId = rutt.Id };
        var goteborg = new Terminal { Namn = "Terminal Göteborg", RuttId = rutt.Id };
        var frederikshavn = new Terminal { Namn = "Terminal Frederikshavn", RuttId = rutt.Id };
        db.Fartygen.AddRange(nordvind, havsorn, kattegatt);
        db.Terminaler.AddRange(goteborg, frederikshavn);
        await db.SaveChangesAsync();

        // Avgångar räknas från dagens datum så att de inte blir gamla.
        // Gårdagens avgång är avslutad, dagens pågår.
        var idag = DateTime.UtcNow.Date;
        var avgangar = new List<Avgang>();
        foreach (var fartyg in new[] { nordvind, havsorn, kattegatt })
        {
            avgangar.Add(new Avgang { RuttId = rutt.Id, FartygId = fartyg.Id, Avgangstid = idag.AddDays(-1).AddHours(17), Avslutad = idag.AddDays(-1).AddHours(21) });
            avgangar.Add(new Avgang { RuttId = rutt.Id, FartygId = fartyg.Id, Avgangstid = idag.AddHours(7) });
            avgangar.Add(new Avgang { RuttId = rutt.Id, FartygId = fartyg.Id, Avgangstid = idag.AddDays(1).AddHours(7) });
        }
        db.Avgangar.AddRange(avgangar);
        await db.SaveChangesAsync();

        // Roller
        foreach (var roll in new[] { Besattning, Hamnpersonal, Skiftledare, Ruttansvarig })
        {
            await roleManager.CreateAsync(new IdentityRole(roll));
        }

        // Testanvändare, en per roll plus skiftledaren på terminalen
        var oskar = await SkapaAnvandare(userManager, "oskar@servicelogg.test", "Oskar Nilsson", Besattning, fartygId: nordvind.Id);
        var lena = await SkapaAnvandare(userManager, "lena@servicelogg.test", "Lena Johansson", Hamnpersonal, terminalId: goteborg.Id);
        var maria = await SkapaAnvandare(userManager, "maria@servicelogg.test", "Maria Lindqvist", Skiftledare, fartygId: nordvind.Id);
        await SkapaAnvandare(userManager, "karin@servicelogg.test", "Karin Ek", Skiftledare, terminalId: goteborg.Id);
        await SkapaAnvandare(userManager, "johan@servicelogg.test", "Johan Berg", Ruttansvarig, ruttId: rutt.Id);

        // Några problem att visa
        var nordvindIgar = avgangar.First(a => a.FartygId == nordvind.Id && a.Avslutad != null);
        var nordvindIdag = avgangar.First(a => a.FartygId == nordvind.Id && a.Avslutad == null);
        var havsornIdag = avgangar.First(a => a.FartygId == havsorn.Id && a.Avslutad == null);

        db.Problemen.AddRange(
            new Problem { FartygId = nordvind.Id, AvgangId = nordvindIgar.Id, Kategori = Kategori.Hytt, Plats = "Hytt 7312", Beskrivning = "Duschen fungerar inte. Passagerare har klagat två gånger.", Svarighetsgrad = Svarighetsgrad.Hog, Skapad = idag.AddDays(-1).AddHours(18), SkapadAvId = oskar.Id },
            new Problem { FartygId = nordvind.Id, AvgangId = nordvindIdag.Id, Kategori = Kategori.RestaurangButik, Plats = "Restaurang", Beskrivning = "Kortläsaren vid kassa 2 är trasig.", Svarighetsgrad = Svarighetsgrad.Medel, Skapad = idag.AddHours(7).AddMinutes(30), SkapadAvId = oskar.Id },
            new Problem { FartygId = nordvind.Id, AvgangId = nordvindIdag.Id, Kategori = Kategori.TeknikWifi, Plats = "Däck 9", Beskrivning = "Wifi fungerar inte i loungen.", Svarighetsgrad = Svarighetsgrad.Medel, Skapad = idag.AddHours(8), SkapadAvId = maria.Id },
            new Problem { FartygId = havsorn.Id, AvgangId = havsornIdag.Id, Kategori = Kategori.Stad, Plats = "Däck 5", Beskrivning = "Spill i trappan till däck 6.", Svarighetsgrad = Svarighetsgrad.Lag, Skapad = idag.AddHours(7).AddMinutes(45), SkapadAvId = maria.Id },
            new Problem { TerminalId = goteborg.Id, Kategori = Kategori.SkyltningHitta, Plats = "Incheckning", Beskrivning = "Skylten till incheckning 3 har ramlat ner.", Svarighetsgrad = Svarighetsgrad.Hog, Skapad = idag.AddHours(6), SkapadAvId = lena.Id },
            new Problem { TerminalId = goteborg.Id, Kategori = Kategori.Stad, Plats = "Väntehall", Beskrivning = "Papperskorgarna är fulla.", Svarighetsgrad = Svarighetsgrad.Lag, Skapad = idag.AddHours(6).AddMinutes(30), SkapadAvId = lena.Id }
        );
        await db.SaveChangesAsync();
    }

    private static async Task<AppUser> SkapaAnvandare(
        UserManager<AppUser> userManager, string email, string namn, string roll,
        int? fartygId = null, int? terminalId = null, int? ruttId = null)
    {
        var user = new AppUser
        {
            UserName = email,
            Email = email,
            Namn = namn,
            FartygId = fartygId,
            TerminalId = terminalId,
            RuttId = ruttId,
        };

        var resultat = await userManager.CreateAsync(user, TestLosenord);
        if (!resultat.Succeeded)
        {
            throw new InvalidOperationException($"Kunde inte skapa {email}: {string.Join(", ", resultat.Errors.Select(e => e.Description))}");
        }

        await userManager.AddToRoleAsync(user, roll);
        return user;
    }

    // Varje fartyg ska ha en avgång som inte är avslutad, så att besättningen kan logga problem
    // och skiftledaren kan skriva överlämning och publicera meddelanden.
    private static async Task SakerstallAvgangarAsync(AppDbContext db)
    {
        var fartygUtanAvgang = await db.Fartygen
            .Where(f => !db.Avgangar.Any(a => a.FartygId == f.Id && a.Avslutad == null))
            .ToListAsync();
        foreach (var f in fartygUtanAvgang)
            db.Avgangar.Add(new Avgang { RuttId = f.RuttId, FartygId = f.Id, Avgangstid = DateTime.UtcNow });
        await db.SaveChangesAsync();
    }
}
