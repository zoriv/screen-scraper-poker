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

internal static class Temas
{
    public static readonly Tema Oscuro = new(
        Nombre: "Oscuro",
        Fondo: Color.FromArgb(32, 32, 32),
        Panel: Color.FromArgb(45, 45, 48),
        Campo: Color.FromArgb(63, 63, 70),
        Texto: Color.FromArgb(241, 241, 241),
        TextoSecundario: Color.FromArgb(181, 181, 186),
        Acento: Color.FromArgb(0, 122, 204),
        TextoSobreAcento: Color.White,
        Secundario: Color.FromArgb(63, 63, 70),
        TextoSobreSecundario: Color.FromArgb(241, 241, 241),
        Borde: Color.FromArgb(84, 84, 88),
        Ganar: Color.FromArgb(46, 160, 67),
        Empatar: Color.FromArgb(210, 153, 34),
        Perder: Color.FromArgb(231, 72, 86),
        CartaFondo: Color.White,
        PaloRojo: Color.FromArgb(200, 30, 45),
        PaloNegro: Color.FromArgb(25, 25, 25),
        Fuente: "Segoe UI");

    /// <summary>Verde de mesa de casino con detalles dorados.</summary>
    public static readonly Tema TapeteVerde = new(
        Nombre: "Tapete verde",
        Fondo: Color.FromArgb(11, 61, 42),
        Panel: Color.FromArgb(15, 90, 60),
        Campo: Color.FromArgb(11, 74, 49),
        Texto: Color.FromArgb(244, 241, 228),
        TextoSecundario: Color.FromArgb(185, 211, 195),
        Acento: Color.FromArgb(212, 175, 55),
        TextoSobreAcento: Color.FromArgb(30, 26, 10),
        Secundario: Color.FromArgb(11, 74, 49),
        TextoSobreSecundario: Color.FromArgb(244, 241, 228),
        Borde: Color.FromArgb(46, 122, 85),
        Ganar: Color.FromArgb(126, 217, 87),
        Empatar: Color.FromArgb(224, 184, 79),
        Perder: Color.FromArgb(229, 101, 75),
        CartaFondo: Color.FromArgb(255, 253, 245),
        PaloRojo: Color.FromArgb(200, 30, 45),
        PaloNegro: Color.FromArgb(25, 25, 25),
        Fuente: "Segoe UI");
}
