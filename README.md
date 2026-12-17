<p align="center"><img src="docs/icon.png" width="128" alt="DepremÇantam logosu"></p>

<h1 align="center">DepremÇantam</h1>

<p align="center"><strong>Çantayı hazırla, tarihleri unutma.</strong></p>

<p align="center">
  <a href="https://learn.microsoft.com/dotnet/csharp/"><img alt="C#" src="https://img.shields.io/badge/C%23-512BD4?style=for-the-badge&logo=dotnet&logoColor=white"></a>
  <a href="https://dotnet.microsoft.com/download/dotnet/8.0"><img alt=".NET 8" src="https://img.shields.io/badge/.NET_8-512BD4?style=for-the-badge&logo=dotnet&logoColor=white"></a>
  <a href="https://avaloniaui.net"><img alt="Avalonia 12.1.3" src="https://img.shields.io/badge/AVALONIA_12.1.3-8B44AC?style=for-the-badge"></a>
  <a href="https://learn.microsoft.com/dotnet/standard/serialization/system-text-json/overview"><img alt="System.Text.Json" src="https://img.shields.io/badge/SYSTEM.TEXT.JSON-1F1F1F?style=for-the-badge&logo=json&logoColor=white"></a>
  <a href="https://xunit.net"><img alt="xUnit 144 test" src="https://img.shields.io/badge/XUNIT-144%2F144_TEST-16A34A?style=for-the-badge"></a>
  <img alt="Windows, macOS, Linux" src="https://img.shields.io/badge/WINDOWS_%7C_MACOS_%7C_LINUX-555555?style=for-the-badge">
  <img alt="BPR213 Görsel Programlama I" src="https://img.shields.io/badge/BPR213-G%C3%96RSEL_PROGRAMLAMA_I-0F8A5F?style=for-the-badge">
</p>

<p align="center"><a href="#türkçe">🇹🇷 Türkçe</a> · <a href="#english">🇬🇧 English</a></p>

AFAD her evde bir deprem çantası bulundurulmasını öneriyor. Ancak çanta bir kez hazırlanıp dolaba
kaldırılıyor ve içindeki su, konserve ve ilaçların tarihi sessizce geçiyor. **DepremÇantam**
çantadaki her ürünü fotoğrafı ve son kullanma tarihiyle kaydeder, süresi geçen ya da 30 gün içinde
bitecek ürünleri renkle gösterir ve çantada eksik kalan temel ihtiyaçları hatırlatır. Kayıtlar
bilgisayardaki bir JSON dosyasında saklanır; hesap gerekmez.

