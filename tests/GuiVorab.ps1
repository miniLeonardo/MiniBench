# Übersetzt die Oberfläche und führt ihren Selbsttest im Hintergrund aus, während die übrigen Testdateien laufen (ab v4.18).
# Testen.ps1 startet dieses Skript vor Invoke-Pester; Get-GuiUebersetzung und Get-GuiSelbsttest in Hilfen.ps1 holen das
# Ergebnis über die Umgebungsvariable MINIBENCH_GUI_VORAB ab, statt beides erst in Oberflaeche.Tests.ps1 zu tun (rund 20
# bis 40 s am Stück). Ablage im Ordner -Ordner: Uebersetzung.json (Ok, Meldung, Exe, Ordner, Compiler) und danach
# Selbsttest.txt (Ausgabe der exe); die Dateien entstehen erst vollständig unter .neu und werden dann umbenannt.
param([Parameter(Mandatory = $true)][string]$Ordner)
$env:MINIBENCH_GUI_VORAB = ''
. (Join-Path $PSScriptRoot 'Hilfen.ps1')
function Write-VorabDatei([string]$Name, [string]$Text) {
    $ziel = Join-Path $Ordner $Name
    [IO.File]::WriteAllText($ziel + '.neu', $Text, (New-Object Text.UTF8Encoding($true)))
    [IO.File]::Move($ziel + '.neu', $ziel)
}
$u = $null
try { $u = Get-GuiUebersetzung } catch { $u = [pscustomobject]@{ Ok = $false; Meldung = $_.Exception.Message; Exe = ''; Ordner = ''; Compiler = '' } }
Write-VorabDatei 'Uebersetzung.json' ($u | Select-Object Ok, Meldung, Exe, Ordner, Compiler | ConvertTo-Json)
$zeilen = @()
if ($u.Ok -and (Test-IstWindows)) {
    try { $zeilen = @(& $u.Exe $global:MinibenchRepoRoot 2>&1 | ForEach-Object { [string]$_ }) } catch { $zeilen = @('ABBRUCH|' + $_.Exception.Message) }
}
Write-VorabDatei 'Selbsttest.txt' ($zeilen -join "`r`n")
