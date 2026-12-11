using TarimCore.Modeller.Kayitlar;

namespace TarimCore.Modeller.Zararlilar;

/// <summary>
/// ARA ABSTRACT SINIF (aile): Tarlada SAYIM yapılarak, EKONOMİK ZARAR EŞİĞİ (EZE) ile karar verilen zararlılar.
///
/// Bilimsel fikir (Entomoloji AÖF, Ünite 8, s.118-121):
///  • Birkaç böcek ekonomik açıdan önemli değildir; hatta doğal denge için gereklidir.
///  • EZE: "Bu yoğunluğun üstünde ilaçlamanın masrafı, kurtarılan üründen az olur" noktası.
///  • Yoğunluk EZE'yi geçerse ilaçla; geçmezse ilaçlama (para ve çevre boşa gitmesin).
///  • Eşiğe yaklaşınca sayım aralığı 3-4 güne indirilir (s.128-129).
///
/// Karar kuralı bu ailenin bütün üyelerinde aynıdır → burada BİR KEZ yazılır.
/// Ama yoğunluğun NASIL ölçüldüğü üyeden üyeye değişir → YogunlukHesapla() abstract'tır:
///   Beyazsinek → birey/yaprak, Yeşilkurt → % bulaşık bitki, Kımıl → nimf/m² ...
/// Bu, "iki katlı polimorfizm"dir: aile kararı verir, üye ölçümü yapar.
/// </summary>
public abstract class SayimEsikliZararli : ZararliEtmen
{
    /// <summary>
    /// PROJE VARSAYIMI: Yoğunluk EZE'nin %70'ine ulaşınca "sayımları sıklaştır" uyarısı.
    /// (Kitap "eşiğe yaklaşıldığında" der, oran vermez; bu oran bizim tercihimizdir.)
    /// </summary>
    private const double YaklasmaOrani = 0.7;

    /// <summary>Kitap: sebzelerde örnekleme haftada bir yapılmalı (s.128). Daha eski sayım "güncel değil" sayılır.</summary>
    private const int SayimGecerlilikGunu = 7;

    private double _ezeDegeri;

    protected SayimEsikliZararli(string ad, string bilimselAd, string kaynak, double ezeDegeri)
        : base(ad, bilimselAd, kaynak)
    {
        EzeDegeri = ezeDegeri;
    }

    /// <summary>Ekonomik zarar eşiği. Ürüne göre değişir (ör. Beyazsinek: domateste 2, pamukta 10).</summary>
    public double EzeDegeri
    {
        get { return _ezeDegeri; }
        private set
        {
            if (value <= 0)
            {
                throw new ArgumentException("Ekonomik zarar eşiği 0'dan büyük olmalıdır.");
            }
            _ezeDegeri = value;
        }
    }

    public override string YontemAdi
    {
        get { return "Sayım – ekonomik zarar eşiği"; }
    }

    public override bool SayimIleTakipEdilir
    {
        get { return true; }
    }

    /// <summary>
    /// ABSTRACT: Sayım kaydından yoğunluğu hesapla. Her üye kendi birimiyle hesaplar.
    /// </summary>
    public abstract double YogunlukHesapla(SayimKaydi sayim);

    /// <summary>Sayım bu zararlıya mı ait? Değilse kabul etme.</summary>
    public override void SayimiDogrula(SayimKaydi sayim)
    {
        if (sayim == null)
        {
            throw new ArgumentNullException(nameof(sayim), "Sayım kaydı boş olamaz.");
        }
        if (!string.Equals(sayim.ZararliAdi, Ad, StringComparison.CurrentCultureIgnoreCase))
        {
            throw new ArgumentException($"Bu sayım '{sayim.ZararliAdi}' için yapılmış; {Ad} için kullanılamaz.");
        }
    }

    /// <summary>
    /// ═══ OVERRIDE: Sayım ailesinin karar kuralı ═══
    /// Sıra önemlidir: önce verinin güvenilir olup olmadığına bakılır, sonra eşikle karşılaştırılır.
    /// </summary>
    public override MucadeleKarari KararVer(DegerlendirmeVerisi veri)
    {
        SayimKaydi sayim = veri.SonSayim;

        // 1) Hiç sayım yoksa karar verilemez.
        if (sayim == null)
        {
            return KararOlustur(veri, KararDurumu.VeriYetersiz,
                "Henüz sayım yapılmadı. Nasıl sayılır: " + TakipTalimati, 0, EzeDegeri);
        }

        double yogunluk = YogunlukHesapla(sayim);

        // 2) Son sayım, son ilaçlamadan ÖNCE yapıldıysa artık geçersizdir (ilaç durumu değiştirdi).
        if (veri.SonIlaclama != null && veri.SonIlaclama.Tarih >= sayim.Tarih)
        {
            return KararOlustur(veri, KararDurumu.VeriYetersiz,
                $"Son sayım ({sayim.Tarih:dd.MM.yyyy}) son ilaçlamadan ({veri.SonIlaclama.Tarih:dd.MM.yyyy}) önce yapılmış. " +
                "İlacın etkisini görmek için yeni sayım yapın.", yogunluk, EzeDegeri);
        }

        // 3) Sayım çok eskiyse güncel değildir.
        int gecenGun = (veri.Tarih - sayim.Tarih).Days;
        if (gecenGun > SayimGecerlilikGunu)
        {
            return KararOlustur(veri, KararDurumu.VeriYetersiz,
                $"Son sayım {gecenGun} gün önce yapılmış ({yogunluk:0.##} {OlcuBirimi}). " +
                $"Sayım en az haftada bir yenilenmelidir.", yogunluk, EzeDegeri);
        }

        string olcum = $"Son sayım ({sayim.Tarih:dd.MM.yyyy}): {yogunluk:0.##} {OlcuBirimi}. Eşik: {EzeDegeri:0.##} {OlcuBirimi}.";

        // 4) Eşikle karşılaştır.
        if (yogunluk >= EzeDegeri)
        {
            return KararOlustur(veri, KararDurumu.Ilacla,
                olcum + " Ekonomik zarar eşiği aşıldı, mücadele gerekli. Doğal düşmanları korumak için " +
                "mümkünse seçici (dar etkili) bir ilaç tercih edin." + IlaclamaNotu(veri),
                yogunluk, EzeDegeri);
        }
        if (yogunluk >= EzeDegeri * YaklasmaOrani)
        {
            return KararOlustur(veri, KararDurumu.TakipteKal,
                olcum + " Eşiğe yaklaşıldı: sayımları 3-4 günde bire sıklaştırın.",
                yogunluk, EzeDegeri);
        }
        return KararOlustur(veri, KararDurumu.GerekYok,
            olcum + " Eşiğin altında; ilaçlama gerekmez (gereksiz ilaç doğal dengeyi bozar). Haftalık sayıma devam edin.",
            yogunluk, EzeDegeri);
    }

    /// <summary>
    /// Yüzde ile ölçülen zararlılar için ortak kontrol: bulaşık örnek, incelenen örnekten fazla olamaz.
    /// (50 bitkiye bakıp 60 bulaşık bitki bulunamaz.)
    /// </summary>
    protected void OranKontroluYap(SayimKaydi sayim, string ornekAdi)
    {
        if (sayim.BulunanSayi > sayim.IncelenenOrnekSayisi)
        {
            throw new ArgumentException(
                $"Bulaşık {ornekAdi} sayısı ({sayim.BulunanSayi}), incelenen {ornekAdi} sayısından ({sayim.IncelenenOrnekSayisi}) fazla olamaz.");
        }
    }
}
