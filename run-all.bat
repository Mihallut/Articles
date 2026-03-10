@echo off
echo Building...
dotnet build
echo.
echo Starting Articles.Api (port 5296) and Articles.Web (port 5119)...
echo Open http://localhost:5119 in browser
echo Press Ctrl+C to stop
echo.
start "Articles.Api" cmd /c "dotnet run --project Articles.Api --no-build"
timeout /t 3 /nobreak >nul
start "Articles.Web" cmd /c "dotnet run --project Articles.Web --no-build"
pause
