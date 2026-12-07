# ♻️ EkoAtık — Akıllı Geri Dönüşüm ve Atık Yönetim Otomasyonu

**EkoAtık**, Birleşmiş Milletler Sürdürülebilir Kalkınma Amaçları'ndan **Madde 11: Sürdürülebilir Şehirler ve Topluluklar (SKA 11)** hedefi doğrultusunda geliştirilmiş, C# Windows Forms tabanlı bir akıllı atık takip ve vatandaş ödüllendirme otomasyonudur.

Proje; belediyelerin geri dönüşüm kutularındaki doluluk oranlarını izlemesini, saha toplama süreçlerini önceliklendirmesini ve vatandaşların geri dönüşüm karşılığında kazandıkları **Yeşil Puanlar** ile ödüller almasını amaçlar.

---

## ✨ Öne Çıkan Özellikler

* **Çoklu Yetki ve Oturum Yönetimi:** Yönetici, Saha Personeli ve Vatandaş olmak üzere 3 farklı rol ile arayüz ve işlem kısıtlaması.
* **Akıllı Atık Girişi ve Doğrulama:** Plastik (`PLS-`), Cam (`CAM-`) ve Elektronik (`ELK-`) atıklar için kutu kodu format kontrolü, ağırlık/doluluk doğrulaması ve elektronik atıklarda pil içeriği takibi.
* **Dinamik Yeşil Puan ve Ödül Sistemi:** Atık türüne göre otomatik puan hesaplama, vatandaş bakiyesine tanımlama ve biriken puanlarla toplu taşıma binişi, fidan dikimi veya kültür etkinliği bileti alma.
* **LINQ Destekli Akıllı Raporlama:**
  * Doluluk oranı **%80 ve üzeri** olan acil toplanacak kutuları listeleme.
  * **50 puan ve üzeri** ödül hakkı kazanan vatandaşları listeleme.
  * Atık türüne göre anlık filtreleme.
* **Modüler Mimari:** İş mantığı ve veri modellerinin ayrı bir **Class Library (`EkoAtikLibrary`)** projesinde ayrıştırılması.

---

## 🔐 Rol ve Yetki Sistemi (Test Hesapları)

Uygulama açılışında **`FrmGiris`** ekranı üzerinden rol bazlı giriş yapılır. Test için hazır tanımlı hesaplar:

| Rol | Kullanıcı Adı / TC No | Şifre | Erişim Yetkisi |
| :--- | :--- | :--- | :--- |
| **Yönetici (Admin)** | `admin` | `1234` | Tüm sekmeler açık *(Atık Girişi, Vatandaş & Ödül, Akıllı Raporlar)* |
| **Saha Personeli** | `personel` | `1234` | *Atık Girişi* ve *Akıllı Raporlar* açık; *Vatandaş & Ödül* gizli |
| **Vatandaş** | `11111111111` | `1234` | Yalnızca kendi puanını görüp ödül alabilir; yönetim ve rapor alanları gizli |

> **Not:** Yönetici tarafından yeni eklenen her vatandaş, 11 haneli TC Kimlik Numarası ve varsayılan `1234` şifresiyle sisteme giriş yapabilir.

---

## 🧱 Kullanılan OOP ve Mimari Kavramlar

* **Class Library (Sınıf Kütüphanesi):** Tüm arayüzler ve modeller `EkoAtikLibrary` altında toplanıp WinForms projesine referans edilmiştir.
* **Soyutlama (Abstraction):** `Atik` ve `Kullanici` sınıfları `abstract` olarak tasarlanmıştır.
* **Kalıtım (Inheritance) & `sealed`:**
  * `PlastikAtik`, `CamAtik`, `ElektronikAtik` → `Atik` sınıfından türetilmiştir.
  * `Yonetici` (`sealed`), `Personel`, `Vatandas` → `Kullanici` sınıfından türetilmiştir.
* **Arayüzler (Interfaces):** `IGeriDonusum` ve `IOdulSistemi` arayüzleri uygulanmıştır.
* **Polimorfizm & Sanal Metotlar (`virtual` / `override`):** `PuanHesapla()`, `CevreKatkisiHesapla()`, `BilgiYazdir()` ve role özel `CikisMesaji()` metotları çalışma zamanında çok biçimli olarak çalışır.
* **Kapsülleme (Encapsulation) & Kurucu Metotlar:** Property `set` bloklarında veri doğrulama (`throw new Exception`) ve `base` / `this` kurucu zincirleri kullanılmıştır.
* **Static Sınıf ve Üyeler:** Oturumlar arası veri sürekliliği için `SistemVerileri` static sınıfı ve toplam geri dönüşen miktar için `Atik.ToplamGeriDonusenKg` sayacı kullanılmıştır.

---

## 📂 Proje Yapısı

```text
EkoAtikOtomasyonu/
├── EkoAtikLibrary/                 # Sınıf Kütüphanesi (Class Library)
│   ├── Interfaces/
│   │   ├── IGeriDonusum.cs
│   │   └── IOdulSistemi.cs
│   └── Models/
│       ├── Atik.cs                 # Abstract temel atık sınıfı
│       ├── PlastikAtik.cs
│       ├── CamAtik.cs
│       ├── ElektronikAtik.cs
│       ├── Kullanici.cs            # Abstract temel kullanıcı sınıfı
│       ├── Yonetici.cs             # Sealed yönetici sınıfı
│       ├── Personel.cs
│       ├── Vatandas.cs             # Kullanici + IOdulSistemi
│       ├── Odul.cs
│       └── SistemVerileri.cs       # Static veri ve oturum yönetimi
└── EkoAtikOtomasyonu/              # Windows Forms Arayüz Projesi
    ├── FrmGiris.cs                 # Rol bazlı giriş ekranı
    ├── Form1.cs                    # 3 sekmeli ana yönetim paneli
    └── Program.cs
```

---

## 🛠️ Kullanılan Teknolojiler

* **Dil:** C#
* **Platform:** .NET (Windows Forms)
* **Sorgulama:** LINQ
* **IDE:** Visual Studio

---

## 🚀 Kurulum ve Çalıştırma

1. Depoyu bilgisayarınıza klonlayın:
   ```bash
   git clone [https://github.com/yakupdurmus61/EkoAtikOtomasyonu.git](https://github.com/yakupdurmus61/EkoAtikOtomasyonu.git)
   ```
2. `EkoAtikOtomasyonu.sln` dosyasını **Visual Studio** ile açın.
3. Başlangıç projesi olarak **`EkoAtikOtomasyonu`** seçili olduğundan emin olun ve **`F5`** tuşuna basarak uygulamayı başlatın.
