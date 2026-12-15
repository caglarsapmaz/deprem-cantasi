<p align="center"><img src="docs/icon.png" width="128" alt="Deprem Çantası ikonu"></p>

<h1 align="center">Deprem Çantası Takibi</h1>

<p align="center"><strong>Çantayı hazırla, tarihleri unutma.</strong></p>

<p align="center">
  <a href="https://learn.microsoft.com/dotnet/csharp/"><img alt="C#" src="https://img.shields.io/badge/C%23-512BD4?style=for-the-badge&logo=dotnet&logoColor=white"></a>
  <a href="https://dotnet.microsoft.com/download/dotnet/8.0"><img alt=".NET 8" src="https://img.shields.io/badge/.NET_8-512BD4?style=for-the-badge&logo=dotnet&logoColor=white"></a>
  <a href="https://avaloniaui.net"><img alt="Avalonia 12.1.3" src="https://img.shields.io/badge/AVALONIA_12.1.3-8B44AC?style=for-the-badge"></a>
  <a href="https://learn.microsoft.com/dotnet/standard/serialization/system-text-json/overview"><img alt="System.Text.Json" src="https://img.shields.io/badge/SYSTEM.TEXT.JSON-1F1F1F?style=for-the-badge&logo=json&logoColor=white"></a>
  <a href="https://xunit.net"><img alt="xUnit 68 test" src="https://img.shields.io/badge/XUNIT-68%2F68_TEST-16A34A?style=for-the-badge"></a>
  <img alt="Windows, macOS, Linux" src="https://img.shields.io/badge/WINDOWS_%7C_MACOS_%7C_LINUX-555555?style=for-the-badge">
  <img alt="BPR213 Görsel Programlama I" src="https://img.shields.io/badge/BPR213-G%C3%96RSEL_PROGRAMLAMA_I-C2410C?style=for-the-badge">
</p>

<p align="center"><a href="#türkçe">🇹🇷 Türkçe</a> · <a href="#english">🇬🇧 English</a></p>

AFAD her evde bir deprem çantası bulundurulmasını öneriyor. Ancak çanta bir kez hazırlanıp dolaba
kaldırılıyor ve içindeki su, konserve ve ilaçların tarihi sessizce geçiyor. **Deprem Çantası Takibi**
çantadaki her ürünü son kullanma tarihiyle kaydeder, süresi geçen ya da 30 gün içinde bitecek ürünleri
renkle gösterir ve çantada eksik kalan temel ihtiyaçları hatırlatır. Kayıtlar bilgisayardaki bir JSON
dosyasında saklanır; internet bağlantısı ya da hesap gerekmez.

<img width="1200" alt="Deprem Çantası Takibi ekran görüntüsü" src="docs/ekran.jpg" />

<details>
<summary><b>İlk açılış: boş çanta ekranı</b></summary>
<br>
<img width="1200" alt="Uygulama ilk açıldığında boş çanta ekranı" src="docs/bos-canta.jpg" />
</details>

## Türkçe

> BPR213 Görsel Programlama I dönem sonu projesi · İzmir Tınaztepe Üniversitesi · bireysel proje

### Projenin konusu

- **Ne işe yarıyor?** Deprem çantasındaki ürünleri ve son kullanma tarihlerini takip eder, neyin
  yenilenmesi gerektiğini tek bakışta gösterir.
- **Kimin için?** Ailesi için deprem çantası hazırlayan herkes için. Okul ve iş yerlerinde çanta
  sorumlusu olanlar için de uygundur.
- **Hangi ihtiyacı karşılıyor?** Deprem anında çantayı açtığınızda suyun bozulmuş, ilacın etkisini
  yitirmiş olmasının önüne geçer. Altı temel ihtiyaçtan (su, gıda, ilk yardım ve ilaç, pil ve aydınlatma,
  hijyen, belge ve para) hangilerinin eksik olduğunu söyler.

### Özellikler

