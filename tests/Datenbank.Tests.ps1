# Vergleichsdatenbank (Format PC-Diagnose-DB/2 mit Geräteidentität), Referenzsysteme und eingebettete Referenzen,
# Datenordner (immer lokal, ab v3.54) mit Fallback auf Dokumente, Datenpflege und Archivierung.
BeforeAll {
    . (Join-Path $PSScriptRoot 'Hilfen.ps1')
    # Kern\Datenordner.ps1 nur als einzelne Funktionen laden: der Teil ermittelt beim Laden sofort den Datenordner
    # (unter Windows Dokumente\Leos Minibench samt Referenzdateien, unter Linux scheitert Join-Path an einem leeren
    # Dokumente-Pfad und das Testmodul lädt gar nicht).
    Import-MinibenchTestModule -Parts 'Kern\Risiko.ps1', 'Kern\Modulvertrag.ps1', 'Kern\Geraeteidentitaet.ps1', 'Kern\Laufdatei.ps1', 'Kern\Datenpflege.ps1', 'Kern\Referenzen_Eingebettet.ps1', 'Kern\Referenz_Vergleich.ps1', 'Kern\Berichtshilfen.ps1' `
        -Functions 'Read-JsonFile', 'ConvertTo-ValueTable', 'Get-DbEntries', 'Get-DbLatest', 'Get-SafeName', 'Save-DbEntry', 'Get-CurrentRefValues', 'Import-BenchReference', 'Get-Median', 'Add-Line',
                   'Test-WritableDir', 'Resolve-DataDir', 'Test-IsNetworkPath', 'Initialize-DbDir',
                   'Test-EntryIsNotebook', 'Test-DbEntryIsBattery', 'Update-BenchReferenceMedians',
                   'Import-LegacyFolder', 'Import-SingleRunItem', 'Import-LaufdateiRun', 'Import-ArchiveRun', 'Import-JsonRun', 'Import-LegacyRun', 'Import-RunFromDirWithJson', 'Get-ImportGeraetId', 'Get-DbDuplikatMeldung', 'Get-DbDeviceRuns', 'Get-AblageName', 'Get-FreierName', 'Get-LaufName' `
        -Setup @'
$script:DbFormat = 'PC-Diagnose-DB/2'
$script:Report = New-Object System.Text.StringBuilder
$script:RefDefault = @{ Name = 'eingebaut'; Datum = '2026-09-30'; Quelle = 'eingebaut'; Werte = @{ 'CPU|MT' = 1000 } }
$script:Facts = [ordered]@{ 'Prozessor' = 'AMD Ryzen 5 7600X'; 'Arbeitsspeicher' = '32 GB'; 'Grafik' = 'Radeon RX 6800'; 'Datenträger' = 'SSD'; 'Betriebssystem' = 'Windows 11'; 'Mainboard' = 'B650'; 'Windows installiert' = ''; 'System' = 'Gigabyte' }
$script:BenchShort = @{}; $script:BenchNew = New-Object System.Collections.ArrayList; $script:BenchDisks = @(); $script:BenchResults = @(); $script:BenchRefName = ''
$script:LoadSummary = ''; $KeineDatenbank = $false; $AnalyzeLastRun = $false; $Kurztest = $false; $BenchmarkKurz = $false; $ReferenzDatei = ''
$script:DataDirFallback = $false; $script:LocalDataDir = ''; $script:CpDir = ''
# net.exe: Platzhalter, damit die Tests prüfen können, dass der Start es nie aufruft
function net.exe { }
function Get-ModeLabel { 'Diagnose (vollständig)' }
'@
    $real = Join-Path $global:MinibenchTestData 'Datenbank'
    function New-Db {
        $d = Join-Path $TestDrive ([guid]::NewGuid().ToString('N'))
        New-Item -ItemType Directory $d | Out-Null
        Copy-Item (Join-Path $real '*.json') $d
        Set-ModuleVar 'DbDir' $d
        return $d
    }
    function Set-Device([string]$Id) { Set-ModuleVar 'DeviceIdentity' ([pscustomobject]@{ Id = $Id; Guete = 'hoch'; Quellen = @('System-UUID', 'Seriennummer Mainboard') }) }
    function New-TestDir([string]$Prefix = 'd') {
        $d = Join-Path $TestDrive ($Prefix + '_' + [guid]::NewGuid().ToString('N'))
        New-Item -ItemType Directory -Path $d | Out-Null
        return $d
    }
}

Describe 'Geräteidentität' {
    BeforeAll {
        $a = @{ Uuid = '4C4C4544-0042-3510-8051-B4C04F4E3732'; BoardVendor = 'Gigabyte Technology Co., Ltd.'; BoardProduct = 'B650 GAMING X AX'; BoardSerial = 'SN123456789'; BiosSerial = 'Default string'; ComputerName = 'TORRENT' }
    }
    It 'ist stabil und hat das Format G- plus 20 Hexziffern' {
        $x = MinibenchTest\ConvertTo-DeviceId @a
        $y = MinibenchTest\ConvertTo-DeviceId @a
        $x.Id | Should -Be $y.Id
        $x.Id | Should -Match '^G-[0-9a-f]{20}$'
        $x.Guete | Should -Be 'hoch'
    }
    It 'bleibt nach Umbenennung des PCs gleich' {
        $b = $a.Clone(); $b.ComputerName = 'NEUER-NAME'
        (MinibenchTest\ConvertTo-DeviceId @b).Id | Should -Be (MinibenchTest\ConvertTo-DeviceId @a).Id
    }
    It 'ignoriert Schreibweise und Leerzeichen' {
        $b = $a.Clone(); $b.Uuid = '{' + $a.Uuid.ToLower() + '}'; $b.BoardProduct = ' b650  gaming x ax '
        (MinibenchTest\ConvertTo-DeviceId @b).Id | Should -Be (MinibenchTest\ConvertTo-DeviceId @a).Id
    }
    It 'ändert sich mit einem anderen Mainboard' {
        $b = $a.Clone(); $b.BoardSerial = 'SN000000001'
        (MinibenchTest\ConvertTo-DeviceId @b).Id | Should -Not -Be (MinibenchTest\ConvertTo-DeviceId @a).Id
    }
    It 'enthält keine Seriennummer im Klartext' {
        $x = MinibenchTest\ConvertTo-DeviceId @a
        ($x | ConvertTo-Json) | Should -Not -Match 'SN123456789|4C4C4544'
    }
    It 'verwirft Platzhalter (<Wert>)' -ForEach @(
        @{ Wert = 'To be filled by O.E.M.' }, @{ Wert = 'Default string' }, @{ Wert = '00000000-0000-0000-0000-000000000000' },
        @{ Wert = 'FFFFFFFF-FFFF-FFFF-FFFF-FFFFFFFFFFFF' }, @{ Wert = '03000200-0400-0500-0006-000700080009' }, @{ Wert = 'System Serial Number' }, @{ Wert = '' }
    ) { MinibenchTest\Test-PlaceholderId $Wert | Should -BeTrue }
    It 'nimmt echte Werte an' { MinibenchTest\Test-PlaceholderId 'PF2ABCDE' | Should -BeFalse }
    It 'fällt ohne Firmwarekennung auf den Computernamen zurück (Güte niedrig)' {
        $x = MinibenchTest\ConvertTo-DeviceId -Uuid '' -BoardVendor 'To be filled by O.E.M.' -BoardProduct 'To be filled by O.E.M.' -BoardSerial 'Default string' -BiosSerial '' -ComputerName 'LIZZZ'
        $x.Guete | Should -Be 'niedrig'
        $x.Quellen | Should -Contain 'Computername'
    }
    It 'nutzt die BIOS-Seriennummer, wenn das Mainboard keine hat (Güte mittel)' {
        $x = MinibenchTest\ConvertTo-DeviceId -Uuid '' -BoardVendor 'LENOVO' -BoardProduct '20XW' -BoardSerial '' -BiosSerial 'PF2ABCDE' -ComputerName 'NB1'
        $x.Guete | Should -Be 'mittel'
        $x.Quellen | Should -Contain 'Seriennummer BIOS'
    }
}

