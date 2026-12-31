# Fachgebiet Diagnose: Startzeit-Analyse, schnell behebbare Konfigurationsfehler (v3.7)
        if (-not (Get-Command Get-PnpDisplayResources -ErrorAction SilentlyContinue)) {
            function global:Get-PnpDisplayResources { @() }
        }
        Mock Get-PnpDisplayResources { @() }

BeforeAll {
    . (Join-Path $PSScriptRoot 'Hilfen.ps1')
}

Describe 'Startzeit-Analyse (Get-SystemBootPerformance)' {
    BeforeAll {
        Import-MinibenchTestModule -Functions 'Get-SystemBootPerformance'
    }

    It 'liest Event 100 und BIOS-POST-Zeit korrekt aus' {
        $xmlData = '<Event xmlns="http://schemas.microsoft.com/win/2004/08/events/event"><EventData><Data Name="BootDuration">18500</Data><Data Name="MainPathBootTime">11200</Data><Data Name="BootPostBootTime">7300</Data></EventData></Event>'
        $mockEvent = [pscustomobject]@{
            Id = 100
            TimeCreated = (Get-Date)
        }
        Add-Member -InputObject $mockEvent -MemberType ScriptMethod -Name ToXml -Value ([scriptblock]::Create("return '$xmlData'")) -Force

        Mock -ModuleName MinibenchTest Get-WinEvent { @($mockEvent) }
        Mock -ModuleName MinibenchTest Get-ItemProperty { [pscustomobject]@{ FwPOSTTime = 4500 } }

        $bp = MinibenchTest\Get-SystemBootPerformance
        $bp.Verfuegbar | Should -BeTrue
        $bp.KernelSekunden | Should -Be 11.2
        $bp.DesktopSekunden | Should -Be 7.3
        $bp.OsBootSekunden | Should -Be 18.5
        $bp.BiosSekunden | Should -Be 4.5
        $bp.SystemGesamtSekunden | Should -Be 23.0
    }

    It 'erkennt Autostart-Verzögerer ab 1,0 Sekunde' {
        $xml100 = '<Event xmlns="http://schemas.microsoft.com/win/2004/08/events/event"><EventData><Data Name="BootDuration">20000</Data><Data Name="MainPathBootTime">10000</Data><Data Name="BootPostBootTime">10000</Data></EventData></Event>'
        $ev100 = [pscustomobject]@{ Id = 100; TimeCreated = (Get-Date) }
        Add-Member -InputObject $ev100 -MemberType ScriptMethod -Name ToXml -Value ([scriptblock]::Create("return '$xml100'")) -Force

        $xml101 = '<Event xmlns="http://schemas.microsoft.com/win/2004/08/events/event"><EventData><Data Name="ImageName">C:\Tools\SlowApp.exe</Data><Data Name="TotalTime">2400</Data></EventData></Event>'
        $ev101 = [pscustomobject]@{ Id = 101; TimeCreated = (Get-Date) }
        Add-Member -InputObject $ev101 -MemberType ScriptMethod -Name ToXml -Value ([scriptblock]::Create("return '$xml101'")) -Force

        Mock -ModuleName MinibenchTest Get-WinEvent {
            if ($FilterHashtable.Id -eq 100) { return @($ev100) }
            return @($ev101)
        }
        Mock -ModuleName MinibenchTest Get-ItemProperty { $null }

        $bp = MinibenchTest\Get-SystemBootPerformance
        $bp.Verfuegbar | Should -BeTrue
        @($bp.Verzoegerer).Count | Should -Be 1
        $bp.Verzoegerer[0].Name | Should -Be 'SlowApp.exe'
        $bp.Verzoegerer[0].DauerSekunden | Should -Be 2.4
    }

    It 'fasst wiederholte Verzögerer desselben Programms zusammen' {
        $xml100 = '<Event xmlns="http://schemas.microsoft.com/win/2004/08/events/event"><EventData><Data Name="BootDuration">20000</Data><Data Name="MainPathBootTime">10000</Data><Data Name="BootPostBootTime">10000</Data></EventData></Event>'
        $ev100 = [pscustomobject]@{ Id = 100; TimeCreated = (Get-Date) }
        Add-Member -InputObject $ev100 -MemberType ScriptMethod -Name ToXml -Value ([scriptblock]::Create("return '$xml100'")) -Force
        $evs = foreach ($ms in 33300, 27200, 26300) {
            $x = '<Event xmlns="http://schemas.microsoft.com/win/2004/08/events/event"><EventData><Data Name="ImageName">C:\ProgramData\Microsoft\Windows Defender\MsMpEng.exe</Data><Data Name="TotalTime">' + $ms + '</Data></EventData></Event>'
            $e = [pscustomobject]@{ Id = 101; TimeCreated = (Get-Date) }
            Add-Member -InputObject $e -MemberType ScriptMethod -Name ToXml -Value ([scriptblock]::Create("return '$x'")) -Force
            $e
        }
        Mock -ModuleName MinibenchTest Get-WinEvent {
            if ($FilterHashtable.Id -eq 100) { return @($ev100) }
            return @($evs)
        }
        Mock -ModuleName MinibenchTest Get-ItemProperty { $null }

        $bp = MinibenchTest\Get-SystemBootPerformance
        @($bp.Verzoegerer).Count | Should -Be 1
        $bp.Verzoegerer[0].Name | Should -Be 'MsMpEng.exe'
        $bp.Verzoegerer[0].DauerSekunden | Should -Be 33.3
        $bp.Verzoegerer[0].Anzahl | Should -Be 3
    }

    It 'gibt sauberen Fallback aus, wenn Protokoll fehlt oder leer ist' {
        Mock -ModuleName MinibenchTest Get-WinEvent { throw 'No events found' }
        Mock -ModuleName MinibenchTest Get-ItemProperty { $null }

        $bp = MinibenchTest\Get-SystemBootPerformance
        $bp.Verfuegbar | Should -BeFalse
        $bp.StatusText | Should -Be 'Nicht verfügbar (Diagnostics-Performance-Protokoll deaktiviert)'
    }
}

