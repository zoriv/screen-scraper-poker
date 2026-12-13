namespace PokerEstudio;

/// <summary>
/// Utilidades para mostrar cartas en formato texto (Ah, Td, 7s...).
/// </summary>
internal static class Cartas
{
    public const string Valores = "23456789TJQKA";
    public const string Palos = "hdsc";

    public static IEnumerable<string> BarajaCompleta()
    {
        foreach (var palo in Palos)
        {
            for (var i = Valores.Length - 1; i >= 0; i--)
            {
                yield return $"{Valores[i]}{palo}";
            }
        }
    }

    public static string ValorVisible(string carta) => carta[0] == 'T' ? "10" : carta[0].ToString();

    public static string Simbolo(string carta) => char.ToLowerInvariant(carta[^1]) switch
    {
        'h' => "♥",
        'd' => "♦",
        's' => "♠",
        _ => "♣",
    };

    public static bool EsRoja(string carta) => char.ToLowerInvariant(carta[^1]) is 'h' or 'd';

    public static string Nombre(string carta)
    {
        var valor = carta[0] switch
        {
            'A' => "As",
            'K' => "Rey",
            'Q' => "Reina",
            'J' => "Jota",
            'T' => "10",
            _ => carta[0].ToString(),
        };

        var palo = char.ToLowerInvariant(carta[^1]) switch
        {
            'h' => "corazones",
            'd' => "diamantes",
            's' => "picas",
            _ => "tréboles",
        };

        return $"{valor} de {palo}";
    }

    /// <summary>
    /// Convierte texto libre ("ah kd, 10s") a cartas normalizadas ("Ah", "Kd", "Ts").
    /// </summary>
    public static List<string> Parsear(string texto)
    {
        var resultado = new List<string>();
        var partes = texto.Split(new[] { ' ', ',', ';', '-', '/', '|' }, StringSplitOptions.RemoveEmptyEntries);

        foreach (var parteOriginal in partes)
        {
            var parte = parteOriginal.Trim();
            if (parte.Length is < 2 or > 3)
            {
                throw new ArgumentException($"Carta no válida: {parteOriginal}");
            }

            var valor = parte[..^1].ToUpperInvariant();
            if (valor == "10")
            {
                valor = "T";
            }

            var palo = char.ToLowerInvariant(parte[^1]);
            if (valor.Length != 1 || !Valores.Contains(valor[0]))
            {
                throw new ArgumentException($"Valor no válido en «{parteOriginal}». Usa 2-9, T, J, Q, K o A.");
            }

            if (!Palos.Contains(palo))
            {
                throw new ArgumentException($"Palo no válido en «{parteOriginal}». Usa h, d, s o c.");
            }

            resultado.Add($"{valor}{palo}");
        }

        return resultado;
    }
}
