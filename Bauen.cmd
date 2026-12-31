<# : batch
@echo off
setlocal
title Leos Minibench bauen
powershell.exe -NoProfile -ExecutionPolicy Bypass -Command "& ([scriptblock]::Create([IO.File]::ReadAllText('%~f0', [Text.Encoding]::UTF8))) '%~dp0' '%~1'"
set rc=%errorlevel%
echo.
exit /b %rc%
: #>
param([string]$Here, [string]$A1 = '')
# Baut Leos Minibench aus dem Ordner src in den Ordner "Aktueller Build":
#   1. fügt src laut src\Bauplan.txt zusammen und prüft die Syntax
#   2. führt die Pester-Tests in tests aus (falls Pester 5 installiert ist); bei Fehlern bleibt der Aktuelle Build unverändert
#   3. übersetzt die Oberfläche vorab und baut die exe in einem Arbeitsordner
#   4. legt exe, ps1, LeosMinibench.cmd und Stand.txt in "Aktueller Build" (erst als .neu, dann umbenannt); Dateien einer
#      anderen Version wandern vorher nach Archiv\v<ihre Version> (ab v2.7, ab v4.11 je Datei bestimmt, nie gelöscht)
#   5. passt README.md automatisch an die gebaute Version an
#   6. räumt die Daten im Aktuellen Build auf (Datenpflege: Lasttests vor v2.67, unvollständige und kurze Läufe nach
#      Archiv\Minibench-Daten)
#   7. committet nach bestandenen Tests lokal; übertragen wird nur mit Veroeffentlichen.ps1
# Aufruf: Bauen.cmd [ohnetests|mittests]
#   ab v4.18: Lief Testen.cmd -Gesamtlauf auf genau diesem Stand in den letzten 24 Stunden ohne Fehlschlag (.testlauf.json,
#   tests\Testlauf.ps1), übernimmt Bauen.cmd diesen Lauf statt die Tests ein zweites Mal auszuführen; mittests erzwingt sie.
# Benötigt nur Windows (csc.exe des .NET Framework 4), keine Downloads.
$ohneTests = ([string]$A1).Trim().ToLowerInvariant() -eq 'ohnetests'
$mitTests = ([string]$A1).Trim().ToLowerInvariant() -eq 'mittests'

$launcher = @'
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Windows.Forms;

[assembly: AssemblyTitle("Leos Minibench")]
[assembly: AssemblyProduct("Leos Minibench")]
[assembly: AssemblyDescription("Diagnose, Benchmark, Lasttest, Reparatur und Sensoren für Windows")]
[assembly: AssemblyVersion("@@VERSION@@")]
[assembly: AssemblyFileVersion("@@VERSION@@")]
[assembly: AssemblyInformationalVersion("@@VERSION_TEXT@@")]

// Startfenster (ab v2.6, Roadmap v2.5): erscheint sofort nach dem Doppelklick, zeigt Symbol, Version und die Startphase,
// bis die Oberfläche gezeichnet ist (benanntes Ereignis LEOSMINIBENCH_BEREIT) oder PowerShell endet.
// ab v4.21 zeichnet es sich selbst, alle Maße wachsen mit der Skalierung des Bildschirms. Bis v4.20 waren Fenster und Felder
// fest in Bildpunkten, nur die Schrift wuchs mit: Ab 150 % waren die Texte abgeschnitten und lagen übereinander.
class Splash : Form
{
    public class TextFeld { public string Text = ""; public Font Schrift; public Color Farbe; public Rectangle Platz; public bool Umbruch; }
    public List<TextFeld> Felder = new List<TextFeld>();
    TextFeld titel, version, hinweis, status;
    Rectangle bild, balken; Image symbol; float mass; int prozent; Rectangle schirm;

    [StructLayout(LayoutKind.Sequential)] struct Punkt { public int X, Y; }
    [DllImport("user32.dll")] static extern bool GetCursorPos(out Punkt p);
    [DllImport("user32.dll")] static extern IntPtr MonitorFromPoint(Punkt p, uint flags);
    [DllImport("shcore.dll")] static extern int GetDpiForMonitor(IntPtr monitor, int art, out uint x, out uint y);

    // Skalierung des Bildschirms, auf dem der Mauszeiger steht (dort wurde doppelt geklickt); sonst die des Systems
    static float Skalierung()
    {
        try { Punkt p; uint x, y; if (GetCursorPos(out p) && GetDpiForMonitor(MonitorFromPoint(p, 2), 0, out x, out y) == 0 && x > 0) return x / 96f; } catch { }
        try { using (Graphics g = Graphics.FromHwnd(IntPtr.Zero)) return g.DpiX / 96f; } catch { return 1f; }
    }

