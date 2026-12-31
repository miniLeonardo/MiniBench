# Angaben zu den RAM-Modulen (ab v4.20, Idee 56): lesbarer Hersteller, Latenz laut Teilenummer und die Timings aus dem
# SPD-Chip der Module (gelesen von LibreHardwareMonitor). Die gerade eingestellten Timings gibt Windows nicht preis.

# Windows nennt oft nur die JEDEC-Kennung (04CD, 80CE000080CE) oder "Unknown"; die Teilenummer verrät dann den Hersteller
function Get-RamHersteller([string]$Name, [string]$Teil = '') {
    $n = ([string]$Name).Trim(); $p = ([string]$Teil).Trim()
    switch -Regex ($p) {
        '^F[2345]-\d{4,5}' { return 'G.Skill' }
        '^CM[A-Z0-9]*X[345]M\d' { return 'Corsair' }
        '^(KHX|KF[345]|KVR|KSM)\d' { return 'Kingston' }
        '^(BLS?|CP|CT)\d+G' { return 'Crucial' }
        '^AX[45]U' { return 'ADATA' }
        '^M(378|393|471|425|323|321)[A-Z]' { return 'Samsung' }
        '^HM[A-Z]{1,2}\d' { return 'SK hynix' }
        '^MT[A-Z]*\d+[A-Z]' { return 'Micron' }
    }
    if ($n -match '^[0-9A-Fa-f]{4,}$') {
        $jedec = @{ '80CE' = 'Samsung'; 'CE80' = 'Samsung'; '80AD' = 'SK hynix'; 'AD80' = 'SK hynix'; '802C' = 'Micron'; '2C80' = 'Micron'; '04CD' = 'G.Skill'; '029E' = 'Corsair'; '0198' = 'Kingston'; '859B' = 'Crucial'; '04CB' = 'ADATA'; '04EF' = 'Team Group' }
        $k = $n.Substring(0, 4).ToUpperInvariant()
        if ($jedec.ContainsKey($k)) { return $jedec[$k] }
        return ('unbekannt (Kennung {0})' -f $n)
    }
    if (-not $n -or $n -match '^(Unknown|Undefined|Not Specified)$') { return 'unbekannt' }
    if ($n -match '^G\.?\s?Skill') { return 'G.Skill' }
    if ($n -match '^Micron') { return 'Micron' }
    if ($n -cmatch '^CORSAIR$') { return 'Corsair' }
    return $n
}

# Latenz, die der Hersteller in die Teilenummer schreibt: "CL16", bei G.Skill DDR5 auch tRCD ("CL30-38"); sonst leer
function Get-RamLatenzLautTeil([string]$Teil) {
    $p = ([string]$Teil).Trim().ToUpperInvariant()
    switch -Regex ($p) {
        '^F[345]-\d{4}C(\d{2})' { return ('CL{0}' -f [int]$Matches[1]) }
        '^F5-\d{4}[A-Z](\d{2})(\d{2})[A-Z]' { return ('CL{0}-{1}' -f [int]$Matches[1], [int]$Matches[2]) }
        '^CM[A-Z0-9]*X[345]M\d[A-Z]\d{4}[CZ](\d{2})' { return ('CL{0}' -f [int]$Matches[1]) }
        '^KHX\d{4}C(\d{2})' { return ('CL{0}' -f [int]$Matches[1]) }
        '^KF[345]\d{2}[CS](\d{2})' { return ('CL{0}' -f [int]$Matches[1]) }
        '^(BLS?|CP|CT)\d+G\d{2}C(\d{2})' { return ('CL{0}' -f [int]$Matches[2]) }
        '^TF\w*?\d{4}HC(\d{2})' { return ('CL{0}' -f [int]$Matches[1]) }
        '^AX[45]U\d{4}(C|\d+G)(\d{2})' { return ('CL{0}' -f [int]$Matches[2]) }
    }
    return ''
}

# Kurzfassung der bestückten Module, gleiche zusammengefasst: "2x 16 GB Corsair CMH32GX5M2D6000C36 (CL36)"
function Get-RamModulText($Mods) {
    $g = [ordered]@{}
    foreach ($m in @($Mods)) {
        $teil = ([string]$m.PartNumber).Trim(); $cl = Get-RamLatenzLautTeil $teil
        $t = ('{0} GB {1} {2}{3}' -f [math]::Round([double]$m.Capacity / 1GB), (Get-RamHersteller $m.Manufacturer $teil), $(if ($teil) { $teil } else { 'ohne Teilenummer' }), $(if ($cl) { ' ({0})' -f $cl } else { '' }))
        if ($g.Contains($t)) { $g[$t]++ } else { $g[$t] = 1 }
    }
    return (@($g.Keys | ForEach-Object { '{0}x {1}' -f $g[$_], $_ }) -join '; ')
}

# Zeiten aus dem SPD-Chip (Nanosekunden oder Pikosekunden) in Takte umrechnen. Rundung nach JEDEC (Faktor 0,997), bei DDR5 gibt
# es nur gerade CL-Werte. $Zeilen: Geraet, Name ("tAA (CAS Latency Time)"), Wert. Unplausible Module entfallen.
function ConvertTo-RamTimings($Zeilen) {
    $stufen = 1600, 1866, 2133, 2400, 2666, 2933, 3200, 4000, 4400, 4800, 5200, 5600, 6000, 6400, 6800, 7200, 8000, 8400, 8800
    foreach ($g in @(@($Zeilen) | Where-Object { $_ } | Group-Object { [string]$_.Geraet })) {
        $w = @{}
        foreach ($z in $g.Group) { $k = ([string]$z.Name -split '\s')[0]; if (-not $w.ContainsKey($k)) { $w[$k] = [double]$z.Wert } }
        if (-not ($w['tCKAVGmin'] -gt 0 -and $w['tAA'] -gt 0)) { continue }
        $f = $(if ($w['tCKAVGmin'] -gt 50) { 0.001 } else { 1.0 })
        $tck = $w['tCKAVGmin'] * $f
        if ($tck -lt 0.2 -or $tck -gt 1.5) { continue }
        $mts = 2000 / $tck
        $stufe = @($stufen | Sort-Object { [math]::Abs($_ - $mts) })[0]
        if ([math]::Abs($stufe - $mts) -gt $mts * 0.02) { continue }
        $takte = { param($k) if ($w[$k] -gt 0) { [int][math]::Floor($w[$k] * $f / $tck * 0.997 + 1) } else { 0 } }
        $cl = & $takte 'tAA'; $rcd = & $takte 'tRCD'; $rp = & $takte 'tRP'; $ras = & $takte 'tRAS'
        if ($stufe -ge 4000 -and $cl % 2) { $cl++ }
        if ($cl -lt 9 -or $cl -gt 90) { continue }
        [pscustomobject]@{ Modul = $g.Name; MTs = $stufe; CL = $cl; tRCD = $rcd; tRP = $rp; tRAS = $ras; Text = ('{0}-{1}-{2}-{3}' -f $cl, $rcd, $rp, $ras) }
    }
}
