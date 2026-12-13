namespace PokerEstudio;

/// <summary>
/// Calcula probabilidades de Texas Hold'em simulando miles de manos (método de Montecarlo).
/// </summary>
internal static class CalculadoraProbabilidades
{
    private const int Simulaciones = 12000;

    public static ResultadoProbabilidades Calcular(string cartasJugadorTexto, string cartasMesaTexto, int rivales)
    {
        var cartasJugador = ParsearCartas(cartasJugadorTexto).ToList();
        var cartasMesa = ParsearCartas(cartasMesaTexto).ToList();

        if (cartasJugador.Count != 2)
        {
            throw new ArgumentException("Escribe exactamente 2 cartas tuyas. Ejemplo: Ah Kh");
        }

        if (cartasMesa.Count > 5)
        {
            throw new ArgumentException("La mesa no puede tener más de 5 cartas.");
        }

        if (cartasMesa.Count is 1 or 2)
        {
            throw new ArgumentException("La mesa debe tener 0, 3, 4 o 5 cartas (antes del flop, flop, turn o river).");
        }

        rivales = Math.Clamp(rivales, 1, 9);

        var conocidas = cartasJugador.Concat(cartasMesa).ToList();
        if (conocidas.Distinct().Count() != conocidas.Count)
        {
            throw new ArgumentException("Hay cartas repetidas. Revisa tus cartas y la mesa.");
        }

        var barajaBase = CrearBaraja().Except(conocidas).ToList();
        var ganadas = 0;
        var empatadas = 0;
        var perdidas = 0;
        var random = new Random();

        for (var i = 0; i < Simulaciones; i++)
        {
            var baraja = barajaBase.ToList();
            Mezclar(baraja, random);

            var mesa = cartasMesa.ToList();
            while (mesa.Count < 5)
            {
                mesa.Add(Robar(baraja));
            }

            var manoJugador = Evaluar(cartasJugador.Concat(mesa));
            var mejorRival = default(ValorMano);
            for (var rival = 0; rival < rivales; rival++)
            {
                var cartasRival = new[] { Robar(baraja), Robar(baraja) };
                var manoRival = Evaluar(cartasRival.Concat(mesa));
                var comparacion = manoRival.CompareTo(mejorRival);

                if (rival == 0 || comparacion > 0)
                {
                    mejorRival = manoRival;
                }
            }

            var contraMejor = manoJugador.CompareTo(mejorRival);
            if (contraMejor > 0)
            {
                ganadas++;
            }
            else if (contraMejor == 0)
            {
                empatadas++;
            }
            else
            {
                perdidas++;
            }
        }

        var manoActual = cartasMesa.Count >= 3
            ? Evaluar(cartasJugador.Concat(cartasMesa))
            : Evaluar(cartasJugador);

        var total = ganadas + empatadas + perdidas;
        return new ResultadoProbabilidades(
            total == 0 ? 0 : (double)ganadas / total,
            total == 0 ? 0 : (double)perdidas / total,
            total == 0 ? 0 : (double)empatadas / total,
            Describir(manoActual.Categoria));
    }

    private static IEnumerable<Carta> ParsearCartas(string texto)
    {
        var partes = texto.Split(new[] { ' ', ',', ';', '-', '/', '|' }, StringSplitOptions.RemoveEmptyEntries);

        foreach (var parteOriginal in partes)
        {
            var parte = parteOriginal.Trim();
            if (parte.Length < 2 || parte.Length > 3)
            {
                throw new ArgumentException($"Carta no válida: {parteOriginal}");
            }

            var paloTexto = char.ToUpperInvariant(parte[^1]);
            var valorTexto = parte[..^1].ToUpperInvariant();

            var valor = valorTexto switch
            {
                "2" => 2,
                "3" => 3,
                "4" => 4,
                "5" => 5,
                "6" => 6,
                "7" => 7,
                "8" => 8,
                "9" => 9,
                "10" or "T" => 10,
                "J" => 11,
                "Q" => 12,
                "K" => 13,
                "A" => 14,
                _ => throw new ArgumentException($"Valor no válido: {parteOriginal}")
            };

            var palo = paloTexto switch
            {
                'H' => Palo.Corazones,
                'D' => Palo.Diamantes,
                'S' or 'P' => Palo.Picas,
                'C' or 'T' => Palo.Treboles,
                _ => throw new ArgumentException($"Palo no válido: {parteOriginal}. Usa h, d, s o c.")
            };

            yield return new Carta(valor, palo);
        }
    }

    private static List<Carta> CrearBaraja()
    {
        var baraja = new List<Carta>(52);
        foreach (Palo palo in Enum.GetValues(typeof(Palo)))
        {
            for (var valor = 2; valor <= 14; valor++)
            {
                baraja.Add(new Carta(valor, palo));
            }
        }

        return baraja;
    }

    private static void Mezclar(List<Carta> cartas, Random random)
    {
        for (var i = cartas.Count - 1; i > 0; i--)
        {
            var j = random.Next(i + 1);
            (cartas[i], cartas[j]) = (cartas[j], cartas[i]);
        }
    }

    private static Carta Robar(List<Carta> baraja)
    {
        var carta = baraja[^1];
        baraja.RemoveAt(baraja.Count - 1);
        return carta;
    }

