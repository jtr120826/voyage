using System.Globalization;

namespace Reiseplaner;

/// <summary>
/// Liest Geldbeträge aus Eingabefeldern. Erlaubt sind Ziffern und ein Punkt als Dezimaltrennzeichen,
/// ein leeres Feld zählt als 0.
/// </summary>
public static class BetragEingabe
{
    // Ohne Tausendertrennzeichen, sonst würde "1500,50" als 150050 gelesen. Ohne Vorzeichen, damit negative Beträge ungültig sind.
    private const NumberStyles ErlaubtesFormat =
        NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingWhite | NumberStyles.AllowTrailingWhite;

    /// <summary>
    /// Versucht, den Text als Betrag zu lesen.
    /// </summary>
    /// <returns>true, wenn der Text leer oder ein gültiger, nicht negativer Betrag ist.</returns>
    public static bool VersucheZuLesen(string? text, out decimal betrag)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            betrag = 0;
            return true;
        }

        return decimal.TryParse(text, ErlaubtesFormat, CultureInfo.InvariantCulture, out betrag);
    }
}
