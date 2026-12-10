// ============================================================
//  AppTpv — testen laguntzaileak
//
//  Datu-basea behin prestatzen du (SQLite fitxategia ezabatu eta
//  eskema berriro sortu) eta eragiketa-deien inguruko utilitateak
//  eskaintzen ditu, testak labur eta irakurgarri izan daitezen.
// ============================================================
using System.Text.Json;

using ZerbitzariaTPV.Datuak;
using ZerbitzariaTPV.Zerbitzuak;

namespace ZerbitzariaTPV.Testak.Probak;

internal static class Laguntzailea
{
    private static readonly object HasieratzeBlokeoa = new();
    private static bool _datuBaseaPrest;

    /// <summary>
    /// Test-saio osoan zehar datu-basea behin bakarrik prestatzen du.
    /// Fitxategia ezabatzen da exekuzio bakoitza egoera ezagun batetik hasteko.
    /// </summary>
    public static void DatuBaseaPrestatu()
    {
        lock (HasieratzeBlokeoa)
        {
            if (_datuBaseaPrest) return;

            Ezabatu(DatuBasea.BDRuta);
            Ezabatu(DatuBasea.BDRuta + "-wal");
            Ezabatu(DatuBasea.BDRuta + "-shm");

            DatuBasea.Hasi();
            _datuBaseaPrest = true;
        }
    }

    private static void Ezabatu(string bidea)
    {
        if (File.Exists(bidea)) File.Delete(bidea);
    }

    /// <summary>Objektu bat JSON elementu bihurtzen du (kopia independentea).</summary>
    public static JsonElement Json(object? datuak = null)
    {
        var testua = JsonSerializer.Serialize(datuak ?? new Dictionary<string, object?>());
        using var dokumentua = JsonDocument.Parse(testua);
        return dokumentua.RootElement.Clone();
    }

    /// <summary>Eragiketa bat exekutatzen du eta emaitza gordina itzultzen du.</summary>
    public static Emaitza Exekutatu(
        ErabiltzaileSaioa? saioa,
        string ekintza,
        object? datuak = null)
        => EragiketaKudeatzailea.Exekutatu(saioa, ekintza, Json(datuak));

    /// <summary>Arrakastatsua den eragiketa baten datuak JSON elementu gisa.</summary>
    public static JsonElement ExekutatuEtaJson(
        ErabiltzaileSaioa? saioa,
        string ekintza,
        object? datuak = null)
    {
        var emaitza = Exekutatu(saioa, ekintza, datuak);
        Assert.True(emaitza.Arrakasta, emaitza.Errorea);
        return Json(emaitza.Datuak);
    }

    /// <summary>Saio bat hasten du eta tokenarekin lotutako erabiltzailea itzultzen du.</summary>
    public static ErabiltzaileSaioa SaioaHasi(string erabiltzailea, string pasahitza)
    {
        var emaitza = Exekutatu(null, "LOGIN", new
        {
            erabiltzailea,
            pasahitza
        });
        Assert.True(emaitza.Arrakasta, emaitza.Errorea);

        var tokena = Json(emaitza.Datuak).GetProperty("token").GetString();
        Assert.False(string.IsNullOrWhiteSpace(tokena));

        var saioa = Saioak.Lortu(tokena);
        Assert.NotNull(saioa);
        return saioa!;
    }

    /// <summary>Admin saio erreal bat itzultzen du (hasierako admin erabiltzailea).</summary>
    public static ErabiltzaileSaioa AdminSaioa()
        => SaioaHasi("admin", "admin123");

    /// <summary>Erabiltzaile bakarra sortu eta harekin saioa hasten du.</summary>
    public static ErabiltzaileSaioa ErabiltzaileBerria(string rola = "usuario", string pasahitza = "1234")
    {
        var admin = AdminSaioa();
        var erabiltzailea = "test." + Guid.NewGuid().ToString("N")[..12];

        var emaitza = Exekutatu(admin, "USUARIO_CREAR", new
        {
            erabiltzailea,
            pasahitza,
            izena = "Test Erabiltzailea",
            rola
        });
        Assert.True(emaitza.Arrakasta, emaitza.Errorea);

        return SaioaHasi(erabiltzailea, pasahitza);
    }

    /// <summary>Produktu bakarra sortu eta bere IDa, izena eta prezioa itzultzen ditu.</summary>
    public static (int Id, string Izena, double Prezioa) ProduktuaSortu(
        ErabiltzaileSaioa admin,
        int izakinak = 10,
        double prezioa = 2.5)
    {
        var izena = "Test produktua " + Guid.NewGuid().ToString("N")[..10];

        var emaitza = Exekutatu(admin, "PRODUCTO_AGREGAR", new
        {
            izena,
            prezioa,
            izakinak,
            osagaiak = "osagai bat, bestea",
            kategoria = "testak"
        });
        Assert.True(emaitza.Arrakasta, emaitza.Errorea);

        foreach (var produktua in Produktuak(admin).EnumerateArray())
        {
            if (produktua.GetProperty("izena").GetString() == izena)
            {
                return (
                    produktua.GetProperty("id").GetInt32(),
                    izena,
                    produktua.GetProperty("prezioa").GetDouble());
            }
        }

        throw new Xunit.Sdk.XunitException($"Sortutako produktua ez da zerrendan agertu: {izena}");
    }

    /// <summary>Karta osoa JSON array gisa itzultzen du.</summary>
    public static JsonElement Produktuak(ErabiltzaileSaioa? saioa = null)
        => ExekutatuEtaJson(saioa, "PRODUCTOS_LISTA").GetProperty("produktuak");

    /// <summary>Mahaiak JSON array gisa itzultzen ditu.</summary>
    public static JsonElement Mahaiak(ErabiltzaileSaioa saioa, string? data = null)
        => ExekutatuEtaJson(saioa, "MESAS_LISTA", new { data })
            .GetProperty("mahaiak");

    /// <summary>Produktu baten izakinak karta osoa irakurriz.</summary>
    public static int Izakinak(ErabiltzaileSaioa saioa, int produktuId)
    {
        foreach (var produktua in Produktuak(saioa).EnumerateArray())
        {
            if (produktua.GetProperty("id").GetInt32() == produktuId)
                return produktua.GetProperty("izakinak").GetInt32();
        }

        throw new Xunit.Sdk.XunitException($"Produktua ez da aurkitu: {produktuId}");
    }

    /// <summary>Eskaera ireki berri bat sortu eta bere IDa itzultzen du.</summary>
    public static int EskaeraIreki(ErabiltzaileSaioa saioa)
        => ExekutatuEtaJson(saioa, "PEDIDO_ABRIR")
            .GetProperty("eskaeraId").GetInt32();

    /// <summary>Data bakarra sortzen du erreserben talkak ekiditeko.</summary>
    public static string DataBakarra()
        => DateTime.Today.AddDays(1000 + Random.Shared.Next(0, 5000))
            .ToString("yyyy-MM-dd");
}
