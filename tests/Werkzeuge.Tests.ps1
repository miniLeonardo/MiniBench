# Werkzeug-Manifest: nur Dateien mit passendem SHA-256 werden ausgeführt
BeforeAll {
    . (Join-Path $PSScriptRoot 'Hilfen.ps1')
    Import-MinibenchTestModule -Parts 'Kern\Werkzeuge.ps1'
    function New-ToolsDir {
        $d = Join-Path $TestDrive ([guid]::NewGuid().ToString('N'))
        New-Item -ItemType Directory -Path (Join-Path $d 'smartmontools/bin') -Force | Out-Null
        Set-Content -LiteralPath (Join-Path $d 'smartmontools/bin/smartctl.exe') -Value 'Originaldatei' -NoNewline
        & (Get-Module MinibenchTest) { $script:ToolIssues.Clear() }
        return $d
    }
}

Describe 'SHA-256' {
    It 'entspricht dem Prüfwert aus FIPS 180-2 für "abc"' {
        $f = Join-Path $TestDrive 'abc.txt'; [IO.File]::WriteAllText($f, 'abc')
        MinibenchTest\Get-FileSha256 $f | Should -Be 'ba7816bf8f01cfea414140de5dae2223b00361a396177a9cb410ff61f20015ad'
    }
    It 'normalisiert Pfade mit .. und liefert für fehlende Dateien einen leeren Wert statt eines Fehlers' {
        $d = Join-Path $TestDrive 'sha'; New-Item -ItemType Directory -Path (Join-Path $d 'unter') -Force | Out-Null
        $f = Join-Path $d 'abc.txt'; [IO.File]::WriteAllText($f, 'abc')
        MinibenchTest\Get-FileSha256 (Join-Path (Join-Path $d 'unter') (Join-Path '..' 'abc.txt')) | Should -Be 'ba7816bf8f01cfea414140de5dae2223b00361a396177a9cb410ff61f20015ad'
        { MinibenchTest\Get-FileSha256 (Join-Path $d 'fehlt.exe') } | Should -Not -Throw
        MinibenchTest\Get-FileSha256 (Join-Path $d 'fehlt.exe') | Should -Be ''
        MinibenchTest\Get-FileSha256 '' | Should -Be ''
    }
}

Describe 'Gerätedatei sicher schreiben (ab v4.16)' {
    It 'legt die Datei an, ersetzt sie vollständig und lässt keine Zwischendatei zurück' {
        $f = Join-Path $TestDrive ('Geraete_{0}.json' -f $PID)
        MinibenchTest\Write-TextFileSafe $f 'erste Fassung mit langem Inhalt' (New-Object Text.UTF8Encoding($false))
        [IO.File]::ReadAllText($f) | Should -Be 'erste Fassung mit langem Inhalt'
        MinibenchTest\Write-TextFileSafe $f 'zweite' (New-Object Text.UTF8Encoding($false))
        [IO.File]::ReadAllText($f) | Should -Be 'zweite'
        Test-Path -LiteralPath ($f + '.neu') | Should -BeFalse
    }
    It 'Save-DeviceSettings schreibt über die Zwischendatei' {
        $f = Join-Path $TestDrive ('Geraete2_{0}.json' -f $PID)
        MinibenchTest\Save-DeviceSettings @{ 'G-1' = [ordered]@{ Name = 'PC'; SensorAus = @('Storage|2026-12-07') } } $f | Should -BeTrue
        (Get-Content -LiteralPath $f -Raw -Encoding UTF8) | Should -Match 'Storage\|2026-12-07'
        Test-Path -LiteralPath ($f + '.neu') | Should -BeFalse
    }
}

