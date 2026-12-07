# AMR5 LED Control 1.1 — Español

[English](README.md)

Utilidad no oficial para el Mini PC AMR5 cuyo programa RGB original no consigue apagar la iluminación. Permite apagar los LED de la carcasa, encenderlos con Arcoíris, Respiración o Cíclico y aplicar una preferencia al iniciar sesión. Interfaz bilingüe. La versión 1.1 se compiló y probó correctamente en el equipo Windows 11 / Ryzen 7 5800U indicado abajo: ambos idiomas, efectos, apagado automático y conservación de preferencias. No se ha comprobado su compatibilidad con otros equipos.

## Compatibilidad

- Windows 11, AMD Ryzen 7 5800U y BIOS `V1.21_P4C4M43_VC3_EC_0_0_59_ChbTreey`. Otros equipos y firmware no están admitidos. No actualices la BIOS para hacerla coincidir ni elimines las comprobaciones.
- Necesitas el programa oficial RGB 1.0.0.20 y su controlador InpOut x64 previamente operativo. Este proyecto no incluye ni instala controladores desde su propio código. No desactives protecciones ni añadas exclusiones al antivirus.
- Se compila localmente con .NET Framework 4.x; no se incluye un EXE precompilado. Solicita permisos de administrador.
- El LED físico del botón permanece iluminado; la ventana oficial puede aparecer brevemente. Comprueba los resultados visualmente.

## Dependencia del fabricante

No se redistribuyen el ejecutable, la DLL ni los recursos del fabricante. Consulta [ACEMAGIC](https://acemagic.com/pages/drivers-downloads) o [Chatreey](https://www.chatreey.com/support/amr5-mini-pc/). Si no ofrecen exactamente la versión 1.0.0.20, solicítala al fabricante. No está garantizada su disponibilidad. La 1.0.0.19 no es intercambiable.

Extrae el paquete oficial y copia `CYX_RGB_LED_Tool_V1.0.0.20.exe`, `io.dll`, `skin_Cn` y `skin_En` dentro de una carpeta nueva `Original`, junto al archivo `AMR5_LED_Control.cs`. Consulta las 28 huellas esperadas en `VENDOR_SHA256.txt`. Las huellas identifican los archivos conocidos, pero no garantizan su seguridad. Verifica la procedencia antes de ejecutarlos.

## Uso

1. Extrae los archivos del proyecto y añade la carpeta `Original` descrita arriba. Cierra las versiones anteriores desde Salir en la bandeja.
2. Ejecuta `AUTOCOMPROBACION.cmd` (código 0 si correcto; no envía órdenes al hardware) y `ABRIR_AMR5.cmd` para el modo portable. Ejecuta Diagnóstico antes de probar los LED.
3. Para el inicio automático, ejecuta `INSTALAR_AMR5.cmd`, confirma y abre el acceso directo **AMR5 LED Control 1.1**. Se instala en Archivos de programa, en una carpeta diferente de 1.0. No la muevas ni cambies sus permisos.
4. El idioma inicial es el de Windows si es español, inglés en los demás casos. Selecciona Español o English arriba a la derecha, sal desde la bandeja y vuelve a abrir. Se conserva la selección.
5. Usa los botones de apagado, efectos y Encender (último efecto). Si falla un efecto, desmarca Reducir ventana original y repite. Cierra el programa oficial si sigue abierto antes de otra operación.
6. Configura el inicio automático (apagar, encender último efecto o recuperar último estado), selecciona 5/15/30/60 segundos y pulsa Activar / actualizar inicio. Repite ese botón al cambiar el modo o retraso. La tarea común apuntará a la versión que la registre. Gestionar tareas anteriores solo desactiva tareas conocidas previa confirmación. Desactivar inicio elimina la tarea común con confirmación.
7. X oculta el programa. Salir desde la bandeja cierra el panel, no la tarea de inicio. Ver registro abre el archivo de actividad. Antes de compartirlo, oculta rutas y datos personales.

## Desinstalar y volver a 1.0

Cierra el panel y ejecuta `DESINSTALAR_AMR5.cmd` desde la copia portable. Solo retira la instalación 1.1 y la tarea si apunta a ella. Conserva versiones anteriores, preferencias, registro y controlador. Para volver a 1.0 abre su acceso directo y actualiza la tarea de inicio si procede. Consulta [las pruebas](TESTING.md).

## Créditos

Secuencia de apagado adaptada de [AMR5LedOff](https://github.com/sergmuz/AMR5LedOff), copyright 2026 sergmuz, licencia MIT. Véanse `LICENSE.txt` y `THIRD_PARTY_NOTICES.md`. El código de este proyecto se distribuye bajo licencia MIT. No se aplica a los componentes propietarios externos. Proyecto no afiliado al fabricante.

## Generar el ejecutable / GitHub Actions

Ejecuta `GENERAR_EXE.cmd` en Windows para compilar el código y obtener `AMR5_LED_Control_11.exe`. El registro del compilador se guarda en `COMPILACION.log`. Cierra la instancia portable antes de recompilar. El flujo de GitHub Actions compila en un entorno Windows al subir cambios a main, abrir una solicitud de cambios o lanzarlo manualmente. Descarga el paquete público desde [Releases](../../releases) cuando esté disponible, o el artefacto `AMR5-LED-Control-1.1-Windows` desde una ejecución correcta de Actions. El ejecutable no está firmado y no contiene archivos del fabricante: incorpóralos en `Original` según las instrucciones anteriores. El flujo nunca ejecuta el programa de hardware. Una compilación correcta tras subir cambios a main puede publicar v1.1.0 si todavía no existe.
