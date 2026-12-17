using Servicelogg.Api.Domain;

namespace Servicelogg.Api.Features.Problems;

// Det React skickar när någon loggar ett problem (US-2.1–2.3).
// Fartyg, terminal och avgång skickas inte. Servern tar dem från token.
// Det finns inga fält för passagerarens namn eller kontaktuppgifter (US-2.3).
public record NyttProblemRequest(string? Kategori, string? Plats, string? Svarighetsgrad, string? Beskrivning)
{
    public const int MaxPlats = 100;
    public const int MaxBeskrivning = 1000;

    // Returnerar ett felmeddelande per fält som är fel. Tom ordlista betyder att allt är rätt.
    // Nycklarna är fältnamnen i React, så att rätt fält kan markeras.
    public Dictionary<string, string> Validera()
    {
        var fel = new Dictionary<string, string>();

        // Bara de sex kategorierna i enumen godkänns. Det finns ingen kategori för säkerhet.
        if (!Enum.TryParse<Kategori>(Kategori, out var k) || !Enum.IsDefined(k))
            fel["kategori"] = "Välj en kategori";

        if (string.IsNullOrWhiteSpace(Plats))
            fel["plats"] = "Skriv var problemet finns";
        else if (Plats.Trim().Length > MaxPlats)
            fel["plats"] = $"Platsen får vara högst {MaxPlats} tecken";

        if (!Enum.TryParse<Svarighetsgrad>(Svarighetsgrad, out var s) || !Enum.IsDefined(s))
            fel["svarighetsgrad"] = "Välj svårighetsgrad";

        if (string.IsNullOrWhiteSpace(Beskrivning))
            fel["beskrivning"] = "Skriv en kort beskrivning";
        else if (Beskrivning.Trim().Length > MaxBeskrivning)
            fel["beskrivning"] = $"Beskrivningen får vara högst {MaxBeskrivning} tecken";

        return fel;
    }
}
