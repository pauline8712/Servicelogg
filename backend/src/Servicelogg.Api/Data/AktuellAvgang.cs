using Microsoft.EntityFrameworkCore;
using Servicelogg.Api.Domain;

namespace Servicelogg.Api.Data;

public static class AktuellAvgang
{
    // Den aktuella avgången: senaste som har startat men inte avslutats, annars nästa kommande.
    public static async Task<Avgang?> HamtaAsync(AppDbContext db, int fartygId, DateTime nu) =>
        await db.Avgangar
            .Where(a => a.FartygId == fartygId && a.Avslutad == null && a.Avgangstid <= nu)
            .OrderByDescending(a => a.Avgangstid).FirstOrDefaultAsync()
        ?? await db.Avgangar
            .Where(a => a.FartygId == fartygId && a.Avslutad == null)
            .OrderBy(a => a.Avgangstid).FirstOrDefaultAsync();
}
