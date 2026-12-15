using System;
using System.Collections.Generic;
using System.IO;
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

    public interface ISenaryo
    {
        string Ad { get; }
        void Uygula(List<Cihaz> cihazlar, IBildirimServisi bildirimServisi);
    }

    public class EvdenCikisSenaryosu : ISenaryo
    {
        public string Ad => "Evden Çıkış Senaryosu";

        public void Uygula(List<Cihaz> cihazlar, IBildirimServisi bildirimServisi)
        {
            foreach (var cihaz in cihazlar)
            {
                if (cihaz is Lamba || cihaz is Klima)
                {
                    cihaz.Kapat();
                }
                else if (cihaz is GuvenlikSistemi)
                {
                    cihaz.Ac();
                }
            }
            bildirimServisi.BildirimGonder("Evden Çıkış Senaryosu uygulandı: Lambalar ve klimalar kapatıldı, güvenlik sistemi açıldı.");
        }
    }

    public class GeceSenaryosu : ISenaryo
    {
        public string Ad => "Gece Senaryosu";

        public void Uygula(List<Cihaz> cihazlar, IBildirimServisi bildirimServisi)
        {
            foreach (var cihaz in cihazlar)
            {
                if (cihaz is Lamba || cihaz is Klima)
                {
                    cihaz.Kapat();
                }
                else if (cihaz is GuvenlikSistemi)
                {
                    cihaz.Ac();
                }
            }
            bildirimServisi.BildirimGonder("Gece Senaryosu uygulandı: Lambalar ve klimalar kapatıldı, güvenlik sistemi aktif edildi.");
        }
    }

    public class DosyaKayitServisi
    {
        private readonly string _dosyaYolu;

        public DosyaKayitServisi(string dosyaYolu = "islem_gecmisi.txt")
        {
            _dosyaYolu = dosyaYolu;
        }

        public void Kaydet(string islem)
        {
            try
            {
                string kayitSatiri = $"[{DateTime.Now:dd.MM.yyyy HH:mm:ss}] {islem}";
                File.AppendAllText(_dosyaYolu, kayitSatiri + Environment.NewLine);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Dosya yazma hatası: {ex.Message}");
            }
        }

        public void GecmisiGoster()
        {
            if (!File.Exists(_dosyaYolu))
            {
                Console.WriteLine("Henüz kaydedilmiş bir işlem geçmişi bulunmamaktadır.");
                return;
            }

            try
            {
                string[] satirlar = File.ReadAllLines(_dosyaYolu);
                if (satirlar.Length == 0)
                {
                    Console.WriteLine("Henüz kaydedilmiş bir işlem geçmişi bulunmamaktadır.");
                    return;
                }

                Console.WriteLine("\n--- İşlem Geçmişi ---");
                foreach (var satir in satirlar)
                {
                    Console.WriteLine(satir);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Dosya okuma hatası: {ex.Message}");
            }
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
        private readonly DosyaKayitServisi _dosyaKayitServisi;

        public CihazYoneticisi(IBildirimServisi bildirimServisi, DosyaKayitServisi dosyaKayitServisi)
        {
            _bildirimServisi = bildirimServisi;
            _dosyaKayitServisi = dosyaKayitServisi;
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
            string mesaj = $"{yeniCihaz.Ad} sisteme eklendi.";
            _bildirimServisi.BildirimGonder(mesaj);
            _dosyaKayitServisi.Kaydet(mesaj);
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
            string mesaj = $"{cihaz.Ad} acildi.";
            _bildirimServisi.BildirimGonder(mesaj);
            _dosyaKayitServisi.Kaydet(mesaj);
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
            string mesaj = $"{cihaz.Ad} kapatildi.";
            _bildirimServisi.BildirimGonder(mesaj);
            _dosyaKayitServisi.Kaydet(mesaj);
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
                    if (yeniDeger >= 1 && yeniDeger <= 100)
                    {
                        ayarlanabilirCihaz.Ayarla(yeniDeger);
                        string mesaj = $"{lamba.Ad} parlakligi %{lamba.Parlaklik} olarak ayarlandi.";
                        _bildirimServisi.BildirimGonder(mesaj);
                        _dosyaKayitServisi.Kaydet(mesaj);
                    }
                    else
                    {
                        ayarlanabilirCihaz.Ayarla(yeniDeger);
                    }
                }
                else if (cihaz is Klima klima)
                {
                    if (yeniDeger >= 16 && yeniDeger <= 30)
                    {
                        ayarlanabilirCihaz.Ayarla(yeniDeger);
                        string mesaj = $"{klima.Ad} {klima.HedefSicaklik} dereceye ayarlandi.";
                        _bildirimServisi.BildirimGonder(mesaj);
                        _dosyaKayitServisi.Kaydet(mesaj);
                    }
                    else
                    {
                        ayarlanabilirCihaz.Ayarla(yeniDeger);
                    }
                }
            }
            else
            {
                Console.WriteLine("Hata: Bu cihaz ayarlanabilir değildir.");
            }
        }

        public void SenaryoCalistir(ISenaryo senaryo)
        {
            senaryo.Uygula(_cihazlar, _bildirimServisi);
            _dosyaKayitServisi.Kaydet($"{senaryo.Ad} calistirildi.");
        }

        public void IslemGecmisiniGoster()
        {
            _dosyaKayitServisi.GecmisiGoster();
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            IBildirimServisi bildirimServisi = new KonsolBildirimServisi();
            DosyaKayitServisi dosyaKayitServisi = new DosyaKayitServisi();
            CihazYoneticisi yonetici = new CihazYoneticisi(bildirimServisi, dosyaKayitServisi);

            List<ISenaryo> senaryolar = new List<ISenaryo>
            {
                new EvdenCikisSenaryosu(),
                new GeceSenaryosu()
            };

            while (true)
            {
                Console.WriteLine("\n--- AKILLI EV SİMÜLATÖRÜ ---");
                Console.WriteLine("1 - Cihazlari Listele");
                Console.WriteLine("2 - Cihaz Ekle");
                Console.WriteLine("3 - Cihaz Ac");
                Console.WriteLine("4 - Cihaz Kapat");
                Console.WriteLine("5 - Cihaz Ayarla");
                Console.WriteLine("6 - Senaryo Calistir");
                Console.WriteLine("7 - Islem Gecmisini Goster");
                Console.WriteLine("0 - Cikis");
                Console.Write("Seciminiz: ");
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
                else if (secim == "6")
                {
                    Console.WriteLine("\n--- Mevcut Senaryolar ---");
                    for (int i = 0; i < senaryolar.Count; i++)
                    {
                        Console.WriteLine($"{i + 1} - {senaryolar[i].Ad}");
                    }
                    Console.Write("Çalıştırılacak Senaryo Numarası: ");

                    if (int.TryParse(Console.ReadLine(), out int senaryoSecim) && senaryoSecim >= 1 && senaryoSecim <= senaryolar.Count)
                    {
                        yonetici.SenaryoCalistir(senaryolar[senaryoSecim - 1]);
                    }
                    else
                    {
                        Console.WriteLine("Hata: Geçersiz senaryo seçimi!");
                    }
                }
                else if (secim == "7")
                {
                    yonetici.IslemGecmisiniGoster();
                }
                else
                {
                    Console.WriteLine("Geçersiz seçim, tekrar deneyin.");
                }
            }
        }
    }
}
