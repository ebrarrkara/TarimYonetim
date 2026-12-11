using TarimCore.Modeller.Kayitlar;

namespace TarimCore.Modeller.Zararlilar;

/// <summary>
/// ARA ABSTRACT SINIF (aile): Sıcaklık toplamı (gün-derece) ile tahmin edilen böcekler.
///
/// Bilimsel fikir (Entomoloji AÖF, Ünite 8, s.122-124):
///  • Böcek, "gelişme eşiği" denen sıcaklığın altında uyuşuktur, gelişmez.
///  • Eşiğin üstündeki her derece, böceğin gelişimine katkıdır ("etkili sıcaklık").
///  • 1 Ocak'tan itibaren etkili sıcaklıklar toplanır. Toplam belli bir değere ulaşınca
///    (ör. Elma içkurdunda 100 gün-derece) kelebekler çıkar.
///  • Ayrıca akşamüstü sıcaklığı 15 °C ve üzerindeyse dişiler yumurta bırakır → ilaçlama zamanı.
/// Benzetme: Böcek her gün "eşiğin üstündeki sıcaklık" kadar kumbarasına para atar;
/// kumbara dolunca harekete geçer.
///
/// Bu hesap bu ailenin BÜTÜN üyeleri için aynıdır; o yüzden burada BİR KEZ yazılır.
/// Alt sınıflar (ElmaIckurdu, SalkimGuvesi) sadece kendi sayılarını verir.
/// </summary>
public abstract class SicaklikToplamliZararli : ZararliEtmen
{
    /// <summary>
    /// PROJE VARSAYIMI: Hedefin %80'ine ulaşınca "hazırlan" uyarısı verilir.
    /// (Kitap "önceden uyar" der ama bir oran vermez; bu oran bizim tasarım tercihimizdir.)
    /// </summary>
    private const double HazirlikOrani = 0.8;

    private double _gelismeEsigi;
    private double _hedefGunDerece;
    private double _aksamSicaklikSiniri;

    protected SicaklikToplamliZararli(string ad, string bilimselAd, string kaynak,
                                      double gelismeEsigi, double hedefGunDerece, double aksamSicaklikSiniri)
        : base(ad, bilimselAd, kaynak)
    {
        GelismeEsigi = gelismeEsigi;
        HedefGunDerece = hedefGunDerece;
        AksamSicaklikSiniri = aksamSicaklikSiniri;
    }

    /// <summary>Böceğin gelişmeye başladığı sıcaklık (°C).</summary>
    public double GelismeEsigi
    {
        get { return _gelismeEsigi; }
        private set
        {
            if (value < -10 || value > 40)
            {
                throw new ArgumentException("Gelişme eşiği -10 ile 40 °C arasında olmalıdır.");
            }
            _gelismeEsigi = value;
        }
    }

    /// <summary>İlaçlamanın başlayacağı gün-derece toplamı.</summary>
    public double HedefGunDerece
    {
        get { return _hedefGunDerece; }
        private set
        {
            if (value <= 0)
            {
                throw new ArgumentException("Hedef gün-derece 0'dan büyük olmalıdır.");
            }
            _hedefGunDerece = value;
        }
    }

    /// <summary>Yumurta bırakma için gereken en düşük akşam sıcaklığı (°C).</summary>
    public double AksamSicaklikSiniri
    {
        get { return _aksamSicaklikSiniri; }
        private set
        {
            if (value < -10 || value > 40)
            {
                throw new ArgumentException("Akşam sıcaklık sınırı -10 ile 40 °C arasında olmalıdır.");
            }
            _aksamSicaklikSiniri = value;
        }
    }

    public override string YontemAdi
    {
        get { return "Sıcaklık toplamı (gün-derece)"; }
    }

    public override string OlcuBirimi
    {
        get { return "gün-derece"; }
    }

    public override string TakipTalimati
    {
        get
        {
            return $"Her gün en düşük, en yüksek ve akşamüstü sıcaklığını girin. Program 1 Ocak'tan itibaren " +
                   $"{GelismeEsigi:0.#} °C üzerindeki sıcaklıkları toplar. Eksik gün olursa toplam olduğundan " +
                   "düşük çıkar; o yüzden hiçbir günü atlamayın." + EkTalimat();
        }
    }

