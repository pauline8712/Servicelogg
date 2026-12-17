using Servicelogg.Api.Features.Problems;

namespace Servicelogg.UnitTests;

[Trait("Story", "US-3.3")]
public class StangRequestTests
{
    [Fact]
    public void Utan_vad_som_gjordes_ar_ogiltigt()
    {
        var request = new StangRequest("Atgardad", "   ");

        Assert.Equal("Skriv kort vad som gjordes", request.Validera());
    }

    [Fact]
    public void Utan_status_ar_ogiltigt()
    {
        var request = new StangRequest(null, "Bytte duschmunstycke");

        Assert.Equal("Välj Åtgärdad eller Kan inte åtgärdas ombord", request.Validera());
    }

    [Fact]
    public void Status_Oppen_ar_ogiltigt()
    {
        var request = new StangRequest("Oppen", "Bytte duschmunstycke");

        Assert.NotNull(request.Validera());
    }

    [Fact]
    public void Ratt_ifyllt_ar_giltigt()
    {
        var request = new StangRequest("KanInteAtgardasOmbord", "Kräver reservdel från land");

        Assert.Null(request.Validera());
    }
}
