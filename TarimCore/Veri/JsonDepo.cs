using System.Text.Encodings.Web;
using System.Text.Json;
using TarimCore.Modeller;
using TarimCore.Modeller.Kayitlar;
using TarimCore.Servisler;

namespace TarimCore.Veri;

/// <summary>
/// İşletmeyi JSON dosyasına kaydeder ve geri yükler.
/// JSON: insanın da okuyabildiği düz metin veri biçimi ({ "Ad": "Kuzey Bahçe", ... }).
/// .NET'in kendi kütüphanesi (System.Text.Json) kullanılır; ek paket gerekmez.
/// </summary>
public static class JsonDepo
{
    private static readonly JsonSerializerOptions Ayarlar = new JsonSerializerOptions
    {
        WriteIndented = true,                                   // okunaklı, girintili yaz
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping   // Türkçe harfler "ğ" olarak kalsın, ğ olmasın
    };

    public static void Kaydet(Isletme isletme, string dosyaYolu)
    {
        if (isletme == null)
        {
            throw new ArgumentNullException(nameof(isletme));
        }
        if (string.IsNullOrWhiteSpace(dosyaYolu))
        {
            throw new ArgumentException("Kaydedilecek dosya yolu boş olamaz.");
        }

        IsletmeDosyasi dosya = DosyayaDonustur(isletme);
        string json = JsonSerializer.Serialize(dosya, Ayarlar);
        File.WriteAllText(dosyaYolu, json);
    }

    public static Isletme Yukle(string dosyaYolu)
    {
        if (string.IsNullOrWhiteSpace(dosyaYolu) || !File.Exists(dosyaYolu))
        {
            throw new FileNotFoundException("Dosya bulunamadı.", dosyaYolu);
        }

        IsletmeDosyasi dosya;
        try
        {
            dosya = JsonSerializer.Deserialize<IsletmeDosyasi>(File.ReadAllText(dosyaYolu), Ayarlar);
        }
        catch (JsonException)
        {
            throw new InvalidDataException("Dosya okunamadı: bozuk ya da bu programa ait olmayan bir dosya.");
        }
        if (dosya == null)
        {
            throw new InvalidDataException("Dosya boş.");
        }

        return DosyadanOlustur(dosya);
    }

    // ─────────── Model → Dosya kutusu ───────────
    private static IsletmeDosyasi DosyayaDonustur(Isletme isletme)
    {
        IsletmeDosyasi dosya = new IsletmeDosyasi { Ad = isletme.Ad };

        foreach (HavaKaydi hava in isletme.HavaKayitlari())
        {
            dosya.HavaKayitlari.Add(new HavaBilgisi
            {
                Tarih = hava.Tarih,
                EnDusukSicaklik = hava.EnDusukSicaklik,
                EnYuksekSicaklik = hava.EnYuksekSicaklik,
                AksamSicakligi = hava.AksamSicakligi,
                IslaklikSuresiSaat = hava.IslaklikSuresiSaat
            });
        }

        foreach (Parsel parsel in isletme.Parseller())
        {
            ParselBilgisi parselBilgisi = new ParselBilgisi
            {
                Ad = parsel.Ad,
                UrunAdi = parsel.UrunAdi,
                AlanDekar = parsel.AlanDekar
            };
            foreach (SayimKaydi sayim in parsel.SayimKayitlari())
            {
                parselBilgisi.Sayimlar.Add(new SayimBilgisi
                {
                    Tarih = sayim.Tarih,
                    ZararliAdi = sayim.ZararliAdi,
                    IncelenenOrnekSayisi = sayim.IncelenenOrnekSayisi,
                    BulunanSayi = sayim.BulunanSayi
                });
            }
            foreach (IlaclamaKaydi ilaclama in parsel.IlaclamaKayitlari())
            {
                parselBilgisi.Ilaclamalar.Add(new IlaclamaBilgisi
                {
                    Tarih = ilaclama.Tarih,
                    IlacAdi = ilaclama.IlacAdi,
                    HedefZararli = ilaclama.HedefZararli,
                    HasatAraligiGun = ilaclama.HasatAraligiGun,
                    DekarBasinaMaliyet = ilaclama.DekarBasinaMaliyet,
                    UygulananAlanDekar = ilaclama.UygulananAlanDekar
                });
            }
            dosya.Parseller.Add(parselBilgisi);
        }
        return dosya;
    }

    // ─────────── Dosya kutusu → Model (bütün kontrollerden yeniden geçerek) ───────────
    private static Isletme DosyadanOlustur(IsletmeDosyasi dosya)
    {
        Isletme isletme = new Isletme(dosya.Ad);

        foreach (HavaBilgisi hava in dosya.HavaKayitlari ?? new List<HavaBilgisi>())
        {
            isletme.HavaKaydiEkle(hava.Tarih, hava.EnDusukSicaklik, hava.EnYuksekSicaklik,
                                  hava.AksamSicakligi, hava.IslaklikSuresiSaat);
        }

        foreach (ParselBilgisi parsel in dosya.Parseller ?? new List<ParselBilgisi>())
        {
            isletme.ParselEkle(parsel.Ad, parsel.UrunAdi, parsel.AlanDekar);
            foreach (SayimBilgisi sayim in parsel.Sayimlar ?? new List<SayimBilgisi>())
            {
                isletme.SayimEkle(parsel.Ad, sayim.ZararliAdi, sayim.Tarih, sayim.IncelenenOrnekSayisi, sayim.BulunanSayi);
            }
            foreach (IlaclamaBilgisi ilaclama in parsel.Ilaclamalar ?? new List<IlaclamaBilgisi>())
            {
                isletme.IlaclamaEkle(parsel.Ad, ilaclama.Tarih, ilaclama.IlacAdi, ilaclama.HedefZararli,
                                     ilaclama.HasatAraligiGun, ilaclama.DekarBasinaMaliyet, ilaclama.UygulananAlanDekar);
            }
        }
        return isletme;
    }
}
