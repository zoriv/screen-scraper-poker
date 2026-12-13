# Estudio de póker

Aplicación de escritorio para Windows para **estudiar Texas Hold'em**: eliges tus cartas y las de la mesa, y calcula tus probabilidades de ganar, empatar o perder contra varios rivales.

Está pensada para practicar y repasar manos **fuera de la partida**. No lee la pantalla, no se conecta a ninguna sala de póker y no automatiza nada.

## Qué hace

- Seleccionas tus 2 cartas y hasta 5 de la mesa con un clic, o las escribes (`Ah Kd 7s 8s 9d`).
- Calcula la probabilidad de ganar, empatar y perder contra 1 a 9 rivales (12.000 manos simuladas).
- Te dice qué mano tienes ahora (pareja, doble pareja, color…) y en qué fase estás (antes del flop, flop, turn, river).
- Puedes abrir una captura guardada de una mano como imagen de referencia mientras marcas las cartas.
- Guarda un historial de las manos analizadas; con doble clic vuelves a cargar una.

## Formato de cartas

Valor + palo:

| Valores | Palos |
|---|---|
| `2 3 4 5 6 7 8 9 T J Q K A` (también vale `10`) | `h` corazones · `d` diamantes · `s` picas · `c` tréboles |

Ejemplos: `Ah` = as de corazones, `Td` = 10 de diamantes, `7s` = 7 de picas.

## Requisitos

- Windows 10 u 11
- [.NET SDK 11](https://dotnet.microsoft.com/download) para compilar

## Ejecutar

```powershell
dotnet run --project .\PokerEstudio.csproj
```

O abre `PokerEstudio.csproj` con Visual Studio 2026 y pulsa **F5**.

## Generar el ejecutable

```powershell
.\Publish-App.cmd
```

El ejecutable queda en `dist\EstudioPoker\PokerEstudio.exe`.

## Dónde se guardan los datos

El historial de manos se guarda en `%APPDATA%\PokerEstudio\historial.json`.

## Archivos principales

- `Program.cs`: arranque de la aplicación.
- `FormPrincipal.cs`: ventana principal (selección de cartas, resultado, imagen de referencia e historial).
- `Controles.cs`: controles dibujados a mano (cartas y barras de probabilidad).
- `Tema.cs`: colores y fuente de la interfaz.
- `Cartas.cs`: utilidades para leer y mostrar cartas.
- `PokerOddsCalculator.cs`: evaluación de manos y cálculo de probabilidades.
- `Historial.cs`: guardado del historial de manos.
