using System.Diagnostics;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Threading;
using DepremCantasi.Models;
using DepremCantasi.Services;

namespace DepremCantasi;

public enum MesajTuru { Bilgi, Basari, Uyari, Hata }

public partial class MainWindow : Window
{
    // Tüm kayıtlar ve JSON dosyası bu nesnede tutulur.
    private readonly UrunDeposu depo;

    // Listede seçili olan ürün. Güncelle ve Sil bu nesnenin Id'sini kullanır.
    private Urun? seciliUrun;

    // Liste yenilenirken seçim kısa süre boşalır; bu sırada formu silmemek için.
    private bool listeYenileniyor;

    // Bildirimi (toast) birkaç saniye sonra gizleyen zamanlayıcı.
    private readonly DispatcherTimer bildirimZamanlayici = new();

    // Uygulama bu kurucuyla açılır: kayıtlar Belgeler klasöründeki dosyaya yazılır.
    public MainWindow() : this(UrunDeposu.VarsayilanDosyaYolu())
    {
    }

    // Arayüz testleri pencereyi geçici bir JSON dosyasıyla açmak için bunu kullanır.
    public MainWindow(string dosyaYolu)
    {
        InitializeComponent();

        // 1) JSON dosyasından kayıtları yükle (dosya yoksa boş liste gelir).
        depo = new UrunDeposu(dosyaYolu);
        DosyaYoluMetni.Text = "Kayıt dosyası: " + depo.DosyaYolu;

        // Süre dolunca bildirimi gizle ("gorunur" sınıfını kaldırmak yeterli; animasyon stilde).
        bildirimZamanlayici.Tick += (_, _) =>
        {
            bildirimZamanlayici.Stop();
            Bildirim.Classes.Remove("gorunur");
        };

        // Miktar alanına yalnızca rakam yazılabilsin.
        // Tunnel: tuş, TextBox metni değiştirmeden ÖNCE burada yakalanır; harfse iptal edilir.
        MiktarKutusu.AddHandler(TextInputEvent, MiktarKutusu_TextInput, RoutingStrategies.Tunnel);
        // Yapıştırma gibi klavye dışı yollar için ikinci kontrol.
        MiktarKutusu.TextChanged += MiktarKutusu_TextChanged;

        // 2) Açılır listeleri doldur.
        KategoriKutusu.ItemsSource = Kategoriler.Hepsi;
        KategoriFiltresi.ItemsSource = new[] { UrunFiltresi.Tumu }.Concat(Kategoriler.Hepsi).ToList();
        DurumFiltresi.ItemsSource = new[] { UrunFiltresi.Tumu }.Concat(UrunDurumlari.Hepsi).ToList();
        KategoriFiltresi.SelectedIndex = 0;
        DurumFiltresi.SelectedIndex = 0;

        // 3) Listeyi ekrana bas.
        ListeyiYenile();
        SecimDurumunuGuncelle();

        if (depo.BozukDosyaYedegi != null)
            MesajGoster($"JSON dosyası okunamadı, yedeği alındı ({Path.GetFileName(depo.BozukDosyaYedegi)}). Boş listeyle başlandı.", MesajTuru.Hata);
        else if (depo.Urunler.Count == 0)
            MesajGoster("Hoş geldin! Soldaki formdan çantandaki ilk ürünü ekle.", MesajTuru.Bilgi);
        else
            MesajGoster($"{depo.Urunler.Count} ürün dosyadan yüklendi.", MesajTuru.Bilgi);
    }

    // =====================================================================
    // CRUD butonları
    // =====================================================================

    private void EkleButonu_Click(object? sender, RoutedEventArgs e)
    {
        Urun? yeniUrun = FormdanUrunOku(new Urun());
        if (yeniUrun == null)
            return; // Doğrulama hatası var; mesaj zaten gösterildi.

        try
        {
            depo.Ekle(yeniUrun); // Listeye ekler ve JSON'a yazar.
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            MesajGoster("Kayıt dosyaya yazılamadı: " + ex.Message, MesajTuru.Hata);
            return;
        }

        FormuTemizle();
        ListeyiYenile();

        string mesaj = $"\"{yeniUrun.Ad}\" çantaya eklendi.";
        if (!GorunenUrunler().Any(u => u.Id == yeniUrun.Id))
            mesaj += " (Açık filtre nedeniyle listede görünmüyor.)";
        MesajGoster(mesaj, MesajTuru.Basari);
    }

