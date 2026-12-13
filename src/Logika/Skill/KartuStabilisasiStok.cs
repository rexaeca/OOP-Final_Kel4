namespace Logika;

/// <summary>
/// Kartu skill untuk menambah cadangan stok barang guna mencegah kelangkaan.
/// Penanggung jawab: Rexa Matutu Harsaputra
/// </summary>
public class KartuStabilisasiStok : KartuSkill
{
    private readonly int _tambahanStok;

    public KartuStabilisasiStok(int tambahanStok = 20)
        : base("Stabilisasi Stok", "Menambah persediaan stok cadangan agar tidak terjadi kelangkaan.", 150m)
    {
        _tambahanStok = tambahanStok;
    }

    public override string AktifkanEfek(SesiSimulasi sesi)
    {
        // TODO: Implementasi penambahan stok pada sesi simulasi
        SudahDipakai = true;
        sesi.UbahAnggaran(-BiayaAnggaran);
        sesi.UbahStok(_tambahanStok);
        return $"Kartu {NamaKartu} aktif! Stok cadangan bertambah +{_tambahanStok}%.";
    }
}
