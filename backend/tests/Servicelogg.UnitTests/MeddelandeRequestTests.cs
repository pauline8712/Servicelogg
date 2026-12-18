using Servicelogg.Api.Features.Messages;

namespace Servicelogg.UnitTests;

[Trait("Story", "US-5.1")]
public class MeddelandeRequestTests
{
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Tomt_meddelande_ar_ogiltigt(string? text)
    {
        Assert.Equal("Skriv ett meddelande", new MeddelandeRequest(text).Validera());
    }

    [Fact]
    public void Over_200_tecken_ar_ogiltigt()
    {
        Assert.NotNull(new MeddelandeRequest(new string('a', 201)).Validera());
    }

    [Fact]
    public void Exakt_200_tecken_ar_giltigt()
    {
        Assert.Null(new MeddelandeRequest(new string('a', 200)).Validera());
    }
}
