@echo off
chcp 65001 >nul
title Pruebas Selenium - CatalogoVideoJuegos
cd /d "%~dp0"
set REPO=CatalogoVideoJuegos-limpio


echo  Levantando la aplicacion en otra ventana 
start "App CatalogoVideojuegos - NO CERRAR" cmd /k "cd CatalogoVideojuegos.API && dotnet run --launch-profile http"

set /a INTENTOS=0
:esperar
set /a INTENTOS+=1
powershell -NoProfile -Command "try { Invoke-WebRequest http://localhost:5035/api/estado -UseBasicParsing -TimeoutSec 2 | Out-Null; exit 0 } catch { exit 1 }"
if not errorlevel 1 goto lista
if %INTENTOS% GEQ 60 (echo [ERROR] La app no arranco. Revisa la otra ventana. & pause & exit /b 1)
echo   Esperando que la app arranque... (%INTENTOS%)
timeout /t 2 /nobreak >nul
goto esperar

:lista
echo   La app esta corriendo en http://localhost:5035


echo  Ejecutando las 25 pruebas con Selenium
set PAUSA_MS=
set /p PAUSA_MS=Pausa entre pasos en milisegundos: 
if "%PAUSA_MS%"=="" set PAUSA_MS=0
dotnet test CatalogoVideojuegos.PruebasUI --logger "console;verbosity=normal"

echo.
echo   Abriendo el reporte HTML
if exist "Reportes\reporte-pruebas.html" (start "" "Reportes\reporte-pruebas.html") else (echo No se genero el reporte.)
echo.
echo Carpeta del repo: %CD%
pause
