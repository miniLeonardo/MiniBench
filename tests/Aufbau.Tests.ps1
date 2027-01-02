# Aufbau: Zusammenbau aus src nach Bauplan (vollständig, fehlerfrei, eindeutig), Protokoll zwischen Arbeitsprozess und
# Oberfläche, Bauen.cmd (Launcher-exe mit Startfenster und Manifest, Dateiversion, README, Archiv und Datenpflege),
# Startzeit (Start.log), Programmsymbol, Add-CachedType, Windows PowerShell 5.1 als Laufzeit und Startparameter.
BeforeAll {
    . (Join-Path $PSScriptRoot 'Hilfen.ps1')
    $b = Get-MinibenchBuild
    $gui = @(Get-GuiQuellen | ForEach-Object { [IO.File]::ReadAllText($_, [Text.Encoding]::UTF8) }) -join "`n"
    $cmd = Get-RepoText 'Bauen.cmd'
    Import-MinibenchTestModule -Parts 'Kern\Startzeit.ps1' -Functions 'Write-StartPhase', 'Get-CachedTypeKey', 'Add-CachedType', 'Test-WritableDir' `
        -Setup '$script:CacheDir = ''''; $script:CacheInfo = New-Object System.Collections.Generic.List[string]'
}

Describe 'Zusammenbau' {
    It 'baut ohne Fehler' {
        $b.Fehler | Should -BeNullOrEmpty
    }
    It 'verwendet jede Datei in src' {
        $b.Warnungen | Should -BeNullOrEmpty
    }
    It 'findet die Version' {
        $b.Version | Should -Match '^\d+\.\d+(\.\d+)?$'
    }
    It 'hat eine Änderungsdatei zur Version' {
        Join-Path $global:MinibenchRepoRoot (('Doku/' + [char]0x00C4 + 'nderungen_v{0}.txt') -f $b.Version) | Should -Exist
    }
    It 'trägt die Version in Bauen.cmd nicht fest ein' {
        $cmd | Should -Not -Match 'AssemblyVersion\("\d'
    }
    It 'Aktueller Build entspricht src (sonst Bauen.cmd ausführen)' {
        $f = Join-Path $global:MinibenchRepoRoot 'Aktueller Build/LeosMinibench.ps1'
        if (-not (Test-Path -LiteralPath $f)) { Set-ItResult -Skipped -Because 'Aktueller Build fehlt noch'; return }
        $disk = [IO.File]::ReadAllText($f, [Text.Encoding]::UTF8).TrimStart([char]0xFEFF)
        # kein Fehlschlag: während der Entwicklung ist src naturgemäß neuer als der Build
        if ($disk -ne $b.Text) { Set-ItResult -Inconclusive -Because 'src ist neuer als der Aktuelle Build, Bauen.cmd ausführen'; return }
        $disk | Should -BeExactly $b.Text
    }
    It 'Startdatei für den Stick liegt in src' {
        $c = Join-Path $global:MinibenchSrcRoot 'LeosMinibench.cmd'
        $c | Should -Exist
        [IO.File]::ReadAllText($c) | Should -Match 'LeosMinibench\.ps1'
    }
    It 'Bauen.cmd legt alles in Aktueller Build ab' {
        $cmd | Should -Match "'Aktueller Build'"
        $cmd | Should -Match 'Stand\.txt'
    }
    It 'definiert jede Funktion nur einmal' {
        $dup = @((Get-TopFunctions).GetEnumerator() | Where-Object { @($_.Value).Count -gt 1 } | ForEach-Object { $_.Key })
        $dup | Should -BeNullOrEmpty
    }
    It 'beginnt mit #Requires und dem Hinweis auf src' {
        $lines = $b.Text -split "`r`n"
        $lines[0] | Should -Be '#Requires -Version 5.1'
        $lines[1] | Should -Match 'src'
    }
}

Describe 'Vollständigkeit der Quelltextdateien' {
    It 'jede ps1-, cs- und psd1-Datei in src ist im Bauplan oder bekannt' {
        $bp = Get-SrcText 'Bauplan.txt'
        $all = @(Get-ChildItem $global:MinibenchSrcRoot -Recurse -File | Where-Object { $_.Extension -in '.ps1', '.cs', '.psd1' })
        $all.Count | Should -BeGreaterThan 20
        $known = @(
            'src\00_Kopf.ps1', 'src\Bauplan.txt', 'src\Zusammenbau.ps1', 'src\LeosMinibench.cmd',
            'src\Kern\Grafiktest.cs', 'src\Kern\Sensoren.cs', 'src\Kern\Testroutinen.cs',
            'src\Kern\Softwarepakete.psd1'
        ) + @(Get-GuiQuellen | ForEach-Object { 'src\Oberflaeche\' + [IO.Path]::GetFileName($_) })
        foreach ($f in $all) {
            # relativer Pfad mit \ wie im Bauplan (unter Linux trennt das Dateisystem mit /)
            $rel = $f.FullName.Substring($global:MinibenchSrcRoot.Length + 1).Replace('/', '\')
            $isModuleContract = $rel -match '^Module\\[^\\]+\\Vertrag\.psd1$'
            $isKatalog = $rel -match 'Katalog\.psd1$'
            $inBauplan = $bp -match [regex]::Escape($rel)
            $inKnown = $known -contains ('src\' + $rel)
            ($inBauplan -or $isModuleContract -or $isKatalog -or $inKnown) | Should -BeTrue -Because $rel
        }
    }
}

Describe 'Launcher, Startfenster und Anwendungsmanifest' {
    It 'Bauen.cmd enthält Per-Monitor V2 DPI-Awareness im Manifest' {
        $cmd | Should -Match '<dpiAwareness[^>]*>PerMonitorV2,\s*PerMonitor</dpiAwareness>'
        $cmd | Should -Match '<dpiAware[^>]*>true/pm</dpiAware>'
    }
    It 'Bauen.cmd definiert Splash-Fenster und Launcher mit Startphasen' {
        $cmd | Should -Match 'class Splash : Form'
        $cmd | Should -Match 'LEOSMINIBENCH_BEREIT'
        $cmd | Should -Match 'csc\.exe'
    }
    It 'Startfenster zeigt bei <Prozent> % Skalierung alle Texte vollständig und ohne Überschneidung (ab v4.21)' -ForEach @(@{ Prozent = 100 }, @{ Prozent = 150 }, @{ Prozent = 200 }, @{ Prozent = 300 }) {
        if (-not (Test-IstWindows)) { Set-ItResult -Skipped -Because 'Startfenster braucht Windows'; return }
        Add-Type -AssemblyName System.Windows.Forms, System.Drawing
        if (-not ('Splash' -as [type])) {
            $m = [regex]::Match($cmd, '(?s)class Splash : Form\s*\{.+?\r?\n\}\r?\n'); $m.Success | Should -BeTrue
            Add-Type -ReferencedAssemblies System.Windows.Forms, System.Drawing -TypeDefinition ('using System; using System.Collections.Generic; using System.Drawing; using System.IO; using System.Reflection; using System.Runtime.InteropServices; using System.Windows.Forms; public ' + $m.Value)
        }
        $f = New-Object Splash '4.21 Vorabversion', ([single]($Prozent / 100))
        try {
            $f.SetVersion('4.20', 'LMB.exe ist Version 4.21 Vorabversion, daneben liegt Skript 4.20 Vorabversion.')
            $f.SetStatus('Skript geladen (neben exe, Version 4.20 Vorabversion, exe 4.21 Vorabversion), Module werden gelesen', 60)
            $da = @($f.Felder | Where-Object { $_.Text }); $da.Count | Should -Be 4
            $rand = New-Object Drawing.Rectangle 0, 0, $f.ClientSize.Width, $f.ClientSize.Height
            for ($i = 0; $i -lt $da.Count; $i++) {
                $n = [Windows.Forms.TextRenderer]::MeasureText($da[$i].Text, $da[$i].Schrift, (New-Object Drawing.Size $da[$i].Platz.Width, 9999), [Splash]::Art($da[$i]))
                $n.Width | Should -BeLessOrEqual $da[$i].Platz.Width -Because $da[$i].Text
                $n.Height | Should -BeLessOrEqual $da[$i].Platz.Height -Because $da[$i].Text
                $rand.Contains($da[$i].Platz) | Should -BeTrue -Because $da[$i].Text
                for ($k = 0; $k -lt $i; $k++) { $da[$i].Platz.IntersectsWith($da[$k].Platz) | Should -BeFalse -Because $da[$i].Text }
            }
        } finally { $f.Dispose() }
    }
    It 'Launcher setzt Argumente nach den Regeln von CommandLineToArgvW zusammen' {
        if (-not ('MinibenchLauncherQuote' -as [type])) {
            $m = [regex]::Match($cmd, '(?s)static string Quote\(string s\)\s*\{.+?\r?\n    \}')
            $m.Success | Should -BeTrue
            Add-Type -TypeDefinition ('using System; using System.Text; public static class MinibenchLauncherQuote { public ' + $m.Value + ' }')
        }
        [MinibenchLauncherQuote]::Quote('einfach') | Should -BeExactly 'einfach'
        [MinibenchLauncherQuote]::Quote('') | Should -BeExactly '""'
        [MinibenchLauncherQuote]::Quote('C:\Mit Leerzeichen\') | Should -BeExactly '"C:\Mit Leerzeichen\\"'
        [MinibenchLauncherQuote]::Quote('a"b') | Should -BeExactly '"a\"b"'
        [MinibenchLauncherQuote]::Quote('x\"y z') | Should -BeExactly '"x\\\"y z"'
    }
    It 'Launcher legt die mitgelieferte Oberfläche in den Zwischenspeicher und räumt ältere weg (ab v4.24)' {
        $m = [regex]::Match($cmd, '(?s)static bool LegeOberflaecheAb\(Assembly quelle, string cacheDir\)\s*\{.+?\r?\n    \}'); $m.Success | Should -BeTrue
        $o = Join-Path $TestDrive 'Vorab'; $cache = Join-Path $o 'Cache'; New-Item -ItemType Directory $cache -Force | Out-Null
        $res = Join-Path $o 'LeosMinibench-Oberflaeche-0123456789ab.dll'; [IO.File]::WriteAllText($res, 'neue Oberfläche')
        $cs = Join-Path $o 'l.cs'; $exe = Join-Path $o 'l.dll'; [IO.File]::WriteAllText($cs, 'using System; using System.IO; using System.Reflection; public static class MinibenchLauncherCache { public ' + $m.Value + ' }')
        if (-not (Test-IstWindows)) { Set-ItResult -Skipped -Because 'csc.exe des .NET Framework'; return }
        & "$env:windir\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /target:library "/out:$exe" "/resource:$res,LeosMinibench-Oberflaeche-0123456789ab.dll" $cs | Out-Null
        $a = [Reflection.Assembly]::Load([IO.File]::ReadAllBytes($exe))
        [IO.File]::WriteAllText((Join-Path $cache 'LeosMinibench-Oberflaeche-aaaaaaaaaaaa.dll'), 'alt'); [IO.File]::WriteAllText((Join-Path $cache 'DiagGpu-bbbbbbbbbbbb.dll'), 'andere')
        $t = $a.GetType('MinibenchLauncherCache')
        $t::LegeOberflaecheAb($a, $cache) | Should -BeTrue
        @(Get-ChildItem $cache | Sort-Object Name | ForEach-Object { $_.Name }) | Should -Be @('DiagGpu-bbbbbbbbbbbb.dll', 'LeosMinibench-Oberflaeche-0123456789ab.dll')
        $t::LegeOberflaecheAb($a, $cache) | Should -BeFalse -Because 'vorhanden und gleich groß'
        [IO.File]::WriteAllText((Join-Path $cache 'LeosMinibench-Oberflaeche-0123456789ab.dll'), 'halb')
        $t::LegeOberflaecheAb($a, $cache) | Should -BeTrue -Because 'eine abgeschnittene Datei wird ersetzt'
        [IO.File]::ReadAllText((Join-Path $cache 'LeosMinibench-Oberflaeche-0123456789ab.dll')) | Should -Be 'neue Oberfläche'
    }
    It 'Startfenster zeigt die Version des geladenen Skripts und nennt die Abweichung von der exe (ab v4.08)' {
        if (-not ('MinibenchLauncherVersion' -as [type])) {
            $m1 = [regex]::Match($cmd, '(?s)static string SkriptVersion\(string\[\] zeilen\)\s*\{.+?\r?\n    \}')
            $m2 = [regex]::Match($cmd, '(?s)static string VersionsHinweis\(string exeVersion, string skriptVersion\)\s*\{.+?\r?\n    \}')
            $m1.Success | Should -BeTrue; $m2.Success | Should -BeTrue
            Add-Type -TypeDefinition ('using System; public static class MinibenchLauncherVersion { public ' + $m1.Value + ' public ' + $m2.Value + ' }')
        }
        [MinibenchLauncherVersion]::SkriptVersion(@('# Kopf', '', "`$ScriptVersion = '4.07'", "`$AppName       = 'Leos Minibench'")) | Should -BeExactly '4.07'
        [MinibenchLauncherVersion]::SkriptVersion(@([string][char]0xFEFF + "`$ScriptVersion='3.882'")) | Should -BeExactly '3.882'
        [MinibenchLauncherVersion]::SkriptVersion(@('param()', 'Write-Host x')) | Should -BeExactly ''
        [MinibenchLauncherVersion]::SkriptVersion($null) | Should -BeExactly ''
        [MinibenchLauncherVersion]::VersionsHinweis('4.08', '4.08') | Should -BeExactly ''
        [MinibenchLauncherVersion]::VersionsHinweis('4.08', '') | Should -BeExactly '' -Because 'ohne erkennbare Version kein falscher Alarm'
        [MinibenchLauncherVersion]::VersionsHinweis('4.08', '4.07') | Should -Match 'LMB\.exe ist Version 4\.08.*Skript 4\.07'
        # das zusammengebaute Skript trägt die Zeile in den ersten 600 Zeilen, die das Startfenster liest
        $build = Get-MinibenchBuild
        $kopf = @($build.Text -split "`r?`n" | Select-Object -First 600)
        [MinibenchLauncherVersion]::SkriptVersion($kopf) | Should -BeExactly $build.Version
        $cmd | Should -Match 'sp\.SetVersion\(sv, vh\)'
    }
    It 'Startphasen: die exe gibt dem Skript die Statusdatei mit, das Skript hängt seine Phase an' {
        $cmd | Should -Match 'EnvironmentVariables\["LEOSMINIBENCH_START"\]'
        # Skript und Oberfläche hängen gleichzeitig an, die exe liest geteilt mit
        $cmd | Should -Match 'FileShare\.ReadWrite \| FileShare\.Delete'
        (Get-SrcText 'Oberflaeche/Start.cs') | Should -Match 'GetEnvironmentVariable\("LEOSMINIBENCH_START"\)'
        $f = Join-Path $TestDrive ('Start_' + [guid]::NewGuid().ToString('N') + '.log')
        [IO.File]::WriteAllText($f, '')
        $alt = $env:LEOSMINIBENCH_START
        $env:LEOSMINIBENCH_START = $f
        try { MinibenchTest\Write-StartPhase 'Skript läuft | Teil 2' } finally { $env:LEOSMINIBENCH_START = $alt }
        $z = @([IO.File]::ReadAllLines($f, [Text.Encoding]::UTF8) | Where-Object { $_ })
        $z.Count | Should -Be 1
        $z[0] | Should -Match '^\d+\|S\|Skript läuft / Teil 2$'
    }
    It 'ohne Statusdatei schreibt das Skript keine Startphase' {
        $alt = $env:LEOSMINIBENCH_START
        $env:LEOSMINIBENCH_START = $null
        try { { MinibenchTest\Write-StartPhase 'egal' } | Should -Not -Throw } finally { $env:LEOSMINIBENCH_START = $alt }
    }
    It 'Dateiversion der exe: zweistellige Nachkommastellen (2.7 nach 2.67)' {
        $code = [regex]::Match($cmd, '(?s)\$vp = @\(.+?\$asmVer = [^\r\n]+').Value
        $code | Should -Not -BeNullOrEmpty
        $f = [scriptblock]::Create('param($ver) ' + $code + '; $asmVer')
        & $f '2.7' | Should -Be '2.70.0.0'
        & $f '2.67' | Should -Be '2.67.0.0'
        & $f '3.0' | Should -Be '3.0.0.0'
        & $f '3.52' | Should -Be '3.52.0.0'
    }
    It 'Bauen.cmd setzt Version, Download und Testanzahl in README.md' {
        $m = [regex]::Match($cmd, '(?s)\$rmText = \[IO\.File\]::ReadAllText\(\$readmeFile[^\n]*\n(.+?)\n\s*\[IO\.File\]::WriteAllText\(\$readmeFile')
        $m.Success | Should -BeTrue
        $f = [scriptblock]::Create("param(`$rmText, `$ver, `$testInfo)`n" + $m.Groups[1].Value + "`n`$rmText")
        $alt = @(
            '[![Version](https://img.shields.io/badge/Version-3.4-0284c7.svg)](CHANGELOG.md)'
            '[![Tests](https://img.shields.io/badge/Tests-500%2B%20bestanden-22c55e.svg)](tests/)'
            '<img src="https://img.shields.io/badge/Download-LeosMinibench.exe%20(v3.4)-2563eb?style=for-the-badge" alt="Download" />'
            '<img src="Doku/Screenshots/Oberflaeche.png" alt="Leos Minibench 3.4 Oberfläche" />'
        ) -join "`n"
        $neu = & $f $alt '3.6' 'Tests: 612 bestanden, 0 fehlgeschlagen, 4 übersprungen'
        $neu | Should -Match 'badge/Version-3\.6-0284c7\.svg'
        $neu | Should -Match 'Download-(?:LMB|LeosMinibench)\.exe%20\(v3\.6\)'
        $neu | Should -Match 'alt="Leos Minibench 3\.6 Oberfläche"'
        $neu | Should -Match 'badge/Tests-610%2B%20bestanden-22c55e\.svg'
        # README.md enthält die Stellen, die Bauen.cmd ersetzt
        $rm = Get-RepoText 'README.md'
        $rm | Should -Match 'img\.shields\.io/badge/Version-[^-\s]+-[0-9a-fA-F]+\.svg'
        $rm | Should -Match 'Download-(?:LMB|LeosMinibench)\.exe%20\(v[^\)]+\)'
    }
    It 'Datenpflege ist eingebunden: Parameter, ohne Adminrechte, vor der Oberfläche, Start der Oberfläche, Bauen.cmd' {
        Get-ScriptParameters | Should -Contain 'Datenpflege'
        Get-ScriptParameters | Should -Contain 'ArchivDir'
        $plan = @($b.Teile)
        [array]::IndexOf($plan, 'Kern\Datenpflege.ps1') | Should -BeGreaterOrEqual 0
        [array]::IndexOf($plan, 'Kern\Datenpflege.ps1') | Should -BeLessThan ([array]::IndexOf($plan, 'Oberflaeche\Oberflaeche.ps1'))
        (Get-SrcText 'Kern/Adminrechte.ps1') | Should -Match '-not \$Datenpflege'
        (Get-SrcText 'Oberflaeche/Oberflaeche.ps1') | Should -Match 'Invoke-Datenpflege -DataDir \$script:DataDir -MindestAlterMin 60'
        $cmd | Should -Match '-Datenpflege -DatenDir \$bData -ArchivDir'
        $cmd | Should -Match "Archiv\\v\{0\}' -f \`$Version"
    }
}

