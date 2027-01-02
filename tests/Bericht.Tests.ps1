# Fachgebiet Bericht: Textbericht, HTML-Bericht (Navigation, Befundfilter, Benchmark-Tabellen, Kurven als SVG mit
# Hinweisen beim Überfahren), KI-Datei, Bewertungswort und Profilkarten sowie das interaktive Dashboard mit dem
# Systemvergleich aus der Datenbank (Export-BenchDashboardData, Verlinkung der Berichte, eingebettete Daten).

BeforeAll {
    . (Join-Path $PSScriptRoot 'Hilfen.ps1')
    $script:KulturVorher = [cultureinfo]::CurrentCulture
    [cultureinfo]::CurrentCulture = 'de-DE'
    $script:PcVorher = $env:COMPUTERNAME

    # Datenordner mit Datenbank und Berichtsordner in TestDrive, gefüllt mit den Praxisläufen aus tests/Daten/Datenbank
    function New-DashboardDaten {
        param([string[]]$Dateien = @('TORRENT_20260930_215900.json', 'LIZZZ_20260930_161500.json', 'DESKTOP-F9HRMRR_20260930_174200.json'))
        $root = Join-Path $TestDrive ('Daten_' + [guid]::NewGuid().ToString('N').Substring(0, 8))
        New-Item -ItemType Directory -Path (Join-Path $root 'Datenbank'), (Join-Path $root 'Berichte') -Force | Out-Null
        foreach ($d in $Dateien) { Copy-Item -LiteralPath (Join-Path (Join-Path $global:MinibenchTestData 'Datenbank') $d) -Destination (Join-Path $root 'Datenbank') }
        return $root
    }
    # Eigener Datenbankeintrag (UTF-8 mit BOM wie in Leos Minibench)
    function Add-DbEintrag([string]$Root, [string]$Datei, [hashtable]$Eintrag) {
        $p = Join-Path (Join-Path $Root 'Datenbank') $Datei
        [IO.File]::WriteAllText($p, ($Eintrag | ConvertTo-Json -Depth 6), (New-Object Text.UTF8Encoding($true)))
        return $p
    }
    function Get-DbPfad([string]$Root, [string]$Datei) { return (Join-Path (Join-Path $Root 'Datenbank') $Datei) }
    function Get-SystemNachName($Daten, [string]$Computer) { return @(@($Daten.Systems) | Where-Object { $_.Computer -eq $Computer })[0] }
    # Daten, die New-BenchDashboardHtml in die Seite eingebettet hat
    function Get-EingebetteteDaten([string]$Html) {
        $m = [regex]::Match($Html, '(?m)^\s*window\.MINIBENCH_DASHBOARD_DATA = (\{.+\});\s*$')
        if (-not $m.Success) { throw 'Keine eingebetteten Dashboard-Daten gefunden.' }
        return ($m.Groups[1].Value | ConvertFrom-Json)
    }
    function Get-Klassen([string]$Html) {
        return @([regex]::Matches($Html, 'class="([^"]+)"') | ForEach-Object { $_.Groups[1].Value -split '\s+' } | Where-Object { $_ } | Select-Object -Unique)
    }
}

AfterAll {
    [cultureinfo]::CurrentCulture = $script:KulturVorher
    $env:COMPUTERNAME = $script:PcVorher
}

Describe 'Textbericht' {
    BeforeAll { Import-MinibenchTestModule -Functions 'Format-Uptime', 'Split-TextLines' }
    It 'Laufzeit ohne "0 Tage" und mit Minuten' {
        MinibenchTest\Format-Uptime ([TimeSpan]::new(0, 5, 21, 0)) | Should -Be '5 Std 21 Min'
        MinibenchTest\Format-Uptime ([TimeSpan]::new(1, 2, 3, 0)) | Should -Be '1 Tag 2 Std 3 Min'
        MinibenchTest\Format-Uptime ([TimeSpan]::new(12, 2, 3, 0)) | Should -Be '12 Tage 2 Std'
    }
    It 'bricht lange Erklärungen an Wortgrenzen auf die Zeilenbreite um' {
        $l = @(MinibenchTest\Split-TextLines ('Wort ' * 40) 30)
        $l.Count | Should -BeGreaterThan 5
        @($l | Where-Object { $_.Length -gt 30 }).Count | Should -Be 0
        ($l -join ' ') | Should -Be (('Wort ' * 40).Trim())
    }
    It 'Kopf nennt die Zuverlässigkeit und bricht ihre Erklärung um (Felder Text und Erklaerung der Bewertung)' {
        $ab = Get-SrcText 'Ablauf/Abschluss.ps1'
        $ab | Should -Match "ZUVERLÄSSIGKEIT: \{0\}' -f \`$script:Stability\.Text"
        $ab | Should -Match 'Split-TextLines \$script:Stability\.Erklaerung'
    }
}

