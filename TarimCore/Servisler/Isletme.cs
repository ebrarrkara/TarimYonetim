using System.Text;
using TarimCore.Arayuzler;
using TarimCore.Modeller;
using TarimCore.Modeller.Kayitlar;
using TarimCore.Veri;

namespace TarimCore.Servisler;

/// <summary>
/// ═══ YÖNETİCİ SINIF: Formun konuştuğu TEK KAPI ═══
/// Restoran benzetmesi: Form = garson, Isletme = mutfak şefi.
/// Garson siparişi (düz bilgileri: metin, sayı, tarih) şefe verir; şef doğru nesneleri oluşturur,
/// kuralları uygular, sonucu döndürür. Hatalı bilgi gelirse anlaşılır bir mesajla hata (exception) fırlatır;
/// form bu mesajı MessageBox ile göstermekle yetinir.
///
/// Koleksiyonlar:
///   Dictionary&lt;string, Parsel&gt; → parsele ADIYLA ulaşmak için
///   List&lt;HavaKaydi&gt;            → işletmenin günlük hava defteri (bütün parseller ortak kullanır)
/// </summary>
public class Isletme : IRaporlanabilir, IUyariUretebilir
{
    private string _ad;
    private Dictionary<string, Parsel> _parseller;
    private List<HavaKaydi> _havaKayitlari;

    public Isletme(string ad)
    {
        Ad = ad;
        _parseller = new Dictionary<string, Parsel>(StringComparer.CurrentCultureIgnoreCase);
        _havaKayitlari = new List<HavaKaydi>();
    }