Describe 'Hersteller-Links für BIOS-Updates (Get-BiosVendorSupportUrl)' {
    BeforeAll {
        Import-MinibenchTestModule -Functions 'Get-BiosVendorSupportUrl'
    }

    It 'löst bekannte Hersteller auf direkte Supportseiten auf' {
        MinibenchTest\Get-BiosVendorSupportUrl 'ASUSTeK COMPUTER INC.' | Should -Be 'https://www.asus.com/support/'
        MinibenchTest\Get-BiosVendorSupportUrl 'Gigabyte Technology Co., Ltd.' | Should -Be 'https://www.gigabyte.com/Support'
        MinibenchTest\Get-BiosVendorSupportUrl 'Micro-Star International Co., Ltd.' | Should -Be 'https://de.msi.com/support'
        MinibenchTest\Get-BiosVendorSupportUrl 'ASRock' | Should -Be 'https://www.asrock.com/support/'
        MinibenchTest\Get-BiosVendorSupportUrl 'Dell Inc.' | Should -Be 'https://www.dell.com/support/home/'
        MinibenchTest\Get-BiosVendorSupportUrl 'HP' | Should -Be 'https://support.hp.com/'
        MinibenchTest\Get-BiosVendorSupportUrl 'Lenovo' | Should -Be 'https://pcsupport.lenovo.com/'
    }

    It 'erzeugt Suchlink für unbekannte Hersteller' {
        $url = MinibenchTest\Get-BiosVendorSupportUrl 'Supermicro'
        $url | Should -Match '^https://www\.google\.com/search\?q=Supermicro'
    }
}

