using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace Servicelogg.IntegrationTests;

[Collection("Api")]
[Trait("Story", "US-1.1")]
public class AuthTests(ApiFactory factory)
{
    [Fact]
    public async Task Ratt_inloggning_ger_token()
    {
        var client = factory.CreateClient();

        var svar = await client.PostAsJsonAsync("/api/auth/login",
            new { email = "maria@servicelogg.test", password = ApiFactory.TestLosenord });

        Assert.Equal(HttpStatusCode.OK, svar.StatusCode);
        var login = await svar.Content.ReadFromJsonAsync<LoginSvar>();
        Assert.False(string.IsNullOrEmpty(login!.AccessToken));
    }

    [Fact]
    public async Task Fel_losenord_ger_401()
    {
        var client = factory.CreateClient();

        var svar = await client.PostAsJsonAsync("/api/auth/login",
            new { email = "lena@servicelogg.test", password = "fel-losenord-123" });

        Assert.Equal(HttpStatusCode.Unauthorized, svar.StatusCode);
    }

    [Fact]
    public async Task Okand_epost_ger_401()
    {
        var client = factory.CreateClient();

        var svar = await client.PostAsJsonAsync("/api/auth/login",
            new { email = "finns.inte@servicelogg.test", password = ApiFactory.TestLosenord });

        Assert.Equal(HttpStatusCode.Unauthorized, svar.StatusCode);
    }

    [Fact]
    public async Task Me_utan_token_ger_401()
    {
        var client = factory.CreateClient();

        var svar = await client.GetAsync("/api/me");

        Assert.Equal(HttpStatusCode.Unauthorized, svar.StatusCode);
    }

    [Fact]
    public async Task Me_med_andrad_token_ger_401()
    {
        var client = await factory.LoggedInAs("maria@servicelogg.test");
        var token = client.DefaultRequestHeaders.Authorization!.Parameter!;
        var andradToken = token[..^1] + (token[^1] == 'A' ? 'B' : 'A');
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", andradToken);

        var svar = await client.GetAsync("/api/me");

        Assert.Equal(HttpStatusCode.Unauthorized, svar.StatusCode);
    }

    [Fact]
    public async Task Me_visar_inloggad_anvandare()
    {
        var client = await factory.LoggedInAs("maria@servicelogg.test");

        var me = await client.GetFromJsonAsync<MeSvar>("/api/me");

        Assert.Equal("Maria Lindqvist", me!.Namn);
        Assert.Equal("Skiftledare", me.Roll);
        Assert.NotNull(me.FartygId);
        Assert.Null(me.TerminalId);
    }

    private record LoginSvar(string AccessToken, DateTime ExpiresAt);
    private record MeSvar(string Id, string Namn, string Roll, int? FartygId, int? TerminalId, int? RuttId);
}
