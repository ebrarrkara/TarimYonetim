using TarimCore.Arayuzler;

namespace TarimCore.Modeller.Kayitlar;

/// <summary>
/// Yapılmış bir ilaçlama. İki önemli işi var:
/// 1) MALİYET: Bu ilaçlamanın parası (IMaliyetli yetenek belgesi).
/// 2) GIDA GÜVENLİĞİ: İlaç kutusunun etiketindeki "son ilaçlama ile hasat arası süre"
///    dolmadan hasada izin verilmez. Bu süreyi çiftçi ETİKETTEN girer.
///
/// Kalıtım + arayüz birlikte: Hem bir Kayit'tır (miras), hem de IMaliyetli yeteneğine sahiptir.
/// C#'ta bir sınıf tek bir sınıftan miras alır ama birden çok arayüz uygulayabilir.
/// </summary>
public class IlaclamaKaydi : Kayit, IMaliyetli
{
    private string _ilacAdi;
    private string _hedefZararli;
    private int _hasatAraligiGun;
    private decimal _dekarBasinaMaliyet;
    private double _uygulananAlanDekar;

    public IlaclamaKaydi(DateTime tarih, string ilacAdi, string hedefZararli, int hasatAraligiGun,
                         decimal dekarBasinaMaliyet, double uygulananAlanDekar)
        : base(tarih)
    {
        IlacAdi = ilacAdi;
        HedefZararli = hedefZararli;
        HasatAraligiGun = hasatAraligiGun;
        DekarBasinaMaliyet = dekarBasinaMaliyet;
        UygulananAlanDekar = uygulananAlanDekar;
    }

    public string IlacAdi
    {
        get { return _ilacAdi; }
        private set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("İlaç adı boş olamaz.");
            }
            _ilacAdi = value.Trim();
        }
    }

    public string HedefZararli
    {
        get { return _hedefZararli; }
        private set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("İlaçlamanın hangi zararlıya karşı yapıldığı seçilmelidir.");
            }
            _hedefZararli = value.Trim();
        }
    }

    /// <summary>Etiketteki hasat aralığı (gün). 0–365 arası.</summary>
    public int HasatAraligiGun
    {
        get { return _hasatAraligiGun; }
        private set
        {
            if (value < 0 || value > 365)
            {
                throw new ArgumentException("Hasat aralığı 0 ile 365 gün arasında olmalıdır (ilaç etiketine bakınız).");
            }
            _hasatAraligiGun = value;
        }
    }

    /// <summary>Bir dekar için ilaç + işçilik masrafı (TL). Negatif olamaz.</summary>
    public decimal DekarBasinaMaliyet
    {
        get { return _dekarBasinaMaliyet; }
        private set
        {
            if (value < 0)
            {
                throw new ArgumentException("Dekar başına maliyet negatif olamaz.");
            }
            _dekarBasinaMaliyet = value;
        }
    }

    /// <summary>İlaçlanan alan (dekar). 0'dan büyük olmalı. Parselden büyük olamaz (bunu Parsel kontrol eder).</summary>
    public double UygulananAlanDekar
    {
        get { return _uygulananAlanDekar; }
        private set
        {
            if (value <= 0)
            {
                throw new ArgumentException("İlaçlanan alan 0'dan büyük olmalıdır.");
            }
            _uygulananAlanDekar = value;
        }
    }

    /// <summary>Bu tarihten ÖNCE hasat yapılamaz.</summary>
    public DateTime HasataIzinTarihi
    {
        get { return Tarih.AddDays(HasatAraligiGun); }
    }

    /// <summary>IMaliyetli sözleşmesinin gereği: toplam masraf = dekar başına maliyet × alan.</summary>
    public decimal MaliyetHesapla()
    {
        return DekarBasinaMaliyet * (decimal)UygulananAlanDekar;
    }

    public override string KayitTuru
    {
        get { return "İlaçlama"; }
    }

    public override string Ozet()
    {
        return $"{IlacAdi} → {HedefZararli}, {UygulananAlanDekar:0.##} da, {MaliyetHesapla():N2} TL, " +
               $"hasat {HasataIzinTarihi:dd.MM.yyyy} tarihinden itibaren serbest";
    }
}
