@echo off
setlocal
cd /d "%~dp0"
call "%~dp0COMPILAR_AMR5.cmd"
if errorlevel 1 (
  echo Consulta / See COMPILACION.log if available.
  pause
  exit /b 1
)
start "" /wait "%~dp0AMR5_LED_Control_11.exe" --self-test
echo Codigo de resultado / Result code: %errorlevel% (0 = correcto).
echo Consulta / See AMR5_LED_Control.log in LocalAppData.
pause
