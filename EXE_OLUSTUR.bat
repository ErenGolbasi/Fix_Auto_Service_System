@echo off
chcp 65001 >nul
cd /d "%~dp0"

if not exist "Forms\AnaForm.cs" (
    echo Eksik dosyalar kopyalaniyor...
    call "%~dp0KAYNAGI_KOPYALA.bat"
)

echo.
echo ============================================
echo   AutoServis Pro - EXE Olusturucu
echo ============================================
echo.

where dotnet >nul 2>nul
if %errorlevel% neq 0 (
    echo [HATA] .NET 8 SDK bulunamadi.
    echo Indirin: https://dotnet.microsoft.com/download/dotnet/8.0
    pause
    exit /b 1
)

echo [1/3] Paketler yukleniyor...
dotnet restore
if %errorlevel% neq 0 goto hata

echo [2/3] Proje derleniyor...
dotnet build -c Release --nologo
if %errorlevel% neq 0 goto hata

echo [3/3] Tek dosyali EXE olusturuluyor...
dotnet publish -c Release -r win-x64 --self-contained true ^
  -p:PublishSingleFile=true ^
  -p:IncludeNativeLibrariesForSelfExtract=true ^
  -p:EnableCompressionInSingleFile=true ^
  -p:DebugType=none ^
  -o publish --nologo
if %errorlevel% neq 0 goto hata

echo.
echo ============================================
echo   BASARILI
echo   EXE: %~dp0publish\AutoServisPro.exe
echo ============================================
echo.
echo Not: Calistirmak icin SQL Server Express servisi acik olmali.
echo      Ilk acilista .\SQLEXPRESS baglantisini onaylayin.
echo.
pause
exit /b 0

:hata
echo.
echo [HATA] Islem tamamlanamadi. Yukaridaki mesajlara bakin.
pause
exit /b 1
