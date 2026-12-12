// ============================================================
//  Kontsumizioen testak (PEDIDO_*, TICKET_OBTENER, izakinak)
// ============================================================
using System.Text.Json;

namespace ZerbitzariaTPV.Testak.Probak;

public class EskaerakTestak : DatuBaseaTesta
{
    private static void LerroaGehitu(ErabiltzaileSaioa saioa, int eskaeraId, int produktuId, int kopurua)
    {
        var emaitza = Laguntzailea.Exekutatu(saioa, "PEDIDO_AGREGAR_LINEA", new
        {
            eskaeraId,
            produktuId,
            kopurua
        });
        Assert.True(emaitza.Arrakasta, emaitza.Errorea);
    }

    [Fact]
    public void Eskaera_ireki_eta_berriz_ireki_ezin_da()
    {
        var saioa = Laguntzailea.ErabiltzaileBerria();

        var id = Laguntzailea.EskaeraIreki(saioa);

        var berriro = Laguntzailea.Exekutatu(saioa, "PEDIDO_ABRIR");
        Assert.False(berriro.Arrakasta);
        Assert.Contains($"{id} zenbakiko eskaera irekita", berriro.Errorea);
    }

    [Fact]
    public void Eskaera_hutsa_ez_da_baieztatzen()
    {
        var saioa = Laguntzailea.ErabiltzaileBerria();
        var eskaeraId = Laguntzailea.EskaeraIreki(saioa);

        var emaitza = Laguntzailea.Exekutatu(saioa, "PEDIDO_CONFIRMAR", new { eskaeraId });

        Assert.False(emaitza.Arrakasta);
        Assert.Contains("Eskaera hutsik dago", emaitza.Errorea);
    }

    [Fact]
    public void Lerroa_gehitzean_prezioa_eta_totala_kalkulatzen_dira()
    {
        var admin = Laguntzailea.AdminSaioa();
        var saioa = Laguntzailea.ErabiltzaileBerria();
        var (produktuId, _, prezioa) = Laguntzailea.ProduktuaSortu(admin, izakinak: 10, prezioa: 2.5);
        var eskaeraId = Laguntzailea.EskaeraIreki(saioa);

        LerroaGehitu(saioa, eskaeraId, produktuId, 2);

        var txartela = Laguntzailea.ExekutatuEtaJson(saioa, "TICKET_OBTENER", new { eskaeraId })
            .GetProperty("txartela");

        Assert.Equal(2 * prezioa, txartela.GetProperty("guztira").GetDouble(), 2);
        Assert.Equal(1, txartela.GetProperty("lerroak").GetArrayLength());
        Assert.Equal(prezioa,
            txartela.GetProperty("lerroak")[0].GetProperty("prezioUnitarioa").GetDouble(), 2);
    }

    [Fact]
    public void Izakinak_baino_kopuru_gehiago_ez_da_gehitzen()
    {
        var admin = Laguntzailea.AdminSaioa();
        var saioa = Laguntzailea.ErabiltzaileBerria();
        var (produktuId, _, _) = Laguntzailea.ProduktuaSortu(admin, izakinak: 1);
        var eskaeraId = Laguntzailea.EskaeraIreki(saioa);

        var emaitza = Laguntzailea.Exekutatu(saioa, "PEDIDO_AGREGAR_LINEA", new
        {
            eskaeraId,
            produktuId,
            kopurua = 2
        });

        Assert.False(emaitza.Arrakasta);
        Assert.Contains("Ez dago nahikoa izakin", emaitza.Errorea);
    }

