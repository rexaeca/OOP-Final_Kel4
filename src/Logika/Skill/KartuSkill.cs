namespace Logika;

/// <summary>
/// Kelas induk abstrak (K2, K3, K4) untuk Kartu Skill strategis dalam simulasi.
/// Penanggung jawab: Rexa Matutu Harsaputra
/// </summary>
public abstract class KartuSkill
{
    private string _namaKartu = string.Empty;
    private string _deskripsi = string.Empty;
    private decimal _biayaAnggaran;

    public string NamaKartu
    {
        get => _namaKartu;
        private set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Nama kartu tidak boleh kosong.", nameof(NamaKartu));
            _namaKartu = value.Trim();
        }
    }

    public string Deskripsi
    {
        get => _deskripsi;
        private set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Deskripsi kartu tidak boleh kosong.", nameof(Deskripsi));
            _deskripsi = value.Trim();
        }
    }

    public decimal BiayaAnggaran
    {
        get => _biayaAnggaran;
        private set
        {
            if (value < 0)
                throw new ArgumentOutOfRangeException(nameof(BiayaAnggaran), "Biaya kartu tidak boleh negatif.");
            _biayaAnggaran = value;
        }
    }

    public bool SudahDipakai { get; protected set; }

    protected KartuSkill(string namaKartu, string deskripsi, decimal biayaAnggaran)
    {
        NamaKartu = namaKartu;
        Deskripsi = deskripsi;
        BiayaAnggaran = biayaAnggaran;
    }

    /// <summary>Memeriksa apakah kartu memenuhi syarat untuk diaktifkan.</summary>
    public virtual bool CekSyarat(SesiSimulasi sesi)
    {
        ArgumentNullException.ThrowIfNull(sesi);
        return !SudahDipakai && sesi.Anggaran >= BiayaAnggaran;
    }

    /// <summary>Memvalidasi kondisi aktivasi kartu sebelum efek dijalankan secara langsung.</summary>
    protected void ValidasiAktivasi(SesiSimulasi sesi)
    {
        ArgumentNullException.ThrowIfNull(sesi);

        if (SudahDipakai)
            throw new InvalidOperationException($"Kartu {NamaKartu} sudah digunakan pada sesi ini.");

        if (sesi.Anggaran < BiayaAnggaran)
        {
            throw new AnggaranTidakCukupException(
                $"Anggaran tidak cukup untuk mengaktifkan {NamaKartu}. Dibutuhkan Rp{BiayaAnggaran:N0}, tersedia Rp{sesi.Anggaran:N0}.",
                sesi.Anggaran,
                BiayaAnggaran);
        }
    }

    /// <summary>Menerapkan efek spesifik kartu secara polimorfik pada sesi simulasi.</summary>
    public abstract string AktifkanEfek(SesiSimulasi sesi);

    public override string ToString()
    {
        string status = SudahDipakai ? "Sudah Dipakai" : "Tersedia";
        return $"{NamaKartu} (Biaya: Rp{BiayaAnggaran:N0} | {status})";
    }
}