- **Kayıt işlemleri (CRUD):** ürün ekleme, listeleme, seçince ayrıntıları görme, güncelleme ve onay alarak silme
- **Girdi doğrulama:** Miktar kutusuna harf yazılamaz (tuşa basınca karakter girmez ve uyarı çıkar; "12 adet" yapıştırılırsa "12" kalır), zorunlu alanlar, sayı olmayan ya da aralık dışı miktar, seçilmemiş veya hatalı yazılmış tarih (ör. 2207) reddedilir; tüm hatalar formun altında birlikte listelenir
- **Arama ve filtreleme:** ürün adına göre arama (Türkçe İ/ı uyumlu: "İLAÇ" araması "ilaç" kaydını bulur), **kategori** ve **durum** filtresi, tek tuşla filtreleri temizleme
- **JSON ile saklama:** her ekleme, güncelleme ve silme anında dosyaya yazılır; uygulama yeniden açılınca son hal yüklenir
- **Çanta hazırlık skoru:** başlıktaki halka, altı temel ihtiyaçtan kaçının **süresi geçmemiş** bir ürünle karşılandığını yüzde olarak gösterir
- **Tıklanabilir özet kartları:** "süresi geçti" ya da "30 günde bitiyor" kartına tıklayınca liste o duruma göre süzülür
- **Tarih kısayolları:** **+6 ay**, **+1 yıl** ve **+2 yıl** butonları son kullanma tarihini tek tıkla doldurur
- **Okunaklı liste:** her kategorinin kendi ikonu ve rengi var; liste, tarihi en yakın olan ürün üstte olacak şekilde sıralanır
- **Geri bildirim:** her işlemden sonra sağ altta birkaç saniye görünüp kaybolan bir bildirim çıkar; silmeden önce onay penceresi açılır; seçim yokken Güncelle ve Sil butonları pasif kalır

### Durum renkleri

| Renk | Durum | Anlamı |
| --- | --- | --- |
| 🔴 Kırmızı | Süresi geçti | Son kullanma tarihi geçmiş, hemen yenilenmeli |
| 🟡 Sarı | 30 gün içinde bitiyor | Yakında yenilenmesi gerekiyor |
| 🟢 Yeşil | Durumu iyi | Tarihine 30 günden fazla var |
| ⚪ Gri | Son kullanma tarihi yok | El feneri, düdük gibi tarihi olmayan ürünler |

### Gereksinimler

