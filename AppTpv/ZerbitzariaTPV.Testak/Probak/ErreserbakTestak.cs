// ============================================================
//  Mahai-erreserben testak (RESERVA_*, MESAS_LISTA)
// ============================================================
using System.Text.Json;

namespace ZerbitzariaTPV.Testak.Probak;

public class ErreserbakTestak : DatuBaseaTesta
{
    private static JsonElement LehenMahai(ErabiltzaileSaioa saioa)
        => Laguntzailea.Mahaiak(saioa).EnumerateArray().First();

    private static int ErreserbaSortu(
        ErabiltzaileSaioa saioa,
        int mahaiId,
        string data,
        string txanda = "bazkaria",
        int pertsonak = 2)
    {
        var emaitza = Laguntzailea.Exekutatu(saioa, "RESERVA_CREAR", new
        {
            mahaiId,
            data,
            txanda,
            pertsonaKopurua = pertsonak,
            bezeroIzena = "Bezero Proba",
            oharrak = "ohar bat"
        });

        Assert.True(emaitza.Arrakasta, emaitza.Errorea);
        return Laguntzailea.Json(emaitza.Datuak).GetProperty("erreserbaId").GetInt32();
    }

    [Fact]
    public void Mahaiak_zerrendatu_daitezke_egoerarekin()
    {
        var saioa = Laguntzailea.ErabiltzaileBerria();

        var mahaiak = Laguntzailea.Mahaiak(saioa);

        Assert.Equal(7, mahaiak.GetArrayLength());
        foreach (var mahaia in mahaiak.EnumerateArray())
        {
            Assert.True(mahaia.GetProperty("id").GetInt32() > 0);
            Assert.Contains(mahaia.GetProperty("egoera").GetString(),
                new[] { "librea", "erreserbatuta", "okupatuta" });
        }
    }

    [Fact]
    public void Erreserba_berria_sortzen_da()
    {
        var saioa = Laguntzailea.ErabiltzaileBerria();
        var mahaia = LehenMahai(saioa);
        var data = Laguntzailea.DataBakarra();

        var id = ErreserbaSortu(
            saioa,
            mahaia.GetProperty("id").GetInt32(),
            data,
            pertsonak: 2);

        Assert.True(id > 0);

        var erreserbak = Laguntzailea.ExekutatuEtaJson(saioa, "RESERVA_LISTA", new { data })
            .GetProperty("erreserbak");

        Assert.Contains(erreserbak.EnumerateArray(),
            r => r.GetProperty("erreserbaId").GetInt32() == id);
    }

    [Fact]
    public void Data_gabeko_erreserba_onartzen_da()
    {
        var saioa = Laguntzailea.ErabiltzaileBerria();
        var mahaia = LehenMahai(saioa);

        var emaitza = Laguntzailea.Exekutatu(saioa, "RESERVA_CREAR", new
        {
            mahaiId = mahaia.GetProperty("id").GetInt32(),
            txanda = "afaria",
            pertsonaKopurua = 2,
            bezeroIzena = "Data Gabekoa"
        });

        Assert.True(emaitza.Arrakasta, emaitza.Errorea);
    }

    [Fact]
    public void Mahaia_baino_pertsona_gehiago_ez_dira_onartzen()
    {
        var saioa = Laguntzailea.ErabiltzaileBerria();
        var mahaia = LehenMahai(saioa);
        var edukiera = mahaia.GetProperty("edukiera").GetInt32();

        var emaitza = Laguntzailea.Exekutatu(saioa, "RESERVA_CREAR", new
        {
            mahaiId = mahaia.GetProperty("id").GetInt32(),
            data = Laguntzailea.DataBakarra(),
            txanda = "bazkaria",
            pertsonaKopurua = edukiera + 1,
            bezeroIzena = "Pertsona Gehiegi"
        });

        Assert.False(emaitza.Arrakasta);
        Assert.Contains("gehienez", emaitza.Errorea);
    }

    [Fact]
    public void Txanda_baliogabea_duen_erreserba_ez_da_sortzen()
    {
        var saioa = Laguntzailea.ErabiltzaileBerria();
        var mahaia = LehenMahai(saioa);

        var emaitza = Laguntzailea.Exekutatu(saioa, "RESERVA_CREAR", new
        {
            mahaiId = mahaia.GetProperty("id").GetInt32(),
            data = Laguntzailea.DataBakarra(),
            txanda = "gauerdia",
            pertsonaKopurua = 2,
            bezeroIzena = "Txanda Txarra"
        });

        Assert.False(emaitza.Arrakasta);
        Assert.Contains("bazkaria", emaitza.Errorea);
    }

    [Fact]
    public void Data_formatua_egiaztatzen_da()
    {
        var saioa = Laguntzailea.ErabiltzaileBerria();
        var mahaia = LehenMahai(saioa);

        var emaitza = Laguntzailea.Exekutatu(saioa, "RESERVA_CREAR", new
        {
            mahaiId = mahaia.GetProperty("id").GetInt32(),
            data = "30/11/2026",
            txanda = "bazkaria",
            pertsonaKopurua = 2,
            bezeroIzena = "Data Txarra"
        });

        Assert.False(emaitza.Arrakasta);
        Assert.Contains("YYYY-MM-DD", emaitza.Errorea);
    }

