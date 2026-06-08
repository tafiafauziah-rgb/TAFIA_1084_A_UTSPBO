using System;
using System.Collections.Generic;

namespace OOPCoffee
{
    
    public abstract class PesananKopi
    {
       
        private string namaPelanggan;
        private string nomorAntrian;
        private string menuKopi;
        protected int jumlahCup;

     
        public PesananKopi(string namaPelanggan, string nomorAntrian, string menuKopi, int jumlahCup)
        {
            this.namaPelanggan = namaPelanggan;
            this.nomorAntrian = nomorAntrian;
            this.menuKopi = menuKopi;
            this.jumlahCup = jumlahCup;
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

        public int JumlahCup
        {
            get { return jumlahCup; }
            set { jumlahCup = value; }
        }

   
        public void TampilInfo()
        {
            Console.Write($"Nama: {namaPelanggan} | No: {nomorAntrian} | Menu: {menuKopi}");
        }

        
        public abstract double HitungTotalBayar();
    }

  
    public class PesananDineIn : PesananKopi
    {
        private double hargaPerCup;

        public PesananDineIn(string namaPelanggan, string nomorAntrian, string menuKopi, int jumlahCup, double hargaPerCup)
            : base(namaPelanggan, nomorAntrian, menuKopi, jumlahCup)
        {
            this.hargaPerCup = hargaPerCup;
        }

        public double HargaPerCup
        {
            get { return hargaPerCup; }
            set { hargaPerCup = value; }
        }

     
        public override double HitungTotalBayar()
        {
            return jumlahCup * hargaPerCup;
        }
    }

    public class PesananTakeAway : PesananKopi
    {
        private double hargaPerCup;
        private double biayaKemasan;

        public PesananTakeAway(string namaPelanggan, string nomorAntrian, string menuKopi, int jumlahCup, double hargaPerCup, double biayaKemasan)
            : base(namaPelanggan, nomorAntrian, menuKopi, jumlahCup)
        {
            this.hargaPerCup = hargaPerCup;
            this.biayaKemasan = biayaKemasan;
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

       
        public override double HitungTotalBayar()
        {
            return (jumlahCup * hargaPerCup) + biayaKemasan;
        }
    }

   
    public class Transaksi
    {
        private string jenisPesanan;
        private int jumlahCup;
        private DateTime tanggalBeli;

        public Transaksi(string jenisPesanan, int jumlahCup, DateTime tanggalBeli)
        {
            this.jenisPesanan = jenisPesanan;
            this.jumlahCup = jumlahCup;
            this.tanggalBeli = tanggalBeli;
        }

        public void CetakTransaksi(int no)
        {
            Console.WriteLine($"{no}. {jenisPesanan} | {jumlahCup} cup | {tanggalBeli:dd-MM-yyyy}");
        }
    }

    public class RiwayatTransaksi
    {
        private List<Transaksi> daftarTransaksi;

        public RiwayatTransaksi()
        {
            daftarTransaksi = new List<Transaksi>();
        }

        public void TambahTransaksi(string jenisPesanan, int jumlahCup, DateTime tanggalBeli)
        {
            Transaksi transaksi = new Transaksi(jenisPesanan, jumlahCup, tanggalBeli);
            daftarTransaksi.Add(transaksi);
        }

        public void CetakRiwayat()
        {
            for (int i = 0; i < daftarTransaksi.Count; i++)
            {
                daftarTransaksi[i].CetakTransaksi(i + 1);
            }
        }
    }

   
    class Program
    {
        static void Main(string[] args)
        {
           
            PesananTakeAway pesanan = new PesananTakeAway("Siti", "A01", "Latte", 2, 25000, 3000);

        
            pesanan.TampilInfo();

            Console.Write("\n");
            Console.WriteLine($"Total: Rp {pesanan.HitungTotalBayar():F0}");

          
            RiwayatTransaksi riwayat = new RiwayatTransaksi();
            riwayat.TambahTransaksi("Take Away", pesanan.JumlahCup, new DateTime(2025, 10, 11));
            riwayat.CetakRiwayat();

         
        }
    }
}