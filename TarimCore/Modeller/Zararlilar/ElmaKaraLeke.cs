using TarimCore.Modeller.Kayitlar;

namespace TarimCore.Modeller.Zararlilar;

/// <summary>
/// Elma kara lekesi (Venturia inaequalis) — bir MANTAR HASTALIĞI (böcek değil).
/// Bu yüzden hiçbir aileye girmez; doğrudan ZararliEtmen'den türer ve kendi kuralını yazar.
/// (Hiyerarşi esnektir: ortak kuralı olanlar ailede toplanır, tek kalan doğrudan türer.)
///
/// Kaynak (Fitopatoloji AÖF, Ünite 1, s.11):
///   Optimum sıcaklıkta (18-23 °C) yaprak ve meyvede EN AZ 9 SAAT sürekli ıslaklık olursa enfeksiyon olur.
///   Daha düşük/yüksek sıcaklıklarda gereken ıslaklık süresi 28 saate kadar uzar.
///
/// Projedeki basitleştirmeler:
///   • Günlük kayıt tek bir "ıslaklık saati" tutar; ardışık günlere yayılan ıslaklık izlenmez.
///   • Sıcaklık olarak günlük ortalama kullanılır.
///   • Son 3 günün kayıtlarına bakılır (PROJE VARSAYIMI).
///   • Optimum dışında 9+ saat ıslaklık "takipte kal" sayılır (gereken süre 9-28 saat arasında olabilir).
/// </summary>
public class ElmaKaraLeke : ZararliEtmen
{
    private const double OptimumAltSicaklik = 18;
    private const double OptimumUstSicaklik = 23;
    private const double OptimumdaGerekenIslaklik = 9;
    private const int DegerlendirmePenceresiGun = 3;

    public ElmaKaraLeke()
        : base("Elma kara lekesi", "Venturia inaequalis", "Fitopatoloji (AÖF), Ünite 1, s.11")
    {
    }

    public override string YontemAdi
    {
        get { return "İklim koşulu (ıslaklık + sıcaklık)"; }
    }

    public override string OlcuBirimi
    {
        get { return "saat ıslaklık"; }
    }

    public override string TakipTalimati
    {
        get
        {
            return "Her gün yaprakların ıslak kaldığı süreyi (yağmur, çiy) saat olarak ve sıcaklıkları girin. " +
                   "Program son 3 günde enfeksiyon için uygun koşul oluşup oluşmadığına bakar.";
        }
    }

    /// <summary>
    /// ═══ OVERRIDE: Hastalığın karar kuralı ═══
    /// Son 3 günün her birinin riskine bakar, EN KÖTÜ günü karar olarak verir.
    /// </summary>
    public override MucadeleKarari KararVer(DegerlendirmeVerisi veri)
    {
        KararDurumu enKotuDurum = KararDurumu.VeriYetersiz;
        HavaKaydi enRiskliGun = null;

        foreach (HavaKaydi gun in veri.HavaKayitlari)
        {
            int kacGunOnce = (veri.Tarih - gun.Tarih).Days;
            if (kacGunOnce < DegerlendirmePenceresiGun)
            {
                KararDurumu gunDurumu = GunlukRisk(gun);
                // enum'lar önem sırasına göre sayıdır: büyük olan daha acil.
                if (enRiskliGun == null || gunDurumu > enKotuDurum)
                {
                    enKotuDurum = gunDurumu;
                    enRiskliGun = gun;
                }
            }
        }

        if (enRiskliGun == null)
        {
            return KararOlustur(veri, KararDurumu.VeriYetersiz,
                "Son 3 güne ait hava kaydı yok. Yaprak ıslaklık süresi ve sıcaklıklar girilmelidir.",
                0, OptimumdaGerekenIslaklik);
        }

        string gunBilgisi = $"{enRiskliGun.Tarih:dd.MM.yyyy}: ortalama {enRiskliGun.OrtalamaSicaklik:0.#} °C, " +
                            $"ıslaklık {enRiskliGun.IslaklikSuresiSaat:0.#} saat.";
        string gerekce;
        if (enKotuDurum == KararDurumu.Ilacla)
        {
            gerekce = gunBilgisi + $" Optimum sıcaklıkta ({OptimumAltSicaklik}-{OptimumUstSicaklik} °C) " +
                      $"{OptimumdaGerekenIslaklik} saatten uzun ıslaklık: enfeksiyon koşulu oluştu. " +
                      "Fungisit uygulamasını değerlendirin." + IlaclamaNotu(veri);
        }
        else if (enKotuDurum == KararDurumu.TakipteKal)
        {
            gerekce = gunBilgisi + " Sıcaklık optimum aralığın dışında; bu sıcaklıkta enfeksiyon için " +
                      "9-28 saat ıslaklık gerekebilir. Islaklık sürerse ilaçlamayı değerlendirin.";
        }
        else
        {
            gerekce = gunBilgisi + " Son 3 günde enfeksiyon için yeterli ıslaklık oluşmadı.";
        }
        return KararOlustur(veri, enKotuDurum, gerekce, enRiskliGun.IslaklikSuresiSaat, OptimumdaGerekenIslaklik);
    }

    /// <summary>Tek bir günün risk durumu.</summary>
    private static KararDurumu GunlukRisk(HavaKaydi gun)
    {
        bool optimumSicaklik = gun.OrtalamaSicaklik >= OptimumAltSicaklik &&
                               gun.OrtalamaSicaklik <= OptimumUstSicaklik;
        bool yeterliIslaklik = gun.IslaklikSuresiSaat >= OptimumdaGerekenIslaklik;

        if (yeterliIslaklik && optimumSicaklik)
        {
            return KararDurumu.Ilacla;
        }
        if (yeterliIslaklik)
        {
            return KararDurumu.TakipteKal;
        }
        return KararDurumu.GerekYok;
    }
}
