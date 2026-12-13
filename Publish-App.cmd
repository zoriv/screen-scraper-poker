@echo off
setlocal
cd /d "%~dp0"

rem Genera un único ejecutable autocontenido en dist\EstudioPoker
dotnet publish ".\src\PokerEstudio\PokerEstudio.csproj" -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -p:EnableCompressionInSingleFile=true -o ".\dist\EstudioPoker"
if exist ".\dist\EstudioPoker\PokerEstudio.pdb" del ".\dist\EstudioPoker\PokerEstudio.pdb"
pause