    [Fact]
    public void Bezero_izenik_gabeko_erreserba_ez_da_sortzen()
    {
        var saioa = Laguntzailea.ErabiltzaileBerria();
        var mahaia = LehenMahai(saioa);

        var emaitza = Laguntzailea.Exekutatu(saioa, "RESERVA_CREAR", new
        {
            mahaiId = mahaia.GetProperty("id").GetInt32(),
            data = Laguntzailea.DataBakarra(),
            txanda = "bazkaria",
            pertsonaKopurua = 2,
            bezeroIzena = ""
        });

        Assert.False(emaitza.Arrakasta);
        Assert.Contains("Bezeroaren izena", emaitza.Errorea);
    }

    [Fact]
    public void Mahai_bererako_erreserba_bikoitza_ez_da_onartzen()
    {
        var saioa = Laguntzailea.ErabiltzaileBerria();
        var mahaia = LehenMahai(saioa);
        var mahaiId = mahaia.GetProperty("id").GetInt32();
        var data = Laguntzailea.DataBakarra();

        ErreserbaSortu(saioa, mahaiId, data, "bazkaria", 2);

        var emaitza = Laguntzailea.Exekutatu(saioa, "RESERVA_CREAR", new
        {
            mahaiId,
            data,
            txanda = "bazkaria",
            pertsonaKopurua = 2,
            bezeroIzena = "Bikoiztua"
        });

        Assert.False(emaitza.Arrakasta);
        Assert.Contains("erreserbatuta", emaitza.Errorea);
    }

    [Fact]
    public void Bazkaria_eta_afaria_batera_onartzen_dira()
    {
        var saioa = Laguntzailea.ErabiltzaileBerria();
        var mahaia = LehenMahai(saioa);
        var mahaiId = mahaia.GetProperty("id").GetInt32();
        var data = Laguntzailea.DataBakarra();

        ErreserbaSortu(saioa, mahaiId, data, "bazkaria", 2);

        var emaitza = Laguntzailea.Exekutatu(saioa, "RESERVA_CREAR", new
        {
            mahaiId,
            data,
            txanda = "afaria",
            pertsonaKopurua = 2,
            bezeroIzena = "Afaria"
        });

        Assert.True(emaitza.Arrakasta, emaitza.Errorea);
    }

    [Fact]
    public void Beste_erabiltzaile_baten_erreserba_ez_da_aldatzen()
    {
        var jabea = Laguntzailea.ErabiltzaileBerria();
        var beste = Laguntzailea.ErabiltzaileBerria();
        var mahaia = LehenMahai(jabea);
        var id = ErreserbaSortu(jabea, mahaia.GetProperty("id").GetInt32(), Laguntzailea.DataBakarra());

        var emaitza = Laguntzailea.Exekutatu(beste, "RESERVA_MODIFICAR", new
        {
            erreserbaId = id,
            pertsonaKopurua = 3
        });

        Assert.False(emaitza.Arrakasta);
        Assert.Contains("Zure erreserbak", emaitza.Errorea);
    }

    [Fact]
    public void Jabeak_bere_erreserba_aldatu_eta_bertan_behera_utzi_dezake()
    {
        var jabea = Laguntzailea.ErabiltzaileBerria();
        var mahaia = LehenMahai(jabea);
        var id = ErreserbaSortu(jabea, mahaia.GetProperty("id").GetInt32(), Laguntzailea.DataBakarra());

        var aldaketa = Laguntzailea.Exekutatu(jabea, "RESERVA_MODIFICAR", new
        {
            erreserbaId = id,
            pertsonaKopurua = 3,
            oharrak = "aldatuta"
        });
        Assert.True(aldaketa.Arrakasta, aldaketa.Errorea);

        var ezabaketa = Laguntzailea.Exekutatu(jabea, "RESERVA_BORRAR", new { erreserbaId = id });
        Assert.True(ezabaketa.Arrakasta, ezabaketa.Errorea);
    }

    [Fact]
    public void Adminak_beste_erabiltzaile_baten_erreserba_ezaba_dezake()
    {
        var jabea = Laguntzailea.ErabiltzaileBerria();
        var admin = Laguntzailea.AdminSaioa();
        var mahaia = LehenMahai(jabea);
        var id = ErreserbaSortu(jabea, mahaia.GetProperty("id").GetInt32(), Laguntzailea.DataBakarra());

        var emaitza = Laguntzailea.Exekutatu(admin, "RESERVA_BORRAR", new { erreserbaId = id });

        Assert.True(emaitza.Arrakasta, emaitza.Errorea);
    }

    [Fact]
    public void Bertan_behera_utsitako_erreserba_ez_da_berriro_aurkitzen()
    {
        var jabea = Laguntzailea.ErabiltzaileBerria();
        var mahaia = LehenMahai(jabea);
        var id = ErreserbaSortu(jabea, mahaia.GetProperty("id").GetInt32(), Laguntzailea.DataBakarra());

        Laguntzailea.Exekutatu(jabea, "RESERVA_BORRAR", new { erreserbaId = id });

        var emaitza = Laguntzailea.Exekutatu(jabea, "RESERVA_MODIFICAR", new
        {
            erreserbaId = id,
            pertsonaKopurua = 4
        });

        Assert.False(emaitza.Arrakasta);
        Assert.Contains("Ez da erreserba aurkitu", emaitza.Errorea);
    }
}
