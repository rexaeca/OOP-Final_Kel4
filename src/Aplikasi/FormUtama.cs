using Aplikasi.Services;
using Logika;

namespace Aplikasi;

/// <summary>
/// Layar Utama EcoRoute (Menu Pilih Level & Info Progres).
/// Penanggung jawab: Anggota 2
/// </summary>
public class FormUtama : Form
{
    private readonly IPenyimpanan _penyimpanan;
    private readonly ManajerProgres _manajerProgres;
    private readonly Label _lblProgres;

    public FormUtama()
    {
        _penyimpanan = new PenyimpananBerkas("EcoRoute");
        _manajerProgres = new ManajerProgres(_penyimpanan);

        Text = "EcoRoute — Simulasi Rantai Distribusi Barang";
        ClientSize = new Size(1024, 680);
        MinimumSize = new Size(960, 640);
        StartPosition = FormStartPosition.CenterScreen;

        var lblJudul = new Label
        {
            Text = "ECOROUTE: SIMULASI RANTAI DISTRIBUSI BARANG",
            Font = new Font("Segoe UI", 20, FontStyle.Bold),
            AutoSize = true,
            Location = new Point(40, 35)
        };

        _lblProgres = new Label
        {
            Font = new Font("Segoe UI", 14),
            AutoSize = true,
            Location = new Point(40, 95)
        };

        var btnLevel1 = BuatTombolLevel("Level 1: Pelaku Distribusi", 1, new Point(40, 165));
        var btnLevel2 = BuatTombolLevel("Level 2: Saluran Distribusi", 2, new Point(40, 235));
        var btnLevel3 = BuatTombolLevel("Level 3: Hambatan Penyaluran", 3, new Point(40, 305));

        var btnPetunjuk = new Button
        {
            Text = "Petunjuk Bermain",
            Font = new Font("Segoe UI", 14),
            Size = new Size(360, 52),
            Location = new Point(40, 395)
        };
        btnPetunjuk.Click += (_, _) =>
        {
            MessageBox.Show(
                "Kelola penyaluran barang dari Produsen -> Distributor -> Konsumen.\r\n" +
                "Gunakan Kartu Skill saat anggaran atau stok menipis, lalu pelajari analisis kelemahan di akhir sesi!",
                "Cara Bermain EcoRoute",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        };

        Controls.AddRange(new Control[] { lblJudul, _lblProgres, btnLevel1, btnLevel2, btnLevel3, btnPetunjuk });
        MuatTampilanProgres();
    }

    private Button BuatTombolLevel(string teks, int level, Point lokasi)
    {
        var btn = new Button
        {
            Text = teks,
            Font = new Font("Segoe UI", 14, FontStyle.Bold),
            Size = new Size(360, 54),
            Location = lokasi
        };
        btn.Click += (_, _) =>
        {
            using var formSimulasi = new FormSimulasi(level, _penyimpanan);
            formSimulasi.ProgresLevelSelesai += (skorAkhir, frekuensiSalah) =>
                SimpanProgresLevel(level, skorAkhir, frekuensiSalah);
            Hide();
            formSimulasi.ShowDialog();
            Show();
            MuatTampilanProgres();
        };
        return btn;
    }

    private void SimpanProgresLevel(
        int level,
        int skorAkhir,
        IReadOnlyDictionary<string, int> frekuensiSalah)
    {
        try
        {
            DataProgresDto data;
            try
            {
                data = _manajerProgres.MuatProgres();
            }
            catch (DataProgresRusakException)
            {
                data = new DataProgresDto();
            }

            foreach (var (konsep, jumlah) in frekuensiSalah)
                data.RiwayatKelemahan[konsep] = data.RiwayatKelemahan.GetValueOrDefault(konsep) + jumlah;

            _manajerProgres.SimpanProgres(
                Math.Max(data.LevelTertinggi, level),
                Math.Max(data.SkorTerbaik, skorAkhir),
                data.RiwayatKelemahan);
        }
        catch (DataProgresRusakException ex)
        {
            MessageBox.Show(ex.Message, "Progres tidak tersimpan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void MuatTampilanProgres()
    {
        try
        {
            var data = _manajerProgres.MuatProgres();
            _lblProgres.Text = $"Progres Tersimpan — Level Tertinggi: {data.LevelTertinggi} | Skor Terbaik: {data.SkorTerbaik}";
        }
        catch (DataProgresRusakException ex)
        {
            _lblProgres.Text = $"Peringatan: {ex.Message}";
        }
    }
}
