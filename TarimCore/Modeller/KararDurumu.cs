namespace TarimCore.Modeller;

/// <summary>
/// Bir zararlı için verilebilecek dört karar.
/// enum = sabit seçenekler listesi. Sayı değerleri önem sırasıdır (büyük = daha acil);
/// arayüz bu sayıyı renk seçmek için kullanabilir (if-else yazmadan).
/// </summary>
public enum KararDurumu
{
    VeriYetersiz = 0,   // Karar vermek için yeterli/güncel bilgi yok
    GerekYok = 1,       // Eşiğin altında, ilaçlama gerekmez
    TakipteKal = 2,     // Eşiğe yaklaşıldı: hazırlan / daha sık say
    Ilacla = 3          // Eşik aşıldı: mücadele zamanı
}
