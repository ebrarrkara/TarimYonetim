using TarimCore.Modeller.Kayitlar;

namespace TarimCore.Modeller.Zararlilar;

/// <summary>
/// Zeytin sineği (Bactrocera oleae) — meyveye yumurta bırakır ("vuruk" meyve).
/// EZE (Entomoloji AÖF, s.119): yağlık zeytinde %10 vuruk, sofralık zeytinde %2-3 vuruk.
/// Sofralık zeytin doğrudan yenildiği için eşik çok daha düşüktür.
/// Projede sofralık için alt sınır olan %2 kullanılır (Zeytin sınıfı belirler).
/// </summary>
public class ZeytinSinegi : SayimEsikliZararli
{
    public ZeytinSinegi(double ezeYuzde)
        : base("Zeytin sineği", "Bactrocera oleae",
               "Entomoloji (AÖF), Ünite 8, s.119 (EZE) ve s.122 (tuzak)", ezeYuzde)
    {
    }

    public override string OlcuBirimi
    {
        get { return "% vuruk meyve"; }
    }

    public override string IncelenenEtiketi
    {
        get { return "İncelenen meyve sayısı"; }
    }

    public override string BulunanEtiketi
    {
        get { return "Vuruklu (sinek izi olan) meyve sayısı"; }
    }

    public override string TakipTalimati
    {
        get
        {
            // Not: Örnek sayısı (100 meyve) kitapta verilmemiştir; projenin önerisidir.
            return "Bahçenin farklı yerlerindeki ağaçlardan rastgele meyve toplayın (önerilen: en az 100 meyve). " +
                   "Üzerinde yumurta bırakma (vuruk) izi olan meyveleri sayın. " +
                   "Feromon/protein tuzaklarında ilk ergin görülmesi de savaşın başladığını gösterir.";
        }
    }

    public override double YogunlukHesapla(SayimKaydi sayim)
    {
        return sayim.BulunanSayi * 100.0 / sayim.IncelenenOrnekSayisi;
    }

    public override void SayimiDogrula(SayimKaydi sayim)
    {
        base.SayimiDogrula(sayim);
        OranKontroluYap(sayim, "meyve");
    }
}
