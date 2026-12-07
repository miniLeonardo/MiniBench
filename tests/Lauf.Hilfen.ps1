# Gesamtlauf des Arbeitsprozesses unter PowerShell 7 (auch Linux) mit Attrappen für Windows-Befehle.
#
# Das Skript wird wie von Bauen.cmd zusammengebaut. Drei Teile werden für den Test ersetzt:
#   Kern\Adminrechte.ps1   immer Administrator
#   Kern\Testroutinen.ps1  echte C#-Routinen ohne Windows-Aufrufe (Standby-Sperre und Speicherlast als Attrappe)
#   nach 00_Kopf.ps1       Vorspann mit Zeitraffer (Start-Sleep kostet keine Zeit, Get-Date läuft entsprechend vor)
#                          und Attrappen für CIM, Datenträger, Ereignisprotokoll und PnP
# Der Lauf startet als eigener Prozess mit -EventMode, also genau so, wie die Oberfläche ihn startet.

. (Join-Path $PSScriptRoot 'Hilfen.ps1')

$global:MinibenchLaufVorspann = @'
#region ---------- TESTVORSPANN (nur im Testlauf) ----------
$global:__Warp = [TimeSpan]::Zero
function Start-Sleep { param([Parameter(Position = 0)][double]$Seconds = 0, [int]$Milliseconds = 0) [Threading.Thread]::Sleep(10); $global:__Warp = $global:__Warp + [TimeSpan]::FromMilliseconds($Seconds * 1000 + $Milliseconds + 5) }
function Get-Date {
    param([Parameter(Position = 0)]$Date, [string]$Format, [string]$UFormat, [int]$Year, [int]$Month, [int]$Day, [int]$Hour, [int]$Minute, [int]$Second)
    $p = @{}
    foreach ($k in 'Year', 'Month', 'Day', 'Hour', 'Minute', 'Second') { if ($PSBoundParameters.ContainsKey($k)) { $p[$k] = $PSBoundParameters[$k] } }
    if ($null -ne $Date) { $d = Microsoft.PowerShell.Utility\Get-Date -Date $Date @p } else { $d = (Microsoft.PowerShell.Utility\Get-Date @p) + $global:__Warp }
    if ($Format) { return $d.ToString($Format) }
    return $d
}
$global:__Cim = @{
    'Win32_ComputerSystem' = @([pscustomobject]@{ Manufacturer = 'Testhersteller'; Model = 'Testmodell 1'; UserName = 'TEST\tester'; PartOfDomain = $false; Domain = 'WORKGROUP'; TotalPhysicalMemory = 17179869184; PCSystemType = 1 })
    'Win32_OperatingSystem' = @([pscustomobject]@{ Caption = 'Microsoft Windows 11 Pro'; BuildNumber = '26200'; Version = '10.0.26200'; LastBootUpTime = (Microsoft.PowerShell.Utility\Get-Date).AddHours(-2); InstallDate = (Microsoft.PowerShell.Utility\Get-Date).AddDays(-200); FreePhysicalMemory = 8388608; TotalVisibleMemorySize = 16777216; OSArchitecture = '64-Bit' })
    'Win32_BIOS' = @([pscustomobject]@{ SMBIOSBIOSVersion = '1.0'; ReleaseDate = (Microsoft.PowerShell.Utility\Get-Date).AddYears(-1); SerialNumber = 'BIOS123456' })
    'Win32_BaseBoard' = @([pscustomobject]@{ Manufacturer = 'Testboard'; Product = 'TB-1'; SerialNumber = 'BB12345678' })
    'Win32_SystemEnclosure' = @([pscustomobject]@{ ChassisTypes = @(3) })
    'Win32_Processor' = @([pscustomobject]@{ Name = 'Intel(R) Core(TM) i5-12400 CPU'; NumberOfCores = 6; NumberOfLogicalProcessors = 12; MaxClockSpeed = 2500; CurrentClockSpeed = 2500; Manufacturer = 'GenuineIntel'; VirtualizationFirmwareEnabled = $true; L2CacheSize = 7680; L3CacheSize = 18432 })
    'Win32_PhysicalMemory' = @([pscustomobject]@{ Capacity = 8589934592; SMBIOSMemoryType = 26; Speed = 3200; ConfiguredClockSpeed = 3200; PartNumber = 'TESTRAM'; Manufacturer = 'Test'; SerialNumber = 'RAM1234567'; DeviceLocator = 'DIMM1' }, [pscustomobject]@{ Capacity = 8589934592; SMBIOSMemoryType = 26; Speed = 3200; ConfiguredClockSpeed = 3200; PartNumber = 'TESTRAM'; Manufacturer = 'Test'; SerialNumber = 'RAM7654321'; DeviceLocator = 'DIMM2' })
    'Win32_VideoController' = @([pscustomobject]@{ Name = 'NVIDIA GeForce RTX 3060'; AdapterRAM = 4293918720; DriverVersion = '31.0.15.1'; DriverDate = (Microsoft.PowerShell.Utility\Get-Date).AddMonths(-3); CurrentHorizontalResolution = 1920; CurrentVerticalResolution = 1080; CurrentRefreshRate = 60; Status = 'OK'; PNPDeviceID = 'PCI\VEN_10DE&DEV_2504'; VideoProcessor = 'GA106' }, [pscustomobject]@{ Name = 'Intel(R) UHD Graphics 730'; AdapterRAM = 1073741824; DriverVersion = '31.0.101.1'; DriverDate = (Microsoft.PowerShell.Utility\Get-Date).AddMonths(-5); CurrentHorizontalResolution = $null; CurrentVerticalResolution = $null; CurrentRefreshRate = $null; Status = 'OK'; PNPDeviceID = 'PCI\VEN_8086&DEV_4692'; VideoProcessor = 'Intel UHD' })
    'Win32_PerfFormattedData_Counters_ProcessorInformation' = @([pscustomobject]@{ Name = '_Total'; PercentProcessorTime = 100; PercentProcessorPerformance = 160; PercentofMaximumFrequency = 100; ProcessorFrequency = 2500 }, [pscustomobject]@{ Name = '0,0'; PercentProcessorTime = 100; PercentProcessorPerformance = 170; PercentofMaximumFrequency = 100; ProcessorFrequency = 2500 })
}
function Get-CimInstance {
    [CmdletBinding()] param([Parameter(Position = 0)][string]$ClassName, [string]$Namespace, [string]$Filter, [string]$Query, [string[]]$Property)
    if ($Query -and $Query -match 'from\s+(\w+)') { $ClassName = $Matches[1] }
    if ($global:__Cim.ContainsKey($ClassName)) { return $global:__Cim[$ClassName] }
    if ($ClassName -eq 'Win32_Process') { return [pscustomobject]@{ ParentProcessId = 0 } }
    return @()
}
function Get-CimClass { [CmdletBinding()] param([Parameter(ValueFromRemainingArguments = $true)]$Rest) return $null }
function Get-PhysicalDisk { [CmdletBinding()] param($DeviceNumber, [Parameter(ValueFromRemainingArguments = $true)]$Rest) @([pscustomobject]@{ DeviceId = '0'; FriendlyName = 'TEST NVMe 1TB'; BusType = 'NVMe'; MediaType = 'SSD'; Size = 1000204886016; SerialNumber = 'DISK12345678'; HealthStatus = 'Healthy'; OperationalStatus = 'OK'; SpindleSpeed = 0 }) }
function Get-Disk { [CmdletBinding()] param($Number, [Parameter(ValueFromRemainingArguments = $true)]$Rest) @() }
function Get-Partition { [CmdletBinding()] param($DiskNumber, $DriveLetter, [Parameter(ValueFromRemainingArguments = $true)]$Rest) @() }
function Get-Volume { [CmdletBinding()] param($DriveLetter, [Parameter(ValueFromRemainingArguments = $true)]$Rest) if ($env:MINIBENCH_TEST_VOLUME -and $DriveLetter) { return [pscustomobject]@{ DriveLetter = [string]$DriveLetter; SizeRemaining = [uint64]3GB; Size = [uint64]1TB; FileSystem = 'NTFS'; DriveType = 'Fixed'; HealthStatus = 'Healthy' } }; @() }
function Get-StorageReliabilityCounter { [CmdletBinding()] param([Parameter(ValueFromPipeline = $true)]$InputObject, [Parameter(ValueFromRemainingArguments = $true)]$Rest) $null }
function Get-WinEvent { [CmdletBinding()] param($FilterHashtable, $LogName, $MaxEvents, $Oldest, [Parameter(ValueFromRemainingArguments = $true)]$Rest) @() }
function Get-PnpDevice { [CmdletBinding()] param($Class, $Status, $PresentOnly, [Parameter(ValueFromRemainingArguments = $true)]$Rest) @() }
function Get-PnpDeviceProperty { [CmdletBinding()] param($InstanceId, $KeyName, [Parameter(ValueFromRemainingArguments = $true)]$Rest) throw 'nicht verfügbar' }
function Get-Service { [CmdletBinding()] param([Parameter(Position = 0)]$Name, [Parameter(ValueFromRemainingArguments = $true)]$Rest) @() }
function Get-ComputerRestorePoint { [CmdletBinding()] param([Parameter(ValueFromRemainingArguments = $true)]$Rest) @() }
function Get-MpComputerStatus { [CmdletBinding()] param([Parameter(ValueFromRemainingArguments = $true)]$Rest) throw 'nicht verfügbar' }
function Get-NetAdapter { [CmdletBinding()] param($Physical, [Parameter(ValueFromRemainingArguments = $true)]$Rest) @() }
function Get-NetIPConfiguration { [CmdletBinding()] param([Parameter(ValueFromRemainingArguments = $true)]$Rest) @() }
function Get-BitLockerVolume { [CmdletBinding()] param([Parameter(ValueFromRemainingArguments = $true)]$Rest) @() }
function Get-Tpm { [CmdletBinding()] param([Parameter(ValueFromRemainingArguments = $true)]$Rest) throw 'nicht verfügbar' }
function Confirm-SecureBootUEFI { [CmdletBinding()] param([Parameter(ValueFromRemainingArguments = $true)]$Rest) throw 'nicht verfügbar' }
function Get-ScheduledTask { [CmdletBinding()] param($TaskName, $TaskPath, [Parameter(ValueFromRemainingArguments = $true)]$Rest) @() }
function Checkpoint-Computer { [CmdletBinding()] param([Parameter(ValueFromRemainingArguments = $true)]$Rest) }
function Enable-ComputerRestore { [CmdletBinding()] param([Parameter(ValueFromRemainingArguments = $true)]$Rest) }
function Get-NetFirewallProfile { [CmdletBinding()] param([Parameter(ValueFromRemainingArguments = $true)]$Rest) @([pscustomobject]@{ Name = 'Domain'; Enabled = $true }, [pscustomobject]@{ Name = 'Private'; Enabled = $true }, [pscustomobject]@{ Name = 'Public'; Enabled = $true }) }
function Get-NetAdapterStatistics { [CmdletBinding()] param([Parameter(ValueFromRemainingArguments = $true)]$Rest) @() }
function Get-HotFix { [CmdletBinding()] param([Parameter(ValueFromRemainingArguments = $true)]$Rest) @() }
# System.Management gibt es unter Linux nicht: DMTF-Zeitstempel selbst bilden
function ConvertTo-TestDmtf($d) { return ([datetime]$d).ToString('yyyyMMddHHmmss.ffffff') + '+000' }
#endregion
'@

