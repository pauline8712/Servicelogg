using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Servicelogg.Api.Data;
using Servicelogg.Api.Domain;

namespace Servicelogg.Api.Features.Problems;

[ApiController]
[Route("api/problems")]
public class ProblemsController(AppDbContext db) : ControllerBase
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
