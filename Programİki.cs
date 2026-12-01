using System;
using System.Collections.Generic;
using System.Linq;

namespace AkilliEvSimulatoru
{
    public interface IAyarlanabilir
    {
        void Ayarla(int deger);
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

    class Program
    {
        static void Main(string[] args)
        {
            List<Cihaz> cihazlar = new List<Cihaz>
            {
                new Lamba(1, "Salon Lambası"),
                new Lamba(2, "Yatak Odası Lambası"),
                new Klima(3, "Salon Kliması"),
                new GuvenlikSistemi(4, "Ana Giriş Güvenlik Sistemi")
            };

            while (true)
            {
                Console.WriteLine("\n--- AKILLI EV SİMÜLATÖRÜ (HAFTA 2) ---");
                Console.WriteLine("1. Cihazları Listele");
                Console.WriteLine("2. Yeni Cihaz Ekle");
                Console.WriteLine("3. Cihaz Aç");
                Console.WriteLine("4. Cihaz Kapat");
                Console.WriteLine("5. Cihaz Ayarla (Parlaklık / Sıcaklık)");
                Console.WriteLine("0. Çıkış");
                Console.Write("Seçiminiz: ");
                string secim = Console.ReadLine();

                if (secim == "0")
                {
                    break;
                }
                else if (secim == "1")
                {
                    Console.WriteLine("\n--- Cihaz Listesi ---");
                    foreach (var cihaz in cihazlar)
                    {
                        cihaz.BilgileriGoster();
                    }
                }
                else if (secim == "2")
                {
                    Console.Write("Cihaz Kimliği (Sayı): ");
                    if (!int.TryParse(Console.ReadLine(), out int kimlik))
                    {
                        Console.WriteLine("Hata: Geçerli bir sayı giriniz!");
                        continue;
                    }

                    if (cihazlar.Any(c => c.Kimlik == kimlik))
                    {
                        Console.WriteLine("Hata: Bu kimliğe sahip bir cihaz zaten mevcut!");
                        continue;
                    }

                    Console.Write("Cihaz Adı: ");
                    string ad = Console.ReadLine();

                    Console.WriteLine("Cihaz Türü Seçin (1: Lamba, 2: Klima, 3: Güvenlik Sistemi): ");
                    string turSecim = Console.ReadLine();

                    if (turSecim == "1")
                    {
                        cihazlar.Add(new Lamba(kimlik, ad));
                    }
                    else if (turSecim == "2")
                    {
                        cihazlar.Add(new Klima(kimlik, ad));
                    }
                    else if (turSecim == "3")
                    {
                        cihazlar.Add(new GuvenlikSistemi(kimlik, ad));
                    }
                    else
                    {
                        Console.WriteLine("Hata: Geçersiz cihaz türü seçimi!");
                        continue;
                    }

                    Console.WriteLine("Cihaz başarıyla eklendi (Başlangıç durumu: Kapalı).");
                }
                else if (secim == "3")
                {
                    Console.Write("Açılacak Cihazın Kimliği: ");
                    if (int.TryParse(Console.ReadLine(), out int kimlik))
                    {
                        var cihaz = cihazlar.FirstOrDefault(c => c.Kimlik == kimlik);
                        if (cihaz == null)
                        {
                            Console.WriteLine("Hata: Belirtilen kimliğe sahip cihaz bulunamadı!");
                        }
                        else
                        {
                            cihaz.Ac();
                            Console.WriteLine($"{cihaz.Ad} açıldı.");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Hata: Geçerli bir kimlik numarası giriniz!");
                    }
                }
                else if (secim == "4")
                {
                    Console.Write("Kapatılacak Cihazın Kimliği: ");
                    if (int.TryParse(Console.ReadLine(), out int kimlik))
                    {
                        var cihaz = cihazlar.FirstOrDefault(c => c.Kimlik == kimlik);
                        if (cihaz == null)
                        {
                            Console.WriteLine("Hata: Belirtilen kimliğe sahip cihaz bulunamadı!");
                        }
                        else
                        {
                            cihaz.Kapat();
                            Console.WriteLine($"{cihaz.Ad} kapatıldı.");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Hata: Geçerli bir kimlik numarası giriniz!");
                    }
                }
                else if (secim == "5")
                {
                    Console.Write("Ayarlanacak Cihazın Kimliği: ");
                    if (int.TryParse(Console.ReadLine(), out int kimlik))
                    {
                        var cihaz = cihazlar.FirstOrDefault(c => c.Kimlik == kimlik);
                        if (cihaz == null)
                        {
                            Console.WriteLine("Hata: Belirtilen kimliğe sahip cihaz bulunamadı!");
                        }
                        else if (cihaz is IAyarlanabilir ayarlanabilirCihaz)
                        {
                            if (cihaz is Lamba)
                                Console.Write("Yeni Parlaklık Değeri (1-100): ");
                            else if (cihaz is Klima)
                                Console.Write("Yeni Hedef Sıcaklık Değeri (16-30 °C): ");

                            if (int.TryParse(Console.ReadLine(), out int yeniDeger))
                            {
                                ayarlanabilirCihaz.Ayarla(yeniDeger);
                            }
                            else
                            {
                                Console.WriteLine("Hata: Geçerli bir sayı giriniz!");
                            }
                        }
                        else
                        {
                            Console.WriteLine("Hata: Bu cihaz türü ayarlanabilir değildir (yalnızca açılıp kapatılabilir).");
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