Describe 'XMP/EXPO-Erkennung (Test-RamProfile)' {
    BeforeAll {
        Import-MinibenchTestModule -Functions 'Test-RamProfile', 'Get-RamRatedSpeed', 'Add-Finding', 'Send-GuiEvent', 'Add-Line' `
            -Setup '$script:Findings = New-Object System.Collections.Generic.List[object]; $script:FindKeys = $null; $script:RamProfileActive = $false; $script:Report = New-Object System.Text.StringBuilder'
    }

    It 'warnt bei inaktivem Profil anhand von Teilenummer' {
        Set-ModuleVar 'Findings' (New-Object System.Collections.Generic.List[object])
        $mods = @(
            [pscustomobject]@{ PartNumber = 'F4-3200C16-8GVKB'; ConfiguredClockSpeed = 2133; Speed = 2133 },
            [pscustomobject]@{ PartNumber = 'F4-3200C16-8GVKB'; ConfiguredClockSpeed = 2133; Speed = 2133 }
        )
        MinibenchTest\Test-RamProfile $mods 'DDR4'
        $f = @(Get-ModuleVar 'Findings' | Where-Object { $_.Bereich -eq 'RAM' })
        $f.Count | Should -Be 1
        $f[0].Stufe | Should -Be 'WARNUNG'
        $f[0].Befund | Should -Match 'XMP/EXPO/DOCP inaktiv'
    }

    It 'verlöteter LPDDR-Speicher bekommt keinen Rat zum XMP-Profil (ab v4.24)' {
        Set-ModuleVar 'Findings' (New-Object System.Collections.Generic.List[object])
        MinibenchTest\Test-RamProfile @([pscustomobject]@{ PartNumber = 'K3KL8L80CM-MGCT'; ConfiguredClockSpeed = 6000; Speed = 6400 }) 'LPDDR5'
        @(Get-ModuleVar 'Findings').Count | Should -Be 0
        (Get-ModuleVar 'Report').ToString() | Should -Match 'Verlöteter Speicher'
    }

    It 'erkennt aktives Profil, wenn Takt dem Nenntakt entspricht' {
        Set-ModuleVar 'Findings' (New-Object System.Collections.Generic.List[object])
        $mods = @(
            [pscustomobject]@{ PartNumber = 'F4-3200C16-8GVKB'; ConfiguredClockSpeed = 3200; Speed = 3200 }
        )
        MinibenchTest\Test-RamProfile $mods 'DDR4'
        $f = @(Get-ModuleVar 'Findings' | Where-Object { $_.Bereich -eq 'RAM' })
        $f.Count | Should -Be 0
        (Get-ModuleVar 'RamProfileActive') | Should -BeTrue
    }

    It 'warnt auch bei inaktivem Profil über Speed-Eigenschaft ohne Teilenummer' {
        Set-ModuleVar 'Findings' (New-Object System.Collections.Generic.List[object])
        $mods = @(
            [pscustomobject]@{ PartNumber = 'OEM-GENERIC'; ConfiguredClockSpeed = 2400; Speed = 3200 }
        )
        MinibenchTest\Test-RamProfile $mods 'DDR4'
        $f = @(Get-ModuleVar 'Findings' | Where-Object { $_.Bereich -eq 'RAM' })
        $f.Count | Should -Be 1
        $f[0].Stufe | Should -Be 'WARNUNG'
        $f[0].Befund | Should -Match 'XMP/EXPO/DOCP inaktiv'
    }
}

Describe 'Angaben zu RAM-Modulen (ab v4.20)' {
    BeforeAll { Import-MinibenchTestModule -Functions 'Get-RamHersteller', 'Get-RamLatenzLautTeil', 'Get-RamModulText', 'ConvertTo-RamTimings' }

    It 'nennt den Hersteller statt der Kennung: <Name> / <Teil>' -ForEach @(
        @{ Name = 'CORSAIR'; Teil = 'CMH32GX5M2D6000C36'; Soll = 'Corsair' }
        @{ Name = 'Unknown'; Teil = 'F4-3200C16-8GIS'; Soll = 'G.Skill' }
        @{ Name = '0420'; Teil = 'F4-3200C14-8GVR'; Soll = 'G.Skill' }
        @{ Name = '80CE000080CE'; Teil = 'M471A1K43CB1-CTD'; Soll = 'Samsung' }
        @{ Name = 'Micron Technology'; Teil = 'MTC8C1084S1SC56BD1'; Soll = 'Micron' }
        @{ Name = '008000000080'; Teil = ''; Soll = 'unbekannt (Kennung 008000000080)' }
        @{ Name = 'Unknown'; Teil = ''; Soll = 'unbekannt' }
        @{ Name = 'Team Group Inc'; Teil = 'XYZ'; Soll = 'Team Group Inc' }
    ) { MinibenchTest\Get-RamHersteller $Name $Teil | Should -Be $Soll }

    It 'liest die Latenz aus der Teilenummer: <Teil>' -ForEach @(
        @{ Teil = 'F4-3200C16-8GVKB'; Soll = 'CL16' }, @{ Teil = 'F5-6000J3038F16G'; Soll = 'CL30-38' }, @{ Teil = 'CMH32GX5M2D6000C36'; Soll = 'CL36' }
        @{ Teil = 'KF432C16BB/16'; Soll = 'CL16' }, @{ Teil = 'KF560S40IB-16'; Soll = 'CL40' }, @{ Teil = 'CT16G56C46S5'; Soll = 'CL46' }, @{ Teil = 'TF3D416G3200HC16F'; Soll = 'CL16' }
        @{ Teil = 'AX4U320016G16A'; Soll = 'CL16' }, @{ Teil = 'M471A1K43CB1-CTD'; Soll = '' }, @{ Teil = ''; Soll = '' }
    ) { MinibenchTest\Get-RamLatenzLautTeil $Teil | Should -Be $Soll }

    It 'fasst gleiche Module zusammen' {
        $m = [pscustomobject]@{ PartNumber = 'CMH32GX5M2D6000C36 '; Manufacturer = 'CORSAIR'; Capacity = 16GB }
        MinibenchTest\Get-RamModulText @($m, $m) | Should -Be '2x 16 GB Corsair CMH32GX5M2D6000C36 (CL36)'
        MinibenchTest\Get-RamModulText @($m, [pscustomobject]@{ PartNumber = ''; Manufacturer = ''; Capacity = 8GB }) | Should -Be '1x 16 GB Corsair CMH32GX5M2D6000C36 (CL36); 1x 8 GB unbekannt ohne Teilenummer'
    }

    It 'rechnet Zeiten aus dem SPD-Chip in Takte um: <Fall>' -ForEach @(
        @{ Fall = 'DDR4-3200 in ns'; Z = 0.625, 13.75, 13.75, 13.75, 32; MTs = 3200; Text = '22-22-22-52' }
        @{ Fall = 'DDR4-2666 in ns'; Z = 0.75, 13.75, 13.75, 13.75, 32; MTs = 2666; Text = '19-19-19-43' }
        @{ Fall = 'DDR5-4800 in ps'; Z = 416, 16640, 16640, 16640, 32000; MTs = 4800; Text = '40-40-40-77' }
        @{ Fall = 'DDR5-5600 in ns'; Z = 0.357, 16.428, 16.428, 16.428, 32; MTs = 5600; Text = '46-46-46-90' }
    ) {
        $i = 0; $zeilen = @(foreach ($n in 'tCKAVGmin (Minimum Cycle Time)', 'tAA (CAS Latency Time)', 'tRCD (RAS to CAS Delay Time)', 'tRP (Row Precharge Delay Time)', 'tRAS (Active to Precharge Delay Time)') { [pscustomobject]@{ Geraet = 'DIMM #0'; Name = $n; Wert = $Z[$i] }; $i++ })
        $r = @(MinibenchTest\ConvertTo-RamTimings $zeilen)
        $r.Count | Should -Be 1
        $r[0].MTs | Should -Be $MTs
        $r[0].Text | Should -Be $Text
    }

    It 'verwirft fehlende und unplausible Werte' {
        @(MinibenchTest\ConvertTo-RamTimings @()).Count | Should -Be 0
        @(MinibenchTest\ConvertTo-RamTimings @([pscustomobject]@{ Geraet = 'A'; Name = 'tAA (CAS Latency Time)'; Wert = 13.75 })).Count | Should -Be 0
        @(MinibenchTest\ConvertTo-RamTimings @([pscustomobject]@{ Geraet = 'A'; Name = 'tAA (CAS)'; Wert = 13.75 }, [pscustomobject]@{ Geraet = 'A'; Name = 'tCKAVGmin (x)'; Wert = 9 })).Count | Should -Be 0
    }
}

Describe 'Bildschirm- und Grafikanschluss-Diagnose (Get-DisplayDiagnostics)' {
    BeforeAll {
        Import-MinibenchTestModule -Functions 'Get-DisplayDiagnostics' `
            -Setup '$script:IsLaptop = $false'
    }

    It 'liefert strukturierte Diagnoseergebnisse' {
        $res = MinibenchTest\Get-DisplayDiagnostics
        $res.PSObject.Properties['WrongPortDetected'] | Should -Not -BeNullOrEmpty
        $res.PSObject.Properties['HzBremseDetected'] | Should -Not -BeNullOrEmpty
    }
}