    public Splash(string v) : this(v, Skalierung()) { }
    public Splash(string v, float massstab)
    {
        mass = Math.Max(1f, massstab); schirm = Screen.FromPoint(Cursor.Position).WorkingArea;
        AutoScaleMode = AutoScaleMode.None; FormBorderStyle = FormBorderStyle.None; StartPosition = FormStartPosition.Manual; ShowInTaskbar = true; DoubleBuffered = true;
        Text = "Leos Minibench"; BackColor = Color.FromArgb(17, 24, 39);
        // Symbol aus der eingebetteten Bilddatei, sonst aus der exe
        try { Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath); } catch { }
        try { using (Stream s = Assembly.GetExecutingAssembly().GetManifestResourceStream("Symbol.png")) symbol = new Bitmap(Image.FromStream(s)); }
        catch { try { symbol = Icon.ToBitmap(); } catch { } }
        titel = Feld("Leos Minibench", "Segoe UI Semibold", 24, Color.White, false);
        version = Feld("Version " + v, "Segoe UI", 14, Color.FromArgb(160, 174, 192), false);
        // ab v4.08: Hinweis, wenn neben der exe ein Skript einer anderen Version liegt (dann läuft dieses, nicht das eingebettete)
        hinweis = Feld("", "Segoe UI", 13, Color.FromArgb(252, 211, 77), true);
        status = Feld("wird gestartet ...", "Segoe UI", 14, Color.FromArgb(203, 213, 225), true);
        Ordne();
    }
    int M(int punkte) { return (int)Math.Round(punkte * mass); }
    TextFeld Feld(string text, string schrift, int groesse, Color farbe, bool umbruch)
    {
        TextFeld f = new TextFeld(); f.Text = text; f.Schrift = new Font(schrift, groesse * mass, FontStyle.Regular, GraphicsUnit.Pixel); f.Farbe = farbe; f.Umbruch = umbruch; Felder.Add(f); return f;
    }
    public static TextFormatFlags Art(TextFeld f) { return TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding | (f.Umbruch ? TextFormatFlags.WordBreak : TextFormatFlags.SingleLine); }
    // Setzt ein Textfeld auf seinen Platz; die Höhe richtet sich nach dem Text. Liefert die Unterkante.
    int Setze(TextFeld f, int x, int y, int breite) { int h = f.Text.Length == 0 ? 0 : TextRenderer.MeasureText(f.Text, f.Schrift, new Size(breite, int.MaxValue), Art(f)).Height; f.Platz = new Rectangle(x, y, breite, h); return y + h; }

    // Anordnung nach den gemessenen Texten. Das Fenster wächst bei Bedarf, schrumpft aber nicht: Es springt nicht hin und her.
    void Ordne()
    {
        int rand = M(28), b = Math.Min(M(500), Math.Max(M(320), schirm.Width - M(20))), bg = M(80), x = rand + bg + M(22), bt = b - rand - x;
        int y = Setze(titel, x, rand, bt); y = Setze(version, x, y + M(4), bt); if (hinweis.Text.Length > 0) y = Setze(hinweis, x, y + M(8), bt);
        int kopf = Math.Max(bg, y - rand), ab = (kopf - (y - rand)) / 2; foreach (TextFeld f in new TextFeld[] { titel, version, hinweis }) f.Platz.Offset(0, ab);
        bild = new Rectangle(rand, rand + (kopf - bg) / 2, bg, bg);
        y = Setze(status, rand, rand + kopf + M(22), b - 2 * rand); balken = new Rectangle(rand, y + M(12), b - 2 * rand, M(8));
        int h = Math.Max(ClientSize.Width == b ? ClientSize.Height : 0, balken.Bottom + rand); balken.Y = h - rand - balken.Height;
        if (ClientSize.Width != b || ClientSize.Height != h) { ClientSize = new Size(b, h); Location = new Point(schirm.X + (schirm.Width - b) / 2, schirm.Y + (schirm.Height - h) / 2); }
    }
    // Zeigt die Version des Skripts, das tatsächlich läuft, und nennt die Abweichung von der exe
    public void SetVersion(string laeuft, string hin)
    {
        version.Text = "Version " + laeuft; hinweis.Text = hin ?? ""; Ordne(); Refresh();
    }
    public void SetStatus(string text, int percent)
    {
        int p = Math.Max(0, Math.Min(100, percent)); if ((text == null || status.Text == text) && p == prozent) return;
        if (text != null) status.Text = text; prozent = p; Ordne(); Invalidate();
    }
    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e); Graphics g = e.Graphics; g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
        if (symbol != null) g.DrawImage(symbol, bild);
        foreach (TextFeld f in Felder) if (f.Text.Length > 0) TextRenderer.DrawText(g, f.Text, f.Schrift, f.Platz, f.Farbe, BackColor, Art(f));
        using (SolidBrush s = new SolidBrush(Color.FromArgb(45, 55, 72))) g.FillRectangle(s, balken);
        using (SolidBrush s = new SolidBrush(Color.FromArgb(59, 130, 246))) g.FillRectangle(s, balken.X, balken.Y, balken.Width * prozent / 100, balken.Height);
        int d = Math.Max(1, M(1)); using (SolidBrush s = new SolidBrush(Color.FromArgb(37, 99, 235))) { int w = ClientSize.Width, h = ClientSize.Height; g.FillRectangle(s, 0, 0, w, d); g.FillRectangle(s, 0, h - d, w, d); g.FillRectangle(s, 0, 0, d, h); g.FillRectangle(s, w - d, 0, d, h); }
    }
}

static class Program
{
    static string statusFile;

    // Argument nach den Regeln von CommandLineToArgvW: Backslashes vor einem Anführungszeichen und am Ende verdoppeln
    static string Quote(string s)
    {
        if (s.Length > 0 && s.IndexOfAny(new char[] { ' ', '\t', '"' }) < 0) return s;
        StringBuilder b = new StringBuilder("\"");
        int bs = 0;
        foreach (char c in s)
        {
            if (c == '\\') { bs++; continue; }
            if (c == '"') { b.Append('\\', bs * 2 + 1); b.Append('"'); }
            else { b.Append('\\', bs); b.Append(c); }
            bs = 0;
        }
        b.Append('\\', bs * 2);
        b.Append('"');
        return b.ToString();
    }

    // Version eines Gesamtskripts aus seiner Zeile $ScriptVersion = '4.08' (steht in den ersten Zeilen); leer, wenn sie fehlt
    static string SkriptVersion(string[] zeilen)
    {
        if (zeilen == null) return "";
        foreach (string z in zeilen)
        {
            string t = z.TrimStart('\uFEFF', ' ', '\t');
            if (!t.StartsWith("$ScriptVersion")) continue;
            int a = t.IndexOf('\''), e = a >= 0 ? t.IndexOf('\'', a + 1) : -1;
            return e > a ? t.Substring(a + 1, e - a - 1).Trim() : "";
        }
        return "";
    }

    // Hinweis für das Startfenster, wenn das Skript neben der exe eine andere Version hat als die exe; sonst leer
    static string VersionsHinweis(string exeVersion, string skriptVersion)
    {
        if (String.IsNullOrEmpty(skriptVersion) || skriptVersion == exeVersion) return "";
        return "LMB.exe ist Version " + exeVersion + ", daneben liegt Skript " + skriptVersion + ".";
    }

    // Startphase in die Statusdatei (Zeitstempel|Quelle|Text), Quelle L = exe
    static void Phase(DateTime t, string text)
    {
        if (statusFile == null) return;
        try { File.AppendAllText(statusFile, t.Ticks.ToString(System.Globalization.CultureInfo.InvariantCulture) + "|L|" + text + "\r\n", Encoding.UTF8); } catch { }
    }

    // Beim Bauen übersetzte Oberfläche in den Zwischenspeicher legen (ab v4.24). Das Skript findet sie dort unter demselben
    // Schlüssel, den es sonst nach dem Übersetzen vergibt; bis v4.23 kostete der erste Start jeder Version dafür rund 4,5 s.
    // Rückgabe: true, wenn die Datei neu geschrieben wurde. Ältere Übersetzungen der Oberfläche werden dabei entfernt.
    static bool LegeOberflaecheAb(Assembly quelle, string cacheDir)
    {
        const string anfang = "LeosMinibench-Oberflaeche-";
        foreach (string n in quelle.GetManifestResourceNames())
        {
            if (!n.StartsWith(anfang, StringComparison.Ordinal) || !n.EndsWith(".dll", StringComparison.Ordinal)) continue;
            using (Stream s = quelle.GetManifestResourceStream(n))
            {
                string ziel = Path.Combine(cacheDir, n), neu = ziel + ".neu";
                FileInfo fi = new FileInfo(ziel);
                if (fi.Exists && fi.Length == s.Length) return false;
                Directory.CreateDirectory(cacheDir);
                using (FileStream fs = File.Create(neu)) { s.CopyTo(fs); }
                if (File.Exists(ziel)) File.Delete(ziel);
                File.Move(neu, ziel);
                foreach (string alt in Directory.GetFiles(cacheDir, anfang + "*.dll")) if (!String.Equals(Path.GetFileName(alt), n, StringComparison.OrdinalIgnoreCase)) { try { File.Delete(alt); } catch { } }
                return true;
            }
        }
        return false;
    }

