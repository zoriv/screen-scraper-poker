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
dotnet run --project .\src\PokerEstudio
```

O abre `PokerEstudio.slnx` con Visual Studio 2026 y pulsa **F5**.

## Generar el ejecutable

```powershell
.\Publish-App.cmd
```

El ejecutable queda en `dist\EstudioPoker\PokerEstudio.exe`.

## Dónde se guardan los datos

El historial de manos se guarda en `%APPDATA%\PokerEstudio\historial.json`.

## Estructura del proyecto

```text
screen-scraper-poker/
├── PokerEstudio.slnx            Solución para Visual Studio 2026
├── Publish-App.cmd              Genera el ejecutable
├── README.md
├── AGENTS.md
└── src/
    └── PokerEstudio/
        ├── PokerEstudio.csproj
        ├── Program.cs           Arranque de la aplicación
        ├── Interfaz/
        │   ├── FormPrincipal.cs        Ventana principal
        │   ├── CartaVisual.cs          Control que dibuja una carta
        │   ├── BarraProbabilidad.cs    Barra de porcentaje
        │   ├── Tema.cs                 Definición de un tema de colores
        │   └── Temas.cs                Temas disponibles (Tapete verde, Oscuro)
        ├── Logica/
        │   ├── Cartas.cs                     Leer y mostrar cartas
        │   └── CalculadoraProbabilidades.cs  Evaluación de manos y simulación
        └── Datos/
            ├── ManoGuardada.cs   Una mano analizada
            └── Historial.cs      Guardado del historial
```
