namespace PokerEstudio;

/// <summary>
/// Ventana principal: eliges tus cartas y las de la mesa, y la app calcula
/// tus probabilidades de Texas Hold'em contra varios rivales para estudiar manos.
/// </summary>
public partial class FormPrincipal : Form
{
    #region Campos

    private readonly CartaVisual[] huecosJugador = new CartaVisual[2];
    private readonly CartaVisual[] huecosMesa = new CartaVisual[5];
    private readonly Dictionary<string, CartaVisual> selector = new();

    private readonly NumericUpDown entradaRivales = new();
    private readonly TextBox entradaTexto = new();
    private readonly Button botonCalcular = new();
    private readonly Button botonLimpiar = new();
    private readonly Button botonAplicarTexto = new();
    private readonly Button botonAbrirImagen = new();
    private readonly Button botonQuitarImagen = new();
    private readonly Button botonBorrarHistorial = new();

    private readonly Label etiquetaResultado = new();
    private readonly Label etiquetaMano = new();
    private readonly Label etiquetaFase = new();
    private readonly Label etiquetaEstado = new();
    private readonly BarraProbabilidad barraGanar = new() { Titulo = "Ganar" };
    private readonly BarraProbabilidad barraEmpatar = new() { Titulo = "Empatar" };
    private readonly BarraProbabilidad barraPerder = new() { Titulo = "Perder" };

    private readonly PictureBox imagenReferencia = new();
    private readonly ListBox listaHistorial = new();

    private readonly List<ManoGuardada> historial;
    private CartaVisual? huecoActivo;
    private bool calculando;

    #endregion

    #region Constructor

    public FormPrincipal()
    {
        InitializeComponent();
        historial = Historial.Cargar();
        ConstruirInterfaz();
        RefrescarHistorial();
        MostrarResultadoVacio();
        ActivarHueco(huecosJugador[0]);
    }

    #endregion

    #region Interfaz

    private Tema T => Tema.Actual;

    private void ConstruirInterfaz()
    {
        BackColor = T.Fondo;
        ForeColor = T.Texto;
        Font = new Font(T.Fuente, 9.75f);

        var contenedor = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3,
            Padding = new Padding(20, 16, 20, 12),
            BackColor = T.Fondo,
        };
        contenedor.RowStyles.Add(new RowStyle(SizeType.Absolute, 64));
        contenedor.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        contenedor.RowStyles.Add(new RowStyle(SizeType.Absolute, 28));
        Controls.Add(contenedor);

        contenedor.Controls.Add(CrearCabecera(), 0, 0);