$global:MinibenchLaufTestroutinen = @(
    '#region ---------- C#-Testroutinen (TESTFASSUNG ohne Windows-Aufrufe) ----------'
    'if (-not (''DiagDiskStress'' -as [type])) {'
    '    $csCode = @' + "'"
    '#>> TESTCODE'
    "'" + '@'
    '    # als Datei übersetzen wie Add-CachedType: der Lastprozess (ab v2.67) lädt dieselbe Bibliothek'
    '    $__dll = Join-Path $PSScriptRoot ''Typen.dll'''
    '    try { Add-Type -TypeDefinition $csCode -OutputAssembly $__dll -OutputType Library -ErrorAction Stop; Add-Type -Path $__dll -ErrorAction Stop }'
    '    catch { Add-Type -TypeDefinition $csCode -ErrorAction Stop }'
    '}'
    '$TypesLoaded = [bool](''DiagDiskStress'' -as [type])'
    '#>> STANDBY'
    '#endregion'
) -join "`r`n"

function New-MinibenchLaufSkript([string]$Ziel) {
    $b = Get-MinibenchBuild
    $lines = $b.Text -split "`r`n"
    $out = New-Object System.Collections.Generic.List[string]
    $cs = [IO.File]::ReadAllText((Join-Path $global:MinibenchSrcRoot 'Kern/Testroutinen.cs'))
    # Windows-Aufrufe der Testroutinen durch Attrappen ersetzen (SetThreadExecutionState zählt nur mit)
    $cs = $cs -replace '(?s)public static class DiagPower \{.*?\n\}', (Get-Content -Raw (Join-Path $PSScriptRoot 'Daten/Lauf/DiagPower_Attrappe.cs') -Encoding UTF8)
    $cs = $cs -replace 'if \(!GlobalMemoryStatusEx\(ref m\)\) return 0;', 'if (m.dwLength > 0) return 40;'
    $diagRamAttrappe = @'
public static class DiagRam {
    public static volatile int Percent = 100;
    public static volatile string Phase = "fertig";
    public static volatile bool Stop = false;
    public static long Errors = 0;
    public static long BytesTested = 1048576;
    public static int MaxThreads = 0;
    public static bool LowPriority = false;
    public static Task<string> RunAsync(long targetBytes, int passes) {
        Percent = 100; Phase = "fertig"; Errors = 0; BytesTested = 1048576;
        var tcs = new TaskCompletionSource<string>();
        tcs.SetResult("Getesteter Speicher : 1 MB (1 Block)\r\nUmfang : 1 Durchlaeufe x 7 Muster\r\nDauer : 00:00:00\r\nFehler : 0\r\n");
        return tcs.Task;
    }
    public static string Run(long targetBytes, int passes) {
        Percent = 100; Phase = "fertig"; Errors = 0; BytesTested = 1048576;
        return "Getesteter Speicher : 1 MB (1 Block)\r\nUmfang : 1 Durchlaeufe x 7 Muster\r\nDauer : 00:00:00\r\nFehler : 0\r\n";
    }
}
'@
    $cs = $cs -replace '(?s)public static class DiagRam \{.*?\n\}', $diagRamAttrappe
    # GPU-Rendertest: Klassen GpuAdapter und GpuRun aus Grafiktest.cs, DiagGpu als Attrappe (ohne Direct3D und WinForms)
    $gt = [IO.File]::ReadAllText((Join-Path $global:MinibenchSrcRoot 'Kern/Grafiktest.cs'))
    $cls = $gt.Substring($gt.IndexOf('public class GpuAdapter'), $gt.IndexOf('public static class DiagGpu') - $gt.IndexOf('public class GpuAdapter'))
    $cls = $cls -replace 'public Bitmap Image;', 'public object Image;'
    $gpuFake = (Get-Content -Raw (Join-Path $PSScriptRoot 'Daten/Lauf/DiagGpu_Attrappe.cs') -Encoding UTF8).Replace('//>> KLASSEN', $cls)
    $cs = $cs + "`r`n" + ($gpuFake -replace '(?m)^using [^;]+;\s*$', '')
    $tr = $global:MinibenchLaufTestroutinen.Replace('#>> TESTCODE', $cs)
    $origTr = Get-PartText 'Kern\Testroutinen.ps1'
    $trLines = @($origTr -split "`r`n")
    $from = -1; for ($k = 0; $k -lt $trLines.Count; $k++) { if ($trLines[$k] -match '^\$TypesLoaded\s*=') { $from = $k + 1 } }
    $standby = @(if ($from -gt 0) { $trLines[$from..($trLines.Count - 1)] | Where-Object { $_ -notmatch '^#endregion' } }) -join "`r`n"
    $tr = $tr.Replace('#>> STANDBY', $standby)
    $prev = ''
    for ($i = 0; $i -lt $lines.Count; $i++) {
        $d = $(if ($i -lt $b.Herkunft.Count) { $b.Herkunft[$i].Datei } else { '' })
        $isTr = ($d -eq 'Kern\Testroutinen.ps1' -or $d -eq 'Kern\Testroutinen.cs' -or $d -eq 'Kern\Grafiktest.cs')
        if ($d -eq 'Kern\Adminrechte.ps1') { if ($prev -ne $d) { $out.Add('$isAdmin = $true') }; $prev = $d; continue }
        if ($isTr) { if ($prev -ne 'TR') { foreach ($l in ($tr -split "`r?`n")) { $out.Add($l) } }; $prev = 'TR'; continue }
        if ($prev -eq '00_Kopf.ps1' -and $d -ne '00_Kopf.ps1') { foreach ($l in ($global:MinibenchLaufVorspann -split "`r?`n")) { $out.Add($l) } }
        $line = $lines[$i] -replace '\[(System\.)?Management\.ManagementDateTimeConverter\]::ToDmtfDateTime\(', 'ConvertTo-TestDmtf('
        $line = $line -replace '\$s\s*=\s*New-Object -ComObject Microsoft\.Update\.Session.*', 'return @([pscustomobject]@{ Titel = "Test-Update KB123456"; KB = "123456"; Pflicht = $false; Neustart = $false })'
        $line = $line -replace 'powercfg\.exe'', \(''/energy /output "\{0\}" /duration 60'' -f \$Html\)', 'cmd.exe'', ''/c echo 0 Fehler, 0 Warnungen, 0 Informationsereignisse'''
        $line = $line -replace 'powercfg\.exe'', \(''/energy /output "\{0\}" /duration 60'' -f \(Join-Path \$RawDir ''Energiebericht\.html''\)\)', 'cmd.exe'', ''/c echo 0 Fehler, 0 Warnungen, 0 Informationsereignisse'''
        $out.Add($line); $prev = $d
    }
    [IO.File]::WriteAllText($Ziel, ($out -join "`r`n"), (New-Object Text.UTF8Encoding($true)))
}

