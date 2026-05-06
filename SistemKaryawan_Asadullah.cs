using System;
using System.Collections.Generic;

//KELAS INDUK
class Karyawan
{
    public string Nama;
    public int Gaji;

    public Karyawan(string nama, int gaji)
    {
        Nama = nama;
        Gaji = gaji;
    }

    public virtual void Kerja()
    {
        Console.WriteLine(Nama + " sedang bekerja.");
    }

    public virtual void InfoKaryawan()
    {
        Console.WriteLine("Nama: " + Nama);
        Console.WriteLine("Gaji: " + Gaji);
    }
}

//KARYAWAN TETAP
class Tetap : Karyawan
{
    public int Tunjangan;

    public Tetap(string nama, int gaji, int tunjangan)
        : base(nama, gaji)
    {
        Tunjangan = tunjangan;
    }

    public int HitungGajiTotal()
    {
        return Gaji + Tunjangan;
    }

    public override void InfoKaryawan()
    {
        base.InfoKaryawan();
        Console.WriteLine("Tunjangan: " + Tunjangan);
        Console.WriteLine("Total Gaji: " + HitungGajiTotal());
    }
}

//MANAGER
class Manager : Tetap
{
    public Manager(string nama, int gaji, int tunjangan)
        : base(nama, gaji, tunjangan)
    {
    }

    public override void Kerja()
    {
        Console.WriteLine(Nama + " bekerja sebagai Manager (mengelola tim).");
    }

    public void Memimpin()
    {
        Console.WriteLine(Nama + " sedang memimpin tim.");
    }
}

//STAFF
class Staff : Tetap
{
    public Staff(string nama, int gaji, int tunjangan)
        : base(nama, gaji, tunjangan)
    {
    }

    public override void Kerja()
    {
        Console.WriteLine(Nama + " bekerja sebagai Staff (menjalankan tugas).");
    }

    public void KerjakanTugas()
    {
        Console.WriteLine(Nama + " sedang mengerjakan tugas.");
    }
}

//KONTRAK
class Kontrak : Karyawan
{
    public int Durasi;

    public Kontrak(string nama, int gaji, int durasi)
        : base(nama, gaji)
    {
        Durasi = durasi;
    }

    public void CekKontrak()
    {
        Console.WriteLine("Durasi kontrak: " + Durasi + " bulan");
    }
}

// ================= MAGANG =================
class Magang : Kontrak
{
    public Magang(string nama, int gaji, int durasi)
        : base(nama, gaji, durasi)
    {
    }

    public override void Kerja()
    {
        Console.WriteLine(Nama + " bekerja sebagai Magang.");
    }

    public void Belajar()
    {
        Console.WriteLine(Nama + " sedang belajar di perusahaan.");
    }
}

//FREELANCER
class Freelancer : Kontrak
{
    public Freelancer(string nama, int gaji, int durasi)
        : base(nama, gaji, durasi)
    {
    }

    public override void Kerja()
    {
        Console.WriteLine(Nama + " bekerja sebagai Freelancer.");
    }

    public void AmbilProyek()
    {
        Console.WriteLine(Nama + " sedang mengambil proyek.");
    }
}

//PERUSAHAAN
class Perusahaan
{
    private List<Karyawan> daftar = new List<Karyawan>();

    public void TambahKaryawan(Karyawan k)
    {
        daftar.Add(k);
    }

    public void DaftarKaryawan()
    {
        foreach (var k in daftar)
        {
            k.InfoKaryawan();
            Console.WriteLine("----------------------");
        }
    }
}

//MAIN
class Program
{
    static void Main(string[] args)
    {
        Perusahaan p = new Perusahaan();

        Manager m = new Manager("Asadullah", 8000000, 2000000);
        Staff s = new Staff("Al", 4000000, 1000000);
        Magang mg = new Magang("Fatih", 1000000, 3);
        Freelancer f = new Freelancer("Hasibuan", 3000000, 6);

        p.TambahKaryawan(m);
        p.TambahKaryawan(s);
        p.TambahKaryawan(mg);
        p.TambahKaryawan(f);

        Console.WriteLine("=== DATA KARYAWAN ===");
        p.DaftarKaryawan();

        Console.WriteLine("\n=== UJI METHOD ===");

        // Soal 1
        m.Kerja();
        f.Kerja();

        // Soal 2
        m.Memimpin();

        // Soal 3
        m.InfoKaryawan();

        // Soal 4
        mg.Belajar();

        // Soal 5 (Polymorphism)
        Karyawan k = new Staff("Eko", 4500000, 1000000);
        k.Kerja();
    }
}