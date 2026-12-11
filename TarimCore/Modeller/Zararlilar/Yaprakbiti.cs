using TarimCore.Modeller.Kayitlar;

namespace TarimCore.Modeller.Zararlilar;

/// <summary>
/// Yaprakbitleri — özsu emer, hızlı çoğalır.
/// EZE (Entomoloji AÖF, s.120 — Zirai Mücadele Teknik Talimatlarından aktarım):
///   biber gibi küçük yapraklı sebzelerde 10 birey/yaprak, domates/patlıcan gibi büyük yapraklılarda 20,
///   pamuk ve tütünde 25 birey/yaprak.
/// Kitap da bu değerlerin tutarsız olabildiğini ve ihtiyatla kullanılması gerektiğini vurgular.
/// </summary>
public class Yaprakbiti : SayimEsikliZararli
{
    public Yaprakbiti(double ezeDegeri)
        : base("Yaprakbiti", "Aphididae (familya)",
               "Entomoloji (AÖF), Ünite 8, s.120 (EZE) ve s.128-129 (örnekleme)", ezeDegeri)
    {
    }

    public override string OlcuBirimi
    {
        get { return "birey/yaprak"; }
    }

    public override string IncelenenEtiketi
    {
        get { return "İncelenen yaprak sayısı"; }
    }

    public override string BulunanEtiketi
    {
        get { return "Bulunan yaprakbiti (toplam)"; }
    }

    public override string TakipTalimati
    {
        get
        {
            return "20-50 bitki seçin; her bitkinin alt, orta ve üst kısmından birer yaprak alıp yaprakbitlerini sayın. " +
                   "Hızlı çoğaldığı için 3-4 günde bir sayın.";
        }
    }

    public override double YogunlukHesapla(SayimKaydi sayim)
    {
        return (double)sayim.BulunanSayi / sayim.IncelenenOrnekSayisi;
    }
}