Describe 'Manifest' {
    BeforeEach { $tools = New-ToolsDir; $exe = Join-Path $tools 'smartmontools/bin/smartctl.exe' }
    It 'nimmt eine Datei auf und gibt sie danach frei' {
        $e = MinibenchTest\Register-Tool -Name 'smartctl' -Path $exe -Lizenz 'GPL-2.0-or-later' -Quelle 'winget' -ToolsDir $tools
        $e.SHA256 | Should -Be (MinibenchTest\Get-FileSha256 $exe)
        $e.Datei | Should -Be ([IO.Path]::Combine('smartmontools', 'bin', 'smartctl.exe'))
        MinibenchTest\Get-VerifiedTool 'smartctl' $tools | Should -Be (Join-Path $tools $e.Datei)
        $j = Get-Content (Join-Path $tools 'Tools.json') -Raw -Encoding UTF8 | ConvertFrom-Json
        $j.Format | Should -Be 'Minibench-Tools/1'
        $j.Werkzeuge[0].Lizenz | Should -Be 'GPL-2.0-or-later'
    }
    It 'sperrt eine veränderte Datei und meldet das' {
        [void](MinibenchTest\Register-Tool -Name 'smartctl' -Path $exe -ToolsDir $tools)
        Set-Content -LiteralPath $exe -Value 'ausgetauscht' -NoNewline
        MinibenchTest\Get-VerifiedTool 'smartctl' $tools | Should -BeNullOrEmpty
        (Get-ModuleVar 'ToolIssues') -join ' ' | Should -Match 'passt nicht zum Manifest'
    }
    It 'meldet eine fehlende Datei' {
        [void](MinibenchTest\Register-Tool -Name 'smartctl' -Path $exe -ToolsDir $tools)
        Remove-Item $exe
        MinibenchTest\Get-VerifiedTool 'smartctl' $tools | Should -BeNullOrEmpty
        (Get-ModuleVar 'ToolIssues') -join ' ' | Should -Match 'fehlt'
    }
    It 'gibt ohne Manifesteintrag nichts frei' {
        MinibenchTest\Get-VerifiedTool 'smartctl' $tools | Should -BeNullOrEmpty
    }
    It 'gibt ohne Tools-Ordner nichts frei und wirft keinen Fehler' {
        $fehlt = Join-Path $TestDrive ('gibtsnicht_' + [guid]::NewGuid().ToString('N'))
        { MinibenchTest\Get-VerifiedTool 'NichtVorhandenesTool' -ToolsDir $fehlt } | Should -Not -Throw
        MinibenchTest\Get-VerifiedTool 'NichtVorhandenesTool' -ToolsDir $fehlt | Should -BeNullOrEmpty
        $fehlt | Should -Not -Exist
    }
    It 'gibt bei beschädigtem Manifest nichts frei' {
        [void](MinibenchTest\Register-Tool -Name 'smartctl' -Path $exe -ToolsDir $tools)
        Set-Content (Join-Path $tools 'Tools.json') '{ kaputt'
        MinibenchTest\Get-VerifiedTool 'smartctl' $tools | Should -BeNullOrEmpty
        (Get-ModuleVar 'ToolIssues') -join ' ' | Should -Match 'nicht lesbar'
    }
    It 'nimmt nur Dateien aus dem Tools-Ordner auf' {
        $fremd = Join-Path $TestDrive 'fremd.exe'; Set-Content $fremd 'x'
        { MinibenchTest\Register-Tool -Name 'fremd' -Path $fremd -ToolsDir $tools } | Should -Throw '*nicht im Tools-Ordner*'
    }
    It 'ersetzt beim erneuten Aufnehmen den alten Eintrag' {
        [void](MinibenchTest\Register-Tool -Name 'smartctl' -Path $exe -ToolsDir $tools)
        Set-Content -LiteralPath $exe -Value 'neue Version' -NoNewline
        [void](MinibenchTest\Register-Tool -Name 'smartctl' -Path $exe -ToolsDir $tools)
        @((Get-Content (Join-Path $tools 'Tools.json') -Raw -Encoding UTF8 | ConvertFrom-Json).Werkzeuge).Count | Should -Be 1
        MinibenchTest\Get-VerifiedTool 'smartctl' $tools | Should -Not -BeNullOrEmpty
    }
}

