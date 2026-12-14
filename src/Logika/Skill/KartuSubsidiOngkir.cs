namespace Logika;

/// <summary>
/// Kartu skill untuk menekan biaya transportasi distribusi saat jalur terhambat.
/// </summary>
public class KartuSubsidiOngkir : KartuSkill
{
    private decimal _nilaiSubsidi;

    public decimal NilaiSubsidi
    {
        get => _nilaiSubsidi;
        private set
        {
            if (value <= 0)
                throw new ArgumentOutOfRangeException(nameof(NilaiSubsidi), "Nilai subsidi harus lebih besar dari nol.");
            _nilaiSubsidi = value;
        }
    }

    public KartuSubsidiOngkir(decimal nilaiSubsidi = 250m)
        : base("Subsidi Ongkir", "Menambah anggaran subsidi transportasi distribusi.", 100m)
    {
        NilaiSubsidi = nilaiSubsidi;
    }

    public override string AktifkanEfek(SesiSimulasi sesi)
    {
        ValidasiAktivasi(sesi);

        SudahDipakai = true;
        sesi.UbahAnggaran(-BiayaAnggaran);
        sesi.UbahAnggaran(NilaiSubsidi);

        decimal selisihBersih = NilaiSubsidi - BiayaAnggaran;
        return $"Kartu {NamaKartu} aktif! Biaya Rp{BiayaAnggaran:N0} dibayar dan subsidi Rp{NilaiSubsidi:N0} cair (selisih bersih Rp{selisihBersih:N0}).";
    }

    public override string ToString() => $"{base.ToString()} -> Subsidi Rp{NilaiSubsidi:N0}";
}