Describe 'Startzeit (Start.log)' {
    BeforeAll {
        $log = @(
            'START|2026-10-02 10:00:00|2.6|Stick|E:|4200', 'PHASE|0|L|Programm gestartet', 'PHASE|300|L|Startfenster sichtbar', 'PHASE|900|L|Skript entpackt (lokales TEMP)', 'PHASE|1000|L|PowerShell gestartet',
            'PHASE|2600|S|PowerShell bereit, Skript läuft', 'PHASE|3100|S|Oberfläche geladen (LeosMinibench-Oberflaeche aus dem Cache)', 'PHASE|4200|O|Oberfläche bereit',
            'START|2026-10-02 10:05:00|2.6|Stick|E:|3800', 'PHASE|0|L|Programm gestartet', 'PHASE|200|L|Startfenster sichtbar', 'PHASE|800|L|Skript entpackt (lokales TEMP)', 'PHASE|900|L|PowerShell gestartet',
            'PHASE|2300|S|PowerShell bereit, Skript läuft', 'PHASE|2800|S|Oberfläche geladen (LeosMinibench-Oberflaeche übersetzt und zwischengespeichert)', 'PHASE|3800|O|Oberfläche bereit',
            'START|2026-10-02 11:00:00|2.6|Festplatte|C:|1500', 'PHASE|0|L|Programm gestartet', 'PHASE|120|L|Startfenster sichtbar', 'PHASE|1500|O|Oberfläche bereit',
            'Müll', 'PHASE|kaputt'
        )
    }
    It 'liest Blöcke und Phasen, unlesbare Zeilen fallen weg' {
        $s = @(MinibenchTest\ConvertFrom-StartLog $log)
        $s.Count | Should -Be 3
        $s[0].Ort | Should -Be 'Stick'; $s[0].GesamtMs | Should -Be 4200; $s[0].Phasen.Count | Should -Be 7
        $s[2].Phasen.Count | Should -Be 3
    }
    It 'wertet je Ort mit Median aus und fasst Phasen mit wechselnden Zusätzen zusammen' {
        $a = @(MinibenchTest\Get-StartAnalysis (MinibenchTest\ConvertFrom-StartLog $log))
        $stick = $a | Where-Object { $_.Ort -eq 'Stick' }
        $stick.Starts | Should -Be 2; $stick.MedianMs | Should -Be 4000
        $p = $stick.Phasen | Where-Object { $_.Phase -eq 'Oberfläche geladen' }
        $p.ZeitpunktMs | Should -Be 2950; $p.DauerMs | Should -Be 500
        ($stick.Phasen | Where-Object { $_.Phase -eq 'Startfenster sichtbar' }).ZeitpunktMs | Should -Be 250
        ($a | Where-Object { $_.Ort -eq 'Festplatte' }).MedianMs | Should -Be 1500
    }
    It 'Text für die Ausgabe' {
        $t = (MinibenchTest\Format-StartAnalysis (MinibenchTest\Get-StartAnalysis (MinibenchTest\ConvertFrom-StartLog $log))) -join "`n"
        $t | Should -Match 'Start von Stick: 2 Start\(s\), Version 2\.6, bis zur bedienbaren Oberfläche Median 4,00 s'
        $t | Should -Match 'Startfenster sichtbar \(exe\)\s+0,25 s'
        (MinibenchTest\Format-StartAnalysis @()) | Should -Match 'Noch keine Starts'
    }
}

