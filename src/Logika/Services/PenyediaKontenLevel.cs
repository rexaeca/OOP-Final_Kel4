namespace Logika;

/// <summary>
/// Menyediakan konten 3 level & 30 butir tantangan Rantai Distribusi Barang (P1, P2).
/// Penanggung jawab: Rexa Matutu Harsaputra
/// </summary>
public static class PenyediaKontenLevel
{
    public static List<TantanganDistribusi> AmbilTantanganByLevel(int level)
    {
        // TODO: Lengkapi hingga total 30 butir tantangan (10 butir per level) sesuai buku IPS Kelas 8
        return level switch
        {
            1 => BuatContohLevel(1, "Pelaku Distribusi"),
            2 => BuatContohLevel(2, "Saluran Distribusi"),
            3 => BuatContohLevel(3, "Hambatan Penyaluran"),
            _ => throw new ArgumentOutOfRangeException(nameof(level), "Level harus bernilai 1, 2, atau 3.")
        };
    }

    private static List<TantanganDistribusi> BuatContohLevel(int level, string subKonsep)
    {
        return new List<TantanganDistribusi>
        {
            new TantanganDistribusi(
                id: level * 100 + 1,
                level: level,
                subKonsep: subKonsep,
                narasiSkenario: $"[Contoh Level {level}] Petani di desa memanen beras melimpah, sedangkan warga di kota kekurangan pasokan. Pihak mana yang bertugas menyalurkan beras tersebut?",
                daftarOpsi: new[] { "Produsen", "Distributor", "Konsumen" },
                indeksJawabanBenar: 1,
                penjelasanEdukasi: "Distributor berperan menyalurkan barang dari produsen ke konsumen agar kebutuhan wilayah terpenuhi."
            )
        };
    }
}
