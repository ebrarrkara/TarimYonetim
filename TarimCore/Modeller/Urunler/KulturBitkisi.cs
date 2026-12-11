using TarimCore.Modeller.Zararlilar;

namespace TarimCore.Modeller.Urunler;

/// <summary>
/// ABSTRACT TEMEL SINIF: "Kültür bitkisi" (yetiştirilen ürün).
/// Her ürün, kendisinde takip edilmesi gereken zararlıların listesini KENDİSİ üretir.
/// Böylece "ürün Elma ise şu zararlılar, Domates ise şunlar" diye if-else yazılmaz:
/// urun.TakipEdilecekZararlilariOlustur() çağrılır, her ürün kendi listesini verir (POLİMORFİZM).
///
/// Ekonomik zarar eşiği ürüne göre değiştiği için (Beyazsinek: domateste 2, pamukta 10)
/// eşik değerleri de burada, ürünün içinde verilir.
/// </summary>
public abstract class KulturBitkisi
{
    private string _ad;

    protected KulturBitkisi(string ad)
    {
        Ad = ad;
    }

    /// <summary>Ürün adı. UrunFabrikasi'ndaki adla birebir aynıdır (dosyaya kaydederken bu kullanılır).</summary>
    public string Ad
    {
        get { return _ad; }
        private set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Ürün adı boş olamaz.");
            }
            _ad = value.Trim();
        }
    }

    /// <summary>"Meyve", "Sebze", "Tarla bitkisi"...</summary>
    public abstract string UrunGrubu { get; }

    /// <summary>
    /// ABSTRACT: Bu üründe izlenecek zararlıları, bu ürüne uygun eşiklerle YENİ nesneler olarak üretir.
    /// (Her parsel kendi zararlı nesnelerine sahip olsun diye her çağrıda yeni liste döner.)
    /// </summary>
    public abstract List<ZararliEtmen> TakipEdilecekZararlilariOlustur();

    public override string ToString()
    {
        return Ad;
    }
}