Describe 'Lesen und Toleranz der Datenbank' {
    It 'liest die drei echten Einträge im Format 1' {
        $null = New-Db
        $e = @(MinibenchTest\Get-DbEntries)
        $e.Count | Should -Be 3
        @($e | Where-Object Format -eq 'PC-Diagnose-DB/1').Count | Should -Be 3
        ($e | Where-Object Computer -eq 'TORRENT').Werte['CPU|MT'] | Should -Be 38101
    }
    It 'ordnet alte Einträge über den Namen dem Gerät mit Kennung zu' {
        $d = New-Db
        $o = Get-Content (Join-Path $d 'TORRENT_20260930_215900.json') -Raw -Encoding UTF8 | ConvertFrom-Json
        $o.Format = 'PC-Diagnose-DB/2'; $o.Datum = '2026-10-05 10:00'
        $o | Add-Member Geraet ([pscustomobject]@{ Id = 'G-11111111111111111111'; Guete = 'hoch'; Quellen = @() })
        $o | ConvertTo-Json -Depth 6 | Set-Content (Join-Path $d 'TORRENT_20261005_100000.json') -Encoding UTF8
        $e = @(MinibenchTest\Get-DbEntries)
        @($e | Where-Object Computer -eq 'TORRENT' | ForEach-Object GeraetKey | Select-Object -Unique) | Should -Be @('G-11111111111111111111')
        @($e | Where-Object Computer -eq 'LIZZZ').GeraetKey | Should -Be 'PC:LIZZZ'
    }
    It 'findet frühere Läufe eines umbenannten Geräts' {
        $entry = [pscustomobject]@{ Computer = 'ALTER-NAME'; GeraetId = 'G-22222222222222222222'; GeraetKey = 'G-22222222222222222222' }
        MinibenchTest\Test-SameDevice $entry 'G-22222222222222222222' 'NEUER-NAME' | Should -BeTrue
        MinibenchTest\Test-SameDevice $entry 'G-33333333333333333333' 'ALTER-NAME' | Should -BeFalse
    }
    It 'ordnet Einträge ohne Kennung über den Namen zu' {
        $entry = [pscustomobject]@{ Computer = 'LIZZZ'; GeraetId = ''; GeraetKey = 'PC:LIZZZ' }
        MinibenchTest\Test-SameDevice $entry 'G-33333333333333333333' 'LIZZZ' | Should -BeTrue
    }
    It 'neuester Eintrag je Gerät, ohne das aktuelle Gerät' {
        $null = New-Db
        $env:COMPUTERNAME = 'TORRENT'; Set-Device 'G-99999999999999999999'
        try {
            $l = @(MinibenchTest\Get-DbLatest (MinibenchTest\Get-DbEntries) -ExcludeCurrent)
            @($l | ForEach-Object Computer) | Should -Not -Contain 'TORRENT'
            $l.Count | Should -Be 2
        } finally { $env:COMPUTERNAME = 'TESTPC' }
    }
    It 'Median-Referenz lässt das eigene Gerät weg' {
        $null = New-Db
        $env:COMPUTERNAME = 'TORRENT'; Set-Device 'G-99999999999999999999'
        try {
            & (Get-Module MinibenchTest) { $script:ReferenzDatei = '*median'; Import-BenchReference }
            $ref = Get-ModuleVar 'Ref'
            $ref.Name | Should -Match 'Median von 2 Systemen'
        } finally { $env:COMPUTERNAME = 'TESTPC'; & (Get-Module MinibenchTest) { $script:ReferenzDatei = '' } }
    }
Describe 'Verlaufs-Abfragefunktion (Get-DbDeviceRuns)' {
    It 'bündelt Läufe bei Rechner-Umbenennung über die Hardware-Kennung (Geraet.Id)' {
        $devId = 'G-abcdef0123456789abcd'
        $entries = @(
            [pscustomobject]@{ Computer = 'ALTER-NAME'; Datum = '2026-08-01 10:00'; GeraetId = $devId; Quelle = 'Lauf' },
            [pscustomobject]@{ Computer = 'NEUER-NAME'; Datum = '2026-09-01 11:00'; GeraetId = $devId; Quelle = 'Lauf' },
            [pscustomobject]@{ Computer = 'FREMDER-PC'; Datum = '2026-08-15 12:00'; GeraetId = 'G-99999999999999999999'; Quelle = 'Lauf' }
        )
        $runs = @(MinibenchTest\Get-DbDeviceRuns -Entries $entries -DeviceId $devId -ComputerName 'NEUER-NAME')
        $runs.Count | Should -Be 2
        $runs[0].Computer | Should -Be 'ALTER-NAME'
        $runs[1].Computer | Should -Be 'NEUER-NAME'
    }

    It 'bündelt Läufe nach Windows-Neuinstallation bei gleicher Hardware-Kennung' {
        $devId = 'G-neuinstall1234567890'
        $entries = @(
            [pscustomobject]@{ Computer = 'DESKTOP-ABC'; Datum = '2026-05-10 14:00'; GeraetId = $devId; Hardware = @{ WindowsInstalliert = '2025-01-01' }; Quelle = 'Lauf' },
            [pscustomobject]@{ Computer = 'DESKTOP-ABC'; Datum = '2026-10-01 09:00'; GeraetId = $devId; Hardware = @{ WindowsInstalliert = '2026-09-28' }; Quelle = 'Lauf' },
            [pscustomobject]@{ Computer = 'DESKTOP-XYZ'; Datum = '2026-06-01 10:00'; GeraetId = 'G-anderesGeraet000000'; Hardware = @{ WindowsInstalliert = '2026-01-01' }; Quelle = 'Lauf' }
        )
        $runs = @(MinibenchTest\Get-DbDeviceRuns -Entries $entries -DeviceId $devId -ComputerName 'DESKTOP-ABC')
        $runs.Count | Should -Be 2
        $runs[0].Datum | Should -Be '2026-05-10 14:00'
        $runs[1].Datum | Should -Be '2026-10-01 09:00'
    }

    It 'ordnet Altdaten ohne Geraet.Id über den Computernamen zu und ignoriert abweichende PCs' {
        $entries = @(
            [pscustomobject]@{ Computer = 'LEGACY-PC'; Datum = '2026-03-01 12:00'; GeraetId = ''; Quelle = 'Lauf' },
            [pscustomobject]@{ Computer = 'LEGACY-PC'; Datum = '2026-04-01 12:00'; GeraetId = ''; Quelle = 'Lauf' },
            [pscustomobject]@{ Computer = 'ANDERER-PC'; Datum = '2026-03-15 12:00'; GeraetId = ''; Quelle = 'Lauf' }
        )
        $runs = @(MinibenchTest\Get-DbDeviceRuns -Entries $entries -DeviceId '' -ComputerName 'LEGACY-PC')
        $runs.Count | Should -Be 2
        $runs[0].Datum | Should -Be '2026-03-01 12:00'
        $runs[1].Datum | Should -Be '2026-04-01 12:00'
    }

    It 'schließt Referenzen grundsätzlich aus und mischt sie niemals in Geräteverläufe ein' {
        $devId = 'G-meinpc00000000000000'
        $entries = @(
            [pscustomobject]@{ Computer = 'MEIN-PC'; Datum = '2026-07-01 10:00'; GeraetId = $devId; Quelle = 'Lauf' },
            [pscustomobject]@{ Computer = 'MEIN-PC'; Datum = '2026-07-02 10:00'; GeraetId = $devId; Quelle = 'Referenz_Desktop.json'; Format = 'PC-Diagnose-Referenz' },
            [pscustomobject]@{ Computer = 'MEIN-PC'; Datum = '2026-07-03 10:00'; GeraetId = $devId; Quelle = 'Referenz'; Typ = 'Referenz' },
            [pscustomobject]@{ Computer = 'MEIN-PC'; Datum = '2026-07-04 10:00'; GeraetId = $devId; Path = 'C:\Minibench\Referenz.json'; Quelle = 'Lauf' },
            [pscustomobject]@{ Computer = 'MEIN-PC'; Datum = '2026-08-01 10:00'; GeraetId = $devId; Quelle = 'Lauf' }
        )
        $runs = @(MinibenchTest\Get-DbDeviceRuns -Entries $entries -DeviceId $devId -ComputerName 'MEIN-PC')
        $runs.Count | Should -Be 2
        $runs[0].Datum | Should -Be '2026-07-01 10:00'
        $runs[1].Datum | Should -Be '2026-08-01 10:00'
    }

    It 'sortiert die Läufe chronologisch aufsteigend' {
        $devId = 'G-sortierung123456789'
        $entries = @(
            [pscustomobject]@{ Computer = 'TEST'; Datum = '2026-10-15 10:00'; GeraetId = $devId; Quelle = 'Lauf' },
            [pscustomobject]@{ Computer = 'TEST'; Datum = '2026-01-05 08:00'; GeraetId = $devId; Quelle = 'Lauf' },
            [pscustomobject]@{ Computer = 'TEST'; Datum = '2026-06-20 18:00'; GeraetId = $devId; Quelle = 'Lauf' }
        )
        $runs = @(MinibenchTest\Get-DbDeviceRuns -Entries $entries -DeviceId $devId -ComputerName 'TEST')
        $runs.Count | Should -Be 3
        $runs[0].Datum | Should -Be '2026-01-05 08:00'
        $runs[1].Datum | Should -Be '2026-06-20 18:00'
        $runs[2].Datum | Should -Be '2026-10-15 10:00'
    }
}

    It 'Test-EntryIsNotebook erkennt Mobilgeräte an Akku oder Modellname' {
        $nbAkku = [pscustomobject]@{ Akku = @([pscustomobject]@{ DesignmWh = 50000; VollmWh = 48000 }) }
        (MinibenchTest\Test-EntryIsNotebook $nbAkku) | Should -BeTrue

        $nbName = [pscustomobject]@{ System = 'ASUS ZenBook UX425'; Akku = @() }
        (MinibenchTest\Test-EntryIsNotebook $nbName) | Should -BeTrue

        $dt = [pscustomobject]@{ System = 'Gigabyte B650 GAMING X'; Name = 'TORRENT'; Akku = @() }
        (MinibenchTest\Test-EntryIsNotebook $dt) | Should -BeFalse
    }
    It 'Update-BenchReferenceMedians erzeugt Referenzdateien für alle, Notebooks und Desktops' {
        $db = New-Db
        $dataDir = New-TestDir 'data'
        Set-ModuleVar 'DbDir' $db
        Set-ModuleVar 'DataDir' $dataDir
        $res = MinibenchTest\Update-BenchReferenceMedians -DataDir $dataDir
        $res.Aktualisiert | Should -BeGreaterThan 0
        # ab v4.06 in Referenz_Median.json; Referenz.json gehört der eigenen Referenz aus der Datenbank
        Test-Path (Join-Path $dataDir 'Referenz.json') | Should -BeFalse
        $refJson = Read-DatenpflegeJson (Join-Path $dataDir 'Referenz_Median.json')
        $refJson.Format | Should -Be 'PC-Diagnose-DB/2'
        $refJson.Name | Should -Match 'Median aller Systeme'
        $refJson.Werte.'CPU|ST' | Should -BeGreaterThan 0
        @($refJson.Systeme).Count | Should -BeGreaterThan 0
        ($res.Zeilen -join ' ') | Should -Match 'Referenz_Median\.json: Median aller Systeme aus \d+ System'
    }
    It 'Median aktualisieren lässt die eigene Referenz stehen und verschiebt einen alten Median aus Referenz.json ins Archiv' {
        $null = New-Db
        $dataDir = New-TestDir 'data'
        Set-ModuleVar 'DataDir' $dataDir
        $eigen = '{"Format":"PC-Diagnose-DB/2","Name":"TORRENT","Computer":"TORRENT","Datum":"2026-11-01","Werte":{"CPU|ST":3000}}'
        [IO.File]::WriteAllText((Join-Path $dataDir 'Referenz.json'), $eigen)
        [void](MinibenchTest\Update-BenchReferenceMedians -DataDir $dataDir)
        [IO.File]::ReadAllText((Join-Path $dataDir 'Referenz.json')) | Should -Be $eigen
        [IO.File]::WriteAllText((Join-Path $dataDir 'Referenz.json'), '{"Format":"PC-Diagnose-DB/2","Name":"Median aller Systeme (3 Systeme)","Computer":"Median","Werte":{"CPU|ST":2000}}')
        $res = MinibenchTest\Update-BenchReferenceMedians -DataDir $dataDir
        Test-Path (Join-Path $dataDir 'Referenz.json') | Should -BeFalse
        @(Get-ChildItem (Join-Path $dataDir 'Archiv') -Filter 'Referenz_Median_vor_4.06_*.json').Count | Should -Be 1
        ($res.Zeilen -join ' ') | Should -Match 'Archiv'
    }
    # ab v4.11 (Befund F3): Get-DbEntries reicht Sensoren und Lasttest durch, bis v4.10 entstanden nie Lasttest-Mediane
    It 'Median aktualisieren schreibt Lasttest-Mediane aus Sensoren.Last und aus älteren Lasttest-Feldern' {
        $db = New-TestDir 'db_last'
        [IO.File]::WriteAllText((Join-Path $db 'A_20261101_100000.json'), '{"Format":"PC-Diagnose-DB/2","Name":"A","Computer":"A","Datum":"2026-11-01 10:00","System":"Gigabyte B650","Werte":{"CPU|ST":3000},"Sensoren":{"Last":{"CpuTempMax":70,"CpuWMax":80,"TaktAbfall":2}}}')
        [IO.File]::WriteAllText((Join-Path $db 'B_20261102_100000.json'), '{"Format":"PC-Diagnose-DB/2","Name":"B","Computer":"B","Datum":"2026-11-02 10:00","System":"MSI B550","Werte":{"CPU|ST":3200},"Sensoren":{"Last":{"CpuTempMax":80,"CpuWMax":100,"TaktAbfall":4}}}')
        [IO.File]::WriteAllText((Join-Path $db 'C_20261103_100000.json'), '{"Format":"PC-Diagnose-DB/2","Name":"C","Computer":"C","Datum":"2026-11-03 10:00","System":"ASRock X570","Werte":{"CPU|ST":3100},"Lasttest":{"CpuTempMax":90,"CpuWMax":120}}')
        Set-ModuleVar 'DbDir' $db
        $e = @(MinibenchTest\Get-DbEntries | Where-Object { $_.Computer -eq 'A' })
        $e[0].Sensoren.Last.CpuTempMax | Should -Be 70
        @(MinibenchTest\Get-DbEntries | Where-Object { $_.Computer -eq 'C' })[0].Lasttest.CpuWMax | Should -Be 120
        $dataDir = New-TestDir 'data'
        [void](MinibenchTest\Update-BenchReferenceMedians -DataDir $dataDir)
        $j = Read-DatenpflegeJson (Join-Path $dataDir 'Referenz_Desktop.json')
        $j.Lasttest.CpuTempMax | Should -Be 80
        $j.Lasttest.CpuWMax | Should -Be 100
        $j.Lasttest.TaktAbfall | Should -Be 3
    }
    It 'Median enthält nur gemessene Lasttestwerte (keine Ersatzwerte)' {
        $db = New-TestDir 'db1'
        [IO.File]::WriteAllText((Join-Path $db 'A_20261101_100000.json'), '{"Format":"PC-Diagnose-DB/2","Name":"A","Computer":"A","Datum":"2026-11-01 10:00","System":"Gigabyte B650","Werte":{"CPU|ST":3000}}')
        Set-ModuleVar 'DbDir' $db
        $dataDir = New-TestDir 'data'
        [void](MinibenchTest\Update-BenchReferenceMedians -DataDir $dataDir)
        $j = Read-DatenpflegeJson (Join-Path $dataDir 'Referenz_Desktop.json')
        $j.PSObject.Properties.Name | Should -Not -Contain 'Lasttest'
        (Get-Content -Raw (Join-Path $dataDir 'Referenz_Desktop.json')) | Should -Not -Match 'CpuTempMax'
    }
    It 'gespeicherte Referenz: eigene Referenz vor dem Median der Geräteklasse, alter Median in Referenz.json zählt nicht' {
        $dataDir = New-TestDir 'data'
        Set-ModuleVar 'DataDir' $dataDir
        Set-ModuleVar 'DbDir' (New-TestDir 'leer')
        [IO.File]::WriteAllText((Join-Path $dataDir 'Referenz_Desktop.json'), '{"Format":"PC-Diagnose-DB/2","Name":"Median Desktop-PCs (4 Systeme)","Computer":"Median","Werte":{"CPU|ST":2000}}')
        [IO.File]::WriteAllText((Join-Path $dataDir 'Referenz_Notebook.json'), '{"Format":"PC-Diagnose-DB/2","Name":"Median Notebooks (2 Systeme)","Computer":"Median","Werte":{"CPU|ST":1500}}')
        [IO.File]::WriteAllText((Join-Path $dataDir 'Referenz.json'), '{"Format":"PC-Diagnose-DB/2","Name":"Median aller Systeme (6 Systeme)","Computer":"Median","Werte":{"CPU|ST":1800}}')
        Mock -ModuleName MinibenchTest Test-IsNotebookSystem { $false }
        (MinibenchTest\Get-SavedReference).Name | Should -Match 'Median Desktop-PCs'
        [IO.File]::WriteAllText((Join-Path $dataDir 'Referenz.json'), '{"Format":"PC-Diagnose-DB/2","Name":"TORRENT (Ryzen 5 7600X)","Computer":"TORRENT","Werte":{"CPU|ST":3000}}')
        $r = MinibenchTest\Get-SavedReference
        $r.Name | Should -Be 'TORRENT (Ryzen 5 7600X)'
        $r.Werte['CPU|ST'] | Should -Be 3000
    }
    It 'Import-BenchReference lädt Geräteklassen-Mediane' {
        $null = New-Db
        try {
            & (Get-Module MinibenchTest) { $script:ReferenzDatei = '*median:desktop'; Import-BenchReference }
            $ref = Get-ModuleVar 'Ref'
            $ref.Name | Should -Match 'Desktop-PCs'
        } finally { & (Get-Module MinibenchTest) { $script:ReferenzDatei = '' } }
    }
    It 'überspringt beschädigte JSON-Dateien' {
        $td = New-TestDir 'kaputt'
        [IO.File]::WriteAllText((Join-Path $td 'ok.json'), '{"Format":"PC-Diagnose-DB/2","Computer":"TEST-OK","Datum":"2026-10-05","Werte":{"CPU|ST":150}}')
        [IO.File]::WriteAllText((Join-Path $td 'bad.json'), '{"Format": "PC-Diagnose-DB/2", KORRUPT!')
        [IO.File]::WriteAllText((Join-Path $td 'leer.json'), '')
        Set-ModuleVar 'DbDir' $td
        $entries = @(MinibenchTest\Get-DbEntries)
        $entries.Count | Should -Be 1
        $entries[0].Computer | Should -Be 'TEST-OK'
    }
}

