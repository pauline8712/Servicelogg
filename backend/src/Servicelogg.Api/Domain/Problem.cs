namespace Servicelogg.Api.Domain;

public class Problem
{
    public int Id { get; set; }
    public int? FartygId { get; set; }
    public int? TerminalId { get; set; }
    public int? AvgangId { get; set; }
    public Kategori Kategori { get; set; }
    public string Plats { get; set; } = "";
    public string Beskrivning { get; set; } = "";
    public Svarighetsgrad Svarighetsgrad { get; set; }
    public ProblemStatus Status { get; set; } = ProblemStatus.Oppen;
    public bool ArAterkommande { get; set; }
    public string? VadSomGjordes { get; set; }
    public DateTime Skapad { get; set; }
    public string SkapadAvId { get; set; } = "";
    public DateTime? Andrad { get; set; }
    public string? AndradAvId { get; set; }
    public DateTime? Stangd { get; set; }
    public string? StangdAvId { get; set; }
    public string? TilldeladId { get; set; }
    public Avgang? Avgang { get; set; }
}
