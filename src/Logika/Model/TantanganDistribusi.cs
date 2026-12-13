namespace Logika;

/// <summary>
/// Merepresentasikan satu butir tantangan/skenario pada topik Rantai Distribusi Barang.
/// Penanggung jawab: Anggota 2
/// </summary>
public class TantanganDistribusi
{
    private readonly List<string> _daftarOpsi;

    public int Id { get; }
    public int Level { get; }
    public string SubKonsep { get; }
    public string NarasiSkenario { get; }
    public IReadOnlyList<string> DaftarOpsi => _daftarOpsi.AsReadOnly();
    public int IndeksJawabanBenar { get; }
    public string PenjelasanEdukasi { get; }

    public TantanganDistribusi(
        int id,
        int level,
        string subKonsep,
        string narasiSkenario,
        IEnumerable<string> daftarOpsi,
        int indeksJawabanBenar,
        string penjelasanEdukasi)
    {
        if (string.IsNullOrWhiteSpace(narasiSkenario))
            throw new ArgumentException("Narasi skenario tidak boleh kosong.", nameof(narasiSkenario));

        _daftarOpsi = daftarOpsi?.ToList() ?? throw new ArgumentNullException(nameof(daftarOpsi));
        if (_daftarOpsi.Count < 2)
            throw new ArgumentException("Minimal harus ada 2 pilihan jawaban.", nameof(daftarOpsi));

        if (indeksJawabanBenar < 0 || indeksJawabanBenar >= _daftarOpsi.Count)
            throw new ArgumentOutOfRangeException(nameof(indeksJawabanBenar));

        Id = id;
        Level = level;
        SubKonsep = string.IsNullOrWhiteSpace(subKonsep) ? "Umum" : subKonsep;
        NarasiSkenario = narasiSkenario;
        IndeksJawabanBenar = indeksJawabanBenar;
        PenjelasanEdukasi = penjelasanEdukasi ?? string.Empty;
    }
}
