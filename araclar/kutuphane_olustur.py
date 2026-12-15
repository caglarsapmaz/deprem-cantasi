#!/usr/bin/env python3
"""
Ürün kütüphanesini (DepremCantasi/Kutuphane/) oluşturur.

Her ürün için İngilizce Wikipedia maddesinin serbest lisanslı ana görseli
Wikimedia Commons'tan indirilir; yazar ve lisans bilgisi kutuphane.json ve
KAYNAKLAR.md dosyalarına yazılır. Uygulama çalışırken internete ihtiyaç duymaz.

Çalıştırma (proje kökünden):  python3 araclar/kutuphane_olustur.py
Yalnızca Python'un standart kütüphanesini kullanır.
"""
import html
import json
import os
import re
import sys
import time
import urllib.parse
import urllib.request

KOK = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
HEDEF = os.path.join(KOK, "DepremCantasi", "Kutuphane")
FOTO = os.path.join(HEDEF, "foto")
UA = "DepremCantasi/1.0 (BPR213 student project; product image catalog builder)"
GENISLIK = 320

SU, GIDA, ILK, PIL, HIJ, BEL, GIY, DIG = (
    "Su", "Gıda", "İlk yardım ve ilaç", "Pil ve aydınlatma",
    "Hijyen", "Belge ve para", "Giysi ve battaniye", "Diğer")