# Skript der Gesamtläufe einmal je Testprozess erzeugen (ab v4.17). Bis v4.16 entstand es für jeden der 20 Läufe neu
# (rund 40 000 Zeilen mit Ersetzungen je Zeile); alle Läufe bekommen dieselbe Fassung als Kopie.
function Get-MinibenchLaufVorlage {
    if (-not $global:MinibenchLaufVorlage -or -not (Test-Path -LiteralPath $global:MinibenchLaufVorlage)) {
        $dir = Join-Path ([IO.Path]::GetTempPath()) ('MinibenchLaufVorlage_' + $PID + '_' + [guid]::NewGuid().ToString('N').Substring(0, 6))
        New-Item -ItemType Directory -Path $dir -Force | Out-Null
        $global:MinibenchLaufVorlage = Join-Path $dir 'LeosMinibench.ps1'
        New-MinibenchLaufSkript $global:MinibenchLaufVorlage
    }
    return $global:MinibenchLaufVorlage
}

function Remove-MinibenchLaufVorlage {
    if ($global:MinibenchLaufVorlage) { Remove-Item -LiteralPath (Split-Path -Parent $global:MinibenchLaufVorlage) -Recurse -Force -ErrorAction SilentlyContinue; $global:MinibenchLaufVorlage = $null }
}