    private void GuncelleButonu_Click(object? sender, RoutedEventArgs e)
    {
        if (seciliUrun == null)
        {
            MesajGoster("Önce listeden güncellenecek ürünü seçin.", MesajTuru.Uyari);
            return;
        }

        // Aynı Id ve eklenme tarihiyle yeni bir nesne oluşturup formdaki değerlerle dolduruyoruz.
        var guncelUrun = FormdanUrunOku(new Urun
        {
            Id = seciliUrun.Id,
            EklenmeTarihi = seciliUrun.EklenmeTarihi
        });
        if (guncelUrun == null)
            return;

        try
        {
            depo.Guncelle(guncelUrun);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidOperationException)
        {
            MesajGoster("Güncelleme kaydedilemedi: " + ex.Message, MesajTuru.Hata);
            return;
        }

        ListeyiYenile(); // Seçili ürün filtrede hâlâ görünüyorsa seçili kalır.
        if (seciliUrun == null)
            FormuTemizle();

        MesajGoster($"\"{guncelUrun.Ad}\" güncellendi.", MesajTuru.Basari);
    }

    private async void SilButonu_Click(object? sender, RoutedEventArgs e)
    {
        if (seciliUrun == null)
        {
            MesajGoster("Önce listeden silinecek ürünü seçin.", MesajTuru.Uyari);
            return;
        }

        // Tıklama anındaki seçimi sabitle: onay penceresi açıkken seçim değişse bile
        // kullanıcının onayladığı ürün silinir.
        Urun silinecek = seciliUrun;

        var onayPenceresi = new OnayPenceresi(
            $"\"{silinecek.Ad}\" çantadan silinsin mi?",
            $"{silinecek.Kategori} · {silinecek.Miktar} adet · SKT: {silinecek.SktMetni}\nBu işlem geri alınamaz.");
        bool onaylandi = await onayPenceresi.ShowDialog<bool>(this);

        if (!onaylandi)
        {
            MesajGoster("Silme işlemi iptal edildi.", MesajTuru.Bilgi);
            return;
        }

        try
        {
            depo.Sil(silinecek.Id); // Ada ya da sıraya göre değil, Id'ye göre siler.
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            MesajGoster("Silme kaydedilemedi: " + ex.Message, MesajTuru.Hata);
            return;
        }

        FormuTemizle();
        ListeyiYenile();
        MesajGoster($"\"{silinecek.Ad}\" silindi.", MesajTuru.Basari);
    }

    private void TemizleButonu_Click(object? sender, RoutedEventArgs e)
    {
        FormuTemizle();
        MesajGoster("Form temizlendi. Yeni ürün ekleyebilirsin.", MesajTuru.Bilgi);
    }

    // =====================================================================
    // Liste seçimi
    // =====================================================================

    private void UrunListesi_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        seciliUrun = UrunListesi.SelectedItem as Urun;

        // Kullanıcı bir ürün seçtiyse ayrıntılarını forma doldur.
        if (seciliUrun != null && !listeYenileniyor)
            FormuDoldur(seciliUrun);

