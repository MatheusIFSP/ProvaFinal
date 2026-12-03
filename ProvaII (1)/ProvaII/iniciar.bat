@echo off
cd /d "%~dp0"
start "API" cmd /k dotnet run --project Api
timeout /t 10 /nobreak >nul
start "Web" cmd /k dotnet run --project Web
start "Desktop" cmd /k dotnet run --project Desktop
timeout /t 6 /nobreak >nul
start "" http://localhost:5001