# (Türkçe ad, kategori, eş anlamlılar / arama kelimeleri, İngilizce Wikipedia maddesi)
# Maddenin ana görseli uygun değilse son alan "File:..." ile elle seçilmiş bir Commons dosyasıdır.
URUNLER = [
    # ---------------------------------------------------------------- Su
    ("İçme suyu", SU, ["su", "pet şişe su", "şişe su", "pet su", "damacana su"], "Bottled water"),
    ("Su bidonu", SU, ["bidon", "damacana", "su tankı", "jerrycan"], "Jerrycan"),
    ("Maden suyu", SU, ["soda", "mineral su"], "Carbonated water"),
    ("Su arıtma tableti", SU, ["arıtma tableti", "klor tableti", "su arıtma"], "Portable water purification"),
    ("Su filtresi", SU, ["filtreli şişe", "arıtma filtresi"], "File:Under-sink Water Filter System.jpg"),
    ("Matara", SU, ["suluk", "kamp matarası"], "Canteen (bottle)"),
    ("Meyve suyu", SU, ["meyve suyu kutusu", "portakal suyu"], "Juice"),
    ("Ayran", SU, [], "Ayran"),
    ("Süt", SU, ["uzun ömürlü süt", "kutu süt"], "Milk"),
    ("Elektrolit içeceği", SU, ["sporcu içeceği", "izotonik içecek"], "Sports drink"),
    # ---------------------------------------------------------------- Gıda
    ("Konserve", GIDA, ["konserve kutusu", "hazır konserve"], "Tin can"),
    ("Ton balığı konservesi", GIDA, ["ton balığı", "konserve ton balığı", "balık konservesi"], "File:Tuna can (2).jpg"),
    ("Sardalya konservesi", GIDA, ["sardalya", "sardalye"], "Canned fish"),
    ("Kuru fasulye konservesi", GIDA, ["kuru fasulye", "fasulye konservesi", "nohut konservesi"], "Baked beans"),
    ("Bisküvi", GIDA, ["kurabiye", "petibör"], "Biscuit"),
    ("Kraker", GIDA, ["tuzlu kraker"], "Cracker (food)"),
    ("Galeta", GIDA, ["peksimet", "kuru ekmek"], "Rusk"),
    ("Ekmek", GIDA, ["paketli ekmek", "tost ekmeği"], "Bread"),
    ("Kuru üzüm", GIDA, ["üzüm kurusu"], "Raisin"),
    ("Kuru kayısı", GIDA, ["kayısı kurusu"], "Dried apricot"),
    ("Kuru incir", GIDA, ["incir"], "Common fig"),
    ("Hurma", GIDA, [], "Date palm"),
    ("Fındık", GIDA, [], "Hazelnut"),
    ("Ceviz", GIDA, [], "Walnut"),
    ("Badem", GIDA, [], "Almond"),
    ("Yer fıstığı", GIDA, ["fıstık", "fıstık ezmesi"], "File:Roasted Peanuts with shell.jpg"),
    ("Kuruyemiş", GIDA, ["karışık kuruyemiş", "çerez"], "Mixed nuts"),
    ("Leblebi", GIDA, [], "Leblebi"),
    ("Enerji barı", GIDA, ["protein bar", "granola bar", "müsli bar"], "Energy bar"),
    ("Çikolata", GIDA, ["gofret", "bitter çikolata"], "Chocolate"),
    ("Bal", GIDA, [], "Honey"),
    ("Reçel", GIDA, ["marmelat"], "Fruit preserves"),
    ("Helva", GIDA, ["tahin helvası"], "Halva"),
    ("Tahin", GIDA, [], "Tahini"),
    ("Pekmez", GIDA, ["üzüm pekmezi"], "File:Blackstrapmolasses.JPG"),
    ("Peynir", GIDA, ["üçgen peynir", "kaşar"], "Cheese"),
    ("Zeytin", GIDA, [], "Olive"),
    ("Sucuk", GIDA, [], "Sucuk"),
    ("Pastırma", GIDA, [], "Pastırma"),
    ("Hazır çorba", GIDA, ["paket çorba", "çorba"], "Instant soup"),
    ("Hazır erişte", GIDA, ["noodle", "erişte", "hazır noodle"], "Instant noodles"),
    ("Makarna", GIDA, ["spagetti"], "Pasta"),
    ("Pirinç", GIDA, ["pilavlık pirinç"], "Rice"),
    ("Bulgur", GIDA, [], "Bulgur"),
    ("Mısır gevreği", GIDA, ["kahvaltılık gevrek", "gevrek"], "Breakfast cereal"),
    ("Yulaf ezmesi", GIDA, ["yulaf"], "Rolled oats"),
    ("Hazır yemek", GIDA, ["askeri yemek", "kumanya", "hazır yemek paketi"], "Meal, Ready-to-Eat"),
    ("Bebek maması", GIDA, ["kavanoz mama", "ek gıda"], "Purée"),
    ("Bebek sütü", GIDA, ["devam sütü", "biberon maması", "formül mama"], "Infant formula"),
    ("Kedi maması", GIDA, ["kedi yemi"], "Cat food"),
    ("Köpek maması", GIDA, ["köpek yemi"], "Dog food"),
    ("Kuş yemi", GIDA, [], "Bird food"),
    ("Kesme şeker", GIDA, ["şeker", "toz şeker"], "Sugar cube"),
    ("Tuz", GIDA, ["sofra tuzu"], "Salt"),
    ("Çay", GIDA, ["poşet çay", "demlik poşet"], "Tea bag"),
    ("Hazır kahve", GIDA, ["kahve", "granül kahve"], "Instant coffee"),
    ("Sakız", GIDA, ["çiklet"], "Chewing gum"),
    ("Lokum", GIDA, [], "Turkish delight"),
    ("Şekerleme", GIDA, ["akide şekeri", "lolipop", "bonbon"], "Candy"),
    ("Cips", GIDA, ["patates cipsi"], "Potato chip"),
    ("Konserve meyve", GIDA, ["meyve konservesi", "komposto"], "Home canning"),
    # ---------------------------------------------------------------- İlk yardım ve ilaç
    ("İlk yardım çantası", ILK, ["ilk yardım seti", "ecza çantası", "ilkyardım çantası"], "First aid kit"),
    ("Yara bandı", ILK, ["band", "hansaplast", "yara bantı"], "Adhesive bandage"),
    ("Gazlı bez", ILK, ["steril gazlı bez", "spanç"], "Dressing (medicine)"),
    ("Sargı bezi", ILK, ["sargı", "rulo sargı"], "Bandage"),
    ("Elastik bandaj", ILK, ["elastik sargı", "esnek bandaj"], "Elastic bandage"),
    ("Üçgen sargı", ILK, ["kol askısı"], "Triangular bandage"),
    ("Flaster", ILK, ["tıbbi bant", "cerrahi bant"], "Surgical tape"),
    ("Pamuk", ILK, ["hidrofil pamuk"], "Cotton wool"),
    ("Antiseptik solüsyon", ILK, ["antiseptik", "batikon", "povidon iyot", "tentürdiyot", "iyot"], "Povidone-iodine"),
    ("Oksijenli su", ILK, ["hidrojen peroksit"], "File:Hydrogen peroxyde uk.jpg"),
    ("Kolonya", ILK, ["limon kolonyası"], "Kolonya"),
    ("Tıbbi alkol", ILK, ["alkol", "etil alkol"], "Rubbing alcohol"),
    ("Ağrı kesici", ILK, ["ağrı kesici ilaç", "parol", "parasetamol", "ateş düşürücü", "ilaç"], "File:Medication Paracetamol.JPG"),
    ("İbuprofen", ILK, ["nurofen", "pedifen"], "File:Pile of 200mg generic Ibuprofen tablets.jpg"),
    ("Aspirin", ILK, [], "Aspirin"),
    ("Antibiyotikli merhem", ILK, ["merhem", "yara kremi", "fucidin"], "File:Diprosalic ointment tube.jpeg"),
    ("Yanık kremi", ILK, ["yanık merhemi", "silverdin"], "File:Cream in round container.jpg"),
    ("Termometre", ILK, ["derece", "ateş ölçer"], "Thermometer"),
    ("Makas", ILK, ["küçük makas"], "Scissors"),
    ("Cımbız", ILK, [], "Tweezers"),
    ("Çengelli iğne", ILK, [], "Safety pin"),
    ("Tansiyon aleti", ILK, ["tansiyon ölçer"], "Blood pressure measurement"),
    ("Şeker ölçüm cihazı", ILK, ["şeker ölçer", "glukometre"], "Glucose meter"),
    ("İnsülin kalemi", ILK, ["insülin"], "Insulin pen"),
    ("Astım spreyi", ILK, ["inhaler", "ventolin", "fısfıs"], "Inhaler"),
    ("Göz damlası", ILK, ["damla"], "Eye drop"),
    ("Kulak tıkacı", ILK, [], "Earplug"),
    ("Tıbbi maske", ILK, ["maske", "cerrahi maske"], "Surgical mask"),
    ("Toz maskesi", ILK, ["n95 maske", "ffp2 maske", "ffp3 maske", "n95"], "N95 respirator"),
    ("Tek kullanımlık eldiven", ILK, ["tıbbi eldiven", "lateks eldiven", "nitril eldiven"], "Medical glove"),
    ("Turnike", ILK, [], "Tourniquet"),
    ("Atel", ILK, ["şişme atel"], "Splint (medicine)"),
    ("Reçeteli ilaç", ILK, ["kronik ilaç", "düzenli ilaç", "ilaç kutusu", "haftalık ilaç kutusu"], "Pill organizer"),
    ("Vitamin", ILK, ["multivitamin", "c vitamini"], "Multivitamin"),
    ("Ağızdan sıvı tuz", ILK, ["ors", "oral rehidrasyon"], "Oral rehydration therapy"),
    ("Soğuk kompres", ILK, ["buz torbası", "anlık soğuk kompres"], "Ice pack"),
    ("İshal ilacı", ILK, ["mide ilacı"], "Capsule (pharmacy)"),
    ("Alerji ilacı", ILK, ["antihistaminik"], "Blister pack"),
    ("Kas gevşetici krem", ILK, ["ağrı kremi", "jel"], "File:Hirudoid soft ointment a.jpg"),
    ("Steteskop", ILK, [], "Stethoscope"),
    # ---------------------------------------------------------------- Pil ve aydınlatma
    ("El feneri", PIL, ["fener", "cep feneri", "led fener"], "Flashlight"),
    ("Kafa lambası", PIL, ["kafa feneri"], "Headlamp (outdoor)"),
    ("Pil", PIL, ["kalem pil", "aa pil", "aaa pil", "ince pil", "yedek pil"], "AA battery"),
    ("Şarjlı pil", PIL, ["şarj edilebilir pil"], "File:IKEA LADDA rechargeable AA-batteries.jpg"),
    ("Powerbank", PIL, ["taşınabilir şarj", "harici batarya", "power bank"], "File:Oraimo power bank.jpg"),
    ("Şarj kablosu", PIL, ["usb kablo", "telefon kablosu"], "File:USB cable with twisttie.jpg"),
    ("Güneş enerjili şarj cihazı", PIL, ["güneş paneli", "solar şarj"], "Solar charger"),
    ("Mum", PIL, [], "Candle"),
    ("Kibrit", PIL, ["su geçirmez kibrit"], "Match"),
    ("Çakmak", PIL, [], "Lighter"),
    ("Gaz lambası", PIL, ["idare lambası"], "Kerosene lamp"),
    ("Kamp feneri", PIL, ["kamp lambası", "fener lamba"], "Lantern"),
    ("Işık çubuğu", PIL, ["fosforlu çubuk", "glow stick"], "Glow stick"),
    ("Pilli radyo", PIL, ["radyo", "cep radyosu"], "Transistor radio"),
    ("Dinamolu radyo", PIL, ["kurmalı radyo", "el dinamolu radyo"], "File:Eton FR300 emergency crank radio.jpg"),
    ("Yedek cep telefonu", PIL, ["tuşlu telefon", "yedek telefon"], "Feature phone"),
    ("Telsiz", PIL, ["el telsizi"], "Walkie-talkie"),
    ("Jeneratör", PIL, ["taşınabilir jeneratör"], "Engine-generator"),
    # ---------------------------------------------------------------- Hijyen
    ("Islak mendil", HIJ, ["ıslak havlu"], "Wet wipe"),
    ("Kağıt mendil", HIJ, ["mendil", "selpak", "peçete"], "Facial tissue"),
    ("Tuvalet kağıdı", HIJ, [], "Toilet paper"),
    ("Sabun", HIJ, ["kalıp sabun", "sıvı sabun"], "Soap"),
    ("El dezenfektanı", HIJ, ["dezenfektan", "el antiseptiği"], "Hand sanitizer"),
    ("Diş fırçası", HIJ, [], "Toothbrush"),
    ("Diş macunu", HIJ, [], "Toothpaste"),
    ("Şampuan", HIJ, [], "Shampoo"),
    ("Kuru şampuan", HIJ, [], "Dry shampoo"),
    ("Havlu", HIJ, ["mikrofiber havlu"], "Towel"),
    ("Hijyenik ped", HIJ, ["ped", "kadın pedi"], "Sanitary napkin"),
    ("Tampon", HIJ, [], "Tampon"),
    ("Bebek bezi", HIJ, ["çocuk bezi", "yetişkin bezi", "hasta bezi", "bez"], "Diaper"),
    ("Çöp torbası", HIJ, ["çöp poşeti", "poşet"], "Bin bag"),
    ("Tıraş bıçağı", HIJ, ["jilet"], "Razor"),
    ("Tarak", HIJ, ["fırça tarak"], "Comb"),
    ("Deodorant", HIJ, [], "Deodorant"),
    ("Portatif tuvalet", HIJ, ["seyyar tuvalet", "kimyasal tuvalet"], "Chemical toilet"),
    ("Çamaşır suyu", HIJ, ["klor"], "Bleach"),
    ("Lens solüsyonu", HIJ, ["lens", "kontakt lens"], "Contact lens"),
    ("Gargara", HIJ, ["ağız gargarası"], "Mouthwash"),
    ("Tırnak makası", HIJ, [], "Nail clipper"),
    ("Güneş kremi", HIJ, [], "Sunscreen"),
    ("Sinek kovucu", HIJ, ["sivrisinek kovucu", "böcek kovucu"], "Insect repellent"),
    ("Bulaşık deterjanı", HIJ, ["deterjan"], "Dishwashing liquid"),
    ("Kulak çubuğu", HIJ, ["pamuklu çubuk"], "Cotton swab"),
    ("Nemlendirici krem", HIJ, ["el kremi", "krem"], "Moisturizer"),
    ("Dudak kremi", HIJ, ["lip balm"], "Lip balm"),
    # ---------------------------------------------------------------- Belge ve para
    ("Nakit para", BEL, ["para", "nakit", "kağıt para", "banknot"], "Wallet"),
    ("Bozuk para", BEL, ["madeni para", "bozukluk"], "Coin"),
    ("Kimlik fotokopisi", BEL, ["kimlik", "nüfus cüzdanı", "kimlik kartı", "fotokopi"], "Identity document"),
    ("Pasaport", BEL, [], "Passport"),
    ("Ehliyet", BEL, ["sürücü belgesi"], "Driver's license"),
    ("Tapu fotokopisi", BEL, ["tapu", "tapu senedi"], "Photocopier"),
    ("Sigorta poliçesi", BEL, ["dask poliçesi", "dask", "poliçe", "sigorta"], "Insurance policy"),
    ("Reçete", BEL, ["sağlık raporu", "reçete fotokopisi"], "Medical prescription"),
    ("Aile fotoğrafı", BEL, ["fotoğraf", "vesikalık"], "Photograph"),
    ("Önemli telefonlar listesi", BEL, ["telefon listesi", "acil durum kişileri", "adres defteri"], "Address book"),
    ("Kredi kartı", BEL, ["banka kartı", "kart"], "Credit card"),
    ("USB bellek", BEL, ["flash bellek", "usb", "belge yedeği"], "USB flash drive"),
    ("Su geçirmez belge kabı", BEL, ["kilitli poşet", "belge poşeti", "fermuarlı poşet"], "Zipper storage bag"),
    ("Kalem", BEL, ["tükenmez kalem", "kurşun kalem"], "Ballpoint pen"),
    ("Defter", BEL, ["not defteri", "bloknot"], "Notebook"),
    ("Bölge haritası", BEL, ["harita", "kağıt harita"], "Road map"),
    ("Diploma", BEL, ["diploma fotokopisi"], "Diploma"),
    # ---------------------------------------------------------------- Giysi ve battaniye
    ("Battaniye", GIY, ["yün battaniye", "pike"], "Blanket"),
    ("Termal battaniye", GIY, ["isı yalıtımlı battaniye", "acil durum battaniyesi", "folyo battaniye", "uzay battaniyesi"], "Space blanket"),
    ("Uyku tulumu", GIY, ["tulum"], "Sleeping bag"),
    ("Kamp matı", GIY, ["mat", "şişme yatak", "kamp yatağı"], "Sleeping pad"),
    ("Yastık", GIY, ["şişme yastık"], "Pillow"),
    ("Yağmurluk", GIY, ["yağmur ceketi"], "Raincoat"),
    ("Panço", GIY, ["yağmur pançosu"], "File:Julie a mis son poncho (2848363220).jpg"),
    ("Mont", GIY, ["ceket", "kaban"], "Jacket"),
    ("Polar", GIY, ["polar hırka", "polar mont"], "Polar fleece"),
    ("Kazak", GIY, ["hırka"], "Sweater"),
    ("Yün çorap", GIY, ["çorap", "kalın çorap"], "Sock"),
    ("İç çamaşırı", GIY, ["yedek iç çamaşırı", "külot", "atlet"], "Undergarment"),
    ("Termal içlik", GIY, ["içlik", "termal tayt"], "File:LongJohns-20050126.jpg"),
    ("Bere", GIY, ["yün bere", "şapka"], "Knit cap"),
    ("Eldiven", GIY, ["yün eldiven", "kışlık eldiven"], "Glove"),
    ("Atkı", GIY, ["boyunluk", "şal"], "Scarf"),
    ("Bot", GIY, ["kışlık bot", "yürüyüş botu", "ayakkabı"], "Hiking boot"),
    ("Terlik", GIY, [], "Slipper"),
    ("Güneş şapkası", GIY, ["kep"], "Sun hat"),
    ("Yedek kıyafet", GIY, ["kıyafet", "eşofman"], "Laundry"),
    ("Pijama", GIY, [], "Nightwear"),
    ("Bebek kıyafeti", GIY, ["zıbın", "bebek tulumu", "body"], "Blanket sleeper"),
    ("Reflektörlü yelek", GIY, ["yelek", "ışıklı yelek"], "High-visibility clothing"),
    # ---------------------------------------------------------------- Diğer
    ("Düdük", DIG, ["acil durum düdüğü"], "Whistle"),
    ("Çakı", DIG, ["isviçre çakısı"], "Swiss Army knife"),
    ("Çok amaçlı alet", DIG, ["multitool", "pense çakı"], "Multi-tool"),
    ("İp", DIG, ["halat", "paraşüt ipi", "urgan"], "Rope"),
    ("Koli bandı", DIG, ["bant", "tamir bandı", "duct tape"], "Duct tape"),
    ("Kablo bağı", DIG, ["cırt kelepçe", "plastik kelepçe"], "Cable tie"),
    ("Çadır", DIG, ["kamp çadırı"], "Camping"),
    ("Branda", DIG, ["naylon örtü", "muşamba"], "Tarpaulin"),
    ("Pusula", DIG, [], "Compass"),
    ("İşaret aynası", DIG, ["ayna", "sinyal aynası"], "Mirror"),
    ("Kürek", DIG, ["katlanır kürek"], "Shovel"),
    ("Kazma", DIG, [], "Pickaxe"),
    ("Levye", DIG, ["küskü", "kaldıraç"], "Crowbar"),
    ("Çekiç", DIG, [], "Hammer"),
    ("Tornavida", DIG, [], "Screwdriver"),
    ("Pense", DIG, [], "File:Tool-pliers.jpg"),
    ("İngiliz anahtarı", DIG, ["anahtar takımı", "vana anahtarı"], "Adjustable spanner"),
    ("Balta", DIG, [], "Axe"),
    ("Testere", DIG, [], "Saw"),
    ("Kamp ocağı", DIG, ["portatif ocak", "ocak"], "Portable stove"),
    ("Kamp tüpü", DIG, ["gaz tüpü", "kartuş tüp", "tüp"], "Gas cylinder"),
    ("Çaydanlık", DIG, ["su ısıtıcı", "kettle"], "Kettle"),
    ("Kamp tenceresi", DIG, ["tencere", "kamp kap kacak"], "Mess kit"),
    ("Çatal kaşık", DIG, ["kaşık", "çatal", "çatal bıçak"], "Cutlery"),
    ("Konserve açacağı", DIG, ["açacak"], "Can opener"),
    ("Termos", DIG, [], "Vacuum flask"),
    ("Karton bardak", DIG, ["bardak", "plastik bardak"], "Paper cup"),
    ("Karton tabak", DIG, ["tabak", "plastik tabak"], "Paper plate"),
    ("Yangın söndürücü", DIG, ["yangın tüpü"], "Fire extinguisher"),
    ("Yangın battaniyesi", DIG, [], "Fire blanket"),
    ("Gaz maskesi", DIG, [], "Gas mask"),
    ("Baret", DIG, ["kask", "koruyucu kask"], "Hard hat"),
    ("Koruyucu gözlük", DIG, ["iş gözlüğü"], "Safety glasses"),
    ("Yedek gözlük", DIG, ["gözlük", "numaralı gözlük"], "Glasses"),
    ("Güneş gözlüğü", DIG, [], "Sunglasses"),
    ("İşitme cihazı", DIG, ["işitme cihazı pili"], "Hearing aid"),
    ("Baston", DIG, ["yürüme bastonu"], "Assistive cane"),
    ("Tekerlekli sandalye", DIG, [], "Wheelchair"),
    ("Oyun kartı", DIG, ["iskambil", "kart oyunu"], "Playing card"),
    ("Kitap", DIG, ["roman"], "Book"),
    ("Oyuncak ayı", DIG, ["oyuncak", "peluş oyuncak"], "Teddy bear"),
    ("Boyama kalemi", DIG, ["boya kalemi", "pastel boya"], "Crayon"),
    ("Evcil hayvan taşıma çantası", DIG, ["kedi çantası", "taşıma kafesi"], "Pet carrier"),
    ("Tasma", DIG, ["köpek tasması"], "Leash"),
    ("Yapıştırıcı", DIG, ["japon yapıştırıcı", "süper yapıştırıcı"], "Adhesive"),
    ("Dikiş seti", DIG, ["iğne iplik", "dikiş iğnesi"], "Sewing needle"),
    ("Sırt çantası", DIG, ["çanta", "deprem çantası", "acil durum çantası"], "Backpack"),
    ("Bel çantası", DIG, [], "Waist bag"),
    ("Şemsiye", DIG, [], "Umbrella"),
    ("Megafon", DIG, ["hoparlör"], "Megaphone"),
    ("Kol saati", DIG, ["saat"], "Watch"),
    ("Dürbün", DIG, [], "Binoculars"),
    ("Ateş başlatıcı", DIG, ["çakmak taşı", "magnezyum çubuk"], "Ferrocerium"),
    ("Kova", DIG, ["katlanır kova"], "Bucket"),
    ("Mandal", DIG, ["çamaşır mandalı"], "Clothespin"),
    ("Streç film", DIG, ["streç", "gıda filmi"], "Plastic wrap"),
    ("Alüminyum folyo", DIG, ["folyo"], "Aluminium foil"),

    # --- Evde sık bulunan, çantaya da girebilecek eşyalar (sonradan eklendi)
    ("Şarj aleti", PIL, ["şarj cihazı", "telefon şarj aleti", "şarj adaptörü", "adaptör", "şarj"], "AC adapter"),
    ("Üçlü priz", DIG, ["çoklu priz", "grup priz", "uzatma kablosu", "uzatma", "priz"], "Power strip"),
    ("Cep telefonu", PIL, ["telefon", "akıllı telefon", "cep"], "Smartphone"),
    ("Dizüstü bilgisayar", DIG, ["laptop", "bilgisayar", "notebook"], "Laptop"),
    ("Tablet", DIG, ["ipad", "tablet bilgisayar"], "Tablet computer"),
    ("Kulaklık", DIG, ["kablosuz kulaklık", "airpods"], "Headphones"),
    ("Anahtar", DIG, ["ev anahtarı", "yedek anahtar", "anahtarlık"], "Key (lock)"),
    ("Ampul", PIL, ["led ampul", "lamba"], "Incandescent light bulb"),
    ("Su ısıtıcısı", DIG, ["elektrikli su ısıtıcısı", "elektrikli çaydanlık"], "Kettle"),
    ("Mutfak bıçağı", DIG, ["bıçak"], "Kitchen knife"),
    ("Tişört", GIY, ["t shirt", "tshirt"], "T-shirt"),
    ("Pantolon", GIY, ["kot pantolon", "kot", "eşofman altı"], "Jeans"),
    ("Spor ayakkabı", GIY, ["sneaker", "koşu ayakkabısı"], "Sneakers"),
    ("Fotoğraf makinesi", DIG, ["kamera", "fotoğraf kamerası"], "Digital camera"),
    ("Duman dedektörü", DIG, ["yangın alarmı", "duman alarmı"], "Smoke detector"),
    ("Elektrikli ısıtıcı", DIG, ["ısıtıcı", "soba", "elektrik sobası"], "Space heater"),
    ("Su şişesi", SU, ["pet şişe"], "Water bottle"),
    ("Sigara", DIG, ["sigara paketi", "tütün", "paket sigara"], "Cigarette"),
    ("Elektronik sigara", DIG, ["e sigara", "vape", "puff"], "Electronic cigarette"),
]


