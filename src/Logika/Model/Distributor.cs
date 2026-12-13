namespace Logika;

/// <summary>
/// Kelas turunan PelakuEkonomi yang menyalurkan barang dari produsen ke konsumen.
/// Penanggung jawab: Anggota 2
/// </summary>
public class Distributor : PelakuEkonomi
{
    public decimal BiayaAngkutPerUnit { get; private set; }

    public Distributor(string namaWilayah, int kapasitas, int stokAwal, decimal biayaAngkutPerUnit)
        : base(namaWilayah, kapasitas, stokAwal)
    {
        if (biayaAngkutPerUnit < 0)
            throw new ArgumentException("Biaya angkut tidak boleh negatif.", nameof(biayaAngkutPerUnit));
        BiayaAngkutPerUnit = biayaAngkutPerUnit;
    }

    public void KurangiBiayaAngkut(decimal potongan)
    {
        // TODO: Validasi & kurangi biaya angkut (dipakai oleh KartuSubsidiOngkir)
        BiayaAngkutPerUnit = Math.Max(0, BiayaAngkutPerUnit - potongan);
    }

    public override string ProsesDistribusi(int jumlahUnit)
    {
        // TODO: Implementasi logika penyaluran barang oleh distributor
        return $"Distributor {NamaWilayah} menyalurkan {jumlahUnit} unit barang.";
    }
}
