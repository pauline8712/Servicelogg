using System.Net;
using System.Net.Http.Json;

namespace Servicelogg.IntegrationTests;

[Collection("Api")]
public class ProblemDetailTests(ApiFactory factory)
{
    // Johan ser hela rutten, så vi använder honom för att hitta id:n.
    private async Task<int> IdFor(string plats)
    {
        var johan = await factory.LoggedInAs("johan@servicelogg.test");
        var lista = await johan.GetFromJsonAsync<List<ProblemSvar>>("/api/problems");
        return lista!.First(p => p.Plats == plats).Id;
    }

    [Fact]
    [Trait("Story", "US-3.2")]
    public async Task Besattning_ser_detaljer_for_sitt_problem()
    {
        var id = await IdFor("Restaurang");
        var oskar = await factory.LoggedInAs("oskar@servicelogg.test");

        var detalj = await oskar.GetFromJsonAsync<DetaljSvar>($"/api/problems/{id}");

        Assert.Equal("Restaurang", detalj!.Plats);
        Assert.Equal("M/S Nordvind", detalj.Var);
        Assert.Equal("Oskar Nilsson", detalj.SkapadAv);
        Assert.NotNull(detalj.Avgangstid);
    }

    [Fact]
    [Trait("Story", "MB-2")]
    public async Task Besattning_far_404_for_annat_fartyg()
    {
        var id = await IdFor("Däck 5"); // Havsörn
        var oskar = await factory.LoggedInAs("oskar@servicelogg.test");

        var svar = await oskar.GetAsync($"/api/problems/{id}");

        Assert.Equal(HttpStatusCode.NotFound, svar.StatusCode);
    }

    [Fact]
    [Trait("Story", "MB-2")]
    public async Task Hamnpersonal_far_404_for_problem_ombord()
    {
        var id = await IdFor("Restaurang"); // Nordvind
        var lena = await factory.LoggedInAs("lena@servicelogg.test");

        var svar = await lena.GetAsync($"/api/problems/{id}");

        Assert.Equal(HttpStatusCode.NotFound, svar.StatusCode);
    }

    private record ProblemSvar(int Id, string Plats);
    private record DetaljSvar(string Plats, string Var, string SkapadAv, DateTime? Avgangstid);
}
