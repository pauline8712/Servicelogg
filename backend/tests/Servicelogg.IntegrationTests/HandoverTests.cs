using System.Net;
using System.Net.Http.Json;

namespace Servicelogg.IntegrationTests;

[Collection("Api")]
public class HandoverTests(ApiFactory factory)
{
    [Fact]
    [Trait("Story", "US-4.1")]
    [Trait("Story", "US-4.2")]
    [Trait("Story", "US-3.7")]
    public async Task Skiftledare_sparar_overlamning_och_oppna_problem_foljer_med()
    {
        var maria = await factory.LoggedInAs("maria@servicelogg.test");

        var svar = await maria.PostAsJsonAsync("/api/handovers",
            new { text = "Hytt 7312 väntar på tekniker i Frederikshavn." });
        Assert.Equal(HttpStatusCode.Created, svar.StatusCode);

        // US-4.2: den senaste överlämningen med text och namn
        var senaste = await maria.GetFromJsonAsync<OverlamningSvar>("/api/handovers/latest");
        Assert.Equal("Hytt 7312 väntar på tekniker i Frederikshavn.", senaste!.Text);
        Assert.Equal("Maria Lindqvist", senaste.SkapadAv);

        // US-3.7: det öppna problemet finns kvar på fartyget efter att avgången avslutats
        var lista = await maria.GetFromJsonAsync<List<ProblemSvar>>("/api/problems?status=open");
        Assert.Contains(lista!, p => p.Plats == "Hytt 7312");
    }

    [Fact]
    [Trait("Story", "US-4.1")]
    public async Task Tom_kommentar_ger_400()
    {
        var maria = await factory.LoggedInAs("maria@servicelogg.test");

        var svar = await maria.PostAsJsonAsync("/api/handovers", new { text = "" });

        Assert.Equal(HttpStatusCode.BadRequest, svar.StatusCode);
    }

    [Theory]
    [Trait("Story", "US-4.1")]
    [InlineData("oskar@servicelogg.test")]  // besättning
    [InlineData("karin@servicelogg.test")]  // skiftledare i terminalen
    [InlineData("johan@servicelogg.test")]  // ruttansvarig
    public async Task Andra_roller_far_403(string epost)
    {
        var client = await factory.LoggedInAs(epost);

        var spara = await client.PostAsJsonAsync("/api/handovers", new { text = "Test" });
        var lasa = await client.GetAsync("/api/handovers/latest");

        Assert.Equal(HttpStatusCode.Forbidden, spara.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, lasa.StatusCode);
    }

    private record OverlamningSvar(string Text, DateTime Skapad, string SkapadAv);
    private record ProblemSvar(int Id, string Plats);
}
