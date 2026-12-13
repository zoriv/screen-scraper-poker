namespace PokerEstudio;

/// <summary>
/// Colores y fuente de la interfaz. Cambiando el tema activo cambia todo el aspecto de la app.
/// </summary>
internal sealed record Tema(
    string Nombre,
    Color Fondo,
    Color Panel,
    Color Campo,
    Color Texto,
    Color TextoSecundario,
    Color Acento,
    Color TextoSobreAcento,
    Color Secundario,
    Color TextoSobreSecundario,
    Color Borde,
    Color Ganar,
    Color Empatar,
    Color Perder,
    Color CartaFondo,
    Color PaloRojo,
    Color PaloNegro,
    string Fuente)
{
    public static Tema Actual { get; set; } = Temas.TapeteVerde;
}
