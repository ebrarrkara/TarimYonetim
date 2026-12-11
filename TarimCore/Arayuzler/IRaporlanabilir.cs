namespace TarimCore.Arayuzler;

/// <summary>
/// "Rapor verebilir" yetenek belgesi (ehliyet gibi düşün).
/// Bu arayüzü uygulayan her sınıf, kendini düz yazıyla özetleyebileceğine söz verir.
/// Parsel, İşletme ve Mücadele Kararı bu belgeye sahiptir.
/// Faydası: Rapor hazırlayan kod "bu nesne ne?" diye sormaz; sadece RaporOlustur() der.
/// </summary>
public interface IRaporlanabilir
{
    string RaporOlustur();
}
