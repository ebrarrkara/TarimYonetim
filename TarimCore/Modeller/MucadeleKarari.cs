using System.Text;
using TarimCore.Arayuzler;

namespace TarimCore.Modeller;

/// <summary>
/// Bir zararlının değerlendirilmesi sonucunda çıkan karar (doktorun reçetesi gibi).
/// Sadece "ilaçla/ilaçlama" demez; NEDEN öyle dediğini (gerekçe), neyi ölçtüğünü
/// ve hangi eşikle karşılaştırdığını da taşır. Böylece çiftçi kararı sorgulayabilir.
/// Nesne oluşturulduktan sonra değiştirilemez (bütün set'ler private).
/// </summary>
public class MucadeleKarari : IRaporlanabilir
{
    // Durumların ekranda görünen adları. Dictionary = rehber: anahtar → değer.
    private static readonly Dictionary<KararDurumu, string> DurumAdlari = new Dictionary<KararDurumu, string>
    {
        { KararDurumu.VeriYetersiz, "VERİ YETERSİZ" },
        { KararDurumu.GerekYok, "GEREK YOK" },
        { KararDurumu.TakipteKal, "TAKİPTE KAL" },
        { KararDurumu.Ilacla, "İLAÇLA" }
    };

    private string _zararliAdi;
    private string _yontemAdi;
    private KararDurumu _durum;
    private string _gerekce;
    private double _olculenDeger;
    private double _esikDegeri;
    private string _olcuBirimi;
    private string _kaynak;
    private DateTime _tarih;

    public MucadeleKarari(string zararliAdi, string yontemAdi, KararDurumu durum, string gerekce,
                          double olculenDeger, double esikDegeri, string olcuBirimi, string kaynak, DateTime tarih)
    {
        if (string.IsNullOrWhiteSpace(zararliAdi))
        {
            throw new ArgumentException("Kararın ait olduğu zararlı belirtilmelidir.");
        }
        if (string.IsNullOrWhiteSpace(gerekce))
        {
            throw new ArgumentException("Her kararın bir gerekçesi olmalıdır.");
        }
        _zararliAdi = zararliAdi;
        _yontemAdi = yontemAdi ?? "";
        _durum = durum;
        _gerekce = gerekce;
        _olculenDeger = olculenDeger;
        _esikDegeri = esikDegeri;
        _olcuBirimi = olcuBirimi ?? "";
        _kaynak = kaynak ?? "";
        _tarih = tarih.Date;
    }

    public string ZararliAdi { get { return _zararliAdi; } }
    public string YontemAdi { get { return _yontemAdi; } }
    public KararDurumu Durum { get { return _durum; } }
    public string Gerekce { get { return _gerekce; } }
    public double OlculenDeger { get { return _olculenDeger; } }
    public double EsikDegeri { get { return _esikDegeri; } }
    public string OlcuBirimi { get { return _olcuBirimi; } }
    public string Kaynak { get { return _kaynak; } }
    public DateTime Tarih { get { return _tarih; } }

    /// <summary>Ekranda gösterilecek durum yazısı ("İLAÇLA" gibi).</summary>
    public string DurumMetni
    {
        get { return DurumAdlari[_durum]; }
    }

    /// <summary>0 (en az acil) – 3 (en acil). Arayüz renk dizisinden renk seçmek için kullanır.</summary>
    public int OnemDerecesi
    {
        get { return (int)_durum; }
    }

    public string RaporOlustur()
    {
        StringBuilder sb = new StringBuilder();
        sb.AppendLine($"{ZararliAdi} [{YontemAdi}] → {DurumMetni}");
        sb.AppendLine($"  Ölçülen: {OlculenDeger:0.##} {OlcuBirimi} | Eşik: {EsikDegeri:0.##} {OlcuBirimi}");
        sb.AppendLine($"  Gerekçe: {Gerekce}");
        sb.Append($"  Kaynak: {Kaynak}");
        return sb.ToString();
    }

    public override string ToString()
    {
        return $"{ZararliAdi}: {DurumMetni}";
    }
}
