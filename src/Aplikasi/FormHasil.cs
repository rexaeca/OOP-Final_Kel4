namespace Aplikasi;

/// <summary>
/// Layar Hasil Akhir & Diagnosis Kelemahan Konsep Siswa.
/// Penanggung jawab: Anggota 2
/// </summary>
public class FormHasil : Form
{
    public FormHasil(int skorAkhir, string analisisKelemahan)
    {
        Text = "EcoRoute — Ringkasan Hasil & Diagnosis Belajar";
        ClientSize = new Size(860, 520);
        StartPosition = FormStartPosition.CenterScreen;

        var lblSkor = new Label
        {
            Text = $"Skor Akhir Sesi: {skorAkhir}",
            Font = new Font("Segoe UI", 18, FontStyle.Bold),
            AutoSize = true,
            Location = new Point(40, 40)
        };

        var lblDiagnosis = new Label
        {
            Text = $"Diagnosis Kelemahan Otomatis:\r\n{analisisKelemahan}",
            Font = new Font("Segoe UI", 14),
            Size = new Size(760, 180),
            Location = new Point(40, 110)
        };

        var btnTutup = new Button
        {
            Text = "Kembali ke Menu Utama",
            Font = new Font("Segoe UI", 14),
            Size = new Size(280, 52),
            Location = new Point(40, 320)
        };
        btnTutup.Click += (_, _) => Close();

        Controls.AddRange(new Control[] { lblSkor, lblDiagnosis, btnTutup });
    }
}
