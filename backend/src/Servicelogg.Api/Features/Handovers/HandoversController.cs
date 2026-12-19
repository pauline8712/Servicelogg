using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Servicelogg.Api.Data;
using Servicelogg.Api.Domain;

namespace Servicelogg.Api.Features.Handovers;

public record OverlamningSvar(string Text, DateTime Skapad, string SkapadAv);

// UC-4: bara skiftledare ombord. Övriga roller får 403 (UC-4 1a).
[ApiController]
[Route("api/handovers")]
[Authorize(Roles = Seed.Skiftledare)]
public class HandoversController(AppDbContext db, TimeProvider time) : ControllerBase
{
    // US-4.1: spara överlämningen och avsluta avgången.
    [HttpPost]
    public async Task<IActionResult> Spara(OverlamningRequest request)
    {
        var fartygId = TillInt(User.FindFirstValue("fartyg"));
        if (fartygId is null) return Forbid(); // skiftledare i terminalen

        var fel = request.Validera();
        if (fel is not null)
            return Problem(detail: fel, statusCode: StatusCodes.Status400BadRequest);

        var nu = time.GetUtcNow().UtcDateTime;
        var avgang = await AktuellAvgang.HamtaAsync(db, fartygId.Value, nu);
        if (avgang is null)
            return Problem(detail: "Det finns ingen pågående avgång för fartyget", statusCode: StatusCodes.Status409Conflict);

        var overlamning = new Overlamning
        {
            AvgangId = avgang.Id,
            Text = request.Text!.Trim(),
            Skapad = nu,
            SkapadAvId = User.FindFirstValue("sub")!
        };
        db.Overlamningar.Add(overlamning);

        // UC-4 steg 5: avgången avslutas. Öppna problem hör till fartyget och ligger kvar (US-3.7).
        avgang.Avslutad = nu;

        // UC-4 steg 5: problemen följer med till nästa avgång. Finns ingen, skapas den.
        var finnsNasta = await db.Avgangar.AnyAsync(a =>
            a.FartygId == fartygId && a.Avslutad == null && a.Id != avgang.Id);
        if (!finnsNasta)
            db.Avgangar.Add(new Avgang { RuttId = avgang.RuttId, FartygId = avgang.FartygId, Avgangstid = nu });

        await db.SaveChangesAsync();

        return Created("/api/handovers/latest", new { overlamning.Id });
    }

    // US-4.2: den senaste överlämningen för skiftledarens fartyg. 204 om det inte finns någon.
    [HttpGet("latest")]
    public async Task<ActionResult<OverlamningSvar>> Senaste()
    {
        var fartygId = TillInt(User.FindFirstValue("fartyg"));
        if (fartygId is null) return Forbid();

        var senaste = await db.Overlamningar
            .Where(o => db.Avgangar.Any(a => a.Id == o.AvgangId && a.FartygId == fartygId))
            .OrderByDescending(o => o.Skapad)
            .Select(o => new OverlamningSvar(
                o.Text,
                o.Skapad,
                db.Users.Where(u => u.Id == o.SkapadAvId).Select(u => u.Namn).First()))
            .FirstOrDefaultAsync();

        return senaste is null ? NoContent() : Ok(senaste);
    }

    private static int? TillInt(string? varde) => int.TryParse(varde, out var tal) ? tal : null;
}
