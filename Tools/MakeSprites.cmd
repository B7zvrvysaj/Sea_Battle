@echo off
setlocal
cd /d "%~dp0.."
set "CSC=%WINDIR%\Microsoft.NET\Framework\v4.0.30319\csc.exe"
if not exist "%CSC%" (
  echo .NET Framework v4 compiler was not found.
  exit /b 1
)
:chooseTemp
set "BUILD=%TEMP%\SeaBattleSprites_%RANDOM%_%RANDOM%"
if exist "%BUILD%" goto chooseTemp
mkdir "%BUILD%"
if errorlevel 1 exit /b 1
"%CSC%" /nologo /target:exe /reference:System.Drawing.dll /out:"%BUILD%\MakeSprites.exe" "Tools\MakeSprites.cs"
if errorlevel 1 (
  rmdir "%BUILD%"
  exit /b 1
)
"%BUILD%\MakeSprites.exe"
set "RESULT=%ERRORLEVEL%"
del "%BUILD%\MakeSprites.exe"
rmdir "%BUILD%"
exit /b %RESULT%
