namespace Logika;

/// <summary>
/// Hasil evaluasi satu langkah/tantangan beserta umpan balik edukatifnya (P2).
/// </summary>
public class HasilEvaluasi
{
    public bool Benar { get; }
    public int SkorDidapat { get; }
    public string SubKonsep { get; }
    public string PesanEdukasi { get; }

    public HasilEvaluasi(bool benar, int skorDidapat, string subKonsep, string pesanEdukasi)
    {
        Benar = benar;
        SkorDidapat = skorDidapat;
        SubKonsep = subKonsep;
        PesanEdukasi = pesanEdukasi;
    }
}