    /// <summary>
    /// Değerlendirme tarihinin yılı içinde, 1 Ocak'tan o güne kadar biriken gün-derece.
    /// </summary>
    public double GunDereceHesapla(DegerlendirmeVerisi veri)
    {
        double toplam = 0;
        foreach (HavaKaydi kayit in veri.HavaKayitlari)
        {
            if (kayit.Tarih.Year == veri.Tarih.Year)
            {
                toplam += kayit.EtkiliSicaklik(GelismeEsigi);
            }
        }
        return toplam;
    }

    /// <summary>
    /// ═══ OVERRIDE: Gün-derece ailesinin karar kuralı ═══
    /// </summary>
    public override MucadeleKarari KararVer(DegerlendirmeVerisi veri)
    {
        HavaKaydi sonKayit = veri.SonHavaKaydi();
        if (sonKayit == null || sonKayit.Tarih.Year != veri.Tarih.Year)
        {
            return KararOlustur(veri, KararDurumu.VeriYetersiz,
                "Bu yıl için hava kaydı yok. Gün-derece hesabı için 1 Ocak'tan itibaren günlük sıcaklık girilmelidir.",
                0, HedefGunDerece);
        }

        double gunDerece = GunDereceHesapla(veri);
        string durum = ($"1 Ocak'tan bu yana {gunDerece:0.#} gün-derece birikti. {DonemAciklamasi(gunDerece)}").TrimEnd()
                       + EksikGunUyarisi(veri);

        if (gunDerece >= HedefGunDerece)
        {
            if (sonKayit.AksamSicakligi >= AksamSicaklikSiniri)
            {
                return KararOlustur(veri, KararDurumu.Ilacla,
                    durum + $" Eşik ({HedefGunDerece:0.#}) aşıldı ve son akşam sıcaklığı {sonKayit.AksamSicakligi:0.#} °C " +
                    $"(≥ {AksamSicaklikSiniri:0.#} °C): dişiler yumurta bırakabilir, ilaçlama zamanı geldi." + IlaclamaNotu(veri),
                    gunDerece, HedefGunDerece);
            }
            return KararOlustur(veri, KararDurumu.TakipteKal,
                durum + $" Eşik aşıldı ama son akşam sıcaklığı {sonKayit.AksamSicakligi:0.#} °C " +
                $"(< {AksamSicaklikSiniri:0.#} °C): yumurta bırakma henüz beklenmez. Akşamlar ısınınca ilaçlayın." + IlaclamaNotu(veri),
                gunDerece, HedefGunDerece);
        }

        if (gunDerece >= HedefGunDerece * HazirlikOrani)
        {
            return KararOlustur(veri, KararDurumu.TakipteKal,
                durum + $" İlaçlama zamanı yaklaşıyor (eşiğin %{HazirlikOrani * 100:0}'i geçildi): ilacı ve aleti hazırlayın.",
                gunDerece, HedefGunDerece);
        }

        return KararOlustur(veri, KararDurumu.GerekYok,
            durum + $" Eşiğe ({HedefGunDerece:0.#}) henüz ulaşılmadı.",
            gunDerece, HedefGunDerece);
    }

    /// <summary>
    /// VIRTUAL: Biriken gün-dereceye göre böceğin hangi dönemde olduğunu söyler.
    /// Varsayılan boş; dönemleri kitapta verilen türler (ElmaIckurdu) override eder.
    /// </summary>
    protected virtual string DonemAciklamasi(double gunDerece)
    {
        return "";
    }

    /// <summary>VIRTUAL: Türe özgü ek takip talimatı (tuzak vb.). Varsayılan boş.</summary>
    protected virtual string EkTalimat()
    {
        return "";
    }

    /// <summary>1 Ocak'tan bugüne kayıtsız gün varsa çiftçiyi uyarır (toplam eksik çıkar).</summary>
    private static string EksikGunUyarisi(DegerlendirmeVerisi veri)
    {
        int kayitliGun = 0;
        foreach (HavaKaydi kayit in veri.HavaKayitlari)
        {
            if (kayit.Tarih.Year == veri.Tarih.Year)
            {
                kayitliGun++;
            }
        }
        int beklenenGun = veri.Tarih.DayOfYear;
        int eksikGun = beklenenGun - kayitliGun;
        if (eksikGun > 0)
        {
            return $" (Dikkat: {eksikGun} günün hava kaydı eksik; gerçek toplam daha yüksek olabilir.)";
        }
        return "";
    }
}
