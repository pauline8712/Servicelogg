using Servicelogg.Api.Domain;

namespace Servicelogg.Api.Features.Problems;

public static class ProblemSortering
{
    // US-3.1: Hög först, sedan Medel, sist Låg. Inom varje nivå det äldsta först.
    // Svårighetsgraden sparas som text i databasen, så vi kan inte sortera på den direkt
    // (då blir ordningen alfabetisk: Hog, Lag, Medel). Därför ger vi varje nivå ett nummer.
    public static IQueryable<Problem> HogForst(this IQueryable<Problem> problem) =>
        problem
            .OrderBy(p => p.Svarighetsgrad == Svarighetsgrad.Hog ? 0
                        : p.Svarighetsgrad == Svarighetsgrad.Medel ? 1
                        : 2)
            .ThenBy(p => p.Skapad);
}