def get_json(url):
    """API'yi çağırır; 429 (çok fazla istek) gelirse bekleyip 5 kez dener."""
    istek = urllib.request.Request(url, headers={"User-Agent": UA})
    for deneme in range(5):
        try:
            with urllib.request.urlopen(istek, timeout=30) as cevap:
                return json.loads(cevap.read().decode("utf-8"))
        except urllib.error.HTTPError as hata:
            if hata.code != 429 or deneme == 4:
                raise
            bekle = int(hata.headers.get("Retry-After") or 10 * (deneme + 1))
            print(f"  429 geldi, {bekle} sn bekleniyor…")
            time.sleep(bekle)


def api(host, params):
    params = dict(params, format="json", formatversion="2")
    return get_json(f"https://{host}/w/api.php?" + urllib.parse.urlencode(params))


def slug(metin):
    tablo = str.maketrans("çğıöşüÇĞİÖŞÜ", "cgiosuCGIOSU")
    s = metin.translate(tablo).lower()
    return re.sub(r"[^a-z0-9]+", "-", s).strip("-")


def temiz_html(metin):
    metin = re.sub(r"<[^>]+>", "", metin or "")
    return re.sub(r"\s+", " ", html.unescape(metin)).strip()


def gorselleri_bul(basliklar):
    """İngilizce madde başlığı -> {'dosya', 'thumb'}"""
    sonuc = {}
    for i in range(0, len(basliklar), 40):
        parca = basliklar[i:i + 40]
        veri = api("en.wikipedia.org", {
            "action": "query", "titles": "|".join(parca), "redirects": "1",
            "prop": "pageimages", "piprop": "thumbnail|name",
            "pithumbsize": str(GENISLIK), "pilicense": "free"})
        q = veri.get("query", {})
        # İstenen başlık -> son başlık (normalize ve yönlendirmeler)
        harita = {b: b for b in parca}
        for n in q.get("normalized", []):
            for k, v in harita.items():
                if v == n["from"]:
                    harita[k] = n["to"]
        for r in q.get("redirects", []):
            for k, v in harita.items():
                if v == r["from"]:
                    harita[k] = r["to"]
        sayfalar = {s["title"]: s for s in q.get("pages", [])}
        for istenen, son in harita.items():
            s = sayfalar.get(son, {})
            if "thumbnail" in s and "pageimage" in s:
                sonuc[istenen] = {"dosya": s["pageimage"], "thumb": s["thumbnail"]["source"]}
        time.sleep(0.5)
    return sonuc