Describe 'HTML-Bericht: Aufbau, Navigation, Befundfilter und Benchmark' {
    BeforeAll {
        Import-MinibenchTestModule -Parts 'Kern\Risiko.ps1', 'Kern\Referenz_Vergleich.ps1', 'Kern\Berichtshilfen.ps1', 'Bericht\Stil.ps1', 'Bericht\Bausteine_Systemvergleich.ps1', 'Bericht\HtmlBericht.ps1' `
            -Functions 'Get-ModeLabel', 'Get-RunRisk', 'Send-GuiEvent', 'New-RenderChartsHtml', 'Get-StabilityAssessment', 'Get-BenchDashboardHtmlTemplate'
        Mock -ModuleName MinibenchTest New-RenderChartsHtml { '<div id="rendertest-attrappe"></div>' }
        $env:COMPUTERNAME = 'ULB-PC10039'

        # Bericht mit Befunden, Testergebnis, Absturzabbild und Detailabschnitt; wahlweise mit Benchmark und Zuverlässigkeit
        function New-TestBericht([switch]$Benchmark, [switch]$Zuverlaessigkeit, [switch]$RefGespeichert) {
            $pfad = Join-Path $TestDrive ('Bericht_' + [guid]::NewGuid().ToString('N').Substring(0, 8) + '.html')
            & (Get-Module MinibenchTest) {
                param($Pfad, $Bench, $Stab, $RefNeu)
                $script:Facts = [ordered]@{ 'Betriebssystem' = 'Windows 11 Pro 25H2'; 'Laufzeit' = '5 Std 21 Min' }
                $script:Report = New-Object System.Text.StringBuilder
                [void]$script:Report.AppendLine('=' * 100).AppendLine('  System und Betriebssystem').AppendLine('=' * 100).AppendLine('  Windows 11 Pro')
                $script:TestResults = @([pscustomobject]@{ Test = 'Systemdateien (SFC)'; Ergebnis = 'OK'; Details = 'keine Verletzungen' })
                $script:Timings = @([pscustomobject]@{ Abschnitt = 'Diagnose'; Dauer = '00:12:00' })
                $script:BatteryInfo = @(); $script:BenchSensorRows = @(); $script:BenchRefRows = @(); $script:OptLog = @(); $script:CmpRows = @(); $script:LoadSeries = @(); $script:LoadParts = @()
                $script:Minidumps = @([pscustomobject]@{ Zeit = (Get-Date '2026-09-29 18:12'); Datei = '092926-1.dmp'; Bugcheck = '0x1A'; Name = 'MEMORY_MANAGEMENT'; Parameter1 = '0x41792'; Parameter2 = '0x0'; Parameter3 = '0x0'; Parameter4 = '0x0'; Empfehlung = 'Memory Management: RAM prüfen' })
                $script:Stability = $null
                if ($Stab) {
                    $rec = @(1..12 | ForEach-Object { [pscustomobject]@{ SourceName = 'Application Error'; EventIdentifier = 1000; ProductName = 'PowerToys.QuickAccess.exe'; Message = '' } })
                    $script:Stability = Get-StabilityAssessment 5.24 $rec 28
                }
                $script:RefSavedNow = [bool]$RefNeu
                $script:Ref = $script:RefNone
                $script:BenchResults = @(); $script:BenchDisks = @(); $script:BenchHead = @{}
                if ($Bench) {
                    $script:BenchResults = @(
                        [pscustomobject]@{ Gruppe = 'CPU'; Key = 'CPU|ST'; RefKey = 'CPU|ST'; Messung = 'Einzelkern'; Anzeige = '3.086 Punkte'; Index = 112; Status = 'OK'; RefPct = 104; Referenz = '104 %'; Vergleich = '+3 %'; Hinweis = '' }
                        [pscustomobject]@{ Gruppe = 'CPU'; Key = 'CPU|MT'; RefKey = 'CPU|MT'; Messung = 'Alle Kerne'; Anzeige = '38.101 Punkte'; Index = 108; Status = 'OK'; RefPct = 98; Referenz = '98 %'; Vergleich = ''; Hinweis = '' }
                        [pscustomobject]@{ Gruppe = 'RAM'; Key = 'RAM|Lesen'; RefKey = 'RAM|Lesen'; Messung = 'Lesen'; Anzeige = '61,9 GB/s'; Index = 120; Status = 'OK'; RefPct = 100; Referenz = '100 %'; Vergleich = ''; Hinweis = '' }
                        [pscustomobject]@{ Gruppe = 'GPU'; Key = 'GPU|REND'; RefKey = 'GPU|REND'; Messung = 'Rendertest'; Anzeige = '412 Bilder/s'; Index = 130; Status = 'OK'; RefPct = 120; Referenz = '120 %'; Vergleich = ''; Hinweis = '' })
                    $script:BenchDisks = @([pscustomobject]@{ Laufwerk = 'SAMSUNG MZVL21T0HCLR (C:)'; Klasse = 'NVMe PCIe 4.0'; SR = 6684; SW = 3739; R1 = 18330; R8 = 159397; W1 = 54971; Index = 105; Status = 'OK'; RefPct = 101; Referenz = '101 %'; Hinweis = ''; Vergleich = '' })
                    $script:BenchHead = @{ 'CPU' = 'AMD Ryzen 5 7600X' }
                }
                $sorted = @(
                    [pscustomobject]@{ Stufe = 'KRITISCH'; Bereich = 'Stabilität'; Befund = 'Bluescreen 0x1A <MEMORY_MANAGEMENT> & Neustart' }
                    [pscustomobject]@{ Stufe = 'WARNUNG'; Bereich = 'Datenträger'; Befund = 'SATA-Controller Reset (storahci 129): 207x' }
                    [pscustomobject]@{ Stufe = 'INFO'; Bereich = 'RAM'; Befund = 'Nur ein Modul verbaut' })
                New-HtmlReport -Path $Pfad -Sorted $sorted -NK 1 -NW 1 -NI 1 -Start (Get-Date '2026-10-03 09:00') -End (Get-Date '2026-10-03 09:42')
            } $pfad $Benchmark.IsPresent $Zuverlaessigkeit.IsPresent $RefGespeichert.IsPresent
            return [IO.File]::ReadAllText($pfad, [Text.Encoding]::UTF8)
        }
        $script:Html = New-TestBericht -Benchmark -Zuverlaessigkeit
    }

    It 'jeder Abschnitt gehört zu einem Ziel der Navigation' {
        $nav = [regex]::Match($script:Html, '<nav class="report-nav">.*?</nav>').Value
        $ziele = @([regex]::Matches($nav, "switchSection\('(\w+)'") | ForEach-Object { $_.Groups[1].Value })
        foreach ($z in 'all', 'system', 'benchmark', 'befunde', 'hardware', 'sensoren') { $ziele | Should -Contain $z }
        $abschnitte = @([regex]::Matches($script:Html, '<section\b[^>]*>') | ForEach-Object { $_.Value })
        $abschnitte.Count | Should -BeGreaterThan 5
        foreach ($s in $abschnitte) {
            $m = [regex]::Match($s, 'data-section="(\w+)"')
            $m.Success | Should -BeTrue -Because $s
            $ziele | Should -Contain $m.Groups[1].Value
        }
    }
    It 'Befunde stehen in einer nach Stufe filterbaren Tabelle, ohne Freitextsuche' {
        $chips = @([regex]::Matches($script:Html, '<button type="button" class="fchip[^"]*" data-level="(\w+)"') | ForEach-Object { $_.Groups[1].Value })
        $chips | Should -Be @('all', 'KRITISCH', 'WARNUNG', 'INFO')
        $tab = [regex]::Match($script:Html, '<table id="befundeTable">.*?</table>').Value
        $stufen = @([regex]::Matches($tab, '<td data-level="(\w+)"') | ForEach-Object { $_.Groups[1].Value })
        $stufen | Should -Be @('KRITISCH', 'WARNUNG', 'INFO')
        $script:Html | Should -Not -Match '<input\b|id="befundSearch"'
    }
    It 'jedes Element, das das Berichtsskript über die id anspricht, steht im Bericht' {
        $js = MinibenchTest\Get-ReportJs
        $ids = @([regex]::Matches($js, "getElementById\('([^']+)'\)") | ForEach-Object { $_.Groups[1].Value } | Select-Object -Unique)
        $ids.Count | Should -BeGreaterThan 3
        foreach ($id in $ids) { $script:Html | Should -Match ('id="{0}"' -f [regex]::Escape($id)) -Because $id }
        foreach ($f in 'switchSection', 'setLevelFilter', 'filterBefunde', 'initBefundCounts') { $script:Html | Should -Match ('function {0}\(' -f $f) }
    }
    It 'Texte der Befunde und Absturzabbilder werden maskiert' {
        $script:Html | Should -Match 'Bluescreen 0x1A &lt;MEMORY_MANAGEMENT&gt; &amp; Neustart'
        $script:Html | Should -Not -Match '<MEMORY_MANAGEMENT>'
        $script:Html | Should -Match '<code>092926-1\.dmp</code>'
        $script:Html | Should -Match 'Memory Management: RAM prüfen'
    }
    It 'Zuverlässigkeit als Karte und mit Erklärung der Ursachen' {
        $script:Html | Should -Match '<div class="card st info"><b>5,2</b><span>Zuverlässigkeit von 10 \(mittel\)</span></div>'
        $script:Html | Should -Match '<h2>Zuverlässigkeit 5,2 von 10</h2><p>Windows bewertet die Stabilität'
        $script:Html | Should -Match '12x Programmabsturz \(meist PowerToys\.QuickAccess\.exe\)'
        $ohne = New-TestBericht
        $ohne | Should -Not -Match 'Zuverlässigkeit'
    }
    It 'Benchmark: Gruppen als Tabelle mit Messung, Wert, Index, Vergleich und Ergebnis' {
        $script:Html | Should -Match '<th>Messung</th><th class="r">Wert</th><th>Index</th><th>Vergleich</th><th>Ergebnis</th>'
        $script:Html | Should -Match '<div class="comp-title">AMD Ryzen 5 7600X</div>'
        $script:Html | Should -Match '<b>101 %</b> &middot; <span class="pword">Sehr gut</span>'
        foreach ($g in 'CPU', 'RAM', 'GPU', 'Laufwerke') { $script:Html | Should -Match ('<details class="grp" id="bg-{0}"' -f $g) }
        $script:Html | Should -Match '<div id="rendertest-attrappe"></div>'
    }
    It 'ohne Benchmark kein Benchmark-Abschnitt' {
        $ohne = New-TestBericht
        $ohne | Should -Not -Match '<h2>Leistung \(Benchmark\)</h2>'
        $ohne | Should -Not -Match 'Gesamtleistung'
    }
    It 'Referenz in diesem Lauf gespeichert: Hinweis statt Prozentwerten' {
        $h = New-TestBericht -Benchmark -RefGespeichert
        $h | Should -Match 'Diese Prüfung wurde als Referenz gespeichert; ab der nächsten Prüfung ist dieser PC 100 %\.'
        (New-TestBericht -Benchmark) | Should -Match 'Keine Referenz festgelegt'
    }
    It 'Vergleichsdashboard: Link mit diesem PC, das Dashboard wertet den Parameter system aus' {
        $script:Html | Should -Match ('href="\.\./Dashboard\.html\?system={0}" class="tab-btn btn-dash"' -f [regex]::Escape([uri]::EscapeDataString($env:COMPUTERNAME)))
        MinibenchTest\Get-BenchDashboardHtmlTemplate | Should -Match "urlParams\.get\('system'\)"
    }
    It 'Navigation, Filterleiste und Kurven-Hinweis haben Stilregeln' {
        $css = MinibenchTest\Get-ReportCss
        $nav = [regex]::Match($script:Html, '<nav class="report-nav">.*?</nav>').Value
        $filter = [regex]::Match($script:Html, '<div class="filter-bar">.*?<span id="befundCount"[^>]*></span></div>').Value
        $filter | Should -Not -BeNullOrEmpty
        $klassen = @(Get-Klassen $nav) + @(Get-Klassen $filter)
        # den Kurven-Hinweis legt das Berichtsskript an
        (MinibenchTest\Get-ReportJs) | Should -Match "tip\.className = 'chart-tooltip'"
        $klassen += 'chart-tooltip', 'hit'
        $klassen.Count | Should -BeGreaterThan 8
        foreach ($k in ($klassen | Select-Object -Unique)) { $css | Should -Match ('\.{0}\b' -f [regex]::Escape($k)) -Because $k }
    }
}

Describe 'Kurven im HTML-Bericht (SVG)' {
    BeforeAll {
        Import-MinibenchTestModule -Functions 'New-LoadChartsHtml', 'New-MultiLineSvg', 'New-LineSvg', 'Get-ChartScale', 'Get-ChartMarkLayout', 'ConvertTo-HtmlText', 'Get-TelemetryTip'
        function New-Messreihe([int]$Anzahl, [int]$Abstand, [scriptblock]$CpuLast) {
            return @(for ($i = 0; $i -lt $Anzahl; $i++) {
                [pscustomobject]@{ T = $Abstand * $i; MHz = 3000 + 50 * $i; CpuMHz = 4000 + 20 * $i; CpuTemp = 60 + 3 * $i; CpuTempQ = 'LHM'; CpuW = 20 + $i; Temp = $null; GpuTemp = $null; GpuMHz = $null; GpuW = $null
                    IGpuTemp = $null; IGpuMHz = $null; IGpuW = $null; Fan = $null; DiskTemp = $null; GpuLoad = $null; IGpuLoad = $null; Fps = $null; Fps2 = $null; Cpu = [bool](& $CpuLast $i) }
            })
        }
        function Get-Teilstriche([string]$Svg) { return @([regex]::Matches($Svg, 'text-anchor="end" dominant-baseline="middle">([^<]+)</text>') | ForEach-Object { $_.Groups[1].Value }) }
    }
    It 'Benchmark: Kurven der Sensoren mit Marken je Abschnitt, TjMax als Linie, ohne Drosselnachweis' {
        $s = New-Messreihe 12 2 { $false }
        $h = MinibenchTest\New-LoadChartsHtml -Series $s -Throttle $null -Abort $null -Limits ([pscustomobject]@{ Cpu = 0; Gpu = 0; TjMax = 100 }) -Marken @(@{ T = 10; Label = 'Arbeitsspeicher' }) -GpuLoad @()
        foreach ($t in 'Temperatur \(°C\)', 'Takt \(MHz\)', 'Leistung \(W\)') { $h | Should -Match ('<h3>{0}</h3>' -f $t) }
        $h | Should -Match '<text class="mk"[^>]*>Arbeitsspeicher</text>'
        $h | Should -Match 'TjMax 100 °C'
        $h | Should -Not -Match 'Drosselnachweis'
        $h | Should -Not -Match 'Abbruchschwelle'
    }
    It 'Lasttest: Marken für das Ende der CPU-Last und für den Abbruch' {
        $s = New-Messreihe 12 3 { param($i) $i -lt 8 }
        MinibenchTest\New-LoadChartsHtml -Series $s -Throttle $null -Abort $null -Limits $null -GpuLoad @() | Should -Match '>CPU-Last Ende<'
        $h2 = MinibenchTest\New-LoadChartsHtml -Series $s -Throttle $null -Abort ([pscustomobject]@{ T = 15; Grund = 'x' }) -Limits $null -GpuLoad @()
        $h2 | Should -Match '>Abbruch<'
        $h2 | Should -Not -Match 'CPU-Last Ende'
    }
    It 'Achse: halbe Schritte mit Nachkommastelle, keine doppelten Beschriftungen' {
        $s = MinibenchTest\Get-ChartScale 60 61.8
        $s.Step | Should -Be 0.5
        $lab = @($s.Ticks | ForEach-Object { $_.ToString($s.Format, [Globalization.CultureInfo]::InvariantCulture) })
        @($lab | Select-Object -Unique).Count | Should -Be $lab.Count
        $lab[0] | Should -Be '60.0'
    }
    It 'Achse: ganzzahlige Messreihen bekommen mindestens Schritt 1' {
        $s = MinibenchTest\Get-ChartScale 60 62 -Integer
        $s.Step | Should -Be 1
        $s.Format | Should -Be 'N0'
    }
    It 'Achse: Schritt 2,5 wird mit Nachkommastelle beschriftet, ganzzahlige Reihen meiden 2,5' {
        $s = MinibenchTest\Get-ChartScale -5 5
        $s.Step | Should -Be 2.5
        $s.Format | Should -Be 'N1'
        (MinibenchTest\Get-ChartScale 40 50 -Integer).Step | Should -Not -Be 2.5
    }
    It 'nahe Marken landen in getrennten Zeilen, am rechten Rand links der Linie' {
        $fx = { param($t) 70 + $t / 300 * 870 }
        $m = @(MinibenchTest\Get-ChartMarkLayout @(@{ T = 100; Label = 'Arbeitsspeicher' }, @{ T = 110; Label = 'Grafik' }, @{ T = 299; Label = 'Ende' }) 70 940 14 $fx 300)
        $m[0].Y | Should -Not -Be $m[1].Y
        $m[2].Anchor | Should -Be 'end'
        $svg = MinibenchTest\New-MultiLineSvg @(@{ Name = 'CPU'; Cls = 's1'; Points = @([pscustomobject]@{ T = 0; V = 60.5 }, [pscustomobject]@{ T = 300; V = 61.5 }) }) '°C' @() @(@{ T = 100; Label = 'Arbeitsspeicher' }, @{ T = 110; Label = 'Grafik' })
        $y = @([regex]::Matches($svg, '<text class="mk"[^>]*y="(\d+)"') | ForEach-Object { $_.Groups[1].Value })
        $y.Count | Should -Be 2
        @($y | Select-Object -Unique).Count | Should -Be 2
    }
    It 'Bilder/s beginnen bei 0 (<Funktion>)' -ForEach @(
        @{ Funktion = 'New-MultiLineSvg' }
        @{ Funktion = 'New-LineSvg' }
    ) {
        $pts = @([pscustomobject]@{ T = 0; V = 39.5 }, [pscustomobject]@{ T = 1; V = 41.2 }, [pscustomobject]@{ T = 2; V = 40.8 })
        $svg = $(if ($Funktion -eq 'New-LineSvg') { MinibenchTest\New-LineSvg $pts 'Bilder/s' } else { MinibenchTest\New-MultiLineSvg @(@{ Name = 'GPU'; Cls = 's2'; Points = $pts }) 'Bilder/s' })
        $tick = @(Get-Teilstriche $svg)
        $tick | Should -Contain '0'
        # ohne Nulllinie begänne die Achse knapp unter 39,5
        $tick | Should -Not -Contain '39'
    }
    It 'Punkte mit eigenem Hinweis: Hinweis maskiert in data-tip, Titel ohne HTML' {
        $pts = @([pscustomobject]@{ T = 0; V = 60; Tip = '<b>Start</b><div>CPU 60 °C</div>' }, [pscustomobject]@{ T = 10; V = 70; Tip = $null })
        $svg = MinibenchTest\New-MultiLineSvg @(@{ Name = 'CPU'; Cls = 's1'; Points = $pts }) '°C'
        $hits = @([regex]::Matches($svg, '<circle class="hit s1"[^>]*data-tip="([^"]*)"><title>([^<]*)</title>'))
        $hits.Count | Should -Be 2
        $hits[0].Groups[1].Value | Should -Be '&lt;b&gt;Start&lt;/b&gt;&lt;div&gt;CPU 60 °C&lt;/div&gt;'
        $hits[0].Groups[2].Value | Should -Match '^Start\W+CPU 60 °C$'
        $hits[1].Groups[1].Value | Should -Match '^0:10 min  ·  CPU: 70 °C$'
    }
    It 'Hinweis eines Messpunkts nennt Zeit, Temperatur in °C, Takt in GHz und Leistung in W' {
        $tip = MinibenchTest\Get-TelemetryTip ([pscustomobject]@{ T = 75; CpuTemp = 81.5; CpuMHz = 4200; CpuW = 35; GpuTemp = 64; GpuMHz = $null; GpuW = $null; GpuLoad = $null; Fps = $null; Fan = 1450; DiskMBs = $null })
        $tip | Should -Match '01:15 min \(75 s\)'
        $tip | Should -Match 'CPU: 81,5 °C'
        $tip | Should -Match 'GPU: 64,0 °C'
        $tip | Should -Match 'CPU-Takt: 4,20 GHz'
        $tip | Should -Match 'CPU-Paket: 35,0 W'
        $tip | Should -Match 'Lüfter: 1\.450 U/min'
        $tip | Should -Not -Match 'Bilder/s|GPU-Auslastung'
    }
    It 'Kurven des Lasttests tragen den Hinweis je Messpunkt' {
        $s = New-Messreihe 6 2 { $true }
        $h = MinibenchTest\New-LoadChartsHtml -Series $s -Throttle $null -Abort $null -Limits $null -Marken @() -GpuLoad @()
        $h | Should -Match 'data-tip="[^"]*CPU-Takt: 4,02 GHz[^"]*CPU-Paket: 21,0 W'
    }
}

Describe 'Laufdatei (zugleich Datei für die KI)' {
    BeforeAll {
        Import-MinibenchTestModule -Parts 'Kern\Modulvertrag.ps1' -Functions 'Get-KiPrompt', 'New-Laufdatei', 'Protect-Text', 'Add-Private', 'Get-ModeLabel', 'Get-StabilityAssessment', 'Get-ShortText' `
            -Setup "`$script:Private = New-Object 'System.Collections.Generic.Dictionary[string,string]'; `$script:UserNames = @()"
        $script:P = MinibenchTest\Get-KiPrompt
    }
    It 'verlangt je Schritt den Klickpfad und einen fertigen Befehlsblock mit Prüfung und Rückweg' {
        $script:P | Should -Match 'In der Oberfläche: der genaue Klickpfad'
        $script:P | Should -Match 'Sofort per PowerShell: ein fertiger Befehlsblock'
        $script:P | Should -Match 'keine Platzhalter'
        $script:P | Should -Match 'Befehl zum Rückgängigmachen'
        $script:P | Should -Match 'Zum Schluss von C alle PowerShell-Befehle noch einmal in einem einzigen Block'
        $script:P | Should -Not -Match '(?m)^F\. '
    }
    It 'nennt alle Aufgaben der Wartung aus dem Modulvertrag' {
        $titel = @((MinibenchTest\Get-ModuleContract 'Wartung').Schritte | ForEach-Object { $_.Titel })
        $titel.Count | Should -BeGreaterThan 3
        $script:P | Should -Match 'Aufgaben der Wartung in Leos Minibench \(Seite Wartung'
        $script:P | Should -Not -Match 'Seite Reparatur'
        foreach ($t in $titel) { $script:P | Should -Match ([regex]::Escape($t)) }
    }
    It 'erklärt die Unterbrechungsmessung' { $script:P | Should -Match 'Unterbrechungen der Last' }
    It 'ohne Spiegelstriche als Aufzählung' { @($script:P -split "`r?`n" | Where-Object { $_ -match '^\s*- ' }).Count | Should -Be 0 }
    It 'Überblick nennt Zuverlässigkeit mit Ursachen, Absturzabbilder mit Empfehlung, der PC-Name ist unkenntlich' {
        $env:COMPUTERNAME = 'ULB-PC10039'
        & (Get-Module MinibenchTest) {
            $rec = @(1..7 | ForEach-Object { [pscustomobject]@{ SourceName = 'Application Error'; EventIdentifier = 1000; ProductName = 'PowerToys.QuickAccess.exe'; Message = '' } }) +
                @([pscustomobject]@{ SourceName = 'EventLog'; EventIdentifier = 6008; ProductName = 'Windows'; Message = '' })
            $script:Stability = Get-StabilityAssessment 5.24 $rec 28
            $script:Facts = [ordered]@{ 'Computer' = 'ULB-PC10039' }
            $script:Minidumps = @([pscustomobject]@{ Datum = (Get-Date '2026-09-29 18:12'); Datei = '092926-1.dmp'; BugcheckCode = '0x133'; Name = 'DPC_WATCHDOG_VIOLATION'; Parameter1 = '0x1'; Parameter2 = '0x1E00'; Parameter3 = '0x0'; Parameter4 = '0x0'; Empfehlung = 'DPC Watchdog: SSD-Firmware aktualisieren' })
            $script:BatteryInfo = @(); $script:BenchSensorRows = @(); $script:OptLog = @(); $script:TestResults = @(); $script:BenchResults = @(); $script:BenchDisks = @(); $script:CmpRows = @(); $script:LoadSeries = @(); $script:LoadParts = @(); $script:RepairLog = @()
        }
        $sorted = @([pscustomobject]@{ Stufe = 'KRITISCH'; Bereich = 'Stabilität'; Befund = 'Bluescreen auf ULB-PC10039' })
        $t = MinibenchTest\New-Laufdatei -Path '' -Sorted $sorted -NK 1 -NW 0 -NI 0 -Start (Get-Date '2026-10-03 09:00') -End (Get-Date '2026-10-03 09:42') -Compact
        $t | Should -Match 'AUFTRAG AN DIE KI'
        $t | Should -Match 'Zuverlässigkeit       : 5,2 von 10 \(mittel\); 1x Windows-Fehler \(Absturz oder unerwartetes Ausschalten\), 7x Programmabsturz \(meist PowerToys\.QuickAccess\.exe\)'
        $t | Should -Match '#  ABSTURZABBILDER'
        $t | Should -Match '29\.09\.2026 18:12 \| Datei: 092926-1\.dmp \| Stoppcode: 0x133 \(DPC_WATCHDOG_VIOLATION\) \| Parameter: 0x1, 0x1E00'
        $t | Should -Match 'Empfehlung: DPC Watchdog'
        $t | Should -Match '\[KRITISCH\] Stabilität: Bluescreen auf <PC>'
        $t | Should -Not -Match 'ULB-PC10039'
        $t | Should -Not -Match 'VOLLSTÄNDIGER BERICHT'
    }
}

