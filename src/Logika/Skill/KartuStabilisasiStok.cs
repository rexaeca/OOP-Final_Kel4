namespace Logika;

/// <summary>
/// Kartu skill untuk menambah cadangan stok barang guna mencegah kelangkaan.
/// </summary>
public class KartuStabilisasiStok : KartuSkill
{
    private int _tambahanStok;

    public int TambahanStok
    {
        get => _tambahanStok;
        private set
        {
            if (value <= 0 || value > 100)
                throw new ArgumentOutOfRangeException(nameof(TambahanStok), "Tambahan stok harus antara 1 sampai 100 persen.");
            _tambahanStok = value;
        }
    }

    public KartuStabilisasiStok(int tambahanStok = 20)
        : base("Stabilisasi Stok", "Menambah persediaan stok cadangan agar tidak terjadi kelangkaan.", 150m)
    {
        TambahanStok = tambahanStok;
    }

    public override string AktifkanEfek(SesiSimulasi sesi)
    {
        ValidasiAktivasi(sesi);

        int stokSebelum = sesi.StokPersen;
        SudahDipakai = true;
        sesi.UbahAnggaran(-BiayaAnggaran);
        sesi.UbahStok(TambahanStok);

        return $"Kartu {NamaKartu} aktif! Stok cadangan meningkat dari {stokSebelum}% menjadi {sesi.StokPersen}% (+{TambahanStok}% maksimal 100%).";
    }

    public override string ToString() => $"{base.ToString()} -> +{TambahanStok}% stok";
}
