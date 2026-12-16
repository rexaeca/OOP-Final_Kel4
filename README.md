# EcoRoute: Simulasi Rantai Distribusi Barang

Aplikasi pembelajaran desktop berbasis Windows Forms (.NET 8) untuk membantu siswa SMP Kelas 8 memahami konsep abstrak dan istilah pada materi **Rantai Distribusi Barang** (IPS Ekonomi) secara visual, interaktif, dan luring (*offline*).

## Tautan

* Paket rilis (GitHub Releases, zip yang dapat langsung dijalankan): `https://github.com/rexaeca/OOP-Final_Kel4/releases/download/V1/EcoRoute.zip`

## Kelompok

| Nama | NRP | Akun GitHub |
| --- | --- | --- |
| Rexa Matutu Harsaputra | 5025251206 | `rexaeca` |
| Raihan Ahmad Farraszaki | 5025251263 | `reyyzz` |

## Ide dan pembeda

* **Ide dalam satu kalimat:** EcoRoute adalah aplikasi simulasi strategi pada topik Rantai Distribusi Barang berbasis desktop Windows Forms yang dilengkapi Kartu Skill taktis dan diagnosis kelemahan otomatis untuk siswa SMP.
* **Apa yang membuatnya berbeda dari aplikasi serupa lain:** Berbeda dari platform kuis daring seperti Quizizz atau Blooket yang hanya menyajikan pilihan ganda umum dan memerlukan internet, EcoRoute berjalan 100% luring (*offline*), memodelkan alur distribusi multi-pelaku (`Produsen` $\rightarrow$ `Distributor` $\rightarrow$ `Konsumen`) beserta hambatan penyaluran, menyediakan Kartu Skill strategis (`Subsidi Ongkir`, `Audit Istilah`, `Stabilisasi Stok`), serta merangkum sub-konsep terlemah siswa secara otomatis di akhir sesi.

## Untuk guru

* **Mata pelajaran dan jenjang:** Ilmu Pengetahuan Sosial (IPS — Ekonomi), SMP Kelas 8 (dapat digunakan pula untuk pengayaan Kelas 9).
* **Tujuan belajar:**
  1. Siswa dapat membedakan peran produsen, distributor, dan konsumen dalam alur penyaluran barang pada berbagai skenario wilayah.
  2. Siswa dapat menentukan strategi penanganan hambatan distribusi (biaya angkut tinggi, kerusakan jalur, keterlambatan pasokan) untuk menjaga ketersediaan stok dan efisiensi anggaran.
  3. Siswa dapat mengenali dan memperbaiki sub-konsep atau istilah rantai distribusi yang masih sering keliru berdasarkan laporan diagnosis akhir sesi.
* **Cakupan materi (dan sumber rujukannya):**
  * *Level 1:* Peran Pelaku Distribusi (Produsen, Distributor, Konsumen) — 10 skenario.
  * *Level 2:* Jenis Saluran Distribusi (Langsung, Semi-Langsung, Tidak Langsung) — 10 skenario.
  * *Level 3:* Hambatan dan Solusi Rantai Distribusi (infrastruktur, cuaca, kelangkaan, biaya angkut) — 10 skenario.
  * *Sumber rujukan:* Buku Ilmu Pengetahuan Sosial (IPS) SMP Kelas VIII Kurikulum Merdeka (Kemendikbudristek) serta validasi materi oleh Guru IPS/Geografi SMPIT Nurul Fikri Boarding School Bogor.
* **Cara menjalankan dan memakai:**
  1. **Menjalankan aplikasi:** Unduh berkas `.zip` dari halaman **Releases**, ekstrak seluruh isinya ke satu folder, lalu klik ganda `Aplikasi.exe` (tidak memerlukan instalasi Visual Studio maupun koneksi internet).
  2. **Memakai aplikasi:** Pada layar utama, baca ringkasan petunjuk bermain dan pilih Level 1, 2, atau 3. Amati kondisi anggaran, stok, serta narasi hambatan distribusi pada layar simulasi; gunakan **Kartu Skill** bila diperlukan, lalu pilih kebijakan yang tepat. Setiap keputusan langsung menampilkan penjelasan edukatif, dan di akhir sesi aplikasi menampilkan skor, bintang, serta analisis topik yang perlu dipelajari ulang.

## Rancangan

Arsitektur aplikasi memisahkan sepenuhnya logika bisnis murni di proyek `src/Logika` dari antarmuka pengguna di proyek `src/Aplikasi` (`K7`). Beberapa pola desain yang diterapkan secara sengaja:

