@echo off
title GMAO 2.0 - Health Check

echo.
echo  =====================================================
echo   GMAO 2.0  --  Service Health Check
echo  =====================================================
echo.

:: Check each port with netstat (no PowerShell needed)
call :check "API Gateway  " 5000
call :check "Identity     " 5164
call :check "Equipment    " 5279
call :check "WorkOrder    " 5280
call :check "Inventory    " 5282
call :check "Notification " 5281
call :check "Analytics    " 5019
call :check "Planning     " 5284
call :check "Document     " 5285
call :check "Tenant       " 5286
call :check "Audit        " 5287
call :check "Integration  " 5288

echo.
echo  =====================================================
echo.
pause
goto :eof

:check
netstat -aon 2>nul | findstr ":%~2 " | findstr "LISTENING" >nul 2>&1
if errorlevel 1 (
    echo  [DOWN]  %~1  port %~2
) else (
    echo  [UP]    %~1  port %~2  -- http://localhost:%~2/swagger
)
goto :eof
