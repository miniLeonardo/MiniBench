# Sensoren: Zugriff auf LibreHardwareMonitor über Reflexion (mit nachgebauter Bibliothek), Zeitlimits und verspätete
# Abfragen, Leitwerte, Plausibilität, Abbruchschwelle, Drosselnachweis, Ersatzwerte ohne LibreHardwareMonitor
# (Grafiktreiber, Energiezähler), ARM64-Erkennung, zwischengespeicherte CIM-Abfragen, Werkzeuge mit festen Prüfsummen
# und der Lebenszyklus des PawnIO-Treibers (mit Attrappen).
#
# Kern\Sensoren.cs wird je Testlauf höchstens einmal übersetzt (Get-KernUebersetzung wie in Messung.Tests.ps1,
# gemeinsames Ergebnis in einer globalen Variablen): Windows im Kindprozess (Windows PowerShell 5.1, C# 5), sonst mit
# mcs -langversion:5. Die Bibliothek liegt in einem Ordner je Testprozess unter TEMP\LeosMinibench-Tests-Kern.
BeforeAll {
    . (Join-Path $PSScriptRoot 'Hilfen.ps1')

    # Arbeitsordner dieses Testprozesses für übersetzte Bibliotheken (gleiche Fassung wie in Messung.Tests.ps1)
    function Get-KernOrdner {
        if ($global:MinibenchKernOrdner -and (Test-Path -LiteralPath $global:MinibenchKernOrdner)) { return $global:MinibenchKernOrdner }
        $base = Join-Path ([IO.Path]::GetTempPath()) 'LeosMinibench-Tests-Kern'
        foreach ($d in @(Get-ChildItem -LiteralPath $base -Directory -ErrorAction SilentlyContinue)) {
            $p = 0
            if ($d.Name -match '^(\d+)_') { $p = [int]$Matches[1] }
            if ($p -eq $PID) { continue }
            if ($p -gt 0 -and (Get-Process -Id $p -ErrorAction SilentlyContinue)) { continue }
            Remove-Item -LiteralPath $d.FullName -Recurse -Force -ErrorAction SilentlyContinue
        }
        $dir = Join-Path $base ('{0}_{1}' -f $PID, [guid]::NewGuid().ToString('N').Substring(0, 8))
        New-Item -ItemType Directory -Path $dir -Force | Out-Null
        $global:MinibenchKernOrdner = $dir
        return $dir
    }

    # Eine C#-Datei aus src als Bibliothek übersetzen, je Testlauf einmal (gleiche Fassung wie in Messung.Tests.ps1)
    function Get-KernUebersetzung([string]$Datei) {
        if (-not $global:MinibenchKernUebersetzung) { $global:MinibenchKernUebersetzung = @{} }
        if ($global:MinibenchKernUebersetzung.ContainsKey($Datei)) { return $global:MinibenchKernUebersetzung[$Datei] }
        $src = Join-Path $global:MinibenchSrcRoot $Datei
        $dll = Join-Path (Get-KernOrdner) ([IO.Path]::GetFileNameWithoutExtension($Datei) + '.dll')
        $winforms = ([IO.File]::ReadAllText($src, [Text.Encoding]::UTF8) -match 'using System\.Windows\.Forms;')
        $res = [pscustomobject]@{ Datei = $Datei; Ok = $false; Dll = $dll; Compiler = ''; Meldung = '' }
        $sw = [Diagnostics.Stopwatch]::StartNew()
        if (Test-IstWindows) {
            $res.Compiler = 'Add-Type (.NET Framework, C# 5, Kindprozess)'
            $refs = $(if ($winforms) { 'Add-Type -AssemblyName System.Windows.Forms, System.Drawing; $p.ReferencedAssemblies = @([Windows.Forms.Form].Assembly.Location, [Drawing.Color].Assembly.Location); ' } else { '' })
            $code = ('$p = @{{ TypeDefinition = [IO.File]::ReadAllText(''{0}'', [Text.Encoding]::UTF8); OutputAssembly = ''{1}''; OutputType = ''Library''; IgnoreWarnings = $true; ErrorAction = ''Stop'' }}; ' -f $src.Replace("'", "''"), $dll.Replace("'", "''")) +
                $refs + 'try { Add-Type @p; exit 0 } catch { Write-Output $_.Exception.Message; exit 1 }'
            $msg = & powershell.exe -NoProfile -NonInteractive -ExecutionPolicy Bypass -Command $code
            $res.Ok = ($LASTEXITCODE -eq 0 -and (Test-Path -LiteralPath $dll)); $res.Meldung = (@($msg) -join ' ')
        } elseif (Get-Command mcs -ErrorAction SilentlyContinue) {
            $res.Compiler = 'mcs -langversion:5'
            $r = @(); if ($winforms) { $r = @('-r:System.Windows.Forms.dll', '-r:System.Drawing.dll') }
            $msg = & mcs -langversion:5 -target:library -nowarn:414,169,649,0219,1635 @r ('-out:' + $dll) $src 2>&1
            $res.Ok = ($LASTEXITCODE -eq 0 -and (Test-Path -LiteralPath $dll)); $res.Meldung = (@($msg | Where-Object { "$_" -match 'error' }) -join ' ')
        } else {
            $res.Meldung = 'kein C#-5-Compiler verfügbar (Windows PowerShell oder mcs)'
        }
        Write-Host ('    {0} übersetzt in {1:N1} s ({2}): {3}' -f $Datei, $sw.Elapsed.TotalSeconds, $res.Compiler, $(if ($res.Ok) { 'fehlerfrei' } else { 'FEHLER' }))
        $global:MinibenchKernUebersetzung[$Datei] = $res
        return $res
    }

    # DiagSensors, DiagPdh und DiagGpuKmt
    $script:SensorenCs = Get-KernUebersetzung 'Kern/Sensoren.cs'
    if ($script:SensorenCs.Ok -and -not ('DiagSensors' -as [type])) { Add-Type -Path $script:SensorenCs.Dll }

    Import-MinibenchTestModule -Parts 'Kern\Werkzeuge.ps1', 'Kern\Sensoren.ps1' -Functions 'Get-SafeName', 'Show-Sub', 'Hide-Sub', 'Write-Heartbeat', 'Send-GuiEvent', 'Get-CimCached' -Setup @'
$script:CimCache = @{}
$script:TestFindings = New-Object System.Collections.Generic.List[object]
function Add-Finding { param([string]$Level, [string]$Area, [string]$Text) $script:TestFindings.Add([pscustomobject]@{ Stufe = $Level; Bereich = $Area; Befund = $Text }) }
function Write-Checkpoint { param([string]$Kind, [string]$Text) }
function Add-ChangeRecord { param([string]$Modul, [string]$Schritt, [string]$Titel, [string]$Risiko, [string]$Art, [string]$Ziel, [string]$Vorher = '', [string]$Nachher = '', $Daten = $null, [string]$Gegenbefehl = '', [switch]$NurHinweis)
    $script:TestChanges += [pscustomobject]@{ Titel = $Titel; Risiko = $Risiko; NurHinweis = [bool]$NurHinweis } }
function Invoke-External { param([string]$File, [string]$Arguments = '', [int]$TimeoutSec = 600, $Encoding = $null, [string]$Progress = '', [int]$ExpectedSec = 0, [switch]$OhneUeberspringen) [pscustomobject]@{ ExitCode = 0; Output = ''; Error = ''; TimedOut = $false } }
function Get-CpuSample { [pscustomobject]@{ Last = 5; Leistung = 100; MaxLeistung = 100; MaxFreq = 100; MHz = 3600; MaxMHz = 3600; Temp = $null } }
function Get-ThermalZoneData { @() }
$script:TestChanges = @()
'@
    function New-DataDir {
        $d = Join-Path $TestDrive ([guid]::NewGuid().ToString('N'))
        New-Item -ItemType Directory -Path (Join-Path $d 'Tools') -Force | Out-Null
        Set-ModuleVar 'DataDir' $d
        Set-ModuleVar 'TestChanges' @()
        Set-ModuleVar 'PawnIoByUs' $false
        Set-ModuleVar 'PawnIoInstalledRun' $false
        Set-ModuleVar 'Sens' $null
        & (Get-Module MinibenchTest) { $script:ToolIssues.Clear(); $script:SensorNotes.Clear() }
        return $d
    }
    function New-Rd([string]$Gruppe, [string]$Art, [string]$Name, $Wert, [string]$Geraet = 'Gerät', [string]$Quelle = 'LHM', $TjMax = $null) {
        MinibenchTest\New-SensorReading ('{0}/{1}/{2}/{3}' -f $Quelle, $Gruppe, $Art, $Name) $Quelle $Gruppe $Geraet $Art $Name '' $Wert '' $TjMax
    }
    # Verlauf für den Drosselnachweis: n Punkte im Abstand von 3 s, Werte als Skriptblock je Index
    function New-Series([int]$N, [scriptblock]$Mhz, [scriptblock]$Temp = { $null }, [scriptblock]$Watt = { $null }, [string]$Quelle = 'LHM', [scriptblock]$Win = $null) {
        @(for ($i = 0; $i -lt $N; $i++) {
            $c = & $Mhz $i
            [pscustomobject]@{ T = 12 + 3 * $i; MHz = $(if ($Win) { & $Win $i } else { $c }); CpuMHz = $c; CpuTemp = (& $Temp $i); CpuTempQ = $Quelle; CpuW = (& $Watt $i); MaxFreq = 100; Cpu = $true; Last = 100 }
        })
    }
}

