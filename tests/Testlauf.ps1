# Grüner Testlauf zum Übernehmen (ab v4.18, Idee 34). Testen.ps1 hält einen vollständigen, bestandenen Lauf mit
# Gesamtläufen in .testlauf.json im Projektordner fest (nicht im Repository), zusammen mit einer Prüfsumme über den
# geprüften Stand. Bauen.cmd übernimmt ihn, wenn die Prüfsumme noch stimmt und der Lauf jünger als 24 Stunden ist, und
# spart so den zweiten Testlauf. Wird von Testen.ps1 und Bauen.cmd per Punkt eingebunden.

# Geprüfter Stand: alle Dateien in src, tests und Doku sowie die Skripte und Texte im Projektordner (ohne README.md, die
# Bauen.cmd nach den Tests anpasst). Prüfsumme über relativen Pfad und Inhalt jeder Datei, sortiert.
function Get-MinibenchStandPruefsumme([string]$Projekt) {
    $dateien = New-Object System.Collections.Generic.List[string]
    foreach ($ordner in 'src', 'tests', 'Doku') {
        $p = Join-Path $Projekt $ordner
        if (Test-Path -LiteralPath $p) {
            foreach ($f in [IO.Directory]::GetFiles($p, '*', [IO.SearchOption]::AllDirectories)) { $dateien.Add($f) }
        }
    }
    foreach ($f in [IO.Directory]::GetFiles($Projekt)) {
        $n = [IO.Path]::GetFileName($f)
        if ($n -match '\.(cmd|ps1|md|txt)$' -and $n -ne 'README.md') { $dateien.Add($f) }
    }
    $sha = [Security.Cryptography.SHA256]::Create()
    try {
        $zeilen = New-Object System.Collections.Generic.List[string]
        foreach ($f in $dateien) {
            $rel = $f.Substring($Projekt.TrimEnd('\', '/').Length + 1).Replace('\', '/')
            if ($rel -match '\.(log|tmp|bak)$') { continue }
            $h = [BitConverter]::ToString($sha.ComputeHash([IO.File]::ReadAllBytes($f))).Replace('-', '')
            $zeilen.Add($rel + ' ' + $h)
        }
        $zeilen.Sort([StringComparer]::Ordinal)
        $gesamt = $sha.ComputeHash([Text.Encoding]::UTF8.GetBytes(($zeilen -join "`n")))
        return [BitConverter]::ToString($gesamt).Replace('-', '').ToLowerInvariant()
    } finally { $sha.Dispose() }
}

function Get-GruenerTestlaufPfad([string]$Projekt) { return (Join-Path $Projekt '.testlauf.json') }

# Hält einen grünen Lauf fest (nur Testen.ps1)
function Save-GruenerTestlauf([string]$Projekt, [string]$Pruefsumme, [string]$Zusammenfassung, [string]$Dauer) {
    $o = [ordered]@{
        Format          = 'Minibench-Testlauf/1'
        Pruefsumme      = $Pruefsumme
        Zeit            = (Get-Date).ToString('yyyy-MM-ddTHH:mm:ss')
        Zusammenfassung = $Zusammenfassung
        Dauer           = $Dauer
        Gesamtlauf      = $true
    }
    [IO.File]::WriteAllText((Get-GruenerTestlaufPfad $Projekt), (($o | ConvertTo-Json) -replace "`r?`n", "`r`n"), (New-Object Text.UTF8Encoding($true)))
}

# Liefert den übernehmbaren grünen Lauf oder $null; Grund in -Grund (für die Ausgabe von Bauen.cmd)
function Get-GruenerTestlauf([string]$Projekt, [string]$Pruefsumme, [int]$MaxStunden = 24, [ref]$Grund) {
    $p = Get-GruenerTestlaufPfad $Projekt
    $g = ''
    try {
        if (-not (Test-Path -LiteralPath $p)) { $g = 'kein grüner Testlauf festgehalten'; return $null }
        $j = [IO.File]::ReadAllText($p, [Text.Encoding]::UTF8) | ConvertFrom-Json
        if ([string]$j.Format -ne 'Minibench-Testlauf/1' -or -not $j.Gesamtlauf) { $g = 'festgehaltener Lauf ohne Gesamtläufe'; return $null }
        if ([string]$j.Pruefsumme -ne $Pruefsumme) { $g = 'Stand seit dem letzten grünen Testlauf geändert'; return $null }
        $zeit = [datetime]::ParseExact([string]$j.Zeit, 'yyyy-MM-ddTHH:mm:ss', [Globalization.CultureInfo]::InvariantCulture)
        $alter = (Get-Date) - $zeit
        if ($alter.TotalHours -gt $MaxStunden -or $alter.TotalMinutes -lt -5) { $g = ('grüner Testlauf älter als {0} Stunden' -f $MaxStunden); return $null }
        return $j
    } catch { $g = 'festgehaltener Testlauf nicht lesbar'; return $null }
    finally { if ($Grund) { $Grund.Value = $g } }
}
