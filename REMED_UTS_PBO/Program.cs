using System;
using System.Collections.Generic;

class PesananKopi
{
    private string namaPelanggan;
    private string nomorAntrian;
    private string menuKopi;

    public PesananKopi(string namaPelanggan, string nomorAntrian, string menuKopi)
    {
        this.namaPelanggan = namaPelanggan;
        this.nomorAntrian = nomorAntrian;
        this.menuKopi = menuKopi;
    }

    public string NamaPelanggan
    {
        get { return namaPelanggan; }
        set { namaPelanggan = value; }
    }

    public string NomorAntrian
    {
        get { return nomorAntrian; }
        set { nomorAntrian = value; }
    }

    public string MenuKopi
    {
        get { return menuKopi; }
        set { menuKopi = value; }
    }

    public void tampilInfo()
    {
        Console.WriteLine($"Nama : {namaPelanggan} | Nomor : {nomorAntrian} | Menu : {menuKopi}");
    }

    public virtual double HitungTotalBayar()
    {
        return 0;
    }
}

class PesananDinIn : PesananKopi
{
    private double hargaPerCup;
    private int jumlahCup;

    public PesananDinIn(string namaPelanggan, string nomorAntrian, string menuKopi, double hargaPerCup, int jumlahCup)
        : base(namaPelanggan, nomorAntrian, menuKopi)
    {
        this.hargaPerCup = hargaPerCup;
        this.jumlahCup = jumlahCup;
    }

    public double HargaPerCup
    {
        get { return hargaPerCup; }
        set { hargaPerCup = value; }
    }

    public int JumlahCup
    {
        get { return jumlahCup; }
        set { jumlahCup = value; }
    }

    public override double HitungTotalBayar()
    {
        return jumlahCup * hargaPerCup;
    }
}

class PesananTakeAway : PesananKopi
{
    private double hargaPerCup;
    private double biayaKemasan;
    private int jumlahCup;

    public PesananTakeAway(string namaPelanggan, string nomorAntrian, string menuKopi, double hargaPerCup, double biayaKemasan, int jumlahCup)
        : base(namaPelanggan, nomorAntrian, menuKopi)
    {
        this.hargaPerCup = hargaPerCup;
        this.biayaKemasan = biayaKemasan;
        this.jumlahCup = jumlahCup;
    }

    public double HargaPerCup
    {
        get { return hargaPerCup; }
        set { hargaPerCup = value; }
    }

    public double BiayaKemasan
    {
        get { return biayaKemasan; }
        set { biayaKemasan = value; }
    }

    public int JumlahCup
    {
        get { return jumlahCup; }
        set { jumlahCup = value; }
    }

    public override double HitungTotalBayar()
    {
        return (hargaPerCup * jumlahCup) + biayaKemasan;
    }
}

class Program
{
    static void Main(string[] args)
    {
        PesananTakeAway pesanan1 = new PesananTakeAway("Siti", "001", "Latte", 25000, 3000, 2);
        pesanan1.tampilInfo();
        Console.WriteLine($"Total Bayar: {pesanan1.HitungTotalBayar()}");
    }
}