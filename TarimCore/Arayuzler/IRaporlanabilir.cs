namespace TarimCore.Arayuzler;

/// <summary>
/// Rapor verebilen nesnelerin arayüzü.
/// Bu arayüzü uygulayan her sınıf, kendini düz yazıyla özetler.
/// Parsel, İşletme ve Mücadele Kararı bu arayüzü uygular.
/// Faydası: Rapor hazırlayan kod "bu nesne ne?" diye sormaz; sadece RaporOlustur() der.
/// </summary>
public interface IRaporlanabilir
{
    string RaporOlustur();
}
