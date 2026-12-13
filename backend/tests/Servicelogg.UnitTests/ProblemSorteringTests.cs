using Servicelogg.Api.Domain;
using Servicelogg.Api.Features.Problems;

namespace Servicelogg.UnitTests;

[Trait("Story", "US-3.1")]
public class ProblemSorteringTests
{
    private static readonly DateTime Start = new(2026, 12, 13, 8, 0, 0, DateTimeKind.Utc);

    private static Problem Skapa(int id, Svarighetsgrad grad, int minuter) => new()
    {
        Id = id,
        Svarighetsgrad = grad,
        Skapad = Start.AddMinutes(minuter),
        Plats = "Test",
        Beskrivning = "Test",
        SkapadAvId = "test"
    };

    [Fact]
    public void Hog_visas_forst_sedan_Medel_sist_Lag()
    {
        var problem = new List<Problem>
        {
            Skapa(1, Svarighetsgrad.Lag, 0),
            Skapa(2, Svarighetsgrad.Medel, 0),
            Skapa(3, Svarighetsgrad.Hog, 0)
        };

        var sorterad = problem.AsQueryable().HogForst().Select(p => p.Id).ToList();

        Assert.Equal([3, 2, 1], sorterad);
    }

    [Fact]
    public void Aldst_forst_inom_samma_niva()
    {
        var problem = new List<Problem>
        {
            Skapa(1, Svarighetsgrad.Hog, 30),
            Skapa(2, Svarighetsgrad.Hog, 0),
            Skapa(3, Svarighetsgrad.Hog, 15)
        };

        var sorterad = problem.AsQueryable().HogForst().Select(p => p.Id).ToList();

        Assert.Equal([2, 3, 1], sorterad);
    }
}