Describe 'LibreHardwareMonitor über Reflexion (nachgebaute Bibliothek)' {
    BeforeAll {
        $fake = @'
using System;
using System.Collections.Generic;
namespace LibreHardwareMonitor.Hardware {
    public enum SensorType { Voltage, Current, Power, Clock, Temperature, Load, Frequency, Fan, Flow, Control, Level, Factor, Data, SmallData, Throughput, Timing }
    public enum HardwareType { Motherboard, SuperIO, Cpu, Memory, GpuNvidia, GpuAmd, GpuIntel, Storage, Network, Cooler, EmbeddedController, Psu, Battery, PowerMonitor }
    public class Identifier { string s; public Identifier(string s) { this.s = s; } public override string ToString() { return s; } }
    public interface IParameter { string Name { get; } float Value { get; } }
    public interface ISensor { string Name { get; } SensorType SensorType { get; } float? Value { get; } Identifier Identifier { get; } IReadOnlyList<IParameter> Parameters { get; } }
    public interface IHardware { string Name { get; } HardwareType HardwareType { get; } ISensor[] Sensors { get; } IHardware[] SubHardware { get; } void Update(); }
    public class P : IParameter { public string Name { get; set; } public float Value { get; set; } }
    public class S : ISensor { public string Name { get; set; } public SensorType SensorType { get; set; } public float? Value { get; set; } public Identifier Identifier { get; set; } public IReadOnlyList<IParameter> Parameters { get; set; } }
    public class H : IHardware {
        public string Name { get; set; } public HardwareType HardwareType { get; set; } public ISensor[] Sensors { get; set; } public IHardware[] SubHardware { get; set; }
        public static int Delay;
        public int OwnDelay;
        public static int CrashUpdates;
        public int Updates; public bool Fail, Crash; public void Update() { Updates++; if (Delay + OwnDelay > 0) System.Threading.Thread.Sleep(Delay + OwnDelay); if (Fail) throw new InvalidOperationException("kaputt"); if (Crash) { CrashUpdates++; throw new AccessViolationException("ADL2_Adapter_FrameMetrics_Get"); } }
    }
    public class Computer {
        public static int Opened, Closed;
        // wie LibreHardwareMonitor: Eine Gruppe, die nach Open eingeschaltet wird, legt ihre Geräte im Setter an (ab v4.15 genutzt)
        public static Dictionary<string, int> EnableDelay = new Dictionary<string, int>();
        bool open, gpuOn, boardOn, memOn, storOn;
        public bool IsCpuEnabled { get; set; }
        public bool IsGpuEnabled { get { return gpuOn; } set { if (value && !gpuOn && open) Late("Gpu"); gpuOn = value; } }
        public bool IsMotherboardEnabled { get { return boardOn; } set { if (value && !boardOn && open) Late("Motherboard"); boardOn = value; } }
        public bool IsMemoryEnabled { get { return memOn; } set { if (value && !memOn && open) Late("Memory"); memOn = value; } }
        public bool IsStorageEnabled { get { return storOn; } set { if (value && !storOn && open) Late("Storage"); storOn = value; } }
        public bool IsBatteryEnabled { get; set; } public bool IsControllerEnabled { get; set; } public bool IsNetworkEnabled { get; set; } public bool IsPsuEnabled { get; set; }
        public static bool LastStorage;
        public static int StorageDelay;
        List<IHardware> hw = new List<IHardware>();
        public IList<IHardware> Hardware { get { lock (hw) return new List<IHardware>(hw); } }
        static S Sn(string n, SensorType t, float? v, string id, float tj) {
            S s = new S(); s.Name = n; s.SensorType = t; s.Value = v; s.Identifier = new Identifier(id);
            List<IParameter> ps = new List<IParameter>(); if (tj > 0) { P p = new P(); p.Name = "TjMax [°C]"; p.Value = tj; ps.Add(p); P q = new P(); q.Name = "TSlope [°C]"; q.Value = 1; ps.Add(q); }
            s.Parameters = ps; return s;
        }
        void Late(string g) {
            int d; if (EnableDelay.TryGetValue(g, out d) && d > 0) System.Threading.Thread.Sleep(d);
            List<IHardware> l = Make(g); lock (hw) hw.AddRange(l);
        }
        List<IHardware> Make(string g) {
            List<IHardware> l = new List<IHardware>();
            if (g == "Motherboard") {
                H sio = new H(); sio.Name = "Nuvoton NCT6798D"; sio.HardwareType = HardwareType.SuperIO; sio.SubHardware = new IHardware[0];
                sio.Sensors = new ISensor[] { Sn("CPU Fan", SensorType.Fan, 1180, "/lpc/nct6798d/0/fan/1", 0), Sn("+12V", SensorType.Voltage, 12.096f, "/lpc/nct6798d/0/voltage/2", 0) };
                H mb = new H(); mb.Name = "ASUS PRIME Z690-P"; mb.HardwareType = HardwareType.Motherboard; mb.Sensors = new ISensor[0]; mb.SubHardware = new IHardware[] { sio };
                l.Add(mb);
            } else if (g == "Gpu") {
                H bad = new H(); bad.Name = "Defekt"; bad.HardwareType = HardwareType.GpuIntel; bad.Fail = true; bad.SubHardware = new IHardware[0];
                bad.Sensors = new ISensor[] { Sn("GPU Core", SensorType.Temperature, 40, "/gpu-intel/0/temperature/0", 0) };
                // Praxistest vom 20.11.2026: Zugriffsverletzung im AMD-Treiber beim Aktualisieren
                H amd = new H(); amd.Name = "AMD Radeon RX 9060 XT"; amd.HardwareType = HardwareType.GpuAmd; amd.Crash = true; amd.SubHardware = new IHardware[0];
                amd.Sensors = new ISensor[] { Sn("GPU Core", SensorType.Temperature, 55, "/gpu-amd/0/temperature/0", 0) };
                l.Add(bad); l.Add(amd);
            } else if (g == "Storage") {
                H ssd = new H(); ssd.Name = "Samsung SSD 980 1TB"; ssd.HardwareType = HardwareType.Storage; ssd.SubHardware = new IHardware[0]; ssd.OwnDelay = StorageDelay;
                ssd.Sensors = new ISensor[] { Sn("Composite Temperature", SensorType.Temperature, 41, "/nvme/0/temperature/0", 0) };
                l.Add(ssd);
            } else if (g == "Memory" && open) {
                // nur beim späteren Zuschalten: die Tests vor v4.15 zählen die Geräte ohne Arbeitsspeicher
                H dimm = new H(); dimm.Name = "DIMM #1"; dimm.HardwareType = HardwareType.Memory; dimm.SubHardware = new IHardware[0];
                dimm.Sensors = new ISensor[] { Sn("DIMM #1", SensorType.Temperature, 38, "/memory/dimm/0/temperature/0", 0), Sn("tCKAVGmin (Minimum Cycle Time)", SensorType.Timing, 0.625f, "/memory/dimm/0/timing/0", 0), Sn("tAA (CAS Latency Time)", SensorType.Timing, 13.75f, "/memory/dimm/0/timing/1", 0) };
                l.Add(dimm);
            }
            return l;
        }
        public void Open() {
            Opened++; LastStorage = IsStorageEnabled;
            H cpu = new H(); cpu.Name = "Intel Core i7-12700"; cpu.HardwareType = HardwareType.Cpu; cpu.SubHardware = new IHardware[0];
            cpu.Sensors = new ISensor[] { Sn("CPU Package", SensorType.Temperature, 61.5f, "/intelcpu/0/temperature/13", 100), Sn("P-Core #1", SensorType.Clock, 4700, "/intelcpu/0/clock/1", 0),
                Sn("CPU Package", SensorType.Power, 88.25f, "/intelcpu/0/power/0", 0), Sn("CPU Total", SensorType.Load, 97, "/intelcpu/0/load/0", 0), Sn("Bus Speed", SensorType.Clock, null, "/intelcpu/0/clock/0", 0),
                Sn("CPU Core", SensorType.Factor, 47, "/intelcpu/0/factor/0", 0), Sn("Wert", SensorType.Data, 1, "/intelcpu/0/data/0", 0) };
            H net = new H(); net.Name = "Ethernet"; net.HardwareType = HardwareType.Network; net.SubHardware = new IHardware[0];
            net.Sensors = new ISensor[] { Sn("Upload Speed", SensorType.Throughput, 5, "/nic/0/throughput/0", 0) };
            lock (hw) {
                hw.Add(cpu);
                if (IsMotherboardEnabled) hw.AddRange(Make("Motherboard"));
                if (IsGpuEnabled) hw.AddRange(Make("Gpu"));
                hw.Add(net);
                if (IsStorageEnabled) hw.AddRange(Make("Storage"));
            }
            open = true;
        }
        public void Close() { Closed++; }
    }
}
namespace LibreHardwareMonitor.PawnIo { public class PawnIo { public static bool IsInstalled { get { return true; } } public static Version Version { get { return new Version(2, 2, 0, 0); } } } }
'@
        # nicht in TestDrive: Windows sperrt eine geladene DLL bis zum Prozessende, Pester könnte TestDrive nicht löschen.
        # Eigener Ordner dieses Testprozesses (Get-KernOrdner); Ordner beendeter Testläufe entfernt der nächste Lauf.
        $script:fakeDir = Join-Path (Get-KernOrdner) ('LHM_' + [guid]::NewGuid().ToString('N').Substring(0, 8))
        New-Item -ItemType Directory -Path $script:fakeDir -Force | Out-Null
        $script:fakeDll = Join-Path $script:fakeDir 'LibreHardwareMonitorLib.dll'
        Add-Type -TypeDefinition $fake -OutputAssembly $script:fakeDll -OutputType Library
        if (-not ('DiagSensors' -as [type])) { throw ('Sensoren.cs nicht geladen: ' + $script:SensorenCs.Meldung) }
    }
    It 'Grundwerte: alte Werte höchstens 10 s, Ausfall erst nach 30 s, Datenträger höchstens alle 30 s und ohne Warten' {
        [DiagSensors]::StaleMaxMs | Should -Be 10000
        [DiagSensors]::HangAfterMs | Should -Be 30000
        [DiagSensors]::StorageIntervalMs | Should -Be 30000
        [DiagSensors]::StorageWaitMs | Should -Be 0
    }
    It 'das Skript ruft die Bibliothek nur mit Zeitlimit auf' {
        $ps = Get-PartText 'Kern\Sensoren.ps1'
        $ps | Should -Match '\[DiagSensors\]::OpenTimed\('
        $ps | Should -Match '\[DiagSensors\]::ReadTimed\('
        $ps | Should -Not -Match '\[DiagSensors\]::(Open|Read)\('
    }
    It 'meldet eine fehlende Bibliothek als Fehler statt abzubrechen' {
        [DiagSensors]::Open((Join-Path $TestDrive 'fehlt/LibreHardwareMonitorLib.dll'), $true, $true, $true, $true, $true, $true, $false) | Should -BeFalse
        [DiagSensors]::LastError | Should -Not -BeNullOrEmpty
        [DiagSensors]::IsOpen | Should -BeFalse
    }
    It 'öffnet die Bibliothek und liest nur unterstützte Sensorarten' {
        [DiagSensors]::Open($script:fakeDll, $true, $true, $true, $true, $false, $true, $false) | Should -BeTrue
        [DiagSensors]::LastError | Should -BeNullOrEmpty
        [DiagSensors]::PawnIoState() | Should -Match 'installiert 2\.2'
        $r = @([DiagSensors]::Read())
        @($r | ForEach-Object { $_.Art } | Select-Object -Unique | Sort-Object) | Should -Be @('Auslastung', 'Leistung', 'Lüfter', 'Spannung', 'Takt', 'Temperatur')
        @($r | Where-Object { $_.Name -eq 'Wert' -or $_.Name -eq 'Upload Speed' }).Count | Should -Be 0
    }
    It 'gibt die Speicherauswahl an die Bibliothek weiter' {
        [LibreHardwareMonitor.Hardware.Computer]::LastStorage | Should -BeFalse
    }
    It 'ordnet Gruppen, Einheiten und Geräte zu' {
        $r = @([DiagSensors]::Read())
        $t = $r | Where-Object { $_.Key -eq '/intelcpu/0/temperature/13' }
        $t.Gruppe | Should -Be 'CPU'; $t.Einheit | Should -Be '°C'; $t.Wert | Should -Be 61.5; $t.Geraet | Should -Be 'Intel Core i7-12700'
        $t.TjMax | Should -Be 100
        $f = $r | Where-Object { $_.Name -eq 'CPU Fan' }
        $f.Gruppe | Should -Be 'Mainboard'; $f.Einheit | Should -Be 'U/min'; $f.Geraet | Should -Be 'ASUS PRIME Z690-P / Nuvoton NCT6798D'
        ($r | Where-Object { $_.Name -eq '+12V' }).Wert | Should -BeGreaterThan 12.09
    }
    It 'liefert fehlende Werte als NaN und übersteht fehlerhafte Hardware' {
        $r = @([DiagSensors]::Read())
        [double]::IsNaN(($r | Where-Object { $_.Name -eq 'Bus Speed' }).Wert) | Should -BeTrue
        ($r | Where-Object { $_.Key -eq '/gpu-intel/0/temperature/0' }).Wert | Should -Be 40
        [DiagSensors]::UpdateErrors | Should -BeGreaterThan 0
    }
    It 'schaltet ein Gerät nach einer Zugriffsverletzung im Treiber ab und liest die übrigen weiter (Praxistest vom 20.11.2026)' {
        $r = @([DiagSensors]::Read())
        @($r | Where-Object { $_.Key -like '/gpu-amd/*' }).Count | Should -Be 0
        ($r | Where-Object { $_.Key -eq '/intelcpu/0/temperature/13' }).Wert | Should -Be 61.5
        @([DiagSensors]::BlockedHardware) | Should -Be @('AMD Radeon RX 9060 XT')
        [DiagSensors]::BlockedError | Should -Match 'AccessViolationException'
        # das Gerät wird nach dem ersten Fehler nicht mehr aufgerufen
        [LibreHardwareMonitor.Hardware.H]::CrashUpdates | Should -Be 1
    }
    It 'Zugriffsverletzungen werden auch als Ausnahme mit beschädigtem Prozesszustand abgefangen' {
        # Eine echte Zugriffsverletzung aus nativem Code erreicht ein catch in .NET 4 nur mit diesem Attribut
        $cs = Get-SrcText 'Kern/Sensoren.cs'
        foreach ($m in 'SafeUpdate', 'ReadGuarded', 'Open') {
            $cs | Should -Match ('\[HandleProcessCorruptedStateExceptions, SecurityCritical\]\s+(public |)static \w+(\[\])? {0}\(' -f $m)
        }
        $cs | Should -Not -Match 'mUpdate\.Invoke\(hw, null\); \} catch'
    }
    It 'schließt die Bibliothek' {
        [DiagSensors]::Close()
        [DiagSensors]::IsOpen | Should -BeFalse
        [LibreHardwareMonitor.Hardware.Computer]::Closed | Should -Be 1
        @([DiagSensors]::Read()).Count | Should -Be 0
    }
    It 'eine verspätete Abfrage liefert die letzten Werte statt die Sensoren abzuschalten (Praxistest Ryzen 5 5600)' {
        [DiagSensors]::OpenTimed($script:fakeDll, $true, $true, $true, $true, $false, $true, $false, 5000) | Should -BeTrue
        $n0 = @([DiagSensors]::ReadTimed(5000)).Count
        $n0 | Should -BeGreaterThan 0
        $slow0 = [DiagSensors]::SlowReads
        # fünf Geräte je 400 ms: eine Abfrage dauert rund 2 s
        [LibreHardwareMonitor.Hardware.H]::Delay = 400
        $sw = [Diagnostics.Stopwatch]::StartNew()
        @([DiagSensors]::ReadTimed(500)).Count | Should -Be $n0
        $sw.ElapsedMilliseconds | Should -BeLessThan 1500
        [DiagSensors]::LastStale | Should -BeTrue
        [DiagSensors]::Hung | Should -BeFalse
        [DiagSensors]::SlowReads | Should -Be ($slow0 + 1)
        # solange die Abfrage läuft: kurz warten, keine zweite Abfrage, wieder die letzten Werte
        $sw.Restart()
        @([DiagSensors]::ReadTimed(5000)).Count | Should -Be $n0
        $sw.ElapsedMilliseconds | Should -BeLessThan 800
        [DiagSensors]::SlowReads | Should -Be ($slow0 + 1)
        Start-Sleep -Milliseconds 2500
        [LibreHardwareMonitor.Hardware.H]::Delay = 0
        @([DiagSensors]::ReadTimed(5000)).Count | Should -Be $n0
        [DiagSensors]::LastStale | Should -BeFalse
        [DiagSensors]::MaxReadMs | Should -BeGreaterThan 1500
    }
    It 'verzögerte Abfragen stehen mit Anzahl und längster Dauer im Bericht' {
        Set-ModuleVar 'Sens' ([pscustomobject]@{ LhmVersion = '0.9.4' })
        try {
            MinibenchTest\Get-SensorDelayText | Should -Match '^LibreHardwareMonitor antwortete \d+x verzögert \(längste Abfrage \d'
            $l = @(MinibenchTest\Get-SensorSeriesLines (MinibenchTest\Get-SensorSeriesStats @()) $null)
            ($l -join "`n") | Should -Match '  Sensoren: LibreHardwareMonitor antwortete \d+x verzögert'
            Set-ModuleVar 'Sens' ([pscustomobject]@{ LhmVersion = '' })
            MinibenchTest\Get-SensorDelayText | Should -BeNullOrEmpty
        } finally { Set-ModuleVar 'Sens' $null }
    }
    It 'eine längst fertige verspätete Abfrage gilt als zu alt: neu lesen, Dauer bis zum Ende der Abfrage gemessen' {
        [DiagSensors]::ResetStats()
        [DiagSensors]::StaleMaxMs = 300
        [LibreHardwareMonitor.Hardware.H]::Delay = 300   # rund 1,5 s je Abfrage
        @([DiagSensors]::ReadTimed(500)) | Out-Null
        [DiagSensors]::LastStale | Should -BeTrue
        Start-Sleep -Milliseconds 3000
        [LibreHardwareMonitor.Hardware.H]::Delay = 0
        $sw = [Diagnostics.Stopwatch]::StartNew()
        @([DiagSensors]::ReadTimed(5000)).Count | Should -BeGreaterThan 0
        [DiagSensors]::LastStale | Should -BeFalse
        [DiagSensors]::MaxReadMs | Should -BeLessThan 2500
        [DiagSensors]::SlowReads | Should -Be 1
        [DiagSensors]::StaleMaxMs = 10000
    }
    It 'gilt erst als ausgefallen, wenn eine Abfrage länger als HangAfterMs hängt' {
        [DiagSensors]::HangAfterMs = 1000
        [LibreHardwareMonitor.Hardware.H]::Delay = 3000
        @([DiagSensors]::ReadTimed(500)).Count | Should -BeGreaterThan 0
        [DiagSensors]::Hung | Should -BeFalse
        Start-Sleep -Milliseconds 700
        @([DiagSensors]::ReadTimed(500)).Count | Should -Be 0
        [DiagSensors]::Hung | Should -BeTrue
        [DiagSensors]::LastError | Should -Match 'antwortet nicht'
        @([DiagSensors]::ReadTimed(500)).Count | Should -Be 0
        [DiagSensors]::OpenTimed($script:fakeDll, $true, $true, $true, $true, $false, $true, $false, 1000) | Should -BeFalse
        [LibreHardwareMonitor.Hardware.H]::Delay = 0
        [DiagSensors]::HangAfterMs = 30000
        [DiagSensors]::Close()
        [DiagSensors]::IsOpen | Should -BeFalse
        [DiagSensors]::Hung = $false
    }
    It 'liest Datenträger getrennt, eine anlaufende Festplatte hält die übrigen Werte nicht auf' {
        Start-Sleep -Milliseconds 3500   # hängende Abfrage des vorigen Tests endet im Hintergrund
        [LibreHardwareMonitor.Hardware.Computer]::StorageDelay = 1500
        [DiagSensors]::StorageIntervalMs = 0
        [DiagSensors]::OpenTimed($script:fakeDll, $true, $true, $true, $true, $true, $true, $false, 5000) | Should -BeTrue
        $sw = [Diagnostics.Stopwatch]::StartNew()
        $r = @([DiagSensors]::ReadTimed(5000))
        $sw.ElapsedMilliseconds | Should -BeLessThan 1000
        @($r | Where-Object { $_.Gruppe -eq 'CPU' }).Count | Should -BeGreaterThan 0
        @($r | Where-Object { $_.Gruppe -eq 'Datenträger' }).Count | Should -Be 0
        Start-Sleep -Milliseconds 1800
        $r = @([DiagSensors]::ReadTimed(5000))
        ($r | Where-Object { $_.Gruppe -eq 'Datenträger' }).Wert | Should -Be 41
        # Momentaufnahme: auf die Datenträger warten (StorageWaitMs)
        [DiagSensors]::Close(); [DiagSensors]::StorageWaitMs = 5000
        [DiagSensors]::OpenTimed($script:fakeDll, $true, $true, $true, $true, $true, $true, $false, 5000) | Should -BeTrue
        # Wartezeit auf die Datenträger zählt nicht als verspätete Abfrage
        $slow = [DiagSensors]::SlowReads
        $r = @([DiagSensors]::ReadTimed(500))
        ($r | Where-Object { $_.Gruppe -eq 'Datenträger' }).Wert | Should -Be 41
        [DiagSensors]::LastStale | Should -BeFalse
        [DiagSensors]::SlowReads | Should -Be $slow
        [DiagSensors]::StorageWaitMs = 0; [DiagSensors]::StorageIntervalMs = 30000
        [LibreHardwareMonitor.Hardware.Computer]::StorageDelay = 0
        [DiagSensors]::Close()
    }
    It 'Momentaufnahme (-MitDatentraeger) wartet auf die erste Abfrage der Datenträger, danach wieder ohne Warten' {
        Mock -ModuleName MinibenchTest Get-AcpiReadings { @() }
        Mock -ModuleName MinibenchTest Get-BatteryReadings { @() }
        Mock -ModuleName MinibenchTest Get-StorageTempReadings { @() }
        Mock -ModuleName MinibenchTest Update-StorageTempCache { }
        [LibreHardwareMonitor.Hardware.Computer]::StorageDelay = 1500
        try {
            [DiagSensors]::OpenTimed($script:fakeDll, $true, $true, $true, $true, $true, $true, $false, 5000) | Should -BeTrue
            Set-ModuleVar 'Sens' ([pscustomobject]@{ Lhm = $true; LhmFehler = ''; LhmVerzoegert = $false; NvSmi = ''; Hinweise = (New-Object System.Collections.Generic.List[string]); StorageCache = @(); StorageZeit = [datetime]::MinValue; GpuLimits = @{} })
            $r = MinibenchTest\Get-SensorReadings -MitDatentraeger -CpuSample ([pscustomobject]@{ MHz = 3600; Last = 5; MaxFreq = 100 })
            @($r | Where-Object { $_.Gruppe -eq 'Datenträger' -and $_.Quelle -eq 'LHM' }).Count | Should -Be 1
            @($r | Where-Object { $_.Gruppe -eq 'Datenträger' -and $_.Quelle -eq 'LHM' })[0].Wert | Should -Be 41
            @($r | Where-Object { $_.Gruppe -eq 'CPU' -and $_.Quelle -eq 'LHM' }).Count | Should -BeGreaterThan 0
            [DiagSensors]::StorageWaitMs | Should -Be 0
            [DiagSensors]::LastStale | Should -BeFalse
        } finally {
            [LibreHardwareMonitor.Hardware.Computer]::StorageDelay = 0
            [DiagSensors]::Close()
            Set-ModuleVar 'Sens' $null
        }
    }
    It 'Gruppen und Arten decken alle Hardwaretypen ab' {
        foreach ($h in 'Cpu', 'GpuNvidia', 'GpuAmd', 'GpuIntel', 'Motherboard', 'SuperIO', 'EmbeddedController', 'Memory', 'Storage', 'Battery', 'Cooler', 'Psu') { [DiagSensors]::Group($h) | Should -Not -BeNullOrEmpty -Because $h }
        [DiagSensors]::Group('Network') | Should -BeNullOrEmpty
        $u = ''; [DiagSensors]::Kind('Throughput', [ref]$u) | Should -BeNullOrEmpty
    }
    It 'liest die Timings der RAM-Module, ohne sie unter die Messwerte zu mischen (ab v4.20)' {
        [DiagSensors]::Close()
        [DiagSensors]::OpenTimed($script:fakeDll, $true, $false, $false, $false, $false, $false, $false, 5000) | Should -BeTrue
        try {
            [DiagSensors]::EnableTimed('Memory', 5000) | Should -BeTrue
            $r = @([DiagSensors]::ReadTimed(5000) | Where-Object { $_.Gruppe -eq 'RAM' })
            $r.Count | Should -Be 1
            $r[0].Art | Should -Be 'Temperatur'
            $z = @([DiagSensors]::SpdZeiten())
            $z.Count | Should -Be 2
            ($z | Where-Object { $_.Name -like 'tAA*' }).Wert | Should -Be 13.75
            $z[0].Geraet | Should -Be 'DIMM #1'
        } finally { [DiagSensors]::Close() }
    }
    # Diese beiden Tests stehen am Ende: Eine Gruppe, die nicht antwortet, bleibt für den ganzen Prozess aus.
    It 'öffnet stufenweise: eine Gruppe, die nicht antwortet, bleibt aus, die übrigen Sensoren laufen (Praxistest vom 04.12.2026)' {
        [DiagSensors]::Close()
        $closed = [LibreHardwareMonitor.Hardware.Computer]::Closed
        [DiagSensors]::OpenTimed($script:fakeDll, $true, $false, $false, $false, $false, $false, $false, 5000) | Should -BeTrue
        $r = @([DiagSensors]::ReadTimed(5000))
        @($r | Where-Object { $_.Gruppe -eq 'CPU' }).Count | Should -BeGreaterThan 0
        @($r | Where-Object { $_.Name -eq 'CPU Fan' }).Count | Should -Be 0
        [DiagSensors]::EnableTimed('Motherboard', 5000) | Should -BeTrue
        [DiagSensors]::EnableTimed('Unbekannt', 5000) | Should -BeFalse
        [DiagSensors]::LastError | Should -Match 'unbekannte Gruppe'
        [LibreHardwareMonitor.Hardware.Computer]::EnableDelay['Memory'] = 1500
        try {
            $sw = [Diagnostics.Stopwatch]::StartNew()
            [DiagSensors]::EnableTimed('Memory', 500) | Should -BeFalse
            $sw.ElapsedMilliseconds | Should -BeLessThan 1300
            [DiagSensors]::LastError | Should -Match 'Memory antwortet nicht \(Öffnen dauerte länger als 0\.5 s\)'
            @([DiagSensors]::LateGroups) | Should -Be @('Memory')
            [DiagSensors]::Hung | Should -BeFalse
            # die Gruppe wird im Hintergrund doch noch fertig: ihre Geräte bleiben trotzdem aus, kein zweiter Versuch
            Start-Sleep -Milliseconds 1500
            $sw.Restart()
            [DiagSensors]::EnableTimed('Memory', 5000) | Should -BeFalse
            $sw.ElapsedMilliseconds | Should -BeLessThan 200
            $r = @([DiagSensors]::ReadTimed(5000))
            ($r | Where-Object { $_.Name -eq 'CPU Fan' }).Wert | Should -Be 1180
            @($r | Where-Object { $_.Key -like '/memory/*' }).Count | Should -Be 0
            # solange ein Zuschalten hing, ruft Close die Bibliothek nicht mehr auf
            [DiagSensors]::Close()
            [DiagSensors]::IsOpen | Should -BeFalse
            [LibreHardwareMonitor.Hardware.Computer]::Closed | Should -Be $closed
        } finally { [LibreHardwareMonitor.Hardware.Computer]::EnableDelay.Clear(); [DiagSensors]::Close() }
    }
    It 'Open-SensorLibrary protokolliert jede Stufe, eine langsame Gruppe verbraucht den Zeitrahmen nicht für alle' {
        $alt = Get-ModuleVar 'SensorOeffnenMs'
        $s = [pscustomobject]@{ Lhm = $false; LhmLief = $false; LhmGrund = ''; LhmFehler = ''; LhmVersion = ''; LhmStufen = ''; Treiber = 'PawnIO 2.2'; Hinweise = (New-Object System.Collections.Generic.List[string]) }
        [LibreHardwareMonitor.Hardware.Computer]::EnableDelay['Gpu'] = 1200
        try {
            Set-ModuleVar 'SensorOeffnenMs' @{ Prozessor = 5000; Stufe = 600; Gesamt = 1500 }
            $sw = [Diagnostics.Stopwatch]::StartNew()
            MinibenchTest\Open-SensorLibrary $s $script:fakeDll -OhneDatentraeger
            $sw.ElapsedMilliseconds | Should -BeLessThan 2500
            $s.Lhm | Should -BeTrue
            $s.LhmStufen | Should -Match '^Prozessor \d'
            $s.LhmStufen | Should -Match 'Grafik antwortet nicht'
            $s.LhmStufen | Should -Match 'Mainboard nicht geöffnet \(Zeitrahmen verbraucht\)'
            $s.LhmStufen | Should -Match 'Arbeitsspeicher (nicht geöffnet|bleibt aus)'
            $s.LhmStufen | Should -Not -Match 'Datenträger'
            ($s.Hinweise -join ' ') | Should -Match 'Grafik antwortete beim Öffnen nicht'
            @([DiagSensors]::ReadTimed(5000) | Where-Object { $_.Gruppe -eq 'CPU' }).Count | Should -BeGreaterThan 0
            # nochmals öffnen (wie die Live-Ansicht): die Grafik wird nicht erneut aufgerufen
            [DiagSensors]::Close()
            Set-ModuleVar 'SensorOeffnenMs' @{ Prozessor = 5000; Stufe = 3000; Gesamt = 10000 }
            $s.Hinweise.Clear()
            MinibenchTest\Open-SensorLibrary $s $script:fakeDll -OhneDatentraeger
            $s.LhmStufen | Should -Match 'Grafik bleibt aus \(antwortete vorher nicht\)'
            $s.LhmStufen | Should -Match 'Mainboard \d'
            ($s.Hinweise -join ' ') | Should -Match 'Grafik hat in dieser Prüfung schon einmal nicht geantwortet'
        } finally {
            Set-ModuleVar 'SensorOeffnenMs' $alt
            [LibreHardwareMonitor.Hardware.Computer]::EnableDelay.Clear()
            [DiagSensors]::Close()
        }
    }
    It 'Open-SensorLibrary überspringt eine Gruppe, die auf diesem PC zuletzt nicht antwortete (ab v4.16)' {
        $alt = Get-ModuleVar 'SensorOeffnenMs'
        $s = [pscustomobject]@{ Lhm = $false; LhmLief = $false; LhmGrund = ''; LhmFehler = ''; LhmVersion = ''; LhmStufen = ''; Treiber = 'PawnIO 2.2'; Hinweise = (New-Object System.Collections.Generic.List[string]) }
        # Datenträger hängt (wie auf dem Core i5-6600K): wird nicht aufgerufen, kostet also keine Zeit
        [LibreHardwareMonitor.Hardware.Computer]::EnableDelay['Storage'] = 5000
        try {
            Set-ModuleVar 'SensorOeffnenMs' @{ Prozessor = 5000; Stufe = 3000; Gesamt = 10000 }
            Set-ModuleVar 'SensorAusCache' @{ Storage = (Get-Date).Date.AddDays(-2) }
            $sw = [Diagnostics.Stopwatch]::StartNew()
            MinibenchTest\Open-SensorLibrary $s $script:fakeDll
            $sw.ElapsedMilliseconds | Should -BeLessThan 2500
            $s.LhmStufen | Should -Match 'Datenträger übersprungen \(antwortete auf diesem PC am \d\d\.\d\d\.\d{4} nicht\)'
            # Gruppen, die frühere Tests als hängend markiert haben (LateGroups), bleiben im selben Prozess aus
            $s.LhmStufen | Should -Match 'Mainboard \d'
            ($s.Hinweise -join ' ') | Should -Match 'Datenträger antwortete auf diesem PC am .* und bleibt bis .* aus'
        } finally {
            Set-ModuleVar 'SensorOeffnenMs' $alt
            Set-ModuleVar 'SensorAusCache' $null
            [LibreHardwareMonitor.Hardware.Computer]::EnableDelay.Clear()
            [DiagSensors]::Close()
        }
    }
    It 'eine Gruppe ohne Antwort wird für dieses Gerät vermerkt' {
        $alt = Get-ModuleVar 'SensorOeffnenMs'
        $s = [pscustomobject]@{ Lhm = $false; LhmLief = $false; LhmGrund = ''; LhmFehler = ''; LhmVersion = ''; LhmStufen = ''; Treiber = 'PawnIO 2.2'; Hinweise = (New-Object System.Collections.Generic.List[string]) }
        [LibreHardwareMonitor.Hardware.Computer]::EnableDelay['Motherboard'] = 1500
        Mock -ModuleName MinibenchTest Add-SensorAus { }
        try {
            Set-ModuleVar 'SensorOeffnenMs' @{ Prozessor = 5000; Stufe = 500; Gesamt = 10000 }
            Set-ModuleVar 'SensorAusCache' @{}
            MinibenchTest\Open-SensorLibrary $s $script:fakeDll -OhneDatentraeger
            $s.LhmStufen | Should -Match 'Mainboard antwortet nicht'
            Should -Invoke -ModuleName MinibenchTest Add-SensorAus -Times 1 -Exactly -ParameterFilter { $Gruppe -eq 'Motherboard' }
        } finally {
            Set-ModuleVar 'SensorOeffnenMs' $alt
            Set-ModuleVar 'SensorAusCache' $null
            [LibreHardwareMonitor.Hardware.Computer]::EnableDelay.Clear()
            [DiagSensors]::Close()
        }
    }
    It 'Grundwerte für das stufenweise Öffnen: Prozessor 20 s, je Gruppe 8 s, alle Gruppen zusammen 20 s' {
        $m = Get-ModuleVar 'SensorOeffnenMs'
        $m.Prozessor | Should -Be 20000; $m.Stufe | Should -Be 8000; $m.Gesamt | Should -Be 20000
        @((Get-ModuleVar 'SensorStufen') | ForEach-Object { $_.Gruppe }) | Should -Be @('Gpu', 'Motherboard', 'Battery', 'Memory', 'Storage')
        (Get-PartText 'Kern\Sensoren.ps1') | Should -Match '\[DiagSensors\]::EnableTimed\('
    }
}

