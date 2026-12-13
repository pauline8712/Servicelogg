namespace Servicelogg.Api.Domain;

public class Overlamning
{
    public int Id { get; set; }
    public int AvgangId { get; set; }
    public string Text { get; set; } = "";
    public DateTime Skapad { get; set; }
    public string SkapadAvId { get; set; } = "";
}
