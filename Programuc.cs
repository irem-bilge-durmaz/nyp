using System;
using System.Collections.Generic;
using System.Linq;

namespace AkilliEvSimulatoru
{
    public interface IAyarlanabilir
    {
        void Ayarla(int deger);
    }

    public interface IBildirimServisi
    {
        void BildirimGonder(string mesaj);
    }

    public class KonsolBildirimServisi : IBildirimServisi
    {
        public void BildirimGonder(string mesaj)
        {
            Console.WriteLine($"[BİLDİRİM]: {mesaj}");
        }
    }

    public abstract class Cihaz
    {
        public int Kimlik { get; set; }
        public string Ad { get; set; }
        public bool AcikMi { get; private set; }

        protected Cihaz(int kimlik, string ad)
        {
            Kimlik = kimlik;
            Ad = ad;
            AcikMi = false;
        }

        public void Ac()
        {
            AcikMi = true;
        }

        public void Kapat()
        {
            AcikMi = false;
        }

        public virtual void BilgileriGoster()
        {
            string durum = AcikMi ? "Açık" : "Kapalı";
            Console.Write($"ID: {Kimlik} | Ad: {Ad} | Durum: {durum}");
        }
    }

    public class Lamba : Cihaz, IAyarlanabilir
    {
        private int _parlaklik;

        public int Parlaklik
        {
            get => _parlaklik;
            set
            {
                if (value >= 1 && value <= 100)
                {
                    _parlaklik = value;
                }
                else
                {
                    Console.WriteLine($"Hata: Parlaklık 1-100 arasında olmalıdır. Mevcut değer (%{_parlaklik}) korundu.");
                }
            }
        }

        public Lamba(int kimlik, string ad) : base(kimlik, ad)
        {
            _parlaklik = 50;
        }

        public void Ayarla(int deger)
        {
            Parlaklik = deger;
        }

        public override void BilgileriGoster()
        {
            base.BilgileriGoster();
            Console.WriteLine($" | Tür: Lamba | Parlaklık: %{Parlaklik}");
        }
    }

    public class Klima : Cihaz, IAyarlanabilir
    {
        private int _hedefSicaklik;

        public int HedefSicaklik
        {
            get => _hedefSicaklik;
            set
            {
                if (value >= 16 && value <= 30)
                {
                    _hedefSicaklik = value;
                }
                else
                {
                    Console.WriteLine($"Hata: Sıcaklık 16-30 °C arasında olmalıdır. Mevcut değer ({_hedefSicaklik} °C) korundu.");
                }
            }
        }

        public Klima(int kimlik, string ad) : base(kimlik, ad)
        {
            _hedefSicaklik = 24;
        }

        public void Ayarla(int deger)
        {
            HedefSicaklik = deger;
        }

        public override void BilgileriGoster()
        {
            base.BilgileriGoster();
            Console.WriteLine($" | Tür: Klima | Hedef Sıcaklık: {HedefSicaklik} °C");
        }
    }

    public class GuvenlikSistemi : Cihaz
    {
        public GuvenlikSistemi(int kimlik, string ad) : base(kimlik, ad)
        {
        }

        public override void BilgileriGoster()
        {
            base.BilgileriGoster();
            Console.WriteLine(" | Tür: Güvenlik Sistemi");
        }
    }

    public class CihazYoneticisi
    {
        private readonly List<Cihaz> _cihazlar;
        private readonly IBildirimServisi _bildirimServisi;

        public CihazYoneticisi(IBildirimServisi bildirimServisi)
        {
            _bildirimServisi = bildirimServisi;
            _cihazlar = new List<Cihaz>
            {
                new Lamba(1, "Salon Lambasi"),
                new Lamba(2, "Yatak Odasi Lambasi"),
                new Klima(3, "Salon Klimasi"),
                new GuvenlikSistemi(4, "Guvenlik Sistemi")
            };
        }

        public Cihaz CihazBul(int kimlik)
        {
            return _cihazlar.FirstOrDefault(c => c.Kimlik == kimlik);
        }

        public void CihazEkle(Cihaz yeniCihaz)
        {
            if (_cihazlar.Any(c => c.Kimlik == yeniCihaz.Kimlik))
            {
                Console.WriteLine("Hata: Bu kimliğe sahip bir cihaz zaten mevcut!");
                return;
            }

            _cihazlar.Add(yeniCihaz);
            _bildirimServisi.BildirimGonder($"{yeniCihaz.Ad} sisteme eklendi.");
        }

        public void CihazlariListele()
        {
            Console.WriteLine("\n--- Cihaz Listesi ---");
            foreach (var cihaz in _cihazlar)
            {
                cihaz.BilgileriGoster();
            }
        }

        public void CihazAc(int kimlik)
        {
            var cihaz = CihazBul(kimlik);
            if (cihaz == null)
            {
                Console.WriteLine("Hata: Belirtilen kimliğe sahip cihaz bulunamadı!");
                return;
            }

            cihaz.Ac();
            _bildirimServisi.BildirimGonder($"{cihaz.Ad} acildi.");
        }

        public void CihazKapat(int kimlik)
        {
            var cihaz = CihazBul(kimlik);
            if (cihaz == null)
            {
                Console.WriteLine("Hata: Belirtilen kimliğe sahip cihaz bulunamadı!");
                return;
            }

            cihaz.Kapat();
            _bildirimServisi.BildirimGonder($"{cihaz.Ad} kapatildi.");
        }

