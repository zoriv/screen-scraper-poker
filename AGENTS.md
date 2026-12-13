# AGENTS.md

Guía para agentes que trabajen en este repositorio.

## Proyecto

`PokerEstudio` es una aplicación WinForms en C#/.NET 11 para Windows que sirve para **estudiar** Texas Hold'em: el usuario elige sus cartas y las de la mesa y la app calcula probabilidades. Todo en español.

## Reglas

- Es una herramienta de estudio, no un asistente en tiempo real.
- No añadir captura automática de pantalla, lectura de cartas de clientes o webs de póker, detección de ventanas de juego, ejecución oculta en segundo plano ni nombres de ejecutable que imiten otro programa.
- No añadir APIs locales o remotas para controlar la app desde fuera.
- No implementar automatización de juego ni interacción con clientes de póker.
- Mantener la entrada manual de cartas (selector y texto) como única forma de introducirlas.
- No bloquear la UI: los cálculos van con `async/await` y `Task.Run`.
- No subir `bin/`, `obj/`, `.vs/`, `dist/`, `*.zip` ni datos personales.

## Archivos principales

- `Program.cs`: entrada de la app.
- `FormPrincipal.cs`: ventana principal.
- `Controles.cs`: `CartaVisual` y `BarraProbabilidad`.
- `Tema.cs`: colores de la interfaz (`Tema.Actual`).
- `Cartas.cs`: parseo y formato de cartas.
- `PokerOddsCalculator.cs`: evaluación de manos y simulación Monte Carlo.
- `Historial.cs`: historial en `%APPDATA%\PokerEstudio\historial.json`.

## Comandos

```powershell
dotnet build .\PokerEstudio.csproj
dotnet run --project .\PokerEstudio.csproj
.\Publish-App.cmd
```

## Validación

Antes de entregar, `dotnet build .\PokerEstudio.csproj` debe terminar sin errores ni advertencias.