    [Fact]
    public void Lerro_gehiketak_metatuta_egiaztatzen_dira()
    {
        var admin = Laguntzailea.AdminSaioa();
        var saioa = Laguntzailea.ErabiltzaileBerria();
        var (produktuId, _, _) = Laguntzailea.ProduktuaSortu(admin, izakinak: 3);
        var eskaeraId = Laguntzailea.EskaeraIreki(saioa);

        LerroaGehitu(saioa, eskaeraId, produktuId, 2);

        var emaitza = Laguntzailea.Exekutatu(saioa, "PEDIDO_AGREGAR_LINEA", new
        {
            eskaeraId,
            produktuId,
            kopurua = 2
        });

        Assert.False(emaitza.Arrakasta);
        Assert.Contains("Ez dago nahikoa izakin", emaitza.Errorea);
    }

    [Fact]
    public void Baieztatzean_izakinak_murrizten_dira_eta_eskaera_kobratu_egiten_da()
    {
        var admin = Laguntzailea.AdminSaioa();
        var saioa = Laguntzailea.ErabiltzaileBerria();
        var (produktuId, _, prezioa) = Laguntzailea.ProduktuaSortu(admin, izakinak: 10, prezioa: 2.5);
        var eskaeraId = Laguntzailea.EskaeraIreki(saioa);
        LerroaGehitu(saioa, eskaeraId, produktuId, 2);

        var baieztapena = Laguntzailea.ExekutatuEtaJson(saioa, "PEDIDO_CONFIRMAR", new { eskaeraId });

        Assert.Equal(8, Laguntzailea.Izakinak(admin, produktuId));
        Assert.Equal(2 * prezioa, baieztapena.GetProperty("guztira").GetDouble(), 2);

        var txartela = Laguntzailea.ExekutatuEtaJson(admin, "TICKET_OBTENER", new { eskaeraId })
            .GetProperty("txartela");
        Assert.Equal("cobrada", txartela.GetProperty("egoera").GetString());
    }

    [Fact]
    public void Behin_kobratutako_eskaera_ez_da_berriro_baieztatzen()
    {
        var admin = Laguntzailea.AdminSaioa();
        var saioa = Laguntzailea.ErabiltzaileBerria();
        var (produktuId, _, _) = Laguntzailea.ProduktuaSortu(admin, izakinak: 5);
        var eskaeraId = Laguntzailea.EskaeraIreki(saioa);
        LerroaGehitu(saioa, eskaeraId, produktuId, 1);

        Assert.True(Laguntzailea.Exekutatu(saioa, "PEDIDO_CONFIRMAR", new { eskaeraId }).Arrakasta);
        var emaitza = Laguntzailea.Exekutatu(saioa, "PEDIDO_CONFIRMAR", new { eskaeraId });

        Assert.False(emaitza.Arrakasta);
        Assert.Contains("ez dago irekita", emaitza.Errorea);
        Assert.Equal(4, Laguntzailea.Izakinak(admin, produktuId));
    }

    [Fact]
    public void Eskaera_bertan_behera_utz_datiteke()
    {
        var admin = Laguntzailea.AdminSaioa();
        var saioa = Laguntzailea.ErabiltzaileBerria();
        var (produktuId, _, _) = Laguntzailea.ProduktuaSortu(admin, izakinak: 5);
        var eskaeraId = Laguntzailea.EskaeraIreki(saioa);
        LerroaGehitu(saioa, eskaeraId, produktuId, 1);

        var emaitza = Laguntzailea.Exekutatu(saioa, "PEDIDO_CANCELAR", new { eskaeraId });
        Assert.True(emaitza.Arrakasta, emaitza.Errorea);

        var berriro = Laguntzailea.Exekutatu(saioa, "PEDIDO_CONFIRMAR", new { eskaeraId });
        Assert.False(berriro.Arrakasta);
        Assert.Contains("ez dago irekita", berriro.Errorea);
        Assert.Equal(5, Laguntzailea.Izakinak(admin, produktuId));
    }

