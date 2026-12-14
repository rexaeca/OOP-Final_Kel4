namespace Logika;

/// <summary>
/// Pengendali inti simulasi Rantai Distribusi Barang (K1, K2, K4, K5, K6, K7).
/// Penanggung jawab: Anggota 2
/// </summary>
public class SesiSimulasi : IDisposable
{
    private readonly IPenyimpanan _penyimpanan;
    private readonly IPenilaiKeputusan _penilai;
    private readonly List<TantanganDistribusi> _daftarTantangan;
    private readonly List<KartuSkill> _daftarKartu;
    private readonly Dictionary<string, int> _frekuensiSalah = new();
    private bool _disposed;

    public int LevelAktif { get; }
    public decimal Anggaran { get; private set; }
    public int StokPersen { get; private set; }
    public int Skor { get; private set; }
    public int IndeksTantanganSaatIni { get; private set; }

    public IReadOnlyList<TantanganDistribusi> DaftarTantangan => _daftarTantangan.AsReadOnly();
    public IReadOnlyList<KartuSkill> DaftarKartu => _daftarKartu.AsReadOnly();
    public IReadOnlyDictionary<string, int> FrekuensiSalah => _frekuensiSalah;

    public TantanganDistribusi? TantanganAktif =>
        IndeksTantanganSaatIni < _daftarTantangan.Count ? _daftarTantangan[IndeksTantanganSaatIni] : null;

    // Event (K6) untuk memperbarui UI Windows Forms tanpa ketergantungan ke Form
    public event Action<decimal, int, int>? StatusBerubah;
    public event Action<int, string>? LevelSelesai;

    // Konstruktor berantai : this(...) (K5)
    public SesiSimulasi(int level, IPenyimpanan penyimpanan)
        : this(level, penyimpanan, new PenilaiAdaptif())
    {
    }

    // Dependency Injection lewat konstruktor (K4)
    public SesiSimulasi(int level, IPenyimpanan penyimpanan, IPenilaiKeputusan penilai)
    {
        _penyimpanan = penyimpanan ?? throw new ArgumentNullException(nameof(penyimpanan));
        _penilai = penilai ?? throw new ArgumentNullException(nameof(penilai));

        LevelAktif = level;
        Anggaran = 1000m;
        StokPersen = 80;
        Skor = 0;
        IndeksTantanganSaatIni = 0;

        _daftarTantangan = PenyediaKontenLevel.AmbilTantanganByLevel(level);
        _daftarKartu = new List<KartuSkill>
        {
            new KartuSubsidiOngkir(),
            new KartuAuditIstilah(),
            new KartuStabilisasiStok()
        };
    }

    public HasilEvaluasi ProsesJawaban(int indeksPilihan, int sisaWaktuDetik = 20)
    {
        var tantangan = TantanganAktif ?? throw new InvalidOperationException("Tidak ada tantangan aktif.");
        if (indeksPilihan < 0 || indeksPilihan >= tantangan.DaftarOpsi.Count)
        {
            throw new ArgumentOutOfRangeException(
                nameof(indeksPilihan),
                indeksPilihan,
                $"Indeks pilihan harus berada di antara 0 dan {tantangan.DaftarOpsi.Count - 1}.");
        }

        bool benar = indeksPilihan == tantangan.IndeksJawabanBenar;
        int poin = _penilai.HitungSkor(benar, sisaWaktuDetik);

        if (benar)
        {
            Skor += poin;
            UbahStok(5);
        }
        else
        {
            _frekuensiSalah[tantangan.SubKonsep] = _frekuensiSalah.GetValueOrDefault(tantangan.SubKonsep) + 1;
            UbahStok(-10);
        }

        IndeksTantanganSaatIni++;
        StatusBerubah?.Invoke(Anggaran, StokPersen, Skor);

        if (TantanganAktif == null)
        {
            string ringkasanKelemahan = _penilai.AnalisisKelemahan(_frekuensiSalah);
            LevelSelesai?.Invoke(Skor, ringkasanKelemahan);
        }

        return new HasilEvaluasi(benar, poin, tantangan.SubKonsep, tantangan.PenjelasanEdukasi);
    }

    public string GunakanKartuSkill(int indeksKartu)
    {
        if (indeksKartu < 0 || indeksKartu >= _daftarKartu.Count)
            throw new ArgumentOutOfRangeException(nameof(indeksKartu));

        var kartu = _daftarKartu[indeksKartu];
        if (!kartu.CekSyarat(this))
            throw new AnggaranTidakCukupException($"Anggaran tidak cukup atau kartu {kartu.NamaKartu} sudah digunakan.");

        string hasil = kartu.AktifkanEfek(this);
        StatusBerubah?.Invoke(Anggaran, StokPersen, Skor);
        return hasil;
    }

    public void UbahAnggaran(decimal delta)
    {
        Anggaran = Math.Max(0, Anggaran + delta);
    }

    public void UbahStok(int deltaPersen)
    {
        StokPersen = Math.Clamp(StokPersen + deltaPersen, 0, 100);
    }

    public void Dispose()
    {
        if (_disposed) return;
        // TODO: Bersihkan resource sementara sesi jika ada
        _disposed = true;
        GC.SuppressFinalize(this);
    }
}