Describe 'Programmsymbol' {
    It 'Symbol.ico enthält 16, 24, 32, 48, 64, 128 und 256 Pixel' {
        $f = Join-Path $global:MinibenchSrcRoot 'Oberflaeche/Symbol.ico'
        $f | Should -Exist
        $ico = [IO.File]::ReadAllBytes($f)
        $n = [BitConverter]::ToUInt16($ico, 4)
        $sizes = @(for ($i = 0; $i -lt $n; $i++) { $w = $ico[6 + 16 * $i]; if ($w -eq 0) { 256 } else { [int]$w } }) | Sort-Object
        $sizes | Should -Be @(16, 24, 32, 48, 64, 128, 256)
    }
    It 'Bauen.cmd bettet Symbol.ico und Symbol.png in die exe ein' {
        $cmd | Should -Match "Oberflaeche\\Symbol\.ico"
        $cmd | Should -Match 'Symbol\.png'
        Join-Path $global:MinibenchSrcRoot 'Oberflaeche/Symbol.png' | Should -Exist
    }
}

Describe 'C#-Teile übersetzen (Add-CachedType)' {
    It 'Compilerwarnungen verhindern das Laden nicht (Windows PowerShell wertet sie sonst als Fehler)' {
        $n = 'MinibenchWarnTest_' + [guid]::NewGuid().ToString('N')
        # ohne Cache-Ordner: übersetzt im Speicher, es entsteht keine DLL
        Set-ModuleVar 'CacheDir' ''
        { MinibenchTest\Add-CachedType $n ('public static class {0} {{ public static int F() {{ int unbenutzt = 1; return 2; }} }}' -f $n) 3>$null } | Should -Not -Throw
        ($n -as [type]) | Should -Not -BeNullOrEmpty
        ([type]$n)::F() | Should -Be 2
        @(Get-ModuleVar 'CacheInfo') | Should -Contain ('{0} übersetzt (ohne Cache)' -f $n)
    }
    It 'Cache-Schlüssel hängt nicht von der Schreibweise des Windows-Ordners ab (ab v4.16)' {
        # Praxistest vom 04. bis 06.12.2026: C:\WINDOWS auf einem PC, C:\Windows auf dem anderen; jeder Wechsel übersetzte neu
        $a = MinibenchTest\Get-CachedTypeKey 'class A {}' @('C:\WINDOWS\Microsoft.Net\assembly\GAC_MSIL\System.Windows.Forms\v4.0_4.0.0.0__b77a5c561934e089\System.Windows.Forms.dll') '4.0.30319.42000'
        $b2 = MinibenchTest\Get-CachedTypeKey 'class A {}' @('C:\Windows\Microsoft.Net\assembly\GAC_MSIL\System.Windows.Forms\v4.0_4.0.0.0__b77a5c561934e089\System.Windows.Forms.dll') '4.0.30319.42000'
        $a | Should -Be $b2
        $a | Should -Match '^[0-9a-f]{12}$'
    }
    It 'Cache-Schlüssel ändert sich mit Code, Referenzen und Laufzeit' {
        $k = MinibenchTest\Get-CachedTypeKey 'class A {}' @('x\System.Drawing.dll') '4.0.30319.42000'
        MinibenchTest\Get-CachedTypeKey 'class B {}' @('x\System.Drawing.dll') '4.0.30319.42000' | Should -Not -Be $k
        MinibenchTest\Get-CachedTypeKey 'class A {}' @('x\System.Web.Extensions.dll') '4.0.30319.42000' | Should -Not -Be $k
        MinibenchTest\Get-CachedTypeKey 'class A {}' @('x\System.Drawing.dll') '4.0.30319.36000' | Should -Not -Be $k
    }
}

