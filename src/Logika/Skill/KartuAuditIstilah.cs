namespace Logika;

/// <summary>
/// Kartu skill untuk menampilkan petunjuk tambahan pada istilah rantai distribusi.
/// Penanggung jawab: Rexa Matutu Harsaputra
/// </summary>
public class KartuAuditIstilah : KartuSkill
{
    private static readonly IReadOnlyDictionary<string, string> KamusPetunjuk =
        new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["Peran Produsen"] = "Produsen adalah pihak yang menghasilkan atau menambah nilai guna barang/jasa.",
            ["Peran Distributor"] = "Distributor bertugas menyalurkan barang dari produsen hingga sampai ke konsumen.",
            ["Peran Konsumen"] = "Konsumen adalah pihak yang menggunakan atau menghabiskan nilai guna barang/jasa.",
            ["Alur Rantai Distribusi"] = "Perhatikan urutan aliran barang dari pembuat awal, penyalur, hingga pengguna akhir.",
            ["Fungsi Nilai Guna Distribusi"] = "Distribusi menambah nilai guna tempat, waktu, dan kepemilikan suatu barang.",
            ["Saluran Distribusi Langsung"] = "Barang berpindah langsung dari produsen ke konsumen tanpa perantara pedagang.",
            ["Saluran Distribusi Semi-Langsung"] = "Penyaluran memakai satu perantara khusus/gerai resmi yang masih terhubung dengan produsen.",
            ["Saluran Distribusi Tidak Langsung"] = "Penyaluran melibatkan pedagang perantara seperti grosir dan pengecer agar menjangkau pasar luas.",
            ["Pemilihan Saluran Distribusi"] = "Sesuaikan panjang saluran dengan sifat barang (tahan lama/cepat rusak), jarak, dan skala produksi.",
            ["Hambatan Infrastruktur"] = "Kendala jalan, jembatan, atau gudang membutuhkan rute alternatif atau fasilitas penyangga.",
            ["Hambatan Cuaca & Alam"] = "Gangguan cuaca diatasi dengan penjadwalan ulang, stok pengaman, dan penyesuaian moda angkut.",
            ["Penanganan Kelangkaan Barang"] = "Kelangkaan diatasi dengan melepas stok cadangan, operasi pasar, dan melancarkan pasokan.",
            ["Efisiensi Biaya Angkut"] = "Ongkos kirim dapat ditekan dengan menggabungkan muatan (konsolidasi) dan memilih rute/moda hemat."
        };

    public KartuAuditIstilah()
        : base("Audit Istilah", "Memberikan petunjuk konsep istilah pada tantangan aktif.", 50m)
    {
    }

    public override bool CekSyarat(SesiSimulasi sesi)
    {
        return base.CekSyarat(sesi) && sesi.TantanganAktif != null;
    }

    public override string AktifkanEfek(SesiSimulasi sesi)
    {
        ValidasiAktivasi(sesi);

        TantanganDistribusi tantangan = sesi.TantanganAktif
            ?? throw new InvalidOperationException("Tidak ada tantangan aktif untuk diaudit.");

        SudahDipakai = true;
        sesi.UbahAnggaran(-BiayaAnggaran);

        string petunjukKonsep = KamusPetunjuk.TryGetValue(tantangan.SubKonsep, out string? definisi)
            ? definisi
            : $"Fokus pada konsep '{tantangan.SubKonsep}' dan cocokkan dengan peran pelaku atau jalur pada skenario.";

        string eliminasiOpsi = CariPetunjukEliminasi(tantangan);
        return $"Kartu {NamaKartu} aktif! [{tantangan.SubKonsep}] {petunjukKonsep}{eliminasiOpsi}";
    }

    private static string CariPetunjukEliminasi(TantanganDistribusi tantangan)
    {
        if (tantangan.DaftarOpsi.Count < 3)
            return string.Empty;

        int kandidatSalah = (tantangan.IndeksJawabanBenar + 1) % tantangan.DaftarOpsi.Count;
        return $" Catatan eliminasi: pilihan \"{tantangan.DaftarOpsi[kandidatSalah]}\" bukan jawaban yang paling tepat.";
    }

    public override string ToString() => $"{base.ToString()} -> Petunjuk konsep aktif";
}
