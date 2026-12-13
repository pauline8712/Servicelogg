namespace Servicelogg.Api.Domain;

public class Avgang
{
    public int Id { get; set; }
    public int RuttId { get; set; }
    public int FartygId { get; set; }
    public DateTime Avgangstid { get; set; }
    public DateTime? Avslutad { get; set; }
    public Fartyg? Fartyg { get; set; }
}
