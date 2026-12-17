using System.Diagnostics;
using System.Globalization;
using System.Text.Json;
using Avalonia.Animation;
using Avalonia.Animation.Easings;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.LogicalTree;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Styling;
using Avalonia.Platform.Storage;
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

    // ---- Sol menü, durum sekmeleri ve sayfalama ----
    // Sol menüdeki satırlar: "Tüm ürünler" + her kategori (yanında ürün sayısı).
    private readonly List<MenuOgesi> menuOgeleri = new();

    // Tablonun üstündeki sekmeler: ekranda görünen ad → filtrede kullanılan durum.
    private static readonly (string Baslik, string Durum)[] Sekmeler =
    {
        ("Tümü", UrunFiltresi.Tumu),
        ("Süresi geçenler", UrunDurumlari.SuresiGecti),
        ("Yakında bitenler", UrunDurumlari.Yaklasiyor),
        ("Durumu iyi", UrunDurumlari.Iyi),
        ("Tarihsiz", UrunDurumlari.SktYok),
    };

    // Arama ve filtrelere uyan ürünlerin tamamı; tabloda bunun yalnızca bir sayfası görünür.
    private List<Urun> filtreliUrunler = new();
    private int sayfa;                    // 0'dan başlar
    private const int SayfaBoyutu = 7;

    // ---- Ürün fotoğrafı ----
    // Hazır ürün kütüphanesi: Kutuphane/kutuphane.json ve fotoğrafları (programla birlikte gelir).
    private readonly UrunKutuphanesi kutuphane = new(UrunKutuphanesi.VarsayilanKlasor());

    // Kullanıcı yazmayı bırakınca görsel aransın diye bekleten zamanlayıcı (her tuşta baştan başlar).
    private readonly DispatcherTimer gorselZamanlayici = new() { Interval = TimeSpan.FromMilliseconds(400) };

    // Yeni harf yazılınca yarım kalan internet aramasını iptal etmek için.
    private CancellationTokenSource? gorselIptal;

    // Formda şu an gösterilen fotoğraf (Ekle/Güncelle'de dosyaya yazılır).
    private byte[]? formFotoVerisi;
    private string? formFotoUzantisi;
    private string? formFotoKaynagi;
    private bool formFotoDegisti;        // fotoğraf değiştiyse dosya yeniden yazılır
    private bool kullaniciFotografiSecti; // kullanıcının kendi fotoğrafını otomatik arama ezmesin
    private string? programlaYazilanAd;   // formu kod doldurduğunda arama başlamasın
    private bool kategoriOtomatik;        // kategoriyi kütüphane seçtiyse, ad değişince geri alınır
    private bool kategoriKodlaSeciliyor;

    private const string KullaniciFotoKaynagi = "Kaynak: Senin fotoğrafın";
    private const string VarsayilanFotoBilgisi =
        "Ürün adını yazınca fotoğrafı kendiliğinden gelir. İstersen kendi fotoğrafını da seçebilirsin.";

    // Uygulama bu kurucuyla açılır: kayıtlar Belgeler klasöründeki dosyaya yazılır.
    public MainWindow() : this(UrunDeposu.VarsayilanDosyaYolu())
    {
    }

    // Arayüz testleri pencereyi geçici bir JSON dosyasıyla açmak için bunu kullanır.
    public MainWindow(string dosyaYolu)
    {
        InitializeComponent();
        KartlaraBasmaEfektiBagla();

        // 1) JSON dosyasından kayıtları yükle (dosya yoksa boş liste gelir).
        depo = new UrunDeposu(dosyaYolu);
        // Ekranda kullanıcı klasörü "~" ile kısaltılır (sunumda kullanıcı adı görünmesin).
        DosyaYoluMetni.Text = KisaYol(depo.DosyaYolu);
        ToolTip.SetTip(DosyaYoluMetni, depo.DosyaYolu);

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

        // Ürün adı kutusu kütüphaneden öneri gösterir; yazmayı bırakınca fotoğraf aranır.
        AdKutusu.ItemsSource = kutuphane.Urunler;
        AdKutusu.ItemFilter = (yazilan, oge) => oge is KutuphaneUrunu k && UrunKutuphanesi.OneriyeUyar(yazilan, k);
        AdKutusu.TextChanged += AdKutusu_TextChanged;
        KategoriKutusu.SelectionChanged += (_, _) =>
        {
            if (!kategoriKodlaSeciliyor)
                kategoriOtomatik = false; // kullanıcı kendisi seçti, artık dokunma
        };
        gorselZamanlayici.Tick += async (_, _) =>
        {
            gorselZamanlayici.Stop();
            await GorseliGuncelleAsync(AdKutusu.Text);
        };

        // 2) Form kategorisini, sol menüyü ve durum sekmelerini doldur.
        KategoriKutusu.ItemsSource = Kategoriler.Hepsi;
        menuOgeleri.Add(new MenuOgesi("Tüm ürünler", UrunFiltresi.Tumu, () => Ikonlar.Tumu));
        menuOgeleri.AddRange(Kategoriler.Hepsi.Select(k => new MenuOgesi(k, k, () => KategoriStili.Ikon(k))));
        KategoriMenusu.ItemsSource = menuOgeleri;
        DurumSekmeleri.ItemsSource = Sekmeler.Select(s => s.Baslik).ToList();
        KategoriMenusu.SelectedIndex = 0;
        DurumSekmeleri.SelectedIndex = 0;
        TarihMetni.Text = DateTime.Today.ToString("d MMMM yyyy, dddd", new CultureInfo("tr-TR"));

        // 3) Listeyi ekrana bas.
        ListeyiYenile();
        SecimDurumunuGuncelle();

        int fotografEklenen = EksikFotograflariTamamla();
        if (fotografEklenen > 0)
            ListeyiYenile();

        if (depo.BozukDosyaYedegi != null)
            MesajGoster($"JSON dosyası okunamadı, yedeği alındı ({Path.GetFileName(depo.BozukDosyaYedegi)}). Boş listeyle başlandı.", MesajTuru.Hata);
        else if (depo.Urunler.Count == 0)
            MesajGoster("Hoş geldin! Sağdaki formdan çantandaki ilk ürünü ekle.", MesajTuru.Bilgi);
        else
            MesajGoster($"{depo.Urunler.Count} ürün dosyadan yüklendi."
                + (fotografEklenen > 0 ? $" {fotografEklenen} ürünün fotoğrafı kütüphaneden eklendi/yenilendi." : ""), MesajTuru.Bilgi);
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
            // Önce fotoğraf dosyası "fotograflar" klasörüne yazılır, sonra kayıt JSON'a.
            if (formFotoVerisi != null)
                depo.FotografiYaz(yeniUrun, formFotoVerisi, formFotoUzantisi, formFotoKaynagi);
            depo.Ekle(yeniUrun); // Listeye ekler ve JSON'a yazar.
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            MesajGoster("Kayıt dosyaya yazılamadı: " + ex.Message, MesajTuru.Hata);
            return;
        }

        FormuTemizle();
        ListeyiYenile(yeniUrun.Id); // yeni ürün hangi sayfadaysa oraya gidilir

        string mesaj = $"\"{yeniUrun.Ad}\" çantaya eklendi.";
        if (!filtreliUrunler.Any(u => u.Id == yeniUrun.Id))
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
        // Fotoğraf değişmediyse eski fotoğraf bilgisi aynen taşınır.
        var guncelUrun = FormdanUrunOku(new Urun
        {
            Id = seciliUrun.Id,
            EklenmeTarihi = seciliUrun.EklenmeTarihi,
            Fotograf = seciliUrun.Fotograf,
            FotografKaynagi = seciliUrun.FotografKaynagi
        });
        if (guncelUrun == null)
            return;

        try
        {
            if (formFotoDegisti)
                depo.FotografiYaz(guncelUrun, formFotoVerisi, formFotoUzantisi, formFotoKaynagi);
            depo.Guncelle(guncelUrun);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidOperationException)
        {
            MesajGoster("Güncelleme kaydedilemedi: " + ex.Message, MesajTuru.Hata);
            return;
        }

        ListeyiYenile(guncelUrun.Id); // Seçili ürün filtrede hâlâ varsa onun sayfasına gidilir ve seçili kalır.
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

    // Arama ya da filtre değişince ilk sayfaya dönülür.
    private void AramaKutusu_TextChanged(object? sender, TextChangedEventArgs e)
    {
        sayfa = 0;
        ListeyiYenile();
    }

    private void KategoriMenusu_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        sayfa = 0;
        ListeyiYenile();
        TabloyuCanlandir();
    }

    // Tablo animasyonu: 0,22 sn'de saydamdan görünüre gelir ve 10 px aşağıdan yerine kayar.
    // Yalnızca saydamlık ve konum değiştiği için hafiftir (tablo yeniden ölçülmez).
    private static readonly Animation TabloAnimasyonu = new()
    {
        Duration = TimeSpan.FromMilliseconds(220),
        Easing = new CubicEaseOut(),
        FillMode = FillMode.Forward,
        Children =
        {
            new KeyFrame
            {
                Cue = new Cue(0),
                Setters = { new Setter(OpacityProperty, 0.0), new Setter(TranslateTransform.YProperty, 10.0) }
            },
            new KeyFrame
            {
                Cue = new Cue(1),
                Setters = { new Setter(OpacityProperty, 1.0), new Setter(TranslateTransform.YProperty, 0.0) }
            }
        }
    };

    // Art arda hızlı tıklamada önceki animasyon iptal edilip yenisi baştan başlar.
    private CancellationTokenSource? tabloAnimasyonIptal;

    /// <summary>
    /// Ev klasörüyle başlayan yolu "~" ile kısaltır: /Users/ali/Documents/x.json → ~/Documents/x.json
    /// </summary>
    public static string KisaYol(string yol)
    {
        string ev = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
        if (ev.Length > 0 && yol.StartsWith(ev, StringComparison.OrdinalIgnoreCase))
            return "~" + yol.Substring(ev.Length);
        return yol;
    }

    private void TabloyuCanlandir()
    {
        tabloAnimasyonIptal?.Cancel();
        tabloAnimasyonIptal = new CancellationTokenSource();
        _ = TabloAnimasyonu.RunAsync(TabloAlani, tabloAnimasyonIptal.Token);
    }

    private void DurumSekmeleri_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        sayfa = 0;
        ListeyiYenile();
        TabloyuCanlandir();
    }

    // İstatistik kartları Border olduğu için kendiliğinden "basılı" durumu yok;
    // basınca "basili" sınıfı eklenir, bırakınca kaldırılır (görünüm App.axaml'de).
    private void KartlaraBasmaEfektiBagla()
    {
        foreach (Border kart in this.GetLogicalDescendants().OfType<Border>().Where(b => b.Classes.Contains("istatistik")))
        {
            kart.PointerPressed += (_, _) => kart.Classes.Add("basili");
            kart.PointerReleased += (_, _) => kart.Classes.Remove("basili");
            kart.PointerExited += (_, _) => kart.Classes.Remove("basili");
        }
    }

    // Sol menüde seçili kategori (yoksa "Tümü").
    private string SeciliKategori() => (KategoriMenusu.SelectedItem as MenuOgesi)?.Filtre ?? UrunFiltresi.Tumu;

    // Seçili sekmenin durumu (yoksa "Tümü").
    private string SeciliDurum() =>
        DurumSekmeleri.SelectedIndex >= 0 ? Sekmeler[DurumSekmeleri.SelectedIndex].Durum : UrunFiltresi.Tumu;

    private void FiltreTemizleButonu_Click(object? sender, RoutedEventArgs e)
    {
        AramaKutusu.Text = "";
        KategoriMenusu.SelectedIndex = 0;
        DurumSekmeleri.SelectedIndex = 0;
        sayfa = 0;
        ListeyiYenile();
        TabloyuCanlandir();
        MesajGoster($"Filtreler temizlendi, tüm ürünler ({depo.Urunler.Count}) gösteriliyor.", MesajTuru.Bilgi);
    }

    /// <summary>
    /// Arama ve filtreleri uygulayıp tabloyu (geçerli sayfayı), sayfa numaralarını,
    /// özet sayıları, sol menüdeki sayıları ve uyarıları yeniden çizer.
    /// gosterilecekId verilirse o ürünün bulunduğu sayfaya gidilir (yeni eklenen/güncellenen ürün).
    /// </summary>
    private void ListeyiYenile(Guid? gosterilecekId = null)
    {
        // Pencere kurulurken menüler dolarken de çağrılabilir; depo henüz yoksa çık.
        if (depo == null)
            return;

        Guid? seciliId = seciliUrun?.Id;

        filtreliUrunler = UrunFiltresi.Uygula(
            depo.Urunler,
            AramaKutusu.Text,
            SeciliKategori(),
            SeciliDurum(),
            DateTime.Today);

        // Sayfalama: 7'şer ürün. Gösterilmesi istenen ürün varsa onun sayfasına git.
        if (gosterilecekId != null)
        {
            int sira = filtreliUrunler.FindIndex(u => u.Id == gosterilecekId);
            if (sira >= 0)
                sayfa = sira / SayfaBoyutu;
        }
        int sayfaSayisi = Math.Max(1, (filtreliUrunler.Count + SayfaBoyutu - 1) / SayfaBoyutu);
        sayfa = Math.Clamp(sayfa, 0, sayfaSayisi - 1);
        List<Urun> sayfadakiler = filtreliUrunler.Skip(sayfa * SayfaBoyutu).Take(SayfaBoyutu).ToList();

        listeYenileniyor = true;
        UrunListesi.ItemsSource = sayfadakiler;
        // Seçili ürün bu sayfada da varsa seçimi koru (Id ile buluyoruz).
        UrunListesi.SelectedItem = sayfadakiler.FirstOrDefault(u => u.Id == seciliId);
        listeYenileniyor = false;

        SayfaNumaralariniCiz(sayfaSayisi);

        // Özet kartları
        DateTime bugun = DateTime.Today;
        ToplamSayi.Text = depo.Urunler.Count.ToString();
        GecmisSayi.Text = depo.Urunler.Count(u => u.DurumHesapla(bugun) == UrunDurumlari.SuresiGecti).ToString();
        YaklasanSayi.Text = depo.Urunler.Count(u => u.DurumHesapla(bugun) == UrunDurumlari.Yaklasiyor).ToString();
        IyiSayi.Text = depo.Urunler.Count(u => u.DurumHesapla(bugun) == UrunDurumlari.Iyi).ToString();

        // Sol menüdeki sayılar (MenuOgesi değişikliği kendisi bildirir, menü kendini günceller)
        foreach (MenuOgesi oge in menuOgeleri)
            oge.Sayi = oge.Filtre == UrunFiltresi.Tumu
                ? depo.Urunler.Count
                : depo.Urunler.Count(u => u.Kategori == oge.Filtre);

        SonucMetni.Text = filtreliUrunler.Count == 0
            ? $"{depo.Urunler.Count} ürün · uyan yok"
            : $"{filtreliUrunler.Count} ürünün {sayfa * SayfaBoyutu + 1}–{sayfa * SayfaBoyutu + sayfadakiler.Count} arası · tarihi en yakın olan üstte";

        // Boş liste bölümü
        BosDurumPaneli.IsVisible = filtreliUrunler.Count == 0;
        if (depo.Urunler.Count == 0)
        {
            BosListeBaslik.Text = "Çantan henüz boş";
            BosListeMetni.Text = "Sağdaki formdan ilk ürünü ekle. Su, gıda ve ilk yardım malzemeleriyle başlayabilirsin.";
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
    /// Tablonun altındaki sayfa düğmelerini (‹ 1 2 3 ›) baştan oluşturur.
    /// </summary>
    private void SayfaNumaralariniCiz(int sayfaSayisi)
    {
        SayfaPaneli.Children.Clear();
        SayfaPaneli.Children.Add(SayfaButonu("‹", sayfa - 1, sayfa > 0));
        for (int i = 0; i < sayfaSayisi; i++)
        {
            Button dugme = SayfaButonu((i + 1).ToString(), i, true);
            if (i == sayfa)
                dugme.Classes.Add("secili");
            SayfaPaneli.Children.Add(dugme);
        }
        SayfaPaneli.Children.Add(SayfaButonu("›", sayfa + 1, sayfa < sayfaSayisi - 1));
    }

    private Button SayfaButonu(string yazi, int hedefSayfa, bool aktif)
    {
        var dugme = new Button { Content = yazi, IsEnabled = aktif };
        dugme.Classes.Add("sayfa");
        dugme.Click += (_, _) =>
        {
            sayfa = hedefSayfa;
            ListeyiYenile();
        };
        return dugme;
    }

    /// <summary>
    /// Hazırlık göstergesini günceller: yüzdeye göre dolu dilim sayısı ve rengi değişir.
    /// </summary>
    private void HazirlikSkorunuGuncelle(DateTime bugun)
    {
        int karsilanan = HazirlikHesaplayici.KarsilananSayi(depo.Urunler, bugun);
        int yuzde = HazirlikHesaplayici.Yuzde(depo.Urunler, bugun);

        SkorGostergesi.Yuzde = yuzde; // gösterge kendini yeniden çizer
        SkorYuzde.Text = $"%{yuzde}";
        SkorAciklama.Text = $"{karsilanan}/6 temel ihtiyaç hazır";

        (string renk, string baslik) = yuzde switch
        {
            100 => ("#0F8A5F", "Çantan hazır"),
            >= 50 => ("#0F8A5F", "Az kaldı"),
            > 0 => ("#D97706", "Eksikler var"),
            _ => ("#94A3B8", "Hazırlığa başla")
        };
        IBrush firca = SolidColorBrush.Parse(renk);
        SkorGostergesi.DoluRenk = firca;
        SkorBaslik.Foreground = firca;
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

    private void IyiKarti_Tapped(object? sender, TappedEventArgs e)
        => DurumFiltresiniAyarla(UrunDurumlari.Iyi);

    private void DurumFiltresiniAyarla(string durum)
    {
        AramaKutusu.Text = "";
        KategoriMenusu.SelectedIndex = 0;
        // İlgili sekme seçilir; SelectionChanged tetiklenir ve tablo yenilenir.
        DurumSekmeleri.SelectedIndex = Array.FindIndex(Sekmeler, s => s.Durum == durum);
        TabloyuCanlandir(); // sekme zaten seçiliyse de kart tıklaması fark edilsin
        MesajGoster($"\"{durum}\" olan ürünler gösteriliyor.", MesajTuru.Bilgi);
    }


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
            out int miktar,
            kutuphane);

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

    // =====================================================================
    // Ürün fotoğrafı: kütüphane → internet → kullanıcının kendi fotoğrafı
    // =====================================================================

    /// <summary>
    /// Ürün adı her değiştiğinde çalışır. Hemen aramaz; zamanlayıcıyı baştan başlatır.
    /// Kullanıcı 0,7 sn yazmazsa GorseliGuncelleAsync çalışır (her harfte internete gitmemek için).
    /// </summary>
    private void AdKutusu_TextChanged(object? sender, TextChangedEventArgs e)
    {
        if ((AdKutusu.Text ?? "") == programlaYazilanAd)
            return; // formu kod doldurdu, kullanıcı yazmadı
        programlaYazilanAd = null;

        if (kullaniciFotografiSecti)
            return; // kullanıcının seçtiği fotoğrafın üzerine yazma

        gorselZamanlayici.Stop();
        gorselIptal?.Cancel();

        // Kütüphanede varsa beklemeden göster (diskten okumak anlık).
        if (KutuphanedenGoster(AdKutusu.Text))
            return;

        // Yoksa kullanıcı yazmayı bırakınca (0,4 sn) internette ara.
        gorselZamanlayici.Start();
    }

    /// <summary>Ad kütüphanede varsa fotoğrafını gösterir, kategori boşsa doldurur ve true döner.</summary>
    private bool KutuphanedenGoster(string? ad)
    {
        KutuphaneUrunu? hazir = kutuphane.Bul(ad);
        if (hazir == null)
        {
            // Önceki ürün için kendiliğinden seçilen kategori yeni ürüne taşınmasın.
            if (kategoriOtomatik)
            {
                KategoriyiKodlaSec(null);
                kategoriOtomatik = false;
            }
            return false;
        }

        string yol = kutuphane.FotoYolu(hazir);
        if (File.Exists(yol))
            FotoyuGoster(File.ReadAllBytes(yol), Path.GetExtension(yol), KutuphaneKaynagi(hazir));
        if (KategoriKutusu.SelectedItem == null || kategoriOtomatik)
        {
            KategoriyiKodlaSec(hazir.Kategori);
            kategoriOtomatik = true;
        }
        return true;
    }

    private void KategoriyiKodlaSec(string? kategori)
    {
        kategoriKodlaSeciliyor = true;
        KategoriKutusu.SelectedItem = kategori;
        kategoriKodlaSeciliyor = false;
    }

    private static string KutuphaneKaynagi(KutuphaneUrunu hazir)
    {
        string yazar = hazir.FotoYazari.Length > 40 ? hazir.FotoYazari[..40] + "…" : hazir.FotoYazari;
        return $"{KutuphaneKaynakOneki}{yazar} ({hazir.Lisans})";
    }

    private const string KutuphaneKaynakOneki = "Kaynak: Wikimedia Commons · ";

    /// <summary>
    /// Açılışta çalışır, internet gerekmez. Adı kütüphanede olan kayıtlı ürünlerden
    /// fotoğrafı olmayanlara fotoğraf ekler; fotoğrafı kütüphaneden gelmiş olanları da
    /// kütüphanedeki fotoğraf değiştiyse yeniler. Kullanıcının kendi fotoğrafına dokunmaz.
    /// Kaç ürünün değiştiğini döner.
    /// </summary>
    private int EksikFotograflariTamamla()
    {
        int sayi = 0;
        foreach (Urun urun in depo.Urunler.ToList())
        {
            bool kutuphanedenGelmis = urun.FotografKaynagi?.StartsWith(KutuphaneKaynakOneki) == true;
            if (urun.Fotograf != null && !kutuphanedenGelmis)
                continue; // kullanıcının ya da internetten gelen fotoğraf

            KutuphaneUrunu? hazir = kutuphane.Bul(urun.Ad);
            if (hazir == null || !File.Exists(kutuphane.FotoYolu(hazir)))
                continue;
            try
            {
                string yol = kutuphane.FotoYolu(hazir);
                byte[] veri = File.ReadAllBytes(yol);
                if (urun.FotografTamYolu != null && File.Exists(urun.FotografTamYolu)
                    && File.ReadAllBytes(urun.FotografTamYolu).AsSpan().SequenceEqual(veri))
                    continue; // zaten aynı fotoğraf
                depo.FotografiYaz(urun, veri, Path.GetExtension(yol), KutuphaneKaynagi(hazir));
                depo.Guncelle(urun); // JSON'a yazılır
                sayi++;
            }
            catch (IOException)
            {
                // Fotoğraf eklenemese de ürün olduğu gibi kalır.
            }
        }
        return sayi;
    }

    /// <summary>
    /// Yazılan ada göre fotoğrafı bulur:
    /// 1) Kütüphanede varsa fotoğraf diskten gelir, kategori boşsa o da doldurulur (internet gerekmez).
    /// 2) Yoksa Türkçe Wikipedia / Wikimedia Commons'ta aranır ve indirilir.
    /// </summary>
    private async Task GorseliGuncelleAsync(string? ad)
    {
        gorselIptal?.Cancel();
        var iptal = new CancellationTokenSource();
        gorselIptal = iptal;

        if (string.IsNullOrWhiteSpace(ad))
        {
            FotoyuTemizle(VarsayilanFotoBilgisi);
            return;
        }

        // 1) Kütüphane
        if (KutuphanedenGoster(ad))
            return;

        // 2) İnternet: önceki ürünün fotoğrafı ekranda kalmasın
        FotoyuTemizle("");
        FotoYukleniyor.IsVisible = true;
        FotoBilgisi.Text = $"\"{ad.Trim()}\" için internette görsel aranıyor…";
        try
        {
            BulunanGorsel? bulunan = await GorselBulucu.BulAsync(ad, iptal.Token);
            if (iptal.IsCancellationRequested)
                return;
            if (bulunan == null || !FotoyuGoster(bulunan.Veri, bulunan.Uzanti, bulunan.Kaynak))
                FotoyuTemizle("Bu ürün için görsel bulunamadı. İstersen \"Fotoğraf seç\" ile kendin ekleyebilirsin.");
        }
        catch (OperationCanceledException) when (iptal.IsCancellationRequested)
        {
            // Kullanıcı yeni harf yazdı; bu arama artık geçersiz.
        }
        catch (SunucuMesgulException)
        {
            FotoyuTemizle("Wikipedia şu an çok yoğun. Birkaç saniye sonra adı yeniden yazmayı dene ya da \"Fotoğraf seç\" ile kendin ekle.");
        }
        catch (Exception ex) when (ex is HttpRequestException or OperationCanceledException or JsonException)
        {
            FotoyuTemizle("İnternete ulaşılamadı; görsel eklenmedi. \"Fotoğraf seç\" ile kendin ekleyebilirsin.");
        }
        finally
        {
            if (gorselIptal == iptal)
                FotoYukleniyor.IsVisible = false;
        }
    }

    /// <summary>Fotoğrafı formdaki önizlemede gösterir. Veri resim olarak açılamazsa false döner.</summary>
    private bool FotoyuGoster(byte[] veri, string uzanti, string kaynak)
    {
        Bitmap resim;
        try
        {
            using var akis = new MemoryStream(veri);
            resim = Bitmap.DecodeToWidth(akis, 240);
        }
        catch (Exception)
        {
            return false;
        }

        FotoOnizleme.Source = resim;
        FotoYerTutucu.IsVisible = false;
        formFotoVerisi = veri;
        formFotoUzantisi = uzanti;
        formFotoKaynagi = kaynak;
        formFotoDegisti = true;
        FotoBilgisi.Text = kaynak;
        FotoKaldirButonu.IsEnabled = true;
        return true;
    }

    private void FotoyuTemizle(string bilgi)
    {
        FotoOnizleme.Source = null;
        FotoYerTutucu.IsVisible = true;
        formFotoVerisi = null;
        formFotoUzantisi = null;
        formFotoKaynagi = null;
        formFotoDegisti = true;
        FotoBilgisi.Text = bilgi;
        FotoKaldirButonu.IsEnabled = false;
    }

    /// <summary>Listeden seçilen ürünün kayıtlı fotoğrafını forma getirir.</summary>
    private void FormFotografiniYukle(Urun urun)
    {
        gorselZamanlayici.Stop();
        gorselIptal?.Cancel();

        byte[]? veri = null;
        if (urun.FotografTamYolu != null && File.Exists(urun.FotografTamYolu))
        {
            try { veri = File.ReadAllBytes(urun.FotografTamYolu); }
            catch (IOException) { veri = null; }
        }

        if (veri == null || !FotoyuGoster(veri, Path.GetExtension(urun.FotografTamYolu!), urun.FotografKaynagi ?? "Kayıtlı fotoğraf"))
            FotoyuTemizle(VarsayilanFotoBilgisi);

        formFotoDegisti = false; // sadece gösterildi, henüz değiştirilmedi
        kullaniciFotografiSecti = urun.FotografKaynagi == KullaniciFotoKaynagi;
    }

    /// <summary>Kullanıcı kendi fotoğrafını bilgisayarından seçer.</summary>
    private async void FotografSecButonu_Click(object? sender, RoutedEventArgs e)
    {
        IReadOnlyList<IStorageFile> secilenler = await StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
        {
            Title = "Ürün fotoğrafı seç",
            AllowMultiple = false,
            FileTypeFilter = new[]
            {
                new FilePickerFileType("Resimler") { Patterns = new[] { "*.jpg", "*.jpeg", "*.png", "*.webp", "*.bmp", "*.gif" } }
            }
        });
        if (secilenler.Count == 0)
            return; // vazgeçildi

        try
        {
            await using Stream akis = await secilenler[0].OpenReadAsync();
            using var bellek = new MemoryStream();
            await akis.CopyToAsync(bellek);
            if (bellek.Length > 15 * 1024 * 1024)
            {
                MesajGoster("Fotoğraf çok büyük (en fazla 15 MB).", MesajTuru.Uyari);
                return;
            }

            gorselZamanlayici.Stop();
            gorselIptal?.Cancel();
            if (!FotoyuGoster(bellek.ToArray(), Path.GetExtension(secilenler[0].Name).ToLowerInvariant(), KullaniciFotoKaynagi))
            {
                MesajGoster("Bu dosya resim olarak açılamadı.", MesajTuru.Hata);
                return;
            }
            kullaniciFotografiSecti = true;
            MesajGoster("Fotoğraf seçildi. Kaydetmek için Ekle ya da Güncelle'ye bas.", MesajTuru.Bilgi);
        }
        catch (IOException ex)
        {
            MesajGoster("Fotoğraf okunamadı: " + ex.Message, MesajTuru.Hata);
        }
    }

    private void FotoKaldirButonu_Click(object? sender, RoutedEventArgs e)
    {
        gorselZamanlayici.Stop();
        gorselIptal?.Cancel();
        FotoyuTemizle("Fotoğraf kaldırıldı. Ürün adını değiştirirsen yeniden aranır.");
        kullaniciFotografiSecti = false;
    }

    private void FormuDoldur(Urun urun)
    {
        programlaYazilanAd = urun.Ad;
        AdKutusu.Text = urun.Ad;
        FormFotografiniYukle(urun);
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
        programlaYazilanAd = "";
        AdKutusu.Text = "";
        gorselZamanlayici.Stop();
        gorselIptal?.Cancel();
        FotoyuTemizle(VarsayilanFotoBilgisi);
        formFotoDegisti = false;
        kullaniciFotografiSecti = false;
        kategoriOtomatik = false;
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