Describe 'Schreiben im Format 2' {
    It 'schreibt Format, Geräteidentität und Kernfelder' {
        $d = New-Db
        Set-Device 'G-44444444444444444444'
        $f = & (Get-Module MinibenchTest) { Save-DbEntry -Sorted @() -NK 0 -NW 1 -NI 2 }
        $f | Should -Exist
        $j = Get-Content $f -Raw -Encoding UTF8 | ConvertFrom-Json
        $j.Format | Should -Be 'PC-Diagnose-DB/2'
        $j.Geraet.Id | Should -Be 'G-44444444444444444444'
        $j.Geraet.Guete | Should -Be 'hoch'
        $j.Befunde.Warnungen | Should -Be 1
        @(MinibenchTest\Get-DbEntries).Count | Should -Be 4
    }
    It 'schreibt den Vergleich mit der Referenz als optionales Feld, ohne Referenz fehlt es (ab v4.08)' {
        $d = New-Db
        Set-Device 'G-44444444444444444444'
        # Kerne und Threads aus dem Text und WMI als Attrappe, damit der Eintrag auf jedem System gleich entsteht
        Mock -ModuleName MinibenchTest Get-CimInstance { }
        & (Get-Module MinibenchTest) {
            $script:Facts['Prozessor'] = 'AMD Ryzen 5 7600X (6 Kerne, 12 Threads)'
            $script:BenchGroupNames = @{ CPU = 'Prozessor'; RAM = 'Arbeitsspeicher'; GPU = 'Grafik'; Laufwerke = 'Laufwerke' }; $script:BenchHead = @{}
            $script:Ref = @{ Name = 'Median Desktop-PCs (7 Systeme)'; Datum = '2026-11-10'; Quelle = 'Referenz_Desktop.json'; Werte = @{ 'CPU|MT' = 30000.0 }; Herkunft = @{} }
            $script:BenchResults = @(
                [pscustomobject]@{ Gruppe = 'CPU'; Key = 'CPU|MT'; RefKey = 'CPU|MT'; Wert = 32433.0; RefPct = 108; Status = 'OK' }
                [pscustomobject]@{ Gruppe = 'RAM'; Key = 'RAM|Lesen'; RefKey = 'RAM|Lesen'; Wert = 61.2; RefPct = 174; Status = 'OK' })
        }
        try {
            $f = & (Get-Module MinibenchTest) { Save-DbEntry -Sorted @([pscustomobject]@{ Stufe = 'WARNUNG'; Bereich = 'RAM'; Befund = 'XMP inaktiv' }) -NK 0 -NW 1 -NI 0 }
            $f | Should -Exist
            $j = Get-Content $f -Raw -Encoding UTF8 | ConvertFrom-Json
            $j.Format | Should -Be 'PC-Diagnose-DB/2' -Because 'das Feld ist optional, das Format bleibt'
            $j.Vergleich.Referenz | Should -Be 'Median Desktop-PCs (7 Systeme)'
            $j.Vergleich.Gruppen.CPU | Should -Be 108
            $j.Vergleich.Gruppen.RAM | Should -Be 174
            $j.Vergleich.Gruppen.PSObject.Properties.Name | Should -Not -Contain 'GPU'
            $j.Befunde.Liste | Should -Contain '[WARNUNG] RAM: XMP inaktiv'
            # ohne Referenz: kein Feld, der Eintrag bleibt lesbar wie ein Lauf vor 4.08
            Start-Sleep -Milliseconds 1100
            $f2 = & (Get-Module MinibenchTest) { $script:Ref = @{ Name = ''; Datum = ''; Quelle = ''; Werte = @{}; Herkunft = @{} }; Save-DbEntry -Sorted @() -NK 0 -NW 0 -NI 0 }
            $j2 = Get-Content $f2 -Raw -Encoding UTF8 | ConvertFrom-Json
            $j2.PSObject.Properties.Name | Should -Not -Contain 'Vergleich'
            @(MinibenchTest\Get-DbEntries).Count | Should -Be 5 -Because 'Einträge mit und ohne das neue Feld stehen nebeneinander'
        } finally {
            & (Get-Module MinibenchTest) { $script:Facts['Prozessor'] = 'AMD Ryzen 5 7600X'; $script:BenchResults = @(); $script:Ref = $null }
        }
    }
    It 'schreibt nichts mit -KeineDatenbank' {
        $null = New-Db
        & (Get-Module MinibenchTest) { $script:KeineDatenbank = $true; try { Save-DbEntry -Sorted @() -NK 0 -NW 0 -NI 0 } finally { $script:KeineDatenbank = $false } } | Should -BeNullOrEmpty
    }
    # ab v4.11 (Befund A9): Buildnummer und BIOS-Version als optionale Felder aus den Angaben des Laufs
    It 'schreibt Hardware.WinBuild und Hardware.BiosVersion, wenn der Lauf sie kennt, sonst fehlen sie' {
        $null = New-Db
        Set-Device 'G-44444444444444444444'
        Mock -ModuleName MinibenchTest Get-CimInstance { }
        & (Get-Module MinibenchTest) {
            $script:Facts['Betriebssystem'] = 'Microsoft Windows 11 Pro 24H2 (Build 26100.4351)'
            $script:Facts['BIOS/UEFI'] = 'F.32 vom 14.03.2025'
        }
        try {
            $f = & (Get-Module MinibenchTest) { Save-DbEntry -Sorted @() -NK 0 -NW 0 -NI 0 }
            $j = Get-Content $f -Raw -Encoding UTF8 | ConvertFrom-Json
            $j.Format | Should -Be 'PC-Diagnose-DB/2'
            $j.Hardware.WinBuild | Should -Be '26100'
            $j.Hardware.WinBuild | Should -BeOfType [string]
            $j.Hardware.BiosVersion | Should -Be 'F.32'
            Start-Sleep -Milliseconds 1100
            & (Get-Module MinibenchTest) { $script:Facts['Betriebssystem'] = 'Windows 11'; $script:Facts.Remove('BIOS/UEFI') }
            $f2 = & (Get-Module MinibenchTest) { Save-DbEntry -Sorted @() -NK 0 -NW 0 -NI 0 }
            $j2 = Get-Content $f2 -Raw -Encoding UTF8 | ConvertFrom-Json
            $j2.Hardware.PSObject.Properties.Name | Should -Not -Contain 'WinBuild'
            $j2.Hardware.PSObject.Properties.Name | Should -Not -Contain 'BiosVersion'
        } finally {
            & (Get-Module MinibenchTest) { $script:Facts['Betriebssystem'] = 'Windows 11'; $script:Facts.Remove('BIOS/UEFI') }
        }
    }
}

