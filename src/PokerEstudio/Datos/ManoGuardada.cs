namespace PokerEstudio;

/// <summary>
/// Una mano analizada, para poder repasarla más tarde.
/// </summary>
internal sealed record ManoGuardada(
    DateTime Fecha,
    List<string> Jugador,
    List<string> Mesa,
    int Rivales,
    double Ganar,
    double Empatar,
    double Perder,
    string Mano)
{
    public override string ToString()
    {
        var mesa = Mesa.Count == 0 ? "sin mesa" : string.Join(" ", Mesa);
        return $"{Fecha:dd/MM HH:mm}   {string.Join(" ", Jugador)}  |  {mesa}   ·   {Rivales} riv.   ·   gana {Ganar:P1}";
    }
}
