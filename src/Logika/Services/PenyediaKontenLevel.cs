namespace Logika;

/// <summary>
/// Menyediakan konten 3 level &amp; 30 butir tantangan Rantai Distribusi Barang (P1, P2).
/// </summary>
public static class PenyediaKontenLevel
{
    public const int JumlahLevel = 3;

    public static List<TantanganDistribusi> AmbilTantanganByLevel(int level)
    {
        return level switch
        {
            1 => BuatTantanganLevel1(),
            2 => BuatTantanganLevel2(),
            3 => BuatTantanganLevel3(),
            _ => throw new ArgumentOutOfRangeException(nameof(level), "Level harus bernilai 1, 2, atau 3.")
        };
    }

    private static List<TantanganDistribusi> BuatTantanganLevel1()
    {
        return new List<TantanganDistribusi>
        {
            new TantanganDistribusi(
                id: 101,
                level: 1,
                subKonsep: "Peran Distributor",
                narasiSkenario: "Petani di desa memanen beras dalam jumlah melimpah, sedangkan warga di perkotaan kekurangan pasokan beras. Pihak mana yang bertugas menyalurkan beras tersebut dari desa ke kota?",
                daftarOpsi: new[] { "Produsen", "Distributor", "Konsumen", "Pengawas Mutu" },
                indeksJawabanBenar: 1,
                penjelasanEdukasi: "Distributor berperan menyalurkan barang dari produsen di daerah penghasil kepada konsumen di daerah yang membutuhkan."
            ),
            new TantanganDistribusi(
                id: 102,
                level: 1,
                subKonsep: "Peran Produsen",
                narasiSkenario: "Pak Budi mengolah kacang kedelai menjadi tempe di usaha rumahannya lalu menjualnya ke pedagang pasar. Dalam kegiatan ekonomi, peran utama Pak Budi adalah sebagai...",
                daftarOpsi: new[] { "Produsen", "Konsumen", "Distributor", "Kurir Pengiriman" },
                indeksJawabanBenar: 0,
                penjelasanEdukasi: "Produsen adalah pelaku ekonomi yang menghasilkan barang atau mengubah bahan baku menjadi barang dengan nilai guna baru."
            ),
            new TantanganDistribusi(
                id: 103,
                level: 1,
                subKonsep: "Peran Konsumen",
                narasiSkenario: "Rani membeli seragam sekolah dan sepatu di toko perlengkapan siswa untuk dipakainya belajar setiap hari. Dalam rantai distribusi, Rani berperan sebagai...",
                daftarOpsi: new[] { "Produsen", "Pedagang Grosir", "Konsumen", "Makelar" },
                indeksJawabanBenar: 2,
                penjelasanEdukasi: "Konsumen adalah pihak akhir yang menggunakan atau memanfaatkan nilai guna barang untuk memenuhi kebutuhan hidup."
            ),
            new TantanganDistribusi(
                id: 104,
                level: 1,
                subKonsep: "Peran Distributor",
                narasiSkenario: "Bu Sari membeli keripik singkong dalam jumlah besar dari pembuatnya, mengemas ulang, lalu menitipkannya ke warung-warung sekitar sekolah. Peran Bu Sari adalah...",
                daftarOpsi: new[] { "Produsen awal", "Konsumen akhir", "Distributor", "Pemasok bahan baku" },
                indeksJawabanBenar: 2,
                penjelasanEdukasi: "Bu Sari berperan sebagai distributor karena memindahkan dan memeratakan ketersediaan produk dari pembuat hingga dekat ke pembeli."
            ),
            new TantanganDistribusi(
                id: 105,
                level: 1,
                subKonsep: "Alur Rantai Distribusi",
                narasiSkenario: "Urutan perpindahan barang yang benar dalam rantai distribusi ekonomi dari proses pembuatan hingga barang dimanfaatkan oleh pembeli akhir adalah...",
                daftarOpsi: new[]
                {
                    "Distributor -> Produsen -> Konsumen",
                    "Produsen -> Konsumen -> Distributor",
                    "Konsumen -> Distributor -> Produsen",
                    "Produsen -> Distributor -> Konsumen"
                },
                indeksJawabanBenar: 3,
                penjelasanEdukasi: "Alur dasar rantai distribusi dimulai dari produsen sebagai pembuat, melewati distributor sebagai penyalur, lalu diterima konsumen."
            ),
            new TantanganDistribusi(
                id: 106,
                level: 1,
                subKonsep: "Peran Konsumen",
                narasiSkenario: "Koperasi sekolah menyediakan buku tulis bercap sekolah. Siswa kelas 8 membeli dan memakai buku tersebut untuk mencatat pelajaran IPS. Siswa tersebut berperan sebagai...",
                daftarOpsi: new[] { "Produsen buku", "Konsumen", "Agen grosir", "Eksportir" },
                indeksJawabanBenar: 1,
                penjelasanEdukasi: "Siswa yang memakai buku untuk belajar mengurangi atau menghabiskan nilai guna barang tersebut, sehingga bertindak sebagai konsumen."
            ),
            new TantanganDistribusi(
                id: 107,
                level: 1,
                subKonsep: "Fungsi Nilai Guna Distribusi",
                narasiSkenario: "Nelayan di pesisir menangkap banyak ikan segar, sementara warga di daerah pegunungan membutuhkannya. Agar ikan memiliki nilai guna tempat yang lebih tinggi di pegunungan, pihak yang paling berperan adalah...",
                daftarOpsi: new[] { "Distributor hasil laut", "Konsumen rumah tangga", "Pembuat jaring ikan", "Petugas parkir pasar" },
                indeksJawabanBenar: 0,
                penjelasanEdukasi: "Kegiatan distribusi memindahkan barang dari lokasi berlebih ke lokasi yang membutuhkan, sehingga meningkatkan nilai guna tempat."
            ),
            new TantanganDistribusi(
                id: 108,
                level: 1,
                subKonsep: "Peran Produsen",
                narasiSkenario: "Sebuah usaha roti membeli tepung terigu untuk dipanggang menjadi roti tawar siap makan, lalu menjualnya ke warga. Dilihat dari barang roti tawar, usaha tersebut berperan sebagai...",
                daftarOpsi: new[] { "Distributor tanpa produksi", "Produsen", "Konsumen akhir roti", "Lembaga pengawas harga" },
                indeksJawabanBenar: 1,
                penjelasanEdukasi: "Usaha roti menciptakan produk baru dari bahan baku tepung sehingga berperan sebagai produsen roti."
            ),
            new TantanganDistribusi(
                id: 109,
                level: 1,
                subKonsep: "Fungsi Nilai Guna Distribusi",
                narasiSkenario: "Pedagang pangan menyimpan sebagian hasil panen jagung di gudang yang aman agar pasokan tetap tersedia saat musim tanam berikutnya. Kegiatan distribusi tersebut menambah...",
                daftarOpsi: new[] { "Nilai guna bentuk", "Nilai guna waktu", "Nilai guna bahan mentah", "Nilai guna warna" },
                indeksJawabanBenar: 1,
                penjelasanEdukasi: "Menyimpan barang agar tersedia pada saat dibutuhkan merupakan fungsi distribusi yang menambah nilai guna waktu."
            ),
            new TantanganDistribusi(
                id: 110,
                level: 1,
                subKonsep: "Alur Rantai Distribusi",
                narasiSkenario: "Manakah pernyataan yang paling tepat menggambarkan hubungan kerja sama antar pelaku dalam rantai distribusi?",
                daftarOpsi: new[]
                {
                    "Produsen dan konsumen selalu bertukar tempat tanpa menghasilkan barang",
                    "Konsumen bertugas membuat barang mentah sebelum diserahkan ke pabrik",
                    "Distributor menjembatani jarak tempat dan waktu antara produsen dan konsumen",
                    "Distribusi hanya berjalan jika barang langsung dibuang setelah dibeli"
                },
                indeksJawabanBenar: 2,
                penjelasanEdukasi: "Produsen, distributor, dan konsumen saling melengkapi; distributor memastikan barang hasil produksi menjangkau konsumen tepat waktu."
            )
        };
    }