Describe 'LAN-Verhandlungsrate' {
    It 'warnt bei Gigabit-Adapter, der auf 100 Mbit/s synchronisiert' {
        $netAdapters = @(
            [pscustomobject]@{
                Name                 = 'Ethernet'
                InterfaceDescription = 'Intel(R) Ethernet Connection I219-V'
                Status               = 'Up'
                LinkSpeed            = '100 Mbps'
                DuplexMode           = 'Full'
                FullDuplex           = $true
            }
        )
        $findings = New-Object System.Collections.Generic.List[object]
        foreach ($na in $netAdapters) {
            if ($na.Status -ne 'Up') { continue }
            $desc = [string]$na.InterfaceDescription
            if ($desc -match 'Wireless|Wi-Fi|Bluetooth|Virtual|TAP|Hyper-V|VPN|Loopback|Tailscale|ZeroTier') { continue }
            $isGbeCapable = ($desc -match 'Gigabit|GbE|2\.5G|2500|5G|10G|I211|I219|I225|I226|RTL8111|RTL8125|Killer E')
            $is100M = ($na.LinkSpeed -match '100 M(bps|bit/s)?$')
            $isHalf = ($na.DuplexMode -eq 'Half' -or ($null -ne $na.FullDuplex -and -not $na.FullDuplex))
            if ($isGbeCapable -and ($is100M -or $isHalf)) {
                $findings.Add([pscustomobject]@{ Stufe = 'WARNUNG'; Bereich = 'Netzwerk'; Befund = 'LAN-Verhandlungsrate gebremst' })
            }
        }
        $findings.Count | Should -Be 1
        $findings[0].Stufe | Should -Be 'WARNUNG'
    }
}

