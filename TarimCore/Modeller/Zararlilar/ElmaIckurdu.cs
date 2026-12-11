namespace TarimCore.Modeller.Zararlilar;

/// <summary>
/// Elma içkurdu (Cydia pomonella) — elma bahçelerinin "ana zararlısı".
/// Kaynak: Entomoloji (AÖF), Ünite 8, s.123:
///   gelişme eşiği 12,5 °C; 1 Ocak'tan itibaren
///   100 gün-derece  → ilk kelebek çıkışı (+ akşam ≥ 15 °C ise ilaçlamaya başlanır)
///   250-300         → ilk larva çıkışı
///   700             → 2. döl kelebek çıkışı
///   800             → 2. döl larva çıkışı
/// Kitaba göre bu tahmin-uyarı sayesinde yılda 7-8 olan ilaçlama sayısı 3'e indirilebilmiştir.
///
/// Bu sınıf çok kısadır çünkü HESAP ailede (SicaklikToplamliZararli) yazılı.
/// Burada sadece kendi SAYILARINI verir ve dönem açıklamasını override eder.
/// </summary>
public class ElmaIckurdu : SicaklikToplamliZararli
{
    public ElmaIckurdu()
        : base("Elma içkurdu", "Cydia pomonella", "Entomoloji (AÖF), Ünite 8, s.122-124",
               gelismeEsigi: 12.5, hedefGunDerece: 100, aksamSicaklikSiniri: 15)
    {
    }

    /// <summary>OVERRIDE: Kitapta verilen döl dönemleri.</summary>
    protected override string DonemAciklamasi(double gunDerece)
    {
        if (gunDerece < 100)
        {
            return "Dönem: kışlayan larvalar henüz kelebeğe dönüşmedi.";
        }
        if (gunDerece < 250)
        {
            return "Dönem: 1. döl kelebek uçuşu (100 gün-derecede başlar).";
        }
        if (gunDerece < 700)
        {
            return "Dönem: 1. döl larva çıkışı (250-300 gün-derecede başlar).";
        }
        if (gunDerece < 800)
        {
            return "Dönem: 2. döl kelebek çıkışı (700 gün-derece).";
        }
        return "Dönem: 2. döl larva çıkışı (800 gün-derece ve sonrası).";
    }

    /// <summary>OVERRIDE: Kitaptaki tuzak bilgisi (s.122).</summary>
    protected override string EkTalimat()
    {
        return " Ayrıca bahçeye eşeysel çekici (feromon) tuzak asın: tuzakta ilk kelebek görülmesi de savaşın başladığını gösterir.";
    }
}
