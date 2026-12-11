using TarimCore.Modeller.Zararlilar;

namespace TarimCore.Modeller.Urunler;

/// <summary>Bağ (üzüm): ana zararlı Salkım güvesi (gün-derece).</summary>
public class Bag : KulturBitkisi
{
    public Bag() : base("Bağ (Üzüm)")
    {
    }

    public override string UrunGrubu
    {
        get { return "Meyve (bağ)"; }
    }

    public override List<ZararliEtmen> TakipEdilecekZararlilariOlustur()
    {
        return new List<ZararliEtmen>
        {
            new SalkimGuvesi()
        };
    }
}