Describe 'Referenzsysteme und eingebettete Referenzen' {
    BeforeAll {
        $refDir = Join-Path $global:MinibenchSrcRoot 'Daten/Referenzen'
        $refFiles = @(Get-ChildItem -LiteralPath $refDir -Filter '*.json')
    }
    It 'die mitgelieferten Referenzen sind anonyme Datensätze im Format 2' {
        $refFiles.Count | Should -BeGreaterOrEqual 5
        foreach ($f in $refFiles) {
            $o = [IO.File]::ReadAllText($f.FullName, [Text.Encoding]::UTF8) | ConvertFrom-Json
            $o.Format | Should -Be 'PC-Diagnose-DB/2' -Because $f.Name
            foreach ($k in 'Name', 'Computer', 'Datum', 'Hardware', 'Werte') { $o.$k | Should -Not -BeNullOrEmpty -Because ('{0}: {1}' -f $f.Name, $k) }
            ($o.Computer -match 'Referenz' -or $o.Name -match 'Referenz') | Should -BeTrue -Because $f.Name
        }
    }
    It 'alle mitgelieferten Referenzen enthalten Kerne und Threads in Hardware' {
        foreach ($f in $refFiles) {
            $o = [IO.File]::ReadAllText($f.FullName, [Text.Encoding]::UTF8) | ConvertFrom-Json
            $o.Hardware.Kerne | Should -BeGreaterThan 0 -Because ('{0}: Hardware.Kerne' -f $f.Name)
            $o.Hardware.Threads | Should -BeGreaterThan 0 -Because ('{0}: Hardware.Threads' -f $f.Name)
            $o.Hardware.Threads | Should -BeGreaterOrEqual $o.Hardware.Kerne -Because ('{0}: Threads >= Kerne' -f $f.Name)
        }
    }
    It 'die eingebetteten Referenzen entsprechen den Dateien in src/Daten/Referenzen' {
        $refs = Get-ModuleVar 'EmbeddedReferences'
        @($refs.Keys | Sort-Object) | Should -Be @($refFiles | ForEach-Object { $_.Name } | Sort-Object)
        foreach ($f in $refFiles) {
            $a = $refs[$f.Name] | ConvertFrom-Json
            $b = [IO.File]::ReadAllText($f.FullName, [Text.Encoding]::UTF8) | ConvertFrom-Json
            ($a | ConvertTo-Json -Depth 8 -Compress) | Should -Be ($b | ConvertTo-Json -Depth 8 -Compress) -Because $f.Name
        }
    }
    It 'der Zusammenbau übernimmt Referenzdateien in Kern\Referenzen_Eingebettet.ps1 (UTF-8 mit BOM)' {
        $src = New-TestDir 'src'
        New-Item -ItemType Directory -Path (Join-Path $src 'Daten/Referenzen'), (Join-Path $src 'Kern') -Force | Out-Null
        [IO.File]::WriteAllText((Join-Path $src 'Daten/Referenzen/Neu.json'), '{ "Format": "PC-Diagnose-DB/2", "Name": "Referenz: Neu", "Werte": { "CPU|MT": 1234 } }')
        Update-EmbeddedReferences $src
        $f = Join-Path $src 'Kern/Referenzen_Eingebettet.ps1'
        $f | Should -Exist
        $bytes = [IO.File]::ReadAllBytes($f)
        ($bytes[0] -eq 0xEF -and $bytes[1] -eq 0xBB -and $bytes[2] -eq 0xBF) | Should -BeTrue
        $m = New-Module -ScriptBlock ([scriptblock]::Create([IO.File]::ReadAllText($f, [Text.Encoding]::UTF8)))
        $refs = & $m { $script:EmbeddedReferences }
        @($refs.Keys) | Should -Be @('Neu.json')
        ($refs['Neu.json'] | ConvertFrom-Json).Werte.'CPU|MT' | Should -Be 1234
    }
    It 'die eingebetteten Referenzen stehen im Bauplan vor dem Datenordner (der sie beim Start entpackt)' {
        $plan = @((Get-MinibenchBuild).Teile)
        [array]::IndexOf($plan, 'Kern\Referenzen_Eingebettet.ps1') | Should -BeGreaterOrEqual 0
        [array]::IndexOf($plan, 'Kern\Referenzen_Eingebettet.ps1') | Should -BeLessThan ([array]::IndexOf($plan, 'Kern\Datenordner.ps1'))
    }
    It 'Initialize-DbDir entpackt die eingebetteten Referenzen in eine neue Datenbank' {
        $d = Join-Path (New-TestDir 'db') 'Datenbank'
        Set-ModuleVar 'DbDir' $d
        MinibenchTest\Initialize-DbDir
        $d | Should -Exist
        @(Get-ChildItem -LiteralPath $d -Filter '*.json').Count | Should -Be (Get-ModuleVar 'EmbeddedReferences').Count
    }
    It 'Initialize-DbDir lässt eine vorhandene Datenbank unverändert' {
        $d = New-TestDir 'db'
        [IO.File]::WriteAllText((Join-Path $d 'PC1_20261001_100000.json'), '{ "Format": "PC-Diagnose-DB/2" }')
        Set-ModuleVar 'DbDir' $d
        MinibenchTest\Initialize-DbDir
        @(Get-ChildItem -LiteralPath $d -Filter '*.json').Count | Should -Be 1
    }
    # ab v4.11: Bauform als Attrappe, bis v4.10 hing der Test an der echten Bauform und scheiterte auf Notebooks
    It 'ohne gespeicherte Referenz gilt auf einem Desktop-PC der Desktop-Median als Standard' {
        Mock -ModuleName MinibenchTest Test-IsNotebookSystem { $false }
        Set-ModuleVar 'DataDir' ''
        Set-ModuleVar 'DbDir' (New-TestDir 'leer')
        $ref = MinibenchTest\Get-SavedReference
        $ref | Should -Not -BeNullOrEmpty
        $ref.Name | Should -Match 'Median Desktop-PCs'
        $ref.Quelle | Should -Match 'Eingebettet'
        $ref.Werte.Count | Should -BeGreaterThan 0
    }
    It 'ohne gespeicherte Referenz gilt auf einem Notebook die eingebettete Notebook-Referenz' {
        Mock -ModuleName MinibenchTest Test-IsNotebookSystem { $true }
        Set-ModuleVar 'DataDir' ''
        Set-ModuleVar 'DbDir' (New-TestDir 'leer')
        $ref = MinibenchTest\Get-SavedReference
        $ref | Should -Not -BeNullOrEmpty
        $ref.Name | Should -Match 'Notebook'
        $ref.Quelle | Should -Be 'Eingebettet (Notebook_Standard.json)'
        $ref.Werte.Count | Should -BeGreaterThan 0
    }
    It 'die Oberfläche (JavaScriptSerializer) liest alle Referenzdateien' {
        if (-not (Test-IstWindows)) { Set-ItResult -Skipped -Because 'JavaScriptSerializer (System.Web.Extensions) gibt es nur unter Windows'; return }
        # eigener Prozess: System.Web.Extensions wird nicht in die Testsitzung geladen
        $ps1 = Join-Path (New-TestDir 'js') 'Lesen.ps1'
        $code = @'
param([string]$Dir)
Add-Type -AssemblyName System.Web.Extensions
$js = New-Object System.Web.Script.Serialization.JavaScriptSerializer
$js.MaxJsonLength = [int]::MaxValue
foreach ($f in @(Get-ChildItem -LiteralPath $Dir -Filter '*.json')) {
    try {
        $d = $js.DeserializeObject([IO.File]::ReadAllText($f.FullName, [Text.Encoding]::UTF8))
        $miss = @(foreach ($k in 'Format', 'Name', 'Computer', 'Datum', 'Hardware', 'Werte') { if (-not $d[$k]) { $k } })
        if ($miss.Count) { 'FEHL|' + $f.Name + '|fehlt: ' + ($miss -join ', ') }
        elseif ($d['Format'] -ne 'PC-Diagnose-DB/2') { 'FEHL|' + $f.Name + '|Format ' + $d['Format'] }
        else { 'OK|' + $f.Name }
    } catch { 'FEHL|' + $f.Name + '|' + $_.Exception.Message }
}
'@
        [IO.File]::WriteAllText($ps1, $code, (New-Object Text.UTF8Encoding($true)))
        $out = @(& powershell.exe -NoProfile -ExecutionPolicy Bypass -File $ps1 -Dir $refDir 2>&1 | ForEach-Object { [string]$_ })
        @($out | Where-Object { $_ -like 'OK|*' }).Count | Should -Be $refFiles.Count -Because ($out -join '; ')
    }
}

Describe 'Datenordner und Netzwerk.json' {
    BeforeAll {
        # Netzwerk.json des Rechners (Dokumente, AppData) und Ordner außerhalb von TestDrive bleiben unsichtbar, net.exe läuft nie
        function Use-NurTestDrive {
            $script:NurTestDrive = [string]$TestDrive
            # Vorgabe: echter Test-Path (Pester 6 fällt ohne passenden Filter nicht mehr auf den echten Befehl zurück)
            Mock -ModuleName MinibenchTest Test-Path {
                $a = @{}
                if ($LiteralPath) { $a.LiteralPath = $LiteralPath } else { $a.Path = $Path }
                if ($PathType) { $a.PathType = $PathType }
                Microsoft.PowerShell.Management\Test-Path @a
            }
            Mock -ModuleName MinibenchTest Test-Path { $false } -ParameterFilter { $p = $(if ($LiteralPath) { [string]$LiteralPath } else { [string]$Path }); -not $p.StartsWith($script:NurTestDrive) }
            Mock -ModuleName MinibenchTest net.exe { }
        }
        function New-AppDir([string]$NasPfad = '', [string]$Schluessel = 'NasPfad') {
            $app = New-TestDir 'app'
            if ($NasPfad) {
                $md = Join-Path $app 'Minibench-Daten'
                New-Item -ItemType Directory -Path $md | Out-Null
                [IO.File]::WriteAllText((Join-Path $md 'Netzwerk.json'), (@{ $Schluessel = $NasPfad } | ConvertTo-Json))
            }
            return $app
        }
    }
    It 'erkennt UNC-Pfade als Netzwerkpfad' {
        MinibenchTest\Test-IsNetworkPath '\\server\share' | Should -BeTrue
        MinibenchTest\Test-IsNetworkPath '\\server\share\Minibench' | Should -BeTrue
        MinibenchTest\Test-IsNetworkPath ([string]$TestDrive) | Should -BeFalse
        MinibenchTest\Test-IsNetworkPath '' | Should -BeFalse
    }
    It 'ohne Netzwerk.json liegt der Datenordner neben dem Programm' {
        Use-NurTestDrive
        $app = New-AppDir
        MinibenchTest\Resolve-DataDir -AppDir $app | Should -Be (Join-Path $app 'Minibench-Daten')
        Join-Path $app 'Minibench-Daten' | Should -Exist
    }
    # ab v3.54: das NAS ist nur noch Spiegel (Kern\Ablage.ps1); der Start fasst es nie an, auch wenn es erreichbar wäre
    It 'mit Netzwerk.json (Schlüssel <Schluessel>) bleibt der Datenordner lokal, das NAS wird beim Start nicht berührt' -ForEach @(
        @{ Schluessel = 'NasPfad' }, @{ Schluessel = 'NetzwerkPfad' }
    ) {
        Use-NurTestDrive
        $nas = Join-Path (New-TestDir 'nas') 'Minibench'
        New-Item -ItemType Directory -Path $nas | Out-Null
        $app = New-AppDir -NasPfad $nas -Schluessel $Schluessel
        MinibenchTest\Resolve-DataDir -AppDir $app | Should -Be (Join-Path $app 'Minibench-Daten')
        Should -Invoke -ModuleName MinibenchTest net.exe -Times 0 -Exactly
        Should -Invoke -ModuleName MinibenchTest Test-Path -Times 0 -Exactly -ParameterFilter { ([string]$LiteralPath + [string]$Path).StartsWith($nas) }
    }
    It 'ein nicht erreichbares NAS in Netzwerk.json verzögert den Start nicht' {
        Use-NurTestDrive
        $app = New-AppDir -NasPfad '\\nicht-da.invalid\freigabe\Minibench'
        $sw = [Diagnostics.Stopwatch]::StartNew()
        MinibenchTest\Resolve-DataDir -AppDir $app | Should -Be (Join-Path $app 'Minibench-Daten')
        $sw.Elapsed.TotalSeconds | Should -BeLessThan 5
        Should -Invoke -ModuleName MinibenchTest net.exe -Times 0 -Exactly
    }
    It 'übernimmt den Ordner PC-Diagnose-Daten einer früheren Version' {
        Use-NurTestDrive
        $app = New-AppDir
        $old = Join-Path $app 'PC-Diagnose-Daten'
        New-Item -ItemType Directory -Path (Join-Path $old 'Datenbank') -Force | Out-Null
        [IO.File]::WriteAllText((Join-Path $old 'Datenbank/PC1.json'), '{}')
        MinibenchTest\Resolve-DataDir -AppDir $app | Should -Be (Join-Path $app 'Minibench-Daten')
        Join-Path $app 'Minibench-Daten/Datenbank/PC1.json' | Should -Exist
        $old | Should -Not -Exist
    }
    It 'fällt bei schreibgeschütztem Speicherort auf Dokumente zurück und merkt sich das' {
        $docs = [Environment]::GetFolderPath('MyDocuments')
        if (-not $docs) { Set-ItResult -Skipped -Because 'kein Ordner Dokumente auf diesem System'; return }
        Use-NurTestDrive
        $ziel = Join-Path $docs 'Leos Minibench'
        $script:DokZiel = $ziel
        Mock -ModuleName MinibenchTest Test-WritableDir { [string]$Dir -eq $script:DokZiel }
        Set-ModuleVar 'DataDirFallback' $false
        try {
            MinibenchTest\Resolve-DataDir -AppDir (New-AppDir) | Should -Be $ziel
            Get-ModuleVar 'DataDirFallback' | Should -BeTrue
        } finally { Set-ModuleVar 'DataDirFallback' $false }
    }
    It 'Datenbank, Berichte, Werkzeuge, Cache und Laufzeit liegen alle im Datenordner auf dem Stick' {
        # die Zuweisungen am Ende von Kern\Datenordner.ps1, so wie sie beim Start laufen
        $zeilen = @((Get-PartText 'Kern\Datenordner.ps1') -split "`r`n" | Where-Object { $_ -match '^\$script:(DataDirFallback|DataDir|LocalDataDir|ReportDir|DbDir|ToolsDir|CacheDir|CpDir)\s*=' })
        $zeilen.Count | Should -Be 8
        $lokal = New-TestDir 'daten'
        $script:FakeLokal = $lokal
        Mock -ModuleName MinibenchTest Resolve-DataDir { $script:FakeLokal }
        try {
            & (Get-Module MinibenchTest) ([scriptblock]::Create($zeilen -join "`n"))
            Get-ModuleVar 'DataDir' | Should -Be $lokal
            Get-ModuleVar 'LocalDataDir' | Should -Be $lokal
            Get-ModuleVar 'DbDir' | Should -Be (Join-Path $lokal 'Datenbank')
            Get-ModuleVar 'ReportDir' | Should -Be (Join-Path $lokal 'Berichte')
            Get-ModuleVar 'ToolsDir' | Should -Be (Join-Path $lokal 'Tools')
            Get-ModuleVar 'CacheDir' | Should -Be (Join-Path $lokal 'Cache')
            Get-ModuleVar 'CpDir' | Should -Be (Join-Path (Join-Path $lokal 'Laufzeit') $env:COMPUTERNAME)
        } finally {
            & (Get-Module MinibenchTest) { $script:DataDir = ''; $script:DbDir = ''; $script:LocalDataDir = ''; $script:CpDir = ''; $script:DataDirFallback = $false }
        }
    }
    It 'Kern\Datenordner.ps1 liest Netzwerk.json nicht mehr und ruft kein net use' {
        $t = Get-PartText 'Kern\Datenordner.ps1'
        $code = (($t -split "`r`n") | Where-Object { $_ -notmatch '^\s*#' }) -join "`n"
        $code | Should -Not -Match 'Netzwerk\.json'
        $code | Should -Not -Match 'net(\.exe)?\s+use'
    }
}

