@echo off
cd /d "%~dp0"
dotnet restore NexusPaper.sln
if errorlevel 1 goto falha
dotnet build NexusPaper.sln --no-restore
if errorlevel 1 goto falha
dotnet test NexusPaper.sln --no-build
if errorlevel 1 goto falha
echo Compilacao e testes unitarios executados. Teste tambem os fluxos reais no MySQL.
pause
exit /b 0
:falha
echo Falha na validacao. Confira os detalhes acima.
pause
exit /b 1