    static bool Alive(string file, string prefix)
    {
        int pid; string n = Path.GetFileNameWithoutExtension(file);
        if (!n.StartsWith(prefix) || !int.TryParse(n.Substring(prefix.Length), out pid)) return true;
        try { using (Process op = Process.GetProcessById(pid)) { return !op.HasExited && (op.ProcessName.StartsWith("LeosMinibench", StringComparison.OrdinalIgnoreCase) || op.ProcessName.Equals("LMB", StringComparison.OrdinalIgnoreCase)); } } catch { return false; }
    }

    [STAThread]
    static int Main(string[] args)
    {
        DateTime t0 = DateTime.Now;
        try { t0 = Process.GetCurrentProcess().StartTime; } catch { }
        string exe = Assembly.GetExecutingAssembly().Location;
        string exeDir = Path.GetDirectoryName(exe);
        string dataDir = Path.Combine(exeDir, "Minibench-Daten");
        string oldData = Path.Combine(exeDir, "PC-Diagnose-Daten");
        try { if (!Directory.Exists(dataDir) && Directory.Exists(oldData)) Directory.Move(oldData, dataDir); } catch { }

        // Startfenster zuerst, vor allem anderen
        Application.EnableVisualStyles();
        Splash sp = new Splash("@@VERSION_TEXT@@");
        sp.Show(); sp.Refresh(); Application.DoEvents();

        int me = Process.GetCurrentProcess().Id;
        string tmpBase = Path.Combine(Path.GetTempPath(), "LeosMinibench");
        try { Directory.CreateDirectory(tmpBase); statusFile = Path.Combine(tmpBase, "Start_" + me + ".log"); File.WriteAllText(statusFile, "", Encoding.UTF8); } catch { statusFile = null; }
        Phase(t0, "Programm gestartet");
        Phase(DateTime.Now, "Startfenster sichtbar");

        // Reste früherer Starts entfernen: entpackte Skripte und Statusdateien, deren Prozess nicht mehr läuft
        foreach (string d in new string[] { Path.Combine(dataDir, "Laufzeit"), tmpBase })
        {
            try
            {
                if (!Directory.Exists(d)) continue;
                foreach (string old in Directory.GetFiles(d, "LeosMinibench_*.ps1")) if (!Alive(old, "LeosMinibench_")) { try { File.Delete(old); } catch { } }
                foreach (string old in Directory.GetFiles(d, "Start_*.log")) if (!Alive(old, "Start_")) { try { File.Delete(old); } catch { } }
            }
            catch { }
        }

        // Skript finden: bevorzugt direkt neben der exe (USB-Stick oder Build-Ordner), sonst entpacken
        string ps1 = null, runDir = null; bool gleicheVersion = true;
        string beside = Path.Combine(exeDir, "LeosMinibench.ps1");
        if (File.Exists(beside))
        {
            ps1 = beside;
            // ab v4.08: Das Startfenster zeigt die Version des Skripts, das läuft. Bis v4.07 stand dort immer die Version
            // der exe, auch wenn daneben noch das Skript der Vorversion lag.
            string sv = "";
            try { List<string> kopf = new List<string>(); using (StreamReader sr = new StreamReader(beside, Encoding.UTF8)) { string z; while (kopf.Count < 600 && (z = sr.ReadLine()) != null) kopf.Add(z); } sv = SkriptVersion(kopf.ToArray()); } catch { }
            string vh = VersionsHinweis("@@VERSION_TEXT@@", sv);
            if (vh.Length > 0) { sp.SetVersion(sv, vh); Application.DoEvents(); }
            gleicheVersion = sv == "@@VERSION_TEXT@@";
            Phase(DateTime.Now, vh.Length > 0 ? "Skript geladen (neben exe, Version " + sv + ", exe @@VERSION_TEXT@@)" : "Skript geladen (neben exe)");
        }
        else
        {
            foreach (string d in new string[] { tmpBase, Path.Combine(dataDir, "Laufzeit") })
            {
                try
                {
                    Directory.CreateDirectory(d);
                    string f = Path.Combine(d, "LeosMinibench_" + me + ".ps1");
                    using (Stream s = Assembly.GetExecutingAssembly().GetManifestResourceStream("LeosMinibench.ps1"))
                    using (FileStream fs = File.Create(f)) { s.CopyTo(fs); }
                    ps1 = f; runDir = d; break;
                }
                catch { }
            }
            if (ps1 != null) Phase(DateTime.Now, runDir == tmpBase ? "Skript entpackt (lokales TEMP)" : "Skript entpackt (Datenordner)");
        }
        if (ps1 == null)
        {
            sp.Close();
            MessageBox.Show("Das Skript konnte weder im TEMP-Ordner noch neben der exe abgelegt werden.", "Leos Minibench", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return 1;
        }

        // nur zum eigenen Skript: Ein Skript anderer Version daneben hat eine andere Oberfläche und übersetzt selbst
        if (gleicheVersion) { try { if (LegeOberflaecheAb(Assembly.GetExecutingAssembly(), Path.Combine(dataDir, "Cache"))) Phase(DateTime.Now, "Oberfläche bereitgelegt"); } catch { } }

        StringBuilder extra = new StringBuilder();
        foreach (string a in args) extra.Append(' ').Append(Quote(a));
        string ps = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.System), @"WindowsPowerShell\v1.0\powershell.exe");
        if (!File.Exists(ps)) ps = "powershell.exe";