Describe 'Sensorgruppen je Gerät aussetzen und Werte für die Seite Sensoren live (ab v4.16)' {
    It 'Select-SensorAusAktiv nimmt Einträge innerhalb der Frist, ältere und unlesbare entfallen' {
        $jetzt = [datetime]'2026-12-07 10:00'
        $r = MinibenchTest\Select-SensorAusAktiv @('Storage|2026-12-05', 'Memory|2026-11-20', 'Zuverlaessigkeit|2026-12-07', 'kaputt', '|2026-12-01', 'Gpu|gestern') $jetzt 14
        @($r.Keys | Sort-Object) | Should -Be @('Storage', 'Zuverlaessigkeit')
        $r['Storage'] | Should -Be ([datetime]'2026-12-05')
        @((MinibenchTest\Select-SensorAusAktiv $null $jetzt 14).Keys).Count | Should -Be 0
    }
    It 'Add-SensorAus schreibt Gruppe und Datum in Geraete.json und ersetzt einen älteren Eintrag derselben Gruppe' {
        $d = Join-Path $TestDrive ('aus_' + [guid]::NewGuid().ToString('N'))
        New-Item -ItemType Directory -Path $d -Force | Out-Null
        Set-ModuleVar 'DataDir' $d
        & (Get-Module MinibenchTest) { function script:Get-DeviceIdentity { [pscustomobject]@{ Id = 'G-test' } } }
        try {
            Set-ModuleVar 'SensorAusCache' $null
            MinibenchTest\Add-SensorAus 'Storage'
            MinibenchTest\Add-SensorAus 'Zuverlaessigkeit'
            MinibenchTest\Add-SensorAus 'Storage'
            $e = MinibenchTest\Get-DeviceSetting 'G-test'
            @($e.SensorAus).Count | Should -Be 2
            @($e.SensorAus | Where-Object { $_ -like 'Storage|*' }).Count | Should -Be 1
            $e.SensorAus | Should -Contain ('Zuverlaessigkeit|' + (Get-Date).ToString('yyyy-MM-dd'))
            Set-ModuleVar 'SensorAusCache' $null
            @((MinibenchTest\Get-SensorAus).Keys | Sort-Object) | Should -Be @('Storage', 'Zuverlaessigkeit')
        } finally {
            Set-ModuleVar 'SensorAusCache' $null
            & (Get-Module MinibenchTest) { Remove-Item function:script:Get-DeviceIdentity -ErrorAction SilentlyContinue }
        }
    }
    It 'Send-SensorRows meldet jeden Sensor einmal und je Messung alle Werte, unplausible gesondert' {
        $script:ev = New-Object System.Collections.Generic.List[string]
        Mock -ModuleName MinibenchTest Send-GuiEvent { $script:ev.Add((@($Kind) + @($Parts)) -join '|') }
        Set-ModuleVar 'SensRowIdx' @{}
        $a = New-Rd 'CPU' 'Temperatur' 'CPU Package' 45
        $b = New-Rd 'GPU' 'Temperatur' 'GPU Core' 42
        $c = New-Rd 'Mainboard' 'Spannung' 'Vcore' $null
        $c.Status = 'unplausibel'; $c.Roh = 255; $c.Hinweis = 'außerhalb des Bereichs'
        MinibenchTest\Send-SensorRows @($a, $b, $c) 3
        MinibenchTest\Send-SensorRows @($a, $b) 5
        @($script:ev | Where-Object { $_ -like 'SENSDEF|*' }).Count | Should -Be 3
        $script:ev | Should -Contain 'SENSVAL|3|0:45;1:42'
        $script:ev | Should -Contain 'SENSVAL|5|0:45;1:42'
        @($script:ev | Where-Object { $_ -like 'SENSBAD|2|255|*' }).Count | Should -Be 1
    }
    It 'Lauf und Live-Ansicht senden über dieselbe Funktion, der Lasttest wartet im Leerlauf nicht auf die Datenträger' {
        (Get-PartText 'Module\Sensoren\Ablauf.ps1') | Should -Match 'Send-SensorRows \$rd \$el'
        (Get-PartText 'Module\Lasttest\Ablauf.ps1') | Should -Match 'Send-SensorRows \$rd'
        (Get-PartText 'Module\Lasttest\Ablauf.ps1') | Should -Not -Match '-Disk:\(\$i -eq 0\)'
        (Get-PartText 'Module\Diagnose\Ablauf.ps1') | Should -Match 'Send-SensorRows \$rd'
        (Get-PartText 'Kern\Sensoren.ps1') | Should -Match 'function Read-BenchSensorLead[\s\S]+?Send-SensorRows \$rd'
    }
}