    [Fact]
    public void Bertan_behera_utsitako_eskaerari_ez_zaio_lerrorik_gehitzen()
    {
        var admin = Laguntzailea.AdminSaioa();
        var saioa = Laguntzailea.ErabiltzaileBerria();
        var (produktuId, _, _) = Laguntzailea.ProduktuaSortu(admin, izakinak: 5);
        var eskaeraId = Laguntzailea.EskaeraIreki(saioa);
        LerroaGehitu(saioa, eskaeraId, produktuId, 1);
        Laguntzailea.Exekutatu(saioa, "PEDIDO_CANCELAR", new { eskaeraId });

        var emaitza = Laguntzailea.Exekutatu(saioa, "PEDIDO_AGREGAR_LINEA", new
        {
            eskaeraId,
            produktuId,
            kopurua = 1
        });

        Assert.False(emaitza.Arrakasta);
        Assert.Contains("Ez da eskaera aurkitu", emaitza.Errorea);
    }

    [Fact]
    public void Beste_erabiltzaile_baten_eskaeran_ez_da_lerrorik_gehitzen()
    {
        var admin = Laguntzailea.AdminSaioa();
        var jabea = Laguntzailea.ErabiltzaileBerria();
        var beste = Laguntzailea.ErabiltzaileBerria();
        var (produktuId, _, _) = Laguntzailea.ProduktuaSortu(admin, izakinak: 5);
        var eskaeraId = Laguntzailea.EskaeraIreki(jabea);

        var emaitza = Laguntzailea.Exekutatu(beste, "PEDIDO_AGREGAR_LINEA", new
        {
            eskaeraId,
            produktuId,
            kopurua = 1
        });

        Assert.False(emaitza.Arrakasta);
        Assert.Contains("ez da zurea", emaitza.Errorea);
    }

    [Fact]
    public void Beste_erabiltzaile_batek_ez_du_txartela_ikusten()
    {
        var admin = Laguntzailea.AdminSaioa();
        var jabea = Laguntzailea.ErabiltzaileBerria();
        var beste = Laguntzailea.ErabiltzaileBerria();
        var (produktuId, _, _) = Laguntzailea.ProduktuaSortu(admin, izakinak: 5);
        var eskaeraId = Laguntzailea.EskaeraIreki(jabea);
        LerroaGehitu(jabea, eskaeraId, produktuId, 1);

        var emaitza = Laguntzailea.Exekutatu(beste, "TICKET_OBTENER", new { eskaeraId });
        Assert.False(emaitza.Arrakasta);
        Assert.Contains("ez da zurea", emaitza.Errorea);

        var emaitzaAdmin = Laguntzailea.Exekutatu(admin, "TICKET_OBTENER", new { eskaeraId });
        Assert.True(emaitzaAdmin.Arrakasta, emaitzaAdmin.Errorea);
    }

    [Fact]
    public void Eskaera_irekia_berreskuratzen_da_saioa_itxi_ondoren()
    {
        var admin = Laguntzailea.AdminSaioa();
        var saioa = Laguntzailea.ErabiltzaileBerria();
        var (produktuId, _, _) = Laguntzailea.ProduktuaSortu(admin, izakinak: 5);
        var eskaeraId = Laguntzailea.EskaeraIreki(saioa);
        LerroaGehitu(saioa, eskaeraId, produktuId, 2);

        var datuak = Laguntzailea.ExekutatuEtaJson(saioa, "PEDIDO_REKUPERATU");

        Assert.Equal(eskaeraId, datuak.GetProperty("eskaeraId").GetInt32());
        Assert.Equal(1, datuak.GetProperty("lerroak").GetArrayLength());
        Assert.Equal(2, datuak.GetProperty("lerroak")[0].GetProperty("kopurua").GetInt32());
    }

    [Fact]
    public void Eskaera_irekirik_ez_badago_berreskuratzeak_zerrenda_hutsa_ematen_du()
    {
        var saioa = Laguntzailea.ErabiltzaileBerria();

        var datuak = Laguntzailea.ExekutatuEtaJson(saioa, "PEDIDO_REKUPERATU");

        Assert.Equal(0, datuak.GetProperty("eskaeraId").GetInt32());
        Assert.Equal(0, datuak.GetProperty("lerroak").GetArrayLength());
    }

