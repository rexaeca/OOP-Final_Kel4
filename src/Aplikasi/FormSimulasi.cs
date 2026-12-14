using Logika;

namespace Aplikasi;

/// <summary>
/// Layar simulasi dengan opsi jawaban dan kartu skill yang dibuat dari tantangan aktif.
/// </summary>
public class FormSimulasi : Form
{
    private readonly SesiSimulasi _sesi;
    private readonly Label _lblStatus;
    private readonly Label _lblProgres;
    private readonly Label _lblSkenario;
    private readonly Label _lblFeedback;
    private readonly FlowLayoutPanel _panelOpsi;
    private readonly FlowLayoutPanel _panelKartu;
    public event Action<int, IReadOnlyDictionary<string, int>>? ProgresLevelSelesai;

    public FormSimulasi(int level, IPenyimpanan penyimpanan)
    {
        ArgumentNullException.ThrowIfNull(penyimpanan);
        _sesi = new SesiSimulasi(level, penyimpanan);

        Text = $"EcoRoute — Simulasi Level {level}";
        ClientSize = new Size(1024, 680);
        MinimumSize = new Size(960, 640);
        StartPosition = FormStartPosition.CenterScreen;

        _lblStatus = new Label
        {
            Font = new Font("Segoe UI", 13, FontStyle.Bold),
            AutoSize = true,
            Location = new Point(40, 30)
        };

        _lblProgres = new Label
        {
            Font = new Font("Segoe UI", 12, FontStyle.Bold),
            AutoSize = true,
            Location = new Point(40, 68)
        };

        _lblSkenario = new Label
        {
            Font = new Font("Segoe UI", 12),
            AutoEllipsis = true,
            Size = new Size(920, 115),
            Location = new Point(40, 105)
        };

        _panelOpsi = new FlowLayoutPanel
        {
            AutoScroll = true,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            Location = new Point(40, 235),
            Size = new Size(610, 260),
            Padding = new Padding(0, 0, 10, 0)
        };

        var lblKartu = new Label
        {
            Text = "Kartu Skill",
            Font = new Font("Segoe UI", 11, FontStyle.Bold),
            AutoSize = true,
            Location = new Point(675, 205)
        };

        _panelKartu = new FlowLayoutPanel
        {
            AutoScroll = true,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            Location = new Point(675, 235),
            Size = new Size(305, 260),
            Padding = new Padding(0, 0, 5, 0)
        };

        _lblFeedback = new Label
        {
            Font = new Font("Segoe UI", 11),
            AutoEllipsis = true,
            Size = new Size(920, 90),
            Location = new Point(40, 525)
        };

        _sesi.StatusBerubah += (anggaran, stok, skor) =>
        {
            _lblStatus.Text = $"Anggaran: Rp{anggaran:N0}  |  Stok: {stok}%  |  Skor: {skor}";
        };

        _sesi.LevelSelesai += (skorAkhir, analisisKelemahan) =>
        {
            ProgresLevelSelesai?.Invoke(skorAkhir, _sesi.FrekuensiSalah);
            using var formHasil = new FormHasil(skorAkhir, analisisKelemahan);
            formHasil.ShowDialog();
            Close();
        };

        Controls.AddRange(new Control[]
        {
            _lblStatus, _lblProgres, _lblSkenario, _panelOpsi, lblKartu, _panelKartu, _lblFeedback
        });
        PerbaruiTampilan();
    }

    private void PerbaruiTampilan()
    {
        _lblStatus.Text = $"Anggaran: Rp{_sesi.Anggaran:N0}  |  Stok: {_sesi.StokPersen}%  |  Skor: {_sesi.Skor}";
        var tantangan = _sesi.TantanganAktif;
        _lblProgres.Text = tantangan == null
            ? "Level selesai"
            : $"Soal {_sesi.IndeksTantanganSaatIni + 1}/{_sesi.DaftarTantangan.Count}";
        _lblSkenario.Text = tantangan?.NarasiSkenario ?? "Sesi selesai.";

        _panelOpsi.Controls.Clear();
        _panelKartu.Controls.Clear();

        if (tantangan == null)
            return;

        for (int indeks = 0; indeks < tantangan.DaftarOpsi.Count; indeks++)
        {
            int indeksPilihan = indeks;
            var tombol = new Button
            {
                Text = $"{(char)('A' + indeks)}. {tantangan.DaftarOpsi[indeks]}",
                Font = new Font("Segoe UI", 11),
                TextAlign = ContentAlignment.MiddleLeft,
                Size = new Size(580, 48),
                Margin = new Padding(0, 0, 0, 8)
            };
            tombol.Click += (_, _) => ProsesJawaban(indeksPilihan);
            _panelOpsi.Controls.Add(tombol);
        }

        for (int indeks = 0; indeks < _sesi.DaftarKartu.Count; indeks++)
        {
            int indeksKartu = indeks;
            var kartu = _sesi.DaftarKartu[indeks];
            var tombol = new Button
            {
                Text = kartu.ToString(),
                Font = new Font("Segoe UI", 9),
                TextAlign = ContentAlignment.MiddleLeft,
                AutoEllipsis = true,
                Size = new Size(280, 58),
                Enabled = !kartu.SudahDipakai,
                Margin = new Padding(0, 0, 0, 8)
            };
            tombol.Click += (_, _) => GunakanKartu(indeksKartu);
            _panelKartu.Controls.Add(tombol);
        }
    }

    private void ProsesJawaban(int indeksPilihan)
    {
        try
        {
            var hasil = _sesi.ProsesJawaban(indeksPilihan);
            _lblFeedback.Text = hasil.Benar
                ? $"Benar! +{hasil.SkorDidapat} poin. {hasil.PesanEdukasi}"
                : $"Belum tepat. {hasil.PesanEdukasi}";
            _lblFeedback.ForeColor = hasil.Benar ? Color.DarkGreen : Color.DarkRed;
            PerbaruiTampilan();
        }
        catch (ArgumentOutOfRangeException ex)
        {
            MessageBox.Show(ex.Message, "Pilihan tidak valid", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void GunakanKartu(int indeksKartu)
    {
        try
        {
            _lblFeedback.Text = _sesi.GunakanKartuSkill(indeksKartu);
            _lblFeedback.ForeColor = Color.DarkBlue;
            PerbaruiTampilan();
        }
        catch (AnggaranTidakCukupException ex)
        {
            MessageBox.Show(ex.Message, "Kartu tidak dapat digunakan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (ArgumentOutOfRangeException ex)
        {
            MessageBox.Show(ex.Message, "Kartu tidak valid", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
            _sesi.Dispose();
        base.Dispose(disposing);
    }
}
