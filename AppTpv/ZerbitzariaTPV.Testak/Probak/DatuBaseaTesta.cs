namespace ZerbitzariaTPV.Testak.Probak;

/// <summary>
/// Datu-basea erabiltzen duten testen oinarrizko klasea.
/// xUnit-ek test bakoitzeko instantzia berri bat sortzen du, baina
/// datu-basea prozesu osoan behin bakarrik prestatzen da.
/// </summary>
public abstract class DatuBaseaTesta
{
    protected DatuBaseaTesta() => Laguntzailea.DatuBaseaPrestatu();
}
