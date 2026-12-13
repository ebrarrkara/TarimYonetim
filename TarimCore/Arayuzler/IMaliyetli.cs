namespace TarimCore.Arayuzler;

/// <summary>
/// Maliyeti hesaplanabilen nesnelerin arayüzü.
/// Şu an İlaçlama Kaydı uyguluyor; ileride Gübreleme, Sulama gibi yeni işlemler de
/// bu arayüzü uygularsa, toplam maliyet hesabı HİÇ DEĞİŞMEDEN onları da toplar.
/// Para için decimal kullanılır: double'daki küçük yuvarlama hataları parada kabul edilemez.
/// </summary>
public interface IMaliyetli
{
    decimal MaliyetHesapla();
}