* **Strategy Pattern (`IPenilaiKeputusan`):** Memisahkan algoritma perhitungan skor dan analisis kelemahan melalui `PenilaiStandar` dan `PenilaiAdaptif`, yang disuntikkan ke `SesiSimulasi` melalui konstruktor (*Dependency Injection*).
* **Polymorphism & Template Behavior (`KartuSkill`):** `KartuSkill` mendefinisikan kontrak `CekSyarat` (virtual) dan `AktifkanEfek` (abstract) yang di-override oleh `KartuSubsidiOngkir`, `KartuAuditIstilah`, dan `KartuStabilisasiStok` tanpa pemeriksaan tipe manual.
* **Observer / Event-Driven UI (`K6`):** `SesiSimulasi` memicu *event* perubahan status dan penyelesaian level yang dilanggankan (`+=`) oleh `FormSimulasi` untuk memperbarui tampilan secara otomatis.

```mermaid
classDiagram
    class SesiSimulasi {
        <<IDisposable>>
        -decimal _anggaran
        -List~TantanganDistribusi~ _daftarTantangan
        +IReadOnlyList~TantanganDistribusi~ DaftarTantangan
        +event StatusBerubah
        +event LevelSelesai
        +ProsesJawaban(int indeks) HasilEvaluasi
        +PakaiKartu(KartuSkill kartu) string
        +Dispose() void
    }

    class IPenyimpanan {
        <<interface>>
        +Muat(string kunci) string
        +Simpan(string kunci, string nilai) void
    }

    class IPenilaiKeputusan {
        <<interface>>
        +HitungSkor(bool benar, int sisaWaktu) int
        +AnalisisKelemahan(Dictionary~string, int~ riwayatSalah) string
    }

    class KartuSkill {
        <<abstract>>
        +string NamaKartu
        +int BiayaEnergi
        +virtual CekSyarat(SesiSimulasi sesi) bool
        +abstract AktifkanEfek(SesiSimulasi sesi) string
        +override ToString() string
    }

    class PelakuEkonomi {
        <<abstract>>
        +string Nama
        +string Wilayah
        +abstract DeskripsiPeran() string
    }

    SesiSimulasi --> IPenyimpanan : DI
    SesiSimulasi --> IPenilaiKeputusan : DI
    SesiSimulasi o-- KartuSkill : memiliki
    IPenyimpanan <|.. PenyimpananBerkas
    IPenyimpanan <|.. PenyimpananMemori
    IPenilaiKeputusan <|.. PenilaiStandar
    IPenilaiKeputusan <|.. PenilaiAdaptif
    KartuSkill <|-- KartuSubsidiOngkir
    KartuSkill <|-- KartuAuditIstilah
    KartuSkill <|-- KartuStabilisasiStok
    PelakuEkonomi <|-- Produsen
    PelakuEkonomi <|-- Distributor
    PelakuEkonomi <|-- Konsumen
```

## Cara menjalankan (untuk pengembang)

```bash
dotnet run --project src/Aplikasi     # menjalankan aplikasi
```

## Membuat paket rilis

```bash
dotnet publish src/Aplikasi -c Release -r win-x64 --self-contained true -o terbit
```

Kompres folder `terbit` menjadi zip, lalu unggah ke GitHub Releases di repo ini (tab Releases > Draft a new release). Salin tautannya ke bagian **Tautan** di atas. Uji paket itu di komputer lain sebelum pos berikutnya.

## Status persyaratan

| ID | Persyaratan | Status | Catatan |
| --- | --- | --- | --- |
| P1-P7 | Produk (ide, pedagogi, dapat dijalankan, progres, etika, uji coba, panduan) | selesai | 3 level (30 butir tantangan distribusi), umpan balik edukatif, penyimpanan JSON luring di `%AppData%`. |
| K1-K5 | Enkapsulasi, komposisi/pewarisan, polimorfisme, abstract/interface/DI, exception/life cycle | selesai | Hierarki `KartuSkill` & `PelakuEkonomi`, DI pada `IPenyimpanan` & `IPenilaiKeputusan`, 2 custom exception & `IDisposable`. |
| K6 | Event | selesai | Event pada `SesiSimulasi` dilanggankan oleh `FormSimulasi` untuk pembaruan status real-time. |
| K7 | Logika murni | selesai | Proyek `src/Logika` bebas dari referensi `System.Windows.Forms` maupun tipe grafis. |

## Yang belum selesai

tidak ada *(sesuaikan jika masih ada tahap uji coba pengguna akhir atau unggah paket rilis final)*