using System.Net;
using System.Net.Http.Json;

namespace Servicelogg.IntegrationTests;

[Collection("Api")]
[Trait("Story", "US-1.2")]
public class ProblemListTests(ApiFactory factory)
{
    [Fact]
    public async Task Besattning_ser_bara_sitt_fartyg()
    {
        var client = await factory.LoggedInAs("oskar@servicelogg.test");
        var me = await client.GetFromJsonAsync<MeSvar>("/api/me");

        var lista = await client.GetFromJsonAsync<List<ProblemSvar>>("/api/problems?status=open");

        Assert.NotEmpty(lista!);
        Assert.All(lista!, p => Assert.Equal(me!.FartygId, p.FartygId));
        Assert.DoesNotContain(lista!, p => p.Plats == "Däck 5"); // Havsörns problem
    }

    [Fact]
    public async Task Hamnpersonal_ser_bara_sin_terminal()
    {
        var client = await factory.LoggedInAs("lena@servicelogg.test");
        var me = await client.GetFromJsonAsync<MeSvar>("/api/me");

        var lista = await client.GetFromJsonAsync<List<ProblemSvar>>("/api/problems?status=open");

        Assert.NotEmpty(lista!);
        Assert.All(lista!, p =>
        {
            Assert.Equal(me!.TerminalId, p.TerminalId);
            Assert.Null(p.FartygId);
        });
    }

    [Fact]
    [Trait("Story", "US-1.3")]
    public async Task Ruttansvarig_ser_hela_rutten()
    {
        var client = await factory.LoggedInAs("johan@servicelogg.test");

        var lista = await client.GetFromJsonAsync<List<ProblemSvar>>("/api/problems?status=open");

        Assert.Contains(lista!, p => p.Plats == "Hytt 7312");   // Nordvind
        Assert.Contains(lista!, p => p.Plats == "Däck 5");      // Havsörn
        Assert.Contains(lista!, p => p.Plats == "Incheckning"); // Terminal Göteborg
    }

    [Fact]
    public async Task Lista_utan_token_ger_401()
    {
        var client = factory.CreateClient();

        var svar = await client.GetAsync("/api/problems?status=open");

        Assert.Equal(HttpStatusCode.Unauthorized, svar.StatusCode);
    }

    private record MeSvar(int? FartygId, int? TerminalId);
    private record ProblemSvar(int Id, string Plats, int? FartygId, int? TerminalId);
}
