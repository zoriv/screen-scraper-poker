using System.Drawing.Drawing2D;

namespace PokerEstudio;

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
