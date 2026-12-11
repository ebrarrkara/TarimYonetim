using TarimCore.Modeller.Kayitlar;

namespace TarimCore.Modeller.Zararlilar;

/// <summary>
/// Kımıl (Aelia rostrata) — buğday ve arpada zararlı.
/// EZE (Entomoloji AÖF, s.119): 10 nimf/m².
/// Ölçüm birimi alan: "metrekare başına kaç nimf".
/// </summary>
public class Kimil : SayimEsikliZararli
{
    public Kimil(double ezeDegeri)
        : base("Kımıl", "Aelia rostrata", "Entomoloji (AÖF), Ünite 8, s.119 (EZE)", ezeDegeri)
    {
    }

    public override string OlcuBirimi
    {
        get { return "nimf/m²"; }
    }

    public override string IncelenenEtiketi
    {
        get { return "Sayım yapılan alan (m²)"; }
    }

    public override string BulunanEtiketi
    {
        get { return "Bulunan kımıl nimfi (toplam)"; }
    }

    public override string TakipTalimati
    {
        get
        {
            // Not: 1 m²'lik çerçeve yöntemi kitapta ayrıntılı verilmemiştir; projenin önerisidir.
            return "Tarlanın farklı noktalarında 1 m²'lik alanlar belirleyin (ör. çerçeve atarak) ve içindeki " +
                   "nimfleri sayın. Toplam sayılan alanı ve toplam nimf sayısını girin.";
        }
    }

    public override double YogunlukHesapla(SayimKaydi sayim)
    {
        return (double)sayim.BulunanSayi / sayim.IncelenenOrnekSayisi;
    }
}
