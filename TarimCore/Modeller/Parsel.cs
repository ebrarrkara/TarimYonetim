using System.Text;
using TarimCore.Arayuzler;
using TarimCore.Modeller.Kayitlar;
using TarimCore.Modeller.Urunler;
using TarimCore.Modeller.Zararlilar;

namespace TarimCore.Modeller;

/// <summary>
/// Bir tarla/bahçe parçası. İçinde: ürünü, alanı, izlenen zararlıları ve sezon defteri (kayıtlar).
///
/// İki yetenek belgesi var: IRaporlanabilir (kendini raporlar) ve IUyariUretebilir (hasat kilidi vb.).
///
/// Koleksiyonlar:
///   Dictionary&lt;string, ZararliEtmen&gt; → zararlıya ADIYLA anında ulaşmak için (telefon rehberi gibi)
///   List&lt;Kayit&gt;                       → sezon defteri: hava hariç bütün kayıtlar sırayla
/// </summary>
public class Parsel : IRaporlanabilir, IUyariUretebilir
{
    private const int AdEnFazlaKarakter = 50;

    private string _ad;
    private double _alanDekar;
    private KulturBitkisi _urun;
    private Dictionary<string, ZararliEtmen> _zararlilar;
    private List<Kayit> _kayitlar;

    public Parsel(string ad, KulturBitkisi urun, double alanDekar)
    {
        if (urun == null)
        {
            throw new ArgumentNullException(nameof(urun), "Parselin ürünü seçilmelidir.");
        }
        Ad = ad;
        AlanDekar = alanDekar;
        _urun = urun;
        _kayitlar = new List<Kayit>();

        // Ürün kendi zararlı listesini üretir (polimorfik). Biz sadece rehbere ekleriz.
        // Büyük/küçük harf farkı önemsenmez: "beyazsinek" = "Beyazsinek".
        _zararlilar = new Dictionary<string, ZararliEtmen>(StringComparer.CurrentCultureIgnoreCase);
        foreach (ZararliEtmen zararli in urun.TakipEdilecekZararlilariOlustur())
        {
            _zararlilar.Add(zararli.Ad, zararli);
        }
    }

    // ═══════════════════════ Özellikler (kontrollü kapılar) ═══════════════════════

