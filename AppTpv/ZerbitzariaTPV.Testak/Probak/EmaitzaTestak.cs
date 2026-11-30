// ============================================================
//  Eragiketa baten emaitzaren testak
// ============================================================
using ZerbitzariaTPV.Zerbitzuak;

namespace ZerbitzariaTPV.Testak.Probak;

public class EmaitzaTestak
{
    [Fact]
    public void Ondo_emaitzak_arrakasta_eta_datuak_gordetzen_ditu()
    {
        var datuak = new { mezua = "ondo" };

        var emaitza = Emaitza.Ondo(datuak);

        Assert.True(emaitza.Arrakasta);
        Assert.Same(datuak, emaitza.Datuak);
        Assert.Null(emaitza.Errorea);
    }

    [Fact]
    public void Ondo_emaitza_daturik_gabe_ere_baliozkoa_da()
    {
        var emaitza = Emaitza.Ondo();

        Assert.True(emaitza.Arrakasta);
        Assert.Null(emaitza.Datuak);
        Assert.Null(emaitza.Errorea);
    }

    [Fact]
    public void Txar_emaitzak_errorea_gordetzen_du_eta_datuak_null_dira()
    {
        var emaitza = Emaitza.Txar("zerbait gaizki joan da");

        Assert.False(emaitza.Arrakasta);
        Assert.Equal("zerbait gaizki joan da", emaitza.Errorea);
        Assert.Null(emaitza.Datuak);
    }
}
