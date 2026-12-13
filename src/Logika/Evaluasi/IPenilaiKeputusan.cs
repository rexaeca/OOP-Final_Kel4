namespace Logika;

/// <summary>
/// Interface (K4) untuk strategi penilaian skor dan analisis kelemahan konsep siswa.
/// Penanggung jawab: Rexa Matutu Harsaputra
/// </summary>
public interface IPenilaiKeputusan
{
    int HitungSkor(bool jawabanBenar, int sisaWaktuDetik);
    string AnalisisKelemahan(IReadOnlyDictionary<string, int> frekuensiSalahPerKonsep);
}
