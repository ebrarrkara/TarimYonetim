namespace TarimCore.Arayuzler;

/// <summary>
/// Uyarı üretebilen nesnelerin arayüzü.
/// Uygulayan sınıf, verilen tarihte çiftçinin bilmesi gereken uyarıları liste olarak döndürür.
/// Örnek: "Kuzey Bahçe: 05.07.2026 tarihine kadar hasat yapmayın (ilaç bekleme süresi)."
/// </summary>
public interface IUyariUretebilir
{
    List<string> UyariUret(DateTime tarih);
}
