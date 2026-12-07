@echo off
setlocal
cd /d "%~dp0"
call "%~dp0COMPILAR_AMR5.cmd"
if errorlevel 1 (
  echo Consulta / See COMPILACION.log if available.
  pause
  exit /b 1
)
start "" /wait "%~dp0AMR5_LED_Control_11.exe" --uninstall