Describe 'Datenpflege und Archivierung' {
    BeforeAll {
        function New-Entry([string]$Dir, [string]$Name, [string]$Version, [string]$Module, $Werte = @{}, [string]$Lasttest = '', [string]$Ordner = '') {
            $o = [ordered]@{ Format = 'PC-Diagnose-DB/2'; Name = $Name; Computer = ($Name -split '_')[0]; Datum = '2026-10-01 10:00'; Version = $Version; Module = $Module; Werte = $Werte; Lasttest = $Lasttest; Ordner = $Ordner }
            [IO.File]::WriteAllText((Join-Path $Dir ($Name + '.json')), ($o | ConvertTo-Json -Depth 4), [Text.Encoding]::UTF8)
        }
        function New-Report([string]$Root, [string]$Name, [string]$Version = '2.67', [string]$Module = 'Benchmark (CPU)', [switch]$Teilweise, [switch]$Leer) {
            $d = Join-Path $Root $Name; New-Item -ItemType Directory $d -Force | Out-Null
            if ($Leer) { return $d }
            if ($Teilweise) { [IO.File]::WriteAllText((Join-Path $d 'Diagnosebericht_teilweise.txt'), 'teilweise'); return $d }
            [IO.File]::WriteAllText((Join-Path $d 'Diagnosebericht.txt'), ("####`r`n  LEOS MINIBENCH: DIAGNOSEBERICHT   PC   v{0}`r`n####`r`n  Erstellt     : heute`r`n  Module       : {1}`r`n" -f $Version, $Module), [Text.Encoding]::UTF8)
            return $d
        }
        # leerer Datenordner mit Datenbank, Berichten und Laufzeit
        function New-Leer {
            $root = New-TestDir 'daten'
            foreach ($d in 'Datenbank', 'Berichte', 'Cache', 'Laufzeit') { New-Item -ItemType Directory (Join-Path $root $d) -Force | Out-Null }
            return $root
        }
        function Set-Alter([string]$Pfad, [double]$Stunden) { (Get-Item -LiteralPath $Pfad -Force).LastWriteTime = (Get-Date).AddHours(-$Stunden) }
        function New-Fall {
            $root = New-TestDir 'fall'
            $db = Join-Path $root 'Datenbank'; $rep = Join-Path $root 'Berichte'; $vgl = Join-Path $rep 'Vergleiche'
            foreach ($d in $db, $rep, $vgl, (Join-Path $root 'Cache'), (Join-Path $root 'Laufzeit/PC1'), (Join-Path $root 'Laufzeit/PC2')) { New-Item -ItemType Directory $d -Force | Out-Null }
            # vor v2.67: Benchmark 2.6 und Import 1.8 bleiben (Rechenwerk unverändert), Lasttest 2.66 geht, reine Diagnose 2.4 bleibt
            New-Entry $db 'PC1_20261002_125328' '2.6' 'Diagnose (vollständig) + Benchmark (CPU)' @{ 'CPU|MT' = 33704 } '' 'Berichte\PC1_20261002_1225'; New-Report $rep 'PC1_20261002_1225' '2.6' | Out-Null
            New-Entry $db 'LIZZZ_20260930_161500' '1.8' 'Import' @{ 'CPU|MT' = 28286 }
            New-Entry $db 'PC1_20261003_133426' '2.66' 'Lasttest (CPU 2 Min.)' @{} 'Dauer 00:00:34 (vorzeitig beendet), Prozessor OK' 'Berichte\PC1_20261003_1332'; New-Report $rep 'PC1_20261003_1332' '2.66' 'Lasttest (CPU 2 Min.)' | Out-Null
            New-Entry $db 'PC2_20261002_090000' '2.4' 'Diagnose (vollständig)' @{} '' 'Berichte\PC2_20261002_0900'; New-Report $rep 'PC2_20261002_0900' '2.4' 'Diagnose (vollständig)' | Out-Null
            # ab v2.67: vollständig (bleibt), kurz (Lasttest nach 20 s von Hand beendet), ohne Messergebnis, Funktionstest
            New-Entry $db 'PC1_20261003_142535' '2.67' 'Benchmark (CPU)' @{ 'CPU|MT' = 44540 } '' 'Berichte\PC1_20261003_1421'; New-Report $rep 'PC1_20261003_1421' | Out-Null
            New-Entry $db 'PC1_20261003_150000' '2.7' 'Lasttest (CPU 2 Min.)' @{} 'Dauer 00:00:20 (vorzeitig beendet), Prozessor OK' 'Berichte\PC1_20261003_1459'; New-Report $rep 'PC1_20261003_1459' '2.7' 'Lasttest (CPU 2 Min.)' | Out-Null
            New-Entry $db 'PC1_20261003_151000' '2.7' 'Lasttest (CPU 2 Min.)' @{} 'Dauer 00:01:50 (vorzeitig beendet), Prozessor OK'
            New-Entry $db 'PC1_20261003_152000' '2.7' 'Lasttest (CPU 2 Min.)' @{} 'Dauer 00:00:40 (abgebrochen: CPU 100 °C), Prozessor Warnung'
            New-Entry $db 'PC1_20261003_153000' '2.7' 'Lasttest (Disk 10 Min.)' @{} ''
            New-Entry $db 'PC1_20261003_154000' '2.7' 'Diagnose (Funktionstest)' @{} ''
            # Berichtsordner: abgebrochen, leer, alter Lauf ohne Datenbankeintrag, laufender Lauf (Absturzanalyse ausstehend)
            New-Report $rep 'PC1_20261003_1413' -Teilweise | Out-Null
            New-Report $rep 'PC1_20261002_1302' -Leer | Out-Null
            New-Report $rep 'PC3_20261001_1808' '2.3' 'Diagnose (vollständig) + Lasttest (CPU 5 Min.)' | Out-Null
            New-Report $rep 'PC3_20261001_1700' '2.3' 'Diagnose (vollständig) + Benchmark (CPU)' | Out-Null
            $busy = New-Report $rep 'PC1_20261003_1600' -Teilweise
            [IO.File]::WriteAllText((Join-Path $root 'Laufzeit/PC1/laufend.json'), (@{ OutputDir = $busy; Version = '2.7' } | ConvertTo-Json))
            # Vergleiche: mit alter Quelle, mit aktuellen Quellen
            [IO.File]::WriteAllText((Join-Path $vgl 'Vergleich_alt.html'), '<html><footer>Leos Minibench 2.65. Quellen: PC1_20261002_125328.json, LIZZZ_20260930_161500.json</footer></html>')
            [IO.File]::WriteAllText((Join-Path $vgl 'Vergleich_last.html'), '<html><footer>Leos Minibench 2.66. Quellen: PC1_20261003_133426.json, LIZZZ_20260930_161500.json</footer></html>')
            [IO.File]::WriteAllText((Join-Path $vgl 'Vergleich_neu.html'), '<html><footer>Leos Minibench 2.7. Quellen: PC1_20261003_142535.json, PC2_20261002_090000.json</footer></html>')
            [IO.File]::WriteAllText((Join-Path $root 'Referenz.json'), (@{ Name = 'TORRENT'; Version = '2.6'; Werte = @{ 'CPU|MT' = 38439 } } | ConvertTo-Json))
            # Cache: zwei Übersetzungen derselben Oberfläche, Reste der Live-Ansicht
            $c1 = Join-Path $root 'Cache/LeosMinibench-Grafik-aaaaaaaaaaaa.dll'; $c2 = Join-Path $root 'Cache/LeosMinibench-Grafik-bbbbbbbbbbbb.dll'
            [IO.File]::WriteAllText($c1, 'alt'); [IO.File]::WriteAllText($c2, 'neu'); Set-Alter $c1 24
            $so = Join-Path $root 'Laufzeit/PC2/sensor.stop'; [IO.File]::WriteAllText($so, '1'); Set-Alter $so 24
            # smartmontools: nur smartctl.exe und drivedb.h werden gebraucht
            $sm = Join-Path $root 'Tools/smartmontools/bin'; New-Item -ItemType Directory $sm -Force | Out-Null
            foreach ($n in 'smartctl.exe', 'drivedb.h', 'smartd.exe', 'runcmdu.exe') { [IO.File]::WriteAllText((Join-Path $sm $n), 'x') }
            return $root
        }
    }
    It 'Versionsnummern als Dezimalzahl: 2.7 liegt nach 2.67' {
        MinibenchTest\ConvertTo-VersionNumber '2.7' | Should -BeGreaterThan (MinibenchTest\ConvertTo-VersionNumber '2.67')
        MinibenchTest\ConvertTo-VersionNumber 'v2.65' | Should -Be 2.65
        MinibenchTest\ConvertTo-VersionNumber '1.x' | Should -Be 1
        MinibenchTest\Test-MessreiheAktuell '2.67' | Should -BeTrue
        MinibenchTest\Test-MessreiheAktuell '2.66' | Should -BeFalse
        MinibenchTest\Test-MessreiheAktuell '3.0' | Should -BeTrue
    }
    It 'Plan: ordnet Lasttests vor v2.67, unvollständige und kurze Läufe richtig ein und lässt den Rest' {
        $root = New-Fall
        $r = MinibenchTest\Invoke-Datenpflege -DataDir $root -NurPlan
        $p = $r.Zeilen -join "`n"
        $p | Should -Match 'Datenbank[\\/]PC1_20261003_133426\.json -> Lasttest_vor_v2\.67[\\/]Datenbank: Lasttest aus v2\.66'
        $p | Should -Match 'Berichte[\\/]PC1_20261003_1332 -> Lasttest_vor_v2\.67[\\/]Berichte'
        $p | Should -Match 'PC1_20261003_150000\.json -> Kurz[\\/]Datenbank: Lasttest nach 20 s von Hand beendet'
        $p | Should -Match 'Berichte[\\/]PC1_20261003_1459 -> Kurz[\\/]Berichte'
        $p | Should -Match 'PC1_20261003_153000\.json -> Kurz[\\/]Datenbank: Prüfung ohne Messergebnis'
        $p | Should -Match 'PC1_20261003_154000\.json -> Kurz[\\/]Datenbank: Funktionstest'
        $p | Should -Match 'Berichte[\\/]PC1_20261003_1413 -> Unvollstaendig[\\/]Berichte: Prüfung ohne Bericht'
        $p | Should -Match 'Berichte[\\/]PC1_20261002_1302 -> Unvollstaendig[\\/]Berichte: leerer Berichtsordner'
        $p | Should -Match 'Berichte[\\/]PC3_20261001_1808 -> Lasttest_vor_v2\.67[\\/]Berichte: Lasttest aus v2\.3'
        $p | Should -Match 'Vergleich_last\.html -> Lasttest_vor_v2\.67[\\/]Vergleiche: Systemvergleich mit Prüfungen, die ins Archiv gehen \(PC1_20261003_133426\.json\)'
        foreach ($keep in 'PC2_20261002_090000', 'PC1_20261003_142535', 'PC1_20261003_151000', 'PC1_20261003_152000', 'PC1_20261003_1600', 'Vergleich_neu', 'Vergleich_alt', 'PC1_20261003_1421', 'PC2_20261002_0900', 'PC1_20261002_125328', 'PC1_20261002_1225', 'LIZZZ_20260930_161500', 'PC3_20261001_1700', 'Referenz') { $p | Should -Not -Match $keep -Because $keep }
        $r.Verschoben | Should -Be 0
        Join-Path $root 'Datenbank/PC1_20261002_125328.json' | Should -Exist
        Join-Path $root 'Referenz.json' | Should -Exist
        $r.Kurz | Should -Match 'würden ins Archiv verschoben$'
    }
    It 'verschiebt ins Archiv, protokolliert und räumt Cache und Live-Reste auf; ein zweiter Lauf findet nichts mehr' {
        $root = New-Fall
        $r = MinibenchTest\Invoke-Datenpflege -DataDir $root
        $r.Fehler | Should -Be 0
        $r.Verschoben | Should -Be 12
        $a = Join-Path $root 'Archiv'
        Join-Path $root 'Tools/smartmontools/bin/smartctl.exe' | Should -Exist
        Join-Path $root 'Tools/smartmontools/bin/drivedb.h' | Should -Exist
        Join-Path $root 'Tools/smartmontools/bin/smartd.exe' | Should -Not -Exist
        Join-Path $a 'Werkzeuge_unbenutzt/smartmontools/bin/runcmdu.exe' | Should -Exist
        Join-Path $a 'Lasttest_vor_v2.67/Datenbank/PC1_20261003_133426.json' | Should -Exist
        Join-Path $a 'Lasttest_vor_v2.67/Berichte/PC1_20261003_1332/Diagnosebericht.txt' | Should -Exist
        Join-Path $a 'Lasttest_vor_v2.67/Vergleiche/Vergleich_last.html' | Should -Exist
        Join-Path $a 'Unvollstaendig/Berichte/PC1_20261003_1413/Diagnosebericht_teilweise.txt' | Should -Exist
        Join-Path $a 'Kurz/Datenbank/PC1_20261003_154000.json' | Should -Exist
        Join-Path $root 'Datenbank/PC1_20261003_142535.json' | Should -Exist
        Join-Path $root 'Datenbank/PC2_20261002_090000.json' | Should -Exist
        Join-Path $root 'Berichte/PC1_20261003_1600' | Should -Exist
        Join-Path $root 'Referenz.json' | Should -Exist
        Join-Path $root 'Datenbank/PC1_20261002_125328.json' | Should -Exist
        Join-Path $root 'Datenbank/LIZZZ_20260930_161500.json' | Should -Exist
        Join-Path $root 'Cache/LeosMinibench-Grafik-bbbbbbbbbbbb.dll' | Should -Exist
        Join-Path $root 'Cache/LeosMinibench-Grafik-aaaaaaaaaaaa.dll' | Should -Not -Exist
        Join-Path $root 'Laufzeit/PC2' | Should -Not -Exist
        Join-Path $root 'Laufzeit/PC1/laufend.json' | Should -Exist
        [IO.File]::ReadAllText((Join-Path $a 'Datenpflege.log')) | Should -Match 'Lasttest_vor_v2\.67'
        $r.Kurz | Should -Be '1 Lasttest vor v2.67, 3 kurze Prüfungen, 2 unvollständige Prüfungen, 2 ungenutzte Dateien von smartmontools ins Archiv verschoben'
        $r2 = MinibenchTest\Invoke-Datenpflege -DataDir $root
        $r2.Verschoben | Should -Be 0
        $r2.Kurz | Should -Be 'nichts zu archivieren'
    }
    It 'frische Läufe bleiben beim Start der Oberfläche liegen (Mindestalter), alte Lasttests nicht' {
        $root = New-Fall
        $r = MinibenchTest\Invoke-Datenpflege -DataDir $root -MindestAlterMin 60 -NurPlan
        $p = $r.Zeilen -join "`n"
        $p | Should -Not -Match 'Kurz[\\/]'
        $p | Should -Not -Match 'Unvollstaendig'
        $p | Should -Match 'Lasttest_vor_v2\.67'
    }
    It 'eigenes Archiv (Bauen.cmd) und gleichnamige Ziele werden nicht überschrieben' {
        $root = New-Fall
        $arc = New-TestDir 'arc'
        New-Item -ItemType Directory (Join-Path $arc 'Kurz/Datenbank') -Force | Out-Null
        [IO.File]::WriteAllText((Join-Path $arc 'Kurz/Datenbank/PC1_20261003_154000.json'), 'schon da')
        $r = MinibenchTest\Invoke-Datenpflege -DataDir $root -ArchivDir $arc
        $r.Archiv | Should -Be $arc
        [IO.File]::ReadAllText((Join-Path $arc 'Kurz/Datenbank/PC1_20261003_154000.json')) | Should -Be 'schon da'
        Join-Path $arc 'Kurz/Datenbank/PC1_20261003_154000_2.json' | Should -Exist
        Join-Path $root 'Archiv' | Should -Not -Exist
    }
    It 'ohne Datenordner geschieht nichts' {
        (MinibenchTest\Invoke-Datenpflege -DataDir '').Kurz | Should -Be 'kein Datenordner'
    }
    It 'archiviert beschädigte und leere JSON-Dateien der Datenbank, frische erst nach dem Mindestalter' {
        $root = New-Leer
        $db = Join-Path $root 'Datenbank'
        [IO.File]::WriteAllText((Join-Path $db 'leer.json'), '')
        [IO.File]::WriteAllText((Join-Path $db 'kaputt.json'), '{ "Format": "PC-Diagnose-DB/2", KAPUTT')
        New-Entry $db 'PC1_20261003_142535' '2.7' 'Diagnose (vollständig)' @{}
        (MinibenchTest\Invoke-Datenpflege -DataDir $root -MindestAlterMin 60 -NurPlan).Zeilen.Count | Should -Be 0
        $r = MinibenchTest\Invoke-Datenpflege -DataDir $root
        $r.Verschoben | Should -Be 2
        ($r.Zeilen -join "`n") | Should -Match 'beschädigte oder leere JSON-Datei'
        Join-Path $root 'Archiv/Beschaedigt/Datenbank/leer.json' | Should -Exist
        Join-Path $root 'Archiv/Beschaedigt/Datenbank/kaputt.json' | Should -Exist
        Join-Path $db 'PC1_20261003_142535.json' | Should -Exist
    }
    It 'archiviert Datenbankeinträge, deren Berichtsordner fehlt' {
        $root = New-Leer
        $db = Join-Path $root 'Datenbank'; $rep = Join-Path $root 'Berichte'
        New-Entry $db 'PC1_20261003_100000' '2.7' 'Diagnose (vollständig)' @{} '' 'Berichte\PC1_20261003_1000'
        New-Entry $db 'PC1_20261003_110000' '2.7' 'Diagnose (vollständig)' @{} '' 'Berichte\PC1_20261003_1100'; New-Report $rep 'PC1_20261003_1100' '2.7' 'Diagnose (vollständig)' | Out-Null
        New-Entry $db 'PC1_20261003_120000' '2.7' 'Diagnose (vollständig)' @{}
        $r = MinibenchTest\Invoke-Datenpflege -DataDir $root
        $r.Verschoben | Should -Be 1
        ($r.Zeilen -join "`n") | Should -Match 'zugehöriger Berichtsordner nicht mehr vorhanden \(PC1_20261003_1000\)'
        $r.Kurz | Should -Match '^1 verwaiste Eintrag'
        Join-Path $root 'Archiv/Verwaist/Datenbank/PC1_20261003_100000.json' | Should -Exist
        Join-Path $db 'PC1_20261003_110000.json' | Should -Exist
        Join-Path $db 'PC1_20261003_120000.json' | Should -Exist
    }
    It 'nennt den freigegebenen Speicherplatz in MB' {
        $root = New-Leer
        $alt = Join-Path $root 'Cache/LeosMinibench-Oberflaeche-aaaaaaaaaaaa.dll'
        [IO.File]::WriteAllBytes($alt, (New-Object byte[] (2MB)))
        [IO.File]::WriteAllText((Join-Path $root 'Cache/LeosMinibench-Oberflaeche-bbbbbbbbbbbb.dll'), 'neu')
        Set-Alter $alt 24
        $r = MinibenchTest\Invoke-Datenpflege -DataDir $root
        $r.Geloescht | Should -Be 1
        $r.FreigegebenMB | Should -Be 2
        [IO.File]::ReadAllText((Join-Path $root 'Archiv/Datenpflege.log'), [Text.Encoding]::UTF8) | Should -Match '2[.,]00 MB freigegeben'
    }
    # bis 3.53 mit Get-ChildItem -Include ohne -Recurse (fand unter Windows PowerShell 5.1 nichts)
    It 'löscht verwaiste temporäre Dateien im Laufzeitordner eines Geräts, frische bleiben' {
        $root = New-Leer
        $pc = Join-Path $root 'Laufzeit/PC1'; New-Item -ItemType Directory $pc -Force | Out-Null
        foreach ($n in 'alt.tmp', 'alt.lock', 'checkpoint_alt.json') { $f = Join-Path $pc $n; [IO.File]::WriteAllText($f, 'x'); Set-Alter $f 3 }
        [IO.File]::WriteAllText((Join-Path $pc 'frisch.tmp'), 'x')
        $r = MinibenchTest\Invoke-Datenpflege -DataDir $root
        foreach ($n in 'alt.tmp', 'alt.lock', 'checkpoint_alt.json') { Join-Path $pc $n | Should -Not -Exist }
        Join-Path $pc 'frisch.tmp' | Should -Exist
        $r.Geloescht | Should -Be 3
    }
    # bis 3.53 löschte die Datenpflege alle Dateien direkt in Laufzeit\ älter als 2 h, auch den PawnIO-Merker
    # (PawnIO_<PC>.txt, sonst wird ein vorübergehend installierter Treiber nie entfernt) und Start.log
    It 'lässt den PawnIO-Merker und Start.log im Laufzeitordner stehen, alte *.tmp nicht' {
        $root = New-Leer
        $lz = Join-Path $root 'Laufzeit'
        foreach ($n in 'PawnIO_PC1.txt', 'Start.log', 'rest.tmp') { $f = Join-Path $lz $n; [IO.File]::WriteAllText($f, 'x'); Set-Alter $f 3 }
        $null = MinibenchTest\Invoke-Datenpflege -DataDir $root
        Join-Path $lz 'PawnIO_PC1.txt' | Should -Exist
        Join-Path $lz 'Start.log' | Should -Exist
        Join-Path $lz 'rest.tmp' | Should -Not -Exist
    }
    # ab v4.07: Der Start überspringt die Datenpflege, solange sich der Datenstand nicht geändert hat
    It 'Stand bleibt ohne Änderung gleich und ändert sich mit jedem neuen Lauf, Bericht und laufenden Lauf' {
        $root = New-Leer
        $db = Join-Path $root 'Datenbank'
        New-Entry $db 'PC1_20261003_142535' '2.7' 'Diagnose (vollständig)' @{}
        $a = MinibenchTest\Get-DatenpflegeStand -DataDir $root
        (MinibenchTest\Get-DatenpflegeStand -DataDir $root).Signatur | Should -Be $a.Signatur
        New-Entry $db 'PC1_20261004_101010' '2.7' 'Diagnose (vollständig)' @{}
        $b = MinibenchTest\Get-DatenpflegeStand -DataDir $root
        $b.Signatur | Should -Not -Be $a.Signatur
        $null = New-Report (Join-Path $root 'Berichte') 'PC1_20261004_101010'
        $c = MinibenchTest\Get-DatenpflegeStand -DataDir $root
        $c.Signatur | Should -Not -Be $b.Signatur
        New-Item -ItemType Directory (Join-Path $root 'Laufzeit/PC1') -Force | Out-Null
        [IO.File]::WriteAllText((Join-Path $root 'Laufzeit/PC1/laufend.json'), '{}')
        (MinibenchTest\Get-DatenpflegeStand -DataDir $root).Signatur | Should -Not -Be $c.Signatur
    }
    # v4.07 und v4.08: Die Datenpflege entfernt den leeren Ordner Laufzeit\<PC>, der Start legt ihn wieder an. Der Stand
    # zählte jeden Ordner und wich damit bei jedem Start ab; "Datenpflege: unverändert" kam nie.
    It 'Stand ändert sich nicht durch einen leeren Laufzeitordner je PC, wohl aber durch einen mit Inhalt' {
        $root = New-Leer
        New-Entry (Join-Path $root 'Datenbank') 'PC1_20261003_142535' '2.7' 'Diagnose (vollständig)' @{}
        $a = MinibenchTest\Get-DatenpflegeStand -DataDir $root
        New-Item -ItemType Directory (Join-Path $root 'Laufzeit/PC1') -Force | Out-Null
        (MinibenchTest\Get-DatenpflegeStand -DataDir $root).Signatur | Should -Be $a.Signatur
        [IO.File]::WriteAllText((Join-Path $root 'Laufzeit/PC1/sensor.stop'), 'x')
        (MinibenchTest\Get-DatenpflegeStand -DataDir $root).Signatur | Should -Not -Be $a.Signatur
    }
    It 'nach der Datenpflege gilt der nächste Start mit neu angelegtem leerem Laufzeitordner als erledigt' {
        $root = New-Leer
        $db = Join-Path $root 'Datenbank'
        New-Entry $db 'PC1_20261003_142535' '2.7' 'Diagnose (vollständig)' @{}
        Set-Alter (Join-Path $db 'PC1_20261003_142535.json') 3
        New-Item -ItemType Directory (Join-Path $root 'Laufzeit/PC1') -Force | Out-Null
        $null = MinibenchTest\Invoke-Datenpflege -DataDir $root
        Join-Path $root 'Laufzeit/PC1' | Should -Not -Exist
        MinibenchTest\Save-DatenpflegeStand -DataDir $root -Stand (MinibenchTest\Get-DatenpflegeStand -DataDir $root)
        New-Item -ItemType Directory (Join-Path $root 'Laufzeit/PC1') -Force | Out-Null
        MinibenchTest\Test-DatenpflegeErledigt -DataDir $root -Stand (MinibenchTest\Get-DatenpflegeStand -DataDir $root) -MindestAlterMin 60 | Should -BeTrue
    }
    It 'gilt erst als erledigt, wenn der Stand gespeichert ist und kein frischer Lauf mehr geschützt war' {
        $root = New-Leer
        $db = Join-Path $root 'Datenbank'
        New-Entry $db 'PC1_20261003_142535' '2.7' 'Diagnose (vollständig)' @{}
        $st = MinibenchTest\Get-DatenpflegeStand -DataDir $root
        MinibenchTest\Test-DatenpflegeErledigt -DataDir $root -Stand $st -MindestAlterMin 60 | Should -BeFalse -Because 'noch nie geprüft'
        MinibenchTest\Save-DatenpflegeStand -DataDir $root -Stand $st
        Join-Path $root 'Cache/Datenpflege.json' | Should -Exist
        MinibenchTest\Test-DatenpflegeErledigt -DataDir $root -Stand $st -MindestAlterMin 60 | Should -BeFalse -Because 'der Eintrag ist jünger als 60 Minuten und war bei der Prüfung noch geschützt'
        Set-Alter (Join-Path $db 'PC1_20261003_142535.json') 3
        $st = MinibenchTest\Get-DatenpflegeStand -DataDir $root
        MinibenchTest\Save-DatenpflegeStand -DataDir $root -Stand $st
        MinibenchTest\Test-DatenpflegeErledigt -DataDir $root -Stand $st -MindestAlterMin 60 | Should -BeTrue
        New-Entry $db 'PC1_20261004_101010' '2.7' 'Diagnose (vollständig)' @{}
        MinibenchTest\Test-DatenpflegeErledigt -DataDir $root -Stand (MinibenchTest\Get-DatenpflegeStand -DataDir $root) -MindestAlterMin 60 | Should -BeFalse -Because 'neuer Eintrag'
    }
    It 'prüft erneut bei beschädigter Standdatei, Zeit in der Zukunft und anderer Programmversion' {
        $root = New-Leer
        $st = MinibenchTest\Get-DatenpflegeStand -DataDir $root
        MinibenchTest\Save-DatenpflegeStand -DataDir $root -Stand $st
        MinibenchTest\Test-DatenpflegeErledigt -DataDir $root -Stand $st | Should -BeTrue -Because 'leerer Datenordner, nichts geschützt'
        $f = Join-Path $root 'Cache/Datenpflege.json'
        [IO.File]::WriteAllText($f, ('{{"Zeit":"{0}","Signatur":"{1}"}}' -f [datetime]::UtcNow.AddHours(2).ToString('o'), $st.Signatur))
        MinibenchTest\Test-DatenpflegeErledigt -DataDir $root -Stand $st | Should -BeFalse
        [IO.File]::WriteAllText($f, 'kaputt')
        MinibenchTest\Test-DatenpflegeErledigt -DataDir $root -Stand $st | Should -BeFalse
        MinibenchTest\Save-DatenpflegeStand -DataDir $root -Stand $st
        Set-ModuleVar 'ScriptVersion' '99.0'
        try { MinibenchTest\Test-DatenpflegeErledigt -DataDir $root -Stand (MinibenchTest\Get-DatenpflegeStand -DataDir $root) | Should -BeFalse }
        finally { Set-ModuleVar 'ScriptVersion' (Get-MinibenchVersion) }
    }
    It 'der Start der Oberfläche prüft den Stand vor der Datenpflege und speichert ihn danach' {
        $o = Get-SrcText 'Oberflaeche/Oberflaeche.ps1'
        $o | Should -Match '(?s)Test-DatenpflegeErledigt.*?Invoke-Datenpflege -DataDir \$script:DataDir -MindestAlterMin 60.*?Save-DatenpflegeStand'
    }
}

