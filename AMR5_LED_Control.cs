// OFF sequence adapted from AMR5LedOff by sergmuz (MIT). See LICENSE.txt.
using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;
using System.Security.Principal;
using System.Text;
using System.Management;
using System.Security.Cryptography;
using System.Windows.Forms;
using Microsoft.Win32.SafeHandles;

class MainForm : Form {
    const string Version = "1.1";
    static readonly string LanguagePath=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"AMR5_LED_Control.language");
    static readonly bool English=ReadLanguage();
    static bool ReadLanguage(){try{if(File.Exists(LanguagePath)){string v=File.ReadAllText(LanguagePath).Trim();if(v=="en")return true;if(v=="es")return false;}}catch{}return !System.Globalization.CultureInfo.CurrentUICulture.TwoLetterISOLanguageName.Equals("es",StringComparison.OrdinalIgnoreCase);}
    static string T(string es,string en){return English?en:es;}
    void ChangeLanguage(bool english){
        if(worker.IsBusy){MessageBox.Show(this,T("Espera a que termine la operación.","Wait for the operation to finish."));return;}
        try{File.WriteAllText(LanguagePath,english?"en":"es");MessageBox.Show(this,"Idioma guardado. Cierra el panel desde Salir y ábrelo de nuevo.\r\nLanguage saved. Exit from the tray and reopen the panel.","Español / English");}
        catch(Exception ex){MessageBox.Show(this,ex.Message);}
    }

    const string OfficialName = "CYX_RGB_LED_Tool_V1.0.0.20";
    const string OfficialHash = "603096610160e49f5dd6b3b5e943e2273d5fb40f44a6ff02460f293a7dd1a856";
    const string DllHash = "b3cf8ac8499b4cf3be910c386188df9a298cc35909e9d312e3457bea2ebf80d7";
    const string BiosExpected = "V1.21_P4C4M43_VC3_EC_0_0_59_ChbTreey";
    [DllImport("user32.dll")] static extern IntPtr GetDlgItem(IntPtr h, int id);
    [DllImport("user32.dll")] static extern uint GetWindowThreadProcessId(IntPtr h, out uint pid);
    [DllImport("user32.dll", CharSet=CharSet.Unicode)] static extern int GetClassName(IntPtr h, StringBuilder name, int count);
    [DllImport("user32.dll")] static extern bool IsWindowEnabled(IntPtr h);
    [DllImport("user32.dll")] static extern bool IsWindowVisible(IntPtr h);
    [DllImport("user32.dll", SetLastError=true)] static extern IntPtr SendMessageTimeout(IntPtr h, uint msg, UIntPtr w, IntPtr l, uint flags, uint timeout, out UIntPtr result);
    [DllImport("user32.dll")] static extern bool ShowWindow(IntPtr h,int command);
    [DllImport("user32.dll")] static extern bool SetForegroundWindow(IntPtr h);
    [StructLayout(LayoutKind.Sequential)] struct RECT {public int Left,Top,Right,Bottom;}
    [DllImport("user32.dll")] static extern bool GetWindowRect(IntPtr h,out RECT r);
    [DllImport("user32.dll",SetLastError=true)] static extern bool SetWindowPos(IntPtr h,IntPtr after,int x,int y,int cx,int cy,uint flags);
    static readonly string[] LegacyNames = new string[]{"AMR5LedOff","LedOffAuto","AMR5_LED_Control_02_"+WindowsIdentity.GetCurrent().User.Value};
    static readonly string OfficialPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"Original",OfficialName+".exe");
    static readonly string OfficialDll = Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"Original","io.dll");
    static readonly byte[][] Commands = new byte[][] {
        new byte[] { 0x4E, 0x00, 0x2E },
        new byte[] { 0x4F, 0x00, 0x11 },
        new byte[] { 0x4E, 0x00, 0x2F },
        new byte[] { 0x4F, 0x00, 0x04 },
        new byte[] { 0x4E, 0x00, 0x2E },
        new byte[] { 0x4F, 0x00, 0x10 },
        new byte[] { 0x4E, 0x00, 0x2F },
        new byte[] { 0x4F, 0x00, 0xBD },
        new byte[] { 0x4E, 0x00, 0x2E },
        new byte[] { 0x4F, 0x00, 0x12 },
        new byte[] { 0x4E, 0x00, 0x2F },
        new byte[] { 0x4F, 0x00, 0x01 },
        new byte[] { 0x4E, 0x00, 0x2E },
        new byte[] { 0x4F, 0x00, 0x11 },
        new byte[] { 0x4E, 0x00, 0x2F },
        new byte[] { 0x4F, 0x00, 0x04 },
        new byte[] { 0x4E, 0x00, 0x2E },
        new byte[] { 0x4F, 0x00, 0x10 },
        new byte[] { 0x4E, 0x00, 0x2F },
        new byte[] { 0x4F, 0x00, 0xBF },
        new byte[] { 0x4E, 0x00, 0x2E },
        new byte[] { 0x4F, 0x00, 0x12 },
        new byte[] { 0x4E, 0x00, 0x2F },
        new byte[] { 0x4F, 0x00, 0x00 },
        new byte[] { 0x4E, 0x00, 0x2E },
        new byte[] { 0x4F, 0x00, 0x11 },
        new byte[] { 0x4E, 0x00, 0x2F },
        new byte[] { 0x4F, 0x00, 0x04 },
        new byte[] { 0x4E, 0x00, 0x2E },
        new byte[] { 0x4F, 0x00, 0x10 },
        new byte[] { 0x4E, 0x00, 0x2F },
        new byte[] { 0x4F, 0x00, 0x5C },
        new byte[] { 0x4E, 0x00, 0x2E },
        new byte[] { 0x4F, 0x00, 0x12 },
        new byte[] { 0x4E, 0x00, 0x2F },
        new byte[] { 0x4F, 0x00, 0x00 },
        new byte[] { 0x4E, 0x00, 0x2E },
        new byte[] { 0x4F, 0x00, 0x11 },
        new byte[] { 0x4E, 0x00, 0x2F },
        new byte[] { 0x4F, 0x00, 0x04 },
        new byte[] { 0x4E, 0x00, 0x2E },
        new byte[] { 0x4F, 0x00, 0x10 },
        new byte[] { 0x4E, 0x00, 0x2F },
        new byte[] { 0x4F, 0x00, 0xBE },
        new byte[] { 0x4E, 0x00, 0x2E },
        new byte[] { 0x4F, 0x00, 0x12 },
        new byte[] { 0x4E, 0x00, 0x2F },
        new byte[] { 0x4F, 0x00, 0x07 },
        new byte[] { 0x4E, 0x00, 0x2E },
        new byte[] { 0x4F, 0x00, 0x11 },
        new byte[] { 0x4E, 0x00, 0x2F },
        new byte[] { 0x4F, 0x00, 0x04 },
        new byte[] { 0x4E, 0x00, 0x2E },
        new byte[] { 0x4F, 0x00, 0x10 },
        new byte[] { 0x4E, 0x00, 0x2F },
        new byte[] { 0x4F, 0x00, 0xBE },
        new byte[] { 0x4E, 0x00, 0x2E },
        new byte[] { 0x4F, 0x00, 0x12 },
        new byte[] { 0x4E, 0x00, 0x2F },
        new byte[] { 0x4F, 0x00, 0x03 }
    };
    [DllImport("kernel32.dll", CharSet=CharSet.Unicode, SetLastError=true)]
    static extern SafeFileHandle CreateFile(string name, uint access, uint share, IntPtr security, uint disposition, uint flags, IntPtr template);
    [DllImport("kernel32.dll", SetLastError=true)]
    static extern bool DeviceIoControl(SafeFileHandle h, uint code, byte[] input, uint size, IntPtr output, uint outputSize, out uint returned, IntPtr overlapped);
    static readonly string Folder = AppDomain.CurrentDomain.BaseDirectory;
    static readonly string LogPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "AMR5_LED_Control.log");
    static readonly string TaskName = "AMR5_LED_Control_10_"+WindowsIdentity.GetCurrent().User.Value;
    readonly Button off, on, lastOn, log, enable, disable, legacy, minimize, rainbow, breath, cycle, diag;
    readonly ComboBox delay, startupMode;
    readonly CheckBox reduceFlash;
    int lastState=0, preferredStartup=0;
    bool preferQuiet=true;
    readonly Label state, taskState;
    readonly NotifyIcon tray;
    readonly ToolStripMenuItem trayOff, trayOn, trayLast, trayRainbow, trayBreath, trayCycle;
    readonly BackgroundWorker worker = new BackgroundWorker();
    bool quitting=false;
    int lastEffect=1001, pendingMode=0;
    int preferredDelay=1;
    static readonly string PreferencesPath=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"AMR5_LED_Control_RC3.settings");
    static readonly string OldPreferencesPath=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"AMR5_LED_Control_RC2.settings");
    static int[] ReadPreferences(){int[] values={1001,1,0,0,1};try{string path=File.Exists(PreferencesPath)?PreferencesPath:OldPreferencesPath;if(!File.Exists(path))return values;string[] lines=File.ReadAllLines(path);int n;for(int i=0;i<Math.Min(lines.Length,5);i++){if(!Int32.TryParse(lines[i],out n))continue;if((i==0&&IsEffect(n))||(i==1&&n>=0&&n<=3)||(i==2&&(n==0||IsEffect(n)))||(i==3&&n>=0&&n<=2)||(i==4&&(n==0||n==1)))values[i]=n;}}catch(Exception ex){Log(T("Preferencias: ","Preferences: ")+ex.Message);}return values;}
    static bool IsEffect(int id){return id==1001||id==1003||id==1004;}
    static string EffectName(int id){return id==1003?T("Respiración","Breathing"):id==1004?T("Cíclico","Cycle"):T("Arcoíris","Rainbow");}
    void LoadPreferences(){int[] v=ReadPreferences();lastEffect=v[0];preferredDelay=v[1];lastState=v[2];preferredStartup=v[3];preferQuiet=v[4]==1;}
    void SavePreferences(){try{File.WriteAllLines(PreferencesPath,new string[]{lastEffect.ToString(),preferredDelay.ToString(),lastState.ToString(),preferredStartup.ToString(),preferQuiet?"1":"0"});}catch(Exception ex){Log(T("No se guardaron preferencias: ","Could not save preferences: ")+ex.Message);}}
    void RefreshLast(){lastOn.Text=T("ENCENDER: ","TURN ON: ")+EffectName(lastEffect);trayLast.Text=T("Encender: ","Turn on: ")+EffectName(lastEffect);}

    MainForm() {
        LoadPreferences();
        Text="AMR5 LED Control — "+Version; ClientSize=new Size(750,725); MinimumSize=new Size(650,690); StartPosition=FormStartPosition.CenterScreen;
        Font=new Font("Segoe UI",10); AutoScaleMode=AutoScaleMode.Font; BackColor=Color.FromArgb(245,247,250); Icon=System.Drawing.Icon.ExtractAssociatedIcon(Application.ExecutablePath);
        var panel=new TableLayoutPanel {Dock=DockStyle.Fill,Padding=new Padding(20),ColumnCount=1,RowCount=15,AutoScroll=true};
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100));
        foreach(int h in new int[]{44,30,54,30,52,44,62,54,45,38,43,42,38,35}) panel.RowStyles.Add(new RowStyle(SizeType.Absolute,h));
        panel.RowStyles.Add(new RowStyle(SizeType.Percent,100)); Controls.Add(panel);
        var heading=new TableLayoutPanel{Dock=DockStyle.Fill,ColumnCount=2,RowCount=1,Margin=new Padding(0)};
        heading.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,72));heading.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,28));
        heading.Controls.Add(new Label{Text="AMR5 LED Control",Font=new Font("Segoe UI",22,FontStyle.Bold),Dock=DockStyle.Fill},0,0);
        var language=new ComboBox{Dock=DockStyle.Fill,DropDownStyle=ComboBoxStyle.DropDownList};language.Items.AddRange(new object[]{"Español","English"});language.SelectedIndex=English?1:0;language.SelectedIndexChanged+=delegate{ChangeLanguage(language.SelectedIndex==1);};heading.Controls.Add(language,1,0);panel.Controls.Add(heading,0,0);
        panel.Controls.Add(new Label{Text="Ryzen 7 5800U  |  Windows 11  |  "+Version,Dock=DockStyle.Fill},0,1);
        off=MakeButton(T("APAGAR LED RGB","TURN RGB OFF"),Color.FromArgb(169,39,45)); panel.Controls.Add(off,0,2);
        panel.Controls.Add(new Label{Text=T("Encender / seleccionar efecto (automatización experimental)","Turn on / select effect (experimental automation)"),Dock=DockStyle.Fill},0,3);
        var effects=new TableLayoutPanel{Dock=DockStyle.Fill,ColumnCount=3,RowCount=1,Margin=new Padding(0)};
        for(int i=0;i<3;i++)effects.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,33.333F));
        rainbow=MakeButton(T("ARCOÍRIS","RAINBOW"),Color.FromArgb(24,113,69));breath=MakeButton(T("RESPIRACIÓN","BREATHING"),Color.FromArgb(30,99,150));cycle=MakeButton(T("CÍCLICO","CYCLE"),Color.FromArgb(97,66,156));
        effects.Controls.Add(rainbow,0,0);effects.Controls.Add(breath,1,0);effects.Controls.Add(cycle,2,0);panel.Controls.Add(effects,0,4);
        var onRow=new TableLayoutPanel{Dock=DockStyle.Fill,ColumnCount=2,RowCount=1,Margin=new Padding(0)};
        onRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,50));onRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,50));
        lastOn=MakeButton(T("ENCENDER","TURN ON"),Color.FromArgb(24,113,69));on=new Button{Text=T("Programa oficial (manual)","Official utility (manual)"),Dock=DockStyle.Fill};onRow.Controls.Add(lastOn,0,0);onRow.Controls.Add(on,1,0);panel.Controls.Add(onRow,0,5);
        state=new Label{Text=T("Preparado. El LED del botón físico no se controla. Comprueba visualmente la iluminación.","Ready. The physical power-button LED is not controlled. Check the lighting visually."),Dock=DockStyle.Fill};panel.Controls.Add(state,0,6);
        taskState=new Label{Text=T("Consultando inicio automático...","Checking automatic startup..."),Dock=DockStyle.Fill};panel.Controls.Add(taskState,0,7);
        var opts=new TableLayoutPanel{Dock=DockStyle.Fill,ColumnCount=3,RowCount=1,Margin=new Padding(0)};
        opts.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,40));opts.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,40));opts.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,20));
        enable=new Button{Text=T("Activar / actualizar inicio","Enable / update startup"),Dock=DockStyle.Fill};disable=new Button{Text=T("Desactivar inicio","Disable startup"),Dock=DockStyle.Fill};
        delay=new ComboBox{Dock=DockStyle.Fill,DropDownStyle=ComboBoxStyle.DropDownList};delay.Items.AddRange(new object[]{"5 s","15 s","30 s","60 s"});delay.SelectedIndex=preferredDelay;
        opts.Controls.Add(enable,0,0);opts.Controls.Add(disable,1,0);opts.Controls.Add(delay,2,0);panel.Controls.Add(opts,0,8);
        var startupRow=new TableLayoutPanel{Dock=DockStyle.Fill,ColumnCount=2,RowCount=1,Margin=new Padding(0)};
        startupRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,60));startupRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,40));
        startupMode=new ComboBox{Dock=DockStyle.Fill,DropDownStyle=ComboBoxStyle.DropDownList};startupMode.Items.AddRange(new object[]{T("Al iniciar: apagar RGB","At logon: turn RGB off"),T("Al iniciar: encender último efecto","At logon: turn on last effect"),T("Al iniciar: recuperar último estado","At logon: restore last state")});startupMode.SelectedIndex=preferredStartup;
        reduceFlash=new CheckBox{Text=T("Reducir ventana original","Reduce official window flash"),Checked=preferQuiet,Dock=DockStyle.Fill};startupRow.Controls.Add(startupMode,0,0);startupRow.Controls.Add(reduceFlash,1,0);panel.Controls.Add(startupRow,0,9);
        legacy=new Button{Text=T("Gestionar tareas anteriores (AMR5LedOff y 0.2)","Manage previous tasks (AMR5LedOff and 0.2)"),Dock=DockStyle.Fill};panel.Controls.Add(legacy,0,10);
        var bottom=new TableLayoutPanel{Dock=DockStyle.Fill,ColumnCount=3,RowCount=1,Margin=new Padding(0)};
        for(int i=0;i<3;i++)bottom.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,33.333F));
        log=new Button{Text=T("Ver registro","View log"),Dock=DockStyle.Fill};diag=new Button{Text=T("Diagnóstico","Diagnostics"),Dock=DockStyle.Fill};minimize=new Button{Text=T("Ocultar en bandeja","Hide in tray"),Dock=DockStyle.Fill};
        bottom.Controls.Add(log,0,0);bottom.Controls.Add(diag,1,0);bottom.Controls.Add(minimize,2,0);panel.Controls.Add(bottom,0,11);
        panel.Controls.Add(new Label{Text=T("La tarea automática solo actúa al iniciar sesión. No instala controladores ni altera la BIOS.","The automatic task runs only at logon. It does not install drivers or change BIOS."),Font=new Font("Segoe UI",9),Dock=DockStyle.Fill},0,12);
        panel.Controls.Add(new Label{Text=T("Cerrar (X) oculta la ventana. Salir desde la bandeja finaliza el panel, no la tarea automática.","Close (X) hides the window. Exit from the tray closes the panel, not the startup task."),Font=new Font("Segoe UI",8),Dock=DockStyle.Fill},0,13);
        var menu=new ContextMenuStrip();menu.Items.Add(T("Abrir panel","Open panel"),null,delegate{RestorePanel();});
        trayOff=new ToolStripMenuItem(T("Apagar LED RGB","Turn RGB off"),null,delegate{StartOff();});menu.Items.Add(trayOff);
        trayLast=new ToolStripMenuItem(T("Encender","Turn on"),null,delegate{StartEffect(lastEffect);});menu.Items.Add(trayLast);
        trayRainbow=new ToolStripMenuItem(T("Arcoíris","Rainbow"),null,delegate{StartEffect(1001);});menu.Items.Add(trayRainbow);
        trayBreath=new ToolStripMenuItem(T("Respiración","Breathing"),null,delegate{StartEffect(1003);});menu.Items.Add(trayBreath);
        trayCycle=new ToolStripMenuItem(T("Cíclico","Cycle"),null,delegate{StartEffect(1004);});menu.Items.Add(trayCycle);
        trayOn=new ToolStripMenuItem(T("Abrir programa oficial","Open official utility"),null,delegate{OpenOriginal();});menu.Items.Add(trayOn);
        menu.Items.Add(new ToolStripSeparator());menu.Items.Add(T("Salir","Exit"),null,delegate{if(worker.IsBusy){Notify(T("Hay una operación en curso.","An operation is in progress."));return;}quitting=true;Close();});
        tray=new NotifyIcon{Icon=Icon,Text="AMR5 LED Control "+Version,ContextMenuStrip=menu,Visible=true};tray.DoubleClick+=delegate{RestorePanel();};
        RefreshLast();lastOn.Click+=delegate{StartEffect(lastEffect);};delay.SelectedIndexChanged+=delegate{preferredDelay=delay.SelectedIndex;SavePreferences();};startupMode.SelectedIndexChanged+=delegate{preferredStartup=startupMode.SelectedIndex;SavePreferences();};reduceFlash.CheckedChanged+=delegate{preferQuiet=reduceFlash.Checked;SavePreferences();};
        off.Click+=delegate{StartOff();};on.Click+=delegate{OpenOriginal();};log.Click+=delegate{OpenLog();};minimize.Click+=delegate{HidePanel();};
        rainbow.Click+=delegate{StartEffect(1001);};breath.Click+=delegate{StartEffect(1003);};cycle.Click+=delegate{StartEffect(1004);};
        diag.Click+=delegate{StartWork(-1,T("Consultando equipo y controlador (sin enviar órdenes)...","Checking hardware and driver (without sending commands)..."));};
        enable.Click+=delegate{EnableAuto();};disable.Click+=delegate{DisableAuto();};legacy.Click+=delegate{ManageLegacy();};
        worker.DoWork+=delegate(object sender,DoWorkEventArgs e){int mode=(int)e.Argument;e.Result=mode==0?TurnOff():mode==-1?Diagnose():RunEffect(mode,preferQuiet);};
        worker.RunWorkerCompleted+=delegate(object sender,RunWorkerCompletedEventArgs e){SetBusy(false);state.Text=e.Error==null?(string)e.Result:"Error: "+e.Error.Message; if(e.Error==null&&IsEffect(pendingMode)&&state.Text.StartsWith(T("Orden de efecto enviada","Effect command sent"),StringComparison.Ordinal)){lastEffect=pendingMode;lastState=pendingMode;RefreshLast();SavePreferences();}else if(e.Error==null&&pendingMode==0&&state.Text.StartsWith(T("Secuencia enviada sin errores","Sequence sent without errors"),StringComparison.Ordinal)){lastState=0;SavePreferences();}Log(state.Text);if(!Visible)Notify(state.Text);};
        FormClosing+=delegate(object sender,FormClosingEventArgs e){if(e.CloseReason==CloseReason.UserClosing&&!quitting){e.Cancel=true;HidePanel();}else if(worker.IsBusy&&e.CloseReason==CloseReason.UserClosing){e.Cancel=true;quitting=false;}};
        FormClosed+=delegate{tray.Visible=false;tray.Dispose();};
        Shown+=delegate{RefreshTasks();};
    }
    Button MakeButton(string t,Color c){return new Button{Text=t,BackColor=c,ForeColor=Color.White,FlatStyle=FlatStyle.Flat,Dock=DockStyle.Fill,Font=new Font("Segoe UI",10,FontStyle.Bold)};}
    void RestorePanel(){Show();WindowState=FormWindowState.Normal;Activate();if(!worker.IsBusy)RefreshTasks();}
    void HidePanel(){Hide();Notify(T("Sigue disponible junto al reloj de Windows.","Still available in the Windows system tray."));}
    void Notify(string msg){tray.BalloonTipTitle="AMR5 LED Control";tray.BalloonTipText=msg;tray.ShowBalloonTip(3000);}
    void SetBusy(bool busy){off.Enabled=on.Enabled=lastOn.Enabled=rainbow.Enabled=breath.Enabled=cycle.Enabled=diag.Enabled=!busy;trayOff.Enabled=trayOn.Enabled=trayLast.Enabled=trayRainbow.Enabled=trayBreath.Enabled=trayCycle.Enabled=!busy;enable.Enabled=disable.Enabled=legacy.Enabled=delay.Enabled=startupMode.Enabled=reduceFlash.Enabled=!busy;if(!busy)RefreshTasks();}
    void StartWork(int mode,string message){if(worker.IsBusy)return;pendingMode=mode;SetBusy(true);state.Text=message;worker.RunWorkerAsync(mode);}
    void StartOff(){StartWork(0,T("Enviando la secuencia de apagado...","Sending the off sequence..."));}
    void StartEffect(int id){StartWork(id,T("Solicitando efecto al programa oficial...","Requesting effect from the official utility..."));}
    static string HashFile(string p){using(var h=SHA256.Create())using(var f=File.OpenRead(p))return BitConverter.ToString(h.ComputeHash(f)).Replace("-","").ToLowerInvariant();}
    static void CheckOfficial(){if(!File.Exists(OfficialPath)||!File.Exists(OfficialDll))throw new FileNotFoundException(T("Faltan archivos oficiales. Consulta README.md para importar la versión 1.0.0.20.","Official files missing. See README.md to import version 1.0.0.20."));if(HashFile(OfficialPath)!=OfficialHash||HashFile(OfficialDll)!=DllHash)throw new InvalidOperationException(T("Los archivos oficiales no coinciden con los verificados. Importa el paquete original 1.0.0.20 como indica el README.","Official files do not match the verified version. Import the original 1.0.0.20 package as described in README."));}
    static string ReadWmi(string query,string property){using(var s=new ManagementObjectSearcher(query))using(var rows=s.Get()){foreach(ManagementObject row in rows){using(row){return Convert.ToString(row[property]);}}}return "";}
    static string VerifyHardware(){string bios=ReadWmi("SELECT SMBIOSBIOSVersion FROM Win32_BIOS","SMBIOSBIOSVersion");string cpu=ReadWmi("SELECT Name FROM Win32_Processor","Name");Log("BIOS: "+bios+" | CPU: "+cpu);if(!String.Equals(bios,BiosExpected,StringComparison.OrdinalIgnoreCase)||cpu.IndexOf("Ryzen 7 5800U",StringComparison.OrdinalIgnoreCase)<0)throw new InvalidOperationException(T("Equipo o BIOS diferente del AMR5 probado. Operación cancelada; no se han enviado órdenes.","Hardware or BIOS differs from the tested AMR5. Operation cancelled; no commands sent."));return T("BIOS y CPU coinciden","BIOS and CPU match");}
    static string Diagnose(){try{string match=VerifyHardware();CheckOfficial();string service=ReadWmi("SELECT State FROM Win32_SystemDriver WHERE Name='inpoutx64'","State");string r=match+T("; archivos oficiales íntegros; servicio inpoutx64: ","; official files verified; inpoutx64 service: ")+(service==""?T("no encontrado con ese nombre","not found under that name"):service)+T(". No se han enviado órdenes.",". No commands were sent.");Log(r);return r;}catch(Exception ex){return T("Diagnóstico: ","Diagnostics: ")+ex.Message;}}
    void OpenOriginal(){if(worker.IsBusy)return;try{CheckOfficial();Process.Start(new ProcessStartInfo(OfficialPath){WorkingDirectory=Path.GetDirectoryName(OfficialPath),UseShellExecute=true});state.Text=T("Selecciona Rainbow, Cycle o Breathing en la ventana original. Ciérrala antes de apagar.","Select Rainbow, Cycle or Breathing in the official window. Close it before turning off.");}catch(Exception ex){state.Text=ex.Message;if(!Visible)Notify(state.Text);}}
    static string WindowClass(IntPtr h){var b=new StringBuilder(256);GetClassName(h,b,b.Capacity);return b.ToString();}
    static bool OwnedButton(IntPtr parent,int id,int pid,out IntPtr button){button=GetDlgItem(parent,id);uint actual;if(button==IntPtr.Zero)return false;GetWindowThreadProcessId(button,out actual);return actual==(uint)pid&&String.Equals(WindowClass(button),"Button",StringComparison.OrdinalIgnoreCase)&&IsWindowVisible(button)&&IsWindowEnabled(button);}
    static string RunEffect(int id,bool quiet){
        if(id!=1001&&id!=1003&&id!=1004)throw new ArgumentException(T("Efecto no permitido.","Effect not allowed."));
        using(var gate=new Mutex(false,@"Local\AMR5_LED_Control_Hardware")){bool held=false;try{try{held=gate.WaitOne(0);}catch(AbandonedMutexException){held=true;}if(!held)return "Otra operación RGB está en curso.";
            VerifyHardware();CheckOfficial();
            // Never send messages to an already-running, unverified process.
            foreach(string name in new string[]{OfficialName,"CYX_RGB_LED_Tool_V1.0.0.19","AMR5LedOff","LedOffAuto"}){Process[] ps=Process.GetProcessesByName(name);bool found=ps.Length>0;foreach(Process x in ps)x.Dispose();if(found)return T("Cierra primero el otro controlador RGB y vuelve a intentar.","Close the other RGB controller first and try again.");}
            using(Process proc=Process.Start(new ProcessStartInfo(OfficialPath){WorkingDirectory=Path.GetDirectoryName(OfficialPath),UseShellExecute=false})){
                if(proc==null)return T("No se pudo abrir el programa oficial.","Could not open the official utility.");
                IntPtr parent=IntPtr.Zero,button=IntPtr.Zero;
                for(int i=0;i<50;i++){if(proc.HasExited)return T("El programa oficial se cerró antes de localizar el efecto.","The official utility closed before the effect was located.");proc.Refresh();parent=proc.MainWindowHandle;uint owner=0;if(parent!=IntPtr.Zero)GetWindowThreadProcessId(parent,out owner);if(owner==(uint)proc.Id&&OwnedButton(parent,id,proc.Id,out button))break;button=IntPtr.Zero;Thread.Sleep(200);}
                if(button==IntPtr.Zero)return T("No se localizó un botón compatible. Usa la ventana oficial abierta para encender manualmente.","No compatible button found. Use the open official window to turn on manually.");
                RECT originalRect;bool moved=false;bool haveRect=GetWindowRect(parent,out originalRect);
                if(quiet&&haveRect){Rectangle desktop=SystemInformation.VirtualScreen;moved=SetWindowPos(parent,IntPtr.Zero,desktop.Right+40,desktop.Top,0,0,0x0015);}
                try{
                ShowWindow(parent,9);SetForegroundWindow(parent);UIntPtr result;Log(T("Efecto oficial: botón ","Official effect: button ")+id+"; PID "+proc.Id);
                if(SendMessageTimeout(button,0x00F5,UIntPtr.Zero,IntPtr.Zero,2,5000,out result)==IntPtr.Zero)return T("No se confirmó la entrega al botón oficial. Usa la ventana oficial para seleccionar el efecto.","Delivery to the official button was not confirmed. Select the effect in the official window.");
                if(!proc.HasExited){uint owner=0;GetWindowThreadProcessId(parent,out owner);if(owner==(uint)proc.Id)ShowWindow(parent,7);} // SW_SHOWMINNOACTIVE after the validated effect click
                Thread.Sleep(1500);
                if(!proc.HasExited){IntPtr exit;uint owner=0;GetWindowThreadProcessId(parent,out owner);if(owner==(uint)proc.Id&&OwnedButton(parent,1005,proc.Id,out exit))SendMessageTimeout(exit,0x00F5,UIntPtr.Zero,IntPtr.Zero,2,3000,out result);}
                if(!proc.HasExited&&!proc.WaitForExit(2000)){
                    // If the minimized dialog did not close, retry only Exit in the original active state.
                    uint owner=0;GetWindowThreadProcessId(parent,out owner);
                    if(owner==(uint)proc.Id){ShowWindow(parent,9);SetForegroundWindow(parent);IntPtr exit;if(OwnedButton(parent,1005,proc.Id,out exit))SendMessageTimeout(exit,0x00F5,UIntPtr.Zero,IntPtr.Zero,2,3000,out result);}
                    if(!proc.HasExited&&!proc.WaitForExit(2000))return T("Orden de efecto enviada. Comprueba los LED y cierra la ventana oficial antes de apagar.","Effect command sent. Check the LEDs and close the official window before turning off.");
                }
                return T("Orden de efecto enviada mediante el programa oficial. Comprueba visualmente los LED.","Effect command sent using the official utility. Check the LEDs visually.");
                }finally{if(moved&&!proc.HasExited){uint owner=0;GetWindowThreadProcessId(parent,out owner);if(owner==(uint)proc.Id){SetWindowPos(parent,IntPtr.Zero,originalRect.Left,originalRect.Top,0,0,0x0015);ShowWindow(parent,9);}}}
            }
        }finally{if(held)gate.ReleaseMutex();}}
    }
    void OpenLog(){try{if(!File.Exists(LogPath))File.WriteAllText(LogPath,T("Sin operaciones registradas.\r\n","No operations logged.\r\n"));Process.Start("notepad.exe","\""+LogPath+"\"");}catch(Exception ex){state.Text=ex.Message;}}
    static void Log(string text){try{using(var gate=new Mutex(false,@"Local\AMR5_LED_Control_Log")){bool held=false;try{try{held=gate.WaitOne(1000);}catch(AbandonedMutexException){held=true;}if(!held)return;if(File.Exists(LogPath)&&new FileInfo(LogPath).Length>1048576){string old=LogPath+".old";if(File.Exists(old))File.Delete(old);File.Move(LogPath,old);}File.AppendAllText(LogPath,DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff")+"  "+text+Environment.NewLine);}finally{if(held)gate.ReleaseMutex();}}}catch{}}
    static dynamic Scheduler(){dynamic service=Activator.CreateInstance(Type.GetTypeFromProgID("Schedule.Service"));service.Connect();return service;}
    static bool MissingTask(Exception ex){
        for(Exception e=ex;e!=null;e=e.InnerException){uint code=unchecked((uint)e.HResult);if(code==0x80070002U||code==0x80070490U)return true;}
        return false;
    }
    static dynamic FindTask(dynamic folder,string name){
        try{return folder.GetTask(name);}catch(Exception ex){if(MissingTask(ex)){Log(T("Tarea no registrada: ","Task not registered: ")+name);return null;}throw;}
    }
    void RefreshTasks(){
        try{
            dynamic svc=Scheduler();dynamic root=svc.GetFolder("\\");dynamic task=FindTask(root,TaskName);
            bool active=task!=null&&(bool)task.Enabled;string status=active?T("ACTIVADO","ENABLED"):T("DESACTIVADO","DISABLED");
            if(active){try{string p=(string)task.Definition.Actions.Item(1).Path;if(!String.Equals(p,Application.ExecutablePath,StringComparison.OrdinalIgnoreCase))status+=T(" (otra carpeta; vuelve a activar)"," (different folder; enable again)");string arg=(string)task.Definition.Actions.Item(1).Arguments;status+=" | "+(arg=="--auto-on"?T("encender","turn on"):arg=="--auto-restore"?T("recuperar estado","restore state"):T("apagar","turn off"));string registeredDelay=(string)task.Definition.Triggers.Item(1).Delay;status+=T(" | espera "," | wait ")+registeredDelay.Replace("PT","").Replace("S"," s");}catch(Exception ex){Log(T("Detalle de tarea: ","Task details: ")+ex.Message);status+=T(" (detalle no disponible)"," (details unavailable)");}}
            int old=0,errors=0;foreach(string name in LegacyNames){try{dynamic t=FindTask(root,name);if(t!=null&&(bool)t.Enabled)old++;}catch(Exception ex){errors++;Log(T("Consulta tarea ","Query task ")+name+": "+ex.Message);}}
            taskState.Text=T("Inicio automático: ","Automatic startup: ")+status+(old>0?T(". Hay ",". There are ")+old+T(" tarea(s) antigua(s) activa(s)."," active legacy task(s)."):T(". Sin tareas antiguas activas detectadas.",". No active legacy tasks detected."))+(errors>0?T(" No se pudieron consultar "," Could not query ")+errors+T(" tarea(s)."," task(s)."):"");
            enable.Enabled=errors==0;disable.Enabled=task!=null;legacy.Enabled=true;
        }catch(Exception ex){taskState.Text=T("No se pudo consultar el Programador de tareas: ","Could not query Task Scheduler: ")+ex.Message;enable.Enabled=false;disable.Enabled=false;legacy.Enabled=true;Log(taskState.Text);}
    }
    static void CheckAutoLocation(){
        string pf=Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles).TrimEnd(Path.DirectorySeparatorChar)+Path.DirectorySeparatorChar;
        string exe=Path.GetFullPath(Application.ExecutablePath);
        if(!exe.StartsWith(pf,StringComparison.OrdinalIgnoreCase))throw new InvalidOperationException(T("Por seguridad, el inicio automático elevado requiere copiar la carpeta completa a Archivos de programa (Program Files) y abrir el programa desde allí. El uso manual sigue siendo portable.","For security, elevated startup requires installing in Program Files and opening the application there. Manual portable use is still available."));
        // Reject directory junctions/symlinks and linked executable in the task path.
        if((File.GetAttributes(exe)&FileAttributes.ReparsePoint)!=0)throw new InvalidOperationException(T("El ejecutable es un enlace; no se registra la tarea.","The executable is a link; task not registered."));
        for(DirectoryInfo d=new DirectoryInfo(Path.GetDirectoryName(exe));d!=null;d=d.Parent){if((d.Attributes&FileAttributes.ReparsePoint)!=0)throw new InvalidOperationException(T("La ruta contiene un enlace; no se registra la tarea.","The path contains a link; task not registered."));}
    }
    void EnableAuto(){try{dynamic svc=Scheduler();dynamic root=svc.GetFolder("\\");foreach(string name in LegacyNames){dynamic t=FindTask(root,name);if(t!=null&&(bool)t.Enabled){MessageBox.Show(this,T("Desactiva primero la tarea antigua desde Gestionar tareas anteriores, para evitar dos apagados simultáneos.","Disable the old task using Manage previous tasks first to avoid concurrent RGB operations."),T("Inicio automático","Automatic startup"),MessageBoxButtons.OK,MessageBoxIcon.Information);return;}}
        int[] options={5,15,30,60}; int seconds=options[delay.SelectedIndex];
        VerifyHardware();CheckAutoLocation();
        string modeText=preferredStartup==1?T("encender los RGB","turn RGB on"):preferredStartup==2?T("recuperar el último estado RGB solicitado","restore the last requested RGB state"):T("apagar los RGB","turn RGB off");
        if(MessageBox.Show(this,T("¿Crear o actualizar una tarea para ","Create or update a task to ")+modeText+" "+seconds+T(" segundos después de iniciar sesión en tu cuenta? Se ejecutará con permisos de administrador; al encender puede verse brevemente el programa oficial. Usa una carpeta local protegida y no la muevas mientras esté activada."," seconds after signing into your account? It runs with administrator privileges; the official window may briefly appear when turning on. Use a protected local folder and do not move it while enabled."),T("Inicio automático","Automatic startup"),MessageBoxButtons.YesNo,MessageBoxIcon.Question)!=DialogResult.Yes)return;
        string sid=WindowsIdentity.GetCurrent().User.Value;dynamic def=svc.NewTask(0);def.RegistrationInfo.Description=T("AMR5 LED Control 1.1: aplicar preferencia RGB al iniciar sesión, a petición del usuario.","AMR5 LED Control 1.1: apply RGB preference at logon, at the user's request.");def.Principal.UserId=sid;def.Principal.LogonType=3;def.Principal.RunLevel=1;def.Settings.Enabled=true;def.Settings.DisallowStartIfOnBatteries=false;def.Settings.StopIfGoingOnBatteries=false;def.Settings.ExecutionTimeLimit="PT2M";def.Settings.StartWhenAvailable=false;def.Settings.MultipleInstances=2;
        dynamic trigger=def.Triggers.Create(9);trigger.UserId=sid;trigger.Delay="PT"+seconds+"S";trigger.Enabled=true;dynamic action=def.Actions.Create(0);action.Path=Application.ExecutablePath;action.Arguments=preferredStartup==1?"--auto-on":preferredStartup==2?"--auto-restore":"--auto-off";action.WorkingDirectory=Folder;
        root.RegisterTaskDefinition(TaskName,def,6,sid,null,3,null);Log(T("Inicio automático activado: ","Automatic startup enabled: ")+Application.ExecutablePath);state.Text=T("Inicio automático activado. Comprueba el funcionamiento tras cerrar sesión o reiniciar.","Automatic startup enabled. Check it after signing out or restarting.");
    }catch(Exception ex){state.Text=T("No se pudo activar: ","Could not enable: ")+ex.Message;Log(state.Text);}finally{RefreshTasks();}}
    void DisableAuto(){try{dynamic svc=Scheduler();dynamic root=svc.GetFolder("\\");dynamic task=FindTask(root,TaskName);if(task!=null){if(MessageBox.Show(this,T("¿Eliminar la tarea de inicio automático común de AMR5 LED Control?","Remove the shared AMR5 LED Control automatic startup task?"),T("Inicio automático","Automatic startup"),MessageBoxButtons.YesNo,MessageBoxIcon.Question)!=DialogResult.Yes)return;root.DeleteTask(TaskName,0);Log(T("Inicio automático desactivado","Automatic startup disabled"));}state.Text=T("Inicio automático desactivado. Las tareas anteriores no se modifican.","Automatic startup disabled. Previous tasks are unchanged.");}catch(Exception ex){state.Text=T("No se pudo desactivar: ","Could not disable: ")+ex.Message;Log(state.Text);}finally{RefreshTasks();}}
    void ManageLegacy(){
        try{
            dynamic svc=Scheduler();dynamic root=svc.GetFolder("\\");int found=0,changed=0,errors=0;
            foreach(string name in LegacyNames){
                try{
                    dynamic t=FindTask(root,name);if(t==null)continue;found++;bool active=(bool)t.Enabled;
                    if(!active)continue;
                    if(MessageBox.Show(this,T("La tarea ","The task ")+name+T(" está activa. ¿Desactivarla? No se eliminará y podrás reactivarla desde Windows."," is active. Disable it? It will not be deleted and you can enable it again in Windows."),T("Tarea anterior","Previous task"),MessageBoxButtons.YesNo,MessageBoxIcon.Question)==DialogResult.Yes){t.Enabled=false;changed++;Log(T("Tarea antigua desactivada: ","Legacy task disabled: ")+name);}
                }catch(Exception ex){errors++;Log(T("Error en tarea antigua ","Error in legacy task ")+name+": "+ex.Message);}
            }
            state.Text=found==0&&errors==0?T("No se encontraron tareas anteriores con los nombres conocidos.","No previous tasks with known names were found."):T("Tareas anteriores encontradas: ","Previous tasks found: ")+found+T("; desactivadas: ","; disabled: ")+changed+T("; errores: ","; errors: ")+errors+". "+(errors>0?T("Consulta el registro.","See the log."):T("Consulta el estado en el panel.","Check the panel status."));
        }catch(Exception ex){state.Text=T("No se pudieron gestionar las tareas: ","Could not manage tasks: ")+ex.Message;Log(state.Text);}finally{RefreshTasks();}
    }
    static string TurnOff(){
        using (var gate = new Mutex(false, @"Local\AMR5_LED_Control_Hardware")) {
            bool held=false;
            try {
                try {held=gate.WaitOne(0);} catch(AbandonedMutexException){held=true;}
                if(!held) return T("Otra operación RGB está en curso.","Another RGB operation is in progress.");
                VerifyHardware();
                return TurnOffCore();
            } finally {if(held)gate.ReleaseMutex();}
        }
    }
    static string TurnOffCore(){
        // Avoid competing with the original application if still open.
        foreach(string name in new string[]{"CYX_RGB_LED_Tool_V1.0.0.20","CYX_RGB_LED_Tool_V1.0.0.19","AMR5LedOff","LedOffAuto"}) {
            Process[] originals=Process.GetProcessesByName(name);
            bool found=originals.Length>0; foreach(Process p in originals)p.Dispose();
            if(found){Log(T("Operación omitida: otro controlador abierto: ","Operation skipped: another controller is open: ")+name);return T("Cierra el otro programa RGB (","Close the other RGB program (")+name+T(") y vuelve a intentar.",") and try again.");}
        }
        Log(T("Inicio apagado","Starting off sequence")); SafeFileHandle h=null; int err=0;
        for(int i=0;i<5;i++){h=CreateFile(@"\\.\inpoutx64",0x40000000,0,IntPtr.Zero,3,0x80,IntPtr.Zero); if(!h.IsInvalid)break;err=Marshal.GetLastWin32Error();h.Dispose();h=null;Thread.Sleep(600);}
        if(h==null){Log(T("No se pudo abrir el dispositivo: ","Could not open the device: ")+err);return T("No se pudo abrir el controlador (error ","Could not open the driver (error ")+err+T("). Abre y cierra el programa original y vuelve a probar. No desactives protecciones.","). Open and close the official utility and retry. Do not disable security protections.");}
        using(h){for(int pass=0;pass<3;pass++){for(int i=0;i<Commands.Length;i++){uint returned;if(!DeviceIoControl(h,0x9C402008,Commands[i],3,IntPtr.Zero,0,out returned,IntPtr.Zero)){int code=Marshal.GetLastWin32Error();Log(T("Error paso ","Error pass ")+(pass+1)+T(" instrucción "," command ")+i+": "+code);return T("Apagado interrumpido por error ","Off sequence interrupted by error ")+code+T(". Consulta el registro.",". See the log.");}Thread.Sleep(2);}Thread.Sleep(80);}}
        Log(T("Fin apagado; 180 envíos sin errores","Off sequence finished; 180 successful sends"));
        return T("Secuencia enviada sin errores. Comprueba visualmente que los LED RGB están apagados.","Sequence sent without errors. Check visually that the RGB LEDs are off.");
    }
    static readonly string InstallDir=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles),"AMR5 LED Control 1.1");
    const string InstallExe="AMR5_LED_Control_11.exe";
    static readonly string[][] OfficialAssets=new string[][] {
        new string[]{"Original\\CYX_RGB_LED_Tool_V1.0.0.20.exe","603096610160e49f5dd6b3b5e943e2273d5fb40f44a6ff02460f293a7dd1a856"},
        new string[]{"Original\\io.dll","b3cf8ac8499b4cf3be910c386188df9a298cc35909e9d312e3457bea2ebf80d7"},
        new string[]{"Original\\skin_Cn\\01_On_0.ico","5f9062d8c1c4a1f0efd4499f345ac44cff15f9730e15569157372e76f9db7ed2"},
        new string[]{"Original\\skin_Cn\\01_On_1.ico","51b47bbd90d373502af2e08de094dfb3c98e84bb1a8f0c6831f6986203fc01c9"},
        new string[]{"Original\\skin_Cn\\02_Static_0.ico","fb31778003a41454c259889b773383089528e1c560eee229f8429ff7ec68d5a1"},
        new string[]{"Original\\skin_Cn\\02_Static_1.ico","061c30c04222191df77d06bbe47fcaeedcfedbaaa1f6d7663d6e0539aba351f6"},
        new string[]{"Original\\skin_Cn\\03_Breath_0.ico","b302badc10d5393794998dfabcefbcd053ffdc9d8660320e2d82c012da2bad6b"},
        new string[]{"Original\\skin_Cn\\03_Breath_1.ico","5a60336cf56ebe9597b50020c45cecaac70bf3d8b70e47e14e2e635f991134cc"},
        new string[]{"Original\\skin_Cn\\04_ColorLoop_0.ico","c721707d1cd59841e6b0c496b223b5a43daf92aa868e2f1f0b95b0ceec7598f4"},
        new string[]{"Original\\skin_Cn\\04_ColorLoop_1.ico","121a45dd5ceef35be4e4b9504dadb24eccf70e8460f1a586f9282eec5f31c5d1"},
        new string[]{"Original\\skin_Cn\\05_RainBow_0.ico","73dd4df060e6d229289fd124837408ee5136d4d5cc8d10627b1d79270263f5fd"},
        new string[]{"Original\\skin_Cn\\05_RainBow_1.ico","1bfca4ff07060df58e425369ef3ada78165a97130cb2aba2e61150ff8027a335"},
        new string[]{"Original\\skin_Cn\\06_Exit.ico","0eae664ac1993aa5486316ea7e0b463aff2df67c8a09e0e370955be54fbea2d6"},
        new string[]{"Original\\skin_Cn\\07_Min.ico","3a4317d117988aa63d2a6aaa9d641fcfba9a05fc9df7944b22f8b8145da10771"},
        new string[]{"Original\\skin_Cn\\0_BackGround_V0.bmp","adb08de6d2ee42278e444ff2862ebcccae48c7e5cfac31c5acb8be41c2d07feb"},
        new string[]{"Original\\skin_En\\01_On_0.ico","5f9062d8c1c4a1f0efd4499f345ac44cff15f9730e15569157372e76f9db7ed2"},
        new string[]{"Original\\skin_En\\01_On_1.ico","51b47bbd90d373502af2e08de094dfb3c98e84bb1a8f0c6831f6986203fc01c9"},
        new string[]{"Original\\skin_En\\02_Static_0.ico","fb31778003a41454c259889b773383089528e1c560eee229f8429ff7ec68d5a1"},
        new string[]{"Original\\skin_En\\02_Static_1.ico","061c30c04222191df77d06bbe47fcaeedcfedbaaa1f6d7663d6e0539aba351f6"},
        new string[]{"Original\\skin_En\\03_Breath_0.ico","987a996ddcc1992ed630779310c73934068bda7c1babe0b2cf37216f5efa5c62"},
        new string[]{"Original\\skin_En\\03_Breath_1.ico","efd3d497c1206f6f3852c510fcbffa43b44becc9fee800e490febb2470dc76d9"},
        new string[]{"Original\\skin_En\\04_ColorLoop_0.ico","7ad3c6853e8a3710482eabdb032c0d41f23049181f78337e15a6ac1d9bdfbefd"},
        new string[]{"Original\\skin_En\\04_ColorLoop_1.ico","fe434533665c2b6541960884d6eed031ef9c4eb4b521a3b50cc902c835d51dcd"},
        new string[]{"Original\\skin_En\\05_RainBow_0.ico","6342bb1cb7b15d873c428de7e4277f4fc5191cab0c53a2eca4117e0181bec71a"},
        new string[]{"Original\\skin_En\\05_RainBow_1.ico","f46a93758c58e787a591b12c0e14d10af9cf66f5dc2d13fd23891f0bda4987df"},
        new string[]{"Original\\skin_En\\06_Exit.ico","0eae664ac1993aa5486316ea7e0b463aff2df67c8a09e0e370955be54fbea2d6"},
        new string[]{"Original\\skin_En\\07_Min.ico","3a4317d117988aa63d2a6aaa9d641fcfba9a05fc9df7944b22f8b8145da10771"},
        new string[]{"Original\\skin_En\\0_BackGround_V0.bmp","adb08de6d2ee42278e444ff2862ebcccae48c7e5cfac31c5acb8be41c2d07feb"}
    };
    static readonly string[] ExtraFiles={"README.md","README.es.md","LICENSE.txt","THIRD_PARTY_NOTICES.md","TESTING.md"};
    static string InstalledExe(){return Path.Combine(InstallDir,InstallExe);}
    static void CheckNoLink(string path){for(DirectoryInfo d=new DirectoryInfo(path);d!=null;d=d.Parent){if(d.Exists&&(d.Attributes&FileAttributes.ReparsePoint)!=0)throw new IOException(T("Ruta enlazada no permitida: ","Linked path is not allowed: ")+d.FullName);}}
    static void CheckFileNoLink(string path){CheckNoLink(Path.GetDirectoryName(path));if(File.Exists(path)&&(File.GetAttributes(path)&FileAttributes.ReparsePoint)!=0)throw new IOException(T("Archivo enlazado no permitido: ","Linked file is not allowed: ")+path);}
    static string[] ShortcutPaths(){return new string[]{Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory),"AMR5 LED Control 1.1.lnk"),Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Programs),"AMR5 LED Control 1.1.lnk")};}
    static void CreateShortcut(string path){CheckFileNoLink(path);if(File.Exists(path))return;dynamic shell=Activator.CreateInstance(Type.GetTypeFromProgID("WScript.Shell"));dynamic link=shell.CreateShortcut(path);link.TargetPath=InstalledExe();link.WorkingDirectory=InstallDir;link.Description=T("Panel AMR5 LED Control","AMR5 LED Control panel");link.IconLocation=InstalledExe()+",0";link.Save();}
    static void DeleteShortcut(string path){CheckFileNoLink(path);if(!File.Exists(path))return;dynamic shell=Activator.CreateInstance(Type.GetTypeFromProgID("WScript.Shell"));dynamic link=shell.CreateShortcut(path);if(String.Equals((string)link.TargetPath,InstalledExe(),StringComparison.OrdinalIgnoreCase))File.Delete(path);}
    static int InstallPackage(){try{
        VerifyHardware();CheckOfficial();CheckNoLink(InstallDir);if(Directory.Exists(InstallDir))throw new IOException(T("La carpeta 1.1 ya existe. Usa el acceso directo existente o desinstala antes de reinstalar.","The installation folder already exists. Use the existing shortcut or uninstall before reinstalling."));
        foreach(string[] entry in OfficialAssets){string src=Path.Combine(Folder,entry[0]);CheckFileNoLink(src);if(HashFile(src)!=entry[1])throw new IOException(T("Archivo original no coincide: ","Official file does not match: ")+entry[0]);}
        if(MessageBox.Show(T("¿Instalar 1.1 en ","Install 1.1 in ")+InstallDir+T(" y crear accesos directos para tu cuenta? La tarea de la versión anterior no se cambia hasta activar el inicio desde 1.1."," and create shortcuts for your account? The previous startup task is unchanged until you enable startup in 1.1."),T("Instalar AMR5","Install AMR5"),MessageBoxButtons.YesNo,MessageBoxIcon.Question)!=DialogResult.Yes)return 0;
        Directory.CreateDirectory(InstallDir);CheckNoLink(InstallDir);
        File.Copy(Application.ExecutablePath,InstalledExe(),false);
        foreach(string[] entry in OfficialAssets){string dst=Path.Combine(InstallDir,entry[0]);Directory.CreateDirectory(Path.GetDirectoryName(dst));CheckFileNoLink(dst);File.Copy(Path.Combine(Folder,entry[0]),dst,false);if(HashFile(dst)!=entry[1])throw new IOException(T("Copia no válida: ","Invalid copy: ")+entry[0]);}
        foreach(string name in ExtraFiles){string src=Path.Combine(Folder,name);CheckFileNoLink(src);if(File.Exists(src))File.Copy(src,Path.Combine(InstallDir,name),false);}
        foreach(string shortcut in ShortcutPaths())CreateShortcut(shortcut);
        MessageBox.Show(T("Instalado. Abre AMR5 LED Control 1.1 desde el escritorio. Cierra la versión anterior antes de abrirlo y actualiza la tarea desde el panel si la deseas.","Installed. Open AMR5 LED Control 1.1 from the desktop. Close the previous version first and update startup in the new panel if desired."),T("Instalación completada","Installation completed"));return 0;
    }catch(Exception ex){Log(T("Instalador: ","Installer: ")+ex.Message);MessageBox.Show(ex.Message+T(" Si quedó una instalación parcial, usa DESINSTALAR_AMR5.cmd desde el paquete portable."," If installation was partial, run DESINSTALAR_AMR5.cmd from the portable package."),T("Instalación no completada","Installation not completed"));return 6;}}
    static int UninstallPackage(){try{
        CheckNoLink(InstallDir);if(String.Equals(Path.GetFullPath(Application.ExecutablePath),InstalledExe(),StringComparison.OrdinalIgnoreCase))throw new IOException(T("Ejecuta DESINSTALAR_AMR5.cmd desde la copia portable, fuera de Archivos de programa.","Run DESINSTALAR_AMR5.cmd from the portable copy outside Program Files."));
        if(MessageBox.Show(T("Cierra 1.1 desde Salir en la bandeja. ¿Eliminar únicamente su instalación y su tarea si apunta a 1.1? Se conserva la versión anterior, además del controlador y tus preferencias.","Exit 1.1 from the tray. Remove only its installation and its startup task if it points to 1.1? Previous versions, the driver and your preferences are kept."),T("Desinstalar AMR5","Uninstall AMR5"),MessageBoxButtons.YesNo,MessageBoxIcon.Question)!=DialogResult.Yes)return 0;
        using(var gate=new Mutex(false,@"Local\AMR5_LED_Control_UI")){bool held=false;try{try{held=gate.WaitOne(0);}catch(AbandonedMutexException){held=true;}if(!held)throw new IOException(T("Hay un panel AMR5 abierto. Ciérralo desde la bandeja.","An AMR5 panel is open. Close it from the tray."));
        dynamic svc=Scheduler();dynamic root=svc.GetFolder("\\");dynamic task=FindTask(root,TaskName);
        if(task!=null&&String.Equals((string)task.Definition.Actions.Item(1).Path,InstalledExe(),StringComparison.OrdinalIgnoreCase)){task.Enabled=false;if((int)task.State==4)throw new IOException(T("La tarea está ejecutándose. Espera a que termine y repite.","The task is running. Wait for it to finish and try again."));root.DeleteTask(TaskName,0);}
        using(var hardwareGate=new Mutex(false,@"Local\AMR5_LED_Control_Hardware")){bool hwHeld=false;try{try{hwHeld=hardwareGate.WaitOne(0);}catch(AbandonedMutexException){hwHeld=true;}if(!hwHeld)throw new IOException(T("Hay una operación RGB en curso. Repite al terminar.","An RGB operation is in progress. Try again when it finishes."));
        foreach(string shortcut in ShortcutPaths())DeleteShortcut(shortcut);
        foreach(string[] entry in OfficialAssets){string f=Path.Combine(InstallDir,entry[0]);CheckFileNoLink(f);if(File.Exists(f))File.Delete(f);}
        foreach(string name in ExtraFiles){string f=Path.Combine(InstallDir,name);CheckFileNoLink(f);if(File.Exists(f))File.Delete(f);}
        CheckFileNoLink(InstalledExe());if(File.Exists(InstalledExe()))File.Delete(InstalledExe());
        foreach(string rel in new string[]{@"Original\skin_Cn",@"Original\skin_En","Original",""}){string d=Path.Combine(InstallDir,rel);CheckNoLink(d);if(Directory.Exists(d)&&Directory.GetFileSystemEntries(d).Length==0)Directory.Delete(d);}
        MessageBox.Show(T("1.1 desinstalada. Se conservaron las preferencias, el registro y las tareas de otras versiones. Si quedan archivos ajenos en su carpeta, no se han borrado.","1.1 uninstalled. Preferences, logs and tasks of other versions were kept. Unrelated files in the folder were not deleted."),T("Desinstalación","Uninstallation"));return 0;
        }finally{if(hwHeld)hardwareGate.ReleaseMutex();}}
        }finally{if(held)gate.ReleaseMutex();}}
    }catch(Exception ex){Log(T("Desinstalador: ","Uninstaller: ")+ex.Message);MessageBox.Show(ex.Message,T("Desinstalación no completada","Uninstallation not completed"));return 7;}}
    [STAThread] static int Main(string[] args){
        if(args.Length==1&&(args[0]=="--auto-off"||args[0]=="--auto-on"||args[0]=="--auto-restore")) {try{Log(T("Inicio automático 1.1 ","Automatic startup 1.1 ")+args[0]);CheckAutoLocation();int[] pref=ReadPreferences();int mode=args[0]=="--auto-off"?0:args[0]=="--auto-on"?pref[0]:pref[2];string result=mode==0?TurnOff():RunEffect(mode,pref[4]==1);Log(T("Resultado automático: ","Automatic result: ")+result);return (result.StartsWith(T("Secuencia enviada sin errores","Sequence sent without errors"),StringComparison.Ordinal)||result.StartsWith(T("Orden de efecto enviada","Effect command sent"),StringComparison.Ordinal))?0:2;}catch(Exception ex){Log(T("Error automático: ","Automatic error: ")+ex.Message);return 3;}}
        if(args.Length==1&&args[0]=="--install")return InstallPackage();
        if(args.Length==1&&args[0]=="--uninstall")return UninstallPackage();
        if(args.Length==1&&args[0]=="--self-test") {try{CheckOfficial();foreach(string[] asset in OfficialAssets)if(HashFile(Path.Combine(Folder,asset[0]))!=asset[1])throw new IOException(T("Archivo no válido: ","Invalid file: ")+asset[0]);if(!MissingTask(new COMException("test",unchecked((int)0x80070002U)))||!MissingTask(new FileNotFoundException())||!MissingTask(new COMException("test",unchecked((int)0x80070490U)))||MissingTask(new UnauthorizedAccessException()))throw new InvalidOperationException(T("Clasificación de errores de tareas incorrecta","Incorrect task error classification"));if(Commands.Length!=60)throw new InvalidOperationException(T("Secuencia incompleta","Incomplete sequence"));foreach(byte[] command in Commands)if(command.Length!=3)throw new InvalidOperationException(T("Formato incorrecto","Incorrect format"));Log(T("Autocomprobación 1.1 correcta; ningún acceso al hardware.","1.1 self-test passed; no hardware access."));return 0;}catch(Exception ex){Log(T("Autocomprobación 1.1 fallida: ","1.1 self-test failed: ")+ex.Message);return 4;}}
        if(args.Length!=0)return 5;
        Application.EnableVisualStyles();Application.SetCompatibleTextRenderingDefault(false);
        using(var mutex=new Mutex(false,@"Local\AMR5_LED_Control_UI")) {bool held=false;try{try{held=mutex.WaitOne(0);}catch(AbandonedMutexException){held=true;}if(!held){MessageBox.Show(T("AMR5 LED Control ya está abierto. Busca su icono junto al reloj.","AMR5 LED Control is already open. Look for its icon in the system tray."));return 0;}Application.Run(new MainForm());}finally{if(held)mutex.ReleaseMutex();}}
        return 0;
    }
}