- [.NET SDK 8.0](https://dotnet.microsoft.com/download/dotnet/8.0) ya da daha yeni bir sürüm (9 ve 10 ile de derlenir)
- Windows 10+, macOS 12+ ya da güncel bir Linux dağıtımı
- Kod editörü isteğe bağlı: Visual Studio 2022, JetBrains Rider ya da VS Code (C# Dev Kit eklentisiyle)

SDK'nın kurulu olduğunu kontrol etmek için:

```bash
dotnet --list-sdks
```

### Kurulum ve çalıştırma

```bash
git clone https://github.com/caglarsapmaz/deprem-cantasi.git
cd deprem-cantasi
dotnet run --project DepremCantasi/DepremCantasi.csproj
```

NuGet paketleri ilk çalıştırmada otomatik olarak iner. Visual Studio ya da Rider ile çalıştırmak için
`DepremCantasi.sln` dosyasını açın, `DepremCantasi` projesini başlangıç projesi seçip **Çalıştır**'a basın.

**Örnek veriyle başlamak (isteğe bağlı):** `ornek-veri/urunler.json` dosyasını aşağıdaki kayıt klasörüne
kopyalayıp uygulamayı yeniden açın. Örnek veride dört durumun her birinden bir ürün bulunur.

### Kısa kullanım örneği

1. Sol formda **Ürün adı**na `Su 1,5 L` yazın, **Kategori** olarak `Su` seçin, **Miktar**a `6` yazın, tarihi seçin (ya da **+1 yıl**'a basın) ve **Ekle**'ye basın.
2. Ürün listede yeşil **"Durumu iyi"** rozetiyle görünür, sağ altta *"Su 1,5 L" çantaya eklendi.* bildirimi çıkar ve hazırlık skoru yükselir.
3. El feneri gibi tarihi olmayan bir ürün için **"Son kullanma tarihi yok"** kutusunu işaretleyin.
4. Listeden bir ürüne tıklayın; bilgileri forma dolar. Değiştirip **Güncelle**'ye ya da **Sil**'e basın.
5. Arama kutusu ve açılır listelerle filtreleyin ya da doğrudan **"süresi geçti"** kartına tıklayın. **Filtreleri temizle** tüm ürünleri geri getirir.

### Veriler nereye kaydediliyor?

Kayıtlar kullanıcının **Belgeler** klasöründeki şu dosyaya yazılır:

| Sistem | Dosya |
| --- | --- |
| Windows | `C:\Users\<kullanıcı>\Documents\DepremCantasi\urunler.json` |
| macOS / Linux | `~/Documents/DepremCantasi/urunler.json` |

Dosyanın tam yolu pencerenin en altında yazar; **JSON dosyasını aç** butonu dosyayı VS Code kuruluysa onda, değilse işletim sisteminin varsayılan programıyla açar.

**İlk açılışta veri nasıl yükleniyor?** `MainWindow` kurucusu `new UrunDeposu(...)` nesnesini oluşturur,
depo da kurucusunda `Yukle()` metodunu çağırır:

1. **Dosya yoksa** (ilk açılış) liste boş başlar; dosya ilk ürün eklendiğinde oluşturulur.
2. **Dosya varsa** `File.ReadAllText` ile okunur ve `JsonSerializer.Deserialize<List<Urun>>` ile listeye çevrilir.
3. **Dosya bozuksa** veri kaybolmasın diye `urunler.bozuk-<tarih>.json` adıyla yedeklenir, uygulama boş listeyle açılır ve kullanıcıya uyarı gösterilir.

Her ekleme, güncelleme ve silmeden sonra `Kaydet()` çağrılır. Liste önce geçici bir dosyaya
(`urunler.json.tmp`) yazılır, sonra asıl dosyanın yerine taşınır; yazma yarıda kesilse bile asıl dosya
bozulmaz. Yazma başarısız olursa bellekteki değişiklik de geri alınır, yani ekrandaki liste ile dosya hep aynı kalır.

<details>
<summary><b>Örnek JSON kaydı</b></summary>

```json
{
  "Id": "a6ef12b6-3401-421d-9d41-381b63d1b861",
  "Ad": "Konserve ton balığı",
  "Kategori": "Gıda",
  "Miktar": 8,
  "SonKullanmaTarihi": "2026-12-28T00:00:00",
  "Not": "Çantanın yan gözünde",
  "EklenmeTarihi": "2026-12-14T00:21:45.564176+03:00"
}
```

Durum, kalan gün ve ikon gibi her gün değişen ya da hesaplanan alanlar `[JsonIgnore]` ile dosyaya yazılmaz.
</details>

### Teknoloji yığını

| Parça | Seçim |
| --- | --- |
| Dil | C# 12, .NET 8 (`net8.0`) |
| Arayüz | Avalonia 12.1.3, Fluent teması, XAML + code-behind (`x:Name`, `Click`) |
| Yazı tipi | Inter (`Avalonia.Fonts.Inter`) |
| Veri | .NET'in kendi `System.Text.Json` kütüphanesi, ek paket yok |
| İkonlar | Resim dosyası yok; her kategori için koddaki bir SVG yolu (`PathIcon`) |
| Test | xUnit 2.9, `Avalonia.Headless` (ekransız arayüz testi), 68 test |

### Nasıl çalışır

1. **Model** (`Models/`): `Urun` sınıfı ürünün bilgilerini ve durum hesabını tutar. Her ürünün
   değişmeyen bir `Guid Id`'si vardır; güncelleme ve silme ada ya da listedeki sıraya göre değil,
   bu Id'ye göre yapılır. Böylece filtre açıkken bile doğru kayıt silinir.
2. **Servisler** (`Services/`): arayüzden bağımsız sınıflar. `UrunDeposu` kayıtları bellekte tutar ve
   JSON dosyasına yazar, `UrunDogrulayici` form kurallarını uygular, `UrunFiltresi` arar ve sıralar,
   `HazirlikHesaplayici` eksik ihtiyaçları ve hazırlık yüzdesini bulur, `SayiGirisi` sayı alanına
   yalnızca rakam girilmesini sağlar. Arayüze bağlı olmadıkları için
   pencere açılmadan test edilebilirler.
3. **Arayüz** (`MainWindow.axaml`): XAML'deki her buton bir C# metoduna bağlıdır
   (`Click="EkleButonu_Click"`). Metot formu doğrular, depoya ekler, listeyi yeniden çizer ve bildirimi gösterir.
4. **Bildirim:** `MesajGoster` bildirime `gorunur` sınıfını ekler; `App.axaml`'daki stil onu
   animasyonla görünür yapar. Bir `DispatcherTimer` birkaç saniye sonra sınıfı kaldırır ve bildirim kaybolur.

### Testler

```bash
dotnet test
```

Beklenen sonuç: `Başarılı: 68, Başarısız: 0` (İngilizce sistemlerde `Passed: 68, Failed: 0`).
Testler JSON'a yazma ve yeniden yükleme, bozuk dosyanın yedeklenmesi, doğrulama kuralları, Türkçe
arama, filtreler, hazırlık skoru ve "filtre açıkken doğru kaydın silinmesi" durumlarını kapsar.
Arayüz testleri ana pencereyi ekransız açar ve Miktar kutusuna klavyeden harf göndererek kutuya
yalnızca rakamların girdiğini doğrular.

### Proje yapısı

```
deprem-cantasi/
├── DepremCantasi.sln
├── DepremCantasi/
│   ├── App.axaml                    # Renkler ve stiller (butonlar, liste, kartlar, bildirim animasyonu)
│   ├── MainWindow.axaml(.cs)        # Ana pencere ve olay metotları
│   ├── OnayPenceresi.axaml(.cs)     # Silmeden önce açılan onay penceresi
│   ├── Models/
│   │   ├── Urun.cs                  # Ürün sınıfı, durum hesabı, kategori listesi
│   │   └── KategoriStili.cs         # Kategori ikonları ve renkleri
│   └── Services/
│       ├── UrunDeposu.cs            # Bellekteki liste + JSON okuma/yazma (CRUD)
│       ├── UrunDogrulayici.cs       # Form doğrulama kuralları
│       ├── UrunFiltresi.cs          # Arama, filtre ve sıralama
│       ├── HazirlikHesaplayici.cs   # Eksik ihtiyaçlar ve hazırlık yüzdesi
│       └── SayiGirisi.cs            # Sayı alanına yalnızca rakam girilmesi
├── DepremCantasi.Tests/             # xUnit testleri
├── ornek-veri/urunler.json          # Sunum için hazır örnek veri
└── docs/                            # README görselleri
```

---

## English

**Keep your earthquake emergency kit ready.** Deprem Çantası Takibi (Earthquake Kit Tracker) is a desktop
app built with C# and Avalonia. It records every item in your emergency kit together with its expiry date,
highlights items that have expired or will expire within 30 days, and reminds you which basic needs
(water, food, first aid, batteries and light, hygiene, documents and cash) are still missing. Data is
stored in a local JSON file; no account or internet connection is needed. The interface is in Turkish.

### Features

- **CRUD:** add, list, view, update and delete items (with a confirmation dialog)
- **Validation:** required fields, numeric and range checks for quantity, valid expiry dates
- **Search and filters:** search by name (Turkish-aware), filter by category and status, one-click reset
- **JSON storage:** every change is saved immediately with an atomic write, and loaded again on start
- **Readiness score:** a ring that shows how many of the six basic needs are covered by non-expired items
- **Clickable summary cards**, **date shortcuts** (+6 months, +1 year, +2 years), category icons and toast notifications

### Run

Requires the [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) or newer.

```bash
git clone https://github.com/caglarsapmaz/deprem-cantasi.git
cd deprem-cantasi
dotnet run --project DepremCantasi/DepremCantasi.csproj
```

Run the tests with `dotnet test` (68 tests). Data is saved to `Documents/DepremCantasi/urunler.json`.
To start with sample data, copy `ornek-veri/urunler.json` there.

---

## Not / Note

Bu uygulama bir ders projesidir; AFAD ya da başka bir kurumun resmî ürünü değildir. Deprem çantasında
nelerin bulunması gerektiğine dair güncel bilgi için [AFAD](https://www.afad.gov.tr)'ın önerilerine bakın.

This is a student project and is not an official product of AFAD or any other institution.

<p align="center"><sub><b>Çağlar Sapmaz</b> tarafından geliştirildi · BPR213 Görsel Programlama I · 2026 · <a href="https://github.com/caglarsapmaz">github.com/caglarsapmaz</a></sub></p>