# Startet einen Lauf und liefert Ereignisse, Rückgabecode und Bericht
function Invoke-MinibenchLauf {
    param([string[]]$Argumente, [string]$Name = 'Lauf', [int]$TimeoutSec = 300, [hashtable]$Umgebung = @{})
    return Complete-MinibenchLauf (Start-MinibenchLauf -Argumente $Argumente -Name $Name -TimeoutSec $TimeoutSec -Umgebung $Umgebung)
}

# ab v4.17 getrennt: Start-MinibenchLauf startet den Prozess und kehrt sofort zurück, Complete-MinibenchLauf wartet und
# liest das Ergebnis. So laufen mehrere Gesamtläufe gleichzeitig (Lauf.Tests.ps1), jeder in seinem eigenen Ordner.
function Start-MinibenchLauf {
    param([string[]]$Argumente, [string]$Name = 'Lauf', [int]$TimeoutSec = 300, [hashtable]$Umgebung = @{})
    $root = Join-Path ([IO.Path]::GetTempPath()) ('MinibenchLauf_' + [guid]::NewGuid().ToString('N').Substring(0, 8))
    New-Item -ItemType Directory -Path $root -Force | Out-Null
    $skript = Join-Path $root 'LeosMinibench.ps1'
    Copy-Item -LiteralPath (Get-MinibenchLaufVorlage) -Destination $skript -Force
    $daten = Join-Path $root 'Minibench-Daten'
    New-Item -ItemType Directory -Path $daten -Force | Out-Null
    $envSet = @{ COMPUTERNAME = 'TESTPC'; windir = (Join-Path $root 'Windows'); SystemDrive = $root; ProgramFiles = (Join-Path $root 'Programme'); ProgramData = (Join-Path $root 'ProgramData'); PUBLIC = (Join-Path $root 'Public'); TEMP = (Join-Path $root 'Temp'); USERNAME = 'tester' }
    foreach ($k in $envSet.Keys) { if ($k -notin 'COMPUTERNAME', 'USERNAME') { New-Item -ItemType Directory -Path $envSet[$k] -Force -ErrorAction SilentlyContinue | Out-Null } }
    $psi = New-Object Diagnostics.ProcessStartInfo
    $psi.FileName = (Get-Process -Id $PID).Path
    $psi.Arguments = ('-NoProfile -NonInteractive -File "{0}" -EventMode -DatenDir "{1}" {2}' -f $skript, $daten, ($Argumente -join ' '))
    $psi.UseShellExecute = $false; $psi.RedirectStandardOutput = $true; $psi.RedirectStandardError = $true
    foreach ($k in $envSet.Keys) { $psi.Environment[$k] = $envSet[$k] }
    foreach ($k in $Umgebung.Keys) { $psi.Environment[$k] = [string]$Umgebung[$k] }
    # Testdateien (z. B. des Datenträgertests) landen im Testordner, nicht im Arbeitsordner von Pester
    $psi.WorkingDirectory = $root
    $p = [Diagnostics.Process]::Start($psi)
    [pscustomobject]@{
        Name = $Name; Prozess = $p; Fehler = $p.StandardError.ReadToEndAsync(); Aus = $p.StandardOutput.ReadToEndAsync()
        Uhr = [Diagnostics.Stopwatch]::StartNew(); TimeoutSec = $TimeoutSec; Wurzel = $root; Daten = $daten
    }
}

