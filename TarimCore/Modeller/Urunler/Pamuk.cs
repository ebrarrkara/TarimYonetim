using TarimCore.Modeller.Zararlilar;

namespace TarimCore.Modeller.Urunler;

/// <summary>
/// Pamuk (tarla bitkisi): ürün değeri sebzeden düşük olduğu için eşikler yüksektir.
///   Beyazsinek 10 nimf/yaprak, Yaprakbiti 25 birey/yaprak. Kaynak: Entomoloji (AÖF), s.119-120.
/// AYNI Beyazsinek sınıfı, Domates'te 2, burada 10 eşikle üretilir: sınıf aynı, nesne farklı.
/// </summary>
public class Pamuk : KulturBitkisi
{
    public Pamuk() : base("Pamuk")
    {
    }

    public override string UrunGrubu
    {
        get { return "Tarla bitkisi (lif)"; }
    }

    public override List<ZararliEtmen> TakipEdilecekZararlilariOlustur()
    {
        return new List<ZararliEtmen>
        {
            new Beyazsinek(10),
            new Yaprakbiti(25)
        };
    }
}