Describe 'Laufdatei: schreiben und wieder lesen (ab v4.24)' {
    BeforeAll {
        Import-MinibenchTestModule -Parts 'Kern\Modulvertrag.ps1', 'Kern\Laufdatei.ps1' -Functions 'Get-KiPrompt', 'New-Laufdatei', 'Protect-Text', 'Add-Private', 'Get-ModeLabel', 'Get-ShortText' `
            -Setup "`$script:Private = New-Object 'System.Collections.Generic.Dictionary[string,string]'; `$script:UserNames = @()"
        $env:COMPUTERNAME = 'ULB-PC10039'
        $script:Ord = Join-Path $TestDrive 'Lauf'; $roh = Join-Path $script:Ord 'Anhang'; New-Item -ItemType Directory $roh -Force | Out-Null
        [IO.File]::WriteAllText((Join-Path $roh 'Benchmark.csv'), "Gruppe;Messung`r`nCPU;Mehrkern", [Text.Encoding]::UTF8)
        [IO.File]::WriteAllText((Join-Path $roh 'Lasttest-Verlauf.csv'), ((@('T;MHz;Temp') + @(1..5000 | ForEach-Object { '{0};{1};{2}' -f $_, 3000, $(if ($_ -eq 4711) { '99,5' } else { '60' }) })) -join "`r`n"), [Text.Encoding]::UTF8)
        [IO.File]::WriteAllText((Join-Path $roh 'Konsole.log'), ('x' * 50000), [Text.Encoding]::UTF8)
        $script:Db = Join-Path $script:Ord 'db.json'
        [IO.File]::WriteAllText($script:Db, "{`r`n    `"Format`":  `"PC-Diagnose-DB/2`",`r`n    `"Computer`":  `"ULB-PC10039`",`r`n    `"Seriennummer`":  `"S4EWNX0R123456`"`r`n}")
        MinibenchTest\Add-Private 'S4EWNX0R123456' 'SERIENNR'
        Set-ModuleVar 'RawDir' $roh; Set-ModuleVar 'OutputDir' $script:Ord
        & (Get-Module MinibenchTest) {
            $script:Facts = [ordered]@{ 'Computer' = 'ULB-PC10039' }; $script:Stability = $null; $script:Minidumps = @(); $script:BatteryInfo = @(); $script:BenchSensorRows = @(); $script:OptLog = @(); $script:TestResults = @(); $script:BenchResults = @(); $script:BenchDisks = @(); $script:CmpRows = @(); $script:LoadSeries = @(); $script:LoadParts = @(); $script:RepairLog = @()
            $script:Timings = @([pscustomobject]@{ Abschnitt = 'System'; Dauer = '00:00:03' })
            $script:Report = New-Object System.Text.StringBuilder; [void]$script:Report.AppendLine('Computername : ULB-PC10039'); [void]$script:Report.AppendLine("Laufwerk$([char]0)$([char]0) S4EWNX0R123456")
        }
        $script:Dat = Join-Path $script:Ord 'Lauf_20261231_1507.txt'
        $script:Text = MinibenchTest\New-Laufdatei -Path $script:Dat -Sorted @([pscustomobject]@{ Stufe = 'INFO'; Bereich = 'Start'; Befund = 'Text' }) -NK 0 -NW 0 -NI 1 -Start (Get-Date '2026-12-31 15:07') -End (Get-Date '2026-12-31 15:16') -RawBudget 10000 -DbDatei $script:Db
        $script:L = MinibenchTest\Read-Laufdatei $script:Dat
    }
    It 'nennt Version, Module und Datum und ist als vollständig erkennbar' {
        $script:L.Version | Should -Be (Get-ModuleVar 'ScriptVersion')
        $script:L.Datum | Should -Be '2026-12-31 15:07'
        $script:L.Vollstaendig | Should -BeTrue
        MinibenchTest\Get-Laufdatei $script:Ord | Should -Be $script:Dat
        MinibenchTest\Test-LaufOrdner $script:Ord | Should -BeTrue
    }
    It 'die Messreihen der Ergebnisseite stehen trotz Größenbegrenzung darin, die Konsole nicht' {
        $script:L.Dateien['Benchmark.csv'] | Should -Be "Gruppe;Messung`r`nCPU;Mehrkern"
        $z = @(MinibenchTest\Get-LaufdateiZeilen $script:Ord 'Lasttest-Verlauf.csv')
        $z.Count | Should -BeGreaterThan 1500; $z.Count | Should -BeLessThan 2010
        $z | Should -Contain '4711;3000;99,5' -Because 'die Spitze darf beim Ausdünnen nicht verloren gehen'
        $z[-1] | Should -Be '5000;3000;60'
        $script:L.Dateien['Konsole.log'].Length | Should -BeLessOrEqual 10000
    }
    It 'enthält keine Namen, Seriennummern und Nullzeichen; die Zuordnung steht nur im Datenbankeintrag' {
        $script:Text | Should -Not -Match 'ULB-PC10039|S4EWNX0R123456'
        $script:Text.IndexOf([char]0) | Should -Be -1
        MinibenchTest\Get-LaufdateiBericht $script:Dat | Should -Match '(?s)DIAGNOSEBERICHT   <PC>.*Zeitbedarf der Abschnitte.*Computername : <PC>'
        $o = @($script:L.Abschnitte.Keys | Where-Object { $_ -like 'DATENBANKEINTRAG*' })[0]
        ($script:L.Abschnitte[$o] | ConvertFrom-Json).Seriennummer | Should -Be '<SERIENNR-1>'
        MinibenchTest\Add-DbPlatzhalter $script:Db (Get-ModuleVar 'PlatzhalterZuordnung') | Should -BeTrue
        $e = [IO.File]::ReadAllText($script:Db) | ConvertFrom-Json
        $e.Computer | Should -Be 'ULB-PC10039'
        $e.Platzhalter.'<PC>' | Should -Be 'ULB-PC10039'
        $e.Platzhalter.'<SERIENNR-1>' | Should -Be 'S4EWNX0R123456'
        MinibenchTest\Add-DbPlatzhalter $script:Db (Get-ModuleVar 'PlatzhalterZuordnung') | Should -BeFalse -Because 'ein zweiter Aufruf ändert nichts'
    }
    It 'eine abgeschnittene Datei gilt als unvollständig' {
        $k = Join-Path $TestDrive 'Lauf_kurz.txt'; [IO.File]::WriteAllText($k, $script:Text.Substring(0, $script:Text.Length - 300), [Text.Encoding]::UTF8)
        (MinibenchTest\Read-Laufdatei $k).Vollstaendig | Should -BeFalse
    }
}

Describe 'Bewertungswort und Profilkarten' {
    BeforeAll {
        Import-MinibenchTestModule -Parts 'Kern\Referenz_Vergleich.ps1', 'Bericht\Bausteine_Systemvergleich.ps1' -Functions 'ConvertTo-HtmlText'
        function Set-Bench([hashtable]$Pct) {
            $r = @()
            foreach ($k in 'CPU|ST', 'CPU|MT', 'RAM|Lesen', 'GPU|REND') {
                if ($Pct.ContainsKey($k)) { $r += [pscustomobject]@{ Gruppe = ($k -split '\|')[0]; Key = $k; RefKey = $k; Status = 'OK'; RefPct = $Pct[$k] } }
            }
            Set-ModuleVar 'BenchResults' $r
            Set-ModuleVar 'BenchDisks' $(if ($Pct.ContainsKey('DISK')) { @([pscustomobject]@{ Laufwerk = 'C:'; Status = 'OK'; RefPct = $Pct['DISK'] }) } else { @() })
        }
        function Get-Karten([string]$Html) {
            $k = [ordered]@{}
            foreach ($m in [regex]::Matches($Html, '<h4>\S+ ([^<]+)</h4><div class="big">(\d+)<small> %</small></div><div class="pword">([^<]+)</div>')) { $k[$m.Groups[1].Value] = @([int]$m.Groups[2].Value, $m.Groups[3].Value) }
            return $k
        }
    }
    It '<Pct> % heißt <Wort>' -ForEach @(
        @{ Pct = 120; Wort = 'Hervorragend' }, @{ Pct = 115; Wort = 'Hervorragend' }, @{ Pct = 114.9; Wort = 'Sehr gut' }, @{ Pct = 100; Wort = 'Sehr gut' }
        @{ Pct = 99.9; Wort = 'Gut' }, @{ Pct = 85; Wort = 'Gut' }, @{ Pct = 84.9; Wort = 'Durchschnittlich' }, @{ Pct = 70; Wort = 'Durchschnittlich' }
        @{ Pct = 69.9; Wort = 'Mäßig' }, @{ Pct = 50; Wort = 'Mäßig' }, @{ Pct = 49.9; Wort = 'Unterdurchschnittlich' }, @{ Pct = 0; Wort = 'Unterdurchschnittlich' }
    ) {
        MinibenchTest\Get-BenchRatingWord $Pct | Should -Be $Wort
        MinibenchTest\Get-Bewertungswort $Pct | Should -Be $Wort
    }
    It 'ohne Wert kein Bewertungswort' {
        MinibenchTest\Get-BenchRatingWord $null | Should -Be ''
        MinibenchTest\Get-BenchRatingWord '' | Should -Be ''
    }
    It 'Profilkarten erst ab drei Bereichen mit Referenzwert' {
        Set-Bench @{}
        MinibenchTest\New-ProfileCards | Should -Be ''
        Set-Bench @{ 'CPU|ST' = 100; 'CPU|MT' = 100; 'GPU|REND' = 100 }
        MinibenchTest\New-ProfileCards | Should -Be ''
        Set-Bench @{ 'CPU|ST' = 100; 'CPU|MT' = 100; 'GPU|REND' = 100; 'RAM|Lesen' = 100 }
        @((Get-Karten (MinibenchTest\New-ProfileCards)).Keys) | Should -Be @('Gaming', 'Büro/Desktop', 'Workstation')
    }
    It 'Referenzniveau in allen Bereichen ergibt 100 % und Sehr gut in jedem Profil' {
        Set-Bench @{ 'CPU|ST' = 100; 'CPU|MT' = 100; 'GPU|REND' = 100; 'RAM|Lesen' = 100; 'DISK' = 100 }
        $k = Get-Karten (MinibenchTest\New-ProfileCards)
        foreach ($p in 'Gaming', 'Büro/Desktop', 'Workstation') { $k[$p][0] | Should -Be 100; $k[$p][1] | Should -Be 'Sehr gut' }
    }
    It 'doppelte Grafikleistung hebt Gaming am stärksten, Büro am wenigsten (Gewichte 3 : 1 : 0,5)' {
        Set-Bench @{ 'CPU|ST' = 100; 'CPU|MT' = 100; 'GPU|REND' = 200; 'RAM|Lesen' = 100; 'DISK' = 100 }
        $k = Get-Karten (MinibenchTest\New-ProfileCards)
        $k['Gaming'][0] | Should -Be 146
        $k['Workstation'][0] | Should -Be 107
        $k['Büro/Desktop'][0] | Should -Be 105
        $k['Gaming'][1] | Should -Be 'Hervorragend'
    }
}

Describe 'Interaktives Dashboard' {
    BeforeAll {
        Import-MinibenchTestModule -Parts 'Kern\Laufdatei.ps1', 'Kern\Berichtshilfen.ps1', 'Kern\Referenzen_Eingebettet.ps1', 'Bericht\Bausteine_Dashboard.ps1'
        $script:Root = New-DashboardDaten
        $script:Daten = MinibenchTest\Export-BenchDashboardData -DatabaseDir $script:Root -ReportDir (Join-Path $script:Root 'Berichte')
        # Datenordner mit Lasttest-Verlauf.csv im Berichtsordner (PC-T) und einem Lauf ohne Verlaufsdatei (PC-K)
        $script:RootCsv = New-DashboardDaten @()
        $ordner = Join-Path (Join-Path $script:RootCsv 'Berichte') 'PC-T_20261001_1200'
        New-Item -ItemType Directory -Path $ordner -Force | Out-Null
        $zeilen = @('T;MHz;CpuTemp;GpuTemp;CpuW;Fps;GpuMHz;GpuW;IGpuTemp;IGpuMHz;IGpuW') + @(for ($i = 0; $i -lt 8; $i++) { '{0};{1};{2};{3};{4};{5};{6};{7};{8};{9};{10}' -f (2 * $i), (3800 + 50 * $i), ('{0},5' -f (60 + $i)), (50 + $i), ('{0},2' -f (80 + $i)), $(if ($i) { 100 + $i } else { '' }), (1500 + 10 * $i), (120 + $i), ('{0},5' -f (45 + $i)), (1100 + 10 * $i), (25 + $i) })
        [IO.File]::WriteAllLines((Join-Path $ordner 'Lasttest-Verlauf.csv'), [string[]]$zeilen, (New-Object Text.UTF8Encoding($true)))
        Add-DbEintrag $script:RootCsv 'PC-T.json' @{ Format = 'PC-Diagnose-DB/2'; Name = 'PC-T'; Computer = 'PC-T'; Datum = '2026-10-01 12:00'; Ordner = 'Berichte\PC-T_20261001_1200'
            Sensoren = @{ Last = @{ CpuTempMax = 91; CpuTempLeerlauf = 38; TjMax = 95; Drosselung = 'thermisch'; TaktAbfall = 12; Unterbrechungen = '3 über 50 ms, längste 180 ms' } } } | Out-Null
        Add-DbEintrag $script:RootCsv 'PC-K.json' @{ Format = 'PC-Diagnose-DB/2'; Name = 'PC-K'; Computer = 'PC-K'; Datum = '2026-10-01 13:00'
            Sensoren = @{ Last = @{ CpuTempMax = 70; Unterbrechungen = 'keine über 50 ms (Speicherbereinigungen Gen 0/1/2: 3/0/0)' } } } | Out-Null
        $script:DatenCsv = MinibenchTest\Export-BenchDashboardData -DatabaseDir $script:RootCsv -ReportDir (Join-Path $script:RootCsv 'Berichte') -IncludeReferences:$false
    }

    Context 'Daten aus der Datenbank (Export-BenchDashboardData)' {
        It 'liest jeden Lauf der Datenbank als System, die Referenzprofile getrennt' {
            @($script:Daten.Systems | ForEach-Object { $_.Computer } | Sort-Object) | Should -Be @('DESKTOP-F9HRMRR', 'LIZZZ', 'TORRENT')
            @($script:Daten.Systems | Where-Object { $_.IsReference }).Count | Should -Be 0
            $refs = @($script:Daten.References)
            $refs.Count | Should -Be 8
            @($refs | Where-Object { -not $_.IsReference }).Count | Should -Be 0
            foreach ($n in '*Desktop High-End (Ryzen 9800X3D*', '*Desktop High-End (Ryzen 7600X*', '*Desktop Mittelklasse*', '*GTX 1070*', '*Mini*PC*', '*Notebook Standard*', '*Workstation Mobil*', '*Median Desktop-PCs*') {
                @($refs | Where-Object { $_.DisplayName -like $n }).Count | Should -Be 1 -Because $n
            }
            @($script:Daten.PreselectedIds).Count | Should -Be 0
        }
        It 'Datenstand trägt die Version von Leos Minibench' {
            $script:Daten.Version | Should -Be (Get-MinibenchVersion)
        }
        It 'übernimmt Messwerte, schnellstes Laufwerk und bestes Laufwerk je Klasse (TORRENT)' {
            $t = Get-SystemNachName $script:Daten 'TORRENT'
            $t.Id | Should -Be 'TORRENT_202609302159'
            $t.Metrics.CPU_ST | Should -Be 3086
            $t.Metrics.CPU_MT | Should -Be 38101
            $t.Metrics.RAM_Lesen | Should -Be 61.9
            $t.Metrics.RAM_Latenz | Should -Be 82.4
            $t.Metrics.GPU_VMB | Should -Be 290.2
            $t.Metrics.FastestDisk.Model | Should -Be 'SAMSUNG MZVL21T0HCLR-00B00 (C:)'
            $t.Metrics.FastestDisk.SR | Should -Be 6684
            @($t.Metrics.Disks).Count | Should -Be 5
            $t.Metrics.DisksByClass['NVMe PCIe 3.0 x4'].Model | Should -Be 'WDS100T3X0C-00SJG0 (G:)'
            $t.Metrics.DisksByClass['SATA-SSD'].SR | Should -Be 564
            $t.RawValues['DISK|NVMe4|R8'] | Should -Be 159397
        }
        It 'übernimmt Hardware und Befunde, Mainboard fällt auf die Systembezeichnung zurück (TORRENT)' {
            $t = Get-SystemNachName $script:Daten 'TORRENT'
            $t.Hardware.CPU | Should -Be 'AMD Ryzen 5 7600X'
            $t.Hardware.GPU | Should -Be 'AMD Radeon RX 6800'
            $t.Hardware.Mainboard | Should -Be 'Gigabyte Technology Co., Ltd. B650 GAMING X AX'
            $t.OS | Should -Match '^Microsoft Windows 11 Pro'
            $t.Befunde.Kritisch | Should -Be 0
            $t.Befunde.Warnungen | Should -Be 1
            $t.Befunde.Hinweise | Should -Be 5
            @($t.Befunde.Liste).Count | Should -Be 6
            @($t.Befunde.Liste)[0] | Should -Match '^\[WARNUNG\] Lizenz:'
        }
        It 'Export-BenchDashboardData liefert Kerne und Threads, auch aus einem älteren Eintrag über Diagnosebericht.txt' {
            $root = New-DashboardDaten @()
            Add-DbEintrag $root 'Neu.json' @{
                Format = 'PC-Diagnose-DB/2'; Name = 'Neu-PC'; Computer = 'NEU-PC'; Datum = '2026-10-01 10:00'
                Hardware = @{ CPU = 'AMD Ryzen 5 7600X'; Kerne = 6; Threads = 12 }
            } | Out-Null
            $repDir = Join-Path $root 'Berichte\Alt-PC_20260930_120000'
            New-Item -ItemType Directory -Path $repDir -Force | Out-Null
            Set-Content -LiteralPath (Join-Path $repDir 'Diagnosebericht.txt') -Value @(
                '===================================================================================================='
                '  SYSTEM UND BETRIEBSSYSTEM'
                '===================================================================================================='
                'Prozessor        : Intel(R) Core(TM) i5-8265U CPU @ 1.60GHz'
                'Kerne / Threads  : 4 / 8'
            ) -Encoding UTF8
            Add-DbEintrag $root 'Alt.json' @{
                Format = 'PC-Diagnose-DB/1'; Name = 'Alt-PC'; Computer = 'ALT-PC'; Datum = '2026-09-30 12:00'
                Ordner = 'Berichte\Alt-PC_20260930_120000'
                Hardware = @{ CPU = 'Intel(R) Core(TM) i5-8265U CPU @ 1.60GHz' }
            } | Out-Null
            Add-DbEintrag $root 'Ohne.json' @{
                Format = 'PC-Diagnose-DB/1'; Name = 'Ohne-PC'; Computer = 'OHNE-PC'; Datum = '2026-09-30 13:00'
                Hardware = @{ CPU = 'Intel(R) Core(TM) i3-4000M CPU @ 2.40GHz' }
            } | Out-Null

            $daten = MinibenchTest\Export-BenchDashboardData -DatabaseDir $root -ReportDir (Join-Path $root 'Berichte') -IncludeReferences:$false
            $neu = Get-SystemNachName $daten 'NEU-PC'
            $neu.Hardware.Kerne | Should -Be 6
            $neu.Hardware.Threads | Should -Be 12
            $neu.Hardware.KerneThreads | Should -Be '6 / 12'
            $neu.Hardware.CleanCpu | Should -Be 'Ryzen 5 7600X'
            $neu.Hardware.CpuDisplay | Should -Be 'Ryzen 5 7600X (6 Kerne, 12 Threads)'

            $alt = Get-SystemNachName $daten 'ALT-PC'
            $alt.Hardware.Kerne | Should -Be 4
            $alt.Hardware.Threads | Should -Be 8
            $alt.Hardware.KerneThreads | Should -Be '4 / 8'
            $alt.Hardware.CleanCpu | Should -Be 'Core i5-8265U'
            $alt.Hardware.CpuDisplay | Should -Be 'Core i5-8265U (4 Kerne, 8 Threads)'

            $ohne = Get-SystemNachName $daten 'OHNE-PC'
            $ohne.Hardware.KerneThreads | Should -Be 'n/v'
        }
        It 'Gesamtwert und Nutzungsprofile ordnen die Praxis-PCs nach Leistung' {
            $t = Get-SystemNachName $script:Daten 'TORRENT'; $l = Get-SystemNachName $script:Daten 'LIZZZ'; $d = Get-SystemNachName $script:Daten 'DESKTOP-F9HRMRR'
            foreach ($p in 'Overall', 'Gaming', 'Desktop', 'Workstation') {
                $t.Scores[$p] | Should -BeGreaterThan $l.Scores[$p] -Because $p
                $d.Scores[$p] | Should -BeGreaterThan 0 -Because $p
            }
            $l.Scores.Overall | Should -BeGreaterThan $d.Scores.Overall
            # Gesamtwert: geometrisches Mittel aus CPU-MT (2x), Grafik (2x, ohne Rendertest 1,5 x VRAM-Bandbreite x 100) und RAM-Lesen x 500 (1x)
            $erwartet = [int][math]::Round([math]::Exp((2 * [math]::Log(38101) + 2 * [math]::Log(290.2 * 1.5 * 100) + [math]::Log(61.9 * 500)) / 5))
            $t.Scores.Overall | Should -Be $erwartet
        }
        It 'Referenzprofile haben Messwerte, Laufwerke und Wertungen' {
            $he = @($script:Daten.References | Where-Object { $_.DisplayName -like '*High-End*' })[0]
            foreach ($k in 'CPU_ST', 'CPU_MT', 'RAM_Lesen', 'RAM_Kopieren', 'RAM_Latenz', 'GPU_REND', 'GPU_REND1') { $he.Metrics[$k] | Should -BeGreaterThan 0 -Because $k }
            $he.Metrics.FastestDisk.SR | Should -BeGreaterThan 0
            foreach ($p in 'Overall', 'Gaming', 'Desktop', 'Workstation') { $he.Scores[$p] | Should -BeGreaterThan 0 -Because $p }
            $he.Hardware.CPU | Should -Not -BeNullOrEmpty
            $he.Id | Should -Match '^REF_'
        }
        It 'Befunde als Zählertext und als Detailliste' {
            $root = New-DashboardDaten @()
            $p = Add-DbEintrag $root 'Alpha.json' @{ Format = 'PC-Diagnose-DB/2'; Name = 'System Alpha'; Computer = 'ALPHA-PC'; Datum = '2026-10-01 10:00'; Befunde = '0/1/2'
                BefundeDetails = @(@{ Stufe = 'Warnung'; Bereich = 'Kühlung'; Text = 'Lüfterdrehzahl erhöht' }, 'freier Text') }
            $a = Get-SystemNachName (MinibenchTest\Export-BenchDashboardData -DatabaseDir $root -SystemPaths @($p)) 'ALPHA-PC'
            $a.Befunde.Kritisch | Should -Be 0; $a.Befunde.Warnungen | Should -Be 1; $a.Befunde.Hinweise | Should -Be 2
            @($a.Befunde.Liste) | Should -Be @('[WARNUNG] Kühlung: Lüfterdrehzahl erhöht', 'freier Text')
        }
        It 'gewählte Systeme sind in ihrer Reihenfolge vorausgewählt, die übrigen bleiben im Vergleich' {
            $wahl = @((Get-DbPfad $script:Root 'LIZZZ_20260930_161500.json'), (Get-DbPfad $script:Root 'TORRENT_20260930_215900.json'))
            $d = MinibenchTest\Export-BenchDashboardData -DatabaseDir $script:Root -SystemPaths $wahl
            @($d.PreselectedIds) | Should -Be @('LIZZZ_202609301615', 'TORRENT_202609302159')
            @($d.Systems).Count | Should -Be 3
            @($d.Systems | ForEach-Object { $_.Id } | Select-Object -Unique).Count | Should -Be 3
        }
        It 'Referenzprofile in der Datenbank erscheinen nicht als geprüftes System' {
            $root = New-DashboardDaten
            $ref = Join-Path (Join-Path $root 'Datenbank') 'Desktop_HighEnd.json'
            Copy-Item -LiteralPath (Join-Path $global:MinibenchSrcRoot 'Daten/Referenzen/Desktop_HighEnd.json') -Destination $ref
            Add-DbEintrag $root 'Kopie.json' @{ Format = 'PC-Diagnose-DB/2'; Typ = 'Referenz'; Name = 'Referenzkopie'; Computer = 'REF-KOPIE'; Datum = '2026-10-05 10:00' } | Out-Null
            $d = MinibenchTest\Export-BenchDashboardData -DatabaseDir $root -SystemPaths @($ref)
            @($d.Systems | ForEach-Object { $_.Computer } | Sort-Object) | Should -Be @('DESKTOP-F9HRMRR', 'LIZZZ', 'TORRENT')
            @($d.PreselectedIds).Count | Should -Be 0
            @($d.References).Count | Should -Be 8
        }
        It 'Export als JSON-Datei (UTF-8 mit BOM, CRLF) ist wieder einlesbar' {
            $ziel = Join-Path $TestDrive 'Dashboard-Daten.json'
            $json = MinibenchTest\Export-BenchDashboardData -DatabaseDir $script:Root -AsJson -OutputPath $ziel
            $bytes = [IO.File]::ReadAllBytes($ziel)
            @($bytes[0..2]) | Should -Be @(0xEF, 0xBB, 0xBF)
            [IO.File]::ReadAllText($ziel, [Text.Encoding]::UTF8) | Should -Match "`r`n"
            $zurueck = [IO.File]::ReadAllText($ziel, [Text.Encoding]::UTF8) | ConvertFrom-Json
            $zurueck.Version | Should -Be (Get-MinibenchVersion)
            @($zurueck.Systems).Count | Should -Be 3
            ($json | ConvertFrom-Json).Version | Should -Be (Get-MinibenchVersion)
        }
    }

    Context 'Verlinkung der Diagnoseberichte' {
        It 'Link relativ zum Dashboard im Berichtsordner: <Fall>' -ForEach @(
            @{ Fall = 'Ordner relativ zum Datenordner'; Feld = 'Ordner'; Wert = 'Berichte\PC-A_20261001_1200'; Url = 'PC-A_20261001_1200/Diagnosebericht.html' }
            @{ Fall = 'Berichtspfad mit Datei'; Feld = 'BerichtPfad'; Wert = 'Berichte\PC-A_20261001_1200\Diagnosebericht.html'; Url = 'PC-A_20261001_1200/Diagnosebericht.html' }
            @{ Fall = 'absoluter Ordner auf dem Stick'; Feld = 'Ordner'; Wert = 'D:\Stick\Minibench-Daten\Berichte\PC-A_20261001_1200\'; Url = 'PC-A_20261001_1200/Diagnosebericht.html' }
            @{ Fall = 'Ordner ohne Präfix'; Feld = 'Ordner'; Wert = 'PC-A_20261001_1200'; Url = 'PC-A_20261001_1200/Diagnosebericht.html' }
        ) {
            $root = New-DashboardDaten @()
            $e = @{ Format = 'PC-Diagnose-DB/2'; Name = 'PC-A'; Computer = 'PC-A'; Datum = '2026-10-01 12:00' }
            $e[$Feld] = $Wert
            Add-DbEintrag $root 'PC-A.json' $e | Out-Null
            $a = Get-SystemNachName (MinibenchTest\Export-BenchDashboardData -DatabaseDir $root -IncludeReferences:$false) 'PC-A'
            $a.ReportUrl | Should -Be $Url
        }
        It 'der Link führt von Dashboard.html zum vorhandenen Bericht (kein ERR_FILE_NOT_FOUND)' {
            $root = New-DashboardDaten @()
            $ordner = Join-Path (Join-Path $root 'Berichte') 'PC-A_20261001_1200'
            New-Item -ItemType Directory -Path $ordner -Force | Out-Null
            Set-Content -LiteralPath (Join-Path $ordner 'Diagnosebericht.html') -Value '<html></html>'
            Add-DbEintrag $root 'PC-A.json' @{ Format = 'PC-Diagnose-DB/2'; Name = 'PC-A'; Computer = 'PC-A'; Datum = '2026-10-01 12:00'; Ordner = 'Berichte\PC-A_20261001_1200' } | Out-Null
            $seite = MinibenchTest\Export-BenchDashboardHtml -DatenOrdner $root
            $seite | Should -Be (Join-Path (Join-Path $root 'Berichte') 'Dashboard.html')
            $url = (Get-SystemNachName (Get-EingebetteteDaten ([IO.File]::ReadAllText($seite, [Text.Encoding]::UTF8))) 'PC-A').ReportUrl
            Test-Path -LiteralPath (Join-Path (Split-Path $seite -Parent) $url) | Should -BeTrue
        }
        It 'ohne Ordnerangabe zeigt der Link auf den Berichtsordner PC_Datum_Zeit' {
            $t = Get-SystemNachName $script:Daten 'TORRENT'
            $t.ReportUrl | Should -Be 'TORRENT_20260930_2159/Diagnosebericht.html'
        }
    }

    Context 'Zeitreihen und Drosselung' {
        It 'Messpunkte stammen aus Lasttest-Verlauf.csv im Berichtsordner' {
            $s = @((Get-SystemNachName $script:DatenCsv 'PC-T').Telemetry.Series)
            $s.Count | Should -Be 8
            $s[0].T | Should -Be 0
            $s[0].Fps | Should -BeNullOrEmpty
            $s[3].T | Should -Be 6
            $s[3].MHz | Should -Be 3950
            $s[3].Temp | Should -Be 63.5
            $s[3].GpuTemp | Should -Be 53
            $s[3].CpuW | Should -Be 83.2
            $s[3].Fps | Should -Be 103
        }
        It 'bei vorhandener Lasttest-Verlauf.csv enthält die Zeitreihe auch die GPU-Spalten' {
            $s = @((Get-SystemNachName $script:DatenCsv 'PC-T').Telemetry.Series)
            $s[3].GpuMHz | Should -Be 1530
            $s[3].GpuW | Should -Be 123
            $s[3].IGpuTemp | Should -Be 48.5
            $s[3].IGpuMHz | Should -Be 1130
            $s[3].IGpuW | Should -Be 28
        }
        It 'Drosselung, TjMax und Unterbrechungen aus den Sensorwerten des Lasttests' {
            $t = (Get-SystemNachName $script:DatenCsv 'PC-T').Telemetry
            $t.CpuTempMax | Should -Be 91
            $t.TjMax | Should -Be 95
            $t.Drosselung | Should -Be 'thermisch'
            $t.UnterbrechungenUeber50ms | Should -BeTrue
            @($t.ThrottleEvents).Count | Should -Be 1
            @($t.ThrottleEvents)[0].Label | Should -Be 'Drosselung (thermisch, -12 %)'
            $k = (Get-SystemNachName $script:DatenCsv 'PC-K').Telemetry
            $k.Drosselung | Should -Be 'keine'
            $k.UnterbrechungenUeber50ms | Should -BeFalse
            @($k.ThrottleEvents).Count | Should -Be 0
        }
        It 'ohne Verlaufsdatei gibt es keine Kurve (keine erfundenen Messpunkte)' {
            @((Get-SystemNachName $script:Daten 'TORRENT').Telemetry.Series).Count | Should -Be 0
            @((Get-SystemNachName $script:DatenCsv 'PC-K').Telemetry.Series).Count | Should -Be 0
        }
    }

    Context 'HTML-Seite' {
        BeforeAll {
            $script:Seite = Join-Path $TestDrive 'Dashboard_Test.html'
            MinibenchTest\New-BenchDashboardHtml -DashboardData $script:Daten -OutputPath $script:Seite | Out-Null
            $script:SeiteText = [IO.File]::ReadAllText($script:Seite, [Text.Encoding]::UTF8)
            $script:Vorlage = MinibenchTest\Get-BenchDashboardHtmlTemplate
        }
        It 'ist ein vollständiges deutsches HTML-Dokument mit den exportierten Daten' {
            $script:SeiteText | Should -Match '^<!DOCTYPE html>'
            $script:SeiteText | Should -Match '<html lang="de"'
            $script:SeiteText | Should -Match '</html>\s*$'
            $d = Get-EingebetteteDaten $script:SeiteText
            $d.Version | Should -Be (Get-MinibenchVersion)
            @($d.Systems | ForEach-Object { $_.Id } | Sort-Object) | Should -Be @($script:Daten.Systems | ForEach-Object { $_.Id } | Sort-Object)
            @($d.References).Count | Should -Be 8
            (@($d.Systems | Where-Object { $_.Computer -eq 'TORRENT' })[0]).Metrics.CPU_MT | Should -Be 38101
        }
        It 'lädt nichts aus dem Netz (läuft offline vom Stick)' {
            $script:SeiteText | Should -Not -Match '(src|href)\s*=\s*["'']?(https?:)?//'
            $script:SeiteText | Should -Not -Match '@import|url\(\s*["'']?(https?:)?//'
            $script:SeiteText | Should -Not -Match '<link[^>]+rel="stylesheet"'
        }
        It 'jedes Element, das das Skript über die id anspricht, steht in der Seite' {
            $ids = @([regex]::Matches($script:Vorlage, "getElementById\('([^']+)'\)") | ForEach-Object { $_.Groups[1].Value } | Select-Object -Unique)
            $ids.Count | Should -BeGreaterThan 10
            foreach ($id in $ids) { $script:SeiteText | Should -Match ('id="{0}"' -f [regex]::Escape($id)) -Because $id }
        }
        It 'jedes Feld, das das Skript liest, liefert Export-BenchDashboardData' {
            $sys = Get-SystemNachName $script:DatenCsv 'PC-T'
            $fehlt = New-Object System.Collections.ArrayList
            $pruefe = { param($Muster, $Ziel, [string]$Name) foreach ($m in [regex]::Matches($script:Vorlage, $Muster)) { $f = $m.Groups[1].Value; if (-not $Ziel.Contains($f)) { [void]$fehlt.Add($Name + '.' + $f) } } }
            & $pruefe '\b(?:s|sys|r|mid|match|other|baseSystem)\??\.([A-Z]\w*)' $sys 'System'
            & $pruefe '\bHardware\?\.(\w+)' $sys.Hardware 'Hardware'
            & $pruefe '\bb\.([A-Z]\w*)' $sys.Befunde 'Befunde'
            & $pruefe '\bTelemetry\?\.(\w+)' $sys.Telemetry 'Telemetry'
            & $pruefe '\b(?:pt|closest)\.([A-Z]\w*)' @($sys.Telemetry.Series)[0] 'Messpunkt'
            & $pruefe 'FastestDisk\?\.(\w+)' $sys.Metrics.FastestDisk 'FastestDisk'
            & $pruefe "key: '((?:CPU|RAM|GPU)_\w+)'" $sys.Metrics 'Metrics'
            & $pruefe '\bdata\.([A-Z]\w*)' $script:DatenCsv 'Daten'
            @($fehlt | Select-Object -Unique) | Should -BeNullOrEmpty
        }
        It 'Export-BenchDashboardHtml legt Dashboard.html in den Berichtsordner, gewählte Systeme vorausgewählt' {
            $wahl = @((Get-DbPfad $script:Root 'TORRENT_20260930_215900.json'), (Get-DbPfad $script:Root 'DESKTOP-F9HRMRR_20260930_174200.json'))
            $seite = MinibenchTest\Export-BenchDashboardHtml -DatenOrdner $script:Root -SystemPaths $wahl
            $seite | Should -Be (Join-Path (Join-Path $script:Root 'Berichte') 'Dashboard.html')
            $d = Get-EingebetteteDaten ([IO.File]::ReadAllText($seite, [Text.Encoding]::UTF8))
            @($d.PreselectedIds) | Should -Be @('TORRENT_202609302159', 'DESKTOP-F9HRMRR_202609301742')
            @($d.Systems).Count | Should -Be 3
        }
        It 'Start: -Vergleich und -Dashboard rufen Export-BenchDashboardHtml mit gültigen Parametern und den Systempfaden auf' {
            $t = $null; $e = $null
            $ast = [System.Management.Automation.Language.Parser]::ParseInput((Get-SrcText 'Ablauf/Start.ps1'), [ref]$t, [ref]$e)
            $aufrufe = @($ast.FindAll({ param($a) $a -is [System.Management.Automation.Language.CommandAst] -and $a.GetCommandName() -eq 'Export-BenchDashboardHtml' }, $true))
            $aufrufe.Count | Should -BeGreaterOrEqual 2
            $cmd = Get-Command -Module MinibenchTest -Name Export-BenchDashboardHtml
            $erlaubt = @($cmd.Parameters.Keys) + @($cmd.Parameters.Values | ForEach-Object { $_.Aliases })
            foreach ($a in $aufrufe) {
                $p = @($a.CommandElements | Where-Object { $_ -is [System.Management.Automation.Language.CommandParameterAst] } | ForEach-Object { $_.ParameterName })
                $p | Should -Contain 'SystemPaths'
                foreach ($n in $p) { $erlaubt | Should -Contain $n }
            }
        }
        It 'Systemnamen werden nicht ungeschützt als HTML eingesetzt' {
            $script:Vorlage | Should -Not -Match '\$\{s\.DisplayName'
            $script:Vorlage | Should -Not -Match '\$\{s\.Computer\}'
        }
        It 'Telemetrieblock steht vor den Befunden und btnModeBase existiert nicht' {
            $idxTelemetry = $script:Vorlage.IndexOf('Lasttest-Telemetrie')
            $idxFindings = $script:Vorlage.IndexOf('Befunde der Systeme im Vergleich')
            $idxTelemetry | Should -BeGreaterThan 0
            $idxFindings | Should -BeGreaterThan 0
            $idxTelemetry | Should -BeLessThan $idxFindings
            $script:Vorlage | Should -Not -Match 'btnModeBase'
        }
        It 'ein Systemname mit spitzen Klammern oder Script-Tags wird in HTML maskiert' {
            $script:Vorlage | Should -Match 'function escapeHtml\(str\)'
            $script:Vorlage | Should -Match 'escapeHtml\((?:sys|s)\.(?:DisplayName|Computer)'
            $dCopy = MinibenchTest\Export-BenchDashboardData -DatabaseDir $script:Root -ReportDir (Join-Path $script:Root 'Berichte')
            $dCopy.Systems[0].DisplayName = 'Test <script>alert(1)</script>'
            $htmlOut = MinibenchTest\New-BenchDashboardHtml -DashboardData $dCopy -PassThru
            $htmlOut.Contains('<script>alert(1)</script>') | Should -BeFalse
            $htmlOut | Should -Match 'alert\(1\)'
        }
    }
}

Describe 'System-Startzeit im Bericht (v3.7)' {
    BeforeAll {
        Import-MinibenchTestModule -Functions 'New-BootPerformanceHtml', 'ConvertTo-HtmlText'
    }
    It 'rendert Kaskade mit Balken und Prozenten, wenn Startzeit verfügbar ist' {
        $mockBoot = [pscustomobject]@{
            Verfuegbar           = $true
            SystemGesamtSekunden = 25.0
            OsBootSekunden       = 20.0
            BiosSekunden         = 5.0
            KernelSekunden       = 12.0
            DesktopSekunden      = 8.0
            StatusText           = ''
            Verzoegerer          = @(
                [pscustomobject]@{ Name = 'UpdateTask.exe'; DauerSekunden = 2.4; Typ = 'Anwendung' }
            )
        }
        $html = MinibenchTest\New-BootPerformanceHtml $mockBoot
        $html | Should -Match 'class="boot-bar"'
        $html | Should -Match 'boot-bios'
        $html | Should -Match 'boot-kernel'
        $html | Should -Match 'boot-post'
        $html | Should -Match 'UpdateTask\.exe'
        $html | Should -Match '2,4 s'
    }
    It 'rendert sauberen Hinweistext, wenn Protokoll deaktiviert oder leer ist' {
        $mockBoot = [pscustomobject]@{
            Verfuegbar           = $false
            StatusText           = 'Nicht verfügbar (Diagnostics-Performance-Protokoll deaktiviert)'
            SystemGesamtSekunden = 0
            OsBootSekunden       = 0
            BiosSekunden         = $null
            KernelSekunden       = 0
            DesktopSekunden      = 0
            Verzoegerer          = @()
        }
        $html = MinibenchTest\New-BootPerformanceHtml $mockBoot
        $html | Should -Match 'Nicht verfügbar \(Diagnostics-Performance-Protokoll deaktiviert\)'
        $html | Should -Not -Match 'class="boot-bar"'
    }
}

Describe 'Energieeffizienz und Netzteil-Konfiguration im Bericht' {
    BeforeAll {
        Import-MinibenchTestModule -Parts 'Kern\Berichtshilfen.ps1', 'Bericht\HtmlBericht.ps1'
    }
    It 'Desktop rendert interaktive Netzteil-Konfiguration' {
        $mockProf = [pscustomobject]@{
            IsNotebook = $false
            PsuWattage = 650
            PsuRating  = '80 PLUS Bronze'
            Leerlauf   = [pscustomobject]@{ Verfuegbar = $true; P_AC = 45; P_DC = 38; Aufschluesselung = 'Leerlauf' }
            Teillast   = [pscustomobject]@{ Verfuegbar = $true; P_AC = 95; P_DC = 82; Aufschluesselung = 'Teillast' }
            Gaming     = [pscustomobject]@{ Verfuegbar = $true; P_AC = 280; P_DC = 250; Aufschluesselung = 'Gaming' }
            Volllast   = [pscustomobject]@{ Verfuegbar = $true; P_AC = 390; P_DC = 345; Aufschluesselung = 'Volllast'; AufschluesselungKurz = 'Volllast kurz' }
            Effizienz  = [pscustomobject]@{ CpuMT_PerWatt = 15.2; Gpu_PerWatt = 0.85; System_PerWatt = 22.4 }
        }
        $html = MinibenchTest\New-PowerEfficiencyHtml $mockProf
        $html | Should -Match 'class="pwr-cfg-bar"'
        $html | Should -Match 'id="cfgPsuWatt"'
        $html | Should -Match 'id="cfgPsuRating"'
    }
    It 'Notebook blendet Netzteil-Konfiguration aus und nennt OEM-Modell' {
        $mockProf = [pscustomobject]@{
            IsNotebook = $true
            PsuWattage = 0
            PsuRating  = 'OEM Netzteil'
            Leerlauf   = [pscustomobject]@{ Verfuegbar = $true; P_AC = 12; P_DC = 10.8; Aufschluesselung = 'Leerlauf' }
            Teillast   = [pscustomobject]@{ Verfuegbar = $true; P_AC = 24; P_DC = 21.6; Aufschluesselung = 'Teillast' }
            Gaming     = $null
            Volllast   = [pscustomobject]@{ Verfuegbar = $true; P_AC = 48; P_DC = 43.2; Aufschluesselung = 'Volllast'; AufschluesselungKurz = 'Volllast kurz' }
            Effizienz  = [pscustomobject]@{ CpuMT_PerWatt = 18.5; Gpu_PerWatt = $null; System_PerWatt = 30.1 }
        }
        $html = MinibenchTest\New-PowerEfficiencyHtml $mockProf
        $html | Should -Not -Match 'class="pwr-cfg-bar"'
        $html | Should -Not -Match 'id="cfgPsuWatt"'
        $html | Should -Match 'Notebook-Plattform:'
        $html | Should -Match 'OEM-Netzteil'
    }
}

Describe 'Geräte-Verlauf und Abschnitt Seit dem letzten Lauf (v3.87)' {
    BeforeAll {
        Import-MinibenchTestModule -Parts 'Kern\Geraeteidentitaet.ps1', 'Kern\Referenz_Vergleich.ps1', 'Kern\Berichtshilfen.ps1', 'Bericht\Bausteine_Systemvergleich.ps1', 'Bericht\HtmlBericht.ps1' -Functions 'ConvertTo-HtmlText', 'Send-GuiEvent'
    }

    It 'New-RunHistoryHtml liefert nichts, wenn kein früherer Lauf vorliegt' {
        Mock -ModuleName MinibenchTest Get-DbEntries { @() }
        Mock -ModuleName MinibenchTest Get-DeviceIdentity { [pscustomobject]@{ Id = 'G-TESTPC1' } }
        $html = MinibenchTest\New-RunHistoryHtml
        $html | Should -Be ''
    }

    It 'rendert Abschnitt Seit dem letzten Lauf mit Inventar-Änderungen und Deltas' {
        $prevRun = [pscustomobject]@{
            Computer   = 'TESTPC'
            Datum      = '2026-05-10 10:00:00'
            GeraetId   = 'G-TESTPC1'
            Hardware   = [pscustomobject]@{
                BiosVersion = 'F2'
                GpuDriver   = '560.94'
                WinBuild    = '22631'
                RAM         = '32 GB DDR5-4800 MT/s'
                SsdWearPct  = 2.0
            }
            Werte      = @{
                'CPU|MT'    = 15000.0
                'CPU|ST'    = 2000.0
                'GPU|REND'  = 120.0
                'RAM|Lesen' = 48.0
            }
            Messwerte  = @{}
            Laufwerke  = @()
            Messdauer  = '120'
            Quelle     = 'Datenbank'
        }
        Mock -ModuleName MinibenchTest Get-DbEntries { @($prevRun) }
        Mock -ModuleName MinibenchTest Get-DeviceIdentity { [pscustomobject]@{ Id = 'G-TESTPC1' } }
        Mock -ModuleName MinibenchTest Get-CurrentRefValues {
            @{
                'CPU|MT'    = 15500.0
                'CPU|ST'    = 2050.0
                'GPU|REND'  = 130.0
                'RAM|Lesen' = 60.0
                'SSD|Wear'  = 3.0
            }
        }
        & (Get-Module MinibenchTest) {
            $script:StartTime = [datetime]'2026-10-29 14:00:00'
            $script:Facts = [ordered]@{
                'BIOS/UEFI'        = 'F3 vom 15.08.2026'
                'Grafik'           = 'GeForce RTX 4080 (566.03)'
                'Betriebssystem'   = 'Windows 11 (Build 26100.1742)'
                'Arbeitsspeicher'  = '32 GB (2x 16 GB DDR5, 6000 MT/s)'
            }
        }

        $html = MinibenchTest\New-RunHistoryHtml
        $html | Should -Match 'Seit der letzten Prüfung'
        $html | Should -Match 'BIOS: F2 &rarr; <b>F3</b>'
        $html | Should -Match 'Grafiktreiber: 560.94 &rarr; <b>566.03</b>'
        $html | Should -Match 'Windows: Build 22631 &rarr; <b>Build 26100</b>'
        $html | Should -Match 'RAM: 4800 MT/s &rarr; <b>6000 MT/s</b>'
        $html | Should -Match 'CPU Mehrkern'
        $html | Should -Match 'Geschätzte Hochrechnung basierend auf dem bisherigen Schreibaufkommen'
    }

    It 'Trend-Befund wird bei unter 3 Läufen nicht ausgelöst (Strikte 3-Läufe-Regel)' {
        $prevRun = [pscustomobject]@{
            Computer   = 'TESTPC'
            Datum      = '2026-05-10 10:00:00'
            GeraetId   = 'G-TESTPC1'
            Hardware   = [pscustomobject]@{ CpuTempMax = 70.0 }
            Werte      = @{ 'LAST|CpuTempMax' = 70.0; 'CPU|MT' = 15000.0 }
            Messdauer  = '120'
            Quelle     = 'Datenbank'
        }
        Mock -ModuleName MinibenchTest Get-DbEntries { @($prevRun) }
        Mock -ModuleName MinibenchTest Get-DeviceIdentity { [pscustomobject]@{ Id = 'G-TESTPC1' } }
        Mock -ModuleName MinibenchTest Get-CurrentRefValues { @{ 'CPU|MT' = 15000.0 } }
        & (Get-Module MinibenchTest) {
            $script:StartTime = [datetime]'2026-10-29 14:00:00'
            $script:Telemetry = [pscustomobject]@{ CpuTempMax = 82.0 }
            $script:Findings = [System.Collections.Generic.List[object]]::new()
            $script:FindKeys = [System.Collections.Generic.HashSet[string]]::new()
        }

        $res = MinibenchTest\Get-DeviceRunComparison
        $res.TotalCount | Should -Be 2
        $res.TrendFindings.Count | Should -Be 0
    }

    It 'Trend-Befund wird ab 3 Läufen bei signifikanter Temperaturerhöhung ausgelöst' {
        $run1 = [pscustomobject]@{
            Computer   = 'TESTPC'
            Datum      = '2025-10-10 10:00:00'
            GeraetId   = 'G-TESTPC1'
            Hardware   = [pscustomobject]@{ CpuTempMax = 69.0 }
            Werte      = @{ 'LAST|CpuTempMax' = 69.0 }
            Messdauer  = '120'
            Quelle     = 'Datenbank'
        }
        $run2 = [pscustomobject]@{
            Computer   = 'TESTPC'
            Datum      = '2026-03-10 10:00:00'
            GeraetId   = 'G-TESTPC1'
            Hardware   = [pscustomobject]@{ CpuTempMax = 70.0 }
            Werte      = @{ 'LAST|CpuTempMax' = 70.0 }
            Messdauer  = '120'
            Quelle     = 'Datenbank'
        }
        Mock -ModuleName MinibenchTest Get-DbEntries { @($run1, $run2) }
        Mock -ModuleName MinibenchTest Get-DeviceIdentity { [pscustomobject]@{ Id = 'G-TESTPC1' } }
        Mock -ModuleName MinibenchTest Get-CurrentRefValues { @{ 'CPU|MT' = 15000.0 } }
        & (Get-Module MinibenchTest) {
            $script:StartTime = [datetime]'2026-10-29 14:00:00'
            $script:Telemetry = [pscustomobject]@{ CpuTempMax = 81.0 }
            $script:Findings = [System.Collections.Generic.List[object]]::new()
            $script:FindKeys = [System.Collections.Generic.HashSet[string]]::new()
        }

        $res = MinibenchTest\Get-DeviceRunComparison
        $res.TotalCount | Should -Be 3
        $res.TrendFindings.Count | Should -Be 1
        $res.TrendFindings[0].Level | Should -Be 'WARNUNG'
        $res.TrendFindings[0].Area | Should -Be 'Kühlung'
        $res.TrendFindings[0].Text | Should -Match 'CPU unter gleicher Last .* K wärmer'
    }
}

# ab v4.11: Befunde A8 (Verbrauchsmodell nur mit Messwerten, Netzteil-Warnung nur mit Eingabe) und A9 (Seit dem letzten
# Lauf: Build nur aus echten Buildnummern, Texte maskiert) der Prüfung 4.10
Describe 'Verbrauchsstufen nur mit Messwert (ab v4.11)' {
    BeforeAll {
        Import-MinibenchTestModule -Parts 'Kern\Berichtshilfen.ps1', 'Bericht\HtmlBericht.ps1' -Functions 'Get-GpuKind', 'Test-EntryIsNotebook', 'Test-PsuEingegeben', 'ConvertTo-HtmlText'
        $script:dgpu = {
            param($Leerlauf)
            [pscustomobject]@{
                System    = 'Gaming PC'
                Hardware  = [pscustomobject]@{ RAM = '32 GB DDR5'; GPU = 'NVIDIA GeForce RTX 4070' }
                Laufwerke = @('NVMe 1 TB')
                Sensoren  = [pscustomobject]@{ Leerlauf = $Leerlauf; Last = [pscustomobject]@{ CpuWMax = 120.0; GpuWMax = 200.0 } }
                Werte     = [ordered]@{ 'CPU|MT' = 12000.0; 'GPU|REND' = 180.0 }
            }
        }
    }
    It 'Teillast und Gaming sind nicht gemessen, statt geschätzt' {
        $p = MinibenchTest\Get-SystemPowerProfile (& $script:dgpu ([pscustomobject]@{ CpuW = 20.0; GpuW = 15.0 }))
        $p.Leerlauf.Verfuegbar | Should -BeTrue
        $p.Volllast.Verfuegbar | Should -BeTrue
        foreach ($s in $p.Teillast, $p.Gaming) {
            $s.Verfuegbar | Should -BeFalse
            $s.Text | Should -Be 'nicht gemessen'
            $s.P_AC | Should -BeNullOrEmpty
        }
        # Effizienz-Indizes wie bisher (gespeicherte Werte bleiben vergleichbar)
        $p.Effizienz.CpuMT_PerWatt | Should -Be 100.0
        $p.Effizienz.Gpu_PerWatt | Should -Be 0.9
    }
    It 'Leerlauf ohne gemessene GPU-Leerlaufleistung oder ohne CPU-Leerlaufwert ist nicht gemessen' {
        (MinibenchTest\Get-SystemPowerProfile (& $script:dgpu ([pscustomobject]@{ CpuW = 20.0 }))).Leerlauf.Verfuegbar | Should -BeFalse
        $p = MinibenchTest\Get-SystemPowerProfile (& $script:dgpu $null)
        $p.Leerlauf.Verfuegbar | Should -BeFalse
        $p.Leerlauf.Aufschluesselung | Should -Match 'nicht gemessen'
        # ohne Grafikkarte genügt der CPU-Wert
        $igpu = [pscustomobject]@{ System = 'Büro-PC'; Hardware = [pscustomobject]@{ RAM = '16 GB'; GPU = 'Intel UHD Graphics 770' }; Laufwerke = @('NVMe 512 GB'); Sensoren = [pscustomobject]@{ Leerlauf = [pscustomobject]@{ CpuW = 8.0 } } }
        (MinibenchTest\Get-SystemPowerProfile $igpu).Leerlauf.Verfuegbar | Should -BeTrue
    }
    It 'Netzteil-Warnung nur mit eingegebener Nennleistung' {
        Mock -ModuleName MinibenchTest Add-Finding { }
        Mock -ModuleName MinibenchTest Test-IsNotebookSystem { $false }
        & (Get-Module MinibenchTest) {
            $script:Facts = [ordered]@{ 'Arbeitsspeicher' = '32 GB (2x 16 GB DDR5)' }
            $script:SensorDb = [ordered]@{ Last = [ordered]@{ CpuWMax = 260.0 } }
            $script:PsuWattage = 300; $script:PsuRating = '80 PLUS Bronze'
            $script:PsuEingegeben = $false
        }
        $p = MinibenchTest\Get-SystemPowerProfile
        $p.Volllast.LoadPercent | Should -BeGreaterThan 85
        $p.PsuEingegeben | Should -BeFalse
        Should -Invoke -ModuleName MinibenchTest Add-Finding -Times 0 -Exactly
        Set-ModuleVar 'PsuEingegeben' $true
        [void](MinibenchTest\Get-SystemPowerProfile)
        Should -Invoke -ModuleName MinibenchTest Add-Finding -Times 1 -Exactly
        & (Get-Module MinibenchTest) { $script:SensorDb = $null; $script:Facts = $null; $script:PsuEingegeben = $false; $script:PsuWattage = $null }
    }
    It 'Vorgabe 650 W gilt nicht als Eingabe, Einstellungen.json und andere Werte schon' {
        $d = Join-Path $TestDrive ('psu_' + [guid]::NewGuid().ToString('N').Substring(0, 6))
        New-Item -ItemType Directory -Path $d | Out-Null
        MinibenchTest\Test-PsuEingegeben -Gebunden -Wert 650 -DataDir $d | Should -BeFalse
        MinibenchTest\Test-PsuEingegeben -Wert 650 -DataDir $d | Should -BeFalse
        MinibenchTest\Test-PsuEingegeben -Gebunden -Wert 850 -DataDir $d | Should -BeTrue
        [IO.File]::WriteAllText((Join-Path $d 'Einstellungen.json'), '{ "PsuWattage": 650 }', (New-Object Text.UTF8Encoding($true)))
        MinibenchTest\Test-PsuEingegeben -Gebunden -Wert 650 -DataDir $d | Should -BeTrue
    }
    It 'Bericht zeigt "nicht gemessen", Warnung und Nennleistung nur mit Eingabe' {
        $ng = { param($s) [pscustomobject]@{ Verfuegbar = $false; NichtGemessen = $true; Text = 'nicht gemessen'; Aufschluesselung = ('nicht gemessen: keine Messung ' + $s); P_AC = $null; P_DC = $null } }
        $prof = [pscustomobject]@{
            IsNotebook = $false; PsuWattage = 650; PsuRating = '80 PLUS Bronze'; PsuEingegeben = $false
            Leerlauf   = [pscustomobject]@{ Verfuegbar = $true; P_AC = 45; P_DC = 38; Aufschluesselung = 'Leerlauf' }
            Teillast   = (& $ng 'Teillast')
            Gaming     = (& $ng 'Gaming')
            Volllast   = [pscustomobject]@{ Verfuegbar = $true; P_AC = 640; P_DC = 590; LoadPercent = 90.8; Aufschluesselung = 'Volllast'; AufschluesselungKurz = 'Volllast kurz' }
            Effizienz  = [pscustomobject]@{ CpuMT_PerWatt = $null; Gpu_PerWatt = $null; System_PerWatt = $null }
        }
        $h = MinibenchTest\New-PowerEfficiencyHtml $prof
        $h | Should -Match 'id="pwrValPart">nicht gemessen<'
        $h | Should -Match 'id="pwrValGame">nicht gemessen<'
        $h | Should -Match 'id="cfgPsuWatt" value=""'
        $h | Should -Match 'id="pwrLoadWarn" style="display:none;'
        # Stromkosten aus den gemessenen Stufen Leerlauf und Volllast
        $h | Should -Match 'id="calcPTeil" value="45"'
        $h | Should -Not -Match 'W Teillast, ~'
        $prof.PsuEingegeben = $true
        $h2 = MinibenchTest\New-PowerEfficiencyHtml $prof
        $h2 | Should -Match 'id="cfgPsuWatt" value="650"'
        $h2 | Should -Match 'id="pwrLoadWarn" style="display:block;'
        # ohne gemessenen Leerlauf kein Kostenrechner
        $prof.Leerlauf = (& $ng 'Leerlauf')
        MinibenchTest\New-PowerEfficiencyHtml $prof | Should -Not -Match 'id="calcPTeil"'
    }
    It 'Dashboard zeigt fehlende Stufe als "nicht gemessen" statt 0 W' {
        $js = Get-SrcText 'Bericht/Dashboard/daten.js'
        $js | Should -Not -Match 'Math\.round\(l \|\| 0\)'
        $js | Should -Match "'nicht gemessen'"
    }
}

Describe 'Seit dem letzten Lauf: nur echte Angaben, maskiert (ab v4.11)' {
    BeforeAll {
        Import-MinibenchTestModule -Parts 'Kern\Geraeteidentitaet.ps1', 'Kern\Referenz_Vergleich.ps1', 'Kern\Berichtshilfen.ps1', 'Bericht\Bausteine_Systemvergleich.ps1', 'Bericht\HtmlBericht.ps1' -Functions 'ConvertTo-HtmlText', 'Send-GuiEvent'
        $script:lauf = {
            param($Hardware, [string]$System = 'Dell Inc. OptiPlex 7090')
            [pscustomobject]@{ Computer = 'TESTPC'; Datum = '2026-05-10 10:00:00'; GeraetId = 'G-TESTPC1'; System = $System; Hardware = $Hardware
                Werte = @{ 'CPU|MT' = 15000.0 }; Messwerte = @{}; Laufwerke = @(); Messdauer = '120'; Quelle = 'Datenbank' }
        }
        function Set-Fakten($f) { & (Get-Module MinibenchTest) { param($x) $script:StartTime = [datetime]'2026-10-29 14:00:00'; $script:Facts = $x } $f }
    }
    BeforeEach {
        Mock -ModuleName MinibenchTest Get-DeviceIdentity { [pscustomobject]@{ Id = 'G-TESTPC1' } }
        Mock -ModuleName MinibenchTest Get-CurrentRefValues { @{ 'CPU|MT' = 15000.0 } }
    }
    It 'ohne WinBuild im früheren Lauf kein Build-Unterschied (nie der Systemname als Ersatz)' {
        $prev = & $script:lauf ([pscustomobject]@{ RAM = '16 GB' })
        Mock -ModuleName MinibenchTest Get-DbEntries { @($prev) }
        Set-Fakten ([ordered]@{ 'Betriebssystem' = 'Windows 11 Pro 24H2 (Build 26100.1742)' })
        $c = MinibenchTest\Get-DeviceRunComparison
        $c.HasHistory | Should -BeTrue
        @($c.InventoryChanges | Where-Object { $_.Item -eq 'Windows-Build' }).Count | Should -Be 0
        MinibenchTest\New-RunHistoryHtml | Should -Not -Match 'OptiPlex'
    }
    It 'gleiche Buildnummer ergibt keinen Unterschied, andere Buildnummer schon' {
        $prev = & $script:lauf ([pscustomobject]@{ WinBuild = '26100'; BiosVersion = '1.15.0' })
        Mock -ModuleName MinibenchTest Get-DbEntries { @($prev) }
        Set-Fakten ([ordered]@{ 'Betriebssystem' = 'Windows 11 Pro 24H2 (Build 26100.1742)'; 'BIOS/UEFI' = '1.15.0 vom 01.02.2026' })
        @((MinibenchTest\Get-DeviceRunComparison).InventoryChanges).Count | Should -Be 0
        Set-Fakten ([ordered]@{ 'Betriebssystem' = 'Windows 11 Pro 25H2 (Build 26200.7000)'; 'BIOS/UEFI' = '1.16.0 vom 01.09.2026' })
        $items = @((MinibenchTest\Get-DeviceRunComparison).InventoryChanges | ForEach-Object { $_.Item })
        $items | Should -Contain 'Windows-Build'
        $items | Should -Contain 'BIOS'
    }
    It 'Werte aus Datenbank und WMI erscheinen maskiert im HTML' {
        $prev = & $script:lauf ([pscustomobject]@{ BiosVersion = '<script>alert(1)</script>'; GpuDriver = 'x<b>y' })
        Mock -ModuleName MinibenchTest Get-DbEntries { @($prev) }
        Set-Fakten ([ordered]@{ 'BIOS/UEFI' = 'A&B vom 01.09.2026'; 'Grafik' = 'Karte "<i>"' })
        $h = MinibenchTest\New-RunHistoryHtml
        $h | Should -Not -Match '<script>'
        $h | Should -Match '&lt;script&gt;'
        $h | Should -Match 'A&amp;B'
        $h | Should -Not -Match '<i>'
    }
    It 'Referenzname im Benchmark-Hinweis ist maskiert' {
        $b = Get-SrcText 'Bericht/HtmlBericht.ps1'
        $b | Should -Not -Match "-f \`$script:Ref\.Name"
        ([regex]::Matches($b, 'ConvertTo-HtmlText \$script:Ref\.Name')).Count | Should -BeGreaterThan 1
    }
}
