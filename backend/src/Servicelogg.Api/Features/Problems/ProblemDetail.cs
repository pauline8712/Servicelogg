namespace Servicelogg.Api.Features.Problems;

// Detaljvyn (V-4), US-3.2. Namnen visas bara för inloggad personal som får se problemet.
public record ProblemDetail(
    int Id,
    string Kategori,
    string Plats,
    string Beskrivning,
    string Svarighetsgrad,
    string Status,
    string Var,
    DateTime? Avgangstid,
    DateTime Skapad,
    string SkapadAv,
    string? VadSomGjordes,
    DateTime? Stangd,
    string? StangdAv,
    bool KanAndras);