Describe 'Leitwerte' {
    It 'Intel mit PawnIO: Package-Temperatur, TjMax, Kerntakt und Paketleistung' {
        $rd = @(
            (New-Rd 'CPU' 'Temperatur' 'Core Max' 70 -TjMax 100), (New-Rd 'CPU' 'Temperatur' 'CPU Package' 72 -TjMax 100), (New-Rd 'CPU' 'Temperatur' 'P-Core #1 Distance to TjMax' 28),
            (New-Rd 'CPU' 'Takt' 'P-Core #1' 4700), (New-Rd 'CPU' 'Takt' 'E-Core #1' 3600), (New-Rd 'CPU' 'Takt' 'Bus Speed' 100),
            (New-Rd 'CPU' 'Leistung' 'CPU Package' 125.4), (New-Rd 'CPU' 'Leistung' 'CPU Cores' 110), (New-Rd 'CPU' 'Auslastung' 'CPU Total' 99),
            (New-Rd 'Mainboard' 'Lüfter' 'Fan #2' 900 'Board'), (New-Rd 'Mainboard' 'Lüfter' 'CPU Fan' 1500 'Board'), (New-Rd 'Datenträger' 'Temperatur' 'Temperature' 44 'NVMe'), (New-Rd 'Datenträger' 'Temperatur' 'Temperature' 51 'SATA'))
        $l = MinibenchTest\Get-SensorLead $rd
        $l.CpuTemp | Should -Be 72; $l.CpuTempQ | Should -Be 'LHM'; $l.TjMax | Should -Be 100
        $l.CpuMHz | Should -Be 4150; $l.CpuW | Should -Be 125.4; $l.CpuLoad | Should -Be 99
        $l.Fan | Should -Be 1500; $l.DiskTemp | Should -Be 51
    }
    It 'AMD: Tctl/Tdie und effektiver Mittelwert' {
        $rd = @((New-Rd 'CPU' 'Temperatur' 'Core (Tctl/Tdie)' 88.4), (New-Rd 'CPU' 'Temperatur' 'CCD1 (Tdie)' 80), (New-Rd 'CPU' 'Takt' 'Cores (Average Effective)' 4380.6), (New-Rd 'CPU' 'Takt' 'Core #1' 4500), (New-Rd 'CPU' 'Leistung' 'Package' 142.0))
        $l = MinibenchTest\Get-SensorLead $rd
        $l.CpuTemp | Should -Be 88.4; $l.CpuMHz | Should -Be 4381; $l.CpuW | Should -Be 142; $l.TjMax | Should -BeNullOrEmpty
    }
    It 'ohne Treiber: ACPI als Ersatz, NVIDIA-Werte aus nvidia-smi' {
        $rd = @((New-Rd 'Mainboard' 'Temperatur' 'THRM' 27.8 'ACPI-Thermalzone' 'ACPI'), (New-Rd 'Mainboard' 'Temperatur' 'TZ00' 45 'ACPI-Thermalzone' 'ACPI'), (New-Rd 'CPU' 'Takt' 'Effektiver Takt' 3900 'Windows' 'Windows'), (New-Rd 'CPU' 'Auslastung' 'CPU gesamt' 12 'Windows' 'Windows'))
        $rd += @(MinibenchTest\ConvertFrom-NvidiaSmi '0, NVIDIA GeForce RTX 3060, 47, 1777, 7500, 112.53, 38, 97')
        $l = MinibenchTest\Get-SensorLead $rd
        $l.CpuTemp | Should -Be 45; $l.CpuTempQ | Should -Be 'ACPI'
        $l.CpuMHz | Should -Be 3900; $l.CpuMHzQ | Should -Be 'Windows'; $l.CpuLoad | Should -Be 12
        $l.GpuTemp | Should -Be 47; $l.GpuMHz | Should -Be 1777; $l.GpuW | Should -Be 112.5; $l.GpuLoad | Should -Be 97
    }
    It 'zwei Grafikkarten: die dedizierte statt der integrierten' {
        $rd = @((New-Rd 'GPU' 'Temperatur' 'GPU Core' 41 'Intel(R) UHD Graphics 770'), (New-Rd 'GPU' 'Leistung' 'GPU Power' 4 'Intel(R) UHD Graphics 770'),
            (New-Rd 'GPU' 'Temperatur' 'GPU Hot Spot' 80 'AMD Radeon RX 7800 XT'), (New-Rd 'GPU' 'Temperatur' 'GPU Core' 66 'AMD Radeon RX 7800 XT'), (New-Rd 'GPU' 'Leistung' 'GPU Package' 230 'AMD Radeon RX 7800 XT'), (New-Rd 'GPU' 'Lüfter' 'GPU Fan' 1400 'AMD Radeon RX 7800 XT'))
        $l = MinibenchTest\Get-SensorLead $rd
        $l.GpuTemp | Should -Be 66; $l.GpuW | Should -Be 230; $l.GpuFan | Should -Be 1400
    }
    It 'leere Werte ergeben leere Leitwerte' {
        $l = MinibenchTest\Get-SensorLead @((New-Rd 'CPU' 'Temperatur' 'CPU Package' $null))
        $l.CpuTemp | Should -BeNullOrEmpty; $l.GpuTemp | Should -BeNullOrEmpty
    }
    It 'nvidia-smi: [N/A] wird zu fehlendem Wert, kaputte Zeilen werden übergangen' {
        $r = @(MinibenchTest\ConvertFrom-NvidiaSmi "0, Quadro P400, 35, 139, 405, [N/A], [N/A], 0`r`nFehlerzeile")
        $r.Count | Should -Be 6
        [double]::IsNaN(($r | Where-Object { $_.Art -eq 'Leistung' }).Wert) | Should -BeTrue
        ($r | Where-Object { $_.Art -eq 'Temperatur' }).Wert | Should -Be 35
    }
    It 'Zahlen für die Oberfläche mit Punkt und ohne NaN' {
        MinibenchTest\Format-SensorValue 12.3456 | Should -Be '12.346'
        MinibenchTest\Format-SensorValue ([double]::NaN) | Should -Be ''
        MinibenchTest\Format-SensorValue $null | Should -Be ''
    }
}

Describe 'Abbruchschwelle' {
    It 'Einstellung <S> mit TjMax <Tj> ergibt <E>' -ForEach @(
        @{ S = 'auto'; Tj = 100; E = 100 }, @{ S = 'auto'; Tj = 105; E = 105 }, @{ S = 'auto'; Tj = $null; E = 100 }, @{ S = 'aus'; Tj = 100; E = 0 },
        @{ S = '0'; Tj = $null; E = 0 }, @{ S = '90'; Tj = 100; E = 90 }, @{ S = '95.5'; Tj = $null; E = 95.5 }, @{ S = 'Quatsch'; Tj = $null; E = 0 }, @{ S = '20'; Tj = $null; E = 0 }
    ) { MinibenchTest\Get-AbortLimit $S $Tj | Should -Be $E }
    It 'bricht erst ab, wenn drei Messpunkte in Folge an der Schwelle liegen' {
        $s = @(70, 96, 97, 80, 96, 96) | ForEach-Object { [pscustomobject]@{ CpuTemp = $_; CpuTempQ = 'LHM'; GpuTemp = $null } }
        (MinibenchTest\Test-LoadAbort $s 95 0 3).Abbruch | Should -BeFalse
        $s += [pscustomobject]@{ CpuTemp = 95; CpuTempQ = 'LHM'; GpuTemp = $null }
        $a = MinibenchTest\Test-LoadAbort $s 95 0 3
        $a.Abbruch | Should -BeTrue; $a.Art | Should -Be 'CPU'; $a.Wert | Should -Be 96; $a.Grund | Should -Match '95 °C'
    }
    It 'ein ACPI-Festwert löst nie aus, eine bewegte Thermalzone schon' {
        $fix = @(1..5) | ForEach-Object { [pscustomobject]@{ CpuTemp = 100; CpuTempQ = 'ACPI'; GpuTemp = $null } }
        (MinibenchTest\Test-LoadAbort $fix 95 0 3).Abbruch | Should -BeFalse
        $mov = @(60, 80, 96, 97, 98) | ForEach-Object { [pscustomobject]@{ CpuTemp = $_; CpuTempQ = 'ACPI'; GpuTemp = $null } }
        (MinibenchTest\Test-LoadAbort $mov 95 0 3).Abbruch | Should -BeTrue
    }
    It 'GPU-Schwelle und ausgeschaltete Schwellen' {
        $s = @(88, 91, 92, 93) | ForEach-Object { [pscustomobject]@{ CpuTemp = 99; CpuTempQ = 'LHM'; GpuTemp = $_ } }
        (MinibenchTest\Test-LoadAbort $s 0 0 3).Abbruch | Should -BeFalse
        $a = MinibenchTest\Test-LoadAbort $s 0 90 3
        $a.Abbruch | Should -BeTrue; $a.Art | Should -Be 'GPU'
    }
    It 'automatische Schwelle wartet länger als feste (eigene Haltezeit für die CPU)' {
        $s = @(1..10) | ForEach-Object { [pscustomobject]@{ CpuTemp = 100; CpuTempQ = 'LHM'; GpuTemp = 50 } }
        (MinibenchTest\Test-LoadAbort $s 100 90 3 20).Abbruch | Should -BeFalse
        $s += @(1..10) | ForEach-Object { [pscustomobject]@{ CpuTemp = 100; CpuTempQ = 'LHM'; GpuTemp = 50 } }
        (MinibenchTest\Test-LoadAbort $s 100 90 3 20).Abbruch | Should -BeTrue
        $g = @(1..3) | ForEach-Object { [pscustomobject]@{ CpuTemp = 100; CpuTempQ = 'LHM'; GpuTemp = 95 } }
        (MinibenchTest\Test-LoadAbort $g 100 90 3 20).Art | Should -Be 'GPU'
    }
    It 'fehlende Werte lösen nicht aus' {
        $s = @(1..4) | ForEach-Object { [pscustomobject]@{ CpuTemp = $null; CpuTempQ = ''; GpuTemp = $null } }
        (MinibenchTest\Test-LoadAbort $s 95 90 3).Abbruch | Should -BeFalse
    }
}

Describe 'Drosselnachweis' {
    It 'stabiler Takt: keine Drosselung' {
        $s = New-Series 40 { 4500 + ($args[0] % 3) * 10 } { 78 } { 120 }
        $r = MinibenchTest\Get-ThrottleAnalysis $s 100
        $r.Status | Should -Be 'keine'; $r.Stufe | Should -BeNullOrEmpty; $r.Abfall | Should -BeLessThan 1
    }
    It 'thermisch: Takt fällt, Temperatur an TjMax' {
        $s = New-Series 40 { param($i) if ($i -lt 8) { 4700 } else { 3700 } } { param($i) if ($i -lt 6) { 85 + $i * 2 } else { 99 } } { param($i) if ($i -lt 8) { 190 } else { 150 } }
        $r = MinibenchTest\Get-ThrottleAnalysis $s 100
        $r.Status | Should -Be 'thermisch'; $r.Stufe | Should -Be 'WARNUNG'
        $r.Abfall | Should -BeGreaterThan 15; $r.TempMax | Should -Be 99; $r.Grenze | Should -Be 100
        $r.Befund | Should -Match 'Thermische Drosselung belegt'
        $r.Beginn | Should -Be 36
        @($r.Belege).Count | Should -BeGreaterOrEqual 3
    }
    It 'Leistungsgrenze: Takt fällt mit der Paketleistung, Temperatur weit unter der Grenze' {
        $s = New-Series 40 { param($i) if ($i -lt 9) { 4600 } else { 4000 } } { 76 } { param($i) if ($i -lt 9) { 181 } else { 125 } }
        $r = MinibenchTest\Get-ThrottleAnalysis $s 100
        $r.Status | Should -Be 'Leistungsgrenze'; $r.Stufe | Should -Be 'INFO'; $r.Befund | Should -Match 'PL2'
    }
    It 'ohne TjMax gilt 95 °C als Grenze (AMD)' {
        $s = New-Series 30 { param($i) if ($i -lt 6) { 4800 } else { 4300 } } { 94.6 } { 140 }
        $r = MinibenchTest\Get-ThrottleAnalysis $s $null
        $r.Status | Should -Be 'thermisch'; $r.Grenze | Should -Be 95; $r.GrenzeQuelle | Should -Match 'unbekannt'
    }
    It 'Firmware: Ereignis 37 ohne Temperatur' {
        $s = New-Series 30 { param($i) if ($i -lt 6) { 3000 } else { 2400 } } { $null } { $null } 'LHM'
        $r = MinibenchTest\Get-ThrottleAnalysis $s $null -FirmwareEvents 4
        $r.Status | Should -Be 'Firmware'; $r.Stufe | Should -Be 'WARNUNG'; ($r.Belege -join ' ') | Should -Match 'Ereignisse 37'
    }
    It 'unklar: Abfall ohne Beleg' {
        $s = New-Series 30 { param($i) if ($i -lt 6) { 3000 } else { 2600 } } { 70 } { 60 }
        $r = MinibenchTest\Get-ThrottleAnalysis $s 100
        $r.Status | Should -Be 'unklar'; $r.Stufe | Should -Be 'WARNUNG'
    }
    It 'ACPI-Festwert zählt nicht als Temperaturbeleg' {
        $s = New-Series 30 { param($i) if ($i -lt 6) { 3000 } else { 2500 } } { 100 } { $null } 'ACPI'
        $r = MinibenchTest\Get-ThrottleAnalysis $s $null
        $r.Status | Should -Be 'unklar'; $r.TempMax | Should -BeNullOrEmpty
    }
    It 'Windows-Takt als Festwert: bewertet wird der Sensortakt' {
        $s = New-Series 30 { param($i) if ($i -lt 6) { 4700 } else { 3800 } } { 99 } { $null } 'LHM' { 3600 }
        $r = MinibenchTest\Get-ThrottleAnalysis $s 100
        $r.TaktQuelle | Should -Match 'LibreHardwareMonitor'; $r.Status | Should -Be 'thermisch'
    }
    It 'fehlende Taktwerte verschieben den Beginn nicht nach vorn' {
        $s = New-Series 40 { param($i) if ($i -lt 8) { 4700 } else { 3700 } } { 99 } { 150 }
        $s[3].MHz = $null; $s[3].CpuMHz = $null; $s[4].MHz = 0
        $r = MinibenchTest\Get-ThrottleAnalysis $s 100
        $r.Beginn | Should -Be 36
    }
    It 'lange Verläufe bleiben schnell (9600 Messpunkte, 8 Stunden)' {
        $s = New-Series 9600 { param($i) if ($i -lt 400) { 4700 } else { 4300 } } { 90 } { 150 }
        $sw = [Diagnostics.Stopwatch]::StartNew()
        $r = MinibenchTest\Get-ThrottleAnalysis $s 100
        $sw.Elapsed.TotalSeconds | Should -BeLessThan 30
        $r.Beginn | Should -Be (12 + 3 * 400)
    }
    It 'zu wenige Messpunkte: nicht bewertbar' {
        $r = MinibenchTest\Get-ThrottleAnalysis (New-Series 5 { 4000 }) 100
        $r.Status | Should -Be 'nicht bewertbar'
    }
    It 'Messpunkte ohne CPU-Last und in der Anlaufphase zählen nicht' {
        $s = @(New-Series 30 { 4000 } { 70 } { 100 })
        foreach ($x in $s[0..9]) { $x.Cpu = $false; $x.MHz = 900; $x.CpuMHz = 900 }
        $r = MinibenchTest\Get-ThrottleAnalysis $s 100
        $r.Status | Should -Be 'keine'; $r.TaktStart | Should -Be 4000
    }
}

Describe 'Momentaufnahme: Plausibilität' {
    It 'warnt bei heißer CPU im Leerlauf, nicht bei ACPI-Werten' {
        $l = [pscustomobject]@{ CpuTemp = 84; CpuTempQ = 'LHM'; GpuTemp = 45 }
        @(MinibenchTest\Get-SensorSnapshotFindings @() $l).Stufe | Should -Be 'WARNUNG'
        $l.CpuTempQ = 'ACPI'
        @(MinibenchTest\Get-SensorSnapshotFindings @() $l).Count | Should -Be 0
    }
    It 'stehender CPU-Lüfter bei warmer CPU' {
        $l = [pscustomobject]@{ CpuTemp = 66; CpuTempQ = 'LHM'; GpuTemp = $null }
        $rd = @((New-Rd 'Mainboard' 'Lüfter' 'CPU Fan' 0 'Board'), (New-Rd 'Mainboard' 'Lüfter' 'Chassis Fan #1' 800 'Board'))
        (@(MinibenchTest\Get-SensorSnapshotFindings $rd $l).Text -join ' ') | Should -Match '0 U/min'
        $rd[0].Wert = 900
        @(MinibenchTest\Get-SensorSnapshotFindings $rd $l).Count | Should -Be 0
    }
    It 'nennt Leerlauf nur bei geringer Last, sonst bei Last und Watt' {
        $lIdle = [pscustomobject]@{ CpuTemp = 84; CpuTempQ = 'LHM'; CpuLoad = 5; CpuW = 15; GpuTemp = $null }
        $fIdle = @(MinibenchTest\Get-SensorSnapshotFindings @() $lIdle)
        $fIdle[0].Text | Should -Match 'im Leerlauf 84 °C'

        $lLoad = [pscustomobject]@{ CpuTemp = 95; CpuTempQ = 'LHM'; CpuLoad = 35; CpuW = 28.7; GpuTemp = $null }
        $fLoad = @(MinibenchTest\Get-SensorSnapshotFindings @() $lLoad)
        $fLoad[0].Text | Should -Match '95 °C bei 35 % Last, 29 W'
    }
    It 'Temperaturen unter 5 °C werden als unplausibel verworfen' {
        $rd = New-Rd 'Datenträger' 'Temperatur' 'Temperature' 1 'NVMe Disk'
        $why = MinibenchTest\Get-SensorImplausibility $rd $null
        $why | Should -Match 'unter 5 °C ist als Komponententemperatur unplausibel'
    }
    It 'identische Spannungen über 1,5 V auf mehreren Schienen desselben Geräts im Leerlauf werden verworfen' {
        $l = New-Object System.Collections.Generic.List[object]
        $l.Add((New-Rd 'CPU' 'Spannung' 'Core Voltage' 1.55 'Ryzen 3 5300U'))
        $l.Add((New-Rd 'CPU' 'Spannung' 'SoC Voltage' 1.55 'Ryzen 3 5300U'))
        MinibenchTest\Set-SensorClassification $l $null
        $l[0].Status | Should -Be 'unplausibel'
        $l[1].Status | Should -Be 'unplausibel'
        [double]::IsNaN($l[0].Wert) | Should -BeTrue
        [double]::IsNaN($l[1].Wert) | Should -BeTrue
    }
    It 'Test-OnBattery erkennt Akkubetrieb und Netzbetrieb' {
        Mock -ModuleName MinibenchTest Get-CimInstance { [pscustomobject]@{ PowerOnline = $false } } -ParameterFilter { $ClassName -eq 'BatteryStatus' }
        Mock -ModuleName MinibenchTest Get-CimInstance { }
        MinibenchTest\Test-OnBattery | Should -BeTrue

        Mock -ModuleName MinibenchTest Get-CimInstance { [pscustomobject]@{ PowerOnline = $true } } -ParameterFilter { $ClassName -eq 'BatteryStatus' }
        Mock -ModuleName MinibenchTest Get-CimInstance { }
        MinibenchTest\Test-OnBattery | Should -BeFalse
    }
}