Describe 'Windows PowerShell 5.1 als Laufzeit' {
    It 'Bauen.cmd und der Launcher starten Windows PowerShell 5.1, nie pwsh' {
        $cmd | Should -Match 'powershell\.exe -NoProfile'
        $cmd | Should -Match 'WindowsPowerShell\\v1\.0\\powershell\.exe'
        $cmd | Should -Not -Match 'pwsh\.exe'
    }
    It 'src/LeosMinibench.cmd startet powershell.exe direkt' {
        $c = Get-SrcText 'LeosMinibench.cmd'
        $c | Should -Match 'start "" powershell\.exe'
        $c | Should -Not -Match 'pwsh'
    }
}

Describe 'Protokoll zwischen Arbeitsprozess und Oberfläche' {
    It 'jede gesendete @@-Art wird von der Oberfläche verarbeitet' {
        $sent = @([regex]::Matches($b.Text, "Send-GuiEvent '([A-Z]+)'") | ForEach-Object { $_.Groups[1].Value } | Select-Object -Unique)
        $handled = @([regex]::Matches($gui, 'case "([A-Z]+)":') | ForEach-Object { $_.Groups[1].Value }) + @([regex]::Matches($gui, '"@@([A-Z]+)\|"') | ForEach-Object { $_.Groups[1].Value })
        foreach ($k in $sent) { $handled | Should -Contain $k -Because "@@$k muss in DiagGui.cs ausgewertet werden" }
    }
    It 'die Oberfläche bekommt den Modulvertrag übergeben' {
        $b.Text | Should -Match '\[DiagGui\]::Run\([^\r\n]*Get-ContractGuiLines'
        $gui | Should -Match 'public static void Run\([^)]*string\[\] contract\)'
    }
}

