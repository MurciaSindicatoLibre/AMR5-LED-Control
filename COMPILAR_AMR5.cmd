@echo off
setlocal
cd /d "%~dp0"
set "EXE=AMR5_LED_Control_11.exe"
if /i not "%~1"=="/force" if exist "%EXE%" exit /b 0
set "CSC=%SystemRoot%\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
if not exist "%CSC%" set "CSC=%SystemRoot%\Microsoft.NET\Framework\v4.0.30319\csc.exe"
if not exist "%CSC%" (
  echo Compilador .NET no encontrado / .NET compiler not found.>COMPILACION.log
  type COMPILACION.log
  exit /b 1
)
if exist "%EXE%" (
  del /q "%EXE%"
  if exist "%EXE%" (
    echo Cierra el programa / Close the application.
    exit /b 1
  )
)
"%CSC%" /nologo /target:winexe /platform:anycpu /reference:System.dll /reference:System.Core.dll /reference:Microsoft.CSharp.dll /reference:System.Drawing.dll /reference:System.Windows.Forms.dll /reference:System.Management.dll /win32manifest:app.manifest /win32icon:AMR5.ico /out:"%EXE%" AMR5_LED_Control.cs >COMPILACION.log 2>&1
set "BUILD_RC=%ERRORLEVEL%"
if not "%BUILD_RC%"=="0" (
  type COMPILACION.log
  echo Error de compilacion / Build error.
  exit /b %BUILD_RC%
)
if not exist "%EXE%" exit /b 1
echo Compilacion correcta / Build successful: %EXE%>>COMPILACION.log
type COMPILACION.log
exit /b 0
