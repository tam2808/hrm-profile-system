@echo off
chcp 65001 >nul
title Khoi dong He thong HRM (Backend + Frontend)

echo ========================================================
echo   DANG KHOI DONG HE THONG QUAN LY HO SO NHAN SU (HRM)
echo ========================================================

:: 1. Khoi dong Backend ASP.NET Core 8 (http://localhost:5000)
echo [1/3] Dang bat Backend API tai http://localhost:5000 ...
start "HRM Backend API" cmd /k "cd /d "%~dp0backend\HRM.Profile.API" && dotnet run"

:: 2. Kiem tra node_modules va khoi dong Frontend ReactJS (http://localhost:5173)
echo [2/3] Dang bat Frontend ReactJS tai http://localhost:5173 ...
if not exist "%~dp0frontend-hrm-profile\node_modules" (
    echo       Chua co node_modules, dang tu dong cai dat thu vien...
    start "HRM Frontend Web" cmd /k "cd /d "%~dp0frontend-hrm-profile" && npm install && npm run dev"
) else (
    start "HRM Frontend Web" cmd /k "cd /d "%~dp0frontend-hrm-profile" && npm run dev"
)

:: 3. Cho 5 giay roi tu dong mo trinh duyet (Swagger + Web)
echo [3/3] Dang cho may chu san sang (5 giay)...
timeout /t 5 /nobreak >nul
start http://localhost:5000/swagger/index.html
start http://localhost:5173

echo.
echo Hoan tat! Da mo Swagger UI va Giao dien Web tren trinh duyet.
