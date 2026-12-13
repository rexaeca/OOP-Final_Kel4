namespace Logika;

/// <summary>
/// Exception kustom (K5) ketika anggaran distribusi tidak mencukupi untuk menjalankan aksi atau kartu skill.
/// Penanggung jawab: Rexa Matutu Harsaputra
/// </summary>
public class AnggaranTidakCukupException : Exception
{
    public AnggaranTidakCukupException(string pesan) : base(pesan)
    {
    }

    public AnggaranTidakCukupException(string pesan, Exception innerException) : base(pesan, innerException)
    {
    }
}
