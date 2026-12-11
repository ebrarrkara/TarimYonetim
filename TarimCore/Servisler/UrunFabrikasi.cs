using TarimCore.Modeller.Urunler;

namespace TarimCore.Servisler;

/// <summary>
/// FABRİKA: ComboBox'ta seçilen ürün ADINDAN doğru ürün NESNESİNİ üretir.
///
/// Neden var? Formda şöyle bir zincire gerek kalmasın diye:
///     if (secilen == "Elma") urun = new Elma(); else if (secilen == "Domates") ...
/// Onun yerine form sadece: UrunFabrikasi.Olustur(secilen)
///
/// İçeride bir Dictionary (rehber) var: ad → "o ürünü üreten tarif".
/// Func&lt;KulturBitkisi&gt; = "çağrıldığında yeni bir KulturBitkisi üreten küçük fonksiyon" (tarif kartı).
/// "() => new Elma()" = "çağrılınca yeni bir Elma üret" demektir.
/// Yeni ürün eklemek için sadece bu listeye bir satır eklenir; formda hiçbir şey değişmez.
/// </summary>
public static class UrunFabrikasi
{
    private static readonly Dictionary<string, Func<KulturBitkisi>> Tarifler =
        new Dictionary<string, Func<KulturBitkisi>>(StringComparer.CurrentCultureIgnoreCase)
        {
            { "Elma", () => new Elma() },
            { "Bağ (Üzüm)", () => new Bag() },
            { "Zeytin (Sofralık)", () => new Zeytin(true) },
            { "Zeytin (Yağlık)", () => new Zeytin(false) },
            { "Domates", () => new Domates() },
            { "Pamuk", () => new Pamuk() },
            { "Buğday", () => new Bugday() }
        };

    /// <summary>ComboBox'ı doldurmak için ürün adları.</summary>
    public static List<string> UrunAdlari()
    {
        return new List<string>(Tarifler.Keys);
    }

    /// <summary>Adı verilen ürünün yeni bir nesnesini üretir.</summary>
    public static KulturBitkisi Olustur(string urunAdi)
    {
        if (string.IsNullOrWhiteSpace(urunAdi))
        {
            throw new ArgumentException("Ürün seçilmelidir.");
        }
        Func<KulturBitkisi> tarif;
        if (!Tarifler.TryGetValue(urunAdi.Trim(), out tarif))
        {
            throw new ArgumentException($"'{urunAdi}' tanımlı bir ürün değil.");
        }
        return tarif();   // tarifi çalıştır → yeni ürün nesnesi
    }
}
