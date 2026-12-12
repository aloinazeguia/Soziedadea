// ============================================================
//  Pasahitzen hash-aren testak (SHA-256 + gatz finkoa)
// ============================================================
using ZerbitzariaTPV.Datuak;

namespace ZerbitzariaTPV.Testak.Probak;

public class SegurtasunaTestak
{
    [Fact]
    public void Hasha_determinista_da_sarrera_berarekin()
    {
        var lehena = Segurtasuna.PasahitzaHash("admin123");
        var bigarrena = Segurtasuna.PasahitzaHash("admin123");

        Assert.Equal(lehena, bigarrena);
    }

    [Fact]
    public void Hasha_SHA256_hexadecimala_da()
    {
        var hash = Segurtasuna.PasahitzaHash("1234");

        Assert.Equal(64, hash.Length);
        Assert.Matches("^[0-9a-f]{64}$", hash);
    }

    [Fact]
    public void Pasahitz_desberdinek_hash_desberdina_dute()
    {
        var admin = Segurtasuna.PasahitzaHash("admin123");
        var usuario = Segurtasuna.PasahitzaHash("1234");

        Assert.NotEqual(admin, usuario);
    }

    [Fact]
    public void Hasha_ez_da_pasahitza_bera()
    {
        const string pasahitza = "sekretua";

        Assert.NotEqual(pasahitza, Segurtasuna.PasahitzaHash(pasahitza));
    }

    [Fact]
    public void Pasahitz_bateko_hashak_ez_du_beste_pasahitz_baten_hashik_ematen()
    {
        var hash = Segurtasuna.PasahitzaHash("admin123");

        Assert.NotEqual(Segurtasuna.PasahitzaHash("admin124"), hash);
        Assert.NotEqual(Segurtasuna.PasahitzaHash("admin123 "), hash);
    }
}
