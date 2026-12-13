namespace Servicelogg.Api.Domain;

public class Fartyg
{
    public int Id { get; set; }
    public int RuttId { get; set; }
    public string Namn { get; set; } = "";
    public Rutt? Rutt { get; set; }
}
