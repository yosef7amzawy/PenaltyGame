@echo off
cd /d "%~dp0"
where dotnet >nul 2>&1
if errorlevel 1 (
  echo .NET 10 SDK is required. Download it from https://dotnet.microsoft.com/download/dotnet/10.0
  pause
  exit /b 1
)
dotnet run --project FinalMinute\FinalMinute.csproj --configuration Release
if errorlevel 1 (
  echo Game could not start. Check the error above and the README.
  pause
)