Describe 'Grafiktreiber-Herstellerlinks (Get-GpuVendorLink)' {
    BeforeAll {
        . (Join-Path $PSScriptRoot '..\src\Diagnose\Hilfsfunktionen.ps1')
    }

    It 'liefert korrekten Herstellerlink fuer NVIDIA' {
        $link = Get-GpuVendorLink 'NVIDIA GeForce RTX 4070' $false
        $link.Hersteller | Should -Be 'NVIDIA'
        $link.Link | Should -Be 'https://www.nvidia.de/Download/index.aspx'
        $link.LaptopHinweis | Should -BeNullOrEmpty
    }

    It 'liefert korrekten Herstellerlink fuer AMD mit Laptop-Hinweis' {
        $link = Get-GpuVendorLink 'AMD Radeon RX 7800 XT' $true
        $link.Hersteller | Should -Be 'AMD'
        $link.Link | Should -Be 'https://www.amd.com/de/support'
        $link.LaptopHinweis | Should -Not -BeNullOrEmpty
    }

    It 'liefert korrekten Herstellerlink fuer Intel' {
        $link = Get-GpuVendorLink 'Intel(R) Arc(TM) A770 Graphics' $false
        $link.Hersteller | Should -Be 'Intel'
        $link.Link | Should -Be 'https://www.intel.de/content/www/de/de/download-center/home.html'
    }
}

