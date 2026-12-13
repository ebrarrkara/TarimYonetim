namespace TarimCore.Servisler;

/// <summary>
/// Programı denemek için ÖRNEK bir işletme üretir.
/// ⚠ Hava değerleri GERÇEK ÖLÇÜM DEĞİLDİR: mevsime uygun, tekrarlanabilir yapay sayılardır.
/// Sayımlar ve ilaçlamalar da örnek amaçlıdır. İlaç adları gerçek bir ticari ürünü temsil etmez.
///
/// Önerilen değerlendirme tarihi: 30.06.2026 — bu tarihte her karar türünden en az bir örnek görülür.
/// </summary>
public static class OrnekVeri
{
    public static readonly DateTime OnerilenDegerlendirmeTarihi = new DateTime(2026, 6, 30);

    public static Isletme OrnekIsletmeOlustur()
    {
        Isletme isletme = new Isletme("Örnek Çiftlik");

        HavaKayitlariniEkle(isletme);

        isletme.ParselEkle("Kuzey Bahçe", "Elma", 12);
        isletme.ParselEkle("Sera 1", "Domates", 3);
        isletme.ParselEkle("Zeytinlik", "Zeytin (Sofralık)", 20);
        isletme.ParselEkle("Aşağı Tarla", "Buğday", 40);
        isletme.ParselEkle("Bağ Yeri", "Bağ (Üzüm)", 8);

        // Domates: beyazsinek eşiği aşılmış (2,5 ≥ 2) → İLAÇLA
        isletme.SayimEkle("Sera 1", "Beyazsinek", new DateTime(2026, 6, 26), 60, 150);
        // Domates: yaprakbiti sayımı yapılmış ama SONRA ilaçlama yapılmış → VERİ YETERSİZ (yeni sayım gerek)
        isletme.SayimEkle("Sera 1", "Yaprakbiti", new DateTime(2026, 6, 25), 60, 1500);
        isletme.IlaclamaEkle("Sera 1", new DateTime(2026, 6, 28), "Örnek İlaç A (afisit)", "Yaprakbiti", 7, 120m, 3);
        // Domates: yeşilkurt eşiğin altında (%2 < %5) → GEREK YOK
        isletme.SayimEkle("Sera 1", "Yeşilkurt", new DateTime(2026, 6, 27), 50, 1);

        // Zeytin (sofralık): %1,5 → eşiğin (%2) %70'ini geçti → TAKİPTE KAL
        isletme.SayimEkle("Zeytinlik", "Zeytin sineği", new DateTime(2026, 6, 25), 200, 3);

        // Buğday: sayım çok eski (41 gün önce) → VERİ YETERSİZ
        isletme.SayimEkle("Aşağı Tarla", "Kımıl", new DateTime(2026, 5, 20), 10, 40);

        // Elma: kara lekeye karşı eski bir ilaçlama (hasat kilidi çoktan açıldı) → maliyete yansır
        isletme.IlaclamaEkle("Kuzey Bahçe", new DateTime(2026, 5, 15), "Örnek İlaç B (fungisit)", "Elma kara lekesi", 14, 85m, 12);

        return isletme;
    }

    /// <summary>
    /// 1 Ocak – 30 Haziran 2026 arası yapay hava kayıtları.
    /// Ortalama sıcaklık kışın ~1 °C, temmuzda ~24 °C olacak şekilde dalgalanır; küçük rastgele sapmalar eklenir.
    /// Random(2026): aynı "tohum" sayısı her çalıştırmada AYNI sayıları üretir (sonuçlar tekrarlanabilir olsun diye).
    /// </summary>
    private static void HavaKayitlariniEkle(Isletme isletme)
    {
        Random rastgele = new Random(2026);
        DateTime gun = new DateTime(2026, 1, 1);
        DateTime son = new DateTime(2026, 6, 30);

        while (gun <= son)
        {
            double mevsimOrtalamasi = 12.5 - 11 * Math.Cos(2 * Math.PI * (gun.DayOfYear - 20) / 365.0);
            double ortalama = mevsimOrtalamasi + (rastgele.NextDouble() * 4 - 2);
            double enDusuk = Math.Round(ortalama - 6 - rastgele.NextDouble() * 2, 1);
            double enYuksek = Math.Round(ortalama + 6 + rastgele.NextDouble() * 2, 1);
            double aksam = Math.Round(ortalama + 2, 1);
            bool yagisliGun = rastgele.NextDouble() < 0.2;
            double islaklik = yagisliGun
                ? Math.Round(4 + rastgele.NextDouble() * 4, 1)   // yağışlı gün: 4-8 saat
                : Math.Round(rastgele.NextDouble() * 3, 1);      // kuru gün: sadece çiy, 0-3 saat

            // 29 Haziran: kara leke için uygun koşul (ılık ve uzun süre ıslak) — örnekte İLAÇLA görünsün diye.
            if (gun == new DateTime(2026, 6, 29))
            {
                enDusuk = 15; enYuksek = 27; aksam = 22; islaklik = 11;
            }

            isletme.HavaKaydiEkle(gun, enDusuk, enYuksek, aksam, islaklik);
            gun = gun.AddDays(1);
        }
    }
}
