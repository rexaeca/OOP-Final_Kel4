namespace Logika;

/// <summary>
/// Implementasi kedua IPenilaiKeputusan: memberi bonus ketepatan &amp; diagnosis sub-konsep terlemah (K4).
/// Penanggung jawab: Rexa Matutu Harsaputra
/// </summary>
public class PenilaiAdaptif : IPenilaiKeputusan
{
    private int _skorDasar;
    private int _maksimalBonusWaktu;

    public int SkorDasar
    {
        get => _skorDasar;
        private set
        {
            if (value <= 0)
                throw new ArgumentOutOfRangeException(nameof(SkorDasar), "Skor dasar harus lebih besar dari nol.");
            _skorDasar = value;
        }
    }

    public int MaksimalBonusWaktu
    {
        get => _maksimalBonusWaktu;
        private set
        {
            if (value < 0)
                throw new ArgumentOutOfRangeException(nameof(MaksimalBonusWaktu), "Maksimal bonus waktu tidak boleh negatif.");
            _maksimalBonusWaktu = value;
        }
    }

    public PenilaiAdaptif(int skorDasar = 100, int maksimalBonusWaktu = 50)
    {
        SkorDasar = skorDasar;
        MaksimalBonusWaktu = maksimalBonusWaktu;
    }

    public int HitungSkor(bool jawabanBenar, int sisaWaktuDetik)
    {
        if (!jawabanBenar)
            return 0;

        int bonusEfisiensi = Math.Clamp(sisaWaktuDetik, 0, MaksimalBonusWaktu);
        return SkorDasar + bonusEfisiensi;
    }

    public string AnalisisKelemahan(IReadOnlyDictionary<string, int> frekuensiSalahPerKonsep)
    {
        ArgumentNullException.ThrowIfNull(frekuensiSalahPerKonsep);

        var urutanKelemahan = frekuensiSalahPerKonsep
            .Where(item => item.Value > 0)
            .OrderByDescending(item => item.Value)
            .ThenBy(item => item.Key, StringComparer.OrdinalIgnoreCase)
            .ToList();

        if (urutanKelemahan.Count == 0)
            return "Hebat! Tidak ada kesalahan pada istilah maupun alur Rantai Distribusi.";

        string daftarTerurut = string.Join(
            "; ",
            urutanKelemahan.Select((item, indeks) => $"{indeks + 1}. {item.Key} ({item.Value}x keliru)"));

        var terlemah = urutanKelemahan[0];
        string saran = BuatSaranBelajar(terlemah.Key);

        return $"Prioritas Perbaikan: {daftarTerurut}. Fokus utama pada '{terlemah.Key}': {saran}";
    }

    private static string BuatSaranBelajar(string subKonsep)
    {
        if (subKonsep.Contains("Produsen", StringComparison.OrdinalIgnoreCase))
            return "pelajari kembali bagaimana produsen menghasilkan barang dan menambah nilai guna.";
        if (subKonsep.Contains("Distributor", StringComparison.OrdinalIgnoreCase))
            return "tinjau kembali tugas penyalur dalam memindahkan barang dari penghasil ke pembeli.";
        if (subKonsep.Contains("Konsumen", StringComparison.OrdinalIgnoreCase))
            return "pahami ciri pihak yang menggunakan atau menghabiskan nilai guna barang.";
        if (subKonsep.Contains("Saluran", StringComparison.OrdinalIgnoreCase))
            return "bandingkan perbedaan saluran langsung, semi-langsung, dan tidak langsung berdasarkan jumlah perantara.";
        if (subKonsep.Contains("Infrastruktur", StringComparison.OrdinalIgnoreCase) ||
            subKonsep.Contains("Cuaca", StringComparison.OrdinalIgnoreCase) ||
            subKonsep.Contains("Kelangkaan", StringComparison.OrdinalIgnoreCase) ||
            subKonsep.Contains("Biaya", StringComparison.OrdinalIgnoreCase))
            return "latihan mencocokkan jenis hambatan lapangan dengan solusi distribusi yang paling cepat dan hemat.";

        return "pelajari kembali peran pelaku, jenis saluran, dan solusi hambatan distribusi.";
    }
}