Describe 'Resizable BAR / SAM Erkennung (Test-RebarStatus)' {
    BeforeAll {
        . (Join-Path $PSScriptRoot '..\src\Diagnose\Hilfsfunktionen.ps1')
        if (-not (Get-Command Find-NvidiaSmi -ErrorAction SilentlyContinue)) {
            function global:Find-NvidiaSmi { '' }
        }
        if (-not (Get-Command Invoke-External -ErrorAction SilentlyContinue)) {
            function global:Invoke-External { $null }
        }
    }

    It 'erkennt inaktives ReBAR trotz Hardware-Unterstuetzung (NVIDIA BAR1 <= 512 MiB)' {
        $gpu = [pscustomobject]@{ Name = 'NVIDIA GeForce RTX 3080'; DriverVersion = '31.0.15.4601' }
        $cpu = [pscustomobject]@{ Name = 'AMD Ryzen 7 5800X 8-Core Processor' }
        $bb  = [pscustomobject]@{ Product = 'B550 TOMAHAWK' }

        Mock Find-NvidiaSmi { 'C:\mock\nvidia-smi.exe' }
        Mock Invoke-External {
            [pscustomobject]@{ Output = "BAR1 Memory Usage`n    Total : 256 MiB`n    Used : 5 MiB"; ExitCode = 0 }
        }

        $res = Test-RebarStatus -GpuAdapter $gpu -CpuObj $cpu -BaseBoard $bb
        $res.Supported | Should -BeTrue
        $res.GpuSupported | Should -BeTrue
        $res.CpuSupported | Should -BeTrue
        $res.Active | Should -BeFalse
    }

    It 'erkennt aktives ReBAR bei Hardware-Unterstuetzung (NVIDIA BAR1 > 512 MiB)' {
        $gpu = [pscustomobject]@{ Name = 'NVIDIA GeForce RTX 4080'; DriverVersion = '31.0.15.5123' }
        $cpu = [pscustomobject]@{ Name = 'AMD Ryzen 9 7900X 12-Core Processor' }
        $bb  = [pscustomobject]@{ Product = 'X670E HERO' }

        Mock Find-NvidiaSmi { 'C:\mock\nvidia-smi.exe' }
        Mock Invoke-External {
            [pscustomobject]@{ Output = "BAR1 Memory Usage`n    Total : 16384 MiB`n    Used : 120 MiB"; ExitCode = 0 }
        }

        $res = Test-RebarStatus -GpuAdapter $gpu -CpuObj $cpu -BaseBoard $bb
        $res.Supported | Should -BeTrue
        $res.Active | Should -BeTrue
    }

    It 'erkennt aktives ReBAR / SAM auf AMD Radeon RX 6800 mit pnputil (TORRENT)' {
        $gpu = [pscustomobject]@{ Name = 'AMD Radeon RX 6800'; DriverVersion = '31.0.21029.1006' }
        $cpu = [pscustomobject]@{ Name = 'AMD Ryzen 5 7600X 6-Core Processor' }
        $bb  = [pscustomobject]@{ Product = 'B650 GAMING X AX' }

        Mock Get-PnpDisplayResources {
            @(
                'Instance ID:                PCI\VEN_1002&DEV_73BF&SUBSYS_058B1002&REV_C1\6&3b610c5&0&00000019'
                'Device Description:         AMD Radeon RX 6800'
                'Class Name:                 Display'
                'Memory Resources:           0x0000000800000000 - 0x0000000BFFFFFFFF'
            )
        }

        $res = Test-RebarStatus -GpuAdapter $gpu -CpuObj $cpu -BaseBoard $bb
        $res.Supported | Should -BeTrue
        $res.GpuSupported | Should -BeTrue
        $res.CpuSupported | Should -BeTrue
        $res.Active | Should -BeTrue
        $res.Details | Should -Match '16'
    }

    It 'meldet Nicht unterstuetzt bei aelterer Hardware (z.B. GTX 1080 + Core i7 7th Gen)' {
        $gpu = [pscustomobject]@{ Name = 'NVIDIA GeForce GTX 1080'; DriverVersion = '30.0.14.7111' }
        $cpu = [pscustomobject]@{ Name = 'Intel(R) Core(TM) i7-7700K CPU @ 4.20GHz' }
        $bb  = [pscustomobject]@{ Product = 'Z270 GAMING PRO' }

        $res = Test-RebarStatus -GpuAdapter $gpu -CpuObj $cpu -BaseBoard $bb
        $res.Supported | Should -BeFalse
        $res.GpuSupported | Should -BeFalse
        $res.CpuSupported | Should -BeFalse
        $res.Active | Should -BeFalse
    }
}

# ab v4.11 (Befund F2): RAM-Tests von Diagnose und Lasttest nehmen den freien Arbeitsspeicher frisch, nicht aus dem
# Cache vom Laufbeginn
Describe 'Freier Arbeitsspeicher für RAM-Tests (ab v4.11)' {
    BeforeAll {
        Import-MinibenchTestModule -Functions 'Get-FreeRamBytesNative', 'Get-FreeRamBytes', 'Get-CimCached' -Setup '$script:CimCache = @{}'
    }
    It 'nimmt zuerst den Wert ohne WMI (ab v4.16)' {
        Mock -ModuleName MinibenchTest Get-FreeRamBytesNative { [long]3GB }
        Mock -ModuleName MinibenchTest Get-CimInstance { [pscustomobject]@{ FreePhysicalMemory = 4194304 } }
        MinibenchTest\Get-FreeRamBytes | Should -Be 3GB
        Should -Invoke -ModuleName MinibenchTest Get-CimInstance -Times 0 -Exactly
    }
    It 'liest ohne WMI einen Wert über 0' {
        if (-not (Test-IstWindows)) { Set-ItResult -Skipped -Because 'Microsoft.VisualBasic.Devices.ComputerInfo nur unter Windows'; return }
        MinibenchTest\Get-FreeRamBytesNative | Should -BeGreaterThan 0
    }
    It 'fragt FreePhysicalMemory frisch ab' {
        Mock -ModuleName MinibenchTest Get-FreeRamBytesNative { [long]0 }
        Mock -ModuleName MinibenchTest Get-CimInstance { [pscustomobject]@{ FreePhysicalMemory = 4194304 } }
        Mock -ModuleName MinibenchTest Get-CimCached { @([pscustomobject]@{ FreePhysicalMemory = 16777216 }) }
        MinibenchTest\Get-FreeRamBytes | Should -Be 4GB
        Should -Invoke -ModuleName MinibenchTest Get-CimCached -Times 0 -Exactly
    }
    It 'nimmt bei Fehler den Wert aus dem Cache' {
        Mock -ModuleName MinibenchTest Get-FreeRamBytesNative { [long]0 }
        Mock -ModuleName MinibenchTest Get-CimInstance { throw 'WMI nicht erreichbar' }
        Mock -ModuleName MinibenchTest Get-CimCached { @([pscustomobject]@{ FreePhysicalMemory = 2097152 }) }
        MinibenchTest\Get-FreeRamBytes | Should -Be 2GB
        Mock -ModuleName MinibenchTest Get-CimCached { @() }
        MinibenchTest\Get-FreeRamBytes | Should -Be 0
    }
    It 'Diagnose und Lasttest nutzen Get-FreeRamBytes' {
        foreach ($p in 'Module/Diagnose/Ablauf.ps1', 'Module/Lasttest/Ablauf.ps1') {
            $t = Get-SrcText $p
            $t | Should -Match 'Get-FreeRamBytes' -Because $p
            $t | Should -Not -Match 'Get-CimCached Win32_OperatingSystem \| Select-Object -First 1\s*\r?\n\s*\$(free|ramTarget) = ' -Because $p
        }
    }
}

