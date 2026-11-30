// ============================================================
//  Autentikazio eta baimen testak (LOGIN, rolak, saio falta)
// ============================================================
using ZerbitzariaTPV.Zerbitzuak;

namespace ZerbitzariaTPV.Testak.Probak;

public class AutentikazioTestak : DatuBaseaTesta
{
    [Fact]
    public void Admin_erabiltzaileak_saioa_hasten_du()
    {
        var saioa = Laguntzailea.SaioaHasi("admin", "admin123");

        Assert.Equal("admin", saioa.Rola);
        Assert.Equal("admin", saioa.ErabiltzaileIzena);
    }

    [Fact]
    public void Pasahitz_okerra_duen_erabiltzailea_ez_da_sartzen()
    {
        var emaitza = Laguntzailea.Exekutatu(null, "LOGIN", new
        {
            erabiltzailea = "admin",
            pasahitza = "okerra"
        });

        Assert.False(emaitza.Arrakasta);
        Assert.Contains("ez dira zuzenak", emaitza.Errorea);
    }

    [Fact]
    public void Ezezaguna_den_erabiltzailea_ez_da_sartzen()
    {
        var emaitza = Laguntzailea.Exekutatu(null, "LOGIN", new
        {
            erabiltzailea = "ez.dagoen.erabiltzailea",
            pasahitza = "1234"
        });

        Assert.False(emaitza.Arrakasta);
        Assert.Contains("ez dira zuzenak", emaitza.Errorea);
    }

    [Fact]
    public void Erabiltzailea_edo_pasahitza_hutsik_bada_errorea_ematen_du()
    {
        var emaitza = Laguntzailea.Exekutatu(null, "LOGIN", new
        {
            erabiltzailea = "",
            pasahitza = ""
        });

        Assert.False(emaitza.Arrakasta);
        Assert.Contains("falta da", emaitza.Errorea);
    }

    [Fact]
    public void Ekintza_ezezagunak_errorea_ematen_du()
    {
        var emaitza = Laguntzailea.Exekutatu(null, "EZ_DA_EKINTZA_BAT");

        Assert.False(emaitza.Arrakasta);
        Assert.Equal("Eskatutako ekintza ez da ezagutzen", emaitza.Errorea);
    }

    [Fact]
    public void Admin_ekintzak_saiorik_gabe_ukatzen_dira()
    {
        var emaitza = Laguntzailea.Exekutatu(null, "USUARIO_CREAR", new
        {
            erabiltzailea = "norbaitek",
            pasahitza = "1234",
            izena = "Norbait",
            rola = "usuario"
        });

        Assert.False(emaitza.Arrakasta);
        Assert.Contains("Ez dago saio aktiborik", emaitza.Errorea);
    }

    [Fact]
    public void Erabiltzaile_arruntak_ez_du_admin_ekintzarik_egin_ahal()
    {
        var saioa = Laguntzailea.ErabiltzaileBerria();

        var emaitza = Laguntzailea.Exekutatu(saioa, "USUARIO_CREAR", new
        {
            erabiltzailea = "beste.norbait",
            pasahitza = "1234",
            izena = "Beste Norbait",
            rola = "usuario"
        });

        Assert.False(emaitza.Arrakasta);
        Assert.Contains("administratzaileentzat", emaitza.Errorea);
    }

    [Fact]
    public void Erabiltzaile_arruntak_saioa_behar_du_erreserbak_ikusteko()
    {
        var emaitza = Laguntzailea.Exekutatu(null, "MESAS_LISTA");

        Assert.False(emaitza.Arrakasta);
        Assert.Contains("Ez dago saio aktiborik", emaitza.Errorea);
    }

    [Fact]
    public void Admin_erabiltzaile_berriak_sortu_ditzake_eta_haiek_sartu()
    {
        var admin = Laguntzailea.AdminSaioa();
        var erabiltzailea = "sortua." + Guid.NewGuid().ToString("N")[..10];

        var sorrera = Laguntzailea.Exekutatu(admin, "USUARIO_CREAR", new
        {
            erabiltzailea,
            pasahitza = "abcd1234",
            izena = "Sortutako Erabiltzailea",
            rola = "usuario"
        });
        Assert.True(sorrera.Arrakasta, sorrera.Errorea);

        var saioa = Laguntzailea.SaioaHasi(erabiltzailea, "abcd1234");
        Assert.Equal("usuario", saioa.Rola);
    }

    [Fact]
    public void Rola_baliogabea_duen_erabiltzailea_ez_da_sortzen()
    {
        var admin = Laguntzailea.AdminSaioa();

        var emaitza = Laguntzailea.Exekutatu(admin, "USUARIO_CREAR", new
        {
            erabiltzailea = "rol.txarra." + Guid.NewGuid().ToString("N")[..8],
            pasahitza = "1234",
            izena = "Rol Txarra",
            rola = "superadmin"
        });

        Assert.False(emaitza.Arrakasta);
        Assert.Contains("rola ez da baliozkoa", emaitza.Errorea);
    }

    [Fact]
    public void Erabiltzailearen_derrigorrezko_eremuak_egiaztatzen_dira()
    {
        var admin = Laguntzailea.AdminSaioa();

        var emaitza = Laguntzailea.Exekutatu(admin, "USUARIO_CREAR", new
        {
            erabiltzailea = "",
            pasahitza = "",
            izena = "",
            rola = "usuario"
        });

        Assert.False(emaitza.Arrakasta);
        Assert.Contains("nahitaezkoak", emaitza.Errorea);
    }

    [Fact]
    public void Erabiltzaileen_zerrenda_adminarentzat_bakarrik_da()
    {
        var admin = Laguntzailea.AdminSaioa();
        var erabiltzailea = Laguntzailea.ErabiltzaileBerria();

        var emaitzaAdmin = Laguntzailea.Exekutatu(admin, "USUARIOS_LISTA");
        var emaitzaUsuario = Laguntzailea.Exekutatu(erabiltzailea, "USUARIOS_LISTA");

        Assert.True(emaitzaAdmin.Arrakasta, emaitzaAdmin.Errorea);
        Assert.False(emaitzaUsuario.Arrakasta);
        Assert.Contains("administratzaileentzat", emaitzaUsuario.Errorea);
    }

    [Fact]
    public void Adminak_erabiltzaileak_aldatu_eta_desgaitu_ditzake()
    {
        var admin = Laguntzailea.AdminSaioa();
        var saioa = Laguntzailea.ErabiltzaileBerria();

        var aldaketa = Laguntzailea.Exekutatu(admin, "USUARIO_MODIFICAR", new
        {
            id = saioa.ErabiltzaileId,
            izena = "Izen Berria"
        });
        Assert.True(aldaketa.Arrakasta, aldaketa.Errorea);

        var desgaitu = Laguntzailea.Exekutatu(admin, "USUARIO_BORRAR", new
        {
            id = saioa.ErabiltzaileId
        });
        Assert.True(desgaitu.Arrakasta, desgaitu.Errorea);

        var berriroSartu = Laguntzailea.Exekutatu(null, "LOGIN", new
        {
            erabiltzailea = saioa.ErabiltzaileIzena,
            pasahitza = "1234"
        });
        Assert.False(berriroSartu.Arrakasta);
    }
}
