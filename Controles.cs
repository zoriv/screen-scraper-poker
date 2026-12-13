using System.Drawing.Drawing2D;

namespace PokerEstudio;

/// <summary>
/// Dibuja una carta (o un hueco vacío) con su valor y su palo.
/// Se usa tanto para los huecos de "tus cartas"/"mesa" como para el selector de 52 cartas.
/// </summary>
internal sealed class CartaVisual : Control
{
    private string? carta;
    private bool activa;
    private bool usada;
    private bool raton;

    public CartaVisual()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                 ControlStyles.ResizeRedraw | ControlStyles.UserPaint | ControlStyles.SupportsTransparentBackColor, true);
        Cursor = Cursors.Hand;
        BackColor = Color.Transparent;
    }

    /// <summary>Carta mostrada ("Ah", "Td"...) o null si es un hueco vacío.</summary>
    [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    public string? Carta
    {
        get => carta;
        set { carta = value; Invalidate(); }
    }

    /// <summary>Texto del hueco cuando está vacío (por ejemplo "Flop").</summary>
    [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    public string TextoVacio { get; set; } = string.Empty;

    /// <summary>Hueco seleccionado: la próxima carta elegida irá aquí.</summary>
    [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    public bool Activa
    {
        get => activa;
        set { activa = value; Invalidate(); }
    }

    /// <summary>En el selector: la carta ya está puesta en la mano o en la mesa.</summary>
    [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    public bool Usada
    {
        get => usada;
        set { usada = value; Cursor = value ? Cursors.Default : Cursors.Hand; Invalidate(); }
    }

    protected override void OnMouseEnter(EventArgs e) { raton = true; Invalidate(); base.OnMouseEnter(e); }
    protected override void OnMouseLeave(EventArgs e) { raton = false; Invalidate(); base.OnMouseLeave(e); }

    protected override void OnPaint(PaintEventArgs e)
    {
        var tema = Tema.Actual;
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

        var rect = new RectangleF(1.5f, 1.5f, Width - 3f, Height - 3f);
        var radio = Math.Max(4f, Math.Min(Width, Height) * 0.12f);
        using var forma = Redondeado(rect, radio);

        if (carta is null)
        {
            using var fondo = new SolidBrush(tema.Campo);
            g.FillPath(fondo, forma);
            using var borde = new Pen(activa ? tema.Acento : tema.Borde, activa ? 2.5f : 1.5f) { DashStyle = activa ? DashStyle.Solid : DashStyle.Dash };
            g.DrawPath(borde, forma);

            using var fuenteVacia = new Font(tema.Fuente, Math.Max(7f, Height * 0.11f));
            TextRenderer.DrawText(g, TextoVacio, fuenteVacia, Rectangle.Round(rect), tema.TextoSecundario,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.WordBreak);
            return;
        }

        var colorPalo = Cartas.EsRoja(carta) ? tema.PaloRojo : tema.PaloNegro;
        var fondoCarta = tema.CartaFondo;
        if (usada)
        {
            colorPalo = Color.FromArgb(70, colorPalo);
            fondoCarta = Color.FromArgb(90, fondoCarta);
        }
        else if (raton)
        {
            fondoCarta = Mezclar(fondoCarta, tema.Acento, 0.15);
        }

        using (var fondo = new SolidBrush(fondoCarta))
        {
            g.FillPath(fondo, forma);
        }

        using (var borde = new Pen(activa ? tema.Acento : Color.FromArgb(usada ? 40 : 110, tema.Borde), activa ? 2.5f : 1f))
        {
            g.DrawPath(borde, forma);
        }

        using var fuenteValor = new Font(tema.Fuente, Math.Max(7f, Height * 0.26f), FontStyle.Bold, GraphicsUnit.Pixel);
        using var fuentePalo = new Font("Segoe UI Symbol", Math.Max(8f, Height * 0.40f), FontStyle.Regular, GraphicsUnit.Pixel);
        using var pincel = new SolidBrush(colorPalo);

        g.DrawString(Cartas.ValorVisible(carta), fuenteValor, pincel, rect.X + Width * 0.08f, rect.Y + Height * 0.04f);

        var simbolo = Cartas.Simbolo(carta);
        var tam = g.MeasureString(simbolo, fuentePalo);
        g.DrawString(simbolo, fuentePalo, pincel, rect.Right - tam.Width - Width * 0.04f, rect.Bottom - tam.Height + Height * 0.02f);
    }

    private static Color Mezclar(Color a, Color b, double peso) => Color.FromArgb(
        (int)(a.R + (b.R - a.R) * peso),
        (int)(a.G + (b.G - a.G) * peso),
        (int)(a.B + (b.B - a.B) * peso));

    internal static GraphicsPath Redondeado(RectangleF r, float radio)
    {
        var d = radio * 2;
        var p = new GraphicsPath();
        p.AddArc(r.X, r.Y, d, d, 180, 90);
        p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
        p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
        p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
        p.CloseFigure();
        return p;
    }
}

/// <summary>
/// Barra horizontal con un porcentaje (ganar, empatar o perder).
/// </summary>
internal sealed class BarraProbabilidad : Control
{
    private double valor;

    public BarraProbabilidad()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                 ControlStyles.ResizeRedraw | ControlStyles.UserPaint, true);
        Height = 26;
    }

    [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    public string Titulo { get; set; } = string.Empty;
    [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    public Color ColorBarra { get; set; } = Color.SteelBlue;

    /// <summary>Valor entre 0 y 1, o NaN si aún no se ha calculado.</summary>
    [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    public double Valor
    {
        get => valor;
        set { valor = value; Invalidate(); }
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var tema = Tema.Actual;
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(Parent?.BackColor ?? tema.Panel);

        const int anchoTitulo = 80;
        const int anchoPorcentaje = 64;
        using var fuente = new Font(tema.Fuente, 9.75f);
        var alto = Height;

        TextRenderer.DrawText(g, Titulo, fuente, new Rectangle(0, 0, anchoTitulo, alto), tema.TextoSecundario,
            TextFormatFlags.VerticalCenter | TextFormatFlags.Left);

        var pista = new RectangleF(anchoTitulo, alto / 2f - 6, Math.Max(10, Width - anchoTitulo - anchoPorcentaje), 12);
        using (var forma = CartaVisual.Redondeado(pista, 6))
        using (var fondo = new SolidBrush(tema.Campo))
        {
            g.FillPath(fondo, forma);
        }

        var texto = "—";
        if (!double.IsNaN(valor))
        {
            var ancho = (float)(pista.Width * Math.Clamp(valor, 0, 1));
            if (ancho >= 2)
            {
                using var forma = CartaVisual.Redondeado(new RectangleF(pista.X, pista.Y, Math.Max(ancho, 12), pista.Height), 6);
                using var relleno = new SolidBrush(ColorBarra);
                g.FillPath(relleno, forma);
            }

            texto = valor.ToString("P1");
        }

        using var fuenteNegrita = new Font(tema.Fuente, 9.75f, FontStyle.Bold);
        TextRenderer.DrawText(g, texto, fuenteNegrita, new Rectangle(Width - anchoPorcentaje, 0, anchoPorcentaje, alto), tema.Texto,
            TextFormatFlags.VerticalCenter | TextFormatFlags.Right);
    }
}