# ab v4.18 (Befund 23, DESKTOP-5F7D9V7 mit ADATA SP920SS): Windows meldete "Verschleiß 100 %" als kritisch, smartctl
# dagegen 99 % Restlebensdauer; Attribut 241 ergab "5 GB" bei 3.600 Betriebsstunden.
Describe 'Verschleiß der Datenträger: SMART vor den Windows-Zählern (ab v4.18)' {
    BeforeAll {
        Import-MinibenchTestModule -Functions 'Test-SmartJson', 'Test-SmartGeschriebenPlausibel', 'Resolve-DatentraegerVerschleiss', 'Find-SmartLaufwerk', 'Add-Finding', 'Format-Size', 'Format-SizeDec' `
            -Setup '$script:Findings = New-Object System.Collections.Generic.List[object]; $script:FindKeys = $null'
        function New-AdataJson([double]$Raw241) {
            return [pscustomobject]@{
                device = [pscustomobject]@{ protocol = 'ATA' }; serial_number = '2G1520031234'; firmware_version = 'MU01'
                user_capacity = [pscustomobject]@{ bytes = 256060514304 }; smart_status = [pscustomobject]@{ passed = $true }
                temperature = [pscustomobject]@{ current = 30 }; power_on_time = [pscustomobject]@{ hours = 3600 }; power_cycle_count = 900
                ata_smart_attributes = [pscustomobject]@{ table = @(
                        [pscustomobject]@{ id = 5; name = 'Reallocated_Sector_Ct'; value = 100; raw = [pscustomobject]@{ value = 0 } }
                        [pscustomobject]@{ id = 177; name = 'Wear_Leveling_Count'; value = 99; raw = [pscustomobject]@{ value = 12 } }
                        [pscustomobject]@{ id = 241; name = 'Total_LBAs_Written'; value = 100; raw = [pscustomobject]@{ value = $Raw241 } }) }
                ata_smart_error_log = [pscustomobject]@{ summary = [pscustomobject]@{ count = 0 } }
            }
        }
    }
    BeforeEach { Set-ModuleVar 'Findings' (New-Object System.Collections.Generic.List[object]); Set-ModuleVar 'FindKeys' $null }

    It 'Widerspruch zu SMART wird ein Hinweis statt eines kritischen Befunds' {
        $smart = @([pscustomobject]@{ Modell = 'ADATA SP920SS'; Seriennummer = '2G1520031234'; Leben = 99 })
        MinibenchTest\Resolve-DatentraegerVerschleiss @([pscustomobject]@{ Name = 'ADATA SP920SS'; Seriennummer = '2G1520031234'; Wear = 100 }) $smart
        $f = @(Get-ModuleVar 'Findings')
        $f.Count | Should -Be 1
        $f[0].Stufe | Should -Be 'INFO'
        $f[0].Befund | Should -Match 'Windows meldet Verschleiß 100 %, SMART Restlebensdauer 99 %'
    }
    It 'stimmen Windows und SMART überein, meldet nur die SMART-Auswertung' {
        MinibenchTest\Resolve-DatentraegerVerschleiss @([pscustomobject]@{ Name = 'Samsung SSD 850'; Seriennummer = 'S2R5NX0H123456'; Wear = 92 }) @([pscustomobject]@{ Modell = 'Samsung SSD 850 EVO 250GB'; Seriennummer = 'S2R5NX0H123456'; Leben = 9 })
        @(Get-ModuleVar 'Findings').Count | Should -Be 0
    }
    It 'ohne SMART-Daten gelten die Windows-Werte wie bisher' {
        MinibenchTest\Resolve-DatentraegerVerschleiss @([pscustomobject]@{ Name = 'Disk A'; Seriennummer = 'AAAA1111'; Wear = 95 }, [pscustomobject]@{ Name = 'Disk B'; Seriennummer = 'BBBB2222'; Wear = 75 }) @()
        $f = @(Get-ModuleVar 'Findings')
        @($f | ForEach-Object { $_.Stufe }) | Should -Be @('KRITISCH', 'WARNUNG')
        $f[0].Befund | Should -Be 'Disk A: Verschleiß 95 %.'
    }
    It 'findet das Laufwerk über die Seriennummer, sonst nur über einen eindeutigen Modellnamen' {
        $smart = @([pscustomobject]@{ Modell = 'ADATA SP920SS'; Seriennummer = '2G15 2003 1234'; Leben = 99 }, [pscustomobject]@{ Modell = 'WDC WD10EZEX-08WN4A0'; Seriennummer = 'WD-WCC6Y1234567'; Leben = $null })
        (MinibenchTest\Find-SmartLaufwerk ([pscustomobject]@{ Name = 'x'; Seriennummer = '2G1520031234' }) $smart).Leben | Should -Be 99
        (MinibenchTest\Find-SmartLaufwerk ([pscustomobject]@{ Name = 'WDC WD10EZEX-08WN4A0'; Seriennummer = '' }) $smart).Seriennummer | Should -Be 'WD-WCC6Y1234567'
        MinibenchTest\Find-SmartLaufwerk ([pscustomobject]@{ Name = 'Unbekannt'; Seriennummer = 'ZZZZ9999' }) $smart | Should -BeNullOrEmpty
        $zwei = @([pscustomobject]@{ Modell = 'Samsung SSD 870'; Seriennummer = ''; Leben = 98 }, [pscustomobject]@{ Modell = 'Samsung SSD 870'; Seriennummer = ''; Leben = 50 })
        MinibenchTest\Find-SmartLaufwerk ([pscustomobject]@{ Name = 'Samsung SSD 870'; Seriennummer = '' }) $zwei | Should -BeNullOrEmpty
    }
    It 'eine geschriebene Menge unter 50 MB je Betriebsstunde wird nicht angezeigt' {
        MinibenchTest\Test-SmartGeschriebenPlausibel (5GB) 3600 | Should -BeFalse
        MinibenchTest\Test-SmartGeschriebenPlausibel (12TB) 3600 | Should -BeTrue
        MinibenchTest\Test-SmartGeschriebenPlausibel (2GB) 40 | Should -BeTrue
        MinibenchTest\Test-SmartGeschriebenPlausibel $null 3600 | Should -BeTrue
        $o = MinibenchTest\Test-SmartJson -Json (New-AdataJson 5) -Label 'ADATA SP920SS [/dev/sda]'
        $o.Geschrieben | Should -Be 'Einheit unklar'
        $o.'Restleben %' | Should -Be 99
        @(Get-ModuleVar 'Findings').Count | Should -Be 0
        (MinibenchTest\Test-SmartJson -Json (New-AdataJson 23437500000) -Label 'ADATA SP920SS [/dev/sda]').Geschrieben | Should -Match '^12'
    }
    It 'der Abschnitt Datenträger meldet Verschleiß erst nach den SMART-Daten' {
        $t = Get-PartText 'Module\Diagnose\Ablauf.ps1'
        $t | Should -Not -Match 'Get-StorageReliabilityCounter'
        $t | Should -Match 'Get-StorageReliabilityData -TimeoutSec'
        $t.IndexOf('Resolve-DatentraegerVerschleiss') | Should -BeGreaterThan $t.IndexOf("Invoke-Section 'SMART-Daten")
    }
}