Describe 'Sensorwerkzeuge mit festen Prüfsummen' {
    BeforeEach {
        $d = New-DataDir
        $tools = Join-Path $d 'Tools'
        $lhm = Join-Path $tools 'LibreHardwareMonitor'; New-Item -ItemType Directory -Path $lhm -Force | Out-Null
        $pw = Join-Path $tools 'PawnIO'; New-Item -ItemType Directory -Path $pw -Force | Out-Null
        # Testdateien statt der echten Bibliothek; die Pins zeigen auf ihre Prüfsummen
        $pins = [ordered]@{}
        foreach ($n in 'LibreHardwareMonitorLib.dll', 'HidSharp.dll') { $p = Join-Path $lhm $n; [IO.File]::WriteAllText($p, 'Inhalt ' + $n); $pins[$n] = @{ SHA256 = (MinibenchTest\Get-FileSha256 $p); Lizenz = 'MPL-2.0' } }
        Set-ModuleVar 'LhmPins' $pins
        $setup = Join-Path $pw 'PawnIO_setup.exe'; [IO.File]::WriteAllText($setup, 'Setup')
        $pp = (Get-ModuleVar 'PawnIoPin').Clone(); $pp.SHA256 = (MinibenchTest\Get-FileSha256 $setup); Set-ModuleVar 'PawnIoPin' $pp
    }
    BeforeAll { $script:orig = @{ LhmPins = (Get-ModuleVar 'LhmPins'); PawnIoPin = (Get-ModuleVar 'PawnIoPin'); LhmZip = (Get-ModuleVar 'LhmZip') } }
    AfterAll { foreach ($k in $script:orig.Keys) { Set-ModuleVar $k $script:orig[$k] } }
    It 'nimmt vorgefundene Dateien mit passender Prüfsumme auf und gibt sie frei' {
        $st = MinibenchTest\Get-SensorToolState $tools
        $st.LhmBereit | Should -BeTrue
        $st.LhmDll | Should -Be (Join-Path $lhm 'LibreHardwareMonitorLib.dll')
        $st.PawnIoSetup | Should -Be $setup
        $m = Get-Content (Join-Path $tools 'Tools.json') -Raw -Encoding UTF8 | ConvertFrom-Json
        @($m.Werkzeuge | Where-Object { $_.Name -like 'LibreHardwareMonitor:*' }).Count | Should -Be 2
        ($m.Werkzeuge | Where-Object { $_.Name -eq 'PawnIO-Setup' }).Herkunft | Should -Match 'Prüfsumme'
    }
    It 'weist eine Datei mit fremder Prüfsumme ab und lädt dann nichts' {
        [IO.File]::WriteAllText((Join-Path $lhm 'HidSharp.dll'), 'ausgetauscht')
        $st = MinibenchTest\Get-SensorToolState $tools
        $st.LhmBereit | Should -BeFalse
        $st.Fehlend | Should -Be @('HidSharp.dll')
        (Get-ModuleVar 'ToolIssues') -join ' ' | Should -Match 'nicht die bekannte Prüfsumme'
    }
    It 'sperrt eine nach der Aufnahme veränderte Datei' {
        [void](MinibenchTest\Get-SensorToolState $tools)
        [IO.File]::WriteAllText((Join-Path $lhm 'LibreHardwareMonitorLib.dll'), 'manipuliert')
        (MinibenchTest\Get-SensorToolState $tools).LhmBereit | Should -BeFalse
    }
    It 'repariert einen Manifesteintrag mit leerer Prüfsumme automatisch gegen das offizielle Release' {
        [void](MinibenchTest\Get-SensorToolState $tools)
        $mPath = Join-Path $tools 'Tools.json'
        $mJson = Get-Content $mPath -Raw -Encoding UTF8 | ConvertFrom-Json
        foreach ($w in $mJson.Werkzeuge) { $w.SHA256 = '' }
        [IO.File]::WriteAllText($mPath, ($mJson | ConvertTo-Json -Depth 5), [Text.Encoding]::UTF8)
        $st = MinibenchTest\Get-SensorToolState $tools
        $st.LhmBereit | Should -BeTrue
        $st.PawnIoSetup | Should -Be $setup
        $mRep = Get-Content $mPath -Raw -Encoding UTF8 | ConvertFrom-Json
        $lhmEntry = @($mRep.Werkzeuge | Where-Object { $_.Name -eq 'LibreHardwareMonitor:LibreHardwareMonitorLib.dll' })[0]
        $lhmEntry.SHA256 | Should -Be ((Get-ModuleVar 'LhmPins')['LibreHardwareMonitorLib.dll'].SHA256)
        @(Get-ModuleVar 'ToolIssues').Count | Should -Be 0
    }
    It 'sperrt einen Manifesteintrag, der vom Release abweicht' {
        [void](MinibenchTest\Get-SensorToolState $tools)
        $pins = Get-ModuleVar 'LhmPins'; $pins['HidSharp.dll'].SHA256 = ('0' * 64); Set-ModuleVar 'LhmPins' $pins
        $st = MinibenchTest\Get-SensorToolState $tools
        $st.LhmBereit | Should -BeFalse
        (Get-ModuleVar 'ToolIssues') -join ' ' | Should -Match 'weicht vom freigegebenen Release ab'
    }
    It 'ohne Dateien: nicht bereit, ohne Fehlermeldung' {
        Remove-Item (Join-Path $lhm '*') -Force; Remove-Item $setup -Force
        $st = MinibenchTest\Get-SensorToolState $tools
        $st.LhmBereit | Should -BeFalse; $st.PawnIoSetup | Should -BeNullOrEmpty
        @(Get-ModuleVar 'ToolIssues').Count | Should -Be 0
    }
    It 'holt aus dem Release-Archiv, prüft und nimmt auf' {
        $src = Join-Path $TestDrive ('rel' + [guid]::NewGuid().ToString('N')); New-Item -ItemType Directory $src | Out-Null
        foreach ($n in 'LibreHardwareMonitorLib.dll', 'HidSharp.dll') { Copy-Item (Join-Path $lhm $n) $src; Remove-Item (Join-Path $lhm $n) }
        [IO.File]::WriteAllText((Join-Path $src 'LibreHardwareMonitor.exe'), 'nicht gebraucht')
        $zip = Join-Path $TestDrive ('rel' + [guid]::NewGuid().ToString('N') + '.zip')
        Compress-Archive -Path (Join-Path $src '*') -DestinationPath $zip
        $z = (Get-ModuleVar 'LhmZip').Clone(); $z.SHA256 = (MinibenchTest\Get-FileSha256 $zip); Set-ModuleVar 'LhmZip' $z
        $setupCopy = Join-Path $TestDrive ('s' + [guid]::NewGuid().ToString('N')); Copy-Item $setup $setupCopy; Remove-Item $setup
        $script:TZip = $zip; $script:TSetup = $setupCopy
        Mock -ModuleName MinibenchTest Save-WebFile { if ($Url -like '*LibreHardwareMonitor.zip') { Copy-Item $script:TZip $Path } else { Copy-Item $script:TSetup $Path } }
        $r = MinibenchTest\Install-SensorTools $tools
        $r.Ok | Should -BeTrue
        (MinibenchTest\Get-SensorToolState $tools).LhmBereit | Should -BeTrue
        Test-Path (Join-Path $lhm 'LibreHardwareMonitor.exe') | Should -BeFalse
        Test-Path (Join-Path $lhm 'Lizenzen.txt') | Should -BeTrue
        Test-Path $setup | Should -BeTrue
        @(Get-ChildItem (Join-Path $d 'Laufzeit') -ErrorAction SilentlyContinue).Count | Should -Be 0
    }
    It 'übernimmt nichts, wenn das Archiv nicht die erwartete Prüfsumme hat' {
        Remove-Item (Join-Path $lhm '*') -Force
        Mock -ModuleName MinibenchTest Save-WebFile { [IO.File]::WriteAllText($Path, 'falsches Archiv') }
        $r = MinibenchTest\Install-SensorTools $tools
        $r.Ok | Should -BeFalse
        ($r.Meldungen -join ' ') | Should -Match 'unerwartete Prüfsumme'
        @(Get-ChildItem $lhm).Count | Should -Be 0
    }
}

Describe 'PawnIO nur vorübergehend' {
    BeforeEach {
        $d = New-DataDir
        $script:Reg = $null; $script:Calls = @(); $script:UninstallFails = $false
        Mock -ModuleName MinibenchTest Get-PawnIoRegistry { $script:Reg }
        # sonst ruft die Sitzung auf einem PC mit NVIDIA-Treiber nvidia-smi über Invoke-External auf
        Mock -ModuleName MinibenchTest Find-NvidiaSmi { '' }
        Mock -ModuleName MinibenchTest Get-SensorToolState { [pscustomobject]@{ LhmDll = 'x'; LhmBereit = $true; Fehlend = @(); PawnIoSetup = 'C:\Stick\Tools\PawnIO\PawnIO_setup.exe' } }
        Mock -ModuleName MinibenchTest Invoke-External {
            $script:Calls += ('{0} {1}' -f $File, $Arguments)
            if ($Arguments -like '-install*') { $script:Reg = [pscustomobject]@{ Version = '2.2.0.0'; Ort = 'C:\Program Files\PawnIO'; Deinstallation = '' } }
            if ($Arguments -like '*-uninstall*' -and -not $script:UninstallFails) { $script:Reg = $null }
            [pscustomobject]@{ ExitCode = 0; Output = ''; Error = ''; TimedOut = $false }
        }
    }
    It 'lässt einen vorhandenen Treiber unangetastet' {
        $script:Reg = [pscustomobject]@{ Version = '2.0.1.0'; Ort = 'C:\Program Files\PawnIO'; Deinstallation = '' }
        $r = MinibenchTest\Install-PawnIoTemporary
        $r.Text | Should -Match 'bereits installiert'
        MinibenchTest\Uninstall-PawnIo | Should -BeNullOrEmpty
        @($script:Calls).Count | Should -Be 0
        Get-ModuleVar 'PawnIoInstalledRun' | Should -BeFalse
    }
    It 'installiert mit Markierung und Hinweis im Änderungsprotokoll und entfernt wieder' {
        $r = MinibenchTest\Install-PawnIoTemporary
        $r.Ok | Should -BeTrue
        ($script:Calls)[0] | Should -Match 'PawnIO_setup\.exe -install -silent'
        Test-Path (MinibenchTest\Get-PawnIoMarker) | Should -BeTrue
        Get-ModuleVar 'PawnIoInstalledRun' | Should -BeTrue
        $c = @(Get-ModuleVar 'TestChanges'); $c[0].Risiko | Should -Be 'Eingriff'; $c[0].NurHinweis | Should -BeTrue
        $u = MinibenchTest\Uninstall-PawnIo
        $u.Ok | Should -BeTrue
        ($script:Calls)[1] | Should -Match '-uninstall -silent'
        # PawnIO-Setup kennt keine InnoSetup- oder NSIS-Schalter: "/VERYSILENT" führte bis v4.01 zu Fehlerfenster und Rückgabecode 87
        ($script:Calls)[1] | Should -Not -Match '/VERYSILENT|/S\b|/NORESTART|/SUPPRESSMSGBOXES'
        Test-Path (MinibenchTest\Get-PawnIoMarker) | Should -BeFalse
        @(Get-ModuleVar 'TestChanges').Count | Should -Be 2
    }
    It 'entfernt nach einem Absturz beim nächsten Start' {
        [void](MinibenchTest\Install-PawnIoTemporary)
        Set-ModuleVar 'PawnIoByUs' $false   # neuer Prozess: nur die Markierung weiß noch davon
        MinibenchTest\Remove-PawnIoLeftover
        $script:Reg | Should -BeNullOrEmpty
        (Get-ModuleVar 'SensorNotes') -join ' ' | Should -Match 'abgebrochen'
        Test-Path (MinibenchTest\Get-PawnIoMarker) | Should -BeFalse
    }
    # ab v4.12: bis v4.11 deinstallierte der Start den Rest und die Diagnose installierte ihn gleich wieder
    It 'ein Rest wird übernommen, wenn der Lauf den Treiber braucht, und erst am Ende entfernt' {
        [void](MinibenchTest\Install-PawnIoTemporary)
        Set-ModuleVar 'PawnIoByUs' $false
        $script:Calls = @()
        MinibenchTest\Remove-PawnIoLeftover -Uebernehmen
        @($script:Calls).Count | Should -Be 0
        $script:Reg | Should -Not -BeNullOrEmpty
        Get-ModuleVar 'PawnIoByUs' | Should -BeTrue
        Test-Path (MinibenchTest\Get-PawnIoMarker) | Should -BeTrue
        (MinibenchTest\Uninstall-PawnIo).Ok | Should -BeTrue
        $script:Reg | Should -BeNullOrEmpty
        @($script:Calls).Count | Should -Be 1
    }
    It 'Installation und Entfernung laufen ohne Anzeige und lassen sich nicht überspringen' {
        $script:Opts = @()
        Mock -ModuleName MinibenchTest Invoke-External {
            $script:Opts += [pscustomobject]@{ Progress = $Progress; Ohne = [bool]$OhneUeberspringen }
            if ($Arguments -like '-install*') { $script:Reg = [pscustomobject]@{ Version = '2.2.0.0'; Ort = 'C:\Program Files\PawnIO'; Deinstallation = '' } } else { $script:Reg = $null }
            [pscustomobject]@{ ExitCode = 0; Output = ''; Error = ''; TimedOut = $false }
        }
        [void](MinibenchTest\Install-PawnIoTemporary)
        [void](MinibenchTest\Uninstall-PawnIo)
        $script:Opts.Count | Should -Be 2
        foreach ($o in $script:Opts) { $o.Progress | Should -BeNullOrEmpty; $o.Ohne | Should -BeTrue }
    }
    It 'ohne Markierung entfernt der Start nichts' {
        $script:Reg = [pscustomobject]@{ Version = '2.2.0.0'; Ort = 'C:\x'; Deinstallation = '' }
        MinibenchTest\Remove-PawnIoLeftover
        @($script:Calls).Count | Should -Be 0
    }
    It 'meldet eine gescheiterte Entfernung und behält die Markierung' {
        [void](MinibenchTest\Install-PawnIoTemporary)
        $script:UninstallFails = $true
        $u = MinibenchTest\Uninstall-PawnIo
        $u.Ok | Should -BeFalse; $u.Text | Should -Match 'noch installiert'
        Test-Path (MinibenchTest\Get-PawnIoMarker) | Should -BeTrue
    }
    It 'installiert nicht ohne geprüftes Setup' {
        Mock -ModuleName MinibenchTest Get-SensorToolState { [pscustomobject]@{ LhmDll = ''; LhmBereit = $false; Fehlend = @('x'); PawnIoSetup = '' } }
        $r = MinibenchTest\Install-PawnIoTemporary
        $r.Ok | Should -BeFalse
        @($script:Calls).Count | Should -Be 0
        Test-Path (MinibenchTest\Get-PawnIoMarker) | Should -BeFalse
    }
    It 'ohne schreibbare Markierung wird nicht installiert' {
        $m = MinibenchTest\Get-PawnIoMarker
        New-Item -ItemType Directory -Path $m -Force | Out-Null   # ein Ordner an der Stelle der Datei verhindert das Schreiben
        $r = MinibenchTest\Install-PawnIoTemporary
        $r.Ok | Should -BeFalse; $r.Text | Should -Match 'Markierung'
        @($script:Calls).Count | Should -Be 0
    }
    It 'eine gescheiterte Installation hinterlässt keine Markierung' {
        Mock -ModuleName MinibenchTest Invoke-External { [pscustomobject]@{ ExitCode = 5; Output = ''; Error = ''; TimedOut = $false } }
        $r = MinibenchTest\Install-PawnIoTemporary
        $r.Ok | Should -BeFalse; $r.Text | Should -Match 'Rückgabecode 5'
        Test-Path (MinibenchTest\Get-PawnIoMarker) | Should -BeFalse
    }
    It 'Sitzung ohne -SensorTreiber installiert nie' {
        Mock -ModuleName MinibenchTest Get-SensorToolState { [pscustomobject]@{ LhmDll = ''; LhmBereit = $false; Fehlend = @('LibreHardwareMonitorLib.dll'); PawnIoSetup = 'C:\s.exe' } }
        $s = MinibenchTest\Open-SensorSession
        $s.Lhm | Should -BeFalse
        @($script:Calls).Count | Should -Be 0
        MinibenchTest\Close-SensorSession
        @($script:Calls).Count | Should -Be 0
    }
    # ab v4.11: Administratorrechte genügen nicht mehr (bis v4.10 "$Treiber -or $isAdmin", Arbeitsprozesse laufen als Administrator)
    It 'Sitzung mit Administratorrechten, aber ohne -SensorTreiber installiert PawnIO nicht; mit -SensorTreiber schon' {
        Mock -ModuleName MinibenchTest Install-PawnIoTemporary { [pscustomobject]@{ Ok = $true; Text = 'PawnIO vorübergehend installiert' } }
        Mock -ModuleName MinibenchTest Remove-PawnIoLeftover { }
        Mock -ModuleName MinibenchTest Test-IsArm64 { $false }
        $altTypen = Get-ModuleVar 'SensorTypesLoaded'
        Set-ModuleVar 'isAdmin' $true
        Set-ModuleVar 'SensorTypesLoaded' $true
        try {
            foreach ($mitTreiber in $false, $true) {
                Set-ModuleVar 'Sens' $null
                # das Öffnen der (hier nicht übersetzten) Bibliothek darf scheitern, entschieden ist vorher
                try { [void](MinibenchTest\Open-SensorSession -Treiber:$mitTreiber) } catch { }
                $s = Get-ModuleVar 'Sens'
                if ($mitTreiber) { $s.Treiber | Should -Match 'vorübergehend installiert' }
                else { $s.Treiber | Should -Match '^ohne PawnIO' }
            }
        } finally {
            Set-ModuleVar 'SensorTypesLoaded' $altTypen
            Set-ModuleVar 'isAdmin' $false
            Set-ModuleVar 'Sens' $null
        }
        Should -Invoke -ModuleName MinibenchTest Install-PawnIoTemporary -Times 1 -Exactly
        @($script:Calls).Count | Should -Be 0
    }
}

