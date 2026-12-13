@echo off
setlocal
chcp 65001 >nul
title PedagoAI - Tek Tikla Baslatici

cd /d "%~dp0"

echo ============================================================
echo   PedagoAI - Otomatik Kurulum ve Baslatma Araci
echo ============================================================
echo.

echo [1/5] .NET SDK kontrol ediliyor...
dotnet --version >nul 2>&1
if errorlevel 1 (
    echo [HATA] .NET SDK kurulu degil veya PATH ortam degiskeninde bulunamadi.
    echo Lutfen .NET 8 SDK yukleyip tekrar deneyin:
    echo https://dotnet.microsoft.com/download/dotnet/8.0
    echo.
    pause
    exit /b 1
)
for /f "delims=" %%v in ('dotnet --version') do echo       .NET SDK bulundu: %%v

echo [2/5] Node.js kontrol ediliyor...
node -v >nul 2>&1
if errorlevel 1 (
    echo [HATA] Node.js kurulu degil veya PATH ortam degiskeninde bulunamadi.
    echo Lutfen Node.js LTS surumunu yukleyip tekrar deneyin:
    echo https://nodejs.org/
    echo.
    pause
    exit /b 1
)
for /f "delims=" %%v in ('node -v') do echo       Node.js bulundu: %%v

echo [3/5] Yapilandirma dosyalari kontrol ediliyor...
if not exist "%~dp0PedagoAI\PedagoAI.WebAPI\appsettings.Development.json" (
    if exist "%~dp0PedagoAI\PedagoAI.WebAPI\appsettings.Development.example.json" (
        copy /Y "%~dp0PedagoAI\PedagoAI.WebAPI\appsettings.Development.example.json" "%~dp0PedagoAI\PedagoAI.WebAPI\appsettings.Development.json" >nul
        echo       appsettings.Development.json ornek dosyadan olusturuldu.
    ) else (
        echo [UYARI] appsettings.Development.example.json bulunamadi.
    )
) else (
    echo       appsettings.Development.json mevcut.
)

if not exist "%~dp0pedagoai-client\.env" (
    if exist "%~dp0pedagoai-client\.env.example" (
        copy /Y "%~dp0pedagoai-client\.env.example" "%~dp0pedagoai-client\.env" >nul
        echo       pedagoai-client\.env ornek dosyadan olusturuldu.
    ) else (
        echo [UYARI] pedagoai-client\.env.example bulunamadi.
    )
) else (
    echo       pedagoai-client\.env mevcut.
)

echo [4/5] Frontend bagimliliklari kontrol ediliyor...
if not exist "%~dp0pedagoai-client\node_modules" (
    echo       node_modules bulunamadi, npm install calistiriliyor. Lutfen bekleyin...
    pushd "%~dp0pedagoai-client"
    call npm install
    if errorlevel 1 (
        popd
        echo [HATA] npm install basarisiz oldu. Internet baglantinizi kontrol edip tekrar deneyin.
        echo.
        pause
        exit /b 1
    )
    popd
    echo       Frontend bagimliliklari kuruldu.
) else (
    echo       node_modules mevcut.
)

echo [5/5] Backend ve Frontend sunuculari baslatiliyor...
start "PedagoAI Backend" cmd /k "cd /d "%~dp0PedagoAI\PedagoAI.WebAPI" && dotnet run --launch-profile https"
start "PedagoAI Frontend" cmd /k "cd /d "%~dp0pedagoai-client" && npm run dev"

echo.
echo Sunucularin hazirlanmasi icin 6 saniye bekleniyor...
timeout /t 6 /nobreak >nul

echo Tarayici aciliyor: http://localhost:5173
start "" "http://localhost:5173"

echo.
echo ============================================================
echo   PedagoAI baslatildi!
echo   Frontend : http://localhost:5173
echo   Backend  : https://localhost:7150/swagger
echo   Not: Uygulamayi durdurmak icin acilan Backend ve Frontend
echo        terminal pencerelerini kapatabilirsiniz.
echo ============================================================
echo.
endlocal
