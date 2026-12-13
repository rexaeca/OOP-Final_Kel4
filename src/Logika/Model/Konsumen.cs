namespace Logika;

/// <summary>
/// Kelas turunan PelakuEkonomi yang menerima dan mengonsumsi barang di wilayah tujuan.
/// Penanggung jawab: Anggota 2
/// </summary>
public class Konsumen : PelakuEkonomi
{
    public int KebutuhanMinimum { get; }

    public Konsumen(string namaWilayah, int kapasitas, int stokAwal, int kebutuhanMinimum)
        : base(namaWilayah, kapasitas, stokAwal)
    {
        KebutuhanMinimum = kebutuhanMinimum < 0 ? 0 : kebutuhanMinimum;
    }

    public override string ProsesDistribusi(int jumlahUnit)
    {
        // TODO: Implementasi logika penerimaan barang & perhitungan kepuasan konsumen
        return $"Konsumen {NamaWilayah} menerima {jumlahUnit} unit barang.";
    }
}