Describe 'Unplausible Sensorwerte zählen' {
    BeforeEach { $script:seen = @{} }
    It 'zählt je Sensor und behält den höchsten Rohwert' {
        $r1 = MinibenchTest\New-SensorReading 'k1' 'LHM' 'GPU' 'Intel(R) Iris(R) Xe Graphics' 'Leistung' 'GPU Package' 'W' 590
        $r1.Status = 'unplausibel'; $r1.Roh = 590; $r1.Wert = [double]::NaN
        $r2 = MinibenchTest\New-SensorReading 'k1' 'LHM' 'GPU' 'Intel(R) Iris(R) Xe Graphics' 'Leistung' 'GPU Package' 'W' 610
        $r2.Status = 'unplausibel'; $r2.Roh = 610; $r2.Wert = [double]::NaN
        $ok = MinibenchTest\New-SensorReading 'k2' 'LHM' 'CPU' 'CPU' 'Temperatur' 'CPU Package' '°C' 55
        MinibenchTest\Register-BadReadings @($r1, $ok) $script:seen
        MinibenchTest\Register-BadReadings @($r2) $script:seen
        $script:seen.Count | Should -Be 1
        $e = @($script:seen.Values)[0]
        $e.Anzahl | Should -Be 2; $e.Max | Should -Be 610; $e.Geraet | Should -Be 'Intel(R) Iris(R) Xe Graphics'
    }
    It 'übersteht Einträge ohne Gerät, ohne Namen und ohne Rohwert' {
        $r = [pscustomobject]@{ Geraet = $null; Name = $null; Art = 'Leistung'; Hinweis = ''; Status = 'unplausibel'; Roh = $null }
        { MinibenchTest\Register-BadReadings @($r, $r, $null) $script:seen } | Should -Not -Throw
        @($script:seen.Values)[0].Anzahl | Should -Be 2
    }
    It 'eine unplausible GPU-Leistung der Prozessorgrafik wird erkannt und je Sensor gezählt' {
        $l = New-Object System.Collections.Generic.List[object]
        $l.Add((New-Rd 'GPU' 'Leistung' 'GPU Package' 48.5 'NVIDIA RTX 3000 Ada Generation Laptop GPU'))
        $l.Add((New-Rd 'GPU' 'Leistung' 'GPU Power' 590 'Intel(R) Iris(R) Xe Graphics'))
        MinibenchTest\Set-SensorClassification $l $null
        MinibenchTest\Register-BadReadings @(, [object[]]$l.ToArray()) $script:seen
        $script:seen.Count | Should -Be 1
        $e = @($script:seen.Values)[0]
        $e.Geraet | Should -Be 'Intel(R) Iris(R) Xe Graphics'; $e.Name | Should -Be 'GPU Power'; $e.Max | Should -Be 590
    }
}

Describe 'Messwerte für Lasttest und Bericht' {
    BeforeAll {
        $script:SensKultur = [Threading.Thread]::CurrentThread.CurrentCulture
        [Threading.Thread]::CurrentThread.CurrentCulture = 'de-DE'
        # so wie Get-SensorReadings zurückgibt: ein Array, mit Komma vor dem Auspacken geschützt
        function Get-Fake {
            $l = New-Object System.Collections.Generic.List[object]
            $l.Add((New-Rd 'CPU' 'Temperatur' 'CPU Package' 71 '13th Gen Intel Core i9-13900H'))
            $l.Add((New-Rd 'GPU' 'Temperatur' 'GPU Core' 66 'NVIDIA RTX 3000 Ada Generation Laptop GPU'))
            $l.Add((New-Rd 'GPU' 'Takt' 'GPU Core' 1755 'NVIDIA RTX 3000 Ada Generation Laptop GPU'))
            $l.Add((New-Rd 'GPU' 'Leistung' 'GPU Package' 48.5 'NVIDIA RTX 3000 Ada Generation Laptop GPU'))
            $l.Add((New-Rd 'GPU' 'Takt' 'GPU Core' 1300 'Intel(R) Iris(R) Xe Graphics'))
            MinibenchTest\Set-SensorClassification $l $null
            return , [object[]]$l.ToArray()
        }
    }
    AfterAll { [Threading.Thread]::CurrentThread.CurrentCulture = $script:SensKultur }
    It 'doppelt verpackte Liste ergibt dieselben Leitwerte wie die flache (Praxistest: alle Leitwerte leer)' {
        $flat = Get-Fake
        $nested = @(Get-Fake)
        $nested.Count | Should -Be 1
        $a = MinibenchTest\Get-SensorLead $flat
        $b = MinibenchTest\Get-SensorLead $nested
        $b.GpuTemp | Should -Be 66; $b.GpuMHz | Should -Be 1755; $b.GpuW | Should -Be 48.5
        $b.CpuTemp | Should -Be 71
        $b.IGpuMHz | Should -Be 1300
        $b.GpuTemp | Should -Be $a.GpuTemp
    }
    It 'flache Liste bleibt flach, null wird übergangen' {
        @(MinibenchTest\ConvertTo-FlatReadings @($null, (New-Rd 'CPU' 'Takt' 'Core #1' 4000))).Count | Should -Be 1
        @(MinibenchTest\ConvertTo-FlatReadings $null).Count | Should -Be 0
    }
    It 'Takt der Windows-Leistungszähler heißt CPU gesamt, der Leitwert findet ihn' {
        $rd = @(MinibenchTest\ConvertFrom-CpuSampleReadings ([pscustomobject]@{ MHz = 2450; Last = 30; MaxFreq = 100 }))
        @($rd | Where-Object { $_.Art -eq 'Takt' })[0].Name | Should -Be 'CPU gesamt'
        (MinibenchTest\Get-SensorLead $rd).CpuMHz | Should -Be 2450
    }
    It 'GPU-Zeile für den Bericht mit Takt, Temperatur und Leistung' {
        $m = [pscustomobject]@{ Average = 1712.4; Maximum = 1800 }
        MinibenchTest\Get-GpuLoadLine 'NVIDIA RTX 3000' $m 74 ([double]51.2) | Should -Be 'NVIDIA RTX 3000: Takt Ø 1.712 / max 1.800 MHz, Temperatur max 74 °C, Leistung max 51,2 W'
        MinibenchTest\Get-GpuLoadLine 'X' $null $null $null | Should -BeNullOrEmpty
    }
    It 'Zuverlässigkeitszähler mit Zeitlimit: ein hängender Aufruf hält den Lauf nicht an' {
        $mod = Get-Module MinibenchTest
        $orig = & $mod { ${function:Get-StorageTempRaw}.ToString() }
        try {
            & $mod {
                function script:Get-StorageTempRaw { Start-Sleep -Seconds 20; @() }
                $script:Sens = [pscustomobject]@{ StorageTimeout = $false; Hinweise = New-Object System.Collections.Generic.List[string] }
            }
            $sw = [Diagnostics.Stopwatch]::StartNew()
            @(MinibenchTest\Get-StorageTempReadings 1).Count | Should -Be 0
            $sw.Elapsed.TotalSeconds | Should -BeLessThan 8
            (Get-ModuleVar 'Sens').StorageTimeout | Should -BeTrue
            ((Get-ModuleVar 'Sens').Hinweise -join ' ') | Should -Match 'antworten nicht innerhalb von 1 Sekunden'
            $sw.Restart()
            @(MinibenchTest\Get-StorageTempReadings 1).Count | Should -Be 0
            $sw.Elapsed.TotalSeconds | Should -BeLessThan 1
        } finally {
            & $mod { param($t) . ([scriptblock]::Create('function script:Get-StorageTempRaw {' + $t + '}')); $script:Sens = $null } $orig
        }
    }
    It 'Zuverlässigkeitszähler im Hintergrund: Benchmark und Lasttest warten nicht, die Momentaufnahme wartet (Praxistest vom 04.12.2026)' {
        $mod = Get-Module MinibenchTest
        $orig = & $mod { ${function:Get-StorageTempRaw}.ToString() }
        $s = [pscustomobject]@{ StorageTimeout = $false; StorageCache = @(); StorageZeit = [datetime]::MinValue; Hinweise = (New-Object System.Collections.Generic.List[string]) }
        try {
            & $mod { function script:Get-StorageTempRaw { Start-Sleep -Milliseconds 1500; [pscustomobject]@{ Id = '0'; Name = 'Samsung SSD 870'; Temp = 36 } } }
            $sw = [Diagnostics.Stopwatch]::StartNew()
            MinibenchTest\Update-StorageTempCache $s
            $sw.ElapsedMilliseconds | Should -BeLessThan 700
            @($s.StorageCache).Count | Should -Be 0
            (Get-ModuleVar 'StorageQuery') | Should -Not -BeNullOrEmpty
            Start-Sleep -Milliseconds 2200
            MinibenchTest\Update-StorageTempCache $s
            @($s.StorageCache).Count | Should -Be 1
            @($s.StorageCache)[0].Wert | Should -Be 36
            @($s.StorageCache)[0].Geraet | Should -Be 'Samsung SSD 870'
            (Get-ModuleVar 'StorageQuery') | Should -BeNullOrEmpty
            # innerhalb von 30 s keine neue Abfrage
            MinibenchTest\Update-StorageTempCache $s
            (Get-ModuleVar 'StorageQuery') | Should -BeNullOrEmpty
            # Momentaufnahme: wartet auf das Ergebnis
            $s.StorageCache = @()
            $sw.Restart()
            MinibenchTest\Update-StorageTempCache $s -Warten -TimeoutSec 10
            $sw.ElapsedMilliseconds | Should -BeGreaterThan 1000
            @($s.StorageCache).Count | Should -Be 1
            # antwortet die Abfrage nicht, bleibt sie für den Lauf aus
            & $mod { function script:Get-StorageTempRaw { Start-Sleep -Seconds 20; @() } }
            $sw.Restart()
            MinibenchTest\Update-StorageTempCache $s -Warten -TimeoutSec 1
            $sw.Elapsed.TotalSeconds | Should -BeLessThan 5
            $s.StorageTimeout | Should -BeTrue
            ($s.Hinweise -join ' ') | Should -Match 'antworten nicht innerhalb von 1 Sekunden'
            (Get-ModuleVar 'StorageQuery') | Should -BeNullOrEmpty
        } finally {
            & $mod { param($t) . ([scriptblock]::Create('function script:Get-StorageTempRaw {' + $t + '}')); $script:StorageQuery = $null } $orig
        }
    }
    # ab v4.18 (Befund 26): Die Diagnose fragte die Zähler ohne Frist und ohne den Vermerk in Geraete.json ab (39 s)
    It 'Zuverlässigkeitszähler der Diagnose: Vermerk beachtet, ohne Antwort nach der Frist abgeschaltet und vermerkt' {
        $mod = Get-Module MinibenchTest
        $orig = & $mod { ${function:Get-StorageReliabilityRaw}.ToString() }
        Mock -ModuleName MinibenchTest Add-SensorAus { }
        try {
            # Vermerk vorhanden: keine Abfrage
            Set-ModuleVar 'SensorAusCache' @{ Zuverlaessigkeit = [datetime]'2026-12-07' }
            $r = MinibenchTest\Get-StorageReliabilityData -TimeoutSec 1
            $r.Status | Should -Be 'aus'
            $r.Seit | Should -Be ([datetime]'2026-12-07')
            # Antwort innerhalb der Frist: Werte je Datenträger
            Set-ModuleVar 'SensorAusCache' @{}
            & $mod { function script:Get-StorageReliabilityRaw { [pscustomobject]@{ Id = '0'; Wear = 100; Temperature = 0; TemperatureMax = 0 } } }
            $r = MinibenchTest\Get-StorageReliabilityData -TimeoutSec 5
            $r.Status | Should -Be 'ok'
            @($r.Daten).Count | Should -Be 1
            @($r.Daten)[0].Wear | Should -Be 100
            # keine Antwort: nach der Frist abgeschaltet, für das Gerät vermerkt, die Sensoren fragen in diesem Lauf nicht mehr
            & $mod { function script:Get-StorageReliabilityRaw { Start-Sleep -Seconds 20; @() } }
            Set-ModuleVar 'Sens' ([pscustomobject]@{ StorageTimeout = $false; Hinweise = (New-Object System.Collections.Generic.List[string]) })
            $sw = [Diagnostics.Stopwatch]::StartNew()
            $r = MinibenchTest\Get-StorageReliabilityData -TimeoutSec 1
            $sw.Elapsed.TotalSeconds | Should -BeLessThan 5
            $r.Status | Should -Be 'frist'
            (Get-ModuleVar 'Sens').StorageTimeout | Should -BeTrue
            Should -Invoke -ModuleName MinibenchTest Add-SensorAus -Times 1 -Exactly -ParameterFilter { $Gruppe -eq 'Zuverlaessigkeit' }
            (MinibenchTest\Get-StorageReliabilityData -TimeoutSec 1).Status | Should -Be 'aus'
        } finally {
            & $mod { param($t) . ([scriptblock]::Create('function script:Get-StorageReliabilityRaw {' + $t + '}')) } $orig
            Set-ModuleVar 'SensorAusCache' $null; Set-ModuleVar 'Sens' $null
        }
    }
}

