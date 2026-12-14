namespace Logika;

/// <summary>
/// Implementasi pertama IPenilaiKeputusan: penilaian skor tetap tanpa bonus kecepatan.
/// Penanggung jawab: Rexa Matutu Harsaputra
/// </summary>
public class PenilaiStandar : IPenilaiKeputusan
{
    private int _skorTetap;

    public int SkorTetap
    {
        get => _skorTetap;
        private set
        {
            if (value <= 0)
                throw new ArgumentOutOfRangeException(nameof(SkorTetap), "Skor tetap harus lebih besar dari nol.");
            _skorTetap = value;
        }
    }

    public PenilaiStandar(int skorTetap = 100)
    {
        SkorTetap = skorTetap;
    }

    public int HitungSkor(bool jawabanBenar, int sisaWaktuDetik)
    {
        return jawabanBenar ? SkorTetap : 0;
    }

    public string AnalisisKelemahan(IReadOnlyDictionary<string, int> frekuensiSalahPerKonsep)
    {
        ArgumentNullException.ThrowIfNull(frekuensiSalahPerKonsep);

        var daftarSalah = frekuensiSalahPerKonsep.Where(item => item.Value > 0).ToList();
        if (daftarSalah.Count == 0)
            return "Semua sub-konsep Rantai Distribusi sudah dikuasai dengan baik!";

        int totalKesalahan = daftarSalah.Sum(item => item.Value);
        return $"Ringkasan Umum: Terdapat {daftarSalah.Count} sub-konsep dengan total {totalKesalahan} kesalahan yang perlu dipelajari ulang.";
    }
}
