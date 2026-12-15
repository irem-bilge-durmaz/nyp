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
 

---

## Hafta 4 — Otomasyon Senaryoları ve Final Sürüm

* **Senaryolar neden `ISenaryo` interface'i üzerinden tasarlandı?**
  `EvdenCikisSenaryosu` ve `GeceSenaryosu` gibi farklı otomasyonları tek bir çatı altında toplamak için `ISenaryo` arayüzünü oluşturduk. Bu sayede `Program` tarafı hangi senaryonun çalıştığını bilmeden doğrudan arayüz üzerinden senaryoyu uygulayabiliyor ve ileride yeni bir senaryo (örneğin Sabah Senaryosu) eklemek istediğimizde mevcut kodu değiştirmemiz gerekmiyor.

* **Dosya kayıt işlemleri neden ayrı bir sınıfa (`DosyaKayitServisi`) alındı?**
  Tek Sorumluluk Prensibi (Single Responsibility) gereği cihaz sınıflarının veya `CihazYoneticisi` sınıfının dosya okuma/yazma detaylarıyla uğraşmaması için `DosyaKayitServisi` oluşturuldu. Yapılan işlemler `islem_gecmisi.txt` dosyasının sonuna eklendiği için program kapatılıp tekrar açılsa bile eski kayıtlar korunuyor.

* **Final sürümde hangi hatalı durumlara karşı önlem alındı?**
  Olmayan cihaz kimliği girilmesi, aynı kimlikle tekrar cihaz eklenmesi, parlaklık (`1–100`) veya sıcaklık (`16–30 °C`) için sınır dışı değer girilmesi, kapalı veya ayarlanamayan bir cihazın ayarlanmaya çalışılması, henüz dosya oluşmamışken işlem geçmişinin görüntülenmesi ve sayı beklenen yerlere harf girilmesi gibi durumlarda programın çökmeden uyarı verip çalışmaya devam etmesi sağlandı.


---

## Final Proje Özeti

### Projenin Amacı
Evdeki akıllı cihazları (lamba, klima, güvenlik sistemi) merkezi bir konsol uygulaması üzerinden yönetmek, cihazlara özel ayarlamalar yapmak, otomasyon senaryolarını tek tuşla çalıştırmak ve yapılan işlemleri kalıcı olarak kayıt altına almaktır.

### Temel Özellikler
* **Cihaz Yönetimi:** Yeni cihaz ekleme, mevcut cihazları listeleme, açma ve kapatma.
* **Cihaza Özel Ayarlar:** Lambalar için parlaklık (`%1–100`), klimalar için hedef sıcaklık (`16–30 °C`) ayarlama ve kapalı/geçersiz durumlarda mevcut değeri koruma.
* **Bildirim Sistemi:** Yapılan her başarılı işlem sonrasında kullanıcıya anlık konsol bildirimi gösterme.
* **Otomasyon Senaryoları:** Hazır senaryolar (`Evden Çıkış Senaryosu` ve `Gece Senaryosu`) ile birden fazla cihazın durumunu tek seferde güncelleme.
* **Kalıcı İşlem Geçmişi:** Gerçekleştirilen işlemleri tarih ve saat bilgisiyle `islem_gecmisi.txt` dosyasına ekleme ve menü üzerinden geçmişi görüntüleme.

### Kullanılan OOP Kavramları
* **Soyutlama (Abstraction) ve Kalıtım (Inheritance):** Ortak özellikleri (`Kimlik`, `Ad`, `AcikMi`, `Ac()`, `Kapat()`) barındıran `abstract class Cihaz` temel sınıfından `Lamba`, `Klima` ve `GuvenlikSistemi` alt sınıfları türetildi.
* **Kapsülleme (Encapsulation):** `Parlaklik` ve `HedefSicaklik` özellikleri property (get/set) bloklarıyla sınırlandırılarak geçersiz değerlerin atanması engellendi.
* **Çok Biçimlilik (Polymorphism):** `BilgileriGoster()` metodu alt sınıflarda `override` edilerek her cihazın kendi türüne özgü bilgileri ekrana yazdırması sağlandı.
* **Arayüzler (Interfaces):** `IAyarlanabilir`, `IBildirimServisi` ve `ISenaryo` arayüzleri ile ortak yetenekler soyutlandı.

### Kullanılan SOLID Prensipleri
* **Single Responsibility Principle (Tek Sorumluluk):** Menü akışı `Program`, cihaz işlemleri `CihazYoneticisi`, bildirimler `KonsolBildirimServisi` ve dosya işlemleri `DosyaKayitServisi` sınıflarına ayrılarak her sınıfa tek bir sorumluluk verildi.
* **Open/Closed Principle (Açık/Kapalı):** Yeni bir bildirim yöntemi veya yeni bir otomasyon senaryosu eklemek istediğimizde mevcut sınıfları değiştirmeden sadece `IBildirimServisi` veya `ISenaryo` uygulayan yeni sınıflar ekleyerek sistemi genişletebiliyoruz.
* **Interface Segregation Principle (Arayüz Ayrımı):** Tek bir büyük arayüz yerine `IAyarlanabilir`, `IBildirimServisi` ve `ISenaryo` şeklinde amaca yönelik küçük arayüzler oluşturuldu; örneğin `GuvenlikSistemi` yalnızca açılıp kapandığı için `IAyarlanabilir` arayüzüne zorlanmadı.
* **Dependency Inversion Principle (Bağımlılıkların Tersine Çevrilmesi):** `CihazYoneticisi` doğrudan somut `KonsolBildirimServisi` sınıfına değil, soyut `IBildirimServisi` arayüzüne constructor üzerinden bağlandı.

### Program Nasıl Çalıştırılır?
1. Proje klasöründe bir terminal (veya VS Code terminali) açın.
2. Aşağıdaki komutu çalıştırarak uygulamayı başlatın:
   ```bash
   dotnet run

  ### Final Kontrol Testleri
Teslim öncesinde aşağıdaki senaryolar konsol üzerinden çalıştırılarak doğrulandı ve `islem_gecmisi.txt` dosyasına kaydedildi:
1. Salon Lambası açıldı ve parlaklığı `%70` olarak ayarlandı.
2. Salon Kliması açıldı ve hedef sıcaklığı `22 °C` olarak ayarlandı.
3. Klimaya sınır dışı değer (`35 °C`) girildiğinde uyarı verildiği ve sıcaklığın `22 °C` olarak korunduğu doğrulandı.
4. Salon Lambası kapatılıp tekrar açıldığında parlaklığın `%70` olarak kaldığı doğrulandı.
5. `Evden Çıkış Senaryosu` çalıştırılarak lambaların ve klimanın kapandığı, güvenlik sisteminin açıldığı kontrol edildi.
6. `7 - Islem Gecmisini Goster` seçeneği ile ve program yeniden başlatılarak kayıtların kalıcı olduğu doğrulandı.

