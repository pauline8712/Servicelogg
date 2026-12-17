using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace Servicelogg.IntegrationTests;

[Collection("Api")]
public class NyttProblemTests(ApiFactory factory)
{
    [Fact]
    [Trait("Story", "US-2.1")]
    [Trait("Story", "US-2.2")]
    public async Task Besattning_loggar_problem_som_syns_i_listan_med_platsen_som_skrevs()
    {
        var oskar = await factory.LoggedInAs("oskar@servicelogg.test");

        var svar = await oskar.PostAsJsonAsync("/api/problems", new
        {
            kategori = "Hytt", plats = "Däck 7, hytt 7312", svarighetsgrad = "Medel", beskrivning = "Lampan blinkar."
        });
        Assert.Equal(HttpStatusCode.Created, svar.StatusCode);
        var nytt = await svar.Content.ReadFromJsonAsync<IdSvar>();

        var lista = await oskar.GetFromJsonAsync<List<ProblemSvar>>("/api/problems?status=open");
        Assert.Contains(lista!, p => p.Id == nytt!.Id && p.Plats == "Däck 7, hytt 7312");

        var detalj = await oskar.GetFromJsonAsync<DetaljSvar>($"/api/problems/{nytt!.Id}");
        Assert.Equal("Oppen", detalj!.Status);
        Assert.Equal("Oskar Nilsson", detalj.SkapadAv);
        Assert.NotNull(detalj.Avgangstid);
    }

    [Fact]
    [Trait("Story", "US-2.1")]
    public async Task Hamnpersonal_loggar_problem_som_kopplas_till_terminalen()
    {
        var lena = await factory.LoggedInAs("lena@servicelogg.test");

        var svar = await lena.PostAsJsonAsync("/api/problems", new
        {
            kategori = "Stad", plats = "Toaletter vid gate 2", svarighetsgrad = "Lag", beskrivning = "Slut på papper."
        });
        var nytt = await svar.Content.ReadFromJsonAsync<IdSvar>();

        var detalj = await lena.GetFromJsonAsync<DetaljSvar>($"/api/problems/{nytt!.Id}");
        Assert.Equal("Terminal Göteborg", detalj!.Var);
        Assert.Null(detalj.Avgangstid);
    }

    [Fact]
    [Trait("Story", "US-2.3")]
    public async Task Passagerarklagomal_sparar_inga_personuppgifter()
    {
        var oskar = await factory.LoggedInAs("oskar@servicelogg.test");

        // Även om någon försöker skicka med passagerarens namn finns det inget fält för det.
        var svar = await oskar.PostAsJsonAsync("/api/problems", new
        {
            kategori = "RestaurangButik", plats = "Café däck 8", svarighetsgrad = "Lag",
            beskrivning = "En passagerare påpekade att kaffet är slut.",
            passagerarNamn = "Anna Andersson", telefon = "070-1234567"
        });
        Assert.Equal(HttpStatusCode.Created, svar.StatusCode);
        var nytt = await svar.Content.ReadFromJsonAsync<IdSvar>();

        var json = await oskar.GetStringAsync($"/api/problems/{nytt!.Id}");
        Assert.DoesNotContain("Anna Andersson", json);
        Assert.DoesNotContain("070-1234567", json);
    }

    [Fact]
    [Trait("Story", "MB-3")]
    public async Task Ruttansvarig_far_403_vid_loggning()
    {
        var johan = await factory.LoggedInAs("johan@servicelogg.test");

        var svar = await johan.PostAsJsonAsync("/api/problems", new
        {
            kategori = "Hytt", plats = "Hytt 1", svarighetsgrad = "Lag", beskrivning = "Test"
        });

        Assert.Equal(HttpStatusCode.Forbidden, svar.StatusCode);
    }

    [Fact]
    [Trait("Story", "US-2.1")]
    public async Task Tomt_formular_ger_400_med_fel_per_falt()
    {
        var oskar = await factory.LoggedInAs("oskar@servicelogg.test");

        var svar = await oskar.PostAsJsonAsync("/api/problems", new { });

        Assert.Equal(HttpStatusCode.BadRequest, svar.StatusCode);
        var body = await svar.Content.ReadFromJsonAsync<JsonElement>();
        var errors = body.GetProperty("errors");
        foreach (var falt in new[] { "kategori", "plats", "svarighetsgrad", "beskrivning" })
            Assert.True(errors.TryGetProperty(falt, out _), $"saknar fel för {falt}");
    }

    private record IdSvar(int Id);
    private record ProblemSvar(int Id, string Plats);
    private record DetaljSvar(string Status, string Var, string SkapadAv, DateTime? Avgangstid);
}