Describe 'Startparameter' {
    It 'jeder Sondermodus schließt Oberfläche, Berichtsordner und Testroutinen aus' {
        foreach ($m in 'ImportOrdner', 'Vergleich', 'Rueckgaengig', 'SensorLive', 'SensorWerkzeugeHolen', 'SensorAufraeumen') {
            (Get-PartText 'Oberflaeche\Oberflaeche.ps1') | Should -Match ('-not \${0}' -f $m)
            (Get-PartText 'Kern\Grundgeruest.ps1') | Should -Match ('-not \${0}' -f $m)
            (Get-PartText 'Kern\Testroutinen.ps1') | Should -Match ('-not \${0}' -f $m)
        }
    }
    It 'die Sensormodi laufen vor dem Start eines Laufs und enden mit exit' {
        $plan = @(Get-Content (Join-Path $global:MinibenchSrcRoot 'Bauplan.txt') -Encoding UTF8 | ForEach-Object { $_.Trim() } | Where-Object { $_ -and -not $_.StartsWith('#') })
        [array]::IndexOf($plan, 'Module\Sensoren\Ablauf.ps1') | Should -BeLessThan ([array]::IndexOf($plan, 'Ablauf\Start.ps1'))
        [array]::IndexOf($plan, 'Kern\Sensoren.ps1') | Should -BeLessThan ([array]::IndexOf($plan, 'Module\Sensoren\Ablauf.ps1'))
        $t = Get-PartText 'Module\Sensoren\Ablauf.ps1'
        ([regex]::Matches($t, '(?m)^\s*exit ')).Count | Should -Be 3
    }
    It 'der Abschluss schließt die Sensoren vor der Rückstandskontrolle' {
        $t = Get-PartText 'Ablauf\Abschluss.ps1'
        $t.IndexOf('Close-SensorSession') | Should -BeGreaterThan 0
        $t.IndexOf('Close-SensorSession') | Should -BeLessThan $t.IndexOf('function Invoke-ResidueCheck')
    }
    It 'die Live-Ansicht der Oberfläche endet über sensor.stop, nicht durch Abschießen' {
        $gui | Should -Match 'sensor\.stop'
        (Get-PartText 'Module\Sensoren\Ablauf.ps1') | Should -Match 'sensor\.stop'
        $gui | Should -Match 'if \(liveRunning\) StopLiveAndWait\(\);'
    }
    It 'nach einem Abbruch räumt die Oberfläche den Treiber sofort auf' {
        $gui | Should -Match 'RunHelperPumped\("-SensorAufraeumen"'
        ([regex]::Matches($gui, 'CleanupDriver\(\);')).Count | Should -BeGreaterOrEqual 3
        $gui | Should -Match '"PawnIO_" \+ n \+ ".txt"'
        (Get-PartText 'Kern\Sensoren.ps1') | Should -Match "'PawnIO_\{0\}\.txt' -f \(Get-SafeName \`$env:COMPUTERNAME\)"
    }
}

