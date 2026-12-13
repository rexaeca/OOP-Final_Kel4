namespace Logika;

/// <summary>
/// Kartu skill untuk menampilkan petunjuk tambahan pada istilah rantai distribusi.
/// Penanggung jawab: Rexa Matutu Harsaputra
/// </summary>
public class KartuAuditIstilah : KartuSkill
{
    public KartuAuditIstilah()
        : base("Audit Istilah", "Memberikan petunjuk konsep istilah pada tantangan aktif.", 50m)
    {
    }

    public override string AktifkanEfek(SesiSimulasi sesi)
    {
        // TODO: Implementasi logika bantuan petunjuk istilah pada tantangan aktif
        SudahDipakai = true;
        sesi.UbahAnggaran(-BiayaAnggaran);
        return $"Kartu {NamaKartu} aktif! Petunjuk sub-konsep ditampilkan untuk membantu analisis.";
    }
}
