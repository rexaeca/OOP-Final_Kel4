namespace Logika;

/// <summary>
/// Kartu skill untuk menekan biaya transportasi distribusi saat jalur terhambat.
/// Penanggung jawab: Rexa Matutu Harsaputra
/// </summary>
public class KartuSubsidiOngkir : KartuSkill
{
    private readonly decimal _nilaiSubsidi;

    public KartuSubsidiOngkir(decimal nilaiSubsidi = 250m)
        : base("Subsidi Ongkir", "Menambah anggaran subsidi transportasi distribusi.", 100m)
    {
        _nilaiSubsidi = nilaiSubsidi;
    }

    public override string AktifkanEfek(SesiSimulasi sesi)
    {
        // TODO: Kurangi biaya anggaran & tambahkan subsidi ongkir ke sesi
        SudahDipakai = true;
        sesi.UbahAnggaran(-BiayaAnggaran + _nilaiSubsidi);
        return $"Kartu {NamaKartu} aktif! Anggaran distribusi bertambah bersih {_nilaiSubsidi - BiayaAnggaran:N0}.";
    }
}