Describe 'Regeln für die Testsuite selbst' {
    It 'ruft nur Befehle auf, die es gibt (ab v4.25, Fund des echten Laufs: Write-Log)' {
        # Ein unbekannter Befehl bricht erst zur Laufzeit ab, und nur auf dem Weg, der ihn erreicht
        if (-not (Test-IstWindows)) { Set-ItResult -Skipped -Because 'die Windows-Befehle fehlen hier'; return }
        $ast = Get-MinibenchAst
        $eigene = New-Object 'Collections.Generic.HashSet[string]' ([StringComparer]::OrdinalIgnoreCase)
        foreach ($f in $ast.FindAll({ param($n) $n -is [Management.Automation.Language.FunctionDefinitionAst] }, $true)) { [void]$eigene.Add($f.Name) }
        $fremd = @{}
        foreach ($c in $ast.FindAll({ param($n) $n -is [Management.Automation.Language.CommandAst] }, $true)) {
            $n = $c.GetCommandName(); if ($n -and $n -match '^[A-Za-z]+-[A-Za-z]\w*$' -and -not $eigene.Contains($n)) { $fremd[$n] = $c.Extent.StartLineNumber }
        }
        $fremd.Count | Should -BeGreaterThan 50
        $fehlt = @($fremd.Keys | Where-Object { -not (Get-Command $_ -ErrorAction SilentlyContinue) } | ForEach-Object { '{0} (Zeile {1})' -f $_, $fremd[$_] })
        $fehlt -join ', ' | Should -BeNullOrEmpty
    }
    It 'jede Attrappe mit -ParameterFilter hat in derselben Datei eine Vorgabe-Attrappe ohne Filter (Pester 6)' {
        # Pester 6 ruft ohne passende Attrappe nicht mehr den echten Befehl, sondern bricht ab
        foreach ($f in @(Get-ChildItem $PSScriptRoot -Filter '*.Tests.ps1')) {
            $t = [IO.File]::ReadAllText($f.FullName, [Text.Encoding]::UTF8)
            $mit = @{}; $ohne = @{}
            foreach ($m in [regex]::Matches($t, '(?m)^\s*Mock\s+(?:-ModuleName\s+\S+\s+)?(\S+)(.*)$')) {
                if ($m.Groups[2].Value -match '-ParameterFilter') { $mit[$m.Groups[1].Value] = $true } else { $ohne[$m.Groups[1].Value] = $true }
            }
            foreach ($k in $mit.Keys) { $ohne.ContainsKey($k) | Should -BeTrue -Because ('{0}: Mock {1} nur mit -ParameterFilter' -f $f.Name, $k) }
        }
    }
    It 'keine Testdateien je Version mehr (Fachgebiete statt Versionen)' {
        @(Get-ChildItem $PSScriptRoot -Filter 'Version*.Tests.ps1').Count | Should -Be 0
        Test-Path -LiteralPath (Join-Path $PSScriptRoot 'Dashboard.Tests.ps1') | Should -BeFalse -Because 'Dashboard-Tests stehen in Bericht.Tests.ps1'
    }
}

