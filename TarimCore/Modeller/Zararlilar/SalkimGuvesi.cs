namespace TarimCore.Modeller.Zararlilar;

/// <summary>
/// Salkım güvesi (Lobesia botrana) — bağların ana zararlısı.
/// Kaynak: Entomoloji (AÖF), Ünite 8, s.123-124:
///   1 Ocak'tan itibaren 120 gün-derece + akşamüstü sıcaklığı ≥ 15 °C → ilaçlamaya başlanabilir.
///
/// ⚠ DOĞRULANACAK: Kitap bu böceğin GELİŞME EŞİĞİNİ vermiyor. Burada dış kaynaklarda
///   yaygın geçen 10 °C kullanıldı. Bakanlığın Zirai Mücadele Teknik Talimatı'ndan kontrol edilmeli.
/// </summary>
public class SalkimGuvesi : SicaklikToplamliZararli
{
    public SalkimGuvesi()
        : base("Salkım güvesi", "Lobesia botrana",
               "Entomoloji (AÖF), Ünite 8, s.123-124 (120 gün-derece, akşam 15 °C). " +
               "Gelişme eşiği 10 °C kitapta yok, doğrulanacak.",
               gelismeEsigi: 10, hedefGunDerece: 120, aksamSicaklikSiniri: 15)
    {
    }

    /// <summary>OVERRIDE: Kitaptaki tuzak bilgisi (s.122).</summary>
    protected override string EkTalimat()
    {
        return " Feromon tuzaklarını da izleyin: tuzaklardaki kelebek sayısı en yüksek düzeye ulaştığında savaşa başlanır.";
    }
}
