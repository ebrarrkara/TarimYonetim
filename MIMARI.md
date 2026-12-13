# Mimari ve Teknik Belge

Uygulama iki katmandan oluşur: iş mantığı (`TarimCore`) ve Windows Forms arayüzü (`TarimUI`).
Bu belge katmanların görevlerini, arayüzün kullandığı metotları ve örnek veriyle beklenen sonuçları açıklar.

## 1. Katman kuralları

- Form yalnızca girdi alır ve sonucu gösterir. Core'a tek kapıdan girer: `Isletme`.
- Hesap, eşik karşılaştırması, girdi doğrulaması ve koleksiyon yönetimi Core'dadır.
- Formda tür ayıran `if` / `switch` yoktur; bilgi nesnenin kendisinden alınır (örneğin `zararli.TakipTalimati`).
- Core hatalı girdide Türkçe mesajlı bir istisna fırlatır. Form bunu tek bir `try/catch` kalıbıyla (`Calistir`) gösterir.
- `TarimCore`, Windows Forms'u tanımaz (`net8.0`); `TarimUI` ona proje başvurusuyla bağlanır (`net8.0-windows`).

## 2. Karar yöntemleri

| Yöntem | Zararlılar | Karar nasıl verilir? |
|---|---|---|
| Sıcaklık toplamı (gün-derece) | Elma içkurdu, Salkım güvesi | 1 Ocak'tan beri biriken sıcaklık eşiği geçti mi ve akşam sıcaklığı ≥15 °C mi |
| Sayım, ekonomik zarar eşiği (EZE) | Beyazsinek, Yaprakbiti, Yeşilkurt, Zeytin sineği, Kımıl | Tarlada sayılan yoğunluk eşiği geçti mi |
| İklim koşulu | Elma kara lekesi | 18–23 °C'de en az 9 saat yaprak ıslaklığı oldu mu |

## 3. Ekranlar

| Sekme | Görevi |
|---|---|
| Parseller | Parsel ekleme ve silme; ürün seçilince zararlı listesi üründen gelir |
| Hava Kaydı | Günlük sıcaklık ve yaprak ıslaklığı kayıtları |
| Sayım | Zararlı sayımı; talimat, etiketler ve birim seçilen zararlıdan gelir |
| İlaçlama | İlaç, hedef zararlı, hasat aralığı ve maliyet kaydı |
| Kayıtlar | Sayım ve ilaçlamalar tek tabloda (`KayitTuru`, `Ozet()`) |
| Değerlendirme | Her zararlının kararı; satır rengi `OnemDerecesi` ile diziden seçilir |
| Rapor / Uyarılar | Acil uyarılar ve sezon raporu |

Elma ve bağ parsellerinde sayım listesi boştur, çünkü bu zararlılar hava kayıtlarıyla izlenir.
**Dosya** menüsünde yeni işletme, örnek veri, aç, kaydet ve çıkış bulunur.

## 4. Core metotları

### 4.1 İşletme, dosya, örnek veri
| Çağrı | Döner | Not |
|---|---|---|
| `new Isletme(string ad)` | `Isletme` | Ad boşsa hata |
| `_isletme.Ad` | `string` | |
| `_isletme.Kaydet(string yol)` | – | JSON yazar |
| `Isletme.Yukle(string yol)` | `Isletme` | **static.** Bozuk dosyada anlaşılır hata |
| `OrnekVeri.OrnekIsletmeOlustur()` | `Isletme` | 5 parsel, 1 Ocak–30 Haziran 2026 hava verisi, örnek sayım/ilaçlamalar |
| `OrnekVeri.OnerilenDegerlendirmeTarihi` | `DateTime` | 30.06.2026 |
| `_isletme.ParselSayisi` | `int` | |
| `_isletme.ToplamMaliyet()` | `decimal` | Bütün parsellerin toplamı (TL) |

### 4.2 Parseller
| Çağrı | Döner | Not |
|---|---|---|
| `UrunFabrikasi.UrunAdlari()` | `List<string>` | Ürün seçim kutusu için |
| `_isletme.ParselEkle(string ad, string urunAdi, double alanDekar)` | – | Boş ad, aynı ad, alan ≤ 0 → hata |
| `_isletme.ParselSil(string ad)` | – | |
| `_isletme.Parseller()` | `List<Parsel>` | Bütün parseller (kopya liste) |
| `_isletme.ParselAdlari()` | `List<string>` | Parsel seçim kutuları için |
| `_isletme.ParselGetir(string ad)` | `Parsel` | Yoksa hata |

`Parsel` üzerinde: `Ad`, `UrunAdi`, `AlanDekar` (double), `ZararliAdlari()` (`List<string>`), `SayimYapilabilirZararliAdlari()`,
`ZararliGetir(string ad)` (`ZararliEtmen`), `Kayitlar()` (`List<Kayit>`), `KayitSil(Kayit k)` (`bool`), `ToplamMaliyet()` (`decimal`).

