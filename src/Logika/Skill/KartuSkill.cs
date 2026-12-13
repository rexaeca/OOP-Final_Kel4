namespace Logika;

/// <summary>
/// Kelas induk abstrak (K2, K3, K4) untuk Kartu Skill strategis dalam simulasi.
/// Penanggung jawab: Rexa Matutu Harsaputra
/// </summary>
public abstract class KartuSkill
{
    private string _namaKartu = string.Empty;

    public string NamaKartu
    {
        get => _namaKartu;
        private set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Nama kartu tidak boleh kosong.", nameof(NamaKartu));
            _namaKartu = value;
        }
    }

    public string Deskripsi { get; }
    public decimal BiayaAnggaran { get; private set; }
    public bool SudahDipakai { get; protected set; }

    protected KartuSkill(string namaKartu, string deskripsi, decimal biayaAnggaran)
    {
        if (biayaAnggaran < 0)
            throw new ArgumentException("Biaya kartu tidak boleh negatif.", nameof(biayaAnggaran));

        NamaKartu = namaKartu;
        Deskripsi = deskripsi ?? string.Empty;
        BiayaAnggaran = biayaAnggaran;
    }

    /// <summary>Memeriksa apakah kartu memenuhi syarat untuk diaktifkan.</summary>
    public virtual bool CekSyarat(SesiSimulasi sesi)
    {
        return !SudahDipakai && sesi.Anggaran >= BiayaAnggaran;
    }

    /// <summary>Menerapkan efek spesifik kartu secara polimorfik pada sesi simulasi.</summary>
    public abstract string AktifkanEfek(SesiSimulasi sesi);

    public override string ToString() => $"{NamaKartu} (Biaya: {BiayaAnggaran:N0})";
}
