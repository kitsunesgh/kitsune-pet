@echo off
title Kitsune — Masaustu Piksel Tilkisi
cd /d "%~dp0"

set CSC=%SystemRoot%\Microsoft.NET\Framework64\v4.0.30319\csc.exe
if not exist "%CSC%" set CSC=%SystemRoot%\Microsoft.NET\Framework\v4.0.30319\csc.exe

if not exist "%CSC%" (
  echo HATA: Windows .NET derleyicisi ^(csc.exe^) bulunamadi.
  pause
  exit /b 1
)

echo Kitsune.exe derleniyor...
"%CSC%" /nologo /target:winexe /optimize+ /out:Kitsune.exe /r:System.Drawing.dll /r:System.Windows.Forms.dll src\Program.cs src\FoxSprites.cs src\RetroAudio.cs src\DesktopScanner.cs src\KitsuneForm.cs

if errorlevel 1 (
  echo Derleme sirasinda hata olustu.
  pause
  exit /b 1
)

echo Kitsune masaustunde baslatiliyor...
start "" "Kitsune.exe"