def dosyalari_bul(dosyalar):
    """'File:Ad.jpg' biçiminde elle seçilmiş Commons dosyaları -> {'dosya', 'thumb'}"""
    sonuc = {}
    for i in range(0, len(dosyalar), 40):
        parca = dosyalar[i:i + 40]
        veri = api("commons.wikimedia.org", {
            "action": "query", "titles": "|".join(parca), "prop": "imageinfo",
            "iiprop": "url", "iiurlwidth": str(GENISLIK)})
        q = veri.get("query", {})
        harita = {b: b for b in parca}
        for n in q.get("normalized", []):
            for k, v in harita.items():
                if v == n["from"]:
                    harita[k] = n["to"]
        sayfalar = {s["title"]: s for s in q.get("pages", [])}
        for istenen, son in harita.items():
            bilgi = (sayfalar.get(son, {}).get("imageinfo") or [{}])[0]
            if "thumburl" in bilgi:
                sonuc[istenen] = {"dosya": son.split(":", 1)[1].replace(" ", "_"),
                                  "thumb": bilgi["thumburl"]}
        time.sleep(0.5)
    return sonuc


def lisanslari_bul(dosyalar):
    """Commons dosya adı -> {'yazar', 'lisans', 'sayfa'}"""
    sonuc = {}
    for i in range(0, len(dosyalar), 40):
        parca = dosyalar[i:i + 40]
        for host in ("commons.wikimedia.org", "en.wikipedia.org"):
            eksik = [d for d in parca if d not in sonuc]
            if not eksik:
                break
            veri = api(host, {
                "action": "query", "titles": "|".join("File:" + d for d in eksik),
                "prop": "imageinfo", "iiprop": "extmetadata|url",
                "iiextmetadatafilter": "Artist|LicenseShortName"})
            for s in veri.get("query", {}).get("pages", []):
                bilgi = (s.get("imageinfo") or [{}])[0]
                meta = bilgi.get("extmetadata", {})
                if not meta:
                    continue
                ad = s["title"].split(":", 1)[1].replace(" ", "_")
                sonuc[ad] = {
                    "yazar": temiz_html(meta.get("Artist", {}).get("value", "")) or "Bilinmiyor",
                    "lisans": temiz_html(meta.get("LicenseShortName", {}).get("value", "")) or "Bilinmiyor",
                    "sayfa": bilgi.get("descriptionurl", ""),
                }
            time.sleep(0.5)
    return sonuc


