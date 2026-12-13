namespace Servicelogg.Api.Features.Problems;

// Det som skickas till React för en rad i listan (V-2).
// Inga namn på personal och inga interna id:n för användare skickas med.
public record ProblemListItem(
    int Id,
    string Kategori,
    string Plats,
    string Beskrivning,
    string Svarighetsgrad,
    string Status,
    DateTime Skapad,
    int? FartygId,
    int? TerminalId,
    string Var);
