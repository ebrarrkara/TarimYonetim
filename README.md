# İlaçlamalı mıyım? — Zararlı ve Hastalık Erken Uyarı Sistemi

Çiftçinin “Bugün bu tarlayı ilaçlamam gerekiyor mu?” sorusuna yanıt veren masaüstü uygulaması (C# / .NET 8, Windows Forms).

Çiftçi parsellerini, günlük hava ölçümlerini, tarla sayımlarını ve yaptığı ilaçlamaları girer.
Program her zararlı için **İLAÇLA / TAKİPTE KAL / GEREK YOK / VERİ YETERSİZ** kararı verir,
kararın gerekçesini ve kaynağını yazar. İlaç bekleme süresi dolmadan hasat yapılmaması için de uyarır.

![Değerlendirme ekranı](gorseller/degerlendirme.png)

## Nasıl çalıştırılır?

Windows ve .NET 8 SDK gerekir.

- **Visual Studio 2022:** `TarimYonetim.sln` dosyasını açın ve F5'e basın. "Sınıf kitaplığı doğrudan başlatılamaz"
  uyarısı çıkarsa `TarimUI` projesine sağ tıklayıp **Başlangıç Projesi Olarak Ayarla** deyin.
- **Komut satırı:** `dotnet run --project TarimUI`

Program örnek veriyle açılır. Denemek için **Değerlendirme** sekmesinde tarihi 30.06.2026 olarak bırakıp
**Değerlendir**'e basın.

## Karar yöntemleri

| Yöntem | Zararlılar | Neye bakar? |
|---|---|---|
| Sıcaklık toplamı (gün-derece) | Elma içkurdu, Salkım güvesi | 1 Ocak'tan beri biriken sıcaklık ve akşam sıcaklığı |
| Ekonomik zarar eşiği (sayım) | Beyazsinek, Yaprakbiti, Yeşilkurt, Zeytin sineği, Kımıl | Tarlada sayılan yoğunluk |
| İklim koşulu | Elma kara lekesi | Yaprak ıslaklığı süresi ve sıcaklık |

Ürünler: Elma, Bağ (Üzüm), Zeytin (Sofralık / Yağlık), Domates, Pamuk, Buğday.

## Proje yapısı

| Klasör | Görevi |
|---|---|
| `TarimCore` | İş mantığı: modeller, karar kuralları, doğrulamalar, JSON ile kaydetme. Arayüzü tanımaz. |
| `TarimUI` | Windows Forms arayüzü: yalnızca girdi alır ve sonucu gösterir. |

Ayrıntılar için: [Mimari ve Teknik Belge](MIMARI.md)

Nesneye yönelik tasarımın merkezi `ZararliEtmen` soyut sınıfıdır. `Parsel.Degerlendir()` her zararlıya yalnızca
`KararVer()` der; hangi kuralın çalışacağını nesnenin kendisi belirler.

## Kaynaklar

- Anadolu Üniversitesi AÖF, *Entomoloji* (Ünite 8) ve *Fitopatoloji* (Ünite 1) ders kitapları
- Tarım ve Orman Bakanlığı, *Bağ Entegre Mücadele Teknik Talimatı* (2022)

Kararlar bilgilendirme amaçlıdır; gerçek ilaçlamada ilaç etiketi ve il/ilçe tarım müdürlüğünün önerileri esas alınmalıdır.

## Geliştirenler

- **Ebrar Kara:** mimari, iş mantığı (TarimCore), testler
- **Verda Özdemir:** Windows Forms arayüzü (TarimUI)
