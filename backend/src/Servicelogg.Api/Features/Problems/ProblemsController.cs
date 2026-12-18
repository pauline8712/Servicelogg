using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Servicelogg.Api.Data;
using Servicelogg.Api.Domain;

namespace Servicelogg.Api.Features.Problems;

[ApiController]
[Route("api/problems")]
public class ProblemsController(AppDbContext db, TimeProvider time) : ControllerBase
{
    // US-1.2: listan visar bara problem för användarens fartyg eller terminal.
    // Fartyg och terminal läses från token, aldrig från adressen,
    // så ingen kan be om ett annat fartygs problem.
    [HttpGet]
    public async Task<ActionResult<List<ProblemListItem>>> Lista([FromQuery] string? status)
    {
        var fraga = SynligaProblem();
        if (fraga is null)
            return Ok(new List<ProblemListItem>()); // användare utan fartyg, terminal eller rutt ser inget

        if (status == "open")
            fraga = fraga.Where(p => p.Status == ProblemStatus.Oppen);

        var lista = await fraga
            .HogForst() // US-3.1: Hög först, äldst först inom varje nivå
            .Select(p => new ProblemListItem(
                p.Id,
                p.Kategori.ToString(),
                p.Plats,
                p.Beskrivning,
                p.Svarighetsgrad.ToString(),
                p.Status.ToString(),
                p.Skapad,
                p.FartygId,
                p.TerminalId,
                // Namnet på fartyget eller terminalen, så att ruttansvarig ser var problemet finns
                p.FartygId != null
                    ? db.Fartygen.Where(f => f.Id == p.FartygId).Select(f => f.Namn).First()
                    : db.Terminaler.Where(t => t.Id == p.TerminalId).Select(t => t.Namn).First()))
            .ToListAsync();

        return Ok(lista);
    }

    // US-3.2: ett problem. 404 om det inte hör till användarens fartyg, terminal eller rutt (MB-2).
    [HttpGet("{id:int}")]
    public async Task<ActionResult<ProblemDetail>> Hamta(int id)
    {
        var fraga = SynligaProblem();
        if (fraga is null) return NotFound();

        var anvandarId = User.FindFirstValue("sub");
        var arSkiftledare = User.IsInRole(Seed.Skiftledare);
        var arRuttansvarig = User.IsInRole(Seed.Ruttansvarig);

        var detalj = await fraga
            .Where(p => p.Id == id)
            .Select(p => new ProblemDetail(
                p.Id,
                p.Kategori.ToString(),
                p.Plats,
                p.Beskrivning,
                p.Svarighetsgrad.ToString(),
                p.Status.ToString(),
                p.FartygId != null
                    ? db.Fartygen.Where(f => f.Id == p.FartygId).Select(f => f.Namn).First()
                    : db.Terminaler.Where(t => t.Id == p.TerminalId).Select(t => t.Namn).First(),
                p.Avgang != null ? p.Avgang.Avgangstid : null,
                p.Skapad,
                db.Users.Where(u => u.Id == p.SkapadAvId).Select(u => u.Namn).First(),
                p.VadSomGjordes,
                p.Stangd,
                db.Users.Where(u => u.Id == p.StangdAvId).Select(u => u.Namn).FirstOrDefault(),
                // Samma regler som i PUT (UC-7), så att React vet om "Ändra" ska visas.
                !arRuttansvarig && (arSkiftledare ||
                    (p.SkapadAvId == anvandarId &&
                     (p.AvgangId == null ? p.Status == ProblemStatus.Oppen : p.Avgang!.Avslutad == null)))))
            .FirstOrDefaultAsync();

        return detalj is null ? NotFound() : Ok(detalj);
    }

    // US-2.1–2.3: logga ett problem. Ruttansvarig har bara läsrätt och får 403 (MB-3).
    [HttpPost]
    [Authorize(Roles = $"{Seed.Besattning},{Seed.Hamnpersonal},{Seed.Skiftledare}")]
    public async Task<IActionResult> Skapa(NyttProblemRequest request)
    {
        var fel = request.Validera();
        if (fel.Count > 0)
        {
            foreach (var (falt, meddelande) in fel)
                ModelState.AddModelError(falt, meddelande);
            return ValidationProblem(ModelState); // 400 med ett fel per fält
        }

        var nu = time.GetUtcNow().UtcDateTime;
        var problem = new Problem
        {
            Kategori = Enum.Parse<Kategori>(request.Kategori!),
            Plats = request.Plats!.Trim(),
            Svarighetsgrad = Enum.Parse<Svarighetsgrad>(request.Svarighetsgrad!),
            Beskrivning = request.Beskrivning!.Trim(),
            Skapad = nu,
            SkapadAvId = User.FindFirstValue("sub")!
        };

        // Fartyg eller terminal tas från token, aldrig från React.
        var fartygId = TillInt(User.FindFirstValue("fartyg"));
        var terminalId = TillInt(User.FindFirstValue("terminal"));
        if (fartygId is not null)
        {
            var avgang = await AktuellAvgang.HamtaAsync(db, fartygId.Value, nu);
            if (avgang is null)
                return Problem(detail: "Det finns ingen avgång för fartyget", statusCode: StatusCodes.Status409Conflict);

            problem.FartygId = fartygId;
            problem.AvgangId = avgang.Id;
        }
        else if (terminalId is not null)
        {
            problem.TerminalId = terminalId; // i terminalen: ingen avgång
        }
        else
        {
            return Forbid();
        }

        db.Problemen.Add(problem);
        await db.SaveChangesAsync();

        return CreatedAtAction(nameof(Hamta), new { id = problem.Id }, new { problem.Id });
    }

