using System.Text.Json;

namespace Logika;

/// <summary>
/// Mengelola serialisasi & validasi progres belajar menggunakan IPenyimpanan (K4, K5).
/// Penanggung jawab: Rexa Matutu Harsaputra
/// </summary>
public class ManajerProgres
{
    private const string KunciProgres = "ecoroute.progres.v1";
    private readonly IPenyimpanan _penyimpanan;

    public ManajerProgres(IPenyimpanan penyimpanan)
    {
        _penyimpanan = penyimpanan ?? throw new ArgumentNullException(nameof(penyimpanan));
    }

    public void SimpanProgres(int levelTertinggi, int skorTerbaik, Dictionary<string, int> riwayatKelemahan)
    {
        try
        {
            var payload = new DataProgresDto
            {
                LevelTertinggi = levelTertinggi,
                SkorTerbaik = skorTerbaik,
                RiwayatKelemahan = riwayatKelemahan
            };
            string json = JsonSerializer.Serialize(payload);
            _penyimpanan.Simpan(KunciProgres, json);
        }
        catch (Exception ex)
        {
            throw new DataProgresRusakException("Gagal menyimpan progres pembelajaran ke penyimpanan lokal.", ex);
        }
    }

    public DataProgresDto MuatProgres()
    {
        string? mentah = _penyimpanan.Muat(KunciProgres);
        if (string.IsNullOrWhiteSpace(mentah))
            return new DataProgresDto();

        try
        {
            return JsonSerializer.Deserialize<DataProgresDto>(mentah)
                   ?? throw new DataProgresRusakException("Format data progres kosong atau tidak valid.");
        }
        catch (JsonException ex)
        {
            throw new DataProgresRusakException("Berkas progres lokal rusak dan tidak dapat dibaca.", ex);
        }
    }
}

public class DataProgresDto
{
    public int LevelTertinggi { get; set; } = 1;
    public int SkorTerbaik { get; set; } = 0;
    public Dictionary<string, int> RiwayatKelemahan { get; set; } = new();
}