def indir(url, yol):
    """Görseli indirir; ağ hatasında 3 kez dener. Başaramazsa -1 döner."""
    istek = urllib.request.Request(url, headers={"User-Agent": UA})
    for deneme in range(3):
        try:
            with urllib.request.urlopen(istek, timeout=20) as cevap:
                veri = cevap.read()
            with open(yol, "wb") as f:
                f.write(veri)
            return len(veri)
        except (OSError, TimeoutError) as hata:
            print(f"  indirilemedi ({deneme + 1}/3): {os.path.basename(yol)}: {hata}")
            time.sleep(2 * (deneme + 1))
    return -1


def main():
    os.makedirs(FOTO, exist_ok=True)
    basliklar = sorted({u[3] for u in URUNLER})
    print(f"{len(URUNLER)} ürün, {len(basliklar)} Wikipedia maddesi sorgulanıyor…")
    maddeler = [b for b in basliklar if not b.startswith("File:")]
    dosyalar = [b for b in basliklar if b.startswith("File:")]
    gorseller = gorselleri_bul(maddeler)
    gorseller.update(dosyalari_bul(dosyalar))
    lisanslar = lisanslari_bul(sorted({g["dosya"] for g in gorseller.values()}))

    kayitlar, eksikler, toplam = [], [], 0
    for ad, kategori, anahtarlar, baslik in URUNLER:
        g = gorseller.get(baslik)
        lis = lisanslar.get(g["dosya"]) if g else None
        if not g or not lis:
            eksikler.append(f"{ad} ({baslik})")
            continue
        uzanti = os.path.splitext(urllib.parse.urlparse(g["thumb"]).path)[1].lower() or ".jpg"
        dosya = slug(ad) + uzanti
        yol = os.path.join(FOTO, dosya)
        if uzanti == ".gif":
            # Hareketli GIF'ler büyük olur; macOS'taki sips ile ilk karesi JPG'ye çevrilir.
            dosya = slug(ad) + ".jpg"
            yol = os.path.join(FOTO, dosya)
        if not os.path.exists(yol):
            if uzanti == ".gif":
                gecici = yol + ".gif"
                boyut = indir(g["thumb"], gecici)
                if boyut > 0:
                    os.system(f'sips -s format jpeg -Z {GENISLIK} "{gecici}" --out "{yol}" >/dev/null')
                    os.remove(gecici)
                    boyut = os.path.getsize(yol)
            else:
                boyut = indir(g["thumb"], yol)
            if boyut < 0:
                eksikler.append(f"{ad} (indirilemedi)")
                continue
            toplam += boyut
            time.sleep(0.25)
        kayitlar.append({
            "ad": ad, "kategori": kategori, "anahtarlar": anahtarlar, "foto": dosya,
            "fotoYazari": lis["yazar"][:120], "lisans": lis["lisans"], "kaynak": lis["sayfa"],
        })

    with open(os.path.join(HEDEF, "kutuphane.json"), "w", encoding="utf-8") as f:
        json.dump(kayitlar, f, ensure_ascii=False, indent=1)

    with open(os.path.join(HEDEF, "KAYNAKLAR.md"), "w", encoding="utf-8") as f:
        f.write("# Ürün kütüphanesi fotoğraf kaynakları\n\n")
        f.write("Fotoğrafların tamamı Wikimedia Commons'tan, serbest lisanslarla alınmıştır. "
                "Bu dosya `araclar/kutuphane_olustur.py` tarafından üretilir.\n\n")
        f.write("| Ürün | Fotoğraf | Yazar | Lisans |\n| --- | --- | --- | --- |\n")
        for k in kayitlar:
            yazar = k["fotoYazari"].replace("|", "/")
            f.write(f"| {k['ad']} | [{k['foto']}]({k['kaynak']}) | {yazar} | {k['lisans']} |\n")

    print(f"{len(kayitlar)} ürün yazıldı, {toplam // 1024} KB indirildi.")
    if eksikler:
        print("Görseli bulunamayanlar:", "; ".join(eksikler))
    return 0


if __name__ == "__main__":
    sys.exit(main())
