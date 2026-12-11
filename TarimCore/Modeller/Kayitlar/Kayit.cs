namespace TarimCore.Modeller.Kayitlar;

/// <summary>
/// ABSTRACT TEMEL SINIF: "Deftere yazılan bir kayıt".
/// Kendisinden doğrudan nesne üretilemez (new Kayit(...) yazılamaz), çünkü
/// "kayıt" tek başına bir kavramdır; gerçekte hep belirli bir türü vardır:
/// hava kaydı, sayım kaydı, ilaçlama kaydı.
///
/// Bütün kayıtların ortak noktası: bir TARİHİ olması ve kendini ÖZETLEYEBİLMESİ.
/// Ortak olan tarih kontrolü burada BİR KEZ yazılır, alt sınıflar miras alır.
/// </summary>
public abstract class Kayit
{
    // KAPSÜLLEME: Alan private. Dışarıdan doğrudan değiştirilemez.
    private DateTime _tarih;

    // "protected" yapıcı: Sadece alt sınıflar (HavaKaydi vb.) çağırabilir.
    protected Kayit(DateTime tarih)
    {
        Tarih = tarih;
    }

    /// <summary>
    /// Kontrollü kapı: Gelecek tarihli kayıt kabul edilmez
    /// (henüz yaşanmamış bir gözlem deftere yazılamaz).
    /// Saat bilgisi atılır, sadece gün saklanır.
    /// </summary>
    public DateTime Tarih
    {
        get { return _tarih; }
        private set
        {
            if (value.Date > DateTime.Today)
            {
                throw new ArgumentException("Kayıt tarihi bugünden ileri bir tarih olamaz.");
            }
            _tarih = value.Date;
        }
    }

    /// <summary>Kaydın türü ("Hava", "Sayım", "İlaçlama"). Her alt sınıf kendisi söyler.</summary>
    public abstract string KayitTuru { get; }

    /// <summary>
    /// ABSTRACT METOT: Her kayıt türü kendini farklı özetler.
    /// Sezon defteri listelenirken "bu ne tür kayıt?" diye sorulmaz;
    /// sadece kayit.Ozet() çağrılır (POLİMORFİZM).
    /// </summary>
    public abstract string Ozet();
}