Describe 'Sensoren ohne LibreHardwareMonitor' {
    BeforeAll {
        function New-Sitzung([bool]$Lhm) {
            [pscustomobject]@{ Lhm = $Lhm; LhmFehler = ''; LhmVerzoegert = $false; NvSmi = ''; Hinweise = (New-Object System.Collections.Generic.List[string]); StorageCache = @(); StorageZeit = [datetime]::MinValue; GpuLimits = @{} }
        }
    }
    AfterEach { Set-ModuleVar 'Sens' $null }
    It 'Sensoren.cs mit DiagGpuKmt (Grafiktreiber, Energiezähler) lässt sich mit C# 5 übersetzen' {
        if (-not $script:SensorenCs.Compiler) { Set-ItResult -Skipped -Because $script:SensorenCs.Meldung; return }
        $script:SensorenCs.Ok | Should -BeTrue -Because $script:SensorenCs.Meldung
        ('DiagGpuKmt' -as [type]) | Should -Not -BeNullOrEmpty
    }
    It 'Windows-Grafiktreiber liefert Temperatur, Takt, Lüfter und Auslastung je Karte' {
        $a = @([pscustomobject]@{ Name = 'AMD Radeon RX 6800'; TempC = 55.5; CoreMhz = 2105; MemMhz = 1000; FanRpm = [double]::NaN; Load = 97.3 })
        $r = @(MinibenchTest\ConvertFrom-KmtAdapters $a @())
        @($r | Where-Object { $_.Art -eq 'Temperatur' }).Wert | Should -Be 55.5
        @($r | Where-Object { $_.Name -eq 'GPU Core' -and $_.Art -eq 'Takt' }).Wert | Should -Be 2105
        @($r | Where-Object { $_.Name -eq 'GPU Memory' }).Wert | Should -Be 1000
        @($r | Where-Object { $_.Art -eq 'Lüfter' }).Count | Should -Be 0
        @($r | ForEach-Object { $_.Quelle } | Select-Object -Unique) | Should -Be @('Windows')
        $lead = MinibenchTest\Get-SensorLead $r
        $lead.GpuTemp | Should -Be 55.5
        $lead.GpuLoad | Should -Be 97
    }
    It 'überschreibt keine Werte anderer Quellen, verwirft unplausible und virtuelle Adapter' {
        $ex = @(MinibenchTest\New-SensorReading 'nvsmi/0/temp' 'nvidia-smi' 'GPU' 'NVIDIA GeForce RTX 3060' 'Temperatur' 'GPU Core' '°C' 61 'GpuNvidia')
        $a = @([pscustomobject]@{ Name = 'NVIDIA GeForce RTX 3060'; TempC = 60; CoreMhz = 99999; MemMhz = [double]::NaN; FanRpm = 1500; Load = 40 },
               [pscustomobject]@{ Name = 'Microsoft Remote Display Adapter'; TempC = 40; CoreMhz = 1000; MemMhz = 1000; FanRpm = 1000; Load = 1 })
        $r = @(MinibenchTest\ConvertFrom-KmtAdapters $a $ex)
        @($r | Where-Object { $_.Art -eq 'Temperatur' }).Count | Should -Be 0
        @($r | Where-Object { $_.Art -eq 'Takt' }).Count | Should -Be 0
        @($r | Where-Object { $_.Geraet -match 'Remote' }).Count | Should -Be 0
        @($r | Where-Object { $_.Art -eq 'Lüfter' }).Wert | Should -Be 1500
    }
    It 'nennt den Grund, warum Werte fehlen, statt PawnIO zu vermuten' {
        Mock -ModuleName MinibenchTest Test-IsArm64 { $false }
        Set-ModuleVar 'Sens' ([pscustomobject]@{ Lhm = $false; LhmLief = $false; LhmGrund = 'fehlt'; LhmFehler = ''; TreiberOk = $false; Treiber = 'nicht verwendet' })
        MinibenchTest\Get-SensorGapText | Should -Match 'LibreHardwareMonitor fehlt im Tools-Ordner'
        MinibenchTest\Get-SensorGapText | Should -Not -Match 'PawnIO'
        Set-ModuleVar 'Sens' ([pscustomobject]@{ Lhm = $true; LhmLief = $true; LhmGrund = ''; LhmFehler = ''; TreiberOk = $false; Treiber = 'ohne PawnIO' })
        MinibenchTest\Get-SensorGapText | Should -Match 'ohne PawnIO-Treiber'
    }
    It 'Ersatzquellen (Grafiktreiber, Energiezähler) werden nur ohne LibreHardwareMonitor abgefragt' {
        Mock -ModuleName MinibenchTest Get-AcpiReadings { @() }
        Mock -ModuleName MinibenchTest Get-BatteryReadings { @() }
        Mock -ModuleName MinibenchTest Get-StorageTempReadings { @() }
        Mock -ModuleName MinibenchTest Update-StorageTempCache { }
        Mock -ModuleName MinibenchTest Get-WindowsGpuAdapters { @([pscustomobject]@{ Name = 'AMD Radeon RX 6800'; TempC = 55; CoreMhz = 2100; MemMhz = 1000; FanRpm = [double]::NaN; Load = 90 }) }
        Mock -ModuleName MinibenchTest Get-WindowsCpuPowerReading { MinibenchTest\New-SensorReading 'win/cpu/power' 'Windows' 'CPU' 'CPU' 'Leistung' 'CPU Package' 'W' 42 'CpuWindows' }
        $cpu = [pscustomobject]@{ MHz = 3600; Last = 5; MaxFreq = 100 }
        Set-ModuleVar 'Sens' (New-Sitzung $false)
        $r = MinibenchTest\Get-SensorReadings -CpuSample $cpu
        Should -Invoke -ModuleName MinibenchTest Get-WindowsGpuAdapters -Times 1 -Exactly
        Should -Invoke -ModuleName MinibenchTest Get-WindowsCpuPowerReading -Times 1 -Exactly
        @($r | Where-Object { $_.Gruppe -eq 'GPU' -and $_.Art -eq 'Temperatur' -and $_.Quelle -eq 'Windows' })[0].Wert | Should -Be 55
        @($r | Where-Object { $_.Gruppe -eq 'CPU' -and $_.Art -eq 'Leistung' })[0].Wert | Should -Be 42
        # mit LibreHardwareMonitor (hier ohne geöffnete Bibliothek): keine Ersatzquellen
        Set-ModuleVar 'Sens' (New-Sitzung $true)
        $r = MinibenchTest\Get-SensorReadings -CpuSample $cpu
        Should -Invoke -ModuleName MinibenchTest Get-WindowsGpuAdapters -Times 1 -Exactly
        Should -Invoke -ModuleName MinibenchTest Get-WindowsCpuPowerReading -Times 1 -Exactly
        @($r | Where-Object { $_.Gruppe -eq 'GPU' }).Count | Should -Be 0
    }
}

Describe 'ARM64-Erkennung' {
    BeforeEach {
        $script:ArchAlt = @($env:PROCESSOR_ARCHITECTURE, $env:PROCESSOR_ARCHITEW6432)
        $env:PROCESSOR_ARCHITECTURE = 'AMD64'; $env:PROCESSOR_ARCHITEW6432 = $null
        $script:Cpu = [pscustomobject]@{ Name = 'Intel(R) Core(TM) i7-12700'; Architecture = 9 }
        $script:Os = [pscustomobject]@{ OSArchitecture = '64-Bit' }
        Mock -ModuleName MinibenchTest Get-CimCached { }
        Mock -ModuleName MinibenchTest Get-CimCached { $script:Cpu } -ParameterFilter { $Class -eq 'Win32_Processor' }
        Mock -ModuleName MinibenchTest Get-CimCached { $script:Os } -ParameterFilter { $Class -eq 'Win32_OperatingSystem' }
        Set-ModuleVar 'SensorGapReported' $false
        & (Get-Module MinibenchTest) { $script:TestFindings.Clear() }
    }
    AfterEach {
        $env:PROCESSOR_ARCHITECTURE = $script:ArchAlt[0]; $env:PROCESSOR_ARCHITEW6432 = $script:ArchAlt[1]
        Set-ModuleVar 'Sens' $null
        Set-ModuleVar 'SensorGapReported' $false
    }
    It 'x64-Prozessor und x64-Windows: kein ARM64' { MinibenchTest\Test-IsArm64 | Should -BeFalse }
    It 'Umgebungsvariable <V> = ARM64' -ForEach @(@{ V = 'PROCESSOR_ARCHITECTURE' }, @{ V = 'PROCESSOR_ARCHITEW6432' }) {
        Set-Item -Path ('env:' + $V) -Value 'ARM64'
        MinibenchTest\Test-IsArm64 | Should -BeTrue
    }
    It 'Prozessor <Fall>' -ForEach @(
        @{ Fall = 'mit Architektur 12 (ARM64)'; Name = 'Prozessor'; Arch = 12 }
        @{ Fall = 'mit Architektur 5 (ARM)'; Name = 'Prozessor'; Arch = 5 }
        @{ Fall = 'Snapdragon im Namen'; Name = 'Snapdragon(R) X Elite - X1E78100 - Qualcomm(R) Oryon(TM) CPU'; Arch = 9 }
    ) {
        $script:Cpu = [pscustomobject]@{ Name = $Name; Architecture = $Arch }
        MinibenchTest\Test-IsArm64 | Should -BeTrue
    }
    It 'Windows für ARM' {
        $script:Os = [pscustomobject]@{ OSArchitecture = 'ARM 64-Bit-Prozessor' }
        MinibenchTest\Test-IsArm64 | Should -BeTrue
    }
    It 'ohne Systemdaten: kein ARM64 statt Fehler' {
        # mit Filter, damit diese Attrappe vor denen aus BeforeEach greift (Pester wertet Attrappen mit Filter zuerst aus)
        Mock -ModuleName MinibenchTest Get-CimCached { throw 'WMI nicht erreichbar' } -ParameterFilter { $true }
        MinibenchTest\Test-IsArm64 | Should -BeFalse
    }
    It 'auf ARM64: Sitzung nennt ARM64 als Grund, Hinweis, Lücke und Befund statt LibreHardwareMonitor zu laden' {
        Mock -ModuleName MinibenchTest Test-IsArm64 { $true }
        Mock -ModuleName MinibenchTest Find-NvidiaSmi { '' }
        Mock -ModuleName MinibenchTest Remove-PawnIoLeftover { }
        Mock -ModuleName MinibenchTest Get-SensorToolState { [pscustomobject]@{ LhmDll = 'x'; LhmBereit = $true; Fehlend = @(); PawnIoSetup = '' } }
        Set-ModuleVar 'Sens' $null
        $s = MinibenchTest\Open-SensorSession
        $s.LhmGrund | Should -Be 'ARM64'
        $s.Lhm | Should -BeFalse
        ($s.Hinweise -join ' ') | Should -Match 'ARM64-Architektur erkannt'
        MinibenchTest\Get-SensorGapText | Should -Match '^ARM64-Architektur erkannt'
        MinibenchTest\Add-SensorGapFinding 'Lasttest'
        MinibenchTest\Add-SensorGapFinding 'Benchmark'
        @(Get-ModuleVar 'TestFindings').Count | Should -Be 1
        @(Get-ModuleVar 'TestFindings')[0].Stufe | Should -Be 'INFO'
        @(MinibenchTest\Get-SensorSnapshotFindings @() ([pscustomobject]@{ CpuTemp = $null; CpuTempQ = ''; GpuTemp = $null }))[0].Text | Should -Match 'ARM64-Architektur erkannt'
    }
    It 'die Diagnose prüft auf ARM64' {
        Get-SrcText 'Module/Diagnose/Ablauf.ps1' | Should -Match 'if \(Test-IsArm64\)'
    }
}

Describe 'CIM-Abfragen zwischenspeichern' {
    BeforeEach {
        Set-ModuleVar 'CimCache' @{}
        Mock -ModuleName MinibenchTest Get-CimInstance { [pscustomobject]@{ Caption = 'Testsystem' } }
    }
    AfterEach { Set-ModuleVar 'CimCache' @{} }
    It 'fragt jede Klasse einmal je Lauf ab und liefert danach dasselbe Ergebnis' {
        $a = MinibenchTest\Get-CimCached 'Win32_OperatingSystem'
        $b = MinibenchTest\Get-CimCached 'Win32_OperatingSystem'
        $a.Caption | Should -Be 'Testsystem'
        [object]::ReferenceEquals($a, $b) | Should -BeTrue
        Should -Invoke -ModuleName MinibenchTest Get-CimInstance -Times 1 -Exactly
    }
    It 'Klassen und Namensräume werden getrennt zwischengespeichert' {
        [void](MinibenchTest\Get-CimCached 'Win32_Processor')
        [void](MinibenchTest\Get-CimCached 'BatteryStatus' 'root\wmi')
        [void](MinibenchTest\Get-CimCached 'BatteryStatus' 'root\wmi')
        [void](MinibenchTest\Get-CimCached 'Win32_Processor')
        Should -Invoke -ModuleName MinibenchTest Get-CimInstance -Times 2 -Exactly
        @((Get-ModuleVar 'CimCache').Keys | Sort-Object) | Should -Be @('root\wmi:BatteryStatus', 'Win32_Processor')
    }
}

Describe 'Kurven im Bericht' {
    BeforeAll {
        Import-MinibenchTestModule -Parts 'Kern\Werkzeuge.ps1', 'Kern\Sensoren.ps1' -Functions 'Get-SafeName', 'ConvertTo-HtmlText', 'New-MultiLineSvg', 'Get-ChartScale', 'Get-ChartMarkLayout', 'New-LoadChartsHtml'
    }
    It 'zeichnet mehrere Serien mit Legende, Schwelle und Markierung' {
        $a = @(0..20 | ForEach-Object { [pscustomobject]@{ T = $_ * 3; V = 60 + $_ } }); $b = @(0..20 | ForEach-Object { [pscustomobject]@{ T = $_ * 3; V = 50 } })
        $svg = MinibenchTest\New-MultiLineSvg @(@{ Name = 'CPU'; Cls = 's1'; Points = $a }, @{ Name = 'GPU'; Cls = 's2'; Points = $b }, @{ Name = 'leer'; Cls = 's3'; Points = @() }) '°C' @(@{ V = 95; Label = 'Abbruchschwelle'; Cls = 'lim' }) @(@{ T = 30; Label = 'Abbruch' })
        ([regex]::Matches($svg, '<polyline')).Count | Should -Be 2
        $svg | Should -Match 'class="lim"'
        $svg | Should -Match 'Abbruch'
        $svg | Should -Not -Match 'leer'
        $svg | Should -Match 'max 80'
    }
    It 'liefert nichts ohne Daten' { MinibenchTest\New-MultiLineSvg @(@{ Name = 'CPU'; Cls = 's1'; Points = @() }) '°C' | Should -BeNullOrEmpty }
    It 'Lasttest-Abschnitt mit Drosselnachweis und Kurven' {
        $series = New-Series 30 { param($i) if ($i -lt 6) { 4700 } else { 3800 } } { 99 } { 150 }
        foreach ($x in $series) { $x | Add-Member GpuTemp 60; $x | Add-Member GpuMHz 1800; $x | Add-Member GpuW 80; $x | Add-Member Fan 1400; $x | Add-Member DiskTemp 45; $x | Add-Member Temp 30 }
        Set-ModuleVar 'LoadSeries' $series
        Set-ModuleVar 'LoadThrottle' (MinibenchTest\Get-ThrottleAnalysis $series 100)
        Set-ModuleVar 'LoadLimits' ([pscustomobject]@{ Cpu = 100; Gpu = 90; TjMax = 100 })
        Set-ModuleVar 'LoadAbort' $null
        $h = MinibenchTest\New-LoadChartsHtml
        $h | Should -Match 'Drosselnachweis: Thermische Drosselung'
        foreach ($t in 'Temperatur', 'Takt', 'Leistung', 'Lüfter') { $h | Should -Match ('<h3>{0}' -f $t) }
        $h | Should -Match 'Abbruchschwelle CPU 100'
        $h | Should -Not -Match 'ohne LibreHardwareMonitor'
    }
    It 'Hinweis, wenn keine echte CPU-Temperatur vorlag' {
        $series = New-Series 12 { 3000 } { $null } { $null }
        foreach ($x in $series) { $x | Add-Member Temp 28; $x | Add-Member GpuTemp $null; $x | Add-Member GpuMHz $null; $x | Add-Member GpuW $null; $x | Add-Member Fan $null; $x | Add-Member DiskTemp $null }
        Set-ModuleVar 'LoadSeries' $series; Set-ModuleVar 'LoadThrottle' $null; Set-ModuleVar 'LoadLimits' $null
        # ab v2.8 mit dem tatsächlichen Grund (bis v2.7 hieß es immer, der PawnIO-Treiber fehle)
        Set-ModuleVar 'Sens' ([pscustomobject]@{ Lhm = $false; LhmLief = $false; LhmGrund = 'fehlt'; LhmFehler = ''; TreiberOk = $false; Treiber = 'nicht verwendet' })
        $h = MinibenchTest\New-LoadChartsHtml
        $h | Should -Match 'Keine echte CPU-Temperatur und keine CPU-Leistung: LibreHardwareMonitor fehlt'
        Set-ModuleVar 'Sens' ([pscustomobject]@{ Lhm = $true; LhmLief = $true; LhmGrund = ''; LhmFehler = ''; TreiberOk = $false; Treiber = 'ohne PawnIO' })
        MinibenchTest\New-LoadChartsHtml | Should -Match 'PawnIO-Treiber'
        Set-ModuleVar 'Sens' $null
    }
}

