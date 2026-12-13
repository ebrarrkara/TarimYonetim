using TarimCore.Modeller.Kayitlar;

namespace TarimCore.Modeller.Zararlilar;

/// <summary>
/// ═══ Bütün zararlı ve hastalıkların temel sınıfı ═══
/// ABSTRACT TEMEL SINIF: "Ürüne zarar veren etmen" (böcek ya da hastalık).
///
/// "Zararlı" bir kavramdır; tarlada "genel bir zararlı" görmezsiniz, hep belirli bir tür görürsünüz
/// (Elma içkurdu, Beyazsinek...). Bu yüzden abstract'tır: new ZararliEtmen(...) yazılamaz.
///
/// Bütün zararlılara ortak SÖZ: "Bana veriyi ver, sana karar vereyim" → KararVer().
/// Ama HER BİRİ bu kararı KENDİ BİLİMSEL KURALIYLA verir (POLİMORFİZM):
///   • Elma içkurdu  → 1 Ocak'tan beri biriken sıcaklığa bakar (gün-derece)
///   • Beyazsinek    → yaprak başına sayıya bakar (ekonomik zarar eşiği)
///   • Elma karaleke → yaprağın kaç saat ıslak kaldığına bakar
/// Çağıran kod hangisi olduğunu bilmez ve sormaz: zararli.KararVer(veri).
/// </summary>
public abstract class ZararliEtmen
{
    private string _ad;
    private string _bilimselAd;
    private string _kaynak;

    protected ZararliEtmen(string ad, string bilimselAd, string kaynak)
    {
        Ad = ad;
        BilimselAd = bilimselAd;
        Kaynak = kaynak;
    }

    /// <summary>Türkçe adı. Parseldeki zararlı listesinde anahtar olarak kullanılır.</summary>
    public string Ad
    {
        get { return _ad; }
        private set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Zararlı adı boş olamaz.");
            }
            _ad = value.Trim();
        }
    }

    public string BilimselAd
    {
        get { return _bilimselAd; }
        private set { _bilimselAd = value ?? ""; }
    }

    /// <summary>Kurallarının alındığı kaynak (kitap, ünite, sayfa). Raporda gösterilir.</summary>
    public string Kaynak
    {
        get { return _kaynak; }
        private set { _kaynak = value ?? ""; }
    }

    // ─────────────── Alt sınıfların doldurması ZORUNLU olanlar (abstract) ───────────────

    /// <summary>Karar yöntemi ailesinin adı ("Sıcaklık toplamı (gün-derece)" gibi).</summary>
    public abstract string YontemAdi { get; }

    /// <summary>Ölçülen değerin birimi ("gün-derece", "nimf/yaprak", "% bulaşık bitki"...).</summary>
    public abstract string OlcuBirimi { get; }

    /// <summary>Çiftçiye "bu zararlıyı nasıl takip edeceksin" talimatı. Arayüz bunu olduğu gibi gösterir.</summary>
    public abstract string TakipTalimati { get; }

    /// <summary>
    /// ═══ POLİMORFİK KARAR METODU ═══
    /// Her alt sınıf kendi kuralıyla override eder (ezer/yeniden yazar).
    /// </summary>
    public abstract MucadeleKarari KararVer(DegerlendirmeVerisi veri);

    // ─────────────── Alt sınıfların İSTERSE değiştirebileceği varsayılanlar (virtual) ───────────────

    /// <summary>Bu zararlı tarlada sayım yapılarak mı takip edilir? Varsayılan: hayır.</summary>
    public virtual bool SayimIleTakipEdilir
    {
        get { return false; }
    }

    /// <summary>Sayım ekranında "incelenen" kutusunun etiketi. Sayımla izlenmeyenlerde anlamsızdır.</summary>
    public virtual string IncelenenEtiketi
    {
        get { return "-"; }
    }

    /// <summary>Sayım ekranında "bulunan" kutusunun etiketi.</summary>
    public virtual string BulunanEtiketi
    {
        get { return "-"; }
    }

    /// <summary>
    /// Bir sayım kaydı bu zararlı için kabul edilebilir mi? Varsayılan: hayır, çünkü
    /// bu zararlı sayımla izlenmiyor. Sayımla izlenenler bunu override edip kendi kontrolünü yapar.
    /// </summary>
    public virtual void SayimiDogrula(SayimKaydi sayim)
    {
        throw new InvalidOperationException(
            $"{Ad} sayım ile takip edilmez. Takip yöntemi: {YontemAdi}.");
    }

    // ─────────────── Alt sınıflar için yardımcılar (protected = sadece aileden erişilir) ───────────────

    /// <summary>Kararı oluştururken her seferinde ad, birim, kaynak yazmamak için kısayol.</summary>
    protected MucadeleKarari KararOlustur(DegerlendirmeVerisi veri, KararDurumu durum, string gerekce,
                                         double olculenDeger, double esikDegeri)
    {
        return new MucadeleKarari(Ad, YontemAdi, durum, gerekce, olculenDeger, esikDegeri,
                                  OlcuBirimi, Kaynak, veri.Tarih);
    }

    /// <summary>Bu zararlıya karşı yakın zamanda ilaçlama yapıldıysa gerekçeye eklenecek not.</summary>
    protected string IlaclamaNotu(DegerlendirmeVerisi veri)
    {
        IlaclamaKaydi son = veri.SonIlaclama;
        if (son == null)
        {
            return "";
        }
        int gecenGun = (veri.Tarih - son.Tarih).Days;
        return $" Not: Bu zararlıya son ilaçlama {son.Tarih:dd.MM.yyyy} tarihinde ({gecenGun} gün önce, {son.IlacAdi}) yapıldı; " +
               "ilacın etki süresi dolmadıysa tekrar ilaçlamayın (etikete bakınız).";
    }

    public override string ToString()
    {
        return Ad;
    }
}
