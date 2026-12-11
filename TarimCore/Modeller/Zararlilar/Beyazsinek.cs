using TarimCore.Modeller.Kayitlar;

namespace TarimCore.Modeller.Zararlilar;

/// <summary>
/// Beyazsinek — sebze ve pamukta özsu emer, virüs taşır.
/// EZE ürüne göre değişir (Entomoloji AÖF, s.119): sebzelerde 1-2 nimf/yaprak, pamukta 10 nimf/yaprak.
/// Sebzenin değeri pamuktan yüksek olduğu için eşik düşüktür. Bu yüzden eşik YAPICIDAN gelir:
/// Domates "new Beyazsinek(2)", Pamuk "new Beyazsinek(10)" diye üretir.
/// Ölçüm: yaprak başına nimf = bulunan nimf / incelenen yaprak.
/// </summary>
public class Beyazsinek : SayimEsikliZararli
{
    public Beyazsinek(double ezeDegeri)
        : base("Beyazsinek", "Bemisia tabaci / Trialeurodes vaporariorum",
               "Entomoloji (AÖF), Ünite 8, s.119 (EZE) ve s.128-129 (örnekleme)", ezeDegeri)
    {
    }

    public override string OlcuBirimi
    {
        get { return "nimf/yaprak"; }
    }

    public override string IncelenenEtiketi
    {
        get { return "İncelenen yaprak sayısı"; }
    }

    public override string BulunanEtiketi
    {
        get { return "Bulunan beyazsinek nimfi (toplam)"; }
    }

    public override string TakipTalimati
    {
        get
        {
            return "Tarlanın büyüklüğüne göre 20-50 bitki seçin. Her bitkinin alt, orta ve üst kısmından birer yaprak " +
                   "alın ve nimfleri büyüteçle sayın. Hızlı çoğaldığı için 3-4 günde bir sayın. " +
                   "Sarı yapışkan tuzaklar ergin çıkışını izlemeye yardım eder (doğal düşman yoğunsa asmayın).";
        }
    }

    public override double YogunlukHesapla(SayimKaydi sayim)
    {
        return (double)sayim.BulunanSayi / sayim.IncelenenOrnekSayisi;
    }
}
