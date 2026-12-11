using TarimCore.Modeller.Kayitlar;

namespace TarimCore.Modeller;

/// <summary>
/// Bir zararlıya "karar ver" derken eline verdiğimiz bilgi paketi.
/// İçinde: değerlendirme tarihi, o tarihe kadarki hava kayıtları,
/// o zararlı için yapılmış son sayım ve son ilaçlama.
///
/// Neden paket? Her zararlı farklı bilgiye bakar (biri sıcaklığa, biri sayıma).
/// Hepsine AYNI paketi veririz; her biri işine yarayanı kullanır.
/// Böylece KararVer metodunun imzası bütün zararlılarda aynı kalır → polimorfizm mümkün olur.
/// </summary>
public class DegerlendirmeVerisi
{
    private DateTime _tarih;
    private List<HavaKaydi> _havaKayitlari;
    private SayimKaydi _sonSayim;
    private IlaclamaKaydi _sonIlaclama;

    /// <param name="sonSayim">Yoksa null olabilir.</param>
    /// <param name="sonIlaclama">Yoksa null olabilir.</param>
    public DegerlendirmeVerisi(DateTime tarih, IEnumerable<HavaKaydi> havaKayitlari,
                               SayimKaydi sonSayim, IlaclamaKaydi sonIlaclama)
    {
        _tarih = tarih.Date;
        _sonSayim = sonSayim;
        _sonIlaclama = sonIlaclama;

        // Sadece değerlendirme tarihine kadarki kayıtları al ve tarihe göre sırala.
        _havaKayitlari = new List<HavaKaydi>();
        if (havaKayitlari != null)
        {
            foreach (HavaKaydi kayit in havaKayitlari)
            {
                if (kayit.Tarih <= _tarih)
                {
                    _havaKayitlari.Add(kayit);
                }
            }
        }
        _havaKayitlari.Sort((a, b) => a.Tarih.CompareTo(b.Tarih));
    }

    public DateTime Tarih { get { return _tarih; } }

    /// <summary>Salt-okunur liste: zararlı okuyabilir ama listeyi değiştiremez.</summary>
    public IReadOnlyList<HavaKaydi> HavaKayitlari { get { return _havaKayitlari.AsReadOnly(); } }

    public SayimKaydi SonSayim { get { return _sonSayim; } }

    public IlaclamaKaydi SonIlaclama { get { return _sonIlaclama; } }

    /// <summary>En güncel hava kaydı; hiç kayıt yoksa null.</summary>
    public HavaKaydi SonHavaKaydi()
    {
        if (_havaKayitlari.Count == 0)
        {
            return null;
        }
        return _havaKayitlari[_havaKayitlari.Count - 1];
    }
}