Describe 'Geschätzter Gesamtsystemverbrauch und Effizienz' {
    BeforeAll {
        Import-MinibenchTestModule -Parts 'Kern\Berichtshilfen.ps1' -Functions 'Get-GpuKind', 'Test-EntryIsNotebook'
    }

    It 'erkennt Notebooks anhand von Akku, Typbezeichnung oder Prozessorsuffix' {
        $nbAkku = [pscustomobject]@{ Akku = @([pscustomobject]@{ DesignmWh = 50000; VollmWh = 48000 }) }
        MinibenchTest\Test-EntryIsNotebook $nbAkku | Should -BeTrue

        $nbName = [pscustomobject]@{ System = 'ThinkPad T14 Gen 2'; Akku = @() }
        MinibenchTest\Test-EntryIsNotebook $nbName | Should -BeTrue

        $nbCpuU = [pscustomobject]@{ Hardware = [pscustomobject]@{ CPU = 'AMD Ryzen 7 7730U' } }
        MinibenchTest\Test-EntryIsNotebook $nbCpuU | Should -BeTrue

        $desktop = [pscustomobject]@{ System = 'Custom Desktop PC'; Akku = @(); Hardware = [pscustomobject]@{ CPU = 'AMD Ryzen 5 7600X' } }
        MinibenchTest\Test-EntryIsNotebook $desktop | Should -BeFalse
    }

    It 'die Oberfläche rechnet den Verbrauch wie der Bericht (Verbrauch.cs, ab v4.20)' {
        # Das Modell steht zweimal: Get-EstimatedSystemPower für Lauf und Bericht, Verbrauch.cs für die Ansicht Energie
        $u = Get-GuiUebersetzung; $u.Ok | Should -BeTrue
        $aus = @(if (Test-IstWindows) { & $u.Exe '-Verbrauch' (Split-Path $PSScriptRoot) } else { & mono $u.Exe '-Verbrauch' (Split-Path $PSScriptRoot) }) | Where-Object { $_ -like 'VERBRAUCH|*' }
        $faelle = @(Import-Csv -Path (Join-Path $PSScriptRoot 'Daten/Oberflaeche/Verbrauch.csv') -Delimiter ';' -Encoding UTF8)
        @($aus).Count | Should -Be $faelle.Count
        $inv = [Globalization.CultureInfo]::InvariantCulture
        for ($i = 0; $i -lt $faelle.Count; $i++) {
            $f = $faelle[$i]; $c = $aus[$i].Split('|')
            $a = @{ CpuW = [double]::Parse($f.CpuW, $inv); GpuW = [double]::Parse($f.GpuW, $inv); GpuName = $f.Gpu; Disks = $f.Laufwerke.Split(','); DiskLoad = $true; IsNotebook = ($f.Notebook -eq '1'); Stage = $(if ($f.Leerlauf -eq '1') { 'Idle' } else { 'Load' }); PsuWattage = [int]$f.Watt }
            if ($f.Klasse) { $a.PsuRating = $f.Klasse }
            $p = MinibenchTest\Get-EstimatedSystemPower @a
            [double]::Parse($c[2], $inv) | Should -Be $p.P_DC -Because $f.Fall
            [double]::Parse($c[3], $inv) | Should -Be $p.P_AC -Because $f.Fall
            [double]::Parse($c[4], $inv) | Should -Be $p.WirkungsgradProzent -Because $f.Fall
        }
    }

    It 'berechnet den realistischen Desktop-Verbrauch (DC und AC an der Steckdose)' {
        $p = MinibenchTest\Get-EstimatedSystemPower -CpuW 65 -GpuW 140 -DimmCount 2 -PsuWattage 650 -PsuRating '80 PLUS Bronze'
        $p.Verfuegbar | Should -BeTrue
        $p.IsNotebook | Should -BeFalse
        $p.P_DC | Should -Be 240.5
        $p.P_AC | Should -Be 274.0
        $p.CpuW | Should -Be 65.0
        $p.GpuW | Should -Be 140.0
        $p.RamW | Should -Be 8.0
        $p.BoardW | Should -Be 14.0
        $p.DiskW | Should -Be 2.5
        $p.FanW | Should -Be 4.5
        $p.VrmW | Should -Be 6.5
        $p.WirkungsgradProzent | Should -Be 87.6
        $p.Text | Should -Be '~274 W'
        $p.AufschluesselungKurz | Should -Match 'PSU-Last ~37 % @ ~87[,.]6 % Effizienz \[650 W, 80 PLUS Bronze\]'
    }

    It 'berücksichtigt Laufwerks-Volllast auf dem Desktop' {
        $p = MinibenchTest\Get-EstimatedSystemPower -CpuW 100 -GpuW 0 -DiskCount 2 -DiskLoad -PsuWattage 650 -PsuRating '80 PLUS Bronze'
        $p.DiskW | Should -Be 8.0
        $p.RamW | Should -Be 8.0
        $p.VrmW | Should -Be 10.0
        $p.BoardW | Should -Be 14.0
        $p.P_DC | Should -Be 144.5
        $p.P_AC | Should -Be 167.0
    }

    It 'berechnet den kompakten Notebook-Verbrauch' {
        $p = MinibenchTest\Get-EstimatedSystemPower -CpuW 25 -IsNotebook
        $p.Verfuegbar | Should -BeTrue
        $p.IsNotebook | Should -BeTrue
        $p.P_DC | Should -Be 41.0
        $p.P_AC | Should -Be 45.6
        $p.BoardW | Should -Be 9.0
        $p.RamW | Should -Be 4.5
        $p.Wirkungsgrad | Should -Be 0.90
        $p.Text | Should -Be '~46 W'
        $p.Aufschluesselung | Should -Match 'Display & Plattform 9 W, RAM & SSD 4[,.]5 W'
    }

    It 'interpoliert Wirkungsgrade nach 230V EU-Effizienzkurven' {
        # 50 % Last bei 80 PLUS Gold = 92.5 %
        $eGold = MinibenchTest\Get-PsuEfficiency -P_DC 325 -PsuWattage 650 -PsuRating '80 PLUS Gold'
        $eGold.EtaPercent | Should -Be 92.5
        $eGold.LoadPercent | Should -Be 50.0

        # 10 % Last bei 80 PLUS Platinum = 89.5 %
        $ePlat = MinibenchTest\Get-PsuEfficiency -P_DC 65 -PsuWattage 650 -PsuRating '80 PLUS Platinum'
        $ePlat.EtaPercent | Should -Be 89.5

        # Stützstellen-Interpolation bei 35 % Last auf 80 PLUS Titanium: zwischen 20 % (94.5 %) und 50 % (96.0 %)
        $eTi = MinibenchTest\Get-PsuEfficiency -P_DC 350 -PsuWattage 1000 -PsuRating '80 PLUS Titanium'
        $eTi.EtaPercent | Should -Be 95.2
    }

    It 'erfasst AMD Radeon TBP-Zuschläge getrennt von NVIDIA und Intel' {
        # AMD GPU Idle (< 30 W): +4 W Offset
        $pIdleAmd = MinibenchTest\Get-EstimatedSystemPower -CpuW 15 -GpuW 20 -GpuName 'AMD Radeon RX 6700 XT' -IsIdle
        $pIdleAmd.GpuW | Should -Be 24.0

        # AMD GPU Last (>= 30 W): +15 % Aufschlag
        $pLoadAmd = MinibenchTest\Get-EstimatedSystemPower -CpuW 65 -GpuW 200 -GpuName 'AMD Radeon RX 6700 XT' -PsuWattage 650
        $pLoadAmd.GpuW | Should -Be 230.0

        # NVIDIA GPU Last: TBP direkt ohne Aufschlag
        $pLoadNvidia = MinibenchTest\Get-EstimatedSystemPower -CpuW 65 -GpuW 200 -GpuName 'NVIDIA GeForce RTX 4070' -PsuWattage 650
        $pLoadNvidia.GpuW | Should -Be 200.0
    }

    It 'erzeugt eine Warnung bei mehr als 85 % Netzteilauslastung' {
        $pHeavy = MinibenchTest\Get-EstimatedSystemPower -CpuW 250 -GpuW 350 -PsuWattage 650 -PsuRating '80 PLUS Bronze' -Stage 'Load'
        $pHeavy.LoadPercent | Should -BeGreaterThan 85
    }

    It 'nutzt im Notebook-Akkubetrieb den realen Entladestrom' {
        $p = MinibenchTest\Get-EstimatedSystemPower -CpuW 15 -IsNotebook -OnBattery -BatteryDischargeW 18.4
        $p.Verfuegbar | Should -BeTrue
        $p.P_DC | Should -Be 18.4
        $p.P_AC | Should -Be 18.4
        $p.Text | Should -Be '~18 W'
        $p.Aufschluesselung | Should -Match 'Akkubetrieb: Reale Entladeleistung 18[,.]4 W laut Akkusensor'
    }

    It 'liefert ohne Leistungssensoren n/v statt Division durch Null' {
        $p = MinibenchTest\Get-EstimatedSystemPower -CpuW $null -GpuW $null
        $p.Verfuegbar | Should -BeFalse
        $p.Text | Should -Be 'n/v (kein Leistungssensor)'
        $p.P_AC | Should -BeNullOrEmpty
        $p.P_DC | Should -BeNullOrEmpty
    }

    It 'erstellt ein vollständiges Leistungsprofil mit Effizienz-Metriken' {
        $entry = [pscustomobject]@{
            System    = 'Gaming PC'
            Hardware  = [pscustomobject]@{
                RAM = '32 GB DDR5'
                GPU = 'NVIDIA GeForce RTX 4070'
            }
            Laufwerke = @('NVMe 1 TB', 'SSD 2 TB')
            Sensoren  = [pscustomobject]@{
                # ab v4.11 (Vorgabe 11): Leerlauf nur mit gemessener GPU-Leerlaufleistung
                Leerlauf = [pscustomobject]@{ CpuW = 20.0; GpuW = 15.0 }
                Last     = [pscustomobject]@{ CpuWMax = 120.0; GpuWMax = 200.0 }
            }
            Werte     = [ordered]@{
                'CPU|MT'   = 12000.0
                'GPU|REND' = 180.0
            }
        }
        $prof = MinibenchTest\Get-SystemPowerProfile $entry
        $prof.IsNotebook | Should -BeFalse
        $prof.Leerlauf.Verfuegbar | Should -BeTrue
        $prof.Volllast.Verfuegbar | Should -BeTrue
        # ab v4.11: Teillast hat keinen eigenen Messwert
        $prof.Teillast.Verfuegbar | Should -BeFalse
        $prof.Teillast.Text | Should -Be 'nicht gemessen'

        $prof.Effizienz.CpuMT_PerWatt | Should -Be 100.0
        $prof.Effizienz.Gpu_PerWatt | Should -Be 0.9
    }

    It 'berechnet Gpu_PerWatt nicht aus synthetischen Renderpunkten (GPU|RPKT)' {
        $entryRpkt = [pscustomobject]@{
            System    = 'Gaming PC'
            Hardware  = [pscustomobject]@{ RAM = '32 GB DDR5'; GPU = 'NVIDIA GeForce RTX 4070' }
            Laufwerke = @('NVMe 1 TB')
            Sensoren  = [pscustomobject]@{ Last = [pscustomobject]@{ CpuWMax = 120.0; GpuWMax = 200.0 } }
            Werte     = [ordered]@{ 'CPU|MT' = 12000.0; 'GPU|RPKT' = 18000.0 }
        }
        $prof = MinibenchTest\Get-SystemPowerProfile $entryRpkt
        $prof.Effizienz.Gpu_PerWatt | Should -BeNullOrEmpty
    }

    It 'behandelt fehlende Benchmarkwerte oder Sensoren im Leistungsprofil fehlerfrei' {
        $entryEmpty = [pscustomobject]@{
            System   = 'Office PC'
            Hardware = [pscustomobject]@{ RAM = '8 GB'; GPU = 'Intel UHD Graphics 630' }
            Sensoren = [pscustomobject]@{ Leerlauf = [pscustomobject]@{ CpuW = $null } }
            Werte    = [ordered]@{}
        }
        $prof = MinibenchTest\Get-SystemPowerProfile $entryEmpty
        $prof.Volllast.Verfuegbar | Should -BeFalse
        $prof.Effizienz.CpuMT_PerWatt | Should -BeNullOrEmpty
        $prof.Effizienz.Gpu_PerWatt | Should -BeNullOrEmpty
        $prof.Effizienz.System_PerWatt | Should -BeNullOrEmpty
    }
}

# ab v4.12: Die erste WMI-Abfrage der Thermalzonen dauerte auf einem Notebook 102 s (Neuaufbau der WMI-Zählerliste).
# ab v4.15: zuerst über PDH (Praxistest vom 04.12.2026: Leistungsklassen von WMI hingen auf einem frischen Windows 11);
# WMI nur, wenn PDH die Zählergruppe nicht kennt, dann höchstens alle 10 s und jede Abfrage mit Zeitlimit.
Describe 'ACPI-Thermalzonen mit Zeitlimit' {
    BeforeAll {
        Import-MinibenchTestModule -Parts 'Kern\Werkzeuge.ps1' -Functions 'Get-ThermalZoneData', 'Get-ThermalZonePdh', 'Invoke-ThermalZoneWmi' -Setup @'
function Write-Checkpoint { param([string]$Kind, [string]$Text) }
$script:ThermalZoneCache = @(); $script:ThermalZoneAt = [datetime]::MinValue
'@
    }
    BeforeEach {
        Set-ModuleVar 'ThermalZoneCache' @(); Set-ModuleVar 'ThermalZoneAt' ([datetime]::MinValue)
        Mock -ModuleName MinibenchTest Invoke-ThermalZoneWmi { [pscustomobject]@{ Ok = $true; Zonen = @([pscustomobject]@{ Name = 'TZ0'; HighPrecisionTemperature = 3231 }) } }
        Mock -ModuleName MinibenchTest Get-ThermalZonePdh { $null }
    }
    It 'fragt nach "aus" nicht mehr nach' {
        Set-ModuleVar 'ThermalZoneStatus' 'aus'
        @(MinibenchTest\Get-ThermalZoneData).Count | Should -Be 0
        Should -Invoke -ModuleName MinibenchTest Invoke-ThermalZoneWmi -Times 0 -Exactly
        Should -Invoke -ModuleName MinibenchTest Get-ThermalZonePdh -Times 0 -Exactly
    }
    It 'liest zuerst über PDH und fragt WMI dann nicht mehr' {
        Mock -ModuleName MinibenchTest Get-ThermalZonePdh { [pscustomobject]@{ Zonen = @([pscustomobject]@{ Name = '\_TZ.TZ00'; HighPrecisionTemperature = 3132; Temperature = 0 }) } }
        Set-ModuleVar 'ThermalZoneStatus' ''
        $z = @(MinibenchTest\Get-ThermalZoneData)
        $z.Count | Should -Be 1
        $z[0].HighPrecisionTemperature | Should -Be 3132
        Get-ModuleVar 'ThermalZoneStatus' | Should -Be 'pdh'
        @(MinibenchTest\Get-ThermalZoneData).Count | Should -Be 1
        Should -Invoke -ModuleName MinibenchTest Invoke-ThermalZoneWmi -Times 0 -Exactly
    }
    It 'PDH ohne Zonen: abgeschaltet, ohne WMI zu fragen' {
        Mock -ModuleName MinibenchTest Get-ThermalZonePdh { [pscustomobject]@{ Zonen = @() } }
        Set-ModuleVar 'ThermalZoneStatus' ''
        @(MinibenchTest\Get-ThermalZoneData).Count | Should -Be 0
        Get-ModuleVar 'ThermalZoneStatus' | Should -Be 'aus'
        Should -Invoke -ModuleName MinibenchTest Invoke-ThermalZoneWmi -Times 0 -Exactly
    }
    It 'ohne PDH über WMI, danach höchstens alle 10 s' {
        Set-ModuleVar 'ThermalZoneStatus' ''
        @(MinibenchTest\Get-ThermalZoneData).Count | Should -Be 1
        Get-ModuleVar 'ThermalZoneStatus' | Should -Be 'ok'
        @(MinibenchTest\Get-ThermalZoneData).Count | Should -Be 1
        Should -Invoke -ModuleName MinibenchTest Invoke-ThermalZoneWmi -Times 1 -Exactly
        Set-ModuleVar 'ThermalZoneAt' ((Get-Date).AddSeconds(-11))
        @(MinibenchTest\Get-ThermalZoneData).Count | Should -Be 1
        Should -Invoke -ModuleName MinibenchTest Invoke-ThermalZoneWmi -Times 2 -Exactly
    }
    It 'eine WMI-Abfrage ohne Antwort schaltet die Thermalzonen für den Lauf ab' {
        Mock -ModuleName MinibenchTest Invoke-ThermalZoneWmi { [pscustomobject]@{ Ok = $false; Zonen = @() } }
        Set-ModuleVar 'ThermalZoneStatus' 'ok'
        @(MinibenchTest\Get-ThermalZoneData).Count | Should -Be 0
        Get-ModuleVar 'ThermalZoneStatus' | Should -Be 'aus'
    }
    It 'die WMI-Abfrage läuft mit Zeitlimit in einem eigenen Runspace, PDH liest beide Zähler der Zonen' {
        $t = Get-PartText 'Kern\Grundgeruest.ps1'
        $t | Should -Match 'AsyncWaitHandle\.WaitOne'
        $t | Should -Match 'function Get-CpuSample \{\s+\$tz = @\(Get-ThermalZoneData\)'
        $cs = Get-SrcText 'Kern/Sensoren.cs'
        $cs | Should -Match 'Thermal Zone Information\(\*\)\\High Precision Temperature'
        (Get-PartText 'Kern\Sensoren.ps1') | Should -Not -Match 'Get-CimInstance Win32_PerfFormattedData_Counters_ThermalZoneInformation'
    }
}

# ab v4.15 (Praxistest vom 04.12.2026): 23 % Hintergrundlast, die genannten Prozesse ergaben zusammen 7 %
Describe 'Hintergrundlast vor Messungen' {
    BeforeAll {
        Import-MinibenchTestModule -Functions 'Format-HintergrundlastText'
    }
    It 'nennt die drei größten Prozesse und den Rest, wenn er mindestens 3 % ausmacht' {
        $p = @([pscustomobject]@{ Name = 'MsMpEng'; Anteil = 4.2 }, [pscustomobject]@{ Name = 'Leos Minibench (Messprozess)'; Anteil = 2.1 },
               [pscustomobject]@{ Name = 'svchost'; Anteil = 1.4 }, [pscustomobject]@{ Name = 'explorer'; Anteil = 1.1 }, [pscustomobject]@{ Name = 'klein'; Anteil = 0.4 })
        $t = MinibenchTest\Format-HintergrundlastText 23 $p
        $t | Should -Match '^MsMpEng \(4 % CPU\), Leos Minibench \(Messprozess\) \(2 % CPU\), svchost \(1 % CPU\); die übrigen 15 % verteilen sich'
        $t | Should -Not -Match 'explorer'
    }
    It 'ohne Rest kein Zusatz, ohne Prozess über 1 % ein klarer Satz' {
        MinibenchTest\Format-HintergrundlastText 18 @([pscustomobject]@{ Name = 'Setup'; Anteil = 17 }) | Should -Be 'Setup (17 % CPU)'
        MinibenchTest\Format-HintergrundlastText 18 @([pscustomobject]@{ Name = 'a'; Anteil = 0.5 }) | Should -Match '^kein einzelner Prozess über 1 %'
        MinibenchTest\Format-HintergrundlastText 18 @() | Should -Match '^kein einzelner Prozess über 1 %'
    }
    It 'misst Gesamtlast und Prozesse im selben Fenster und zählt den eigenen Prozess mit' {
        $s = Get-PartText 'Kern\Sensoren.ps1'
        $s | Should -Match "Leos Minibench \(Messprozess\)"
        $s | Should -Not -Match '\$_\.Id -ne \$PID -and \$_\.Id -ne 0'
    }
}