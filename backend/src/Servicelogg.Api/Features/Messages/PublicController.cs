using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Servicelogg.Api.Data;

namespace Servicelogg.Api.Features.Messages;

public record PubliktMeddelande(string Text, DateTime Publicerad);
public record PublikAvgang(string Rutt, string Fartyg, DateTime Avgangstid, List<PubliktMeddelande> Meddelanden);

// US-5.2 och MB-4: den enda delen av API:t som går att nå utan inloggning.
// Den visar bara rutt, fartyg, tid och meddelanden. Inga problem, inga namn, inga överlämningar.
[ApiController]
[Route("api/public")]
[AllowAnonymous]
public class PublicController(AppDbContext db) : ControllerBase
{
    [HttpGet("departures/{id:int}")]
    public async Task<ActionResult<PublikAvgang>> Avgang(int id)
    {
        var avgang = await db.Avgangar
            .Where(a => a.Id == id)
            .Select(a => new PublikAvgang(
                db.Rutter.Where(r => r.Id == a.RuttId).Select(r => r.Namn).First(),
                a.Fartyg!.Namn,
                a.Avgangstid,
                db.Passagerarmeddelanden
                    .Where(m => m.AvgangId == a.Id && !m.Borttagen)
                    .OrderByDescending(m => m.Publicerad) // senaste först
                    .Select(m => new PubliktMeddelande(m.Text, m.Publicerad))
                    .ToList()))
            .FirstOrDefaultAsync();

        return avgang is null ? NotFound() : Ok(avgang);
    }
}
