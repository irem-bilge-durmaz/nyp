# NYP Lab - Akıllı Ev Simülatörü (Hafta 2)

* **Hafta 1'deki Cihaz sınıfı Hafta 2'de nasıl değişti?**
  İlk hafta doğrudan nesne ürettiğimiz `Cihaz` sınıfını `abstract` (soyut) yaptık. Ortak özellikleri (`Kimlik`, `Ad`, `AcikMi`) ve açma/kapama metotlarını burada tutup `CihazTuru` enum'unu kaldırdık.

* **Neden Lamba, Klima ve GuvenlikSistemi ayrı sınıflara ayrıldı?**
  Her cihazın kendine özel ayarı olduğu için (lambada parlaklık, klimada sıcaklık gibi) tek sınıfta her şeyi karıştırmak yerine `Cihaz` sınıfından kalıtım alan ayrı sınıflar oluşturduk.

* **IAyarlanabilir neden yalnızca lamba ve klimada kullanıldı?**
  Lamba ve klimanın parlaklık/sıcaklık gibi değerleri değiştirilebildiği için bu arayüzü kullandık. Güvenlik sistemi sadece açılıp kapatıldığı ve ekstra bir ayarı olmadığı için ona eklemedik.


---

# Hafta 3 — Bildirim Sistemi ve Yönetim Katmanı

* **CihazYoneticisi neden oluşturuldu?**
  Geçen hafta cihaz ekleme, listeleme, açma/kapatma gibi bütün işlemler `Program` (Main) içindeydi. Menü ekranıyla cihaz işlemlerini ayırıp kodu daha düzenli tutmak için `CihazYoneticisi` sınıfını açtık.

* **CihazYoneticisi neden doğrudan KonsolBildirimServisine bağlı değildir?**
  İleride konsol yerine SMS ya da farklı bir bildirim yöntemi eklemek istersek `CihazYoneticisi` kodunu bozmamak için doğrudan sınıfa değil `IBildirimServisi` arayüzüne bağladık.

* **Bildirim servisi neden constructor üzerinden verilmektedir?**
  `CihazYoneticisi` kendi içinde `new KonsolBildirimServisi()` oluşturursa ona bağımlı kalırdı. Dışarıdan constructor ile vererek hangi bildirim servisinin çalışacağını `Program` içinden rahatça seçebiliyoruz.

* **Kullanılan SOLID prensipleri ve kullanım amaçları:**
  * **Single Responsibility (Tek Sorumluluk):** `Program` sadece menüyü, `CihazYoneticisi` cihaz işlemlerini, `KonsolBildirimServisi` ise sadece bildirim yazdırmayı üstlendi.
  * **Open/Closed (Açık/Kapalı):** Yeni bir bildirim türü (örneğin SMS) eklemek istediğimizde `CihazYoneticisi` kodunu değiştirmeden sadece yeni sınıf ekleyerek sistemi genişletebiliyoruz.
  * **Interface Segregation (Arayüz Ayrımı):** Cihaz ayarları için `IAyarlanabilir`, bildirimler için `IBildirimServisi` şeklinde ayrı arayüzler kullandık; her sınıf sadece kendi işine yarayanı aldı.
  * **Dependency Inversion (Bağımlılıkların Tersine Çevrilmesi):** `CihazYoneticisi` doğrudan `KonsolBildirimServisi` sınıfına değil, soyut olan `IBildirimServisi` arayüzüne bağımlı yapıldı.