    // US-3.8 och MB-7 (UC-7): ändra ett problem.
    // Ruttansvarig har bara läsrätt och får 403 (MB-3).
    [HttpPut("{id:int}")]
    [Authorize(Roles = $"{Seed.Besattning},{Seed.Hamnpersonal},{Seed.Skiftledare}")]
    public async Task<IActionResult> Andra(int id, NyttProblemRequest request)
    {
        var fraga = SynligaProblem();
        var problem = fraga is null ? null : await fraga.Include(p => p.Avgang).FirstOrDefaultAsync(p => p.Id == id);
        if (problem is null) return NotFound(); // utanför eget fartyg eller egen terminal (MB-2)

        var anvandarId = User.FindFirstValue("sub")!;
        var arSkiftledare = User.IsInRole(Seed.Skiftledare);

        // UC-7 2a: skiftledaren får ändra alla problem på sitt fartyg eller i sin terminal, även stängda.
        if (!arSkiftledare)
        {
            // UC-7 2c och MB-7: någon annans problem
            if (problem.SkapadAvId != anvandarId)
                return Problem(detail: "Du kan bara ändra problem som du själv har loggat", statusCode: StatusCodes.Status403Forbidden);

            // UC-7 2b och MB-7: ombord bara under samma skift
            if (problem.Avgang is not null && problem.Avgang.Avslutad is not null)
                return Problem(detail: "Problemet kan bara rättas under samma skift", statusCode: StatusCodes.Status403Forbidden);

            // UC-7 2b: i terminalen bara så länge problemet är öppet
            if (problem.TerminalId is not null && problem.Status != ProblemStatus.Oppen)
                return Problem(detail: "Problemet är stängt och kan inte ändras", statusCode: StatusCodes.Status403Forbidden);
        }

        var fel = request.Validera();
        if (fel.Count > 0)
        {
            foreach (var (falt, meddelande) in fel)
                ModelState.AddModelError(falt, meddelande);
            return ValidationProblem(ModelState);
        }

        problem.Kategori = Enum.Parse<Kategori>(request.Kategori!);
        problem.Plats = request.Plats!.Trim();
        problem.Svarighetsgrad = Enum.Parse<Svarighetsgrad>(request.Svarighetsgrad!);
        problem.Beskrivning = request.Beskrivning!.Trim();
        problem.Andrad = time.GetUtcNow().UtcDateTime;  // UC-7 steg 5: tid
        problem.AndradAvId = anvandarId;                // och vem som ändrade
        await db.SaveChangesAsync();

        return NoContent();
    }

    // US-3.3: skiftledaren stänger ett problem på sitt fartyg eller i sin terminal.
    // Andra roller får 403 (MB-1, MB-3). Problem utanför eget område ger 404 (MB-2).
    [HttpPost("{id:int}/close")]
    [Authorize(Roles = Seed.Skiftledare)]
    public async Task<IActionResult> Stang(int id, StangRequest request)
    {
        var fraga = SynligaProblem();
        var problem = fraga is null ? null : await fraga.FirstOrDefaultAsync(p => p.Id == id);
        if (problem is null) return NotFound();

        if (problem.Status != ProblemStatus.Oppen)
            return Problem(detail: "Problemet är redan stängt", statusCode: StatusCodes.Status409Conflict);

        var fel = request.Validera();
        if (fel is not null)
            return Problem(detail: fel, statusCode: StatusCodes.Status400BadRequest);

        problem.Status = Enum.Parse<ProblemStatus>(request.Status!);
        problem.VadSomGjordes = request.VadSomGjordes!.Trim();
        problem.Stangd = time.GetUtcNow().UtcDateTime;
        problem.StangdAvId = User.FindFirstValue("sub");
        await db.SaveChangesAsync();

        return NoContent();
    }

    // MB-8: problem tas aldrig bort. Alla som försöker får 403, och ingenting ändras.
    [HttpDelete("{id:int}")]
    public IActionResult TaBort(int id) => StatusCode(StatusCodes.Status403Forbidden);

    // Problemen som den inloggade får se (US-1.2, US-1.3, MB-2).
    // Fartyg, terminal och rutt läses från token, aldrig från adressen.
    private IQueryable<Problem>? SynligaProblem()
    {
        var fartygId = TillInt(User.FindFirstValue("fartyg"));
        var terminalId = TillInt(User.FindFirstValue("terminal"));
        var ruttId = TillInt(User.FindFirstValue("rutt"));

        if (fartygId is not null)
            return db.Problemen.Where(p => p.FartygId == fartygId);
        if (terminalId is not null)
            return db.Problemen.Where(p => p.TerminalId == terminalId);
        if (ruttId is not null)
        {
            var fartygPaRutten = db.Fartygen.Where(f => f.RuttId == ruttId).Select(f => (int?)f.Id);
            var terminalerPaRutten = db.Terminaler.Where(t => t.RuttId == ruttId).Select(t => (int?)t.Id);
            return db.Problemen.Where(p =>
                fartygPaRutten.Contains(p.FartygId) || terminalerPaRutten.Contains(p.TerminalId));
        }
        return null;
    }

    private static int? TillInt(string? varde) => int.TryParse(varde, out var tal) ? tal : null;
}
