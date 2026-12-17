using Servicelogg.Api.Features.Problems;

namespace Servicelogg.UnitTests;

[Trait("Story", "US-2.1")]
public class NyttProblemRequestTests
{
    [Fact]
    public void Utan_kategori_ar_ogiltigt()
    {
        var request = new NyttProblemRequest(null, "Hytt 7312", "Hog", "Duschen läcker");

        Assert.True(request.Validera().ContainsKey("kategori"));
    }

    [Fact]
    public void Utan_plats_svarighetsgrad_och_beskrivning_ar_ogiltigt()
    {
        var fel = new NyttProblemRequest("Hytt", " ", null, "").Validera();

        Assert.Equal(["beskrivning", "plats", "svarighetsgrad"], fel.Keys.Order());
    }

    [Theory]
    [InlineData("Sakerhet")]
    [InlineData("99")]
    public void Kategori_som_inte_finns_ar_ogiltig(string kategori)
    {
        var request = new NyttProblemRequest(kategori, "Bildäck", "Hog", "Text");

        Assert.True(request.Validera().ContainsKey("kategori"));
    }
}
