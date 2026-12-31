#region ---------- Laufdatei: eine Ausgabedatei je Lauf (ab v4.24) ----------
# Ab v4.24 schreibt ein Lauf genau eine Datei in seinen Berichtsordner: Lauf_<Datum>_<Uhrzeit>.txt. Sie ist zugleich die
# Datei für die KI-Auswertung und die Quelle der Ergebnisseite. Bis v4.23 waren es Diagnosebericht.html, Diagnosebericht.txt,
# KI-Analyse_*.txt, Anhang.zip, Datenbank.json und dazu jedes Mal Dashboard.html.
#
# Aufbau (Vertrag mit Bericht\KI-Datei.ps1, das sie schreibt, und Oberflaeche\LaufBericht.cs, das sie ebenfalls liest):
#   Überschrift    drei Zeilen: 100 Rauten, "#  TITEL", 100 Rauten
#   Abschnitte     Auftrag, ÜBERBLICK, BEFUNDE, ZEITBEDARF, TESTERGEBNISSE, ..., VOLLSTÄNDIGER BERICHT, ROHDATEN, DATENBANKEINTRAG, ENDE DER DATEN
#   Rohdaten       je Datei eine Zeile "--- DATEI: <Name> ----", danach der Inhalt
#   Platzhalter    statt Namen und Seriennummern; die Zuordnung steht nur im Datenbankeintrag (Feld Platzhalter)
# Ältere Läufe bleiben unverändert lesbar.
$script:LaufdateiFilter = 'Lauf_*.txt'

# Laufdatei eines Berichtsordners (die neueste), leer = keine
function Get-Laufdatei([string]$Dir) {
    if (-not $Dir -or -not (Test-Path -LiteralPath $Dir -PathType Container)) { return '' }
    $f = @(Get-ChildItem -LiteralPath $Dir -Filter $script:LaufdateiFilter -File -ErrorAction SilentlyContinue | Sort-Object Name -Descending)
    if ($f.Count) { return $f[0].FullName }
    return ''
}

# Inhalt nach Abschnitten: Version, Module, Datum (yyyy-MM-dd HH:mm), Vollstaendig, Abschnitte (Titel -> Text), Dateien (Name -> Text)
function Read-Laufdatei([string]$Pfad) {
    $r = [pscustomobject]@{ Version = ''; Module = ''; Datum = ''; Vollstaendig = $false; Abschnitte = [ordered]@{}; Dateien = [ordered]@{} }
    try { $z = [IO.File]::ReadAllLines($Pfad, [Text.Encoding]::UTF8) } catch { return $r }
    $titel = ''; $datei = ''; $sb = New-Object System.Text.StringBuilder
    $ab = {
        if ($datei) { $r.Dateien[$datei] = $sb.ToString().TrimEnd() } elseif ($titel) { $r.Abschnitte[$titel] = $sb.ToString().Trim("`r", "`n") }
        [void]$sb.Clear()
    }
    for ($i = 0; $i -lt $z.Length; $i++) {
        $s = $z[$i]
        if ($s.StartsWith('####') -and $i + 2 -lt $z.Length -and $z[$i + 1].StartsWith('#  ') -and $z[$i + 2].StartsWith('####') -and -not $s.Trim('#')) {
            . $ab
            $titel = $z[$i + 1].Trim('#', ' '); $datei = ''; $i += 2
            if ($titel -match '^LEOS MINIBENCH ([\d.]+)') { $r.Version = $Matches[1] }
            continue
        }
        if ($titel.StartsWith('ROHDATEN') -and $s.StartsWith('--- DATEI: ') -and $s -match '^--- DATEI: (.+?)(?: \[gek\S+ [^\]]*\])? -+$') { . $ab; $datei = $Matches[1].Trim(); continue }
        [void]$sb.AppendLine($s)
    }
    . $ab
    $u = [string]$r.Abschnitte['ÜBERBLICK']
    if ($u -match '(?m)^Module\s*:\s*(.+?)\s*$') { $r.Module = $Matches[1] }
    if ($u -match '(?m)^Erstellt\s*:\s*(\d{2})\.(\d{2})\.(\d{4}) (\d{2}:\d{2})') { $r.Datum = '{0}-{1}-{2} {3}' -f $Matches[3], $Matches[2], $Matches[1], $Matches[4] }
    $r.Vollstaendig = $r.Abschnitte.Contains('ENDE DER DATEN')
    return $r
}