        public void CihazAyarla(int kimlik, int yeniDeger)
        {
            var cihaz = CihazBul(kimlik);
            if (cihaz == null)
            {
                Console.WriteLine("Hata: Belirtilen kimliğe sahip cihaz bulunamadı!");
                return;
            }

            if (cihaz is IAyarlanabilir ayarlanabilirCihaz)
            {
                if (!cihaz.AcikMi)
                {
                    Console.WriteLine("Hata: Kapalı bir cihaz ayarlanamaz. Lütfen önce cihazı açınız.");
                    return;
                }

                if (cihaz is Lamba lamba)
                {
                    int eskiDeger = lamba.Parlaklik;
                    ayarlanabilirCihaz.Ayarla(yeniDeger);
                    if (lamba.Parlaklik != eskiDeger || (yeniDeger >= 1 && yeniDeger <= 100))
                    {
                        _bildirimServisi.BildirimGonder($"{lamba.Ad} parlakligi %{lamba.Parlaklik} olarak ayarlandi.");
                    }
                }
                else if (cihaz is Klima klima)
                {
                    int eskiDeger = klima.HedefSicaklik;
                    ayarlanabilirCihaz.Ayarla(yeniDeger);
                    if (klima.HedefSicaklik != eskiDeger || (yeniDeger >= 16 && yeniDeger <= 30))
                    {
                        _bildirimServisi.BildirimGonder($"{klima.Ad} {klima.HedefSicaklik} dereceye ayarlandi.");
                    }
                }
            }
            else
            {
                Console.WriteLine("Hata: Bu cihaz ayarlanabilir değildir.");
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            IBildirimServisi bildirimServisi = new KonsolBildirimServisi();
            CihazYoneticisi yonetici = new CihazYoneticisi(bildirimServisi);

            while (true)
            {
                Console.WriteLine("\n--- AKILLI EV SİMÜLATÖRÜ ---");
                Console.WriteLine("1. Cihazları Listele");
                Console.WriteLine("2. Yeni Cihaz Ekle");
                Console.WriteLine("3. Cihaz Aç");
                Console.WriteLine("4. Cihaz Kapat");
                Console.WriteLine("5. Cihaz Ayarla");
                Console.WriteLine("0. Çıkış");
                Console.Write("Seçiminiz: ");
                string secim = Console.ReadLine();

                if (secim == "0")
                {
                    break;
                }
                else if (secim == "1")
                {
                    yonetici.CihazlariListele();
                }
                else if (secim == "2")
                {
                    Console.Write("Cihaz Kimliği (Sayı): ");
                    if (!int.TryParse(Console.ReadLine(), out int kimlik))
                    {
                        Console.WriteLine("Hata: Geçerli bir sayı giriniz!");
                        continue;
                    }

                    if (yonetici.CihazBul(kimlik) != null)
                    {
                        Console.WriteLine("Hata: Bu kimliğe sahip bir cihaz zaten mevcut!");
                        continue;
                    }

                    Console.Write("Cihaz Adı: ");
                    string ad = Console.ReadLine();

                    Console.WriteLine("Cihaz Türü Seçin (1: Lamba, 2: Klima, 3: Güvenlik Sistemi): ");
                    string turSecim = Console.ReadLine();

                    if (turSecim == "1")
                        yonetici.CihazEkle(new Lamba(kimlik, ad));
                    else if (turSecim == "2")
                        yonetici.CihazEkle(new Klima(kimlik, ad));
                    else if (turSecim == "3")
                        yonetici.CihazEkle(new GuvenlikSistemi(kimlik, ad));
                    else
                        Console.WriteLine("Hata: Geçersiz cihaz türü seçimi!");
                }
                else if (secim == "3")
                {
                    Console.Write("Açılacak Cihazın Kimliği: ");
                    if (int.TryParse(Console.ReadLine(), out int kimlik))
                        yonetici.CihazAc(kimlik);
                    else
                        Console.WriteLine("Hata: Geçerli bir kimlik numarası giriniz!");
                }
                else if (secim == "4")
                {
                    Console.Write("Kapatılacak Cihazın Kimliği: ");
                    if (int.TryParse(Console.ReadLine(), out int kimlik))
                        yonetici.CihazKapat(kimlik);
                    else
                        Console.WriteLine("Hata: Geçerli bir kimlik numarası giriniz!");
                }
                else if (secim == "5")
                {
                    Console.Write("Ayarlanacak Cihazın Kimliği: ");
                    if (int.TryParse(Console.ReadLine(), out int kimlik))
                    {
                        var cihaz = yonetici.CihazBul(kimlik);
                        if (cihaz == null)
                        {
                            Console.WriteLine("Hata: Belirtilen kimliğe sahip cihaz bulunamadı!");
                            continue;
                        }

                        if (cihaz is Lamba)
                            Console.Write("Yeni Parlaklık Değeri (1-100): ");
                        else if (cihaz is Klima)
                            Console.Write("Yeni Hedef Sıcaklık Değeri (16-30 °C): ");

                        if (cihaz is IAyarlanabilir)
                        {
                            if (int.TryParse(Console.ReadLine(), out int yeniDeger))
                                yonetici.CihazAyarla(kimlik, yeniDeger);
                            else
                                Console.WriteLine("Hata: Geçerli bir sayı giriniz!");
                        }
                        else
                        {
                            yonetici.CihazAyarla(kimlik, 0);
                        }
                    }
                    else
                    {
                        Console.WriteLine("Hata: Geçerli bir kimlik numarası giriniz!");
                    }
                }
                else
                {
                    Console.WriteLine("Geçersiz seçim, tekrar deneyin.");
                }
            }
        }
    }
}