    public string Ad
    {
        get { return _ad; }
        private set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Parsel adı boş olamaz.");
            }
            if (value.Trim().Length > AdEnFazlaKarakter)
            {
                throw new ArgumentException($"Parsel adı en fazla {AdEnFazlaKarakter} karakter olabilir.");
            }
            _ad = value.Trim();
        }
    }

    /// <summary>Alan (dekar). Dışarıdan değiştirilebilir ama sadece geçerli bir değerle.</summary>
    public double AlanDekar
    {
        get { return _alanDekar; }
        set
        {
            if (value <= 0)
            {
                throw new ArgumentException("Parsel alanı 0'dan büyük olmalıdır.");
            }
            if (value > 100000)
            {
                throw new ArgumentException("Parsel alanı 100.000 dekardan büyük olamaz; değeri kontrol edin.");
            }
            _alanDekar = value;
        }
    }

    public KulturBitkisi Urun
    {
        get { return _urun; }
    }

    public string UrunAdi
    {
        get { return _urun.Ad; }
    }

    // ═══════════════════════ Zararlılar ═══════════════════════

    public List<ZararliEtmen> Zararlilar()
    {
        return new List<ZararliEtmen>(_zararlilar.Values);
    }

    public List<string> ZararliAdlari()
    {
        return new List<string>(_zararlilar.Keys);
    }

    /// <summary>Sayım ekranındaki ComboBox için: sadece sayımla izlenen zararlılar.</summary>
    public List<string> SayimYapilabilirZararliAdlari()
    {
        List<string> adlar = new List<string>();
        foreach (ZararliEtmen zararli in _zararlilar.Values)
        {
            if (zararli.SayimIleTakipEdilir)   // polimorfik özellik: her zararlı kendisi söyler
            {
                adlar.Add(zararli.Ad);
            }
        }
        return adlar;
    }

    public ZararliEtmen ZararliGetir(string zararliAdi)
    {
        ZararliEtmen zararli;
        if (string.IsNullOrWhiteSpace(zararliAdi) || !_zararlilar.TryGetValue(zararliAdi.Trim(), out zararli))
        {
            throw new KeyNotFoundException($"'{zararliAdi}' bu parselde ({UrunAdi}) takip edilen bir zararlı değil.");
        }
        return zararli;
    }

    // ═══════════════════════ Kayıt ekleme / silme ═══════════════════════

    /// <summary>
    /// Sayım ekler. Sayımın bu zararlı için geçerli olup olmadığına ZARARLININ KENDİSİ karar verir
    /// (SayimiDogrula polimorfiktir: Yeşilkurt "bulaşık ≤ incelenen" der, Elma içkurdu "ben sayılmam" der).
    /// </summary>
    public void SayimEkle(SayimKaydi sayim)
    {
        if (sayim == null)
        {
            throw new ArgumentNullException(nameof(sayim), "Sayım kaydı boş olamaz.");
        }
        ZararliEtmen zararli = ZararliGetir(sayim.ZararliAdi);
        zararli.SayimiDogrula(sayim);
        _kayitlar.Add(sayim);
    }

    public void IlaclamaEkle(IlaclamaKaydi ilaclama)
    {
        if (ilaclama == null)
        {
            throw new ArgumentNullException(nameof(ilaclama), "İlaçlama kaydı boş olamaz.");
        }
        ZararliGetir(ilaclama.HedefZararli);   // hedef bu parselde yoksa hata fırlatır
        if (ilaclama.UygulananAlanDekar > AlanDekar)
        {
            throw new ArgumentException(
                $"İlaçlanan alan ({ilaclama.UygulananAlanDekar:0.##} da) parsel alanından ({AlanDekar:0.##} da) büyük olamaz.");
        }
        _kayitlar.Add(ilaclama);
    }

    /// <summary>Yanlış girilen bir kaydı siler. Silindiyse true döner.</summary>
    public bool KayitSil(Kayit kayit)
    {
        return _kayitlar.Remove(kayit);
    }

    /// <summary>Sezon defteri: bütün kayıtlar tarihe göre sıralı (kopya liste).</summary>
    public List<Kayit> Kayitlar()
    {
        List<Kayit> sirali = new List<Kayit>(_kayitlar);
        sirali.Sort((a, b) => a.Tarih.CompareTo(b.Tarih));
        return sirali;
    }

    /// <summary>Sadece sayım kayıtları (OfType: listeden belirli türdekileri süzer).</summary>
    public List<SayimKaydi> SayimKayitlari()
    {
        return _kayitlar.OfType<SayimKaydi>().ToList();
    }

    public List<IlaclamaKaydi> IlaclamaKayitlari()
    {
        return _kayitlar.OfType<IlaclamaKaydi>().ToList();
    }

    // ═══════════════════════ Değerlendirme (POLİMORFİZMİN KALBİ) ═══════════════════════

    /// <summary>
    /// Parseldeki bütün zararlıları verilen tarihe göre değerlendirir.
    /// Dikkat: Döngüde "bu zararlı hangi tür?" diye HİÇ sorulmuyor.
    /// Her zararlı KararVer'i kendi kuralıyla çalıştırıyor.
    /// </summary>
    public List<MucadeleKarari> Degerlendir(IEnumerable<HavaKaydi> havaKayitlari, DateTime tarih)
    {
        List<MucadeleKarari> kararlar = new List<MucadeleKarari>();
        foreach (ZararliEtmen zararli in _zararlilar.Values)
        {
            DegerlendirmeVerisi veri = new DegerlendirmeVerisi(
                tarih, havaKayitlari, SonSayim(zararli.Ad, tarih), SonIlaclama(zararli.Ad, tarih));

            kararlar.Add(zararli.KararVer(veri));   // ← POLİMORFİK ÇAĞRI
        }
        return kararlar;
    }

    // ═══════════════════════ Hasat kilidi ve maliyet ═══════════════════════

    /// <summary>Verilen tarihte, yapılmış bir ilaçlamanın bekleme süresi hâlâ devam ediyorsa false.</summary>
    public bool HasatYapilabilirMi(DateTime tarih)
    {
        return HasatKilidiBitisi(tarih) <= tarih.Date;
    }

    /// <summary>
    /// Hasadın serbest kalacağı tarih. Kilit yoksa verilen tarihin kendisi döner.
    /// Birden çok ilaçlama varsa EN GEÇ biten bekleme süresi esas alınır.
    /// </summary>
    public DateTime HasatKilidiBitisi(DateTime tarih)
    {
        DateTime enGec = tarih.Date;
        foreach (IlaclamaKaydi ilaclama in IlaclamaKayitlari())
        {
            if (ilaclama.Tarih <= tarih.Date && ilaclama.HasataIzinTarihi > enGec)
            {
                enGec = ilaclama.HasataIzinTarihi;
            }
        }
        return enGec;
    }

    /// <summary>
    /// Toplam masraf. Dikkat: Burada "İlaçlama kaydı" diye değil, "IMaliyetli olan her kayıt" diye toplanıyor.
    /// İleride Gübreleme kaydı eklenip IMaliyetli yapılırsa bu metot hiç değişmeden onu da toplar.
    /// </summary>
    public decimal ToplamMaliyet()
    {
        decimal toplam = 0;
        foreach (IMaliyetli maliyetli in _kayitlar.OfType<IMaliyetli>())
        {
            toplam += maliyetli.MaliyetHesapla();
        }
        return toplam;
    }

    // ═══════════════════════ Arayüz sözleşmeleri ═══════════════════════

    /// <summary>IUyariUretebilir: Parselin kendi bilgisinden çıkan uyarılar (hava gerektirmeyenler).</summary>
    public List<string> UyariUret(DateTime tarih)
    {
        List<string> uyarilar = new List<string>();
        if (!HasatYapilabilirMi(tarih))
        {
            uyarilar.Add($"[{Ad}] HASAT YAPMAYIN: İlaç bekleme süresi {HasatKilidiBitisi(tarih):dd.MM.yyyy} tarihinde doluyor.");
        }
        return uyarilar;
    }

    /// <summary>IRaporlanabilir: Parselin özet raporu.</summary>
    public string RaporOlustur()
    {
        StringBuilder sb = new StringBuilder();
        sb.AppendLine($"PARSEL: {Ad} | Ürün: {UrunAdi} ({_urun.UrunGrubu}) | Alan: {AlanDekar:0.##} da");
        sb.AppendLine($"  İzlenen zararlılar: {string.Join(", ", ZararliAdlari())}");
        sb.AppendLine($"  Sayım: {SayimKayitlari().Count} kayıt | İlaçlama: {IlaclamaKayitlari().Count} kayıt");
        sb.Append($"  Toplam ilaçlama maliyeti: {ToplamMaliyet():N2} TL");
        return sb.ToString();
    }

    public override string ToString()
    {
        return $"{Ad} ({UrunAdi})";
    }

    // ═══════════════════════ Yardımcılar (private) ═══════════════════════

    private SayimKaydi SonSayim(string zararliAdi, DateTime tarih)
    {
        SayimKaydi son = null;
        foreach (SayimKaydi sayim in SayimKayitlari())
        {
            bool buZararli = string.Equals(sayim.ZararliAdi, zararliAdi, StringComparison.CurrentCultureIgnoreCase);
            if (buZararli && sayim.Tarih <= tarih.Date && (son == null || sayim.Tarih >= son.Tarih))
            {
                son = sayim;
            }
        }
        return son;
    }

    private IlaclamaKaydi SonIlaclama(string zararliAdi, DateTime tarih)
    {
        IlaclamaKaydi son = null;
        foreach (IlaclamaKaydi ilaclama in IlaclamaKayitlari())
        {
            bool buZararli = string.Equals(ilaclama.HedefZararli, zararliAdi, StringComparison.CurrentCultureIgnoreCase);
            if (buZararli && ilaclama.Tarih <= tarih.Date && (son == null || ilaclama.Tarih >= son.Tarih))
            {
                son = ilaclama;
            }
        }
        return son;
    }
}
