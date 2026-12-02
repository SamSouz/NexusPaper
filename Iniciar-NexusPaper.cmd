@echo off
setlocal
cd /d "%~dp0"
where dotnet >nul 2>&1
if errorlevel 1 (
  echo SDK .NET 10 nao encontrado. Instale pelo Visual Studio Installer.
  pause
  exit /b 1
)
if not exist "%LOCALAPPDATA%\NexusPaper\appsettings.Local.json" (
  if not defined NEXUSPAPER_Database__Password (
    echo Configure primeiro a conexao local. Consulte README.md.
    powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0Configurar-MySQL-Local.ps1"
    if errorlevel 1 goto falha
  )
)
dotnet restore NexusPaper.sln
if errorlevel 1 goto falha
dotnet build NexusPaper.sln --no-restore
if errorlevel 1 goto falha
dotnet run --project src\NexusPaper.Desktop\NexusPaper.Desktop.csproj --no-build
if errorlevel 1 goto falha
exit /b 0
:falha
echo Nao foi possivel concluir. Leia a mensagem acima.
pause
exit /b 1