function Complete-MinibenchLauf($Lauf) {
    $p = $Lauf.Prozess; $Name = $Lauf.Name; $root = $Lauf.Wurzel; $daten = $Lauf.Daten; $errTask = $Lauf.Fehler; $outTask = $Lauf.Aus
    $rest = [Math]::Max(1000, [int]($Lauf.TimeoutSec * 1000 - $Lauf.Uhr.ElapsedMilliseconds))
    if (-not $p.WaitForExit($rest)) { try { $p.Kill() } catch { }; throw ('Lauf {0} hat nach {1} s nicht geendet.' -f $Name, $Lauf.TimeoutSec) }
    $p.WaitForExit()
    $out = $outTask.Result -split "`r?`n"
    $events = @($out | Where-Object { $_ -like '@@*' })
    $done = @($events | Where-Object { $_ -like '@@DONE|*' }) | Select-Object -First 1
    $bericht = ''; $html = ''; $ordner = ''
    if ($done) {
        $parts = $done.Substring(2).Split('|')
        if ($parts.Count -gt 1 -and $parts[1] -and (Test-Path -LiteralPath $parts[1])) { $bericht = [IO.File]::ReadAllText($parts[1]) }
        if ($parts.Count -gt 2 -and $parts[2] -and (Test-Path -LiteralPath $parts[2])) { $html = [IO.File]::ReadAllText($parts[2]) }
        if ($parts.Count -gt 3) { $ordner = $parts[3] }
    }
    [pscustomobject]@{
        Name = $Name; ExitCode = $p.ExitCode; Ereignisse = $events; Ausgabe = $out; Fehlerausgabe = $errTask.Result
        Bericht = $bericht; Html = $html; Ordner = $ordner; Daten = $daten; Wurzel = $root
        Log = @($events | Where-Object { $_ -like '@@LOG|*' } | ForEach-Object { $_.Substring(6) })
    }
}
