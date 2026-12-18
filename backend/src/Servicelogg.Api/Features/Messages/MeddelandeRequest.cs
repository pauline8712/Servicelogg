namespace Servicelogg.Api.Features.Messages;

// Det React skickar när skiftledaren publicerar ett passagerarmeddelande (US-5.1).
// Texten sparas precis som den skrevs. Den visas alltid som vanlig text, aldrig som HTML (MB-6).
public record MeddelandeRequest(string? Text)
{
    public const int MaxText = 200;

    // Returnerar ett felmeddelande, eller null om allt är rätt.
    public string? Validera()
    {
        if (string.IsNullOrWhiteSpace(Text))
            return "Skriv ett meddelande";
        if (Text.Trim().Length > MaxText)
            return $"Meddelandet får vara högst {MaxText} tecken";
        return null;
    }
}