    private static ValorMano Evaluar(IEnumerable<Carta> cartas)
    {
        var lista = cartas.ToList();
        if (lista.Count < 2)
        {
            return default;
        }

        if (lista.Count < 5)
        {
            // Antes del flop solo hay 2 cartas: puede ser pareja o carta alta.
            var valores = lista.Select(carta => carta.Valor).OrderDescending().ToArray();
            var esPareja = valores.Distinct().Count() < valores.Length;
            return new ValorMano(esPareja ? 1 : 0, valores);
        }

        var mejor = default(ValorMano);
        for (var a = 0; a < lista.Count - 4; a++)
        for (var b = a + 1; b < lista.Count - 3; b++)
        for (var c = b + 1; c < lista.Count - 2; c++)
        for (var d = c + 1; d < lista.Count - 1; d++)
        for (var e = d + 1; e < lista.Count; e++)
        {
            var mano = EvaluarCinco(new[] { lista[a], lista[b], lista[c], lista[d], lista[e] });
            if (mano.CompareTo(mejor) > 0)
            {
                mejor = mano;
            }
        }

        return mejor;
    }

    private static ValorMano EvaluarCinco(IReadOnlyCollection<Carta> cartas)
    {
        var valores = cartas.Select(carta => carta.Valor).OrderDescending().ToArray();
        var grupos = valores
            .GroupBy(valor => valor)
            .Select(grupo => new { Valor = grupo.Key, Cantidad = grupo.Count() })
            .OrderByDescending(grupo => grupo.Cantidad)
            .ThenByDescending(grupo => grupo.Valor)
            .ToList();

        var mismoPalo = cartas.Select(carta => carta.Palo).Distinct().Count() == 1;
        var escaleraAlta = ObtenerCartaAltaEscalera(valores);

        if (mismoPalo && escaleraAlta > 0)
        {
            return new ValorMano(8, new[] { escaleraAlta });
        }

        if (grupos[0].Cantidad == 4)
        {
            return new ValorMano(7, new[] { grupos[0].Valor, grupos[1].Valor });
        }

        if (grupos[0].Cantidad == 3 && grupos[1].Cantidad == 2)
        {
            return new ValorMano(6, new[] { grupos[0].Valor, grupos[1].Valor });
        }

        if (mismoPalo)
        {
            return new ValorMano(5, valores);
        }

        if (escaleraAlta > 0)
        {
            return new ValorMano(4, new[] { escaleraAlta });
        }

        if (grupos[0].Cantidad == 3)
        {
            return new ValorMano(3, grupos.SelectMany(grupo => Enumerable.Repeat(grupo.Valor, grupo.Cantidad)).ToArray());
        }

        if (grupos[0].Cantidad == 2 && grupos[1].Cantidad == 2)
        {
            return new ValorMano(2, grupos.SelectMany(grupo => Enumerable.Repeat(grupo.Valor, grupo.Cantidad)).ToArray());
        }

        if (grupos[0].Cantidad == 2)
        {
            return new ValorMano(1, grupos.SelectMany(grupo => Enumerable.Repeat(grupo.Valor, grupo.Cantidad)).ToArray());
        }

        return new ValorMano(0, valores);
    }

    private static int ObtenerCartaAltaEscalera(IEnumerable<int> valores)
    {
        var unicos = valores.Distinct().OrderDescending().ToList();
        if (unicos.Contains(14))
        {
            unicos.Add(1);
        }

        for (var i = 0; i <= unicos.Count - 5; i++)
        {
            if (unicos[i] - 1 == unicos[i + 1]
                && unicos[i + 1] - 1 == unicos[i + 2]
                && unicos[i + 2] - 1 == unicos[i + 3]
                && unicos[i + 3] - 1 == unicos[i + 4])
            {
                return unicos[i];
            }
        }

        return 0;
    }

    private static string Describir(int categoria)
    {
        return categoria switch
        {
            8 => "escalera de color",
            7 => "póker",
            6 => "full",
            5 => "color",
            4 => "escalera",
            3 => "trío",
            2 => "doble pareja",
            1 => "pareja",
            _ => "carta alta"
        };
    }

    private readonly record struct Carta(int Valor, Palo Palo);

    private enum Palo
    {
        Corazones,
        Diamantes,
        Picas,
        Treboles
    }

    private readonly record struct ValorMano(int Categoria, int[] Desempates) : IComparable<ValorMano>
    {
        public int CompareTo(ValorMano other)
        {
            var categoria = Categoria.CompareTo(other.Categoria);
            if (categoria != 0)
            {
                return categoria;
            }

            for (var i = 0; i < Math.Max(Desempates?.Length ?? 0, other.Desempates?.Length ?? 0); i++)
            {
                var actual = i < (Desempates?.Length ?? 0) ? Desempates![i] : 0;
                var rival = i < (other.Desempates?.Length ?? 0) ? other.Desempates![i] : 0;
                var comparacion = actual.CompareTo(rival);
                if (comparacion != 0)
                {
                    return comparacion;
                }
            }

            return 0;
        }
    }
}

internal sealed record ResultadoProbabilidades(double ProbabilidadGanar, double ProbabilidadPerder, double ProbabilidadEmpatar, string DescripcionMano);
