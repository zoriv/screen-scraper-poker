using System.Text.Json;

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

/// <summary>
/// Guarda las últimas manos analizadas en %APPDATA%\PokerEstudio\historial.json.
/// </summary>
internal static class Historial
{
    private const int Maximo = 100;

    private static readonly string Ruta = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "PokerEstudio", "historial.json");

    public static List<ManoGuardada> Cargar()
    {
        try
        {
            if (File.Exists(Ruta))
            {
                return JsonSerializer.Deserialize<List<ManoGuardada>>(File.ReadAllText(Ruta)) ?? new();
            }
        }
        catch (Exception)
        {
            // Si el archivo está dañado se empieza con un historial vacío.
        }

        return new();
    }

    public static void Guardar(List<ManoGuardada> manos)
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(Ruta)!);
            var ultimas = manos.Take(Maximo).ToList();
            File.WriteAllText(Ruta, JsonSerializer.Serialize(ultimas, new JsonSerializerOptions { WriteIndented = true }));
        }
        catch (Exception)
        {
            // No poder guardar el historial no debe cerrar la aplicación.
        }
    }
}
