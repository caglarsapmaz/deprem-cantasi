# Deprem Çantası Takibi

C# ve Avalonia ile hazırlanmış bir masaüstü uygulaması. Deprem çantasındaki ürünleri ve **son kullanma tarihlerini** takip eder. Süresi geçen ya da 30 gün içinde bitecek ürünleri renkli olarak gösterir.

> BPR213 Görsel Programlama I dönem sonu projesi · İzmir Tınaztepe Üniversitesi

![Uygulama ekranı](docs/ekran.jpg)

## Projenin konusu

**Ne işe yarıyor?** AFAD her evde bir deprem çantası bulundurulmasını öneriyor. Ancak çanta bir kez hazırlanıp dolaba kaldırılıyor, içindeki su, konserve ve ilaçların tarihi sessizce geçiyor. Deprem anında çantayı açtığınızda suyun bozulmuş, ilacın etkisini yitirmiş olması mümkün.

**Kimin için?** Ailesi için deprem çantası hazırlayan herkes için. Okul ve iş yerlerinde çanta sorumlusu olanlar için de uygun.

**Hangi ihtiyacı karşılıyor?** Çantadaki her ürünü tarihiyle kaydeder. Neyin yenilenmesi gerektiğini tek bakışta gösterir ve çantada eksik kalan temel ihtiyaçları (su, gıda, ilk yardım, pil/aydınlatma, hijyen, belge) hatırlatır.

### Temel özellikler

- **Kayıt işlemleri (CRUD):** Ürün ekleme, listeleme, seçince ayrıntıları görme, güncelleme ve onay alarak silme.
- **Girdi doğrulama:** Zorunlu alanlar, sayı olmayan veya aralık dışı miktar, seçilmemiş ya da hatalı yazılmış tarih (ör. 2207) reddedilir. Tüm hatalar formun altında birlikte listelenir.
- **Arama ve filtreleme:** Ürün adına göre arama (Türkçe İ/ı uyumlu: "İLAÇ" araması "ilaç" kaydını bulur), **kategori** filtresi, **durum** filtresi (Süresi geçti / 30 gün içinde bitiyor / Durumu iyi / Son kullanma tarihi yok) ve tek tuşla filtreleri temizleme.
- **JSON ile saklama:** Her ekleme, güncelleme ve silme işlemi anında dosyaya yazılır. Uygulama yeniden açıldığında son hal yüklenir.
- **Geri bildirim:** Her işlemden sonra sağ altta birkaç saniye görünüp kaybolan bir bildirim çıkar (başarı yeşil, uyarı turuncu, hata kırmızı). Silmeden önce onay penceresi açılır, seçim yokken Güncelle ve Sil butonları pasif kalır.
- **Çanta hazırlık skoru:** Başlıktaki halka, altı temel ihtiyaçtan (su, gıda, ilk yardım ve ilaç, pil ve aydınlatma, hijyen, belge ve para) kaçının **süresi geçmemiş** en az bir ürünle karşılandığını yüzde olarak gösterir. Eksik kalan kategoriler listenin üstünde yazılır.
- **Tıklanabilir özet kartları:** "Süresi geçti" ya da "30 günde bitiyor" kartına tıklayınca liste o duruma göre süzülür. Toplam kartı tüm filtreleri temizler.
- **Tarih kısayolları:** Tarih seçicinin altındaki **+6 ay**, **+1 yıl** ve **+2 yıl** butonları son kullanma tarihini bugünden itibaren tek tıkla doldurur.
- **Okunaklı liste:** Her kategorinin kendi ikonu ve rengi vardır. Satırın solundaki renkli şerit ve sağdaki rozet ürünün durumunu gösterir. Liste, son kullanma tarihi en yakın olan ürün üstte olacak şekilde sıralanır.

### Kısa kullanım örneği

1. Sol formda **Ürün adı**na `Su 1,5 L` yazın, **Kategori** olarak `Su` seçin, **Miktar**a `6` yazın, **Son kullanma tarihi** olarak `01.02.2027` seçin ve **Ekle**ye basın.
2. Ürün sağdaki listede yeşil **"Durumu iyi"** rozetiyle görünür, sağ altta *"Su 1,5 L" çantaya eklendi.* bildirimi çıkar ve hazırlık skoru yükselir. Tarihi elle seçmek yerine **+1 yıl** gibi bir kısayol da kullanılabilir.
3. El feneri gibi tarihi olmayan bir ürün için **"Son kullanma tarihi yok"** kutusunu işaretleyin.
4. Listeden bir ürüne tıklayın. Bilgileri forma dolar; değiştirip **Güncelle**'ye ya da **Sil**'e basın.
5. Üstteki arama kutusu ve açılır listelerle ürünleri filtreleyin ya da doğrudan **"süresi geçti"** kartına tıklayın. **Filtreleri temizle** tüm ürünleri geri getirir.

## Teknik bilgiler

| | |
|---|---|
| .NET SDK | 8.0 (`net8.0` hedeflenir; .NET 8, 9 veya 10 SDK ile derlenir) |
| Avalonia | 12.1.3 (`Avalonia`, `Avalonia.Desktop`, `Avalonia.Themes.Fluent`, `Avalonia.Fonts.Inter`) |
| JSON | .NET'in kendi `System.Text.Json` kütüphanesi (ek paket yok) |
| Test | xUnit 2.9 (`DepremCantasi.Tests` projesi, 42 test) |

