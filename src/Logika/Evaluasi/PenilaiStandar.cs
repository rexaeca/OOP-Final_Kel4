namespace Logika;

/// <summary>
/// Implementasi pertama IPenilaiKeputusan: penilaian skor tetap tanpa bonus kecepatan.
/// Penanggung jawab: Rexa Matutu Harsaputra
/// </summary>
public class PenilaiStandar : IPenilaiKeputusan
{
    public int HitungSkor(bool jawabanBenar, int sisaWaktuDetik)
    {
        // TODO: Implementasi perhitungan skor standar
        return jawabanBenar ? 100 : 0;
    }

    public string AnalisisKelemahan(IReadOnlyDictionary<string, int> frekuensiSalahPerKonsep)
    {
        // TODO: Implementasi ringkasan kelemahan standar
        if (frekuensiSalahPerKonsep.Count == 0)
            return "Semua sub-konsep Rantai Distribusi sudah dikuasai dengan baik!";

        return $"Terdapat {frekuensiSalahPerKonsep.Count} sub-konsep yang masih perlu diulang.";
    }
}
