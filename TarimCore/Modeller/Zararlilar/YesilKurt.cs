using TarimCore.Modeller.Kayitlar;

namespace TarimCore.Modeller.Zararlilar;

/// <summary>
/// Yeşilkurt (Pamuk yeşilkurdu) — domates meyvesini deler.
/// EZE (Entomoloji AÖF, s.121): domateste 5 bulaşık bitki / 100 bitki = %5.
/// Ölçüm farklıdır: "kaç larva" değil, "bitkilerin yüzde kaçı bulaşık".
/// Bu yüzden YogunlukHesapla yüzde döndürür ve sayım doğrulaması ek kural içerir.
/// </summary>
public class YesilKurt : SayimEsikliZararli
{
    public YesilKurt(double ezeYuzde)
        : base("Yeşilkurt", "Helicoverpa armigera",
               "Entomoloji (AÖF), Ünite 8, s.121 (EZE) ve s.129 (örnekleme)", ezeYuzde)
    {
    }

    public override string OlcuBirimi
    {
        get { return "% bulaşık bitki"; }
    }

    public override string IncelenenEtiketi
    {
        get { return "İncelenen bitki sayısı"; }
    }

    public override string BulunanEtiketi
    {
        get { return "Larva bulunan (bulaşık) bitki sayısı"; }
    }

    public override string TakipTalimati
    {
        get
        {
            return "En az 30 bitki seçin. Her bitkinin çiçek, yaprak, sap, meyve ve sürgünlerini inceleyin. " +
                   "Üzerinde yeşilkurt larvası bulunan bitkileri sayın.";
        }
    }

    public override double YogunlukHesapla(SayimKaydi sayim)
    {
        return sayim.BulunanSayi * 100.0 / sayim.IncelenenOrnekSayisi;
    }

    /// <summary>OVERRIDE: Ailenin kontrolüne ek olarak "bulaşık ≤ incelenen" kuralı.</summary>
    public override void SayimiDogrula(SayimKaydi sayim)
    {
        base.SayimiDogrula(sayim);          // önce ailenin (üst sınıfın) kontrolü
        OranKontroluYap(sayim, "bitki");     // sonra kendi ek kontrolü
    }
}
