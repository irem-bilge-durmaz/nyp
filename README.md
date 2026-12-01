# NYP Lab - Akıllı Ev Simülatörü (Hafta 2)

* **Hafta 1'deki Cihaz sınıfı Hafta 2'de nasıl değişti?**
  İlk hafta doğrudan nesne ürettiğimiz `Cihaz` sınıfını `abstract` (soyut) yaptık. Ortak özellikleri (`Kimlik`, `Ad`, `AcikMi`) ve açma/kapama metotlarını burada tutup `CihazTuru` enum'unu kaldırdık.

* **Neden Lamba, Klima ve GuvenlikSistemi ayrı sınıflara ayrıldı?**
  Her cihazın kendine özel ayarı olduğu için (lambada parlaklık, klimada sıcaklık gibi) tek sınıfta her şeyi karıştırmak yerine `Cihaz` sınıfından kalıtım alan ayrı sınıflar oluşturduk.

* **IAyarlanabilir neden yalnızca lamba ve klimada kullanıldı?**
  Lamba ve klimanın parlaklık/sıcaklık gibi değerleri değiştirilebildiği için bu arayüzü kullandık. Güvenlik sistemi sadece açılıp kapatıldığı ve ekstra bir ayarı olmadığı için ona eklemedik.
