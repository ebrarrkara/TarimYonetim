namespace TarimCore.Modeller.Zararlilar;

/// <summary>
/// Salkım güvesi (Lobesia botrana) — bağların ana zararlısı.
/// Kaynak: Entomoloji (AÖF), Ünite 8, s.123-124:
///   1 Ocak'tan itibaren 120 gün-derece + akşamüstü sıcaklığı ≥ 15 °C → ilaçlamaya başlanabilir.
///
/// Kitap bu böceğin GELİŞME EŞİĞİNİ vermiyor. 12 °C değeri şuradan alındı:
///   Tarım ve Orman Bakanlığı, Bağ Entegre Mücadele Teknik Talimatı (2022), s.22.
/// </summary>
public class SalkimGuvesi : SicaklikToplamliZararli
{
    public SalkimGuvesi()
        : base("Salkım güvesi", "Lobesia botrana",
               "Entomoloji (AÖF), Ünite 8, s.123-124 (120 gün-derece, akşam 15 °C). " +
               "Gelişme eşiği 12 °C: Bağ Entegre Mücadele Teknik Talimatı (2022), s.22.",
               gelismeEsigi: 12, hedefGunDerece: 120, aksamSicaklikSiniri: 15)
    {
    }

    /// <summary>OVERRIDE: Kitaptaki tuzak bilgisi (s.122).</summary>
    protected override string EkTalimat()
    {
        return " Feromon tuzaklarını da izleyin: tuzaklardaki kelebek sayısı en yüksek düzeye ulaştığında savaşa başlanır.";
    }
}