Describe 'Übergang von 2.1' {
    It 'übernimmt ein vorhandenes smartctl.exe einmalig und vermerkt die Herkunft' {
        $tools = New-ToolsDir
        $e = MinibenchTest\Register-LegacyTool 'smartctl' @('smartmontools/bin/smartctl.exe', 'smartctl.exe') 'GPL-2.0-or-later' 'winget' $tools
        $e.Herkunft | Should -Match '2\.1'
        MinibenchTest\Register-LegacyTool 'smartctl' @('smartmontools/bin/smartctl.exe') 'GPL' 'winget' $tools | Should -BeNullOrEmpty
    }
    It 'tut nichts, wenn kein Werkzeug da ist' {
        $tools = Join-Path $TestDrive 'leer'; New-Item -ItemType Directory $tools -Force | Out-Null
        MinibenchTest\Register-LegacyTool 'smartctl' @('smartctl.exe') 'GPL' 'winget' $tools | Should -BeNullOrEmpty
        Join-Path $tools 'Tools.json' | Should -Not -Exist
    }
}

# ab v4.11: Bei genau einem gefundenen Deinstaller war $candidates ein Text und $candidates[0] nur "C" (Befund A5).
# Programme-Ordner zeigen auf den Testordner, der Deinstaller ist eine Attrappe (Invoke-External).
Describe 'smartmontools entfernen' {
    BeforeAll {
        Import-MinibenchTestModule -Parts 'Kern\Werkzeuge.ps1', 'Kern\Smartmontools.ps1' -Setup @'
function Invoke-External { param([string]$File, [string]$Arguments = '', [int]$TimeoutSec = 600, $Encoding = $null, [string]$Progress = '', [int]$ExpectedSec = 0, [switch]$OhneUeberspringen) [pscustomobject]@{ ExitCode = 0; Output = ''; Error = ''; TimedOut = $false } }
'@
    }
    BeforeEach {
        $script:altPf = $env:ProgramFiles
        $script:altPf86 = [Environment]::GetEnvironmentVariable('ProgramFiles(x86)')
        $basis = Join-Path $TestDrive ([guid]::NewGuid().ToString('N'))
        $script:pf = Join-Path $basis 'Programme'
        $script:pf86 = Join-Path $basis 'Programme86'
        New-Item -ItemType Directory -Path (Join-Path $script:pf 'smartmontools\bin'), $script:pf86 -Force | Out-Null
        $script:uninst = Join-Path $script:pf 'smartmontools\uninstall.exe'
        $script:ctl = Join-Path $script:pf 'smartmontools\bin\smartctl.exe'
        Set-Content -LiteralPath $script:uninst -Value 'x'; Set-Content -LiteralPath $script:ctl -Value 'x'
        [Environment]::SetEnvironmentVariable('ProgramFiles', $script:pf)
        [Environment]::SetEnvironmentVariable('ProgramFiles(x86)', $script:pf86)
        $script:Aufrufe = @()
        Mock -ModuleName MinibenchTest Invoke-External {
            $script:Aufrufe += ('{0} {1}' -f $File, $Arguments)
            # der echte NSIS-Deinstaller entfernt den ganzen Ordner
            if ($File -like '*uninstall.exe') { Remove-Item -LiteralPath (Split-Path $File -Parent) -Recurse -Force }
            [pscustomobject]@{ ExitCode = 0; Output = ''; Error = ''; TimedOut = $false }
        }
    }
    AfterEach {
        [Environment]::SetEnvironmentVariable('ProgramFiles', $script:altPf)
        [Environment]::SetEnvironmentVariable('ProgramFiles(x86)', $script:altPf86)
    }
    It 'ruft bei genau einem Treffer den Deinstaller mit vollem Pfad und /S auf und meldet Erfolg' {
        MinibenchTest\Uninstall-Smartmontools | Should -BeTrue
        @($script:Aufrufe).Count | Should -Be 1
        $script:Aufrufe[0] | Should -Be ('{0} /S' -f $script:uninst)
        Test-Path -LiteralPath $script:ctl | Should -BeFalse
    }
    It 'meldet einen Rest, wenn smartctl.exe danach noch da ist' {
        Mock -ModuleName MinibenchTest Invoke-External { $script:Aufrufe += ('{0} {1}' -f $File, $Arguments); [pscustomobject]@{ ExitCode = 1; Output = ''; Error = ''; TimedOut = $false } }
        Mock -ModuleName MinibenchTest Get-Command { $null }
        Mock -ModuleName MinibenchTest Get-ChildItem { $null }
        MinibenchTest\Uninstall-Smartmontools | Should -BeFalse
        $script:Aufrufe[0] | Should -Be ('{0} /S' -f $script:uninst)
    }
}
