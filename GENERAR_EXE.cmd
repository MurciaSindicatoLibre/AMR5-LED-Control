@echo off
setlocal
cd /d "%~dp0"
call "%~dp0COMPILAR_AMR5.cmd" /force
set "BUILD_RC=%ERRORLEVEL%"
if not "%BUILD_RC%"=="0" (
  echo Error: %BUILD_RC%. Envia / Send COMPILACION.log if available.
) else (
  echo EXE generado / EXE created: %~dp0AMR5_LED_Control_11.exe
  echo Ahora ejecuta / Now run AMR5_LED_Control_11.exe or INSTALAR_AMR5.cmd.
)
pause
exit /b %BUILD_RC%
