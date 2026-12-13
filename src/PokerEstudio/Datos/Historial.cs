using System.Text.Json;

namespace PokerEstudio;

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
