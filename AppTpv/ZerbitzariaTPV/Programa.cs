// ============================================================
//  ---------ZerbitzariaTPV —---
//  BD abiarazi eta bezeroei 5001 atakan erantzuten die.
//  Idatzi "parar" + Enter garbi ixteko (Ctrl+C ere balio du).
// ============================================================
using ZerbitzariaTPV.Datuak;
using ZerbitzariaTPV.Sarea;

Console.WriteLine("=== ZerbitzariaTPV ===");

DatuBasea.Hasi();
var (laburpena, _) = DatuBasea.Egiaztatu();
Console.WriteLine($"BD OK -> {laburpena}");

var zerbitzaria = new Thread(TCPZerbitzaria.ZerbitzariHaria.Abiarazi)
{ IsBackground = true };
zerbitzaria.Start();

Console.WriteLine("Zerbitzaria martxan. Idatzi 'ITZALI' ixteko.");
string? lerroa;
while ((lerroa = Console.ReadLine()) is not null)
{
    if (lerroa.Trim().Equals("ITZALI", StringComparison.OrdinalIgnoreCase))
    {
        Console.WriteLine("Zerbitzaria ixten...");
        Environment.Exit(0);
    }
}

// stdin itxita badago (adibidez, Docker edukiontzi detached batean),
// ez jarraitu begizta huts batean CPUa kontsumituz.
Thread.Sleep(Timeout.Infinite);
