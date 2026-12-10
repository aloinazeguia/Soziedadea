// ============================================================
//  Karta eta izakinen testak (PRODUCTO_* eta STOCK_MODIFICAR)
// ============================================================
namespace ZerbitzariaTPV.Testak.Probak;

public class ProduktuakTestak : DatuBaseaTesta
{
    [Fact]
    public void Hasierako_karta_irakurri_daiteke_saiorik_gabe()
    {
        var produktuak = Laguntzailea.Produktuak();

        Assert.True(produktuak.GetArrayLength() >= 21);
    }

    [Fact]
    public void Adminak_produktu_berria_gehitzen_du()
    {
        var admin = Laguntzailea.AdminSaioa();

        var (id, izena, prezioa) = Laguntzailea.ProduktuaSortu(admin, izakinak: 7, prezioa: 3.25);

        Assert.True(id > 0);
        Assert.Equal(3.25, prezioa, 2);
        Assert.Equal(7, Laguntzailea.Izakinak(admin, id));
    }

    [Fact]
    public void Prezio_edo_izen_gabe_produktua_ez_da_gehitzen()
    {
        var admin = Laguntzailea.AdminSaioa();

        var emaitza = Laguntzailea.Exekutatu(admin, "PRODUCTO_AGREGAR", new
        {
            izena = "",
            prezioa = 0,
            izakinak = 1
        });

        Assert.False(emaitza.Arrakasta);
        Assert.Contains("nahitaezkoak", emaitza.Errorea);
    }

    [Fact]
    public void Erabiltzaile_arruntak_ez_du_produkturik_gehitzen()
    {
        var saioa = Laguntzailea.ErabiltzaileBerria();

        var emaitza = Laguntzailea.Exekutatu(saioa, "PRODUCTO_AGREGAR", new
        {
            izena = "Baimenik gabekoa",
            prezioa = 1.0,
            izakinak = 1
        });

        Assert.False(emaitza.Arrakasta);
        Assert.Contains("administratzaileentzat", emaitza.Errorea);
    }

    [Fact]
    public void Izakinak_eguneratu_daitezke()
    {
        var admin = Laguntzailea.AdminSaioa();
        var (id, _, _) = Laguntzailea.ProduktuaSortu(admin, izakinak: 3);

        var emaitza = Laguntzailea.Exekutatu(admin, "STOCK_MODIFICAR", new
        {
            id,
            izakinak = 12
        });

        Assert.True(emaitza.Arrakasta, emaitza.Errorea);
        Assert.Equal(12, Laguntzailea.Izakinak(admin, id));
    }

    [Fact]
    public void Izakin_negatiboak_ez_dira_onartzen()
    {
        var admin = Laguntzailea.AdminSaioa();
        var (id, _, _) = Laguntzailea.ProduktuaSortu(admin, izakinak: 3);

        var emaitza = Laguntzailea.Exekutatu(admin, "STOCK_MODIFICAR", new
        {
            id,
            izakinak = -1
        });

        Assert.False(emaitza.Arrakasta);
        Assert.Contains("negatiboa", emaitza.Errorea);
    }

    [Fact]
    public void Produktua_aldatu_daiteke()
    {
        var admin = Laguntzailea.AdminSaioa();
        var (id, _, _) = Laguntzailea.ProduktuaSortu(admin, izakinak: 5, prezioa: 2.0);

        var emaitza = Laguntzailea.Exekutatu(admin, "PRODUCTO_MODIFICAR", new
        {
            id,
            izena = "Aldatutako izena",
            prezioa = 4.5,
            izakinak = 9
        });

        Assert.True(emaitza.Arrakasta, emaitza.Errorea);
        Assert.Equal(4.5, Laguntzailea.Produktuak(admin)
            .EnumerateArray()
            .Single(p => p.GetProperty("id").GetInt32() == id)
            .GetProperty("prezioa").GetDouble(), 2);
        Assert.Equal(9, Laguntzailea.Izakinak(admin, id));
    }

    [Fact]
    public void Produktua_ezabatzen_denean_desaktibatu_egiten_da()
    {
        var admin = Laguntzailea.AdminSaioa();
        var (id, _, _) = Laguntzailea.ProduktuaSortu(admin, izakinak: 5);

        var emaitza = Laguntzailea.Exekutatu(admin, "PRODUCTO_BORRAR", new { id });
        Assert.True(emaitza.Arrakasta, emaitza.Errorea);

        var produktua = Laguntzailea.Produktuak(admin)
            .EnumerateArray()
            .Single(p => p.GetProperty("id").GetInt32() == id);

        Assert.Equal(0, produktua.GetProperty("aktibo").GetInt32());
    }

    [Fact]
    public void Ez_dagoen_produktua_ez_da_ezabatzen()
    {
        var admin = Laguntzailea.AdminSaioa();

        var emaitza = Laguntzailea.Exekutatu(admin, "PRODUCTO_BORRAR", new { id = 999_999 });

        Assert.False(emaitza.Arrakasta);
        Assert.Contains("Ez da produktua aurkitu", emaitza.Errorea);
    }
}
