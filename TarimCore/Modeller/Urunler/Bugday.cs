using TarimCore.Modeller.Zararlilar;

namespace TarimCore.Modeller.Urunler;

/// <summary>Buğday (tahıl): Kımıl, EZE 10 nimf/m². Kaynak: Entomoloji (AÖF), s.119.</summary>
public class Bugday : KulturBitkisi
{
    public Bugday() : base("Buğday")
    {
    }

    public override string UrunGrubu
    {
        get { return "Tarla bitkisi (tahıl)"; }
    }

    public override List<ZararliEtmen> TakipEdilecekZararlilariOlustur()
    {
        return new List<ZararliEtmen>
        {
            new Kimil(10)
        };
    }
}
