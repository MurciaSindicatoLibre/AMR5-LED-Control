# AMR5 LED Control 1.1 — English / Español

[Español](README.es.md)

Unofficial Windows utility for the AMR5 mini PC whose original RGB application's OFF button does not work. Turn the case LEDs off, turn them back on with Rainbow, Breathing or Cycle, and apply your preference at Windows logon. English and Spanish UI; language defaults to Windows UI language (English for other locales) and can be changed in the panel. Version 1.1 was compiled and tested successfully by the original user on the Windows 11 / Ryzen 7 5800U configuration below. The tests covered both languages, lighting effects, automatic RGB off at logon and preference retention. Compatibility with other devices has not been established.

## Compatibility and requirements

- Tested baseline: Windows 11, Ryzen 7 5800U, BIOS `V1.21_P4C4M43_VC3_EC_0_0_59_ChbTreey`. Other hardware and firmware are **not supported**; the hardware guard remains active. Never flash firmware to match this tool.
- Original vendor RGB tool **1.0.0.20**, with its existing functional InpOut x64 driver. No driver is bundled or installed by this project's own code. Do not disable Windows security, add antivirus exclusions, or install an untrusted driver to make this work.
- .NET Framework 4.x compiler included with compatible Windows systems. This is source distribution, not a precompiled EXE. The launcher compiles locally. Admin rights are requested by the manifest.
- The power-button LED remains on. Effect selection still automates the vendor program and its window may briefly appear. No physical LED sensor feedback is available; visually verify results.

## Obtain the vendor files separately

The vendor's EXE, DLL and skin files are **not redistributed here**. Check [ACEMAGIC support](https://acemagic.com/pages/drivers-downloads) or [Chatreey AMR5 support](https://www.chatreey.com/support/amr5-mini-pc/). Ask your vendor for the exact 1.0.0.20 release if the listed version differs. Availability of that exact build is not guaranteed. Do not substitute version 1.0.0.19 or change the hash or hardware checks.

Extract the vendor package separately. Copy its `CYX_RGB_LED_Tool_V1.0.0.20.exe`, `io.dll`, `skin_Cn` and `skin_En` directories into a new `Original` directory alongside `AMR5_LED_Control.cs`. The EXE and DLL hashes and the installer's complete list of required assets are embedded in source; `VENDOR_SHA256.txt` lists all 28 expected hashes. Matching hashes identify the known files, not a guarantee of trust or safety. Obtain and verify the vendor files yourself before executing them.

## Run or install

1. Extract/download the source files to a local folder, then add the vendor files as above.
2. Close other AMR5 RGB utilities and the previous AMR5 LED Control panel from its tray menu (Exit).
3. Run `AUTOCOMPROBACION.cmd` to compile and check file hashes and basic invariants without hardware access. Exit code 0 indicates success. Run `ABRIR_AMR5.cmd` for portable use, then use Diagnostics before any lighting operation.
4. For automatic logon actions, run `INSTALAR_AMR5.cmd`, confirm, and open the new **AMR5 LED Control 1.1** shortcut. The protected Program Files installation is separate from 1.0. Do not move it or weaken permissions.
5. Choose English or Español in the top-right menu; exit from the tray and reopen to apply the selected language. Existing preferences are preserved.
6. Select a lighting effect or Turn RGB off. Turn on recalls the last requested effect. If the official utility is left open, close it before another operation; if effects fail, uncheck Reduce official window flash and retry. The manual official utility is a fallback.
7. To automate at logon choose off, last effect on, or restore last requested state; choose delay (5/15/30/60 s) and Enable / update startup. Confirm any task changes. Changing the mode or delay requires updating the task. The task is shared with older AMR5 LED Control versions; it points to the version that last registered it. Manage previous tasks disables known legacy tasks only with consent. Disable startup removes the shared task with consent.
8. Closing the window hides the panel; Exit from the tray closes the process but not the scheduled task. Use View log for troubleshooting. The log may contain local paths and hardware data; redact personal information before posting.

## Uninstall / rollback

Exit the panel from the tray. Run `DESINSTALAR_AMR5.cmd` from the extracted portable copy. It removes the 1.1 installation and only removes the startup task if it points to that installation. It preserves prior versions, preferences, logs and the driver. To roll back, open your previously installed 1.0 and enable/update its task if desired. See [testing checklist](TESTING.md).

## Attribution and license

The off sequence is adapted from [sergmuz/AMR5LedOff](https://github.com/sergmuz/AMR5LedOff), MIT, copyright 2026 sergmuz. See `LICENSE.txt` and `THIRD_PARTY_NOTICES.md`. The wrapper is distributed under the MIT license. The vendor utility and its resources are separate proprietary dependencies and are not covered by the MIT license. This is not an official manufacturer product.

## Build an executable / GitHub Actions

Run `GENERAR_EXE.cmd` on Windows to compile the source into `AMR5_LED_Control_11.exe` and record compiler output in `COMPILACION.log`. Close any running portable instance before rebuilding. The GitHub Actions workflow builds on a Windows runner on push to main, pull requests, or manual dispatch. Download the public package from [Releases](../../releases) when available, or the artifact `AMR5-LED-Control-1.1-Windows` from a successful Actions run. It is unsigned and excludes all vendor files; import those separately into `Original` before use. The workflow compiles only and never executes the hardware-control program. A successful push build on the main branch can publish the v1.1.0 release if it does not already exist.
