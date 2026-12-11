namespace TarimCore.Modeller.Kayitlar;

/// <summary>
/// Bir günün hava bilgisi. Gün-derece hesabı (böcek gelişimi) ve
/// hastalık riski (yaprak ıslaklığı) bu kayıtlardan hesaplanır.
/// Hava kayıtları işletme düzeyinde tutulur; bütün parseller ortak kullanır.
/// </summary>
public class HavaKaydi : Kayit
{
    // Türkiye koşullarında makul kabul ettiğimiz sınırlar (yazım hatalarını yakalamak için).
    private const double EnDusukMakulSicaklik = -40;
    private const double EnYuksekMakulSicaklik = 55;

    private double _enDusukSicaklik;
    private double _enYuksekSicaklik;
    private double _aksamSicakligi;
    private double _islaklikSuresiSaat;

    public HavaKaydi(DateTime tarih, double enDusukSicaklik, double enYuksekSicaklik,
                     double aksamSicakligi, double islaklikSuresiSaat)
        : base(tarih)
    {
        EnDusukSicaklik = enDusukSicaklik;
        EnYuksekSicaklik = enYuksekSicaklik;
        AksamSicakligi = aksamSicakligi;
        IslaklikSuresiSaat = islaklikSuresiSaat;

        // Birbirine bağlı kontroller: tek tek property'de yapılamaz, hepsi gelince yapılır.
        if (enDusukSicaklik > enYuksekSicaklik)
        {
            throw new ArgumentException("En düşük sıcaklık, en yüksek sıcaklıktan büyük olamaz.");
        }
        if (aksamSicakligi < enDusukSicaklik || aksamSicakligi > enYuksekSicaklik)
        {
            throw new ArgumentException("Akşam sıcaklığı, günün en düşük ve en yüksek sıcaklığı arasında olmalıdır.");
        }
    }

    public double EnDusukSicaklik
    {
        get { return _enDusukSicaklik; }
        private set
        {
            SicaklikKontrolEt(value, "En düşük sıcaklık");
            _enDusukSicaklik = value;
        }
    }

    public double EnYuksekSicaklik
    {
        get { return _enYuksekSicaklik; }
        private set
        {
            SicaklikKontrolEt(value, "En yüksek sıcaklık");
            _enYuksekSicaklik = value;
        }
    }

    /// <summary>Akşamüstü sıcaklığı. Elma içkurdu ve salkım güvesi 15 °C altında yumurta bırakmaz.</summary>
    public double AksamSicakligi
    {
        get { return _aksamSicakligi; }
        private set
        {
            SicaklikKontrolEt(value, "Akşam sıcaklığı");
            _aksamSicakligi = value;
        }
    }

    /// <summary>Yaprakların gün içinde ıslak kaldığı süre (yağmur, çiy). 0 ile 24 saat arası.</summary>
    public double IslaklikSuresiSaat
    {
        get { return _islaklikSuresiSaat; }
        private set
        {
            if (value < 0 || value > 24)
            {
                throw new ArgumentException("Yaprak ıslaklık süresi 0 ile 24 saat arasında olmalıdır.");
            }
            _islaklikSuresiSaat = value;
        }
    }

    /// <summary>
    /// Günlük ortalama sıcaklık = (en düşük + en yüksek) / 2.
    /// Kaynak: Entomoloji (AÖF) s.123 — tahmin-uyarıda bu yöntem kullanılır.
    /// Hesaplanan bir değer olduğu için ayrı bir alanda saklanmaz.
    /// </summary>
    public double OrtalamaSicaklik
    {
        get { return (EnDusukSicaklik + EnYuksekSicaklik) / 2; }
    }

    /// <summary>
    /// Bu günün bir böcek için "etkili sıcaklığı": ortalama sıcaklığın gelişme eşiğini aştığı kısım.
    /// Eşiğin altındaki günler 0 sayılır (böcek uyuşuktur, gelişmez).
    /// Örnek: ortalama 16 °C, eşik 12,5 °C ise bu gün 3,5 gün-derece eklenir.
    /// </summary>
    public double EtkiliSicaklik(double gelismeEsigi)
    {
        double fark = OrtalamaSicaklik - gelismeEsigi;
        if (fark > 0)
        {
            return fark;
        }
        return 0;
    }

    public override string KayitTuru
    {
        get { return "Hava"; }
    }

    public override string Ozet()
    {
        return $"En düşük {EnDusukSicaklik:0.#} °C, en yüksek {EnYuksekSicaklik:0.#} °C, " +
               $"akşam {AksamSicakligi:0.#} °C, yaprak ıslaklığı {IslaklikSuresiSaat:0.#} saat";
    }

    private static void SicaklikKontrolEt(double deger, string alanAdi)
    {
        if (deger < EnDusukMakulSicaklik || deger > EnYuksekMakulSicaklik)
        {
            throw new ArgumentException(
                $"{alanAdi} {EnDusukMakulSicaklik} ile {EnYuksekMakulSicaklik} °C arasında olmalıdır.");
        }
    }
}
