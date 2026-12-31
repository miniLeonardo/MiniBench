# Nimmt alle Seiten der Oberfläche als PNG auf, hell und dunkel (ab v4.19, Idee 36). Für die Sichtprüfung nach Änderungen
# an der Oberfläche; ändert nichts am Projekt und nichts am Datenordner.
#   powershell -NoProfile -ExecutionPolicy Bypass -File tests\Aufnahmen.ps1 [-Datenordner <Pfad>] [-Ziel <Pfad>]
#       [-Breite 1440] [-Hoehe 940] [-Massstab 100] [-Schema hell,dunkel] [-Liste alle] [-Pruefen]
# Ohne -Datenordner entsteht ein kleiner Datenordner aus tests\Daten\Lauf\Ergebnisseite. Ein angegebener Datenordner wird
# vorher kopiert: Die Oberfläche schreibt beim Start in ihren Datenordner (Einstellungen, Startprotokoll).
# -Pruefen öffnet zusätzlich jeden Lauf in jeder Ansicht der Ergebnisseite und meldet Ausnahmen.
# -Massstab gilt nur für die selbst gezeichneten Flächen (Bilder mit _ganz); Windows rechnet weiter mit seiner Skalierung.
# Rückgabe: 0 = alles aufgenommen, sonst Zahl der Fehler.
param([string]$Datenordner = '', [string]$Ziel = '', [int]$Breite = 1440, [int]$Hoehe = 940, [int]$Massstab = 100, [string]$Schema = 'hell,dunkel', [string]$Liste = 'alle', [switch]$Pruefen)
$ErrorActionPreference = 'Stop'
if ($env:OS -ne 'Windows_NT') { Write-Host '  Aufnahmen brauchen Windows.' -ForegroundColor Yellow; exit 1 }
. (Join-Path $PSScriptRoot 'Hilfen.ps1')
$utf8 = New-Object Text.UTF8Encoding($false)
if (-not $Ziel) { $Ziel = Join-Path ([IO.Path]::GetTempPath()) 'Minibench-Aufnahmen' }
New-Item -ItemType Directory -Path $Ziel -Force | Out-Null
$Ziel = (Resolve-Path -LiteralPath $Ziel).Path
$arbeit = Join-Path ([IO.Path]::GetTempPath()) ('MinibenchAufnahmen_' + $PID)
New-Item -ItemType Directory -Path $arbeit -Force | Out-Null
$fehler = 0
try {
    # 1. Oberfläche mit dem Aufnahmeprogramm übersetzen
    $teile = @(Get-GuiQuellen) + (Join-Path $PSScriptRoot 'Daten\Oberflaeche\Aufnahmen.cs')
    $quelle = (@($teile | ForEach-Object { [IO.File]::ReadAllText($_, [Text.Encoding]::UTF8) }) -join "`r`n")
    Add-Type -AssemblyName System.Windows.Forms, System.Drawing, System.Web.Extensions, System.IO.Compression
    $cp = New-Object System.CodeDom.Compiler.CompilerParameters
    $cp.GenerateExecutable = $true; $cp.OutputAssembly = Join-Path $arbeit 'Aufnahmen.exe'
    foreach ($t in [Windows.Forms.Form], [Drawing.Color], [System.Web.Script.Serialization.JavaScriptSerializer], [System.IO.Compression.ZipArchive], [Uri], [Linq.Enumerable]) { [void]$cp.ReferencedAssemblies.Add($t.Assembly.Location) }
    $r = (New-Object Microsoft.CSharp.CSharpCodeProvider).CompileAssemblyFromSource($cp, $quelle)
    if ($r.Errors.HasErrors) { throw ('Oberfläche nicht übersetzbar: ' + (@($r.Errors | Where-Object { -not $_.IsWarning } | Select-Object -First 3 | ForEach-Object { $_.ErrorText }) -join '; ')) }

    # 2. Datenordner: Kopie des angegebenen oder kleines Beispiel
    $vorlage = Join-Path $arbeit 'Daten'
    New-Item -ItemType Directory -Path $vorlage -Force | Out-Null
    if ($Datenordner) {
        foreach ($n in 'Datenbank', 'Berichte', ([char]0x00C4 + 'nderungen')) { $q = Join-Path $Datenordner $n; if (Test-Path -LiteralPath $q) { Copy-Item -LiteralPath $q -Destination $vorlage -Recurse -Force } }
        foreach ($f in @(Get-ChildItem -LiteralPath $Datenordner -Filter '*.json' -File)) { if ($f.Name -notin 'Einstellungen.json', 'Netzwerk.json') { Copy-Item -LiteralPath $f.FullName -Destination $vorlage -Force } }
    } else {
        $b = Join-Path $vorlage 'Berichte\PC-MUSTER_20261110_1420'
        New-Item -ItemType Directory -Path $b, (Join-Path $vorlage 'Datenbank') -Force | Out-Null
        Copy-Item -Path (Join-Path $PSScriptRoot 'Daten\Lauf\Ergebnisseite\*') -Destination $b
        Copy-Item -Path (Join-Path $PSScriptRoot 'Daten\Datenbank\*.json') -Destination (Join-Path $vorlage 'Datenbank')
        $j = '{"Format":"PC-Diagnose-DB/2","Name":"","Computer":"PC-MUSTER","Datum":"2026-11-10 14:20","Quelle":"Lauf","Module":"Diagnose + Benchmark + Lasttest","Hardware":{"CPU":"AMD Ryzen 5 7600X","Kerne":6,"Threads":12,"RAM":"32 GB DDR5-6000","GPU":"Radeon RX 6800","Datentraeger":"Samsung SSD 980 1TB (931,5 GB, NVMe, Healthy)"},"Werte":{"CPU|MT":32433,"CPU|ST":3086,"RAM|Lesen":61.2,"GPU|REND":131.2},"Ordner":"Berichte\\PC-MUSTER_20261110_1420","Vergleich":{"Referenz":"Median Desktop-PCs (7 Systeme)","Stand":"2026-11-10","Gruppen":{"CPU":103,"GPU":237,"RAM":174}}}'
        [IO.File]::WriteAllText((Join-Path $vorlage 'Datenbank\PC-MUSTER_20261110_142000.json'), $j, $utf8)
    }
    $ver = Get-MinibenchVersion
    $vorab = $(if ((Get-SrcText 'Kern/Version.ps1') -match '(?m)^\$Vorabversion\s*=\s*\$true') { ' vorab' } else { '' })

    # 3. Je Farbschema ein Prozess für die Seiten und einer für die Ansichten, dazu bis zu drei für -Pruefen
    $auftraege = @(foreach ($s in $Schema.Split(',')) {
            if ($Liste -ne 'alle') { , @($s.Trim(), $Liste) }
            else { , @($s.Trim(), 'alle'); , @($s.Trim(), 'letzter:0;letzter:1;letzter:2:CPU;letzter:2:GPU;letzter:3;letzter:4;letzter:5;letzter:6;Vergleich:letzte;Vergleich:letzte:1;Vergleich:letzte:2;Vergleich:letzte:3;Vergleich:letzte:4;Weitergeben:letzter') }
        })
    if ($Pruefen) { foreach ($i in 1..3) { $auftraege += , @('dunkel', ('pruefe:{0}/3' -f $i)) } }
    $laufend = New-Object System.Collections.Generic.List[object]; $nr = 0
    foreach ($a in $auftraege) {
        # jeder Prozess hat seinen eigenen Datenordner, damit sie sich beim Schreiben der Einstellungen nicht stören
        $nr++; $d = Join-Path $arbeit ('D{0}' -f $nr); Copy-Item -LiteralPath $vorlage -Destination $d -Recurse
        [IO.File]::WriteAllText((Join-Path $d 'Einstellungen.json'), ('{{"DarkMode":{0},"UpdatePruefung":false,"StartseiteZeigen":true}}' -f $(if ($a[0] -eq 'dunkel') { 'true' } else { 'false' })), $utf8)
        $aus = Join-Path $arbeit ('Ausgabe{0}.txt' -f $nr)
        $p = Start-Process -FilePath $cp.OutputAssembly -ArgumentList ('"{0}" "{1}" {2} {3} {4} {5} "{6}" {7}{8}' -f $d, $Ziel, $Breite, $Hoehe, $a[0], $Massstab, $a[1], $ver, $vorab) -PassThru -WindowStyle Hidden -RedirectStandardOutput $aus
        $null = $p.Handle      # sonst fehlt nach dem Ende der Rückgabecode
        $laufend.Add([pscustomobject]@{ P = $p; Aus = $aus; Was = ('{0}, {1}' -f $a[0], $a[1]) })
    }
    foreach ($l in $laufend) {
        if (-not $l.P.WaitForExit(300000)) { $l.P.Kill(); $fehler++; Write-Host ('  Zeitlimit: {0}' -f $l.Was) -ForegroundColor Red; continue }
        $fehler += [math]::Abs($l.P.ExitCode)
        foreach ($z in [IO.File]::ReadAllLines($l.Aus, [Text.Encoding]::Default)) { if ($z -match 'FEHLER|Ansichten') { Write-Host ('  ' + $z) -ForegroundColor $(if ($z -match 'FEHLER') { 'Red' } else { 'Gray' }) } }
    }
    Write-Host ('  {0} Bilder in {1}, {2} Fehler' -f @(Get-ChildItem -LiteralPath $Ziel -Filter '*.png').Count, $Ziel, $fehler) -ForegroundColor $(if ($fehler) { 'Red' } else { 'Green' })
} finally {
    Remove-Item -LiteralPath $arbeit -Recurse -Force -ErrorAction SilentlyContinue
}
exit [math]::Min(96, $fehler)
