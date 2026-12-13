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

## Estructura

- `PokerEstudio.slnx`: solución.
- `src/PokerEstudio/Program.cs`: entrada de la app.
- `src/PokerEstudio/Interfaz/`: `FormPrincipal`, controles `CartaVisual` y `BarraProbabilidad`, `Tema` y `Temas` (tema activo en `Tema.Actual`).
- `src/PokerEstudio/Logica/`: `Cartas` (parseo y formato) y `CalculadoraProbabilidades` (evaluación de manos y Montecarlo).
- `src/PokerEstudio/Datos/`: `ManoGuardada` e `Historial` (`%APPDATA%\PokerEstudio\historial.json`).

Una clase por archivo, nombres y comentarios en español.

## Comandos

```powershell
dotnet build .\PokerEstudio.slnx
dotnet run --project .\src\PokerEstudio
.\Publish-App.cmd
```

## Validación

Antes de entregar, `dotnet build .\PokerEstudio.slnx` debe terminar sin errores ni advertencias.
