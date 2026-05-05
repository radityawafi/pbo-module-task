using System;


class Orang
{
    public string Nama { get; set; }
    public int Umur { get; set; }

    public Orang(string nama, int umur)
    {
        Nama = nama;
        Umur = umur;
    }
    public virtual void Aktivitas()
    {
        Console.WriteLine($"{Nama} sedang beraktivitas di rumah sakit.");
    }

    public void InfoOrang()
    {
        Console.WriteLine($"Nama: {Nama}, Umur: {Umur} tahun");
    }
}


class Pasien : Orang
{
    public string Keluhan { get; set; }
    public Pasien(string nama, int umur, string keluhan)
        : base(nama,umur)
    {
        Keluhan = keluhan;
    }

    public override void Aktivitas()
    {
        Console.WriteLine($"{Nama} sedang menunggu di ruang tunggu.");
    }

    public void CekKeluhan()
    {
        Console.WriteLine($"Keluhan {Nama}: {Keluhan}");
    }
}

class TenagaMedis : Orang
{
    public string Spesialisasi { get; set; }
    public TenagaMedis(string nama, int umur, string spesialisasi)
        : base(nama,umur)
    {
        Spesialisasi = spesialisasi;
    }

    public override void Aktivitas()
    {
        Console.WriteLine($"{Nama} sedang bertugas sebagai tenaga medis.");
    }

    public void CekSpesialis()
    {
        Console.WriteLine($"{Nama}, spesialisasi: {Spesialisasi}");
    }
}

class Dokter : TenagaMedis
{
    public Dokter(string nama, int umur, string spesialisasi)
        : base(nama, umur, spesialisasi) { }
    
    public override void Aktivitas()
    {
        Console.WriteLine($"Dr.{Nama} memeriksa pasien di poli {Spesialisasi}.");
    }

    public void Diagnosa()
    {
        Console.WriteLine($"Dr. {Nama} sedang melakukan diagnosa.");
    }
}

class Perawat : TenagaMedis
{
    public Perawat(string nama, int umur, string spesialisasi)
        :base(nama, umur, spesialisasi) { }

    public override void Aktivitas()
    {
        Console.WriteLine($"Perawat {Nama} sedang merawat pasien.");
    }

    public void CekPasien()
    {
        Console.WriteLine($"Perawat {Nama} mengecek kondisi pasien.");
    }
}

class PasienAnak : Pasien
{
    public PasienAnak(string nama, int umur, string keluhan)
        :base(nama, umur, keluhan) { }

    public override void Aktivitas()
    {
        Console.WriteLine($"{Nama} bermain di ruang tunggu anak.");
    }
    public void Menangis()
    {
        Console.WriteLine($"{Nama} menangis karena takut disuntik.");
    }
}

class PasienDewasa : Pasien
{
    public PasienDewasa(string nama, int umur, string keluhan)
        :base(nama,umur, keluhan) { }

    public override void Aktivitas()
    {
        Console.WriteLine($"{Nama} membaca koran di ruang tunggu.");
    }
    public void Konsultasi()
    {
        Console.WriteLine($"{Nama} sedang berkonsultasi dengan dokter.");
    }
}

class RumahSakit
{
    private List<Orang> daftarOrang = new List<Orang>();

    public void TambahOrang(Orang orang)
    {
        daftarOrang.Add(orang);
        Console.WriteLine($"[+] {orang.Nama} berhasil ditambahkan.");
    }

    public void DaftarOrang()
    {
        Console.WriteLine("=== DAFTAR SEMUA ORANG ===");
        foreach (var orang in daftarOrang)
        {
            orang.InfoOrang();
        }
    }

    public List<Orang> GetDaftarOrang() { return daftarOrang; }
}

class Program
{
    static void Main(string[] args)
    {
        RumahSakit rs = new RumahSakit();

        Dokter dokter1 = new Dokter("Ahmad Wijaya", 45, "Penyakit Dalam");
        Perawat perawat1 = new Perawat("Budi Sasonto", 30, "Perawatan Umum");
        PasienAnak pasienAnak = new PasienAnak("Reza", 8, "Demam tinggi");
        PasienDewasa pasienDewasa = new PasienDewasa("Hendra", 35, "Sakit kepala");

        rs.TambahOrang(dokter1);
        rs.TambahOrang(perawat1);
        rs.TambahOrang(pasienAnak);
        rs.TambahOrang(pasienDewasa);
        rs.DaftarOrang();


        // soal 1: Aktivitas() pada Dokter & Pasien
        dokter1.Aktivitas();
        pasienDewasa.Aktivitas();

        // Soal 2: Diagnosa() pada Dokter
        dokter1.Diagnosa();

        // Soal 3: Info lengkap Dokter
        Console.WriteLine($"Nama: {dokter1.Nama}");
        Console.WriteLine($"Umur: {dokter1.Umur}");
        Console.WriteLine($"Spesialisasi: {dokter1.Spesialisasi}");

        // Soal 4: Menangis() pada PasienAnak
        pasienAnak.Menangis();

        // Soal 5 Variabel Orang berisi objek Perawat
        Orang orangPerawat = perawat1;
        orangPerawat.Aktivitas();

        //soal 6: Polymorphyism Loop
        foreach (Orang o in rs.GetDaftarOrang()) { o.Aktivitas(); }


    }
}