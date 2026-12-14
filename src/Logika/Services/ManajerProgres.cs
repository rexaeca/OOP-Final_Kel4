using System.Text.Json;

namespace Logika;

/// <summary>
/// Mengelola serialisasi &amp; validasi progres belajar menggunakan IPenyimpanan (K4, K5).
/// </summary>
public class ManajerProgres
{
    private const string KunciProgres = "ecoroute.progres.v1";
    private readonly IPenyimpanan _penyimpanan;

    public bool SedangMemproses { get; private set; }
    public string StatusOperasiTerakhir { get; private set; } = "Siap";

    public ManajerProgres(IPenyimpanan penyimpanan)
    {
        _penyimpanan = penyimpanan ?? throw new ArgumentNullException(nameof(penyimpanan));
    }

    public void SimpanProgres(int levelTertinggi, int skorTerbaik, Dictionary<string, int> riwayatKelemahan)
    {
        if (levelTertinggi < 1)
            throw new ArgumentOutOfRangeException(nameof(levelTertinggi), "Level tertinggi minimal bernilai 1.");
        if (skorTerbaik < 0)
            throw new ArgumentOutOfRangeException(nameof(skorTerbaik), "Skor terbaik tidak boleh negatif.");
        ArgumentNullException.ThrowIfNull(riwayatKelemahan);

        SedangMemproses = true;
        string statusAkhir = "Gagal menyimpan progres.";

        try
        {
            var payload = new DataProgresDto
            {
                LevelTertinggi = levelTertinggi,
                SkorTerbaik = skorTerbaik,
                RiwayatKelemahan = new Dictionary<string, int>(riwayatKelemahan)
            };

            string json = JsonSerializer.Serialize(payload);
            _penyimpanan.Simpan(KunciProgres, json);
            statusAkhir = "Progres berhasil disimpan.";
        }
        catch (Exception ex) when (ex is JsonException or NotSupportedException or InvalidOperationException or IOException or UnauthorizedAccessException)
        {
            throw new DataProgresRusakException("Gagal menyimpan progres pembelajaran ke penyimpanan lokal.", ex);
        }
        finally
        {
            SedangMemproses = false;
            StatusOperasiTerakhir = statusAkhir;
        }
    }

    public DataProgresDto MuatProgres()
    {
        SedangMemproses = true;
        string statusAkhir = "Gagal memuat progres.";

        try
        {
            string? mentah = _penyimpanan.Muat(KunciProgres);
            if (string.IsNullOrWhiteSpace(mentah))
            {
                statusAkhir = "Belum ada progres tersimpan; menggunakan data awal.";
                return new DataProgresDto();
            }

            DataProgresDto? data = JsonSerializer.Deserialize<DataProgresDto>(mentah);
            ValidasiDataProgres(data);

            statusAkhir = "Progres berhasil dimuat.";
            return data!;
        }
        catch (JsonException ex)
        {
            throw new DataProgresRusakException("Berkas progres lokal rusak dan tidak dapat dibaca.", ex);
        }
        catch (NotSupportedException ex)
        {
            throw new DataProgresRusakException("Format data progres tidak didukung.", ex);
        }
        finally
        {
            SedangMemproses = false;
            StatusOperasiTerakhir = statusAkhir;
        }
    }

    private static void ValidasiDataProgres(DataProgresDto? data)
    {
        if (data == null)
            throw new DataProgresRusakException("Format data progres kosong atau tidak valid.");

        if (data.LevelTertinggi < 1 || data.SkorTerbaik < 0 || data.RiwayatKelemahan == null)
            throw new DataProgresRusakException("Nilai progres pada berkas lokal rusak atau di luar batas wajar.");

        foreach (var entri in data.RiwayatKelemahan)
        {
            if (string.IsNullOrWhiteSpace(entri.Key) || entri.Value < 0)
                throw new DataProgresRusakException("Data riwayat kelemahan pada berkas progres rusak.");
        }
    }
}

public class DataProgresDto
{
    public int LevelTertinggi { get; set; } = 1;
    public int SkorTerbaik { get; set; } = 0;
    public Dictionary<string, int> RiwayatKelemahan { get; set; } = new();
}
