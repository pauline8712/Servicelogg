namespace Servicelogg.Api.Domain;

public class Passagerarmeddelande
{
    public int Id { get; set; }
    public int AvgangId { get; set; }
    public string Text { get; set; } = "";
    public DateTime Publicerad { get; set; }
    public string SkapadAvId { get; set; } = "";
    public bool Borttagen { get; set; }
}