    private static List<TantanganDistribusi> BuatTantanganLevel2()
    {
        return new List<TantanganDistribusi>
        {
            new TantanganDistribusi(
                id: 201,
                level: 2,
                subKonsep: "Saluran Distribusi Langsung",
                narasiSkenario: "Petani stroberi di dataran tinggi menjual hasil panennya langsung kepada wisatawan yang berkunjung ke kebun tanpa perantara pedagang lain. Pola ini disebut...",
                daftarOpsi: new[]
                {
                    "Saluran distribusi langsung",
                    "Saluran distribusi semi-langsung",
                    "Saluran distribusi tidak langsung",
                    "Saluran distribusi bertingkat"
                },
                indeksJawabanBenar: 0,
                penjelasanEdukasi: "Saluran distribusi langsung terjadi ketika produsen menyalurkan barang langsung ke konsumen tanpa melalui pedagang perantara."
            ),
            new TantanganDistribusi(
                id: 202,
                level: 2,
                subKonsep: "Saluran Distribusi Semi-Langsung",
                narasiSkenario: "Sebuah pabrik sepatu di Bandung membuka gerai penjualan resmi miliknya sendiri di kota lain sehingga pembeli berbelanja melalui penyalur khusus pabrik tersebut. Pola ini merupakan...",
                daftarOpsi: new[]
                {
                    "Saluran distribusi langsung tanpa tempat jual",
                    "Saluran distribusi semi-langsung",
                    "Saluran distribusi tidak langsung panjang",
                    "Saluran distribusi barter"
                },
                indeksJawabanBenar: 1,
                penjelasanEdukasi: "Saluran semi-langsung menggunakan satu perantara khusus (seperti gerai resmi atau agen milik produsen) sebelum sampai ke konsumen."
            ),
            new TantanganDistribusi(
                id: 203,
                level: 2,
                subKonsep: "Saluran Distribusi Tidak Langsung",
                narasiSkenario: "Pabrik sabun mandi mengirim produknya ke distributor provinsi, lalu ke pedagang grosir kota, kemudian ke warung kelontong sebelum dibeli warga. Saluran ini termasuk...",
                daftarOpsi: new[]
                {
                    "Saluran langsung",
                    "Saluran semi-langsung",
                    "Saluran tidak langsung",
                    "Saluran tunggal tertutup"
                },
                indeksJawabanBenar: 2,
                penjelasanEdukasi: "Saluran tidak langsung melibatkan beberapa perantara independen (seperti grosir dan pengecer) agar barang menjangkau pasar yang luas."
            ),
            new TantanganDistribusi(
                id: 204,
                level: 2,
                subKonsep: "Pemilihan Saluran Distribusi",
                narasiSkenario: "Ibu Dita membuat kue basah tradisional tanpa pengawet yang hanya tahan satu hari dan menjualnya kepada tetangga sekitar rumah. Saluran distribusi yang paling tepat adalah...",
                daftarOpsi: new[]
                {
                    "Tidak langsung melalui tiga grosir antarprovinsi",
                    "Langsung dari pembuat ke konsumen sekitar",
                    "Semi-langsung lewat kapal kargo antarpulau",
                    "Disimpan di gudang grosir selama sebulan"
                },
                indeksJawabanBenar: 1,
                penjelasanEdukasi: "Barang yang cepat rusak atau tidak tahan lama paling cocok memakai saluran distribusi langsung agar segera dikonsumsi."
            ),
            new TantanganDistribusi(
                id: 205,
                level: 2,
                subKonsep: "Saluran Distribusi Tidak Langsung",
                narasiSkenario: "Mengapa produsen makanan kemasan tahan lama berskala nasional lebih sering memilih saluran distribusi tidak langsung?",
                daftarOpsi: new[]
                {
                    "Karena konsumen dilarang membeli produk di toko terdekat",
                    "Karena produk tidak boleh bertahan lebih dari satu jam",
                    "Karena membutuhkan jangkauan luas hingga ke warung dan minimarket pelosok",
                    "Karena pabrik tidak mampu memproduksi lebih dari sepuluh kemasan"
                },
                indeksJawabanBenar: 2,
                penjelasanEdukasi: "Produk massal yang tahan lama memerlukan jaringan grosir dan pengecer agar tersebar merata ke berbagai daerah."
            ),
            new TantanganDistribusi(
                id: 206,
                level: 2,
                subKonsep: "Saluran Distribusi Semi-Langsung",
                narasiSkenario: "Perhatikan alur berikut: Pengrajin Batik -> Toko Mitra Resmi Batik Daerah -> Pembeli. Alur dengan satu penyalur resmi terhubung dengan produsen tersebut termasuk...",
                daftarOpsi: new[]
                {
                    "Saluran langsung",
                    "Saluran semi-langsung",
                    "Saluran tidak langsung panjang",
                    "Saluran tanpa penyalur"
                },
                indeksJawabanBenar: 1,
                penjelasanEdukasi: "Adanya satu penyalur resmi yang bekerja sama khusus menjembatani produsen dan pembeli adalah ciri saluran semi-langsung."
            ),
            new TantanganDistribusi(
                id: 207,
                level: 2,
                subKonsep: "Saluran Distribusi Langsung",
                narasiSkenario: "Penjahit seragam sekolah mengukur langsung badan siswa lalu menyerahkan seragam jadinya langsung kepada siswa tersebut. Alasan saluran langsung cocok di sini adalah...",
                daftarOpsi: new[]
                {
                    "Barang dibuat sesuai ukuran dan pesanan khusus tiap konsumen",
                    "Seragam harus dikirim ke ribuan toko grosir luar negeri",
                    "Penjahit membutuhkan makelar dan agen bertingkat",
                    "Siswa tidak perlu mengetahui ukuran bajunya sendiri"
                },
                indeksJawabanBenar: 0,
                penjelasanEdukasi: "Jasa atau produk pesanan khusus (custom) paling efektif disalurkan secara langsung agar sesuai permintaan konsumen."
            ),
            new TantanganDistribusi(
                id: 208,
                level: 2,
                subKonsep: "Saluran Distribusi Tidak Langsung",
                narasiSkenario: "Dalam saluran distribusi tidak langsung, pihak yang membeli barang dalam jumlah sangat besar dari pabrik untuk dipecah dan dijual ke warung-warung kecil disebut...",
                daftarOpsi: new[]
                {
                    "Konsumen akhir",
                    "Pedagang besar (grosir)",
                    "Produsen bahan mentah",
                    "Peminjam modal"
                },
                indeksJawabanBenar: 1,
                penjelasanEdukasi: "Pedagang besar (grosir) membeli stok dalam partai besar dari produsen dan mendistribusikannya ke pedagang eceran."
            ),
            new TantanganDistribusi(
                id: 209,
                level: 2,
                subKonsep: "Saluran Distribusi Semi-Langsung",
                narasiSkenario: "Sebuah merek kendaraan menyalurkan produknya hanya lewat dealer resmi merek tersebut kepada pembeli. Saluran ini disebut semi-langsung karena...",
                daftarOpsi: new[]
                {
                    "Tidak ada transaksi jual beli antara dealer dan pembeli",
                    "Pembeli harus merakit sendiri kendaraannya di pabrik",
                    "Produsen memakai satu penyalur resmi sebelum sampai ke konsumen",
                    "Barang melewati empat tingkat grosir pasar tradisional"
                },
                indeksJawabanBenar: 2,
                penjelasanEdukasi: "Dealer resmi bertindak sebagai satu perantara khusus yang mewakili produsen, khas saluran semi-langsung."
            ),
            new TantanganDistribusi(
                id: 210,
                level: 2,
                subKonsep: "Pemilihan Saluran Distribusi",
                narasiSkenario: "Jika kamu mengelola distribusi pabrik pulpen yang memproduksi jutaan unit per bulan untuk siswa di seluruh Indonesia, saluran yang paling efisien adalah...",
                daftarOpsi: new[]
                {
                    "Saluran langsung agar setiap siswa datang sendiri ke pabrik",
                    "Saluran tidak langsung melalui distributor daerah dan toko alat tulis",
                    "Menunggu pembeli perorangan mengirim surat ke gudang pabrik",
                    "Menyimpan seluruh pulpen di pabrik tanpa perantara"
                },
                indeksJawabanBenar: 1,
                penjelasanEdukasi: "Produksi massal berskala nasional membutuhkan saluran tidak langsung agar produk cepat tersedia di toko alat tulis seluruh daerah."
            )
        };
    }