Describe 'Lauf importieren und Verknüpfung (.minibench, .zip, .json, Ordner)' {
    BeforeAll {
        function New-ImportTestEnv {
            $root = New-TestDir 'import_env'
            $db = Join-Path $root 'Datenbank'
            $rep = Join-Path $root 'Berichte'
            New-Item -ItemType Directory $db -Force | Out-Null
            New-Item -ItemType Directory $rep -Force | Out-Null
            Set-ModuleVar 'DataDir' $root
            Set-ModuleVar 'DbDir' $db
            return [pscustomobject]@{ Root = $root; DbDir = $db; RepDir = $rep }
        }
    }
    It 'Import-SingleRunItem importiert ein .minibench Paket mit Datenbank.json und Bericht' {
        $env = New-ImportTestEnv
        $bundleDir = New-TestDir 'bundle_src'
        [IO.File]::WriteAllText((Join-Path $bundleDir 'Diagnosebericht.html'), '<html>Bericht</html>')
        [IO.File]::WriteAllText((Join-Path $bundleDir 'Diagnosebericht.txt'), 'Text')
        $dbContent = [ordered]@{
            Format = 'PC-Diagnose-DB/2'
            Name = 'ImportPC'
            Computer = 'IMPORT-PC'
            Datum = '2026-10-10 12:00'
            Ordner = 'Berichte\IMPORT-PC_20261010_1200'
            Werte = @{ 'CPU|MT' = 1200 }
        } | ConvertTo-Json -Depth 5
        [IO.File]::WriteAllText((Join-Path $bundleDir 'Datenbank.json'), $dbContent)
        $pkg = Join-Path (New-TestDir 'pkg') 'ImportPC.minibench'
        Add-Type -AssemblyName System.IO.Compression.FileSystem
        [System.IO.Compression.ZipFile]::CreateFromDirectory($bundleDir, $pkg)

        $msg = MinibenchTest\Import-SingleRunItem $pkg
        $msg | Should -Match 'erfolgreich importiert'

        $importedJson = Join-Path $env.DbDir 'IMPORT-PC_20261010_120000.json'
        $importedJson | Should -Exist

        $repFolder = Join-Path $env.RepDir 'IMPORT-PC_20261010_1200'
        $repFolder | Should -Exist
        Join-Path $repFolder 'Diagnosebericht.html' | Should -Exist

        $data = Get-Content -LiteralPath $importedJson -Raw -Encoding UTF8 | ConvertFrom-Json
        $data.Ordner | Should -Be 'Berichte\IMPORT-PC_20261010_1200'

        $msg2 = MinibenchTest\Import-SingleRunItem $pkg
        $msg2 | Should -Match 'bereits in der Datenbank'
    }
    # ab v4.24: Die Laufdatei allein genügt für den Import; statt des PC-Namens steht ein Platzhalter darin
    It 'importiert eine einzelne Laufdatei: <Fall>' -ForEach @(
        @{ Fall = 'Gerät unbekannt'; Bekannt = $false; Pc = 'PC-A1B2C3' }
        @{ Fall = 'Gerät bekannt'; Bekannt = $true; Pc = 'WERKSTATT-7' }
    ) {
        $env = New-ImportTestEnv; $kennung = 'G-a1b2c3d4e5f6'
        if ($Bekannt) { [IO.File]::WriteAllText((Join-Path $env.DbDir 'WERKSTATT-7_20261001_100000.json'), (@{ Format = 'PC-Diagnose-DB/2'; Name = 'W'; Computer = 'WERKSTATT-7'; Geraet = @{ Id = $kennung; Guete = 'hoch' }; Datum = '2026-10-01 10:00'; Werte = @{ 'CPU|MT' = 1 } } | ConvertTo-Json -Depth 4)) }
        $r = '#' * 100
        $js = @{ Format = 'PC-Diagnose-DB/2'; Name = 'Test <PC>'; Computer = '<PC>'; Geraet = @{ Id = $kennung; Guete = 'hoch' }; Datum = '2026-12-31 15:07'; Ordner = 'Berichte\<PC>_20261231_1507'; Werte = @{ 'CPU|MT' = 1200 } } | ConvertTo-Json -Depth 5 -Compress
        $f = Join-Path (New-TestDir 'laufdatei') 'Lauf_20261231_1507.txt'
        $text = "$r`r`n#  LEOS MINIBENCH 4.24: ERGEBNIS EINES LAUFS`r`n$r`r`nx`r`n`r`n$r`r`n#  ÜBERBLICK`r`n$r`r`nErstellt : 31.12.2026 15:07 bis 15:16 Uhr`r`n`r`n$r`r`n#  DATENBANKEINTRAG (JSON)`r`n$r`r`n$js`r`n"
        [IO.File]::WriteAllText($f, $text, [Text.Encoding]::UTF8)
        MinibenchTest\Import-SingleRunItem $f | Should -Match 'keine vollständige Ergebnisdatei'
        [IO.File]::WriteAllText($f, ($text + "`r`n$r`r`n#  ENDE DER DATEN`r`n$r`r`n"), [Text.Encoding]::UTF8)
        MinibenchTest\Import-SingleRunItem $f | Should -Match 'erfolgreich importiert'
        $neu = @(Get-ChildItem -LiteralPath $env.DbDir -Filter "$($Pc)_20261231*.json"); $neu.Count | Should -Be 1
        $e = Get-Content -LiteralPath $neu[0].FullName -Raw -Encoding UTF8 | ConvertFrom-Json
        $e.Computer | Should -Be $Pc; $e.Name | Should -Be "Test $Pc"
        Join-Path (Join-Path $env.Root $e.Ordner) 'Lauf_20261231_1507.txt' | Should -Exist
        MinibenchTest\Import-SingleRunItem $f | Should -Match 'bereits in der Datenbank'
    }
    # ab v4.14 (Idee 5): gleiche Gerätekennung und gleiches Datum gelten auch unter anderem Computernamen als doppelt
    It 'erkennt einen Lauf desselben Geräts unter anderem Computernamen als doppelt' {
        $env = New-ImportTestEnv
        $id = 'a1b2c3d4e5f6'
        [IO.File]::WriteAllText((Join-Path $env.DbDir 'ALT-NAME_20261020_140000.json'), (@{ Format = 'PC-Diagnose-DB/2'; Name = 'Alt'; Computer = 'ALT-NAME'; Geraet = @{ Id = $id; Guete = 'hoch' }; Datum = '2026-10-20 14:00'; Werte = @{ 'CPU|MT' = 1 } } | ConvertTo-Json -Depth 4))
        $neu = @{ Format = 'PC-Diagnose-DB/2'; Name = 'Neu'; Computer = 'NEU-NAME'; Geraet = @{ Id = $id; Guete = 'hoch' }; Datum = '2026-10-20 14:00'; Werte = @{ 'CPU|MT' = 1 } }
        $json = Join-Path (New-TestDir 'dup_json') 'NEU-NAME.json'
        [IO.File]::WriteAllText($json, ($neu | ConvertTo-Json -Depth 4))
        $msg = MinibenchTest\Import-JsonRun $json
        $msg | Should -Match 'bereits in der Datenbank'
        $msg | Should -Match 'NEU-NAME'
        $msg | Should -Match 'ALT-NAME'
        @(Get-ChildItem -LiteralPath $env.DbDir -Filter '*.json').Count | Should -Be 1
        # ältere Form GeraetId, ebenso über den Ordnerweg
        $src = New-TestDir 'dup_dir'
        [IO.File]::WriteAllText((Join-Path $src 'Diagnosebericht.html'), '<html>x</html>')
        $alt = @{ Format = 'PC-Diagnose-DB/2'; Name = 'Neu'; Computer = 'DRITTER'; GeraetId = $id; Datum = '2026-10-20 14:00'; Werte = @{ 'CPU|MT' = 1 } }
        [IO.File]::WriteAllText((Join-Path $src 'Datenbank.json'), ($alt | ConvertTo-Json))
        MinibenchTest\Import-RunFromDirWithJson -SourceDir $src -DbJsonPath (Join-Path $src 'Datenbank.json') | Should -Match 'bereits in der Datenbank'
    }
    It 'importiert andere Geräte und andere Zeitpunkte trotz gleichem Namen oder gleicher Kennung' {
        $env = New-ImportTestEnv
        [IO.File]::WriteAllText((Join-Path $env.DbDir 'PC1_20261020_140000.json'), (@{ Format = 'PC-Diagnose-DB/2'; Name = 'A'; Computer = 'PC1'; Geraet = @{ Id = 'kennung1' }; Datum = '2026-10-20 14:00'; Werte = @{ 'CPU|MT' = 1 } } | ConvertTo-Json -Depth 4))
        MinibenchTest\Get-DbDuplikatMeldung 'x' 'PC2' '2026-10-20 14:00' 'kennung2' | Should -Be ''
        MinibenchTest\Get-DbDuplikatMeldung 'x' 'PC2' '2026-10-20 15:00' 'kennung1' | Should -Be ''
        MinibenchTest\Get-DbDuplikatMeldung 'x' 'PC2' '2026-10-20 14:00' '' | Should -Be ''
        MinibenchTest\Get-DbDuplikatMeldung 'x' 'PC1' '2026-10-20 14:00' '' | Should -Match 'bereits in der Datenbank\.$'
        MinibenchTest\Get-ImportGeraetId ([pscustomobject]@{ Geraet = [pscustomobject]@{ Id = 'k' } }) | Should -Be 'k'
        MinibenchTest\Get-ImportGeraetId ([pscustomobject]@{ GeraetId = 'g' }) | Should -Be 'g'
        MinibenchTest\Get-ImportGeraetId ([pscustomobject]@{ Computer = 'c' }) | Should -Be ''
    }
    # ab v4.11 (Befund A6): Ordnername aus der fremden Datenbank.json bereinigt, Ziel nur unterhalb von Berichte,
    # vorhandene Ordner werden nicht überschrieben
    It 'Import mit Ordner "Berichte\.." schreibt nichts in den Datenordner, sondern in einen eigenen Berichtsordner' {
        $env = New-ImportTestEnv
        [IO.File]::WriteAllText((Join-Path $env.Root 'Netzwerk.json'), '{"Pfad":"\\\\nas\\echt"}')
        $src = New-TestDir 'boese'
        [IO.File]::WriteAllText((Join-Path $src 'Netzwerk.json'), '{"Pfad":"\\\\angreifer\\x"}')
        [IO.File]::WriteAllText((Join-Path $src 'Diagnosebericht.html'), '<html>x</html>')
        $dbJson = Join-Path $src 'Datenbank.json'
        [IO.File]::WriteAllText($dbJson, (@{ Format = 'PC-Diagnose-DB/2'; Name = 'X'; Computer = 'BOESE'; Datum = '2026-10-11 09:30'; Ordner = 'Berichte\..'; Werte = @{ 'CPU|MT' = 1 } } | ConvertTo-Json))
        $msg = MinibenchTest\Import-RunFromDirWithJson -SourceDir $src -DbJsonPath $dbJson
        $msg | Should -Match 'erfolgreich importiert'
        [IO.File]::ReadAllText((Join-Path $env.Root 'Netzwerk.json')) | Should -Match 'nas'
        $ordner = @(Get-ChildItem -LiteralPath $env.RepDir -Directory)
        $ordner.Count | Should -Be 1
        $ordner[0].Name | Should -Be 'BOESE_20261011_093000'
        Join-Path $ordner[0].FullName 'Diagnosebericht.html' | Should -Exist
        (Get-Content -LiteralPath (Join-Path $env.DbDir 'BOESE_20261011_093000.json') -Raw -Encoding UTF8 | ConvertFrom-Json).Ordner | Should -Be 'Berichte\BOESE_20261011_093000'
    }
    It 'Import bereinigt Ordnernamen und wählt bei vorhandenem Ordner einen freien Namen' {
        $env = New-ImportTestEnv
        $vorhanden = Join-Path $env.RepDir 'PC_A'
        New-Item -ItemType Directory -Path $vorhanden | Out-Null
        [IO.File]::WriteAllText((Join-Path $vorhanden 'Diagnosebericht.html'), 'alt')
        $src = New-TestDir 'neu'
        [IO.File]::WriteAllText((Join-Path $src 'Diagnosebericht.html'), 'neu')
        $dbJson = Join-Path $src 'Datenbank.json'
        [IO.File]::WriteAllText($dbJson, (@{ Format = 'PC-Diagnose-DB/2'; Name = 'A'; Computer = 'PC-A'; Datum = '2026-10-12 08:00'; Ordner = '..\..\PC A'; Werte = @{ 'CPU|MT' = 1 } } | ConvertTo-Json))
        MinibenchTest\Import-RunFromDirWithJson -SourceDir $src -DbJsonPath $dbJson | Should -Match 'erfolgreich importiert'
        [IO.File]::ReadAllText((Join-Path $vorhanden 'Diagnosebericht.html')) | Should -Be 'alt'
        [IO.File]::ReadAllText((Join-Path (Join-Path $env.RepDir 'PC_A_2') 'Diagnosebericht.html')) | Should -Be 'neu'
        @(Get-ChildItem -LiteralPath $env.Root -Directory | ForEach-Object { $_.Name } | Sort-Object) | Should -Be @('Berichte', 'Datenbank')
    }
    It 'Import-SingleRunItem importiert einen Ordner mit Diagnosebericht.txt' {
        $env = New-ImportTestEnv
        $runDir = New-TestDir 'legacy_run'
        [IO.File]::WriteAllText((Join-Path $runDir 'Diagnosebericht.txt'), "Computer: LEGACY-PC`r`nDatum: 2026-10-09 15:30`r`nVersion: 3.5`r`n[System]`r`nCPU: AMD Ryzen 5")
        $msg = MinibenchTest\Import-SingleRunItem $runDir
        $msg | Should -Match 'importiert'

        $leaf = Split-Path $runDir -Leaf
        Join-Path $env.RepDir $leaf | Should -Exist
        Join-Path (Join-Path $env.RepDir $leaf) 'Diagnosebericht.txt' | Should -Exist
    }
    It 'Import-LegacyFolder verarbeitet Pipe-getrennte Pfadlisten' {
        $env = New-ImportTestEnv
        $d1 = New-TestDir 'pipe1'
        [IO.File]::WriteAllText((Join-Path $d1 'Diagnosebericht.txt'), "Computer: PIPE1`r`nDatum: 2026-10-08 10:00")
        $d2 = New-TestDir 'pipe2'
        [IO.File]::WriteAllText((Join-Path $d2 'Diagnosebericht.txt'), "Computer: PIPE2`r`nDatum: 2026-10-08 11:00")
        $pipeArg = ('"{0}"|"{1}"' -f $d1, $d2)
        MinibenchTest\Import-LegacyFolder $pipeArg
        Join-Path $env.RepDir (Split-Path $d1 -Leaf) | Should -Exist
        Join-Path $env.RepDir (Split-Path $d2 -Leaf) | Should -Exist
    }
}

