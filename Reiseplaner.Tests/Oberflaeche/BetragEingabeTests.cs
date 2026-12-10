namespace Reiseplaner.Tests.Oberflaeche;

public class BetragEingabeTests
{
    [Theory]
    [InlineData("1500", 1500)]
    [InlineData("1500.50", 1500.50)]
    [InlineData("0.5", 0.5)]
    [InlineData(" 42 ", 42)]
    public void VersucheZuLesen_GueltigerBetrag_GibtTrueUndDenBetragZurueck(string eingabe, double erwartet)
    {
        // Act
        var gueltig = BetragEingabe.VersucheZuLesen(eingabe, out var betrag);

        // Assert
        Assert.True(gueltig);
        Assert.Equal((decimal)erwartet, betrag);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void VersucheZuLesen_LeeresFeld_ZaehltAlsNull(string? eingabe)
    {
        // Act
        var gueltig = BetragEingabe.VersucheZuLesen(eingabe, out var betrag);

        // Assert
        Assert.True(gueltig);
        Assert.Equal(0m, betrag);
    }

    [Theory]
    [InlineData("1500,50")]
    [InlineData("1'500")]
    [InlineData("-5")]
    [InlineData("abc")]
    [InlineData("12.5.3")]
    public void VersucheZuLesen_TypischeFehleingabe_GibtFalseZurueck(string eingabe)
    {
        // Act
        var gueltig = BetragEingabe.VersucheZuLesen(eingabe, out _);

        // Assert
        Assert.False(gueltig);
    }
}
