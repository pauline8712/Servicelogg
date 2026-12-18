using System.Net;
using System.Net.Http.Json;

namespace Servicelogg.IntegrationTests;

[Collection("Api")]
public class AndraTests(ApiFactory factory)
{
    private async Task<int> IdFor(string plats)
    {
        var johan = await factory.LoggedInAs("johan@servicelogg.test");
        var lista = await johan.GetFromJsonAsync<List<ProblemSvar>>("/api/problems");
        return lista!.First(p => p.Plats == plats).Id;
    }

    private static object Andring(string plats, string beskrivning, string kategori = "Hytt", string grad = "Hog") =>
        new { kategori, plats, svarighetsgrad = grad, beskrivning };

    private static async Task<int> Logga(HttpClient client, string plats)
    {
        var svar = await client.PostAsJsonAsync("/api/problems",
            Andring(plats, "Första versionen.", "Ovrigt", "Lag"));
        return (await svar.Content.ReadFromJsonAsync<IdSvar>())!.Id;
    }

    [Fact]
    [Trait("Story", "US-3.8")]
    public async Task Besattning_andrar_eget_problem_under_samma_skift()
    {
        var oskar = await factory.LoggedInAs("oskar@servicelogg.test");
        var id = await Logga(oskar, "Bildäck 3");

        var svar = await oskar.PutAsJsonAsync($"/api/problems/{id}",
            Andring("Bildäck 3, rad 12", "Rättad beskrivning.", "Ovrigt", "Medel"));
        Assert.Equal(HttpStatusCode.NoContent, svar.StatusCode);

        var detalj = await oskar.GetFromJsonAsync<DetaljSvar>($"/api/problems/{id}");
        Assert.Equal("Bildäck 3, rad 12", detalj!.Plats);
        Assert.Equal("Medel", detalj.Svarighetsgrad);
    }

    [Fact]
    [Trait("Story", "MB-7")]
    public async Task Besattning_far_403_efter_att_avgangen_ar_avslutad()
    {
        // Hytt 7312 loggades av Oskar på gårdagens avgång, som är avslutad i seed.
        var id = await IdFor("Hytt 7312");
        var oskar = await factory.LoggedInAs("oskar@servicelogg.test");

        var svar = await oskar.PutAsJsonAsync($"/api/problems/{id}",
            Andring("Hytt 7312", "Försök att ändra efter skiftet."));

        Assert.Equal(HttpStatusCode.Forbidden, svar.StatusCode);
        var fel = await svar.Content.ReadFromJsonAsync<FelSvar>();
        Assert.Equal("Problemet kan bara rättas under samma skift", fel!.Detail);
    }

    [Fact]
    [Trait("Story", "MB-7")]
    public async Task Besattning_far_403_for_nagon_annans_problem()
    {
        // Däck 9 loggades av Maria.
        var id = await IdFor("Däck 9");
        var oskar = await factory.LoggedInAs("oskar@servicelogg.test");

        var svar = await oskar.PutAsJsonAsync($"/api/problems/{id}",
            Andring("Däck 9", "Försök att ändra någon annans.", "TeknikWifi", "Medel"));

        Assert.Equal(HttpStatusCode.Forbidden, svar.StatusCode);
    }

    [Fact]
    [Trait("Story", "US-3.8")]
    public async Task Skiftledare_andrar_problem_som_nagon_annan_loggat_efter_skiftet()
    {
        // Samma problem som Oskar nekades att ändra. Plats, kategori och svårighetsgrad behålls,
        // så att andra tester som använder Hytt 7312 inte påverkas.
        var id = await IdFor("Hytt 7312");
        var maria = await factory.LoggedInAs("maria@servicelogg.test");

        var svar = await maria.PutAsJsonAsync($"/api/problems/{id}",
            Andring("Hytt 7312", "Duschen fungerar inte. Tekniker beställd."));

        Assert.Equal(HttpStatusCode.NoContent, svar.StatusCode);
    }

    [Fact]
    [Trait("Story", "US-3.8")]
    public async Task Hamnpersonal_andrar_eget_oppet_problem_men_inte_efter_stangning()
    {
        var lena = await factory.LoggedInAs("lena@servicelogg.test");
        var id = await Logga(lena, "Gate 4");

        var oppen = await lena.PutAsJsonAsync($"/api/problems/{id}", Andring("Gate 4", "Rättad medan öppen.", "Ovrigt", "Lag"));
        Assert.Equal(HttpStatusCode.NoContent, oppen.StatusCode);

        var karin = await factory.LoggedInAs("karin@servicelogg.test");
        await karin.PostAsJsonAsync($"/api/problems/{id}/close",
            new { status = "Atgardad", vadSomGjordes = "Fixat." });

        var stangd = await lena.PutAsJsonAsync($"/api/problems/{id}", Andring("Gate 4", "Försök efter stängning.", "Ovrigt", "Lag"));
        Assert.Equal(HttpStatusCode.Forbidden, stangd.StatusCode);
        var fel = await stangd.Content.ReadFromJsonAsync<FelSvar>();
        Assert.Equal("Problemet är stängt och kan inte ändras", fel!.Detail);
    }

    [Fact]
    [Trait("Story", "MB-3")]
    public async Task Ruttansvarig_far_403_vid_andring()
    {
        var id = await IdFor("Restaurang");
        var johan = await factory.LoggedInAs("johan@servicelogg.test");

        var svar = await johan.PutAsJsonAsync($"/api/problems/{id}",
            Andring("Restaurang", "Test", "RestaurangButik", "Medel"));

        Assert.Equal(HttpStatusCode.Forbidden, svar.StatusCode);
    }

    [Fact]
    [Trait("Story", "MB-2")]
    public async Task Skiftledare_i_terminalen_far_404_for_problem_ombord()
    {
        var id = await IdFor("Restaurang");
        var karin = await factory.LoggedInAs("karin@servicelogg.test");

        var svar = await karin.PutAsJsonAsync($"/api/problems/{id}",
            Andring("Restaurang", "Test", "RestaurangButik", "Medel"));

        Assert.Equal(HttpStatusCode.NotFound, svar.StatusCode);
    }

    [Fact]
    [Trait("Story", "US-3.8")]
    public async Task Tomma_falt_ger_400()
    {
        var oskar = await factory.LoggedInAs("oskar@servicelogg.test");
        var id = await Logga(oskar, "Trappa 2");

        var svar = await oskar.PutAsJsonAsync($"/api/problems/{id}", new { });

        Assert.Equal(HttpStatusCode.BadRequest, svar.StatusCode);
    }

    private record IdSvar(int Id);
    private record ProblemSvar(int Id, string Plats);
    private record DetaljSvar(string Plats, string Svarighetsgrad);
    private record FelSvar(string Detail);
}
