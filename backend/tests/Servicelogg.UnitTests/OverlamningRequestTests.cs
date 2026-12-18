using Servicelogg.Api.Features.Handovers;

namespace Servicelogg.UnitTests;

[Trait("Story", "US-4.1")]
public class OverlamningRequestTests
{
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Tom_kommentar_ar_ogiltig(string? text)
    {
        Assert.Equal("Skriv en kommentar till nästa skift", new OverlamningRequest(text).Validera());
    }
}
