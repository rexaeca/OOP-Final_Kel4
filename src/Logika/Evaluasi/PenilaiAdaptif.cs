namespace Logika;

/// <summary>
/// Implementasi kedua IPenilaiKeputusan: memberi bonus ketepatan & diagnosis sub-konsep terlemah (N4).
/// Penanggung jawab: Rexa Matutu Harsaputra
/// </summary>
public class PenilaiAdaptif : IPenilaiKeputusan
{
    public int HitungSkor(bool jawabanBenar, int sisaWaktuDetik)
    {
        // TODO: Hitung skor dasar + bonus efisiensi keputusan
        if (!jawabanBenar) return 0;
        int bonus = Math.Clamp(sisaWaktuDetik, 0, 50);
        return 100 + bonus;
    }

    public string AnalisisKelemahan(IReadOnlyDictionary<string, int> frekuensiSalahPerKonsep)
    {
        // TODO: Urutkan sub-konsep dengan kesalahan terbanyak dan berikan saran perbaikan
        if (frekuensiSalahPerKonsep.Count == 0)
            return "Hebat! Tidak ada kesalahan pada istilah maupun alur Rantai Distribusi.";

        var terlemah = frekuensiSalahPerKonsep.OrderByDescending(x => x.Value).First();
        return $"Sub-konsep paling rawan: {terlemah.Key} ({terlemah.Value}x keliru). Pelajari kembali peran dan alur pada bagian ini.";
    }
}
