using TarimCore.Modeller.Zararlilar;

namespace TarimCore.Modeller.Urunler;

/// <summary>Elma: ana zararlı Elma içkurdu (gün-derece) + Elma kara lekesi (ıslaklık).</summary>
public class Elma : KulturBitkisi
{
    public Elma() : base("Elma")
    {
    }

    public override string UrunGrubu
    {
        get { return "Meyve"; }
    }

    public override List<ZararliEtmen> TakipEdilecekZararlilariOlustur()
    {
        return new List<ZararliEtmen>
        {
            new ElmaIckurdu(),
            new ElmaKaraLeke()
        };
    }
}
