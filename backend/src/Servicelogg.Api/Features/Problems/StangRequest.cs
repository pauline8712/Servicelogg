using Servicelogg.Api.Domain;

namespace Servicelogg.Api.Features.Problems;

// Det React skickar när skiftledaren stänger ett problem (US-3.3).
public record StangRequest(string? Status, string? VadSomGjordes)
{
    // Returnerar ett felmeddelande, eller null om allt är rätt.
    // Status måste vara Atgardad eller KanInteAtgardasOmbord, aldrig Oppen.
    public string? Validera()
    {
        if (Status != nameof(ProblemStatus.Atgardad) && Status != nameof(ProblemStatus.KanInteAtgardasOmbord))
            return "Välj Åtgärdad eller Kan inte åtgärdas ombord";
        if (string.IsNullOrWhiteSpace(VadSomGjordes))
            return "Skriv kort vad som gjordes";
        return null;
    }
}
