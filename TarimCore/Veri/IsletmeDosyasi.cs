namespace TarimCore.Veri;

// ════════════════════════════════════════════════════════════════════════════
// DOSYA BİÇİMİ SINIFLARI (DTO = Data Transfer Object, "veri taşıma kutusu")
//
// Bunlar MODEL sınıfı DEĞİLDİR; kuralları yoktur. Tek işleri, bilgiyi dosyaya yazılacak
// düz bir biçimde taşımaktır (kargo kolisi gibi). Model sınıflarımızın alanları private ve
// yapıcıları kontrollü olduğu için onları doğrudan JSON'a çevirmiyoruz.
//
// Güvenlik fikri: Dosyadan okurken bilgiyi bu kutulardan alıp YİNE İşletme'nin kontrollü
// metotlarından (ParselEkle, SayimEkle...) geçiriyoruz. Yani elle bozulmuş bir dosya,
// kurallarımızı atlatamaz.
// ════════════════════════════════════════════════════════════════════════════

public class IsletmeDosyasi
{
    public int Surum { get; set; } = 1;
    public string Ad { get; set; }
    public List<HavaBilgisi> HavaKayitlari { get; set; } = new List<HavaBilgisi>();
    public List<ParselBilgisi> Parseller { get; set; } = new List<ParselBilgisi>();
}

public class HavaBilgisi
{
    public DateTime Tarih { get; set; }
    public double EnDusukSicaklik { get; set; }
    public double EnYuksekSicaklik { get; set; }
    public double AksamSicakligi { get; set; }
    public double IslaklikSuresiSaat { get; set; }
}

public class ParselBilgisi
{
    public string Ad { get; set; }
    public string UrunAdi { get; set; }
    public double AlanDekar { get; set; }
    public List<SayimBilgisi> Sayimlar { get; set; } = new List<SayimBilgisi>();
    public List<IlaclamaBilgisi> Ilaclamalar { get; set; } = new List<IlaclamaBilgisi>();
}

public class SayimBilgisi
{
    public DateTime Tarih { get; set; }
    public string ZararliAdi { get; set; }
    public int IncelenenOrnekSayisi { get; set; }
    public int BulunanSayi { get; set; }
}

public class IlaclamaBilgisi
{
    public DateTime Tarih { get; set; }
    public string IlacAdi { get; set; }
    public string HedefZararli { get; set; }
    public int HasatAraligiGun { get; set; }
    public decimal DekarBasinaMaliyet { get; set; }
    public double UygulananAlanDekar { get; set; }
}