    [Fact]
    public void Kobratutako_eskaera_ez_da_berreskuratzen()
    {
        var admin = Laguntzailea.AdminSaioa();
        var saioa = Laguntzailea.ErabiltzaileBerria();
        var (produktuId, _, _) = Laguntzailea.ProduktuaSortu(admin, izakinak: 5);
        var eskaeraId = Laguntzailea.EskaeraIreki(saioa);
        LerroaGehitu(saioa, eskaeraId, produktuId, 1);
        Laguntzailea.Exekutatu(saioa, "PEDIDO_CONFIRMAR", new { eskaeraId });

        var emaitza = Laguntzailea.Exekutatu(saioa, "PEDIDO_REKUPERATU", new { eskaeraId });

        Assert.False(emaitza.Arrakasta);
        Assert.Contains("ez dago irekita", emaitza.Errorea);
    }

    [Fact]
    public void Eskaera_mahai_bati_esleitu_eta_mapak_okupatuta_erakusten_du()
    {
        var saioa = Laguntzailea.ErabiltzaileBerria();
        var eskaeraId = Laguntzailea.EskaeraIreki(saioa);
        var mahaia = Laguntzailea.Mahaiak(saioa).EnumerateArray().First();
        var mahaiId = mahaia.GetProperty("id").GetInt32();

        var emaitza = Laguntzailea.Exekutatu(saioa, "PEDIDO_MAHAIA_ESLEITU", new
        {
            eskaeraId,
            mahaiId
        });
        Assert.True(emaitza.Arrakasta, emaitza.Errorea);

        var mahaiaMapan = Laguntzailea.Mahaiak(saioa)
            .EnumerateArray()
            .Single(m => m.GetProperty("id").GetInt32() == mahaiId);

        Assert.Equal("okupatuta", mahaiaMapan.GetProperty("egoera").GetString());
        Assert.Equal(eskaeraId, mahaiaMapan.GetProperty("eskaeraId").GetInt32());
    }

    [Fact]
    public void Ez_dagoen_mahai_bat_ez_da_esleitzen()
    {
        var saioa = Laguntzailea.ErabiltzaileBerria();
        var eskaeraId = Laguntzailea.EskaeraIreki(saioa);

        var emaitza = Laguntzailea.Exekutatu(saioa, "PEDIDO_MAHAIA_ESLEITU", new
        {
            eskaeraId,
            mahaiId = 999_999
        });

        Assert.False(emaitza.Arrakasta);
        Assert.Contains("Mahaia ez da aurkitu", emaitza.Errorea);
    }

    [Fact]
    public async Task Aldi_bereko_bi_erosketek_ez_dute_izakinik_galtzen()
    {
        var admin = Laguntzailea.AdminSaioa();
        var (produktuId, _, _) = Laguntzailea.ProduktuaSortu(admin, izakinak: 1);

        var lehena = Laguntzailea.ErabiltzaileBerria();
        var bigarrena = Laguntzailea.ErabiltzaileBerria();
        var eskaera1 = Laguntzailea.EskaeraIreki(lehena);
        var eskaera2 = Laguntzailea.EskaeraIreki(bigarrena);
        LerroaGehitu(lehena, eskaera1, produktuId, 1);
        LerroaGehitu(bigarrena, eskaera2, produktuId, 1);

        var emaitzak = await Task.WhenAll(
            Task.Run(() => Laguntzailea.Exekutatu(lehena, "PEDIDO_CONFIRMAR", new { eskaeraId = eskaera1 })),
            Task.Run(() => Laguntzailea.Exekutatu(bigarrena, "PEDIDO_CONFIRMAR", new { eskaeraId = eskaera2 })));

        Assert.Equal(1, emaitzak.Count(e => e.Arrakasta));
        Assert.Equal(0, Laguntzailea.Izakinak(admin, produktuId));
    }
}