        var cuerpo = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, BackColor = T.Fondo, Margin = Padding.Empty };
        cuerpo.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 600));
        cuerpo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        cuerpo.Controls.Add(CrearPanelCartas(), 0, 0);
        cuerpo.Controls.Add(CrearPanelDerecho(), 1, 0);
        contenedor.Controls.Add(cuerpo, 0, 1);

        etiquetaEstado.Dock = DockStyle.Fill;
        etiquetaEstado.ForeColor = T.TextoSecundario;
        etiquetaEstado.TextAlign = ContentAlignment.MiddleLeft;
        etiquetaEstado.Text = "Elige tus 2 cartas y, si quieres, las de la mesa. Después pulsa Calcular.";
        contenedor.Controls.Add(etiquetaEstado, 0, 2);
    }

    private Control CrearCabecera()
    {
        var cabecera = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 2, BackColor = T.Fondo, Margin = Padding.Empty };
        cabecera.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));
        cabecera.RowStyles.Add(new RowStyle(SizeType.Absolute, 24));

        cabecera.Controls.Add(new Label
        {
            Text = "Estudio de póker",
            Font = new Font(T.Fuente, 17f, FontStyle.Bold),
            ForeColor = T.Texto,
            AutoSize = true,
            Margin = Padding.Empty,
        }, 0, 0);

        cabecera.Controls.Add(new Label
        {
            Text = "Calcula tus probabilidades en Texas Hold'em y repasa tus manos después de jugar.",
            ForeColor = T.TextoSecundario,
            AutoSize = true,
            Margin = Padding.Empty,
        }, 0, 1);

        return cabecera;
    }

    private Control CrearPanelCartas()
    {
        var panel = CrearPanel();
        panel.Margin = new Padding(0, 0, 12, 0);

        var tabla = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, BackColor = T.Panel };
        panel.Controls.Add(tabla);

        // Huecos: tus cartas + mesa
        var huecos = new TableLayoutPanel { AutoSize = true, ColumnCount = 2, BackColor = T.Panel, Margin = new Padding(0, 0, 0, 12) };
        huecos.Controls.Add(CrearGrupoHuecos("Tus cartas", huecosJugador, new[] { "Carta 1", "Carta 2" }), 0, 0);
        huecos.Controls.Add(CrearGrupoHuecos("Mesa", huecosMesa, new[] { "Flop", "Flop", "Flop", "Turn", "River" }), 1, 0);
        tabla.Controls.Add(huecos);

        tabla.Controls.Add(CrearSubtitulo("Elige una carta", "Haz clic en un hueco para cambiar o quitar su carta."));
        tabla.Controls.Add(CrearSelector());

        // Escribir cartas a mano
        tabla.Controls.Add(CrearSubtitulo("O escríbelas", "Primero tus 2 cartas y luego la mesa. Ejemplo: Ah Kd 7s 8s 9d"));
        var filaTexto = new TableLayoutPanel { AutoSize = true, ColumnCount = 2, BackColor = T.Panel, Margin = new Padding(0, 0, 0, 14), Width = 560 };
        filaTexto.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 440));
        filaTexto.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120));
        EstilizarCajaTexto(entradaTexto);
        entradaTexto.Width = 430;
        entradaTexto.PlaceholderText = "Ah Kd 7s 8s 9d";
        entradaTexto.KeyDown += (_, e) =>
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                AplicarTexto();
            }
        };
        EstilizarBoton(botonAplicarTexto, "Aplicar", T.Secundario, T.TextoSobreSecundario);
        botonAplicarTexto.Width = 110;
        botonAplicarTexto.Click += (_, _) => AplicarTexto();
        filaTexto.Controls.Add(entradaTexto, 0, 0);
        filaTexto.Controls.Add(botonAplicarTexto, 1, 0);
        tabla.Controls.Add(filaTexto);

        // Rivales y acciones
        var acciones = new FlowLayoutPanel { AutoSize = true, BackColor = T.Panel, WrapContents = false, Margin = Padding.Empty };
        acciones.Controls.Add(new Label { Text = "Rivales:", AutoSize = true, ForeColor = T.Texto, Margin = new Padding(0, 10, 8, 0) });
        entradaRivales.Minimum = 1;
        entradaRivales.Maximum = 9;
        entradaRivales.Value = 1;
        entradaRivales.Width = 60;
        entradaRivales.BackColor = T.Campo;
        entradaRivales.ForeColor = T.Texto;
        entradaRivales.BorderStyle = BorderStyle.FixedSingle;
        entradaRivales.Margin = new Padding(0, 7, 24, 0);
        acciones.Controls.Add(entradaRivales);

        EstilizarBoton(botonLimpiar, "Limpiar", T.Secundario, T.TextoSobreSecundario);
        botonLimpiar.Click += (_, _) => Limpiar();
        acciones.Controls.Add(botonLimpiar);

        EstilizarBoton(botonCalcular, "Calcular", T.Acento, T.TextoSobreAcento);
        botonCalcular.Width = 160;
        botonCalcular.Click += async (_, _) => await CalcularAsync();
        acciones.Controls.Add(botonCalcular);
        tabla.Controls.Add(acciones);

        AcceptButton = botonCalcular;
        return panel;
    }

    private Control CrearGrupoHuecos(string titulo, CartaVisual[] huecos, string[] textos)
    {
        var grupo = new TableLayoutPanel { AutoSize = true, RowCount = 2, BackColor = T.Panel, Margin = new Padding(0, 0, 24, 0) };
        grupo.Controls.Add(new Label { Text = titulo, AutoSize = true, ForeColor = T.Texto, Font = new Font(T.Fuente, 10.5f, FontStyle.Bold), Margin = new Padding(0, 0, 0, 6) }, 0, 0);

        var fila = new FlowLayoutPanel { AutoSize = true, WrapContents = false, BackColor = T.Panel, Margin = Padding.Empty };
        for (var i = 0; i < huecos.Length; i++)
        {
            var hueco = new CartaVisual { Size = new Size(62, 86), TextoVacio = textos[i], Margin = new Padding(0, 0, 6, 0) };
            hueco.Click += (_, _) => HuecoClic(hueco);
            huecos[i] = hueco;
            fila.Controls.Add(hueco);
        }

        grupo.Controls.Add(fila, 0, 1);
        return grupo;
    }

    private Control CrearSelector()
    {
        var rejilla = new TableLayoutPanel
        {
            AutoSize = true,
            ColumnCount = 13,
            RowCount = 4,
            BackColor = T.Panel,
            Margin = new Padding(0, 0, 0, 14),
        };

        var ayuda = new ToolTip();
        var indice = 0;
        foreach (var carta in Cartas.BarajaCompleta())
        {
            var vista = new CartaVisual { Carta = carta, Size = new Size(39, 54), Margin = new Padding(0, 0, 4, 4) };
            vista.Click += (_, _) => CartaElegida(carta);
            ayuda.SetToolTip(vista, Cartas.Nombre(carta));
            selector[carta] = vista;
            rejilla.Controls.Add(vista, indice % 13, indice / 13);
            indice++;
        }

        return rejilla;
    }

    private Control CrearPanelDerecho()
    {
        var derecho = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 3, BackColor = T.Fondo, Margin = Padding.Empty };
        derecho.RowStyles.Add(new RowStyle(SizeType.Absolute, 228));
        derecho.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        derecho.RowStyles.Add(new RowStyle(SizeType.Absolute, 200));

        // Resultado
        var resultado = CrearPanel();
        resultado.Margin = new Padding(0, 0, 0, 12);
        var tablaResultado = new TableLayoutPanel { Dock = DockStyle.Fill, BackColor = T.Panel, RowCount = 6 };
        etiquetaFase.AutoSize = true;
        etiquetaFase.ForeColor = T.TextoSecundario;
        etiquetaResultado.AutoSize = true;
        etiquetaResultado.Font = new Font(T.Fuente, 22f, FontStyle.Bold);
        etiquetaResultado.ForeColor = T.Texto;
        etiquetaMano.AutoSize = true;
        etiquetaMano.ForeColor = T.Texto;
        etiquetaMano.Margin = new Padding(3, 0, 3, 10);
        barraGanar.ColorBarra = T.Ganar;
        barraEmpatar.ColorBarra = T.Empatar;
        barraPerder.ColorBarra = T.Perder;
        foreach (var barra in new[] { barraGanar, barraEmpatar, barraPerder })
        {
            barra.Dock = DockStyle.Top;
            barra.BackColor = T.Panel;
        }

        tablaResultado.Controls.Add(etiquetaFase);
        tablaResultado.Controls.Add(etiquetaResultado);
        tablaResultado.Controls.Add(etiquetaMano);
        tablaResultado.Controls.Add(barraGanar);
        tablaResultado.Controls.Add(barraEmpatar);
        tablaResultado.Controls.Add(barraPerder);
        resultado.Controls.Add(tablaResultado);
        derecho.Controls.Add(resultado, 0, 0);

        // Imagen de referencia
        var referencia = CrearPanel();
        referencia.Margin = new Padding(0, 0, 0, 12);
        var tablaReferencia = new TableLayoutPanel { Dock = DockStyle.Fill, BackColor = T.Panel, RowCount = 2 };
        tablaReferencia.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));
        tablaReferencia.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        var cabeceraReferencia = new FlowLayoutPanel { Dock = DockStyle.Fill, BackColor = T.Panel, WrapContents = false, Margin = Padding.Empty };
        cabeceraReferencia.Controls.Add(new Label { Text = "Imagen de referencia", AutoSize = true, ForeColor = T.Texto, Font = new Font(T.Fuente, 10.5f, FontStyle.Bold), Margin = new Padding(0, 10, 16, 0) });
        EstilizarBoton(botonAbrirImagen, "Abrir captura…", T.Secundario, T.TextoSobreSecundario);
        botonAbrirImagen.Width = 140;
        botonAbrirImagen.Click += (_, _) => AbrirImagen();
        EstilizarBoton(botonQuitarImagen, "Quitar", T.Secundario, T.TextoSobreSecundario);
        botonQuitarImagen.Width = 90;
        botonQuitarImagen.Click += (_, _) => QuitarImagen();
        cabeceraReferencia.Controls.Add(botonAbrirImagen);
        cabeceraReferencia.Controls.Add(botonQuitarImagen);
        tablaReferencia.Controls.Add(cabeceraReferencia, 0, 0);

        imagenReferencia.Dock = DockStyle.Fill;
        imagenReferencia.SizeMode = PictureBoxSizeMode.Zoom;
        imagenReferencia.BackColor = T.Campo;
        imagenReferencia.Paint += (_, e) =>
        {
            if (imagenReferencia.Image is null)
            {
                TextRenderer.DrawText(e.Graphics, "Abre una captura guardada de una mano para tenerla a la vista\nmientras marcas las cartas.",
                    Font, imagenReferencia.ClientRectangle, T.TextoSecundario,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.WordBreak);
            }
        };
        tablaReferencia.Controls.Add(imagenReferencia, 0, 1);
        referencia.Controls.Add(tablaReferencia);
        derecho.Controls.Add(referencia, 0, 1);

        // Historial
        var panelHistorial = CrearPanel();
        var tablaHistorial = new TableLayoutPanel { Dock = DockStyle.Fill, BackColor = T.Panel, RowCount = 2 };
        tablaHistorial.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));
        tablaHistorial.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        var cabeceraHistorial = new FlowLayoutPanel { Dock = DockStyle.Fill, BackColor = T.Panel, WrapContents = false, Margin = Padding.Empty };
        cabeceraHistorial.Controls.Add(new Label { Text = "Historial", AutoSize = true, ForeColor = T.Texto, Font = new Font(T.Fuente, 10.5f, FontStyle.Bold), Margin = new Padding(0, 10, 16, 0) });
        cabeceraHistorial.Controls.Add(new Label { Text = "Doble clic para volver a cargar una mano.", AutoSize = true, ForeColor = T.TextoSecundario, Margin = new Padding(0, 11, 16, 0) });
        EstilizarBoton(botonBorrarHistorial, "Borrar", T.Secundario, T.TextoSobreSecundario);
        botonBorrarHistorial.Width = 90;
        botonBorrarHistorial.Click += (_, _) => BorrarHistorial();
        cabeceraHistorial.Controls.Add(botonBorrarHistorial);
        tablaHistorial.Controls.Add(cabeceraHistorial, 0, 0);

        listaHistorial.Dock = DockStyle.Fill;
        listaHistorial.BackColor = T.Campo;
        listaHistorial.ForeColor = T.Texto;
        listaHistorial.BorderStyle = BorderStyle.None;
        listaHistorial.IntegralHeight = false;
        listaHistorial.DoubleClick += (_, _) => CargarDesdeHistorial();
        tablaHistorial.Controls.Add(listaHistorial, 0, 1);
        panelHistorial.Controls.Add(tablaHistorial);
        derecho.Controls.Add(panelHistorial, 0, 2);

        return derecho;
    }

    private Panel CrearPanel() => new()
    {
        Dock = DockStyle.Fill,
        BackColor = T.Panel,
        Padding = new Padding(16, 12, 16, 12),
    };

    private Control CrearSubtitulo(string titulo, string ayuda)
    {
        var fila = new FlowLayoutPanel { AutoSize = true, BackColor = T.Panel, WrapContents = false, Margin = new Padding(0, 0, 0, 6) };
        fila.Controls.Add(new Label { Text = titulo, AutoSize = true, ForeColor = T.Texto, Font = new Font(T.Fuente, 10.5f, FontStyle.Bold), Margin = new Padding(0, 0, 10, 0) });
        fila.Controls.Add(new Label { Text = ayuda, AutoSize = true, ForeColor = T.TextoSecundario, Margin = new Padding(0, 2, 0, 0) });
        return fila;
    }

    private void EstilizarBoton(Button boton, string texto, Color fondo, Color colorTexto)
    {
        boton.Text = texto;
        boton.FlatStyle = FlatStyle.Flat;
        boton.FlatAppearance.BorderSize = 0;
        boton.FlatAppearance.MouseOverBackColor = ControlPaint.Light(fondo, 0.15f);
        boton.FlatAppearance.MouseDownBackColor = ControlPaint.Dark(fondo, 0.05f);
        boton.BackColor = fondo;
        boton.ForeColor = colorTexto;
        boton.Font = new Font(T.Fuente, 9.75f, FontStyle.Bold);
        boton.Height = 36;
        boton.Width = 110;
        boton.Cursor = Cursors.Hand;
        boton.Margin = new Padding(0, 0, 8, 0);
    }

    private void EstilizarCajaTexto(TextBox caja)
    {
        caja.BackColor = T.Campo;
        caja.ForeColor = T.Texto;
        caja.BorderStyle = BorderStyle.FixedSingle;
        caja.Font = new Font(T.Fuente, 11f);
        caja.Margin = new Padding(0, 4, 8, 0);
    }

    #endregion

    #region Selección de cartas

    private IEnumerable<CartaVisual> TodosLosHuecos => huecosJugador.Concat(huecosMesa);

    private void ActivarHueco(CartaVisual? hueco)
    {
        foreach (var h in TodosLosHuecos)
        {
            h.Activa = h == hueco;
        }

        huecoActivo = hueco;
    }

    private void HuecoClic(CartaVisual hueco)
    {
        if (hueco.Carta is not null)
        {
            hueco.Carta = null;
            ActualizarSelector();
        }

        ActivarHueco(hueco);
    }

    private void CartaElegida(string carta)
    {
        if (selector[carta].Usada)
        {
            return;
        }

        var destino = huecoActivo ?? TodosLosHuecos.FirstOrDefault(h => h.Carta is null);
        if (destino is null)
        {
            MostrarEstado("Ya están todas las cartas puestas. Haz clic en un hueco para cambiar una.");
            return;
        }

        destino.Carta = carta;
        ActualizarSelector();
        ActivarHueco(TodosLosHuecos.FirstOrDefault(h => h.Carta is null));
    }

    private void ActualizarSelector()
    {
        var usadas = TodosLosHuecos.Where(h => h.Carta is not null).Select(h => h.Carta!).ToHashSet();
        foreach (var (carta, vista) in selector)
        {
            vista.Usada = usadas.Contains(carta);
        }
    }

    private void PonerCartas(IReadOnlyList<string> jugador, IReadOnlyList<string> mesa)
    {
        for (var i = 0; i < huecosJugador.Length; i++)
        {
            huecosJugador[i].Carta = i < jugador.Count ? jugador[i] : null;
        }

        for (var i = 0; i < huecosMesa.Length; i++)
        {
            huecosMesa[i].Carta = i < mesa.Count ? mesa[i] : null;
        }

        ActualizarSelector();
        ActivarHueco(TodosLosHuecos.FirstOrDefault(h => h.Carta is null));
    }

    private void AplicarTexto()
    {
        try
        {
            var cartas = Cartas.Parsear(entradaTexto.Text);
            if (cartas.Count < 2)
            {
                throw new ArgumentException("Escribe al menos tus 2 cartas. Ejemplo: Ah Kd");
            }

            if (cartas.Count > 7)
            {
                throw new ArgumentException("Como mucho 7 cartas: tus 2 y las 5 de la mesa.");
            }

            var repetida = cartas.GroupBy(c => c).FirstOrDefault(g => g.Count() > 1);
            if (repetida is not null)
            {
                throw new ArgumentException($"La carta {Cartas.Nombre(repetida.Key)} está repetida.");
            }

            PonerCartas(cartas.Take(2).ToList(), cartas.Skip(2).ToList());
            MostrarEstado("Cartas aplicadas. Pulsa Calcular.");
        }
        catch (ArgumentException ex)
        {
            MostrarEstado(ex.Message, error: true);
        }
    }

    private void Limpiar()
    {
        PonerCartas(Array.Empty<string>(), Array.Empty<string>());
        entradaTexto.Clear();
        MostrarResultadoVacio();
        MostrarEstado("Listo para una mano nueva.");
    }

    #endregion

    #region Cálculo

    private async Task CalcularAsync()
    {
        if (calculando)
        {
            return;
        }

        var jugador = huecosJugador.Where(h => h.Carta is not null).Select(h => h.Carta!).ToList();
        var mesa = huecosMesa.Where(h => h.Carta is not null).Select(h => h.Carta!).ToList();
        var rivales = (int)entradaRivales.Value;

        if (jugador.Count != 2)
        {
            MostrarEstado("Elige tus 2 cartas antes de calcular.", error: true);
            return;
        }

        if (mesa.Count is 1 or 2)
        {
            MostrarEstado("La mesa debe tener 0, 3, 4 o 5 cartas (antes del flop, flop, turn o river).", error: true);
            return;
        }

        calculando = true;
        botonCalcular.Enabled = false;
        botonCalcular.Text = "Calculando…";
        MostrarEstado("Simulando miles de manos…");

        try
        {
            var resultado = await Task.Run(() =>
                CalculadoraProbabilidades.Calcular(string.Join(" ", jugador), string.Join(" ", mesa), rivales));

            var mano = new ManoGuardada(DateTime.Now, jugador, mesa, rivales,
                resultado.ProbabilidadGanar, resultado.ProbabilidadEmpatar, resultado.ProbabilidadPerder,
                resultado.DescripcionMano);

            MostrarResultado(mano);
            historial.Insert(0, mano);
            Historial.Guardar(historial);
            RefrescarHistorial();
            MostrarEstado("Cálculo hecho con 12.000 manos simuladas. Guardado en el historial.");
        }
        catch (ArgumentException ex)
        {
            MostrarEstado(ex.Message, error: true);
        }
        finally
        {
            calculando = false;
            botonCalcular.Enabled = true;
            botonCalcular.Text = "Calcular";
        }
    }

    private static string NombreFase(int cartasMesa) => cartasMesa switch
    {
        0 => "Antes del flop",
        3 => "Flop",
        4 => "Turn",
        _ => "River",
    };

    private void MostrarResultado(ManoGuardada mano)
    {
        etiquetaFase.Text = $"{NombreFase(mano.Mesa.Count)} · contra {mano.Rivales} {(mano.Rivales == 1 ? "rival" : "rivales")}";
        etiquetaResultado.Text = $"Ganas el {mano.Ganar:P1}";
        etiquetaMano.Text = $"Tu mano ahora: {mano.Mano}";
        barraGanar.Valor = mano.Ganar;
        barraEmpatar.Valor = mano.Empatar;
        barraPerder.Valor = mano.Perder;
    }

    private void MostrarResultadoVacio()
    {
        etiquetaFase.Text = "Resultado";
        etiquetaResultado.Text = "Sin calcular";
        etiquetaMano.Text = "Elige tus cartas y pulsa Calcular.";
        barraGanar.Valor = double.NaN;
        barraEmpatar.Valor = double.NaN;
        barraPerder.Valor = double.NaN;
    }

    private void MostrarEstado(string texto, bool error = false)
    {
        etiquetaEstado.Text = texto;
        etiquetaEstado.ForeColor = error ? T.Perder : T.TextoSecundario;
    }

    #endregion

    #region Historial

    private void RefrescarHistorial()
    {
        listaHistorial.BeginUpdate();
        listaHistorial.Items.Clear();
        foreach (var mano in historial)
        {
            listaHistorial.Items.Add(mano);
        }
        listaHistorial.EndUpdate();
    }

    private void CargarDesdeHistorial()
    {
        if (listaHistorial.SelectedItem is not ManoGuardada mano)
        {
            return;
        }

        PonerCartas(mano.Jugador, mano.Mesa);
        entradaRivales.Value = Math.Clamp(mano.Rivales, 1, 9);
        MostrarResultado(mano);
        MostrarEstado($"Mano del {mano.Fecha:dd/MM/yyyy HH:mm} cargada.");
    }

    private void BorrarHistorial()
    {
        if (historial.Count == 0)
        {
            return;
        }

        var respuesta = MessageBox.Show(this, "¿Borrar todas las manos del historial? No se puede deshacer.",
            "Borrar historial", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);
        if (respuesta != DialogResult.Yes)
        {
            return;
        }

        historial.Clear();
        Historial.Guardar(historial);
        RefrescarHistorial();
        MostrarEstado("Historial borrado.");
    }

    #endregion

    #region Imagen de referencia

    private void AbrirImagen()
    {
        using var dialogo = new OpenFileDialog
        {
            Title = "Abrir captura de una mano",
            Filter = "Imágenes|*.png;*.jpg;*.jpeg;*.bmp;*.gif|Todos los archivos|*.*",
            InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyPictures),
        };

        if (dialogo.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        try
        {
            // Se copia en memoria para no dejar el archivo bloqueado.
            using var original = Image.FromFile(dialogo.FileName);
            var copia = new Bitmap(original);
            imagenReferencia.Image?.Dispose();
            imagenReferencia.Image = copia;
            MostrarEstado($"Imagen abierta: {Path.GetFileName(dialogo.FileName)}. Marca las cartas que ves en ella.");
        }
        catch (Exception ex) when (ex is OutOfMemoryException or IOException or ArgumentException)
        {
            MostrarEstado("No se pudo abrir esa imagen.", error: true);
        }
    }

    private void QuitarImagen()
    {
        imagenReferencia.Image?.Dispose();
        imagenReferencia.Image = null;
    }

    #endregion
}
