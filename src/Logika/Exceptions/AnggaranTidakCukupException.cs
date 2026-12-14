namespace Logika;

/// <summary>
/// Exception kustom (K5) ketika anggaran distribusi tidak mencukupi untuk menjalankan aksi atau kartu skill.
/// Penanggung jawab: Rexa Matutu Harsaputra
/// </summary>
public class AnggaranTidakCukupException : Exception
{
    public decimal? AnggaranTersedia { get; private set; }
    public decimal? BiayaDibutuhkan { get; private set; }

    public AnggaranTidakCukupException()
        : base("Anggaran distribusi tidak mencukupi untuk menjalankan aksi ini.")
    {
    }

    public AnggaranTidakCukupException(string pesan) : base(pesan)
    {
    }

    public AnggaranTidakCukupException(string pesan, decimal anggaranTersedia, decimal biayaDibutuhkan)
        : base(pesan)
    {
        AnggaranTersedia = anggaranTersedia;
        BiayaDibutuhkan = biayaDibutuhkan;
    }

    public AnggaranTidakCukupException(string pesan, Exception innerException) : base(pesan, innerException)
    {
    }
}
