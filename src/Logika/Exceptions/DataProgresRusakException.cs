namespace Logika;

/// <summary>
/// Exception kustom (K5) ketika berkas atau data progres yang dimuat dari penyimpanan rusak/tidak valid.
/// Penanggung jawab: Rexa Matutu Harsaputra
/// </summary>
public class DataProgresRusakException : Exception
{
    public DataProgresRusakException()
        : base("Data progres pembelajaran rusak atau tidak valid.")
    {
    }

    public DataProgresRusakException(string pesan) : base(pesan)
    {
    }

    public DataProgresRusakException(string pesan, Exception innerException) : base(pesan, innerException)
    {
    }
}
