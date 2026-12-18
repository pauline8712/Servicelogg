using System.Net;
using System.Net.Http.Json;

namespace Servicelogg.IntegrationTests;

[Collection("Api")]
public class MessageTests(ApiFactory factory)
{
    private async Task<(HttpClient Maria, int AvgangId)> MariaOchAvgang()
    {
        var maria = await factory.LoggedInAs("maria@servicelogg.test");
        var avgang = await maria.GetFromJsonAsync<AvgangSvar>("/api/departures/current");
        return (maria, avgang!.Id);
    }

    [Fact]
    [Trait("Story", "US-5.1")]
    [Trait("Story", "US-5.2")]
    public async Task Skiftledare_publicerar_och_meddelandet_syns_utan_inloggning()
    {
        var (maria, avgangId) = await MariaOchAvgang();

        var svar = await maria.PostAsJsonAsync($"/api/departures/{avgangId}/messages",
            new { text = "Restaurangen öppnar kl. 18:00." });
        Assert.Equal(HttpStatusCode.Created, svar.StatusCode);

        var anonym = factory.CreateClient();
        var sida = await anonym.GetFromJsonAsync<PublikSvar>($"/api/public/departures/{avgangId}");
        Assert.Equal("M/S Nordvind", sida!.Fartyg);
        Assert.Contains(sida.Meddelanden, m => m.Text == "Restaurangen öppnar kl. 18:00.");
    }

    [Fact]
    [Trait("Story", "MB-6")]
    public async Task Skript_i_meddelande_sparas_som_vanlig_text()
    {
        var (maria, avgangId) = await MariaOchAvgang();
        const string skript = "<script>alert('hej')</script>";

        await maria.PostAsJsonAsync($"/api/departures/{avgangId}/messages", new { text = skript });

        // API:t skickar texten oförändrad som JSON-data, inte som HTML.
        // React visar den som text, så ingen kod körs hos passageraren.
        var svar = await factory.CreateClient().GetAsync($"/api/public/departures/{avgangId}");
        Assert.Equal("application/json", svar.Content.Headers.ContentType!.MediaType);
        var sida = await svar.Content.ReadFromJsonAsync<PublikSvar>();
        Assert.Contains(sida!.Meddelanden, m => m.Text == skript);
    }

    [Theory]
    [Trait("Story", "US-5.1")]
    [InlineData("")]
    [InlineData(null)]
    public async Task Tomt_meddelande_ger_400(string? text)
    {
        var (maria, avgangId) = await MariaOchAvgang();

        var svar = await maria.PostAsJsonAsync($"/api/departures/{avgangId}/messages", new { text });

        Assert.Equal(HttpStatusCode.BadRequest, svar.StatusCode);
    }

    [Fact]
    [Trait("Story", "US-5.1")]
    public async Task For_langt_meddelande_ger_400()
    {
        var (maria, avgangId) = await MariaOchAvgang();

        var svar = await maria.PostAsJsonAsync($"/api/departures/{avgangId}/messages",
            new { text = new string('a', 201) });

        Assert.Equal(HttpStatusCode.BadRequest, svar.StatusCode);
    }

    [Theory]
    [Trait("Story", "MB-5")]
    [InlineData("oskar@servicelogg.test")]  // besättning
    [InlineData("lena@servicelogg.test")]   // hamnpersonal
    public async Task Fel_roll_far_403_vid_publicering(string epost)
    {
        var (_, avgangId) = await MariaOchAvgang();
        var client = await factory.LoggedInAs(epost);

        var svar = await client.PostAsJsonAsync($"/api/departures/{avgangId}/messages", new { text = "Test" });

        Assert.Equal(HttpStatusCode.Forbidden, svar.StatusCode);
    }

    [Theory]
    [Trait("Story", "MB-4")]
    [InlineData("/api/problems")]
    [InlineData("/api/problems/1")]
    [InlineData("/api/handovers/latest")]
    [InlineData("/api/departures/current")]
    public async Task Utan_inloggning_ger_interna_adresser_401(string adress)
    {
        var svar = await factory.CreateClient().GetAsync(adress);

        Assert.Equal(HttpStatusCode.Unauthorized, svar.StatusCode);
    }

    [Fact]
    [Trait("Story", "MB-4")]
    public async Task Publika_sidan_visar_inga_interna_uppgifter()
    {
        var (_, avgangId) = await MariaOchAvgang();

        var json = await factory.CreateClient().GetStringAsync($"/api/public/departures/{avgangId}");

        Assert.DoesNotContain("Lindqvist", json);  // personalens namn
        Assert.DoesNotContain("Hytt 7312", json);  // interna problem
        Assert.DoesNotContain("tekniker", json);   // överlämningar
    }

    [Fact]
    [Trait("Story", "US-5.2")]
    public async Task Avgang_som_inte_finns_ger_404()
    {
        var svar = await factory.CreateClient().GetAsync("/api/public/departures/999999");

        Assert.Equal(HttpStatusCode.NotFound, svar.StatusCode);
    }

    private record AvgangSvar(int Id, string Fartyg, DateTime Avgangstid);
    private record PublikSvar(string Rutt, string Fartyg, DateTime Avgangstid, List<MeddelandeSvar> Meddelanden);
    private record MeddelandeSvar(string Text, DateTime Publicerad);
}