### 4.3 Hava kayıtları
| Çağrı | Döner | Not |
|---|---|---|
| `_isletme.HavaKaydiEkle(DateTime tarih, double enDusuk, double enYuksek, double aksam, double islaklikSaat)` | – | Gelecek tarih, aynı gün 2. kayıt, min>max, akşam min–max dışında, ıslaklık 0–24 dışında → hata |
| `_isletme.HavaKaydiSil(DateTime tarih)` | `bool` | |
| `_isletme.HavaKayitlari()` | `List<HavaKaydi>` | Tarihe göre sıralı |

`HavaKaydi`: `Tarih`, `EnDusukSicaklik`, `EnYuksekSicaklik`, `OrtalamaSicaklik`, `AksamSicakligi`, `IslaklikSuresiSaat`.

### 4.4 Sayım ve ilaçlama
| Çağrı | Döner | Not |
|---|---|---|
| `_isletme.SayimEkle(string parselAdi, string zararliAdi, DateTime tarih, int incelenen, int bulunan)` | – | İncelenen 0, yanlış zararlı, oran >%100 → hata |
| `_isletme.IlaclamaEkle(string parselAdi, DateTime tarih, string ilacAdi, string hedefZararli, int hasatAraligiGun, decimal dekarBasinaMaliyet, double uygulananAlanDekar)` | – | Alan parselden büyük, boş ilaç adı → hata |

`ZararliEtmen` (sayım ekranı etiketleri için): `Ad`, `TakipTalimati`, `IncelenenEtiketi`, `BulunanEtiketi`, `OlcuBirimi`, `YontemAdi`.

`Kayit` (Kayıtlar tablosu için): `Tarih`, `KayitTuru` ("Sayım"/"İlaçlama"/"Hava"), `Ozet()`.

### 4.5 Değerlendirme, uyarı, rapor
| Çağrı | Döner |
|---|---|
| `_isletme.Degerlendir(string parselAdi, DateTime tarih)` | `List<MucadeleKarari>` |
| `_isletme.UyariUret(DateTime tarih)` | `List<string>` |
| `_isletme.RaporOlustur()` | `string` (çok satırlı) |
| `_isletme.KararRaporuOlustur(string parselAdi, DateTime tarih)` | `string` |

`MucadeleKarari`: `ZararliAdi`, `YontemAdi`, `DurumMetni` ("İLAÇLA" vb.), `OlculenDeger` (double), `EsikDegeri` (double),
`OlcuBirimi`, `Gerekce`, `Kaynak`, `OnemDerecesi` (int 0–3: 0 Veri yetersiz, 1 Gerek yok, 2 Takipte kal, 3 İlaçla), `RaporOlustur()`.

Tarihler `Value.Date` ile geçirilir; saat kısmı kullanılmaz.

## 5. Örnek veriyle beklenen sonuçlar

Program açılınca örnek veri yüklü; durum çubuğunda **"Örnek Çiftlik | 5 parsel | 181 günlük hava kaydı | Toplam ilaçlama maliyeti: 1.380,00 TL"**.

Değerlendirme sekmesi, tarih **30.06.2026**:

| Parsel | Zararlı | Beklenen karar |
|---|---|---|
| Sera 1 | Beyazsinek | **İLAÇLA** (2,5 ≥ 2 nimf/yaprak) — kırmızı |
| Sera 1 | Yaprakbiti | **VERİ YETERSİZ** (sayım ilaçlamadan önce) — gri |
| Sera 1 | Yeşilkurt | **GEREK YOK** (%2 < %5) — yeşil |
| Kuzey Bahçe | Elma içkurdu | **İLAÇLA** (417,25 gün-derece ≥ 100) |
| Kuzey Bahçe | Elma kara lekesi | **İLAÇLA** (11 saat ıslaklık) |
| Zeytinlik | Zeytin sineği | **TAKİPTE KAL** (%1,5; eşik %2) — sarı |
| Aşağı Tarla | Kımıl | **VERİ YETERSİZ** (sayım 41 gün önce) |
| Bağ Yeri | Salkım güvesi | **İLAÇLA** (454,2 gün-derece) |

Rapor sekmesi, 30.06.2026 → "Uyarıları Göster": 5 uyarı (biri "[Sera 1] HASAT YAPMAYIN: İlaç bekleme süresi 05.07.2026…").

**Hatalı girişler** (her birinde uyarı penceresi açılır, program çalışmaya devam eder):
aynı adla ikinci parsel · alan 0 · sayımda incelenen 0 · yeşilkurtta 50 bitkiye 60 bulaşık · gelecek tarihli hava kaydı ·
en düşük > en yüksek sıcaklık · aynı güne ikinci hava kaydı · seçim yapmadan "Seçili … Sil".
