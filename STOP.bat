@echo off
title GMAO 2.0 - Stop Services

echo.
echo  Stopping all GMAO services...
echo.

:: Kill processes listening on GMAO ports
for %%P in (5000 5164 5279 5280 5281 5282 5019 5284 5285 5286 5287 5288) do (
    for /f "tokens=5" %%i in ('netstat -aon 2^>nul ^| findstr ":%%P " ^| findstr "LISTENING"') do (
        echo  Stopping PID %%i on port %%P
        taskkill /PID %%i /F >nul 2>&1
    )
)

echo.
echo  Done. All GMAO services stopped.
echo.
pause
