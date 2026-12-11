using TarimCore.Modeller.Zararlilar;

namespace TarimCore.Modeller.Urunler;

/// <summary>
/// Domates (sebze): eşikler sebze değerine göre düşüktür.
///   Beyazsinek 2 nimf/yaprak (sebzelerde 1-2), Yaprakbiti 20 birey/yaprak (büyük yapraklı sebze),
///   Yeşilkurt %5 bulaşık bitki. Kaynak: Entomoloji (AÖF), s.119-121.
/// </summary>
public class Domates : KulturBitkisi
{
    public Domates() : base("Domates")
    {
    }

    public override string UrunGrubu
    {
        get { return "Sebze"; }
    }

    public override List<ZararliEtmen> TakipEdilecekZararlilariOlustur()
    {
        return new List<ZararliEtmen>
        {
            new Beyazsinek(2),
            new Yaprakbiti(20),
            new YesilKurt(5)
        };
    }
}
