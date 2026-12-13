using Logika;

namespace Aplikasi;

/// <summary>
/// Layar Simulasi Rantai Distribusi & Kartu Skill (berlangganan event dari SesiSimulasi).
/// Penanggung jawab: Anggota 2
/// </summary>
public class FormSimulasi : Form
{
    private readonly SesiSimulasi _sesi;
    private readonly Label _lblStatus;
    private readonly Label _lblSkenario;

    public FormSimulasi(int level, IPenyimpanan penyimpanan)
    {
        _sesi = new SesiSimulasi(level, penyimpanan);

        Text = $"EcoRoute — Simulasi Level {level}";
        ClientSize = new Size(1024, 680);
        StartPosition = FormStartPosition.CenterScreen;

        _lblStatus = new Label
        {
            Font = new Font("Segoe UI", 14, FontStyle.Bold),
            AutoSize = true,
            Location = new Point(40, 30)
        };

        _lblSkenario = new Label
        {
            Font = new Font("Segoe UI", 14),
            Size = new Size(920, 140),
            Location = new Point(40, 90)
        };

        // Berlangganan event dari proyek Logika (K6)
        _sesi.StatusBerubah += (anggaran, stok, skor) =>
        {
            _lblStatus.Text = $"Anggaran: Rp{anggaran:N0}  |  Stok: {stok}%  |  Skor: {skor}";
        };

        _sesi.LevelSelesai += (skorAkhir, analisisKelemahan) =>
        {
            using var formHasil = new FormHasil(skorAkhir, analisisKelemahan);
            formHasil.ShowDialog();
            Close();
        };

        // TODO: Tambahkan tombol opsi jawaban & tombol Kartu Skill di layar simulasi
        var btnContohJawab = new Button
        {
            Text = "Jawab Opsi B (Contoh Kerangka)",
            Font = new Font("Segoe UI", 14),
            Size = new Size(340, 52),
            Location = new Point(40, 260)
        };
        btnContohJawab.Click += (_, _) =>
        {
            if (_sesi.TantanganAktif != null)
            {
                var hasil = _sesi.ProsesJawaban(1);
                MessageBox.Show(hasil.PesanEdukasi, hasil.Benar ? "Tepat!" : "Perlu Diperhatikan");
                PerbaruiTampilan();
            }
        };

        Controls.AddRange(new Control[] { _lblStatus, _lblSkenario, btnContohJawab });
        PerbaruiTampilan();
    }

    private void PerbaruiTampilan()
    {
        _lblStatus.Text = $"Anggaran: Rp{_sesi.Anggaran:N0}  |  Stok: {_sesi.StokPersen}%  |  Skor: {_sesi.Skor}";
        _lblSkenario.Text = _sesi.TantanganAktif?.NarasiSkenario ?? "Sesi selesai.";
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _sesi.Dispose();
        }
        base.Dispose(disposing);
    }
}