<img width="1200" alt="DepremÇantam ekran görüntüsü" src="docs/ekran.jpg" />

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
- **Ürün fotoğrafları:** ürün adı yazılınca fotoğraf kendiliğinden gelir: önce uygulamayla gelen 263 ürünlük kütüphaneden (anında), yoksa internetten (Wikipedia / Wikimedia Commons). Kullanıcı kendi fotoğrafını da seçebilir. Fotoğrafın kaynağı altında yazar. Ayrıntılar [aşağıda](#ürün-fotoğrafları-nereden-geliyor).
- **Akıllı ürün adı:** yazarken kütüphaneden öneriler açılır; tanınan ürünün kategorisi de kendiliğinden seçilir. Türkçe ekler anlaşılır ("piller" → Pil, "suyu" → İçme suyu), ama "su ısıtıcısı" su sanılmaz
- **Girdi doğrulama:** Miktar kutusuna harf yazılamaz (tuşa basınca karakter girmez ve uyarı çıkar; "12 adet" yapıştırılırsa "12" kalır), zorunlu alanlar, sayı olmayan ya da aralık dışı miktar, seçilmemiş veya hatalı yazılmış tarih (ör. 2207) reddedilir; tüm hatalar formun altında birlikte listelenir
- **Çantaya uygun ürün kısıtı:** Sadece deprem çantasına konacak ürünler eklenebilir. Listede olmayan adlar ("Televizyon" gibi) ve çantaya uygun olmayan ürünler (jeneratör, laptop, su ısıtıcısı, sigara gibi) nedeniyle birlikte reddedilir
- **Gezinme:** sol menüden **kategori**, tablonun üstündeki sekmelerden **durum** seçilir; her kategorinin yanında ürün sayısı yazar. Arama Türkçe İ/ı uyumludur ("İLAÇ" araması "ilaç" kaydını bulur). Tablo 7'şer ürünlük sayfalara bölünür
- **Özet kartları ve hazırlık göstergesi:** toplam, süresi geçen, yakında biten ve durumu iyi ürün sayıları; tıklanınca tablo o duruma göre süzülür. Dilimli gösterge, altı temel ihtiyaçtan kaçının **süresi geçmemiş** bir ürünle karşılandığını yüzde olarak gösterir
- **JSON ile saklama:** her ekleme, güncelleme ve silme anında dosyaya yazılır; uygulama yeniden açılınca son hal yüklenir
- **Tarih kısayolları:** **+6 ay**, **+1 yıl** ve **+2 yıl** butonları son kullanma tarihini tek tıkla doldurur
- **Geri bildirim ve animasyonlar:** menü, sekme ya da karta tıklayınca tablo kısa bir geçişle yenilenir; her işlemden sonra sağ altta kaybolan bir bildirim çıkar; silmeden önce onay penceresi açılır

### Durum renkleri

| Renk | Durum | Anlamı |
| --- | --- | --- |
| 🔴 Kırmızı | Süresi geçti | Son kullanma tarihi geçmiş, hemen yenilenmeli |
| 🟡 Sarı | Yakında bitiyor | 30 gün içinde yenilenmesi gerekiyor |
| 🟢 Yeşil | Durumu iyi | Tarihine 30 günden fazla var |
| ⚪ Gri | Tarih yok | El feneri, düdük gibi son kullanma tarihi olmayan ürünler |

### Gereksinimler

- [.NET SDK 8.0](https://dotnet.microsoft.com/download/dotnet/8.0) ya da daha yeni bir sürüm (9 ve 10 ile de derlenir)
- Windows 10+, macOS 12+ ya da güncel bir Linux dağıtımı
- İnternet yalnızca kütüphanede olmayan ürünlerin fotoğrafı için gerekir; uygulamanın geri kalanı çevrim dışı çalışır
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
kopyalayıp uygulamayı yeniden açın. Örnek veride dört durumun her birinden bir ürün bulunur; fotoğrafları
ilk açılışta kütüphaneden kendiliğinden eklenir.

### Kısa kullanım örneği

1. Sağdaki formda **Ürün adı**na `Su 1,5 L` yazın. Fotoğraf ve **Su** kategorisi kendiliğinden gelir. **Miktar**a `6` yazın, tarihi seçin (ya da **+1 yıl**'a basın) ve **Ekle**'ye basın.
2. Ürün tabloda yeşil **"Durumu iyi"** etiketiyle görünür, sağ altta *"Su 1,5 L" çantaya eklendi.* bildirimi çıkar ve hazırlık göstergesi yükselir.
3. El feneri gibi tarihi olmayan bir ürün için **"Son kullanma tarihi yok"** kutusunu işaretleyin.
4. Tablodan bir ürüne tıklayın; bilgileri forma dolar. Değiştirip **Güncelle**'ye ya da **Sil**'e basın.
5. Sol menüden bir kategori, üstteki sekmelerden bir durum seçin ya da doğrudan **"Süresi geçti"** kartına tıklayın. **Filtreleri temizle** tüm ürünleri geri getirir.

### Ürün fotoğrafları nereden geliyor?

Ürün adı yazıldığında uygulama sırayla üç yere bakar:

1. **Hazır kütüphane** (`DepremCantasi/Kutuphane/`): 263 ürünün fotoğrafı uygulamayla birlikte gelir. Su ve konserveden kedi mamasına, şarj aletine kadar çantaya girebilecek pek çok ürün vardır. Fotoğraflar **Wikimedia Commons**'tan alınmıştır ve hepsi serbest lisanslıdır (Creative Commons ya da kamu malı). Her fotoğrafın sahibi, lisansı ve bağlantısı [Kutuphane/KAYNAKLAR.md](DepremCantasi/Kutuphane/KAYNAKLAR.md) dosyasındadır. Kütüphane [araclar/kutuphane_olustur.py](araclar/kutuphane_olustur.py) betiğiyle bir kez oluşturuldu; uygulama bu fotoğraflar için internete çıkmaz.
2. **İnternet:** ürün kütüphanede yoksa yazma bittikten 0,4 saniye sonra önce Türkçe Wikipedia'da o ürünün makalesindeki serbest lisanslı resme, bulamazsa Wikimedia Commons'a bakılır. Yanlış resim gelmesin diye yalnızca başlığı ürün adıyla eşleşen sonuçlar kabul edilir. API anahtarı gerekmez.
3. **Kullanıcının fotoğrafı:** **Fotoğraf seç** ile bilgisayardan istenen resim konabilir.

Fotoğrafın nereden geldiği formda fotoğrafın yanında yazar. Kaydedilen ürünün fotoğrafı JSON dosyasının yanındaki `fotograflar` klasörüne kopyalanır.

### Veriler nereye kaydediliyor?

Kayıtlar kullanıcının **Belgeler** klasöründeki şu dosyaya yazılır:

| Sistem | Dosya |
| --- | --- |
| Windows | `C:\Users\<kullanıcı>\Documents\DepremCantasi\urunler.json` |
| macOS / Linux | `~/Documents/DepremCantasi/urunler.json` |

Ürün fotoğrafları aynı klasördeki `fotograflar/` altında, ürünün Id'siyle adlandırılmış dosyalarda durur.
Dosyanın yolu sol menünün altındaki **Kayıt dosyası** kartında yazar; **JSON dosyasını aç** butonu dosyayı
VS Code kuruluysa onda, değilse işletim sisteminin varsayılan programıyla açar.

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
  "EklenmeTarihi": "2026-12-14T00:21:45.564176+03:00",
  "Fotograf": "a6ef12b63401421d9d41381b63d1b861.jpg",
  "FotografKaynagi": "Kaynak: Wikimedia Commons · Sevela.p (CC BY-SA 3.0)"
}
```

Durum, kalan gün ve ikon gibi her gün değişen ya da hesaplanan alanlar `[JsonIgnore]` ile dosyaya yazılmaz.
Fotoğraf alanları olmayan eski dosyalar da sorunsuz açılır.
</details>

### Teknoloji yığını

| Parça | Seçim |
| --- | --- |
| Dil | C# 12, .NET 8 (`net8.0`) |
| Arayüz | Avalonia 12.1.3, Fluent teması, XAML + code-behind (`x:Name`, `Click`) |
| Yazı tipi | Inter (`Avalonia.Fonts.Inter`) |
| Veri | .NET'in kendi `System.Text.Json` kütüphanesi, ek paket yok |
| Fotoğraf arama | `HttpClient` ile Wikipedia ve Wikimedia Commons API'si (anahtarsız) |
| İkonlar | Kategori ikonları koddaki SVG yolları (`PathIcon`); logo `Assets/logo.svg` |
| Test | xUnit 2.9, `Avalonia.Headless` (ekransız arayüz testi), 144 test |

### Nasıl çalışır

1. **Model** (`Models/`): `Urun` sınıfı ürünün bilgilerini ve durum hesabını tutar. Her ürünün
   değişmeyen bir `Guid Id`'si vardır; güncelleme ve silme ada ya da listedeki sıraya göre değil,
   bu Id'ye göre yapılır. Böylece filtre açıkken bile doğru kayıt silinir.
2. **Servisler** (`Services/`): arayüzden bağımsız sınıflar. `UrunDeposu` kayıtları ve fotoğrafları
   diske yazar, `UrunDogrulayici` form kurallarını uygular, `UrunFiltresi` arar ve sıralar,
   `HazirlikHesaplayici` eksik ihtiyaçları ve hazırlık yüzdesini bulur, `SayiGirisi` sayı alanına
   yalnızca rakam girilmesini sağlar, `UrunKutuphanesi` yazılan adı Türkçe eklerini anlayarak
   kütüphanedeki ürünle eşleştirir, `GorselBulucu` internette fotoğraf arar. Arayüze bağlı
   olmadıkları için pencere açılmadan test edilebilirler.
3. **Arayüz** (`MainWindow.axaml`): XAML'deki her buton bir C# metoduna bağlıdır
   (`Click="EkleButonu_Click"`). Metot formu doğrular, depoya ekler, tabloyu yeniden çizer ve bildirimi gösterir.
   Hazırlık göstergesi (`Controls/HazirlikGostergesi.cs`) `Render` metodunda kendini çizen özel bir kontroldür.
4. **Bildirim ve animasyon:** `MesajGoster` bildirime `gorunur` sınıfını ekler; `App.axaml`'daki stil onu
   animasyonla görünür yapar, bir `DispatcherTimer` birkaç saniye sonra kaldırır. Menü ya da sekme
   değişince tablo kısa bir `Animation` ile (saydamlık + 10 px kayma) yenilenir.

### Testler

```bash
dotnet test
```

Beklenen sonuç: `Başarılı: 144, Başarısız: 0` (İngilizce sistemlerde `Passed: 144, Failed: 0`).
Testler JSON'a yazma ve yeniden yükleme, bozuk dosyanın yedeklenmesi, doğrulama kuralları, Türkçe
arama, filtreler, hazırlık skoru ve "filtre açıkken doğru kaydın silinmesi" durumlarını kapsar.
Fotoğraf testleri; fotoğrafın kaydedilip silinmesini, kütüphanede her ürünün fotoğrafı ve lisansı
olduğunu, Türkçe eşleştirmeyi ("piller" → Pil, "ton balığı salatası" → eşleşme yok) ve internetten
gelen yanlış başlıklı sonuçların reddedildiğini denetler (internete çıkmadan). Arayüz testleri ana
pencereyi ekransız açar ve Miktar kutusuna klavyeden harf göndererek kutuya yalnızca rakamların girdiğini doğrular.

### Proje yapısı

```
deprem-cantasi/
├── DepremCantasi.sln
├── DepremCantasi/
│   ├── App.axaml                    # Renkler ve stiller (menü, sekmeler, tablo, kartlar, animasyonlar)
│   ├── MainWindow.axaml(.cs)        # Ana pencere ve olay metotları
│   ├── OnayPenceresi.axaml(.cs)     # Silmeden önce açılan onay penceresi
│   ├── Assets/                      # Logo (svg, png, Windows .ico, macOS .icns)
│   ├── Controls/
│   │   └── HazirlikGostergesi.cs    # Dilimli yarım daire hazırlık göstergesi
│   ├── Kutuphane/
│   │   ├── kutuphane.json           # 263 ürün: ad, kategori, eş anlamlılar, fotoğraf bilgisi
│   │   ├── foto/                    # Ürün fotoğrafları (Wikimedia Commons, serbest lisans)
│   │   └── KAYNAKLAR.md             # Her fotoğrafın sahibi ve lisansı
│   ├── Models/
│   │   ├── Urun.cs                  # Ürün sınıfı, durum hesabı, kategori listesi
│   │   ├── KategoriStili.cs         # Kategori ikonları ve renkleri
│   │   ├── Ikonlar.cs               # Arayüzdeki diğer ikonlar
│   │   └── MenuOgesi.cs             # Sol menü satırı (başlık, ikon, ürün sayısı)
│   └── Services/
│       ├── UrunDeposu.cs            # Bellekteki liste + JSON ve fotoğraf okuma/yazma (CRUD)
│       ├── UrunDogrulayici.cs       # Form doğrulama kuralları
│       ├── UrunFiltresi.cs          # Arama, filtre ve sıralama
│       ├── HazirlikHesaplayici.cs   # Eksik ihtiyaçlar ve hazırlık yüzdesi
│       ├── SayiGirisi.cs            # Sayı alanına yalnızca rakam girilmesi
│       ├── UrunKutuphanesi.cs       # Yazılan adı kütüphanedeki ürünle eşleştirme
│       └── GorselBulucu.cs          # Wikipedia / Wikimedia Commons'ta fotoğraf arama
├── DepremCantasi.Tests/             # xUnit testleri
├── araclar/kutuphane_olustur.py     # Kütüphaneyi Wikimedia'dan oluşturan betik
├── ornek-veri/urunler.json          # Sunum için hazır örnek veri
└── docs/                            # README görselleri
```

---

## English

**Keep your earthquake emergency kit ready.** DepremÇantam ("My Earthquake Kit") is a desktop app built
with C# and Avalonia. It records every item in your emergency kit together with a photo and its expiry date,
highlights items that have expired or will expire within 30 days, and reminds you which basic needs
(water, food, first aid, batteries and light, hygiene, documents and cash) are still missing. Data is
stored in a local JSON file; no account is needed. The interface is in Turkish.

### Features

- **CRUD:** add, list, view, update and delete items (with a confirmation dialog)
- **Product photos:** typing a product name fills in a photo automatically, first from a bundled library of 263 items, otherwise from Wikipedia / Wikimedia Commons; users can also pick their own photo. All bundled photos are freely licensed; credits are in [Kutuphane/KAYNAKLAR.md](DepremCantasi/Kutuphane/KAYNAKLAR.md)
- **Smart name field:** suggestions while typing, automatic category, Turkish suffix-aware matching
- **Validation:** required fields, numeric and range checks for quantity, valid expiry dates
- **Navigation:** category sidebar with item counts, status tabs, Turkish-aware search, paged table
- **JSON storage:** every change is saved immediately with an atomic write, and loaded again on start
- **Dashboard:** clickable summary cards and a segmented readiness gauge for the six basic needs
- **Date shortcuts** (+6 months, +1 year, +2 years), category icons, light animations and toast notifications

### Run

Requires the [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) or newer.

```bash
git clone https://github.com/caglarsapmaz/deprem-cantasi.git
cd deprem-cantasi
dotnet run --project DepremCantasi/DepremCantasi.csproj
```

Run the tests with `dotnet test` (144 tests). Data is saved to `Documents/DepremCantasi/urunler.json`,
photos to `Documents/DepremCantasi/fotograflar/`. To start with sample data, copy `ornek-veri/urunler.json` there.

---

## Not / Note

Bu uygulama bir ders projesidir; AFAD ya da başka bir kurumun resmî ürünü değildir. Deprem çantasında
nelerin bulunması gerektiğine dair güncel bilgi için [AFAD](https://www.afad.gov.tr)'ın önerilerine bakın.
Kütüphanedeki fotoğraflar kendi lisanslarıyla kullanılmıştır (bkz. [KAYNAKLAR.md](DepremCantasi/Kutuphane/KAYNAKLAR.md)).

This is a student project and is not an official product of AFAD or any other institution.
Library photos are used under their own free licenses (see [KAYNAKLAR.md](DepremCantasi/Kutuphane/KAYNAKLAR.md)).

<p align="center"><sub><b>Çağlar Sapmaz</b> tarafından geliştirildi · BPR213 Görsel Programlama I · 2026 · <a href="https://github.com/caglarsapmaz">github.com/caglarsapmaz</a></sub></p>
