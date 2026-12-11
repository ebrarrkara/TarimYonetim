using TarimCore.Modeller.Zararlilar;

namespace TarimCore.Modeller.Urunler;

/// <summary>
/// Zeytin: sofralık mı yağlık mı olduğu, zeytin sineğinin eşiğini değiştirir
/// (Entomoloji AÖF, s.119: sofralıkta %2-3, yağlıkta %10 vuruk meyve).
/// Fabrikada iki ayrı seçenek vardır: "Zeytin (Sofralık)" ve "Zeytin (Yağlık)".
/// </summary>
public class Zeytin : KulturBitkisi
{
    private const double SofralikEsikYuzde = 2;   // kitaptaki %2-3 aralığının alt sınırı
    private const double YaglikEsikYuzde = 10;

    private bool _sofralik;

    public Zeytin(bool sofralik)
        : base(sofralik ? "Zeytin (Sofralık)" : "Zeytin (Yağlık)")
    {
        _sofralik = sofralik;
    }

    public bool Sofralik
    {
        get { return _sofralik; }
    }

    public override string UrunGrubu
    {
        get { return "Meyve"; }
    }

    public override List<ZararliEtmen> TakipEdilecekZararlilariOlustur()
    {
        double esik = _sofralik ? SofralikEsikYuzde : YaglikEsikYuzde;
        return new List<ZararliEtmen>
        {
            new ZeytinSinegi(esik)
        };
    }
}