        string evName = "Local\\LeosMinibench-Bereit-" + me;
        EventWaitHandle ready = null;
        try { ready = new EventWaitHandle(false, EventResetMode.ManualReset, evName); } catch { ready = null; }
        ProcessStartInfo psi = new ProcessStartInfo(ps, "-NoProfile -ExecutionPolicy Bypass -WindowStyle Hidden -File " + Quote(ps1) + " -DatenDir " + Quote(dataDir) + extra.ToString());
        psi.UseShellExecute = false;
        psi.CreateNoWindow = true;
        if (statusFile != null) psi.EnvironmentVariables["LEOSMINIBENCH_START"] = statusFile;
        psi.EnvironmentVariables["LEOSMINIBENCH_EXE"] = exe;
        if (ready != null) psi.EnvironmentVariables["LEOSMINIBENCH_BEREIT"] = evName;
        int code;
        try
        {
            DateTime ts = DateTime.Now;
            using (Process p = Process.Start(psi))
            {
                Phase(DateTime.Now, "PowerShell gestartet");
                // Startfenster stehen lassen, bis die Oberfläche gezeichnet ist (oder PowerShell endet, höchstens 3 Minuten)
                System.Windows.Forms.Timer tm = new System.Windows.Forms.Timer(); tm.Interval = 120;
                long seen = 0; int phases = 4; string last = "PowerShell startet ...";
                tm.Tick += delegate
                {
                    bool fin = (ready != null && ready.WaitOne(0)) || p.HasExited || (DateTime.Now - ts).TotalSeconds > 180;
                    if (!fin && statusFile != null)
                    {
                        try
                        {
                            FileInfo fi = new FileInfo(statusFile);
                            if (fi.Exists && fi.Length != seen)
                            {
                                seen = fi.Length;
                                // mit FileShare.ReadWrite lesen, damit Skript und Oberfläche gleichzeitig anhängen können
                                string[] ls;
                                using (FileStream rs = new FileStream(statusFile, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete))
                                using (StreamReader rd = new StreamReader(rs, Encoding.UTF8)) ls = rd.ReadToEnd().Split(new string[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries);
                                phases = ls.Length;
                                for (int i = ls.Length - 1; i >= 0; i--) { string[] x = ls[i].Split(new char[] { '|' }, 3); if (x.Length == 3) { last = x[2]; break; } }
                            }
                        }
                        catch { }
                    }
                    if (fin) { tm.Stop(); sp.Close(); }
                    else sp.SetStatus(last, (int)(phases * 100.0 / 12.0));
                };
                tm.Start();
                Application.Run(sp);
                p.WaitForExit(); code = p.ExitCode;
            }
            if (code != 0 && (DateTime.Now - ts).TotalSeconds < 20)
                MessageBox.Show("PowerShell wurde mit Code " + code + " beendet. Bitte LeosMinibench.cmd verwenden oder die Ausführung von PowerShell-Skripten prüfen.", "Leos Minibench", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex)
        {
            try { sp.Close(); } catch { }
            MessageBox.Show("PowerShell konnte nicht gestartet werden: " + ex.Message, "Leos Minibench", MessageBoxButtons.OK, MessageBoxIcon.Error);
            code = 1;
        }
        // entpacktes Skript, Statusdatei und leere Ordner wieder entfernen (Dateien neben der exe bleiben erhalten)
        try { if (runDir != null && File.Exists(ps1)) File.Delete(ps1); } catch { }
        try { if (statusFile != null) File.Delete(statusFile); } catch { }
        try { if (runDir != null && Directory.Exists(runDir) && Directory.GetFileSystemEntries(runDir).Length == 0) Directory.Delete(runDir); } catch { }
        try { if (Directory.Exists(tmpBase) && Directory.GetFileSystemEntries(tmpBase).Length == 0) Directory.Delete(tmpBase); } catch { }
        if (ready != null) ready.Dispose();
        return code;
    }
}
'@

$manifest = @'
<?xml version="1.0" encoding="utf-8"?>
<assembly manifestVersion="1.0" xmlns="urn:schemas-microsoft-com:asm.v1">
  <assemblyIdentity version="1.0.0.0" name="LeosMinibench.app"/>
  <trustInfo xmlns="urn:schemas-microsoft-com:asm.v2">
    <security>
      <requestedPrivileges xmlns="urn:schemas-microsoft-com:asm.v3">
        <requestedExecutionLevel level="requireAdministrator" uiAccess="false"/>
      </requestedPrivileges>
    </security>
  </trustInfo>
  <compatibility xmlns="urn:schemas-microsoft-com:compatibility.v1">
    <application>
      <supportedOS Id="{8e0f7a12-bfb3-4fe8-b9a5-48fd50a15a9a}"/>
    </application>
  </compatibility>
  <application xmlns="urn:schemas-microsoft-com:asm.v3">
    <windowsSettings>
      <dpiAware xmlns="http://schemas.microsoft.com/SMI/2005/WindowsSettings">true/pm</dpiAware>
      <dpiAwareness xmlns="http://schemas.microsoft.com/SMI/2016/WindowsSettings">PerMonitorV2, PerMonitor</dpiAwareness>
    </windowsSettings>
  </application>
</assembly>
'@

# Programmsymbol (blaues L als Rakete, ab v2.6): src\Oberflaeche\Symbol.ico, Entwürfe in Doku\Symbol

Write-Host ''
Write-Host '  Leos Minibench wird gebaut' -ForegroundColor Cyan
Write-Host ''
$work = ''
$neuDateien = @()   # Schritt 4: nicht umbenannte .neu-Dateien räumt finally weg
try {
    if (-not $Here) { $Here = (Get-Location).Path }
    $Here = $Here.TrimEnd('\')
    $sysMod = Join-Path $env:windir 'system32\WindowsPowerShell\v1.0\Modules'
    $userMod = Join-Path ([Environment]::GetFolderPath('MyDocuments')) 'WindowsPowerShell\Modules'
    $progMod = Join-Path $env:ProgramFiles 'WindowsPowerShell\Modules'
    $modPaths = @($userMod, $progMod, $sysMod) | Where-Object { Test-Path -LiteralPath $_ }
    if ($modPaths.Count) { $env:PSModulePath = ($modPaths + ($env:PSModulePath -split ';' | Where-Object { $_ })) -join ';' }
    $srcDir = Join-Path $Here 'src'
    $build = Join-Path $Here 'Aktueller Build'
    if (-not (Test-Path (Join-Path $srcDir 'Bauplan.txt'))) { throw ('Der Quelltextordner src mit Bauplan.txt fehlt in {0}.' -f $Here) }

    # 1. Zusammenbau (erst im Speicher; geschrieben wird nur ein vollständiger, geprüfter Stand)
    . (Join-Path $srcDir 'Zusammenbau.ps1')
    $r = Invoke-MinibenchBuild -SrcDir $srcDir
    foreach ($w in $r.Warnungen) { Write-Host ('  Hinweis  : {0}' -f $w) -ForegroundColor Yellow }
    if ($r.Fehler.Count) {
        foreach ($e in $r.Fehler) { Write-Host ('  FEHLER   : {0}' -f $e) -ForegroundColor Red }
        throw 'Der Zusammenbau ist fehlgeschlagen, der Aktuelle Build bleibt unverändert.'
    }
    $ver = $r.Version
    $vorab = [bool]($r.Text -match '(?m)^\$Vorabversion\s*=\s*\$true')   # ab v4.19: Kennzeichen aus src\Kern\Version.ps1
    $notes = Join-Path $Here ('Doku\Änderungen_v{0}.txt' -f $ver)
    if (-not (Test-Path -LiteralPath $notes)) { throw ('Doku\Änderungen_v{0}.txt fehlt. Zu jeder Version gehört eine Änderungsdatei.' -f $ver) }
    Write-Host ('  Skript   : Version {0}, {1} Teile, {2:N0} Zeilen' -f $ver, $r.Teile.Count, $r.Zeilen)

    # 2. Tests
    $testInfo = ''
    $gesamtDuration = ''
    $testsOk = $false   # nur nach bestandenen Tests wird committet (Schritt 7)
    if ($ohneTests) {
        $testInfo = 'nicht ausgeführt (Bauen.cmd ohnetests)'
        Write-Host '  Tests    : übersprungen (ohnetests)' -ForegroundColor Yellow
    } else {
        # ab v4.18: grünen Testlauf auf demselben Stand übernehmen (tests\Testlauf.ps1)
        $gruen = $null; $grund = ''
        if (-not $mitTests) {
            try {
                . (Join-Path $Here 'tests\Testlauf.ps1')
                $gruen = Get-GruenerTestlauf $Here (Get-MinibenchStandPruefsumme $Here) 24 ([ref]$grund)
            } catch { $gruen = $null; $grund = $_.Exception.Message }
        }
        if ($gruen) {
            $testsOk = $true
            $gesamtDuration = [string]$gruen.Dauer
            $testInfo = '{0}; übernommen aus Testen.cmd -Gesamtlauf vom {1:dd.MM.yyyy HH:mm}, gleicher Stand' -f $gruen.Zusammenfassung, ([datetime]::ParseExact([string]$gruen.Zeit, 'yyyy-MM-ddTHH:mm:ss', [Globalization.CultureInfo]::InvariantCulture))
            Write-Host ('  Tests    : {0}' -f $testInfo) -ForegroundColor Green
        }
    }
    if (-not $ohneTests -and -not $testsOk) {
        if ($grund -and -not $mitTests) { Write-Host ('  Tests    : werden ausgeführt ({0})' -f $grund) }
        $runner = Join-Path $Here 'tests\Testen.ps1'
        $sumFile = Join-Path $env:TEMP ('LeosMinibench-Tests-' + [guid]::NewGuid().ToString('N').Substring(0, 8) + '.txt')
        $gesamtSw = [System.Diagnostics.Stopwatch]::StartNew()
        & powershell.exe -NoProfile -ExecutionPolicy Bypass -File $runner -Kurz -Zusammenfassung $sumFile -Gesamtlauf
        $tc = $LASTEXITCODE
        $gesamtSw.Stop()
        $gesamtDuration = '{0:mm\:ss}' -f $gesamtSw.Elapsed
        $sum = ''; if (Test-Path -LiteralPath $sumFile) { $sum = ([IO.File]::ReadAllText($sumFile)).Trim(); Remove-Item -LiteralPath $sumFile -Force -ErrorAction SilentlyContinue }
        if ($tc -eq 99) { $testInfo = 'nicht ausgeführt (Pester 5 fehlt)'; Write-Host '  Tests    : Pester 5 fehlt, Tests übersprungen (siehe oben)' -ForegroundColor Yellow }
        elseif ($tc -eq 97) { throw 'Der Testlauf ist abgebrochen (Invoke-Pester ohne Ergebnis). Der Aktuelle Build bleibt unverändert (Bauen.cmd ohnetests erzwingt den Bau).' }
        elseif ($tc -ne 0) { throw ('{0} Fehlschläge in den Tests (Tests, nicht geladene Testdateien und Blöcke). Der Aktuelle Build bleibt unverändert (Bauen.cmd ohnetests erzwingt den Bau).' -f $tc) }
        else { $testsOk = $true; $testInfo = $(if ($sum) { $sum } else { 'alle bestanden' }); Write-Host ('  Tests    : {0} (Gesamtläufe: {1})' -f $testInfo, $gesamtDuration) -ForegroundColor Green }
    }

    # 3. exe in einem Arbeitsordner bauen
    $csc = @("$env:windir\Microsoft.NET\Framework64\v4.0.30319\csc.exe", "$env:windir\Microsoft.NET\Framework\v4.0.30319\csc.exe") | Where-Object { Test-Path $_ } | Select-Object -First 1
    if (-not $csc) { throw 'Der C#-Compiler des .NET Framework 4 (csc.exe) wurde nicht gefunden.' }
    Write-Host ('  Compiler : {0}' -f $csc)
    # Dateiversion: Nachkommastellen zweistellig (2.7 wird 2.70, liegt also nach 2.67)
    $vp = @(($ver -split '\.') + @('0', '0', '0', '0'))[0..3]
    if ($vp[1].Length -eq 1) { $vp[1] = $vp[1] + '0' }
    $asmVer = ($vp | ForEach-Object { [int]$_ }) -join '.'
    $work = Join-Path $env:TEMP ('LeosMinibench-Build-' + [guid]::NewGuid().ToString('N').Substring(0, 8))
    New-Item -ItemType Directory -Path $work -Force | Out-Null
    $utf8Bom = New-Object Text.UTF8Encoding($true)
    $fPs1 = Join-Path $work 'LeosMinibench.ps1'; $fCs = Join-Path $work 'Launcher.cs'
    $fMan = Join-Path $work 'app.manifest';    $fIco = Join-Path $work 'app.ico'; $fExe = Join-Path $work 'LMB.exe'
    [IO.File]::WriteAllText($fPs1, $r.Text, $utf8Bom)
    [IO.File]::WriteAllText($fCs, $launcher.Replace('@@VERSION@@', $asmVer).Replace('@@VERSION_TEXT@@', $ver), $utf8Bom)
    [IO.File]::WriteAllText($fMan, $manifest, $utf8Bom)
    $icoSrc = Join-Path $srcDir 'Oberflaeche\Symbol.ico'
    if (-not (Test-Path -LiteralPath $icoSrc)) { throw ('Das Programmsymbol {0} fehlt.' -f $icoSrc) }
    Copy-Item -LiteralPath $icoSrc -Destination $fIco -Force
    # Oberfläche mit demselben Skript und demselben Schlüssel übersetzen wie beim Start; die exe bringt das Ergebnis mit (ab v4.24)
    $vorabDir = Join-Path $work 'Vorab'; New-Item -ItemType Directory -Path $vorabDir -Force | Out-Null
    $vOut = & powershell.exe -NoProfile -ExecutionPolicy Bypass -File $fPs1 -OberflaecheUebersetzen $vorabDir -DatenDir (Join-Path $work 'Daten') 2>&1
    $vDll = @(Get-ChildItem -LiteralPath $vorabDir -Filter 'LeosMinibench-Oberflaeche-*.dll' -File)
    if ($LASTEXITCODE -ne 0 -or $vDll.Count -ne 1) { $vOut | ForEach-Object { Write-Host $_ }; throw 'Die Oberfläche ließ sich nicht vorab übersetzen.' }
    Write-Host ('  Oberfläche: vorab übersetzt ({0}, {1:N1} MB)' -f $vDll[0].Name, ($vDll[0].Length / 1MB))
    $cscArgs = '/nologo /target:winexe /platform:anycpu /optimize+ /codepage:65001 /r:System.dll /r:System.Drawing.dll /r:System.Windows.Forms.dll ' +
               ('/out:"{0}" /win32manifest:"{1}" /win32icon:"{2}" /resource:"{3}",LeosMinibench.ps1 /resource:"{5}",Symbol.png /resource:"{6}",{7} "{4}"' -f $fExe, $fMan, $fIco, $fPs1, $fCs, (Join-Path $srcDir 'Oberflaeche\Symbol.png'), $vDll[0].FullName, $vDll[0].Name)
    $psi = New-Object System.Diagnostics.ProcessStartInfo($csc, $cscArgs)
    $psi.UseShellExecute = $false; $psi.RedirectStandardOutput = $true; $psi.RedirectStandardError = $true; $psi.CreateNoWindow = $true
    $p = [System.Diagnostics.Process]::Start($psi)
    $errTask = $p.StandardError.ReadToEndAsync(); $stdout = $p.StandardOutput.ReadToEnd(); $stderr = $errTask.Result
    $p.WaitForExit()
    if ($p.ExitCode -ne 0 -or -not (Test-Path $fExe)) { Write-Host $stdout; Write-Host $stderr; throw ('csc.exe hat den Fehlercode {0} gemeldet.' -f $p.ExitCode) }

    # 4. in "Aktueller Build" übernehmen. Ein dort vorhandener Ordner Minibench-Daten bleibt unberührt.
    function Get-Sha256Hex([string]$Path) {
        if (Get-Command Get-FileHash -ErrorAction SilentlyContinue) {
            try { return (Get-FileHash -LiteralPath $Path -Algorithm SHA256).Hash.ToLowerInvariant() } catch { }
        }
        $sha = [System.Security.Cryptography.SHA256]::Create()
        $fs = [System.IO.File]::OpenRead($Path)
        try {
            $bytes = $sha.ComputeHash($fs)
            return (($bytes | ForEach-Object { $_.ToString('x2') }) -join '')
        } finally { $fs.Dispose(); $sha.Dispose() }
    }
    # Version einer Datei im Aktuellen Build aus ihrem Inhalt (ab v4.11): exe aus der Produktversion (ab v4.11 der
    # Versionstext, vorher die Dateiversion 4.8.0.0 = 4.08), ps1 aus $ScriptVersion, Stand.txt aus der Zeile Version.
    function Get-BuildDateiVersion([string]$Path) {
        if (-not (Test-Path -LiteralPath $Path)) { return '' }
        try {
            if ($Path -match '\.exe$') {
                $vi = [Diagnostics.FileVersionInfo]::GetVersionInfo($Path)
                if ([string]$vi.ProductVersion -match '^\s*(\d+\.\d+)\s*$') { return $Matches[1] }
                if ($vi.FileMajorPart -or $vi.FileMinorPart) {
                    if ($vi.FileMinorPart -eq 0) { return ('{0}.0' -f $vi.FileMajorPart) }
                    return ('{0}.{1:00}' -f $vi.FileMajorPart, $vi.FileMinorPart)
                }
                return ''
            }
            $txt = [IO.File]::ReadAllText($Path, [Text.Encoding]::UTF8)
            if ($Path -match '\.ps1$') { $mv = [regex]::Match($txt, '(?m)^\$ScriptVersion\s*=\s*''([\d.]+)''') }
            else { $mv = [regex]::Match($txt, 'Version\s*:\s*([\d.]+)') }
            if ($mv.Success) { return $mv.Groups[1].Value }
        } catch { }
        return ''
    }
    # Verschiebt eine Datei des Aktuellen Builds nach Archiv\v<Version>. Vorgabe 14: nie löschen. Liegt dort schon eine
    # andere Datei gleichen Namens, bekommt die archivierte einen Zeitstempel; liegt dieselbe Datei dort, genügt das.
    function Move-BuildArchiv([string]$Name, [string]$Version, [string]$ZielName = '') {
        $quelle = Join-Path $build $Name
        if (-not $Version -or -not (Test-Path -LiteralPath $quelle)) { return }
        if (-not $ZielName) { $ZielName = $Name }
        $arc = Join-Path $Here ('Archiv\v{0}' -f $Version)
        New-Item -ItemType Directory -Path $arc -Force | Out-Null
        $dst = Join-Path $arc $ZielName
        if (Test-Path -LiteralPath $dst) {
            if ((Get-Sha256Hex $dst) -eq (Get-Sha256Hex $quelle)) { return }
            $dst = Join-Path $arc ('{0}_{1:yyyyMMdd-HHmmss}{2}' -f [IO.Path]::GetFileNameWithoutExtension($ZielName), (Get-Date), [IO.Path]::GetExtension($ZielName))
        }
        try { Move-Item -LiteralPath $quelle -Destination $dst -ErrorAction Stop } catch { throw ('{0} lässt sich nicht nach {1} verschieben ({2}). Leos Minibench schließen und erneut bauen.' -f $quelle, $arc, $_.Exception.Message) }
        Write-Host ('  Archiv   : {0} (Version {1}) nach {2}' -f $Name, $Version, $dst)
    }
    # Ersetzt <Ziel> durch <Ziel>.neu (File.Replace: auf NTFS in einem Schritt, das Ziel ist nie halb geschrieben;
    # ohne Sicherungskopie: [NullString]::Value, denn $null käme als leerer Pfad an).
    function Complete-NeueDatei([string]$Ziel) {
        try {
            if (Test-Path -LiteralPath $Ziel) { [IO.File]::Replace($Ziel + '.neu', $Ziel, [NullString]::Value) } else { [IO.File]::Move($Ziel + '.neu', $Ziel) }
        } catch { throw ('{0} lässt sich nicht ersetzen ({1}). Leos Minibench schließen und erneut bauen.' -f $Ziel, $_.Exception.GetBaseException().Message) }
    }
    New-Item -ItemType Directory -Path $build -Force | Out-Null
    $exe = Join-Path $build 'LMB.exe'
    # Neue Dateien zuerst als <Name>.neu: Scheitert das Kopieren, bleibt der vorige Build vollständig.
    $neu = [ordered]@{ 'LMB.exe' = $fExe; 'LeosMinibench.ps1' = $fPs1; 'LeosMinibench.cmd' = (Join-Path $srcDir 'LeosMinibench.cmd') }
    if (Test-Path -LiteralPath (Join-Path $srcDir 'LMB.cmd')) { $neu['LMB.cmd'] = Join-Path $srcDir 'LMB.cmd' }
    foreach ($n in @($neu.Keys)) {
        $neuDatei = Join-Path $build ($n + '.neu')
        $neuDateien += $neuDatei
        Copy-Item -LiteralPath $neu[$n] -Destination $neuDatei -Force -ErrorAction Stop
    }
    # ab v2.7: Der vorige Build (andere Version) wandert nach Archiv\v<alte Version>: exe, ps1, Stand und Änderungsdatei.
    # Ab v4.11 bestimmt jede Datei ihre Version selbst: git kann Stand.txt und LeosMinibench.ps1 schon durch den neuen
    # Stand ersetzt haben, während LMB.exe (nicht in git) noch die alte Version ist. Gleiche Version wird ersetzt.
    $verStand = Get-BuildDateiVersion (Join-Path $build 'Stand.txt')
    foreach ($n in @('LMB.exe', 'LeosMinibench.ps1')) {
        $v = Get-BuildDateiVersion (Join-Path $build $n)
        if (-not $v) { $v = $verStand }
        if ($v -and $v -ne $ver) { Move-BuildArchiv $n $v }
    }
    # LeosMinibench.exe (Name bis v3.x) gehört nicht mehr in den Build: immer ins Archiv
    $altExe = Join-Path $build 'LeosMinibench.exe'
    if (Test-Path -LiteralPath $altExe) { $v = Get-BuildDateiVersion $altExe; if (-not $v) { $v = $(if ($verStand) { $verStand } else { 'unbekannt' }) }; Move-BuildArchiv 'LeosMinibench.exe' $v }
    if ($verStand -and $verStand -ne $ver) { Move-BuildArchiv 'Stand.txt' $verStand ('Stand_v{0}.txt' -f $verStand) }
    # bis v2.67 lag die Änderungsdatei im Build; sie liegt in Doku und wandert ins Archiv ihrer Version
    foreach ($af in @(Get-ChildItem -LiteralPath $build -Filter 'Änderungen_v*.txt' -File -ErrorAction SilentlyContinue)) {
        Move-BuildArchiv $af.Name ($af.BaseName -replace '^.nderungen_v', '')
    }
    foreach ($n in @($neu.Keys)) { Complete-NeueDatei (Join-Path $build $n) }
    $files = @('LMB.exe', 'LeosMinibench.ps1', 'LeosMinibench.cmd', 'LMB.cmd') | Where-Object { Test-Path -LiteralPath (Join-Path $build $_) }
    $st = New-Object System.Text.StringBuilder
    [void]$st.AppendLine('LEOS MINIBENCH: AKTUELLER BUILD')
    [void]$st.AppendLine('===============================')
    [void]$st.AppendLine(('Version   : {0}{2} (Dateiversion {1})' -f $ver, $asmVer, $(if ($vorab) { ' Vorabversion' } else { '' })))
    # ab v4.11 ohne Rechnernamen (Stand.txt liegt im öffentlichen Repository)
    [void]$st.AppendLine(('Gebaut    : {0:dd.MM.yyyy HH:mm} unter Windows, PowerShell {1}' -f (Get-Date), $PSVersionTable.PSVersion))
    [void]$st.AppendLine(('Tests     : {0} (Laufzeit: {1})' -f $testInfo, $(if ($gesamtDuration) { $gesamtDuration } else { '--' })))
    [void]$st.AppendLine(('Quelltext : {0} Teile aus src, {1:N0} Zeilen' -f $r.Teile.Count, $r.Zeilen))
    [void]$st.AppendLine('')
    [void]$st.AppendLine('Dateien (SHA-256 zur Kontrolle auf dem Stick: Get-FileHash <Datei>)')
    $lmbSha = ''
    foreach ($f in $files) {
        $fi = Get-Item -LiteralPath (Join-Path $build $f)
        $hex = Get-Sha256Hex $fi.FullName
        if ($f -eq 'LMB.exe') { $lmbSha = $hex }
        [void]$st.AppendLine(('  {0,-22} {1,8:N0} KB  {2}' -f $f, [math]::Ceiling($fi.Length / 1KB), $hex))
    }
    if ($lmbSha) {
        Write-Host ('  SHA-256 (LMB.exe): {0}' -f $lmbSha) -ForegroundColor Cyan
    }
    [void]$st.AppendLine('')
    [void]$st.AppendLine('Für den USB-Stick: den Inhalt dieses Ordners auf den Stick kopieren und vorhandene Dateien ersetzen.')
    [void]$st.AppendLine('LMB.exe genügt allein; LeosMinibench.ps1 und .cmd sind für den Start ohne exe.')
    [void]$st.AppendLine(('Änderungen dieser Version: Doku\Änderungen_v{0}.txt; alle Versionen: Seite Versionen im Programm und Doku\Versionshistorie.txt.' -f $ver))
    [void]$st.AppendLine('Der Ordner Minibench-Daten auf dem Stick (Berichte, Datenbank, Tools, Änderungsprotokoll) bleibt dabei erhalten.')
    [void]$st.AppendLine('Ein Ordner Minibench-Daten hier im Aktuellen Build entsteht nur, wenn das Programm von hier gestartet wurde; er gehört nicht auf den Stick.')
    [void]$st.AppendLine('Diesen Ordner nicht von Hand ändern: Bauen.cmd erzeugt ihn bei jedem Bau neu aus src.')
    $neuDateien += (Join-Path $build 'Stand.txt.neu')
    [IO.File]::WriteAllText((Join-Path $build 'Stand.txt.neu'), $st.ToString(), $utf8Bom)
    Complete-NeueDatei (Join-Path $build 'Stand.txt')

    # 5. README.md an die aktuelle Version anpassen
    $readmeFile = Join-Path $Here 'README.md'
    if (Test-Path -LiteralPath $readmeFile) {
        $rmText = [IO.File]::ReadAllText($readmeFile, [Text.Encoding]::UTF8)
        $rmText = [regex]::Replace($rmText, '(?i)(https://img\.shields\.io/badge/Version-)[^-\s]+(-[0-9a-fA-F]+\.svg)', ('${1}' + $ver + $(if ($vorab) { '%20Vorabversion' } else { '' }) + '${2}'))
        # Der Download-Verweis führt zum neuesten vollen Release; bei einer Vorabversion bleibt dort dessen Nummer
        if (-not $vorab) { $rmText = [regex]::Replace($rmText, '(?i)(Download-(?:LMB|LeosMinibench)\.exe%20\(v)[^\)]+(\))', ('${1}' + $ver + '${2}')) }
        $rmText = [regex]::Replace($rmText, 'alt="Leos Minibench [0-9.]+', ('alt="Leos Minibench ' + $ver))
        if ($testInfo -match '(\d+)\s+bestanden') {
            $passCount = [int]$Matches[1]
            $roundedTests = [math]::Floor($passCount / 10) * 10
            $rmText = [regex]::Replace($rmText, '(?i)(https://img\.shields\.io/badge/Tests-)\d+%2B(%20bestanden-[0-9a-fA-F]+\.svg)', ('${1}' + $roundedTests + '%2B${2}'))
        }
        [IO.File]::WriteAllText($readmeFile, $rmText, $utf8Bom)
        Write-Host ('  README   : Version {0} in README.md aktualisiert' -f $ver)
    }

    # 6. Datenpflege im Aktuellen Build (ab v2.7): Lasttests vor v2.67, unvollständige und kurze Läufe nach
    #    Archiv\Minibench-Daten des Projektordners. Fehler hier verhindern den Bau nicht.
    $bData = Join-Path $build 'Minibench-Daten'
    if (Test-Path -LiteralPath $bData) {
        Write-Host '  Daten    : Datenpflege im Ordner Minibench-Daten ...'
        try {
            $out = & powershell.exe -NoProfile -ExecutionPolicy Bypass -File (Join-Path $build 'LeosMinibench.ps1') -Datenpflege -DatenDir $bData -ArchivDir (Join-Path $Here 'Archiv\Minibench-Daten') 2>&1
            foreach ($l in @($out)) { $t = [string]$l; if ($t.Trim()) { Write-Host ('             ' + $t.Trim()) } }
        } catch { Write-Host ('  Hinweis  : Datenpflege nicht möglich: {0}' -f $_.Exception.Message) -ForegroundColor Yellow }
    }

    # 7. Git (ab v3.31, ab v3.53 überarbeitet): nach erfolgreichem Bau UND bestandenen Tests nur ein lokaler Commit.
    #    Übertragen wird nicht hier, sondern mit Veroeffentlichen.ps1 (prüft Zweig, Tag, Prüfsumme und Testzeile).
    #    Ab v4.11: alle getrackten Änderungen (git add -u, z. B. Aktualisiere-Berichte.ps1) und neue Dateien nur aus
    #    festen Pfaden; Minibench-Daten, Logs und exe hält .gitignore fern.
    #    Die Nachricht kommt aus dem Titel des Eintrags in src\Oberflaeche\Versionen.cs ("Release vX.Y: <Titel>").
    $gitCmd = Get-Command git.exe -ErrorAction SilentlyContinue
    $isGitRepo = Test-Path -LiteralPath (Join-Path $Here '.git')
    if ($gitCmd -and $isGitRepo -and -not $testsOk) {
        Write-Host '  Git      : kein Commit, weil die Tests nicht gelaufen sind.' -ForegroundColor Yellow
    } elseif ($gitCmd -and $isGitRepo) {
        try {
            $addOut = & git.exe -C $Here add -u -- . 2>&1
            if ($LASTEXITCODE -ne 0) { throw ('git add -u: {0}' -f ((@($addOut) | Select-Object -Last 2) -join ' ')) }
            $stageFiles = @('src', 'tests', 'Doku', 'CHANGELOG.md', 'README.md', '.gitattributes', 'Aktueller Build/Stand.txt', 'Aktueller Build/LeosMinibench.ps1', 'Aktueller Build/LeosMinibench.cmd', 'Aktueller Build/LMB.cmd', 'Archiv') | Where-Object { Test-Path -LiteralPath (Join-Path $Here $_) }
            foreach ($sf in $stageFiles) {
                $addOut = & git.exe -C $Here add -- $sf 2>&1
                if ($LASTEXITCODE -ne 0) { throw ('git add {0}: {1}' -f $sf, ((@($addOut) | Select-Object -Last 2) -join ' ')) }
            }
            & git.exe -C $Here diff --cached --quiet
            if ($LASTEXITCODE -eq 0) {
                Write-Host '  Git      : nichts zu committen.' -ForegroundColor Gray
            } else {
                $verText = [IO.File]::ReadAllText((Join-Path $Here 'src\Oberflaeche\Versionen.cs'), [Text.Encoding]::UTF8)
                $titel = [regex]::Match($verText, ('new Eintrag\("{0}", "[^"]*", "([^"]+)"' -f [regex]::Escape($ver))).Groups[1].Value
                $commitMsg = $(if ($titel) { 'Release v{0}: {1}' -f $ver, $titel } else { 'Release v{0}' -f $ver })
                if ($vorab) { $commitMsg = $commitMsg -replace '^Release ', 'Vorabversion ' -replace ': Vorabversion: ', ': ' }
                $commitOut = & git.exe -C $Here commit -m $commitMsg 2>&1
                if ($LASTEXITCODE -eq 0) {
                    Write-Host ('  Git      : lokal committed ({0})' -f $commitMsg) -ForegroundColor Green
                    Write-Host '  Git      : Übertragung nach GitHub mit Veroeffentlichen.ps1.' -ForegroundColor Cyan
                } else {
                    Write-Host ('  Hinweis  : git commit fehlgeschlagen: {0}' -f ((@($commitOut) | Select-Object -Last 3) -join ' ')) -ForegroundColor Yellow
                }
            }
        } catch {
            Write-Host ('  Hinweis  : Git-Commit nicht möglich: {0}' -f $_.Exception.Message) -ForegroundColor Yellow
        }
    }

    Write-Host ''
    Write-Host ('  Fertig: {0}' -f $build) -ForegroundColor Green
    Write-Host ('  Version {0}, exe {1:N0} KB. Stand.txt nennt Datum, Tests und Prüfsummen.' -f $asmVer, ((Get-Item $exe).Length / 1KB))
    Write-Host '  Für den Stick den Inhalt von "Aktueller Build" kopieren. Änderungen nur in src vornehmen und neu bauen.'
} catch {
    Write-Host ''
    Write-Host ('  FEHLER: {0}' -f $_.Exception.Message) -ForegroundColor Red
    exit 1
} finally {
    if ($work) { Remove-Item $work -Recurse -Force -ErrorAction SilentlyContinue }
    foreach ($nd in @($neuDateien)) { if (Test-Path -LiteralPath $nd) { Remove-Item -LiteralPath $nd -Force -ErrorAction SilentlyContinue } }
}
