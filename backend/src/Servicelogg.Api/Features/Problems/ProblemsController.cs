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
        var fartygId = TillInt(User.FindFirstValue("fartyg"));
        var terminalId = TillInt(User.FindFirstValue("terminal"));
        var ruttId = TillInt(User.FindFirstValue("rutt"));

        IQueryable<Problem> fraga;
        if (fartygId is not null)
            fraga = db.Problemen.Where(p => p.FartygId == fartygId);
        else if (terminalId is not null)
            fraga = db.Problemen.Where(p => p.TerminalId == terminalId);
        else if (ruttId is not null)
        {
            // US-1.3: ruttansvarig ser alla fartyg och terminaler på sin rutt
            var fartygPaRutten = db.Fartygen.Where(f => f.RuttId == ruttId).Select(f => (int?)f.Id);
            var terminalerPaRutten = db.Terminaler.Where(t => t.RuttId == ruttId).Select(t => (int?)t.Id);
            fraga = db.Problemen.Where(p =>
                fartygPaRutten.Contains(p.FartygId) || terminalerPaRutten.Contains(p.TerminalId));
        }
        else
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

    private static int? TillInt(string? varde) => int.TryParse(varde, out var tal) ? tal : null;
}