    public string Ad
    {
        get { return _ad; }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("İşletme adı boş olamaz.");
            }
            _ad = value.Trim();
        }
    }

    // ═══════════════════════ Parseller ═══════════════════════

    public void ParselEkle(string ad, string urunAdi, double alanDekar)
    {
        // Önce nesneyi oluştur: ad, ürün ve alan kontrolleri Parsel'in içinde yapılır.
        Parsel parsel = new Parsel(ad, UrunFabrikasi.Olustur(urunAdi), alanDekar);
        if (_parseller.ContainsKey(parsel.Ad))
        {
            throw new ArgumentException($"'{parsel.Ad}' adında bir parsel zaten var.");
        }
        _parseller.Add(parsel.Ad, parsel);
    }

    public void ParselSil(string ad)
    {
        if (string.IsNullOrWhiteSpace(ad) || !_parseller.Remove(ad.Trim()))
        {
            throw new KeyNotFoundException($"'{ad}' adında bir parsel bulunamadı.");
        }
    }

    public Parsel ParselGetir(string ad)
    {
        Parsel parsel;
        if (string.IsNullOrWhiteSpace(ad) || !_parseller.TryGetValue(ad.Trim(), out parsel))
        {
            throw new KeyNotFoundException($"'{ad}' adında bir parsel bulunamadı.");
        }
        return parsel;
    }

    public List<Parsel> Parseller()
    {
        return new List<Parsel>(_parseller.Values);
    }

    public List<string> ParselAdlari()
    {
        return new List<string>(_parseller.Keys);
    }

    public int ParselSayisi
    {
        get { return _parseller.Count; }
    }

    // ═══════════════════════ Hava kayıtları ═══════════════════════

    public void HavaKaydiEkle(DateTime tarih, double enDusukSicaklik, double enYuksekSicaklik,
                              double aksamSicakligi, double islaklikSuresiSaat)
    {
        HavaKaydi yeni = new HavaKaydi(tarih, enDusukSicaklik, enYuksekSicaklik, aksamSicakligi, islaklikSuresiSaat);
        foreach (HavaKaydi kayit in _havaKayitlari)
        {
            if (kayit.Tarih == yeni.Tarih)
            {
                throw new ArgumentException($"{yeni.Tarih:dd.MM.yyyy} için zaten hava kaydı var. Önce eskisini silin.");
            }
        }
        _havaKayitlari.Add(yeni);
        _havaKayitlari.Sort((a, b) => a.Tarih.CompareTo(b.Tarih));
    }

    public bool HavaKaydiSil(DateTime tarih)
    {
        int silinen = _havaKayitlari.RemoveAll(k => k.Tarih == tarih.Date);
        return silinen > 0;
    }

    public List<HavaKaydi> HavaKayitlari()
    {
        return new List<HavaKaydi>(_havaKayitlari);
    }

    // ═══════════════════════ Sayım ve ilaçlama ═══════════════════════

    public void SayimEkle(string parselAdi, string zararliAdi, DateTime tarih, int incelenenOrnekSayisi, int bulunanSayi)
    {
        ParselGetir(parselAdi).SayimEkle(new SayimKaydi(tarih, zararliAdi, incelenenOrnekSayisi, bulunanSayi));
    }

    public void IlaclamaEkle(string parselAdi, DateTime tarih, string ilacAdi, string hedefZararli,
                             int hasatAraligiGun, decimal dekarBasinaMaliyet, double uygulananAlanDekar)
    {
        ParselGetir(parselAdi).IlaclamaEkle(
            new IlaclamaKaydi(tarih, ilacAdi, hedefZararli, hasatAraligiGun, dekarBasinaMaliyet, uygulananAlanDekar));
    }

    // ═══════════════════════ Değerlendirme ═══════════════════════

    public List<MucadeleKarari> Degerlendir(string parselAdi, DateTime tarih)
    {
        return ParselGetir(parselAdi).Degerlendir(_havaKayitlari, tarih);
    }

    public decimal ToplamMaliyet()
    {
        decimal toplam = 0;
        foreach (Parsel parsel in _parseller.Values)
        {
            toplam += parsel.ToplamMaliyet();
        }
        return toplam;
    }

    // ═══════════════════════ Arayüz sözleşmeleri ═══════════════════════

    /// <summary>
    /// Bütün işletme için uyarılar: her parselin kendi uyarıları (hasat kilidi)
    /// + "İLAÇLA" kararı çıkan zararlılar.
    /// </summary>
    public List<string> UyariUret(DateTime tarih)
    {
        List<string> uyarilar = new List<string>();
        foreach (Parsel parsel in _parseller.Values)
        {
            uyarilar.AddRange(parsel.UyariUret(tarih));
            foreach (MucadeleKarari karar in parsel.Degerlendir(_havaKayitlari, tarih))
            {
                if (karar.Durum == KararDurumu.Ilacla)
                {
                    uyarilar.Add($"[{parsel.Ad}] {karar.ZararliAdi}: MÜCADELE ZAMANI ({karar.OlculenDeger:0.##} {karar.OlcuBirimi} ≥ eşik {karar.EsikDegeri:0.##})");
                }
            }
        }
        return uyarilar;
    }

    /// <summary>
    /// Sezon raporu. Parseller "IRaporlanabilir" olarak ele alınır: rapor kodu Parsel'i tanımak zorunda değil.
    /// </summary>
    public string RaporOlustur()
    {
        StringBuilder sb = new StringBuilder();
        sb.AppendLine($"══ {Ad} — SEZON RAPORU ══");
        sb.AppendLine($"Parsel sayısı: {ParselSayisi} | Hava kaydı: {_havaKayitlari.Count} gün | Toplam ilaçlama maliyeti: {ToplamMaliyet():N2} TL");
        sb.AppendLine();
        foreach (IRaporlanabilir raporlanabilir in _parseller.Values)
        {
            sb.AppendLine(raporlanabilir.RaporOlustur());
            sb.AppendLine();
        }
        return sb.ToString().TrimEnd();
    }

    /// <summary>Belirli bir parselin belirli tarihteki karar raporu (bütün kararlar alt alta).</summary>
    public string KararRaporuOlustur(string parselAdi, DateTime tarih)
    {
        StringBuilder sb = new StringBuilder();
        sb.AppendLine($"{ParselGetir(parselAdi)} — {tarih:dd.MM.yyyy} değerlendirmesi");
        foreach (IRaporlanabilir karar in Degerlendir(parselAdi, tarih))
        {
            sb.AppendLine(karar.RaporOlustur());
        }
        return sb.ToString().TrimEnd();
    }

    // ═══════════════════════ Dosya ═══════════════════════

    public void Kaydet(string dosyaYolu)
    {
        JsonDepo.Kaydet(this, dosyaYolu);
    }

    public static Isletme Yukle(string dosyaYolu)
    {
        return JsonDepo.Yukle(dosyaYolu);
    }
}
