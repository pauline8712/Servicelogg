using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Servicelogg.Api.Data;
using Servicelogg.Api.Domain;

namespace Servicelogg.Api.Features.Messages;

public record AvgangSvar(int Id, string Fartyg, DateTime Avgangstid);

// UC-5: bara skiftledare ombord. Besättning och hamnpersonal får 403 (MB-5).
[ApiController]
[Route("api/departures")]
[Authorize(Roles = Seed.Skiftledare)]
public class DeparturesController(AppDbContext db, TimeProvider time) : ControllerBase
{
    // Den aktuella avgången för skiftledarens fartyg, så att React vet var meddelandet ska publiceras.
    [HttpGet("current")]
    public async Task<ActionResult<AvgangSvar>> Aktuell()
    {
        var fartygId = TillInt(User.FindFirstValue("fartyg"));
        if (fartygId is null) return Forbid(); // skiftledare i terminalen

        var avgang = await AktuellAvgang.HamtaAsync(db, fartygId.Value, time.GetUtcNow().UtcDateTime);
        if (avgang is null) return NotFound();

        var fartyg = await db.Fartygen.Where(f => f.Id == fartygId).Select(f => f.Namn).FirstAsync();
        return Ok(new AvgangSvar(avgang.Id, fartyg, avgang.Avgangstid));
    }

    // US-5.1: publicera ett meddelande på en avgång för det egna fartyget.
    [HttpPost("{id:int}/messages")]
    public async Task<IActionResult> Publicera(int id, MeddelandeRequest request)
    {
        var fartygId = TillInt(User.FindFirstValue("fartyg"));
        if (fartygId is null) return Forbid();

        // Bara det egna fartygets avgångar. Annars 404, som MB-2.
        var avgang = await db.Avgangar.FirstOrDefaultAsync(a => a.Id == id && a.FartygId == fartygId);
        if (avgang is null) return NotFound();

        var fel = request.Validera();
        if (fel is not null)
            return Problem(detail: fel, statusCode: StatusCodes.Status400BadRequest);

        var meddelande = new Passagerarmeddelande
        {
            AvgangId = id,
            Text = request.Text!.Trim(), // sparas som text, aldrig som HTML (MB-6)
            Publicerad = time.GetUtcNow().UtcDateTime,
            SkapadAvId = User.FindFirstValue("sub")!
        };
        db.Passagerarmeddelanden.Add(meddelande);
        await db.SaveChangesAsync();

        return Created($"/api/public/departures/{id}", new { meddelande.Id });
    }

    private static int? TillInt(string? varde) => int.TryParse(varde, out var tal) ? tal : null;
}
