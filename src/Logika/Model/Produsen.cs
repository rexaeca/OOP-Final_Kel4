namespace Logika;

/// <summary>
/// Kelas turunan PelakuEkonomi yang memproduksi barang di wilayah asal.
/// Penanggung jawab: Anggota 2
/// </summary>
public class Produsen : PelakuEkonomi
{
    public string JenisKomoditas { get; }

    public Produsen(string namaWilayah, int kapasitas, int stokAwal, string jenisKomoditas)
        : base(namaWilayah, kapasitas, stokAwal)
    {
        JenisKomoditas = string.IsNullOrWhiteSpace(jenisKomoditas) ? "Komoditas Pokok" : jenisKomoditas;
    }

    public override string ProsesDistribusi(int jumlahUnit)
    {
        // TODO: Implementasi logika produksi & pengiriman barang dari produsen
        return $"Produsen {NamaWilayah} menyiapkan {jumlahUnit} unit {JenisKomoditas}.";
    }
}
