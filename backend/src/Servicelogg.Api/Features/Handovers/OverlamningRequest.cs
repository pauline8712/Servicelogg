namespace Servicelogg.Api.Features.Handovers;

// Det React skickar när skiftledaren sparar en överlämning (US-4.1).
// Avgången skickas inte. Servern väljer den aktuella avgången för fartyget i token.
public record OverlamningRequest(string? Text)
{
    public const int MaxText = 2000;

    // Returnerar ett felmeddelande, eller null om allt är rätt.
    public string? Validera()
    {
        if (string.IsNullOrWhiteSpace(Text))
            return "Skriv en kommentar till nästa skift";
        if (Text.Trim().Length > MaxText)
            return $"Kommentaren får vara högst {MaxText} tecken";
        return null;
    }
}
