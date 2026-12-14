namespace Logika;

/// <summary>
/// Interface (K4) untuk strategi penilaian skor dan analisis kelemahan konsep siswa.
/// Penanggung jawab: Rexa Matutu Harsaputra
/// </summary>
public interface IPenilaiKeputusan
{
    /// <summary>Menghitung skor keputusan berdasarkan ketepatan jawaban dan sisa waktu.</summary>
    int HitungSkor(bool jawabanBenar, int sisaWaktuDetik);

    /// <summary>Menghasilkan ringkasan atau diagnosis kelemahan berdasarkan frekuensi kesalahan per sub-konsep.</summary>
    string AnalisisKelemahan(IReadOnlyDictionary<string, int> frekuensiSalahPerKonsep);
}