# Bericht als Text aus der Laufdatei (Überblick und Befunde als Kopf, danach alle Abschnitte), wie bis v4.23 Diagnosebericht.txt
function Get-LaufdateiBericht([string]$Pfad) {
    $l = Read-Laufdatei $Pfad
    $t = @($l.Abschnitte.Keys | Where-Object { $_ -match '^(ÜBERBLICK|BEFUNDE|ZEITBEDARF|VOLLSTÄNDIGER BERICHT)' } | ForEach-Object { $l.Abschnitte[$_] })
    if (-not $t.Count) { return '' }
    return ("LEOS MINIBENCH: DIAGNOSEBERICHT   <PC>   v{0}`r`n" -f $l.Version) + ($t -join "`r`n`r`n")
}

# Zeilen einer Rohdatendatei (CSV) aus der Laufdatei eines Ordners; leer = nicht vorhanden
function Get-LaufdateiZeilen([string]$Dir, [string]$Name) {
    $f = Get-Laufdatei $Dir
    if (-not $f) { return @() }
    $l = Read-Laufdatei $f
    if (-not $l.Dateien.Contains($Name)) { return @() }
    return @($l.Dateien[$Name] -split "`r?`n")
}

# Berichtsordner eines Laufs? Laufdatei (ab v4.24) oder eine der Dateien älterer Versionen
function Test-LaufOrdner([string]$Dir, [switch]$MitRohdaten) {
    if (Get-Laufdatei $Dir) { return $true }
    $namen = @('Diagnosebericht.txt', 'Diagnosebericht.html') + $(if ($MitRohdaten) { @('Benchmark.csv', 'Anhang.zip') } else { @() })
    foreach ($n in $namen) { if (Test-Path -LiteralPath (Join-Path $Dir $n)) { return $true } }
    return $false
}

# Lange Verläufe ausdünnen: jede n-te Zeile, dazu je Spalte die Zeile mit dem Höchstwert, damit keine Spitze verloren geht
function Limit-CsvZeilen([string]$Text, [int]$Max = 2000) {
    $z = @($Text -split "`r?`n" | Where-Object { $_ })
    if ($z.Count -le $Max + 1) { return $Text }
    $step = [int][math]::Ceiling(($z.Count - 1) / $Max)
    $nimm = New-Object 'System.Collections.Generic.SortedSet[int]'
    for ($i = 1; $i -lt $z.Count; $i += $step) { [void]$nimm.Add($i) }
    [void]$nimm.Add($z.Count - 1)
    $de = [cultureinfo]::GetCultureInfo('de-DE'); $hoch = @{}
    for ($i = 1; $i -lt $z.Count; $i++) {
        $f = $z[$i].Split(';')
        for ($s = 1; $s -lt $f.Length; $s++) {
            $v = 0.0
            if (-not [double]::TryParse($f[$s].Trim('"'), [Globalization.NumberStyles]::Float, $de, [ref]$v)) { continue }
            if (-not $hoch.ContainsKey($s) -or $v -gt $hoch[$s][0]) { $hoch[$s] = @($v, $i) }
        }
    }
    foreach ($h in $hoch.Values) { [void]$nimm.Add($h[1]) }
    return ((@($z[0]) + @($nimm | ForEach-Object { $z[$_] })) -join "`r`n")
}

# Zuordnung Platzhalter -> Klartext in den Datenbankeintrag schreiben. Als Text vor der letzten Klammer, damit der Eintrag
# sonst Zeichen für Zeichen bleibt, wie ihn Save-DbEntry geschrieben hat.
function Add-DbPlatzhalter([string]$DbDatei, $Zuordnung) {
    if (-not $DbDatei -or -not (Test-Path -LiteralPath $DbDatei) -or -not $Zuordnung -or -not $Zuordnung.Count) { return $false }
    $t = [IO.File]::ReadAllText($DbDatei, [Text.Encoding]::UTF8)
    $e = $t.LastIndexOf('}')
    if ($e -lt 0 -or $t -match '"Platzhalter"\s*:') { return $false }
    $neu = $t.Substring(0, $e).TrimEnd() + ",`r`n    `"Platzhalter`":  " + ($Zuordnung | ConvertTo-Json -Compress) + "`r`n}"
    try { [void]($neu | ConvertFrom-Json -ErrorAction Stop) } catch { return $false }
    [IO.File]::WriteAllText($DbDatei, $neu, (New-Object Text.UTF8Encoding($false)))
    return $true
}
#endregion