### Önemli dosyalar

| Dosya | Görevi |
|---|---|
| `DepremCantasi/MainWindow.axaml` | Ana pencerenin arayüzü (skor halkası, özet kartları, form, liste, filtreler, bildirim) |
| `DepremCantasi/MainWindow.axaml.cs` | Butonların ve listenin olay metotları (Ekle, Güncelle, Sil, filtreler, kart tıklamaları, tarih kısayolları, bildirim) |
| `DepremCantasi/OnayPenceresi.axaml(.cs)` | Silmeden önce açılan "Emin misin?" penceresi |
| `DepremCantasi/Models/Urun.cs` | Ürün sınıfı (Id, Ad, Kategori, Miktar, Son kullanma tarihi, Not), durum hesabı, kategori listesi |
| `DepremCantasi/Services/UrunDeposu.cs` | Kayıtları bellekte tutar, JSON dosyasından okur ve dosyaya yazar (CRUD) |
| `DepremCantasi/Services/UrunDogrulayici.cs` | Form değerlerinin doğrulama kuralları |
| `DepremCantasi/Models/KategoriStili.cs` | Her kategorinin ikonu (SVG yolu) ve renkleri |
| `DepremCantasi/Services/UrunFiltresi.cs` | Arama, kategori/durum filtresi ve sıralama |
| `DepremCantasi/Services/HazirlikHesaplayici.cs` | Eksik temel ihtiyaçlar ve hazırlık yüzdesi |
| `DepremCantasi/App.axaml` | Uygulama genelindeki renkler ve stiller (butonlar, liste satırları, kartlar, bildirim animasyonu) |
| `DepremCantasi.Tests/` | JSON, doğrulama, filtre, hazırlık skoru ve "doğru kaydı silme" testleri |
| `ornek-veri/urunler.json` | Sunumda kullanmak için hazır örnek veri |

### Veriler nereye kaydediliyor?

Kayıtlar kullanıcının **Belgeler** klasöründeki şu dosyaya yazılır:

- Windows: `C:\Users\<kullanıcı>\Documents\DepremCantasi\urunler.json`
- macOS / Linux: `~/Documents/DepremCantasi/urunler.json`

Dosyanın tam yolu pencerenin en altında yazar. **JSON dosyasını aç** butonu dosyayı varsayılan programla açar.

**İlk açılışta veri nasıl yükleniyor?** `MainWindow` kurucusu `new UrunDeposu(...)` nesnesini oluşturur, depo da kurucusunda `Yukle()` metodunu çağırır:

1. **Dosya yoksa** (ilk açılış) liste boş başlar ve dosya ilk ürün eklendiğinde oluşturulur.
2. **Dosya varsa** `File.ReadAllText` ile okunur ve `JsonSerializer.Deserialize<List<Urun>>` ile listeye çevrilir.
3. **Dosya bozuksa** veri kaybolmasın diye dosya `urunler.bozuk-<tarih>.json` adıyla yedeklenir, uygulama boş listeyle açılır ve kullanıcıya uyarı gösterilir.

Her ekleme, güncelleme ve silme işleminden sonra `Kaydet()` çağrılır. Liste önce geçici bir dosyaya (`urunler.json.tmp`) yazılır, sonra asıl dosyanın yerine taşınır; böylece yazma yarıda kesilse bile asıl dosya bozulmaz. Yazma başarısız olursa bellekteki değişiklik de geri alınır, yani ekranda görünen liste ile dosya hep aynı kalır.

Örnek JSON kaydı:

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

## Çalıştırma adımları

### 1. Gerekenleri kurun

- [.NET SDK 8.0](https://dotnet.microsoft.com/download) veya daha yeni bir sürüm. Kurulumu kontrol etmek için:

```bash
dotnet --list-sdks
```

- Bir kod editörü (isteğe bağlı): Visual Studio 2022, JetBrains Rider ya da VS Code (C# Dev Kit eklentisiyle).

### 2. Projeyi indirin

```bash
git clone https://github.com/caglarsapmaz/deprem-cantasi.git
```

```bash
cd DepremCantasi
```

### 3. Uygulamayı çalıştırın

Terminalden (NuGet paketleri ilk çalıştırmada otomatik iner):

```bash
dotnet run --project DepremCantasi/DepremCantasi.csproj
```

Visual Studio ya da Rider ile: `DepremCantasi.sln` dosyasını açın, `DepremCantasi` projesini başlangıç projesi seçip **Çalıştır**'a basın.

### 4. Testleri çalıştırın (isteğe bağlı)

```bash
dotnet test
```

Beklenen sonuç: `Başarılı: 42, Başarısız: 0` (İngilizce sistemlerde `Passed: 42, Failed: 0`).

### Örnek veriyle başlamak (isteğe bağlı)

Boş bir çanta yerine hazır verilerle denemek için `ornek-veri/urunler.json` dosyasını yukarıdaki kayıt klasörüne kopyalayın ve uygulamayı yeniden açın. Örnek verilerde dört farklı durumun her birinden bir ürün bulunur.
