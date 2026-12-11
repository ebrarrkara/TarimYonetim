namespace TarimCore.Modeller.Kayitlar;

/// <summary>
/// Tarlada yapılan bir zararlı sayımı.
/// "İncelenen örnek" zararlıya göre farklı bir şeydir: yaprak, bitki, meyve ya da metrekare.
/// Bu sayıların nasıl yorumlanacağını kayıt bilmez; zararlının kendisi bilir
/// (bkz. SayimEsikliZararli.YogunlukHesapla).
/// </summary>
public class SayimKaydi : Kayit
{
    private string _zararliAdi;
    private int _incelenenOrnekSayisi;
    private int _bulunanSayi;

    public SayimKaydi(DateTime tarih, string zararliAdi, int incelenenOrnekSayisi, int bulunanSayi)
        : base(tarih)
    {
        ZararliAdi = zararliAdi;
        IncelenenOrnekSayisi = incelenenOrnekSayisi;
        BulunanSayi = bulunanSayi;
    }

    public string ZararliAdi
    {
        get { return _zararliAdi; }
        private set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Sayımı yapılan zararlı seçilmelidir.");
            }
            _zararliAdi = value.Trim();
        }
    }

    /// <summary>Kaç örneğe bakıldı (yaprak/bitki/meyve/m²). En az 1 olmalı; 0'a bölmeyi de engeller.</summary>
    public int IncelenenOrnekSayisi
    {
        get { return _incelenenOrnekSayisi; }
        private set
        {
            if (value <= 0)
            {
                throw new ArgumentException("İncelenen örnek sayısı en az 1 olmalıdır.");
            }
            _incelenenOrnekSayisi = value;
        }
    }

    /// <summary>Kaç zararlı (ya da kaç bulaşık örnek) bulundu. Negatif olamaz; 0 olabilir.</summary>
    public int BulunanSayi
    {
        get { return _bulunanSayi; }
        private set
        {
            if (value < 0)
            {
                throw new ArgumentException("Bulunan sayı negatif olamaz.");
            }
            _bulunanSayi = value;
        }
    }

    public override string KayitTuru
    {
        get { return "Sayım"; }
    }

    public override string Ozet()
    {
        return $"{ZararliAdi}: {IncelenenOrnekSayisi} örnek incelendi, {BulunanSayi} bulundu";
    }
}