    private static List<TantanganDistribusi> BuatTantanganLevel3()
    {
        return new List<TantanganDistribusi>
        {
            new TantanganDistribusi(
                id: 301,
                level: 3,
                subKonsep: "Hambatan Infrastruktur",
                narasiSkenario: "Jembatan penghubung antarkecamatan rusak akibat banjir sehingga truk pengangkut sayuran tertahan. Solusi cepat agar sayuran tidak membusuk di jalan adalah...",
                daftarOpsi: new[]
                {
                    "Menghentikan pengiriman sayuran ke daerah itu selamanya",
                    "Mengalihkan armada pengiriman lewat jalur alternatif yang aman",
                    "Menurunkan seluruh muatan di pinggir jembatan yang rusak",
                    "Menunggu jembatan selesai dibangun ulang selama berbulan-bulan"
                },
                indeksJawabanBenar: 1,
                penjelasanEdukasi: "Saat infrastruktur jalur utama terputus, pengalihan ke rute alternatif menjaga barang segar tetap sampai sebelum rusak."
            ),
            new TantanganDistribusi(
                id: 302,
                level: 3,
                subKonsep: "Hambatan Cuaca & Alam",
                narasiSkenario: "Gelombang laut tinggi membuat kapal feri pembawa bahan pokok ke sebuah pulau menunda pelayaran selama tiga hari. Langkah antisipasi terbaik agar warga pulau tidak kekurangan stok adalah...",
                daftarOpsi: new[]
                {
                    "Menyiapkan stok penyangga di gudang daerah sebelum musim cuaca buruk",
                    "Melarang warga membeli bahan pokok selama tiga bulan",
                    "Memaksa kapal berlayar menembus badai tanpa keselamatan",
                    "Mengurangi takaran kemasan tanpa memberi tahu pembeli"
                },
                indeksJawabanBenar: 0,
                penjelasanEdukasi: "Stok cadangan (buffer stock) di gudang lokal berfungsi menjaga ketersediaan barang ketika cuaca menghambat pelayaran."
            ),
            new TantanganDistribusi(
                id: 303,
                level: 3,
                subKonsep: "Penanganan Kelangkaan Barang",
                narasiSkenario: "Menjelang hari raya, permintaan minyak goreng melonjak hingga pasokan di pasar menipis dan harga naik. Solusi distribusi yang tepat untuk mengatasi kelangkaan ini adalah...",
                daftarOpsi: new[]
                {
                    "Menahan barang di gudang agar harga jual semakin tinggi",
                    "Menghentikan produksi minyak goreng hingga hari raya selesai",
                    "Menggelar operasi pasar dan menyalurkan stok cadangan ke pasar",
                    "Membatasi pengiriman hanya untuk satu toko besar saja"
                },
                indeksJawabanBenar: 2,
                penjelasanEdukasi: "Operasi pasar dan pelepasan stok cadangan menambah jumlah pasokan di pasar sehingga kelangkaan dan lonjakan harga mereda."
            ),
            new TantanganDistribusi(
                id: 304,
                level: 3,
                subKonsep: "Efisiensi Biaya Angkut",
                narasiSkenario: "Ongkos distribusi meningkat karena beberapa truk kecil berangkat ke kota tujuan yang sama dalam keadaan setengah kosong. Langkah paling efektif untuk menghemat biaya angkut adalah...",
                daftarOpsi: new[]
                {
                    "Menambah truk setengah kosong agar terlihat lebih banyak",
                    "Menggabungkan muatan (konsolidasi) menjadi pengiriman berkapasitas penuh",
                    "Memilih rute memutar paling jauh agar menghabiskan bahan bakar",
                    "Mengirim barang satu per satu menggunakan kendaraan terpisah"
                },
                indeksJawabanBenar: 1,
                penjelasanEdukasi: "Konsolidasi muatan memaksimalkan kapasitas kendaraan sehingga biaya bahan bakar dan sewa angkutan per unit barang menjadi jauh lebih hemat."
            ),
            new TantanganDistribusi(
                id: 305,
                level: 3,
                subKonsep: "Hambatan Infrastruktur",
                narasiSkenario: "Hasil tangkapan ikan di daerah pesisir terpencil sering rusak sebelum dikirim ke kota karena belum tersedia gudang pendingin. Hambatan distribusi ini termasuk masalah...",
                daftarOpsi: new[]
                {
                    "Kelebihan jumlah pembeli di kota besar",
                    "Terlalu murahnya tarif angkutan darat",
                    "Kurangnya sarana infrastruktur penyimpanan dingin",
                    "Terlalu banyak jembatan penghubung desa"
                },
                indeksJawabanBenar: 2,
                penjelasanEdukasi: "Gudang pendingin (cold storage) adalah infrastruktur penting agar produk mudah rusak tetap segar selama menunggu pengiriman."
            ),
            new TantanganDistribusi(
                id: 306,
                level: 3,
                subKonsep: "Hambatan Cuaca & Alam",
                narasiSkenario: "Pada musim kemarau panjang, permukaan air sungai yang biasa dilewati kapal logistik menyusut sehingga kapal besar mudah kandas. Solusi yang paling tepat adalah...",
                daftarOpsi: new[]
                {
                    "Memindahkan muatan ke perahu lebih ringan atau jalur darat",
                    "Memaksa kapal besar melaju hingga tersangkut di dasar sungai",
                    "Menghentikan kiriman kebutuhan pokok sampai musim hujan tiba",
                    "Membuang setengah barang ke sungai agar kapal mengapung"
                },
                indeksJawabanBenar: 0,
                penjelasanEdukasi: "Menyesuaikan moda transportasi dengan kondisi alam menjaga kelancaran arus barang tanpa membahayakan armada."
            ),
            new TantanganDistribusi(
                id: 307,
                level: 3,
                subKonsep: "Penanganan Kelangkaan Barang",
                narasiSkenario: "Petugas menemukan oknum yang sengaja menimbun gula pasir di gudang saat pasokan menipis sehingga warga kesulitan membeli. Tindakan solusi yang tepat adalah...",
                daftarOpsi: new[]
                {
                    "Membiarkan penimbunan terus berlangsung tanpa pengawasan",
                    "Melakukan pengawasan distribusi dan segera menyalurkan stok ke pasar",
                    "Menutup seluruh pasar rakyat agar tidak ada antrean",
                    "Melarang petani tebu memanen hasil kebunnya"
                },
                indeksJawabanBenar: 1,
                penjelasanEdukasi: "Penimbunan memicu kelangkaan buatan; pengawasan dan penyaluran segera ke pasar memulihkan pasokan bagi masyarakat."
            ),
            new TantanganDistribusi(
                id: 308,
                level: 3,
                subKonsep: "Efisiensi Biaya Angkut",
                narasiSkenario: "Pengiriman dari gudang pusat ke tiga kecamatan sering terlambat dan boros bahan bakar karena kurir tidak mengurutkan titik antar. Solusi terbaiknya adalah...",
                daftarOpsi: new[]
                {
                    "Mengirim barang ke luar provinsi dulu sebelum ke kecamatan terdekat",
                    "Mengurangi waktu istirahat pengemudi tanpa mengatur peta jalan",
                    "Menghapus daftar alamat penerima di surat jalan",
                    "Menyusun urutan rute terpendek antarkecamatan sebelum berangkat"
                },
                indeksJawabanBenar: 3,
                penjelasanEdukasi: "Perencanaan rute terpendek mengurangi jarak tempuh, menghemat waktu kirim, dan menekan biaya bahan bakar."
            ),
            new TantanganDistribusi(
                id: 309,
                level: 3,
                subKonsep: "Hambatan Infrastruktur",
                narasiSkenario: "Desa di dataran tinggi memiliki jalan sempit dan menanjak tajam sehingga tidak bisa dilalui truk kontainer besar. Strategi penyaluran yang tepat adalah...",
                daftarOpsi: new[]
                {
                    "Tetap memaksa truk kontainer besar masuk ke jalan sempit desa",
                    "Menyiapkan titik transit di kaki bukit dan memakai pikap/truk kecil",
                    "Meminta seluruh warga desa pindah ke dekat pelabuhan kota",
                    "Menunda pengiriman pangan sampai jalan tol dibangun ke puncak bukit"
                },
                indeksJawabanBenar: 1,
                penjelasanEdukasi: "Menggunakan titik transit (hub) dan armada berukuran sesuai kondisi jalan memastikan barang tetap mencapai wilayah terpencil."
            ),
            new TantanganDistribusi(
                id: 310,
                level: 3,
                subKonsep: "Efisiensi Biaya Angkut",
                narasiSkenario: "Tarif kargo pesawat antarpulau meningkat tajam sehingga biaya kirim barang elektronik dalam jumlah besar menjadi mahal. Untuk barang tidak mudah rusak, solusi hematnya adalah...",
                daftarOpsi: new[]
                {
                    "Mengirim satu per satu memakai layanan udara kilat setiap jam",
                    "Menjual seluruh barang hanya di sekitar bandara asal",
                    "Beralih ke pengiriman kargo laut terjadwal dengan kemasan aman",
                    "Melepas kemasan pelindung agar berat paket berkurang drastis"
                },
                indeksJawabanBenar: 2,
                penjelasanEdukasi: "Untuk barang tahan lama bervolume besar, angkutan laut jauh lebih hemat per unit dibandingkan kargo udara."
            )
        };
    }
}
