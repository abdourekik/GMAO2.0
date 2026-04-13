@echo off
setlocal
title GMAO 2.0 Launcher

set ROOT=%~dp0
if "%ROOT:~-1%"=="\" set ROOT=%ROOT:~0,-1%

cls
echo.
echo  =====================================================
echo   GMAO 2.0  --  Full Stack Launcher
echo  =====================================================
echo.
echo  What do you want to start?
echo.
echo  [1] Everything  (all services + frontend)
echo  [2] Core only   (Gateway + Identity + Equipment + WorkOrder + Inventory + frontend)
echo  [3] Backend only (all services, no frontend)
echo  [Q] Quit
echo.

set CHOICE=1
set /p CHOICE= Enter choice [1]:

if /i "%CHOICE%"=="Q" goto END
if "%CHOICE%"=="2" goto START_CORE
if "%CHOICE%"=="3" goto START_BACKEND
goto START_ALL

:: ── Ensure infrastructure is running ────────────────────────
echo  Checking Docker infrastructure...
docker compose -f "%ROOT%\docker-compose.yml" up -d >nul 2>&1
if errorlevel 1 (
    echo  [WARN] docker compose returned an error -- containers may already be running.
)

echo  Waiting for SQL Server to accept connections...
:WAIT_SQL
powershell -NoProfile -Command "try { $t = New-Object Net.Sockets.TcpClient; $t.Connect('localhost',1433); $t.Close(); exit 0 } catch { exit 1 }" >nul 2>&1
if errorlevel 1 (
    echo  SQL Server not ready yet, retrying in 5s...
    timeout /t 5 /nobreak >nul
    goto WAIT_SQL
)
echo  SQL Server is ready.
echo.

:: ── Launch helper ────────────────────────────────────────────
:launch
if not exist "%~2" (
    echo  [SKIP] %~1 -- path not found
    goto :eof
)
echo  Starting %~1 on port %~3...
start "GMAO - %~1 [%~3]" cmd /k dotnet run --project "%~2" --urls=http://localhost:%~3
goto :eof

:launch_frontend
if not exist "%ROOT%\gmao-frontend\package.json" (
    echo  [SKIP] Frontend -- not found
    goto :eof
)
echo  Starting Frontend on port 3000...
start "GMAO - Frontend [3000]" cmd /k "cd /d %ROOT%\gmao-frontend && npm run dev"
goto :eof

:: ── Start all ────────────────────────────────────────────────
:START_ALL
call :launch "API Gateway"  "%ROOT%\src\ApiGateway"                               5000
call :launch "Identity"     "%ROOT%\src\Services\Identity\Identity.API"           5164
call :launch "Equipment"    "%ROOT%\src\Services\Equipment\Equipment.API"         5279
call :launch "WorkOrder"    "%ROOT%\src\Services\WorkOrder\WorkOrder.API"         5280
call :launch "Inventory"    "%ROOT%\src\Services\Inventory\Inventory.API"         5282
call :launch "Notification" "%ROOT%\src\Services\Notification\Notification.API"   5281
call :launch "Analytics"    "%ROOT%\src\Services\Analytics\Analytics.API"         5019
call :launch "Planning"     "%ROOT%\src\Services\Planning\Planning.API"           5284
call :launch "Document"     "%ROOT%\src\Services\Document\Document.API"           5285
call :launch "Tenant"       "%ROOT%\src\Services\Tenant\Tenant.API"              5286
call :launch "Audit"        "%ROOT%\src\Services\Audit\Audit.API"                5287
call :launch "Integration"  "%ROOT%\src\Services\Integration\Integration.API"    5288
call :launch_frontend
goto DONE

:: ── Core only ─────────────────────────────────────────────────
:START_CORE
call :launch "API Gateway"  "%ROOT%\src\ApiGateway"                               5000
call :launch "Identity"     "%ROOT%\src\Services\Identity\Identity.API"           5164
call :launch "Equipment"    "%ROOT%\src\Services\Equipment\Equipment.API"         5279
call :launch "WorkOrder"    "%ROOT%\src\Services\WorkOrder\WorkOrder.API"         5280
call :launch "Inventory"    "%ROOT%\src\Services\Inventory\Inventory.API"         5282
call :launch "Notification" "%ROOT%\src\Services\Notification\Notification.API"   5281
call :launch_frontend
goto DONE

:: ── Backend only ───────────────────────────────────────────────
:START_BACKEND
call :launch "API Gateway"  "%ROOT%\src\ApiGateway"                               5000
call :launch "Identity"     "%ROOT%\src\Services\Identity\Identity.API"           5164
call :launch "Equipment"    "%ROOT%\src\Services\Equipment\Equipment.API"         5279
call :launch "WorkOrder"    "%ROOT%\src\Services\WorkOrder\WorkOrder.API"         5280
call :launch "Inventory"    "%ROOT%\src\Services\Inventory\Inventory.API"         5282
call :launch "Notification" "%ROOT%\src\Services\Notification\Notification.API"   5281
call :launch "Analytics"    "%ROOT%\src\Services\Analytics\Analytics.API"         5019
call :launch "Planning"     "%ROOT%\src\Services\Planning\Planning.API"           5284
call :launch "Document"     "%ROOT%\src\Services\Document\Document.API"           5285
call :launch "Tenant"       "%ROOT%\src\Services\Tenant\Tenant.API"              5286
call :launch "Audit"        "%ROOT%\src\Services\Audit\Audit.API"                5287
call :launch "Integration"  "%ROOT%\src\Services\Integration\Integration.API"    5288
goto DONE

:: ── Summary ───────────────────────────────────────────────────
:DONE
echo.
echo  =====================================================
echo   All processes launched in separate windows
echo  =====================================================
echo.
echo   Frontend      http://localhost:3000
echo   Gateway       http://localhost:5000
echo   Identity      http://localhost:5164/swagger
echo   Equipment     http://localhost:5279/swagger
echo   WorkOrder     http://localhost:5280/swagger
echo   Inventory     http://localhost:5282/swagger
echo   Notification  http://localhost:5281/swagger
echo   Analytics     http://localhost:5019/swagger
echo   Planning      http://localhost:5284/swagger
echo   Document      http://localhost:5285/swagger
echo   Tenant        http://localhost:5286/swagger
echo   Audit         http://localhost:5287/swagger
echo   Integration   http://localhost:5288/swagger
echo.
echo   Run STOP.bat to shut everything down.
echo.

:END
pause
