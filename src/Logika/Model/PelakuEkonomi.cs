namespace Logika;

/// <summary>
/// Kelas induk abstrak (K1, K2, K3, K4) untuk entitas pelaku dalam rantai distribusi barang.
/// Penanggung jawab: Anggota 2
/// </summary>
public abstract class PelakuEkonomi
{
    private string _namaWilayah = string.Empty;
    private int _kapasitas;

    public string NamaWilayah
    {
        get => _namaWilayah;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Nama wilayah tidak boleh kosong.", nameof(NamaWilayah));
            _namaWilayah = value;
        }
    }

    public int Kapasitas
    {
        get => _kapasitas;
        set
        {
            if (value < 0)
                throw new ArgumentException("Kapasitas tidak boleh negatif.", nameof(Kapasitas));
            _kapasitas = value;
        }
    }

    public int StokSaatIni { get; protected set; }

    protected PelakuEkonomi(string namaWilayah, int kapasitas, int stokAwal)
    {
        NamaWilayah = namaWilayah;
        Kapasitas = kapasitas;
        StokSaatIni = stokAwal < 0 ? 0 : stokAwal;
    }

    /// <summary>Menjalankan peran spesifik pelaku ekonomi dalam satu giliran distribusi.</summary>
    public abstract string ProsesDistribusi(int jumlahUnit);

    public override string ToString() => $"{GetType().Name} - {NamaWilayah} (Stok: {StokSaatIni}/{Kapasitas})";
}