        SecimDurumunuGuncelle();
    }

    /// <summary>Seçim yokken Güncelle ve Sil butonlarını pasif yapar.</summary>
    private void SecimDurumunuGuncelle()
    {
        bool secimVar = seciliUrun != null;
        GuncelleButonu.IsEnabled = secimVar;
        SilButonu.IsEnabled = secimVar;

        if (secimVar)
        {
            FormBasligi.Text = "Seçili ürün";
            FormAltBasligi.Text = "Değiştirip Güncelle'ye bas ya da Sil ile çıkar. Yeni kayıt için formu temizle.";
            DetayMetni.Text = $"Eklenme: {seciliUrun!.EklenmeTarihi:dd.MM.yyyy HH:mm} · Durum: {seciliUrun.Durum} ({seciliUrun.KalanMetni})";
        }
        else
        {
            FormBasligi.Text = "Yeni ürün ekle";
            FormAltBasligi.Text = "Zorunlu alanlar * ile işaretli. Düzenlemek için listeden bir ürün seç.";
            DetayMetni.Text = "";
        }
    }

    // =====================================================================
    // Arama ve filtreler
    // =====================================================================

    private void AramaKutusu_TextChanged(object? sender, TextChangedEventArgs e) => ListeyiYenile();

    private void Filtre_SelectionChanged(object? sender, SelectionChangedEventArgs e) => ListeyiYenile();

    private void FiltreTemizleButonu_Click(object? sender, RoutedEventArgs e)
    {
        AramaKutusu.Text = "";
        KategoriFiltresi.SelectedIndex = 0;
        DurumFiltresi.SelectedIndex = 0;
        ListeyiYenile();
        MesajGoster($"Filtreler temizlendi, tüm ürünler ({depo.Urunler.Count}) gösteriliyor.", MesajTuru.Bilgi);
    }

    /// <summary>
    /// Arama ve filtreleri uygulayıp listeyi, özet sayıları ve uyarıları yeniden çizer.
    /// </summary>
    private void ListeyiYenile()
    {
        // Pencere kurulurken filtre kutuları dolarken de çağrılabilir; depo henüz yoksa çık.
        if (depo == null)
            return;

        Guid? seciliId = seciliUrun?.Id;

        List<Urun> gosterilecek = UrunFiltresi.Uygula(
            depo.Urunler,
            AramaKutusu.Text,
            KategoriFiltresi.SelectedItem as string,
            DurumFiltresi.SelectedItem as string,
            DateTime.Today);

        listeYenileniyor = true;
        UrunListesi.ItemsSource = gosterilecek;
        // Seçili ürün yeni listede de varsa seçimi koru (Id ile buluyoruz).
        UrunListesi.SelectedItem = gosterilecek.FirstOrDefault(u => u.Id == seciliId);
        listeYenileniyor = false;

        // Özet kartları
        DateTime bugun = DateTime.Today;
        ToplamSayi.Text = depo.Urunler.Count.ToString();
        GecmisSayi.Text = depo.Urunler.Count(u => u.DurumHesapla(bugun) == UrunDurumlari.SuresiGecti).ToString();
        YaklasanSayi.Text = depo.Urunler.Count(u => u.DurumHesapla(bugun) == UrunDurumlari.Yaklasiyor).ToString();

        SonucMetni.Text = $"{depo.Urunler.Count} üründen {gosterilecek.Count} tanesi gösteriliyor · son kullanma tarihi en yakın olan üstte";

        // Boş liste bölümü
        BosDurumPaneli.IsVisible = gosterilecek.Count == 0;
        if (depo.Urunler.Count == 0)
        {
            BosListeBaslik.Text = "Çantan henüz boş";
            BosListeMetni.Text = "Soldaki formdan ilk ürünü ekle. Su, gıda ve ilk yardım malzemeleriyle başlayabilirsin.";
        }
        else
        {
            BosListeBaslik.Text = "Uyan ürün yok";
            BosListeMetni.Text = "Bu arama ve filtrelere uyan ürün bulunamadı. \"Filtreleri temizle\" ile tüm ürünleri görebilirsin.";
        }

        // Eksik ya da süresi geçmiş temel ihtiyaç uyarısı
        List<string> eksikler = HazirlikHesaplayici.EksikTemelKategoriler(depo.Urunler, bugun);
        EksikPaneli.IsVisible = depo.Urunler.Count > 0 && eksikler.Count > 0;
        EksikMetni.Text = "Eksik ya da süresi geçmiş temel ihtiyaçlar: " + string.Join(", ", eksikler);

        HazirlikSkorunuGuncelle(bugun);
    }

    /// <summary>
    /// Başlıktaki halkayı günceller: yüzdeye göre yayın açısı ve rengi değişir.
    /// </summary>
    private void HazirlikSkorunuGuncelle(DateTime bugun)
    {
        int karsilanan = HazirlikHesaplayici.KarsilananSayi(depo.Urunler, bugun);
        int yuzde = HazirlikHesaplayici.Yuzde(depo.Urunler, bugun);

        SkorHalkasi.SweepAngle = 360.0 * yuzde / 100; // %100 = tam daire
        SkorYuzde.Text = $"%{yuzde}";
        SkorAciklama.Text = $"6 temel ihtiyacın {karsilanan}'i hazır";

        (string renk, string baslik) = yuzde switch
        {
            100 => ("#16A34A", "Çantan hazır"),
            >= 50 => ("#D97706", "Az kaldı"),
            > 0 => ("#C2410C", "Eksikler var"),
            _ => ("#9CA3AF", "Hazırlığa başla")
        };
        SkorHalkasi.Stroke = SolidColorBrush.Parse(renk);
        SkorBaslik.Text = baslik;
    }

    // =====================================================================
    // Özet kartları: tıklayınca listeyi filtreler
    // =====================================================================

    private void ToplamKarti_Tapped(object? sender, TappedEventArgs e) => FiltreTemizleButonu_Click(sender, e);

    private void GecmisKarti_Tapped(object? sender, TappedEventArgs e)
        => DurumFiltresiniAyarla(UrunDurumlari.SuresiGecti);

    private void YaklasanKarti_Tapped(object? sender, TappedEventArgs e)
        => DurumFiltresiniAyarla(UrunDurumlari.Yaklasiyor);

    private void DurumFiltresiniAyarla(string durum)
    {
        AramaKutusu.Text = "";
        KategoriFiltresi.SelectedIndex = 0;
        DurumFiltresi.SelectedItem = durum; // SelectionChanged tetiklenir ve liste yenilenir.
        MesajGoster($"\"{durum}\" olan ürünler gösteriliyor.", MesajTuru.Bilgi);
    }

    private List<Urun> GorunenUrunler() => UrunListesi.ItemsSource as List<Urun> ?? new List<Urun>();

    // =====================================================================
    // Form yardımcıları
    // =====================================================================

    /// <summary>
    /// Formdaki değerleri doğrular. Hata varsa gösterir ve null döner;
    /// yoksa verilen ürün nesnesini doldurup geri döner.
    /// </summary>
    private Urun? FormdanUrunOku(Urun hedef)
    {
        bool sktYok = SktYokKutusu.IsChecked == true;

        List<string> hatalar = UrunDogrulayici.Dogrula(
            AdKutusu.Text,
            KategoriKutusu.SelectedItem as string,
            MiktarKutusu.Text,
            SktSecici.SelectedDate,
            sktYok,
            out int miktar);

        if (hatalar.Count > 0)
        {
            HataMetni.Text = "• " + string.Join("\n• ", hatalar);
            HataPaneli.IsVisible = true;
            MesajGoster("Kayıt yapılmadı: formdaki hataları düzeltin.", MesajTuru.Hata);
            return null;
        }

        HataPaneli.IsVisible = false;

        hedef.Ad = AdKutusu.Text!.Trim();
        hedef.Kategori = (string)KategoriKutusu.SelectedItem!;
        hedef.Miktar = miktar;
        hedef.SonKullanmaTarihi = sktYok ? null : SktSecici.SelectedDate!.Value.Date;
        hedef.Not = (NotKutusu.Text ?? "").Trim();
        return hedef;
    }

    /// <summary>
    /// Miktar kutusuna klavyeden bir karakter gelince çalışır.
    /// Rakam değilse e.Handled = true yapılır ve karakter kutuya hiç yazılmaz.
    /// </summary>
    private void MiktarKutusu_TextInput(object? sender, TextInputEventArgs e)
    {
        if (SayiGirisi.GirisKabulEdilir(e.Text))
            return;

        e.Handled = true;
        MesajGoster("Miktar alanına yalnızca rakam yazabilirsin (örnek: 6).", MesajTuru.Uyari);
    }

    /// <summary>
    /// Metin her değiştiğinde (ör. "12 adet" yapıştırılınca) rakam olmayanları temizler.
    /// </summary>
    private void MiktarKutusu_TextChanged(object? sender, TextChangedEventArgs e)
    {
        string metin = MiktarKutusu.Text ?? "";
        string temiz = SayiGirisi.SadeceRakamlar(metin);
        if (temiz == metin)
            return;

        // Atılan karakter sayısı kadar imleci geri çek ki yazmaya kaldığı yerden devam edilsin.
        int imlec = Math.Max(0, MiktarKutusu.CaretIndex - (metin.Length - temiz.Length));
        MiktarKutusu.Text = temiz; // bu atama TextChanged'i tekrar tetikler; metin artık temiz olduğu için hemen döner
        MiktarKutusu.CaretIndex = Math.Min(imlec, temiz.Length);
        MesajGoster("Miktar alanına yalnızca rakam yazılabilir; harfler çıkarıldı.", MesajTuru.Uyari);
    }

    private void FormuDoldur(Urun urun)
    {
        AdKutusu.Text = urun.Ad;
        KategoriKutusu.SelectedItem = urun.Kategori;
        MiktarKutusu.Text = urun.Miktar.ToString();
        SktYokKutusu.IsChecked = urun.SonKullanmaTarihi == null;
        SktSecici.SelectedDate = urun.SonKullanmaTarihi;
        NotKutusu.Text = urun.Not;
        HataPaneli.IsVisible = false;
    }

    private void FormuTemizle()
    {
        UrunListesi.SelectedItem = null; // seçim kalkar → Güncelle/Sil pasif olur
        AdKutusu.Text = "";
        KategoriKutusu.SelectedItem = null;
        MiktarKutusu.Text = "";
        SktYokKutusu.IsChecked = false;
        SktSecici.SelectedDate = null;
        NotKutusu.Text = "";
        HataPaneli.IsVisible = false;
        AdKutusu.Focus();
    }

    /// <summary>
    /// "+6 ay", "+1 yıl", "+2 yıl" butonları. Kaç ay ekleneceği butonun Tag'inde yazılı.
    /// </summary>
    private void TarihKisayolu_Click(object? sender, RoutedEventArgs e)
    {
        if (sender is Button buton && int.TryParse(buton.Tag?.ToString(), out int ay))
        {
            SktYokKutusu.IsChecked = false;
            SktSecici.SelectedDate = DateTime.Today.AddMonths(ay);
        }
    }

    private void SktYokKutusu_IsCheckedChanged(object? sender, RoutedEventArgs e)
    {
        bool sktYok = SktYokKutusu.IsChecked == true;
        SktSecici.IsEnabled = !sktYok;
        if (sktYok)
            SktSecici.SelectedDate = null;
    }

    // =====================================================================
    // Bildirim (toast) ve JSON dosyası
    // =====================================================================

    // Bildirim ikonları: onay işareti, ünlem, bilgi "i"si.
    private static readonly Geometry OnayIkonu = Geometry.Parse("M9,16.2 L4.8,12 L3.4,13.4 L9,19 L21,7 L19.6,5.6 Z");
    private static readonly Geometry UnlemIkonu = Geometry.Parse("M10.5,3 H13.5 V14 H10.5 Z M10.5,17 H13.5 V20 H10.5 Z");
    private static readonly Geometry BilgiIkonu = Geometry.Parse("M10.5,10 H13.5 V21 H10.5 Z M10.5,3 H13.5 V6 H10.5 Z");

    /// <summary>
    /// İşlem sonucunu sağ altta bir bildirimle gösterir. Bildirim birkaç saniye sonra kaybolur;
    /// hatalar daha uzun süre ekranda kalır.
    /// </summary>
    private void MesajGoster(string mesaj, MesajTuru tur)
    {
        (string zemin, string renk, Geometry ikon) = tur switch
        {
            MesajTuru.Basari => ("#DCFCE7", "#166534", OnayIkonu),
            MesajTuru.Uyari => ("#FEF3C7", "#92400E", UnlemIkonu),
            MesajTuru.Hata => ("#FEE2E2", "#B91C1C", UnlemIkonu),
            _ => ("#E0F2FE", "#0369A1", BilgiIkonu)
        };
        BildirimIkonZemini.Background = SolidColorBrush.Parse(zemin);
        BildirimIkonu.Foreground = SolidColorBrush.Parse(renk);
        BildirimIkonu.Data = ikon;
        BildirimMetni.Text = mesaj;

        // Bildirimi göster ve süreyi baştan başlat.
        Bildirim.Classes.Add("gorunur");
        bildirimZamanlayici.Stop();
        bildirimZamanlayici.Interval = TimeSpan.FromSeconds(tur == MesajTuru.Hata ? 6 : 4);
        bildirimZamanlayici.Start();
    }

    private void DosyayiAcButonu_Click(object? sender, RoutedEventArgs e)
    {
        if (!File.Exists(depo.DosyaYolu))
        {
            MesajGoster("Kayıt dosyası henüz oluşmadı; ilk ürünü eklediğinde oluşacak.", MesajTuru.Bilgi);
            return;
        }

        // Önce VS Code'da açmayı dene; kurulu değilse işletim sisteminin varsayılan programına düş.
        if (VsCodeIleAc(depo.DosyaYolu))
        {
            MesajGoster("JSON dosyası VS Code'da açıldı.", MesajTuru.Bilgi);
            return;
        }

        try
        {
            Process.Start(new ProcessStartInfo(depo.DosyaYolu) { UseShellExecute = true });
        }
        catch (Exception ex)
        {
            MesajGoster("Dosya açılamadı: " + ex.Message, MesajTuru.Hata);
        }
    }

    /// <summary>
    /// Dosyayı VS Code ile açmayı dener. VS Code bulunamazsa false döner.
    /// macOS'ta uygulamayı paket kimliğiyle (com.microsoft.VSCode) arar; böylece VS Code
    /// Uygulamalar klasöründe olmasa da bulunur. Windows ve Linux'ta "code" komutunu kullanır.
    /// </summary>
    private static bool VsCodeIleAc(string dosyaYolu)
    {
        try
        {
            ProcessStartInfo bilgi;
            if (OperatingSystem.IsMacOS())
            {
                bilgi = new ProcessStartInfo("open");
                bilgi.ArgumentList.Add("-b");
                bilgi.ArgumentList.Add("com.microsoft.VSCode");
                bilgi.ArgumentList.Add(dosyaYolu);
            }
            else if (OperatingSystem.IsWindows())
            {
                // "code" aslında code.cmd betiği olduğu için cmd üzerinden çalıştırılır.
                bilgi = new ProcessStartInfo("cmd.exe");
                bilgi.ArgumentList.Add("/c");
                bilgi.ArgumentList.Add("code");
                bilgi.ArgumentList.Add(dosyaYolu);
            }
            else
            {
                bilgi = new ProcessStartInfo("code");
                bilgi.ArgumentList.Add(dosyaYolu);
            }
            bilgi.UseShellExecute = false;
            bilgi.CreateNoWindow = true;
            bilgi.RedirectStandardError = true; // "uygulama bulunamadı" mesajı ekrana basılmasın

            using Process? islem = Process.Start(bilgi);
            if (islem == null)
                return false;
            // Bu komutlar VS Code'u başlatıp hemen döner; 0 dışındaki çıkış kodu "bulunamadı" demektir.
            if (!islem.WaitForExit(5000))
                return true; // hâlâ çalışıyorsa VS Code açılıyor demektir
            return islem.ExitCode == 0;
        }
        catch (Exception)
        {
            return false; // komut yoksa (ör. Linux'ta "code" kurulu değil) varsayılan programa düşülür
        }
    }
}
