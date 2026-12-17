using System.Net;
using System.Net.Http.Json;

namespace Servicelogg.IntegrationTests;

[Collection("Api")]
public class StangTests(ApiFactory factory)
{
    private static readonly object Giltig = new { status = "Atgardad", vadSomGjordes = "Startade om routern" };

    private async Task<int> IdFor(string plats)
    {
        var johan = await factory.LoggedInAs("johan@servicelogg.test");
        var lista = await johan.GetFromJsonAsync<List<ProblemSvar>>("/api/problems");
        return lista!.First(p => p.Plats == plats).Id;
    }

    [Fact]
    [Trait("Story", "US-3.3")]
    public async Task Skiftledare_stanger_och_problemet_forsvinner_ur_listan()
    {
        var id = await IdFor("Däck 9");
        var maria = await factory.LoggedInAs("maria@servicelogg.test");

        var svar = await maria.PostAsJsonAsync($"/api/problems/{id}/close", Giltig);
        Assert.Equal(HttpStatusCode.NoContent, svar.StatusCode);

        var oppna = await maria.GetFromJsonAsync<List<ProblemSvar>>("/api/problems?status=open");
        Assert.DoesNotContain(oppna!, p => p.Id == id);

        // Andra försöket: redan stängt
        var igen = await maria.PostAsJsonAsync($"/api/problems/{id}/close", Giltig);
        Assert.Equal(HttpStatusCode.Conflict, igen.StatusCode);
    }

    [Fact]
    [Trait("Story", "US-3.3")]
    public async Task Utan_vad_som_gjordes_ger_400()
    {
        var id = await IdFor("Hytt 7312");
        var maria = await factory.LoggedInAs("maria@servicelogg.test");

        var svar = await maria.PostAsJsonAsync($"/api/problems/{id}/close",
            new { status = "Atgardad", vadSomGjordes = "" });

        Assert.Equal(HttpStatusCode.BadRequest, svar.StatusCode);
    }

    [Fact]
    [Trait("Story", "MB-1")]
    public async Task Besattning_far_403_vid_stangning()
    {
        var id = await IdFor("Restaurang");
        var oskar = await factory.LoggedInAs("oskar@servicelogg.test");

        var svar = await oskar.PostAsJsonAsync($"/api/problems/{id}/close", Giltig);

        Assert.Equal(HttpStatusCode.Forbidden, svar.StatusCode);
    }

    [Fact]
    [Trait("Story", "MB-3")]
    public async Task Ruttansvarig_far_403_vid_stangning()
    {
        var id = await IdFor("Restaurang");
        var johan = await factory.LoggedInAs("johan@servicelogg.test");

        var svar = await johan.PostAsJsonAsync($"/api/problems/{id}/close", Giltig);

        Assert.Equal(HttpStatusCode.Forbidden, svar.StatusCode);
    }

    [Fact]
    [Trait("Story", "MB-2")]
    public async Task Skiftledare_i_terminalen_far_404_for_problem_ombord()
    {
        var id = await IdFor("Restaurang");
        var karin = await factory.LoggedInAs("karin@servicelogg.test");

        var svar = await karin.PostAsJsonAsync($"/api/problems/{id}/close", Giltig);

        Assert.Equal(HttpStatusCode.NotFound, svar.StatusCode);
    }

    [Fact]
    [Trait("Story", "MB-8")]
    public async Task Ta_bort_ger_403_och_problemet_finns_kvar()
    {
        var id = await IdFor("Restaurang");
        var maria = await factory.LoggedInAs("maria@servicelogg.test");

        var svar = await maria.DeleteAsync($"/api/problems/{id}");
        Assert.Equal(HttpStatusCode.Forbidden, svar.StatusCode);

        var kvar = await maria.GetAsync($"/api/problems/{id}");
        Assert.Equal(HttpStatusCode.OK, kvar.StatusCode);
    }

    private record ProblemSvar(int Id, string Plats);
}
