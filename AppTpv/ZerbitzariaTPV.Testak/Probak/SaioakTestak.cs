// ============================================================
//  Saio aktiboen testak (tokenak eta rol-informazioa)
// ============================================================
using ZerbitzariaTPV.Zerbitzuak;

namespace ZerbitzariaTPV.Testak.Probak;

public class SaioakTestak
{
    private static ErabiltzaileSaioa SaioAdibidea(string rola = "usuario")
        => new(1, "erabiltzailea", "Erabiltzaile Adibidea", rola);

    [Fact]
    public void Sortutako_tokena_ez_da_hutsa_eta_saioa_berreskuratzen_da()
    {
        var sortua = SaioAdibidea();

        var tokena = Saioak.Sortu(sortua);

        Assert.False(string.IsNullOrWhiteSpace(tokena));
        Assert.Equal(32, tokena.Length);
        Assert.Equal(sortua, Saioak.Lortu(tokena));
    }

    [Fact]
    public void Token_bakoitzak_saio_desberdina_ematen_du()
    {
        var lehena = SaioAdibidea("admin");
        var bigarrena = SaioAdibidea("usuario");

        var token1 = Saioak.Sortu(lehena);
        var token2 = Saioak.Sortu(bigarrena);

        Assert.NotEqual(token1, token2);
        Assert.Equal("admin", Saioak.Lortu(token1)!.Rola);
        Assert.Equal("usuario", Saioak.Lortu(token2)!.Rola);
    }

    [Fact]
    public void Itxitako_saioa_ez_da_berreskuratzen()
    {
        var tokena = Saioak.Sortu(SaioAdibidea());
        var hasierakoKopurua = Saioak.Guztira;

        Saioak.Itxi(tokena);

        Assert.Null(Saioak.Lortu(tokena));
        Assert.Equal(hasierakoKopurua - 1, Saioak.Guztira);
    }

    [Fact]
    public void Token_ezezaguna_eta_null_seguruak_dira()
    {
        Assert.Null(Saioak.Lortu(null));
        Assert.Null(Saioak.Lortu("ez-dagoen-tokena"));
    }

    [Fact]
    public void Itxi_null_eta_token_ezezagunarekin_ez_du_eraginik()
    {
        var hasierakoKopurua = Saioak.Guztira;

        Saioak.Itxi(null);
        Saioak.Itxi("ez-dagoen-tokena");

        Assert.Equal(hasierakoKopurua, Saioak.Guztira);
    }

    [Fact]
    public void Saio_kopurua_handitu_eta_txikitu_egiten_da()
    {
        var hasierakoKopurua = Saioak.Guztira;

        var tokena = Saioak.Sortu(SaioAdibidea());
        Assert.Equal(hasierakoKopurua + 1, Saioak.Guztira);

        Saioak.Itxi(tokena);
        Assert.Equal(hasierakoKopurua, Saioak.Guztira);
    }
}