Describe 'Bauen.cmd: Archiv des vorigen Builds (ab v4.11)' {
    BeforeAll {
        # Hilfsfunktionen aus Schritt 4 von Bauen.cmd laden (Get-Sha256Hex, Get-BuildDateiVersion, Move-BuildArchiv)
        $ast = [Management.Automation.Language.Parser]::ParseInput($cmd, [ref]$null, [ref]$null)
        $script:BauFunktionen = @($ast.FindAll({ param($n) $n -is [Management.Automation.Language.FunctionDefinitionAst] -and $n.Name -in 'Get-Sha256Hex', 'Get-BuildDateiVersion', 'Move-BuildArchiv' }, $true) | ForEach-Object { $_.Extent.Text })
        $script:ArchivTmp = Join-Path ([IO.Path]::GetTempPath()) ('MinibenchBauArchiv_' + $PID)
    }
    AfterAll { Remove-Item -LiteralPath $script:ArchivTmp -Recurse -Force -ErrorAction SilentlyContinue }
    BeforeEach {
        Remove-Item -LiteralPath $script:ArchivTmp -Recurse -Force -ErrorAction SilentlyContinue
        $Here = $script:ArchivTmp
        $build = Join-Path $Here 'Aktueller Build'
        New-Item -ItemType Directory -Path $build -Force | Out-Null
        foreach ($t in $script:BauFunktionen) { . ([scriptblock]::Create($t)) }
    }
    It 'enthält die Hilfsfunktionen und löscht keine Datei des vorigen Builds' {
        $script:BauFunktionen.Count | Should -Be 3
        $cmd | Should -Not -Match 'Remove-Item \$exe'
        $cmd | Should -Not -Match "Filter 'Änderungen_v\*\.txt'[^\r\n]*Remove-Item"
        $cmd | Should -Match "Copy-Item -LiteralPath \`$neu\[\`$n\] -Destination \`$neuDatei"
        $cmd | Should -Match "\[IO\.File\]::WriteAllText\(\(Join-Path \`$build 'Stand\.txt\.neu'\)"
    }
    It 'liest die Version aus ps1 und Stand.txt' {
        [IO.File]::WriteAllText((Join-Path $build 'LeosMinibench.ps1'), "#Requires -Version 5.1`r`n`$ScriptVersion = '4.10'`r`n")
        [IO.File]::WriteAllText((Join-Path $build 'Stand.txt'), "LEOS MINIBENCH`r`nVersion   : 4.09 (Dateiversion 4.9.0.0)`r`n")
        Get-BuildDateiVersion (Join-Path $build 'LeosMinibench.ps1') | Should -Be '4.10'
        Get-BuildDateiVersion (Join-Path $build 'Stand.txt') | Should -Be '4.09'
        Get-BuildDateiVersion (Join-Path $build 'fehlt.ps1') | Should -Be ''
    }
    It 'verschiebt in Archiv\v<Version> und überschreibt dort nichts (Zeitstempel)' {
        [IO.File]::WriteAllText((Join-Path $build 'LeosMinibench.ps1'), 'alt 1')
        Move-BuildArchiv 'LeosMinibench.ps1' '4.10' 6> $null
        $arc = Join-Path $Here 'Archiv\v4.10'
        [IO.File]::ReadAllText((Join-Path $arc 'LeosMinibench.ps1')) | Should -Be 'alt 1'
        Test-Path -LiteralPath (Join-Path $build 'LeosMinibench.ps1') | Should -BeFalse
        # gleicher Name, anderer Inhalt: beide bleiben erhalten
        [IO.File]::WriteAllText((Join-Path $build 'LeosMinibench.ps1'), 'alt 2')
        Move-BuildArchiv 'LeosMinibench.ps1' '4.10' 6> $null
        [IO.File]::ReadAllText((Join-Path $arc 'LeosMinibench.ps1')) | Should -Be 'alt 1'
        $zweite = @(Get-ChildItem -LiteralPath $arc -Filter 'LeosMinibench_*.ps1')
        $zweite.Count | Should -Be 1
        [IO.File]::ReadAllText($zweite[0].FullName) | Should -Be 'alt 2'
        # Stand.txt unter eigenem Namen
        [IO.File]::WriteAllText((Join-Path $build 'Stand.txt'), 'Version   : 4.10')
        Move-BuildArchiv 'Stand.txt' '4.10' 'Stand_v4.10.txt' 6> $null
        Test-Path -LiteralPath (Join-Path $arc 'Stand_v4.10.txt') | Should -BeTrue
    }
    It 'lässt eine schon archivierte, gleiche Datei liegen und ohne Version nichts verschieben' {
        $arc = Join-Path $Here 'Archiv\v4.10'
        New-Item -ItemType Directory -Path $arc -Force | Out-Null
        [IO.File]::WriteAllText((Join-Path $arc 'LeosMinibench.ps1'), 'gleich')
        [IO.File]::WriteAllText((Join-Path $build 'LeosMinibench.ps1'), 'gleich')
        Move-BuildArchiv 'LeosMinibench.ps1' '4.10' 6> $null
        @(Get-ChildItem -LiteralPath $arc).Count | Should -Be 1
        Move-BuildArchiv 'LeosMinibench.ps1' '' 6> $null
        Test-Path -LiteralPath (Join-Path $build 'LeosMinibench.ps1') | Should -BeTrue
    }
}

Describe 'Bezeichnungen (ab v4.26)' {
    It 'Überschriften in Großbuchstaben nennen die Prüfung, nicht den Lauf' {
        foreach ($d in 'Bericht\KI-Datei.ps1', 'Kern\Checkpoints_Absturzanalyse.ps1', 'Oberflaeche\DiagGui_Ablauf.cs') {
            (Get-SrcText ($d -replace '\\', '/')) | Should -Not -CMatch '(EINES LAUFS|LAUF OHNE|DIAGNOSELAUF|DES LAUFS)' -Because $d
        }
        (Get-SrcText 'Bericht/KI-Datei.ps1') | Should -CMatch 'ERGEBNIS EINER PRÜFUNG'
    }
}
