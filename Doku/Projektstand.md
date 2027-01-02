# Leos Minibench: Projektstand

Gemeinsamer Stand für alle Agenten (Claude, Antigravity). Wird am Ende jeder Version aktualisiert (siehe AGENTS.md).
Seit 4.07 steht hier nur noch, was für die nächste Version gebraucht wird: Stand, Aufbau der Oberfläche, offene Befunde,
abgelehnte Vorschläge, Fallstricke. Was eine Version geändert hat, steht in CHANGELOG.md (kurz), in
Doku\Versionshistorie.txt und in Doku\Änderungen_vX.Y.txt (ausführlich); es wird hier nicht wiederholt.

## Stand: Version 4.26 (02.01.2027), voller Release
Commit "Release v4.26: Ergebnisse mit Weg zurück, Prüfung statt Lauf, Exportieren", auf Leonardos privatem PC (TORRENT) mit
Bauen.cmd gebaut, Stand der Veröffentlichung siehe git tag. Der Projektordner liegt seit Januar 2027 dort, das Werkzeug für das
Deck im Projektordner (_nextcloud-deck, nicht im Repository). Vorabversionen über $Vorabversion in src\Kern\Version.ps1 nur
auf seinen Wunsch.

Inhalt von 4.26 (Doku\Änderungen_v4.26.txt): Weg zurück auf der Ergebnisseite (ergWeg, MerkeWeg, ErgZurueck, SetzeZurueck;
SaeulenAb wählt den Ausschnitt der Säulen), sichtbare Bezeichnungen Prüfung, Prüfpunkt, Ergebnisdatei, Exportieren,
ausgewählt (Glossar in AGENTS.md Nr. 19), Texte unpersönlich. Entscheidung Leonardo: "Prüfung" ersetzt "Lauf", Dateinamen
bleiben. Im Quelltext heißen Bezeichner weiter Lauf und Weitergeben (BaueWeitergeben, Fall Lauf.Weitergeben).

Inhalt von 4.25 (Doku\Änderungen_v4.25.txt): Befunde mit gemeinsamer Ursache (BefundHilfe.Buendle, BefundInfo.Kopf und
Folgen, ergBuendelAuf; bisher nur Überhitzung), Messwertzeile klappt auf (MaleMessDetail, MessWahlFuer, OffeneZeile;
ergMess leer = Hauptwert, "-" = keiner), Abschnitte in den Sensorkurven (KurvenAbschnitt, AbschnitteVon), Details in
Gruppen (detailGruppen, DetailBefunde). OrdneUndHalte hält die angeklickte Zeile an ihrem Platz. Entscheidungen Leonardo:
Kacheltexte der Übersicht bleiben; der HTML-Erzeuger (New-HtmlReport, -HtmlBericht) bleibt optional im Programm.

Inhalt von 4.24 (Doku\Änderungen_v4.24.txt): Ein Lauf schreibt nur Lauf_<Datum>_<Uhrzeit>.txt (Aufbau und Leser in
Kern\Laufdatei.ps1, Erzeuger New-Laufdatei in Bericht\KI-Datei.ps1, Leser der Oberfläche LaufBericht.LiesLaufdatei). Wer
den Aufbau ändert, ändert alle drei. Namen stehen als Platzhalter darin, Zuordnung im Datenbankeintrag (Platzhalter).
HTML und Text entstehen unter Weitergeben (BerichtHtml.cs); New-HtmlReport läuft nur noch mit -HtmlBericht. Entscheidung
Leonardo: HTML-Bericht rein optional, möglichst eine Datei. Bauen.cmd legt der exe die übersetzte Oberfläche bei
(-OberflaecheUebersetzen, LegeOberflaecheAb).

Inhalt von 4.23 (Doku\Änderungen_v4.23.txt): Aufgabenteilung (Rückmeldung Leonardo): Start = was in diesem PC steckt, was
auffällt, was zu tun ist; Ergebnisse = Messwerte, Verlauf, Vergleich, Bericht. Nichts davon auf Start wiederholen. Zeichnung
der Bauteile auf Start (startPc, StartPcKarte, MaleStartPc) mit denselben Bausteinen wie die Übersicht (BauteilKacheln,
MaleBrett, MaleWarnzeichen). Auf der Übersicht erscheint sie weiter erst ab 960 Punkten Breite (von Leonardo so gewünscht).
Dialogknöpfe über UI.DialogKnoepfe, UI.KnopfGroessen und UI.MeldungsFenster. Wartung und Optimierung wachsen mit dem
Fenster (OrdneKategorien). Aufnahmen des Umbaus und das Bedienprogramm dazu liegen in _aufnahmen (nur lokal, aufheben).

Inhalt von 4.22 (Doku\Änderungen_v4.22.txt): Idee 57. Geräteliste (gerLeiste, lvGer, gerStand, GER_*) links neben Ergebnis
und Vergleich, ein Eintrag navErgebnis "Ergebnisse"; navDb hält nur noch die Stelle 9 der Tabelle "Alle Geräte". Haken
(dbHaken) und Läufe des Vergleichs (vglLaeufe) sind dasselbe (WendeHakenAn, SetzeVergleich, ZeigeVglStand). Entscheidung
Leonardo: Zusammenführung ja, Design der Ergebnisseite bleibt.

Inhalt von 4.21 (Doku\Änderungen_v4.21.txt): Referenzwahl auf der Ergebnisseite (refWahl, REF_*, SetzeReferenz,
ReferenzMenue, WendeReferenzAn, GruppenGegen; Referenz.cs rechnet wie Get-RefPct und Get-BenchGroup,
Auswertung.Tests.ps1 vergleicht beide). Details mit eigenen Seiten hinter den Berichtsabschnitten (DetailZusatz,
DetailFolge, DetailIndex, ZeigeDetail): Steckbrief, Systemstart, Zeitbedarf, Einzeltests. Startfenster (Splash in
Bauen.cmd) zeichnet sich selbst nach dem Maßstab des Bildschirms. Entscheidung Leonardo: Das Design der Übersicht mit den
gezeichneten Komponenten bleibt.

Inhalt von 4.20 (Doku\Änderungen_v4.20.txt): Angaben aus HTML-Bericht und Dashboard, die im Fenster fehlten. Ansicht
Energie (Verbrauch.cs rechnet wie das PowerShell-Modell, Sensoren.Tests.ps1 vergleicht beide), Vergleich mit fünf Reitern
(VGL_*), Idee 56 (Speicherangaben.ps1; SPD-Zeiten über DiagSensors.SpdZeiten).

Inhalt von 4.19 (Doku\Änderungen_v4.19.txt): Ideen 55 und 36. Die Ergebnisseite zeigt jeden Lauf der Datenbank in sechs
Ansichten (ergReiter, ergFlaeche, ZeigeLauf, OrdneErgebnis), gemalt auf einer Leinwand (Leinwand.cs, Mal, Diagramme.cs).
Daten aus Textbericht, ersatzweise KI-Datei, und Anhang.zip (LaufBericht.cs), Schritte je Befund aus BefundHilfe.cs. Seite
Vergleich (vergleichPage, ZeigeVergleich), Dialog Weitergeben (BaueWeitergeben). Skriptseite unverändert. Aufnahmen aller
Seiten mit tests\Aufnahmen.ps1. Entscheidungen Leonardo: HTML-Bericht entsteht weiter automatisch, später ggf. nur auf
Wunsch; alle älteren Läufe im Fenster.

Inhalt von 4.18 (Doku\Änderungen_v4.18.txt): Befunde 23 bis 26 und die Deck-Karten der Ideen 2, 23, 28, 33, 34, 35.
Verschleiß der Datenträger mit SMART abgeglichen (Resolve-DatentraegerVerschleiss, Find-SmartLaufwerk,
Test-SmartGeschriebenPlausibel), Zuverlässigkeitszähler der Diagnose mit Frist und SensorAus
(Get-StorageReliabilityData), Einzelkerntakt nur aus Messpunkten unter Last (Wait-TaskProgress) und Warnung nur bei
niedriger Punktzahl (Get-EinzelkernTaktStatus), Gerätename für künftige Läufe (Geraete.json Anzeigename, Get-LaufName;
Kern\Werkzeuge.ps1 steht im Bauplan vor Kern\Ablage.ps1). Wartung sperrt Schnellstart (SperreWartungsaufgabe,
repGesperrt), lange Befunde der Ergebnisseite (BefundzeileOrdnen), Schnell-Scan im Hintergrund (UmzugScan,
UmzugScanErgebnis), Prozessgruppe für Invoke-External (New-Prozessgruppe, Stop-Prozessgruppe, Close-Prozessgruppe).
Tests: Zwischenspeicher in tests\Hilfen.ps1, Selbsttest vorab (tests\GuiVorab.ps1), grüner Lauf für Bauen.cmd
(tests\Testlauf.ps1, .testlauf.json).

Inhalt von 4.17 (Doku\Änderungen_v4.17.txt): Punkte 3 bis 8 der Durchsicht aller Seiten. Datenbank: Gerätezeile ist das
Gerät (DbZeile.Geraet, Neu, Bench, Befund; DbGeraetWert, DbGeraetHinweis, DbMarkiertesGeraet, Detailbereich je Gerät),
aufgeklappt alle Läufe. Startseite mit Fensterbreite (OrdneStartseite, StartBreite, StartBreiteMax 1240), Schnell
behebbar über die ganze Breite mit Höhe nach Inhalt (StartSchnellHoehe). Wartung und Optimierung mit Anzahl und Dauer im
Kopf (KopfZusammenfassung, lblRepAnzahl, lblOptAnzahl), Verweise über KartenVerweis, Wiederherstellungspunkt als
SchalterZeile, Softwarepakete als SchalterKaestchen. Sensorzustand im Fensterkopf "Sensoren …". Gesamtläufe der Tests
parallel (Start-MinibenchLauf, Complete-MinibenchLauf, Get-MinibenchLaufVorlage).

Inhalt von 4.16 (Doku\Änderungen_v4.16.txt): Läufe 4.15 auf DESKTOP-5F7D9V7 und Deck-Karte 243. Cache-Schlüssel der
Oberfläche ohne Pfade (Get-CachedTypeKey), Sensorgruppen und Zuverlässigkeitszähler, die nicht antworten, je Gerät 14 Tage
aus (Geraete.json SensorAus; Get-SensorAus, Add-SensorAus), Leerlauf des Lasttests ohne Datenträgertemperaturen, Akku
einmal je Lauf, freier RAM ohne WMI (Get-FreeRamBytesNative). Seite Sensoren live während des Laufs über die Seitenleiste
(ZeigeSensorenImLauf, ZeigeLaufansicht, SetzeSensorSeiteLauf; Arbeitsprozess sendet Send-SensorRows aus Momentaufnahme,
Benchmark und Lasttest), Reiter Sensoren der Laufansicht entfernt. Datenbank-Aktionen beim ersten Öffnen (DbZeige),
Einstellungsdateien über Zwischendatei (SchreibeDateiSicher, Write-TextFileSafe).

Inhalt von 4.15 (Doku\Änderungen_v4.15.txt): Läufe auf DESKTOP-5F7D9V7 (Core i5-6600K, Z170, GTX 1060). LibreHardwareMonitor
öffnet stufenweise (Open-SensorLibrary, DiagSensors.EnableTimed, LateGroups), ACPI-Thermalzonen über PDH
(DiagPdh.ThermalZones), Zuverlässigkeitszähler im Hintergrund (Update-StorageTempCache), Einzelkerntakt aus max(Kern,
gesamt) (Get-CpuEinzelkernLeistung), PCIe zweimal unter Last (Select-PcieLinkBest), Netzwerkadapter über das Objekt
(Set-OptAdapterPower), reservierter Speicher bei 0x800F0975 übersprungen, Hintergrundlast im selben Fenster
(Format-HintergrundlastText), Startphase "Schreibtest im Datenordner". Deck-Karte 239: Datenbank mit DbEntry.KurzName,
Hardware aus dem neuesten Lauf mit Hardware (DbZeile.Hw), schmale Spalten (OrdneDbSpalten), ListenSeite.SeitenteilMinHoehe.

Inhalt von 4.14 (Doku\Änderungen_v4.14.txt): die sechs Karten aus der Deck-Liste "Für Claude" (Ideen 5, 7, 11, 12, 14,
15). Update-Rückfrage mit "Was ist neu" (UI.AskMitText), Entf und Leertaste in der Datenbank (DbTaste), Kennzahlkachel
hebt ihre Kurve hervor (SensorChart.HervorgehobeneSpalte), Hintergrundsperre sichtbar an Startknopf und Live-Ansicht
(HintergrundAnzeigen), Import-Duplikat über Gerätekennung (Get-DbDuplikatMeldung), Veroeffentlichen.ps1 prüft Skript
und eingebettetes Skript. Planung: Das Deck liest und ändert _nextcloud-deck\deck.ps1 (REST, Benutzer
claude), kein plink mehr nötig.

Inhalt von 4.13 (Doku\Änderungen_v4.13.txt): Eine Zugriffsverletzung im AMD-Treiber (LibreHardwareMonitor,
ADL2_Adapter_FrameMetrics_Get) beendete den Arbeitsprozess; jetzt fängt DiagSensors.SafeUpdate sie ab und sperrt das
Gerät. Die Absturzanalyse wertet einen PowerShell-Absturz vor einem späteren Neustart als Prozessabsturz und lässt
keinen Abschnitt mehr aus.

Inhalt von 4.12 (Doku\Änderungen_v4.12.txt): Rückmeldungen aus dem ersten Praxistest. Wartung übernimmt DISM ScanHealth
der Diagnose, ACPI-Thermalzonen mit 5 s Zeitlimit (erste WMI-Abfrage dauerte 102 s), PawnIO still und nur im Abschluss
entfernt, neuer Wartungsschritt AltinstallationPapierkorb (Papierkorb, Windows.old, ESD-Dateien; Wunsch Leonardo: die
Datenträgerbereinigung lässt sie aus, der eigene Schritt löscht sie nach Auswahl).

Inhalt von 4.11 (Einzelheiten in Doku\Änderungen_v4.11.txt): Fehlerbehebungsversion nach der Gesamtprüfung vom
19.11.2026. Alle Befunde der Stufen Dringend bis Messung behoben (PawnIO ohne Zustimmung, Wiederherstellungspunkt,
Datenträgerbereinigung, Computerschutz, smartmontools, Import, Prüfsummen der Optimierungswerkzeuge, Verbrauchsmodell,
Systemvergleich, Rückgängig, Wartung, Hybrid-Erkennung, freier RAM, Oberfläche, Bau und Veröffentlichung).

**Zuerst lesen:** Doku\Pruefung_4.10.md (alle Befunde der Gesamtprüfung mit Fundstelle; Spalte Ziel "offen" sind die
Kandidaten für die nächsten Versionen) und Doku\Ideen.md (gesammelte Ideen, nicht ungefragt bauen). Beide aktuell
halten: behobene Befunde mit Version in die Spalte Stand, gewählte Ideen markieren.

## Aufbau der Oberfläche (src\Oberflaeche, Reihenfolge in Oberflaeche.ps1)
DiagGui.cs                 Rahmen: using-Zeilen für alle Teile, Felder, Start, Seitenleiste, Fußleiste, ShowPage, gemeinsame Bausteine
DiagGui_Darstellung.cs     Farbschema, Titelleiste, native Steuerelemente
DiagGui_Einstellungen.cs   Einstellungsdatei, Dialog Einstellungen, Fenstergröße, Netzlaufwerk-Dialog
DiagGui_Update.cs          Update-Prüfung und Austausch der LMB.exe
DiagGui_Modulseite.cs      gemeinsamer Rahmen der Seiten Diagnose, Benchmark, Lasttest, Sensoren live, System-Umzug (ModulSeite, ZeilenKarte,
                           SchalterZeile) und der Seiten Datenbank und Änderungen (ListenSeite: Kopf, Leiste, Band, Liste, Seitenteil)
DiagGui_Startseite.cs, _Diagnose, _Benchmark, _Lasttest, _Wartung, _Optimierung, _Tools, _Sensoren, _Vergleich (Tabelle "Alle Geräte"),
_Umzug, _Aenderungen, _Versionen   je eine Seite
DiagGui_Ablauf.cs          gewählte Module, Zeitschätzung, Start eines Laufs
DiagGui_Vorlagen.cs        Vorlagen
DiagGui_Lauf.cs            Laufansicht, Ereigniskanal (HandleLine), Abschluss
DiagGui_Ergebnis.cs        Ergebnisseite (ab 4.08 eine Seite hinter Versionen; Eintrag navErgebnis steht außerhalb der Liste nav)
DiagGui_Geraete.cs         Geräteliste neben Ergebnis und Vergleich (liegt in contentHost, nicht in content; ab 4.22)
DiagGui_Ergebnis<Ansicht>.cs  je eine Ansicht der Ergebnisseite: Uebersicht, Befunde, Messwerte, Sensoren, Energie, Verlauf, Details (ab 4.19)
DiagGui_Systemvergleich.cs, DiagGui_SystemvergleichAnsichten.cs Seite Vergleich (bis zu sechs Läufe, fünf Reiter); DiagGui_Weitergeben.cs Dialog Prüfung exportieren (ab 4.19)
LaufBericht.cs             liest den Berichtsordner; BefundHilfe.cs Titel und Schritte je Befund (ab 4.19)
Verbrauch.cs               Verbrauchsmodell der Ansicht Energie (ab 4.20)
Referenz.cs                Prozentrechnung gegen eine Referenz; DiagGui_ErgebnisReferenz.cs Wahl und Festlegen der Referenz (ab 4.21)
Leinwand.cs, Diagramme.cs  Malfläche mit Trefferfeldern, Reiterleiste, Zeichenhilfen Mal, Kurven und Achsen (ab 4.19)
Bewegung.cs                Zeitgeber für Übergänge, RingAnzeige, Ueberblendung, FarbPunkt
Liste.cs                   ZeilenListe (selbst gezeichnete Liste mit Kästchen, Aufklappen, Spaltenkopf, eigenem Bildlauf), KennzahlZeile, DetailKarte (ab 4.10)
DiagGui_Steuerelemente.cs  Klasse UI (Farben, Akzent, Maße) und eigene Steuerelemente
DiagGui_Modelle.cs, Start.cs, Versionen.cs   Datenmodelle, Programmsymbol und Startprotokoll, Versionshistorie
Seiten und Einträge der Seitenleiste teilen sich die Stellen 0 bis 10 (nav[i] gehört zu pages[i], 1 bis 5 sind die
Module), danach folgen Versionen (versionPage), Ergebnis (ergebnisPage) und Vergleich (vergleichPage). Viele Stellen sind fest im Code (ShowPage(2),
nav[1].Checked): neue Seiten hinten anhängen, nie dazwischen.
Werte hinter Schaltern: benchChk, diagChk, repChk, chkFast, chkInstall, chkMem, chkLCpu bis chkLDisk und rbVoll,
rbSchnell, rbCustom werden nicht angezeigt, tragen aber die Auswahl für Vorlagen, Zeitschätzung und Start. Sichtbar sind
SettingRow und FeldAuswahl. Die Seite System-Umzug hält ihre Werte als lokale Kontrollkästchen in BuildUmzugPage.
Seiten mit dem gemeinsamen Rahmen stehen in IstModulSeite (1, 2, 3, 7, 8): ShowPage und die Größenänderung ordnen nur sie.
Listen der Seiten Sensoren, Datenbank und Änderungen: Die Seite baut bei jeder Änderung die sichtbaren Zeilen neu
(FillSensList, FillDbList, FillChangeList) und zeichnet sie über den Zeichner der Liste; Zustand (Haken, aufgeklappt,
Markierung) hält die Seite in eigenen Mengen (chgHaken, chgOffen, dbHaken, expandedGroups, sensZu), nicht in der Zeile.
cmbDriver und cmbKeep (Seite Sensoren) werden nicht angezeigt, tragen aber die Werte hinter den beiden Schaltern.
Neue Seite: eigene Datei DiagGui_<Name>.cs ohne using-Zeilen, in Oberflaeche.ps1 eintragen. Tests suchen im Gesamttext
(Get-GuiText in tests\Hilfen.ps1), nicht in einer bestimmten Datei.

## Versionen bisher (je eine Zeile, neueste zuerst)
4.19 bis 4.24 Vorabversionen: Ergebnisse, Verlauf und Vergleich im Hauptfenster, Energie, Referenzwahl, Geräteliste, Startseite
mit Bauteilen, eine Datei je Lauf (3d8e8ce).
4.18 Befunde vom 07.12.2026, Schnell-Scan im Hintergrund, schnellere Tests.
4.17 Datenbank je Gerät, Startseite in voller Breite, einheitliche Seiten, schnellere Tests.
4.16 Praxistest 6600K: schnellerer Start, Sensoren live während des Laufs.
4.15 Praxistest vom 04.12.2026: Sensoren stufenweise, kein Stillstand vor dem Benchmark, Datenbank aufgeräumt.
4.14 Was ist neu beim Update, Tasten in der Datenbank, hervorgehobene Kurven, Hintergrundsperre sichtbar.
4.13 Sensorfehler im Grafiktreiber beendet den Lauf nicht mehr, Absturzanalyse erkennt Prozessabstürze (79709e2).
4.12 Praxistest 4.11: kürzere Läufe, PawnIO still, eigener Schritt für Windows.old (c4a9829). 4.11 Sicherheit und Rücknahme: Befunde der Gesamtprüfung behoben (594bd08, nicht veröffentlicht). 4.10 Sensoren, Datenbank und Änderungen im Stil der übrigen Seiten (05ca12f).
4.09 Lasttest und System-Umzug im Stil der übrigen Seiten, Schalter ohne Beschnitt (34f5ef3).
4.08 Ergebnis als Seite, Benchmark und Diagnose im Stil der übrigen Seiten (c9a16bb). 4.07 Eine Datei je Seite,
kürzerer Start, Akzentfarbe, dezente Bewegung (ba3489b). 4.06 Update-Prüfung und Referenz
repariert (53a4d04). 4.05 Bereits aktive Optimierungen gesperrt, Tools-Seite kompakt,
28 Softwarepakete (ebb4f81). 4.04 Veröffentlichen in einem Schritt, Referenz über die Datenbank (2a5cb46). 4.03
Update-Funktion, SMART-Langtest, Datenbank (598b8b1). 4.02 PawnIO-Entfernung, plausiblere Messwerte, Einstellungen auf
einer Seite (2d8cff1). 4.01 Politur: Ergebnisseite, Einstellungen, Startzeit, Skalierung (a77b64f). 4.0 Aufgeräumt
(dd8f43f; Doku\Änderungen_v4.0.txt nennt einige Punkte, die erst 4.01 umgesetzt hat). 3.91 Ergebnis-Dashboard
(e7d9a18). 3.9 Master-Detail, Schalter, Ergebnisseite (0dfbb40). 3.88 bis 3.882 Datenbank-Gruppen (16a08c2, c7358e0,
b582625). 3.84 bis 3.87 GitHub, Sensoren, Update-Prüfung, Läufe je Gerät. 3.8 bis 3.83 System-Umzug. 3.7 bis 3.73
Startseite, Konfigurationsprüfung, Dashboard in Bausteinen, LMB.exe. 3.64 bis 3.67 Gestaltungsregeln der Oberfläche.

## Offene Befunde
Weitere offene Befunde aus der Gesamtprüfung vom 19.11.2026: Doku\Pruefung_4.10.md (Ziel offen, G6 bis G11 aus 4.11).
1. 4.10 unter Windows bestätigen: Seiten Sensoren live, Datenbank und Änderungen bei 100, 125 und 150 %, Mausrad und
   Tastatur in den Listen, Kontextmenü der Datenbank, Bildlaufleiste des Detailbereichs im dunklen Schema, Live-Ansicht
   mit echten Sensoren (Kennzahlen, Liste, volle Aufzeichnung), "Aufräumen …" mit anschließendem Abgleich, Wartezeit der
   Seite Änderungen mit dem echten Protokoll (Ursache aus dem Quelltext abgeleitet, nicht gemessen), Sperre der
   Optimierung nach Rückgängig.
2. 4.09 unter Windows bestätigen: Seiten Lasttest und System-Umzug bei 100, 125 und 150 %, die acht neuen Symbole der
   Seite System-Umzug (UI.IcoBildschirm bis UI.IcoWlan, in der Sandbox nur Ersatzzeichen), Schnell-Scan und eine
   Sicherung mit der neuen Seite, Schalter ohne Beschnitt auf allen Seiten und im Dialog Einstellungen.
3. Von 4.08 unter Windows bestätigt (Aufnahme Leonardo, 13.11.2026): Eintrag "Ergebnis" mit Punktzahl, Titelzeile 4.08.
   Noch offen: Seiten Benchmark und Diagnose bei 125 und 150 %, Kopfkarte der Ergebnisseite ohne Leerraum, Band auf
   der Seite Benchmark, Hinweis im Startfenster bei abweichendem Skript, freier Platz in den Laufwerkszeilen.
4. Startzeit: Start.log vom 13.11.2026 (4.08, ULB-PC10039): 4,0 bis 26,2 s je Start, Hardwareabfrage 0,8 bis 1,4 s, Seiten
   zusammen rund 0,7 s (Lasttest 170 ms, Versionen 108 ms, Benchmark 90 ms). "Datenpflege: unverändert" kam nie; die
   Ursache ist in 4.09 behoben und mit Tests belegt. Start.log vom 13.11.2026 enthält erst einen Start mit 4.09
   ("nichts zu archivieren"), der Beleg unter Windows bleibt der zweite Start. Versionen baut seit 4.10 beim Start
   nur noch Kopf und Schalter auf.
5. Größter verbleibender Anteil am Start: powershell.exe und das Einlesen des Gesamtskripts (2,6 MB; Stick 1,0 s,
   ULB-PC10039 2,7 s). Abhilfe wäre ein getrennter kleiner Startteil für die Oberfläche (Umbau von Zusammenbau,
   Launcher und $PSCommandPath der Arbeitsprozesse), nicht umgesetzt.
6. System-Umzug: Layout, Software-Inventar und Profile gehen mit festen Schätzwerten in die Gesamtgröße ein (der
   Schnell-Scan läuft seit 4.18 im Hintergrund).
7. **Umgesetzt in 4.19.** Ergebnisseite, zweite Stufe: Auswahlfeld oben rechts für frühere Läufe dieses Geräts (ErgebnisAusEintrag kann jeden
   Eintrag zeigen). Nach einem Lauf ist die Laufansicht (Tests, Leistung, Protokoll) nicht mehr erreichbar.
8. Kategorie Apps der Optimierung nutzt dasselbe Symbol wie Tools (UI.IcoApp = UI.IcoTools).
9. Rendertest auf sehr schnellen Karten (RTX 3070): hoher Mikroruckler-Anteil und niedriges 1-%-Low nur im Benchmark.
10. Unter Windows noch nicht bestätigt: smartctl -X und PCIe-Abfrage unter Last (4.03), winget export als Administrator,
   GPU-Z über den Uninstall-Eintrag, Menü "…" im dunklen Farbschema (4.05), "Jetzt suchen" hinter dem Proxy, "Median
   aktualisieren" mit Meldung (4.06), Akzentfarbe "wie Windows", Dialog Einstellungen bei 125 und 150 % (4.07).
11. Archivierte Änderungsprotokolle (Archiv\Änderungen) lassen sich nur von Hand zurücklegen.
12. **Erledigt in 4.25.** README-Aufnahmen aus dem laufenden Programm mit neutralen Gerätenamen. Neu aufnehmen:
    _aufnahmen\Werkzeug (demo.py legt die Demodaten an). Nie Aufnahmen mit echten Geräte- oder Personennamen ablegen.
13. Akzentfarbe gilt nicht im HTML-Bericht und im Dashboard (Schnellstart in der Wartung seit 4.18 gesperrt).
14. Am 15.11.2026 vorgeschlagen und von Leonardo nicht gewählt (nicht abgelehnt, nicht ungefragt bauen): "Ergebnis
    ansehen" für jeden Lauf der Datenbank, Veränderung zum vorigen Lauf, Suchfelder und Filter in Sensorliste, Datenbank
    und Änderungen, wählbares Zeitfenster der Kurven.
15. 4.11 unter Windows von Hand bestätigen: siehe Grenzen in Doku\Änderungen_v4.11.txt (Hintergrundsperre, Update
   mit Fortschritt, Tastenkürzel, Computerschutz mit Administratorrechten, DDU holen).
16. 4.12 von Hand bestätigen: Wartungsschritt AltinstallationPapierkorb auf einem PC mit Windows.old; Lauf mit Diagnose
    (Integrität) und Wartung DismRestore ohne zweiten ScanHealth; keine Pause vor dem CPU-Benchmark.
17. 4.13 auf dem PC des Praxistests vom 20.11.2026 (Radeon RX 9060 XT) bestätigen: Lauf mit Benchmark endet mit Bericht,
    Befund "Sensoren von ... abgeschaltet" falls der Treiberfehler wieder auftritt. Neuere LibreHardwareMonitor-Version
    prüfen, ob sie FrameMetrics auf RDNA 4 meidet.

18. 4.14 von Hand bestätigen: Update-Rückfrage mit "Was ist neu" (beim nächsten Update von 4.14 auf 4.15, beide
    Farbschemata, Bildlauf), Entf und Leertaste in der Datenbank, Kachelrahmen und blasse Kurven auf der Seite Sensoren
    live, ausgegrauter Startknopf während einer Umzugssicherung.
19. 4.15 auf DESKTOP-5F7D9V7 bestätigen: Prüfprotokoll-Zeile "Sensoren: LibreHardwareMonitor … geöffnet in … s (…)"
    nennt die hängende Gruppe; Benchmark startet ohne Pause; kein falscher Einzelkern-Befund; PCIe 3.0 unter Last;
    Netzwerkadapter-Optimierung und ihre Rücknahme. Startprotokoll: Dauer der Phase "Schreibtest im Datenordner" bei
    einem langsamen Start (41 s am 04.12.2026, Ursache offen). Datenbank bei 125 und 150 % im kleinen Fenster.
    Läufe vom 04. und 05.12.2026 ausgewertet (4.16): Die hängende Gruppe ist Datenträger (8 s), dazu die
    Zuverlässigkeitszähler; beide bleiben ab 4.16 je Gerät aus.
20. 4.16 auf DESKTOP-5F7D9V7 bestätigen: zweiter Start nach dem Update ohne "Oberfläche übersetzt" in Start.log; zweiter
    Lauf mit "Datenträger übersprungen (antwortete ... nicht)" im Prüfprotokoll und kürzerer Zeit bis zur Last; Seite
    Sensoren live während eines echten Laufs (Werte, Kurve über den Lauf, Zurück zum Lauf, Werte nach dem Lauf).
21. Offen nach 4.16: Start von powershell.exe einzeln 12 s statt unter 2 s (Ursache nicht belegt, Virenschutz vermutet);
    Lücken von 30 bis 54 s nach der Momentaufnahme der Diagnose (prüfen, ob sie mit den ausgesetzten Speicherabfragen
    verschwinden); Lauf 6666K_20261205_1531 nennt im Protokoll ohne Bericht "abgebrochen", der Checkpoint "regulär
    abgeschlossen".
22. 4.17 von Hand bestätigen: Startseite, Kopf von Wartung und Optimierung und Schalter der Softwarepakete bei 125 und
    150 % und im dunklen Schema; Datenbank mit markiertem Gerät (Detailbereich, Verlauf, Name ändern, Haken ins
    Dashboard). Dauer von Bauen.cmd mit den parallelen Gesamtläufen: 7:07 (Tests 411 s, vorher rund 14 Min.).
    Läufe vom 07.12.2026 auf DESKTOP-5F7D9V7 (4.17) bestätigen 20: zweiter Lauf "Datenträger übersprungen", Sensoren in
    3,7 s statt 39,1 s geöffnet, Lasttest bis zur Last 13 s statt 51 s. Zu 21: Der Lauf vom 05.12.2026 15:31 hatte den
    Bericht geschrieben und endete im letzten Schritt (Protokoll_ohne_Bericht.txt, "abgebrochen"); der Absturz um 15:28
    lag davor, nicht in einem Lauf. Der Arbeitsordner wurde beim nächsten Start entfernt.
23. bis 26. (Läufe vom 07.12.2026 auf DESKTOP-5F7D9V7) in 4.18 behoben, auf diesem PC von Hand bestätigen: kein
    kritischer Verschleiß-Befund für die ADATA SP920SS (stattdessen der Hinweis "Es gilt der SMART-Wert"), "Geschrieben"
    als "Einheit unklar", keine Einzelkern-Warnung bei normaler Punktzahl, "Datenträger und Volumes" ohne 39 s Pause
    (zweiter Lauf: "Übersprungen: Die Zähler antworteten auf diesem Gerät am … nicht"), 6666K behält nach einmaligem Umbenennen den Namen
    für neue Läufe.
27. 4.18 von Hand bestätigen: Wartung auf einem PC mit ausgeschaltetem Schnellstart ("bereits aktiv"), Schnell-Scan
    abbrechen und vollständig, lange Befunde der Ergebnisseite bei 125 und 150 %, Bauen.cmd nach Testen.cmd -Gesamtlauf
    ("übernommen aus Testen.cmd" in Stand.txt). Ursache des abgeschnittenen "(ausgefa" nicht gefunden (siehe Grenzen).
28. 4.19 (Vorabversion) von Hand bestätigen: ein echter Lauf bis zur Ergebnisseite, ältere Läufe und Läufe anderer Geräte
    öffnen, Vergleich, Weitergeben (Speichern jeder Art), Bedienung mit der Tastatur, 125 und 150 % auf einem Bildschirm
    mit dieser Skalierung. HTML-Bericht seit 4.24 nur auf Wunsch.
29. 4.20 (Vorabversion) von Hand bestätigen: Speichertimings laut SPD-Chip auf einem PC mit PawnIO (DDR4 und DDR5),
    Stromverbrauchsrechner, Vergleich mit Hinzufügen und Entfernen.
30. 4.22 (Vorabversion) von Hand bestätigen: Geräteliste mit Maus und Tastatur, Auf- und Zuklappen im schmalen Fenster,
    Vergleich über Haken, Entf und F2 in der Liste, Abgleich mit dem Netzlaufwerk aus "Verwalten", 125 und 150 %.
31. 4.24 (Vorabversion) von Hand bestätigen: ein echter Lauf mit Benchmark und Lasttest (genau eine Datei im
    Berichtsordner, echte Namen auf der Ergebnisseite), erster Start ohne "übersetzt" in Start.log, Import einer
    Laufdatei auf einem zweiten Stick, Prozessorgrafik auf ULB-PC10039 nur einmal gemessen.
32. 4.25 von Hand bestätigen: gebündelte Befunde auf anderen PCs mit Drosselung, Aufklappen der Messwerte bei 125 und
    150 %, Abschnitte der Sensorkurven bei Läufen mit einzelnen Tests, Update von 4.18 auf 4.25 über die Update-Funktion.
33. Voller Lauf mit LMB.exe 4.25 und Administratorrechten steht aus. Zwei echte Läufe vom 31.12.2026 (ULB-PC10039, ohne
    Administratorrechte) endeten mit genau einer Laufdatei ohne Klarnamen; Laufwerke im Benchmark, CPU-Temperatur und SMART
    fehlten dabei. Diese Läufe zeigten drei Fehler, die in 4.25 behoben sind (Write-Log, Mikroruckler, 0 W).
34. Veränderung der Gesamtpunkte auf der Übersicht: Fehlte im vorigen Lauf ein Teil (zum Beispiel der Prozessor), steht dort
    ein irreführender Wert (gesehen: +122,7 %). Vergleich nur bei gleichen gemessenen Teilen, noch nicht umgesetzt.
35. -BenchmarkKurz meldet "es wird der Standard-Benchmark ausgeführt", kürzt Rendertest und Datenträgertest aber weiterhin
    und kennzeichnet den Lauf als kurz. Parameter entfernen oder Text berichtigen; die Oberfläche nutzt ihn nicht.
36. Doku\Beispiele\Beispiel_Dashboard.html enthält echte Gerätenamen und liegt seit 3.83 öffentlich auf GitHub. Entscheidung
    Leonardo: durch Demodaten ersetzen (demo.py in _aufnahmen\Werkzeug)?
37. 4.26 von Hand bestätigen: Zurück aus Säulen, Miniverlauf, Geräteliste und Vergleich, Exportieren jeder Art, 125 und
    150 %. README-Aufnahmen zeigen noch die Bezeichnungen von 4.25 (neu aufnehmen mit _aufnahmen\Werkzeug).

## Abgelehnte Vorschläge (Entscheidung Leonardo, 10.11.2026): nicht umsetzen und nicht erneut vorschlagen
GitHub Actions bzw. CI; Diagnosepaket (Logs als ZIP); Szenario-Kacheln auf der Startseite; Vorher-Nachher-Messung;
Befehlspalette (Strg+K); Software aktualisieren über winget upgrade; Erweiterungen des Umzugs (Treiber exportieren,
Produktschlüssel, WLAN-Profile, BitLocker-Hinweis); zusätzliche Diagnosepunkte (LAN-Geschwindigkeit, ausstehende
Updates, Autostart-Übersicht); Bericht hochladen oder per QR-Code teilen; Restzeit des Laufs; Kurzfassung oben im
HTML-Bericht; KI-Datei in die Zwischenablage; Ergebniskarte als Bild; Bestenliste und Auszeichnungen;
Sensor-Miniaturfenster; Fortschritt in der Taskleiste und Ton am Laufende; Osterei.
Schon früher abgelehnt: eigenes Netzwerkmodul, Übergabe- oder Aussonderungsbogen, Echtheitstest für USB-Sticks,
Schnelltest für Peripherie, sicheres Löschen, Testmatrix-Dateien.

## Fallstricke
1. Schriftgrößen in Punkt nie mit UI.SF/UI.S skalieren (PerMonitorV2: Windows rechnet Punkt selbst um).
2. this.psExe ist powershell.exe, nicht LMB.exe; den Pfad der exe liefert LEOSMINIBENCH_EXE.
3. FlowLayoutPanel mit AutoSize behält die Höhe des ersten Aufbaus; bei Umbruch nach Breite die Größe selbst setzen.
4. Farben nie fest eintragen, wo der Akzent gemeint ist: UI.Accent, AccentHover, AccentActive, AccentDark, AccentSoft,
   OnAccent. Info-Etiketten bleiben blau (UI.Info).
5. Übergänge nur über Bewegung.Starte (endet immer im Zielzustand, respektiert die Einstellung). Control.DrawToBitmap
   nimmt RichTextBox nicht auf: Die Seite Versionen ist von der Überblendung ausgenommen.
6. Get-MinibenchBuild und Invoke-MinibenchBuild schreiben src\Kern\Referenzen_Eingebettet.ps1 unter Linux in anderer
   Reihenfolge neu: danach git checkout dieser Datei.
7. Neue Abfragen beim Start (Get-CimInstance) immer mit -Property; Win32_Processor ohne -Property ermittelt auch die
   Auslastung (nach verbreiteter Erfahrung rund eine Sekunde).

8. Ein Element mit AutoSize in einem Panel ohne eigenes Layout (Panel, CardPanel) schrumpft nie unter seine Startgröße
   (AutoSizeMode.GrowOnly, 200 x 100): dort AutoSizeMode.GrowAndShrink setzen oder die Größe selbst setzen. In einem
   FlowLayoutPanel als Elternteil tritt das nicht auf.
9. Control.Visible ist falsch, solange ein übergeordnetes Element nicht angezeigt wird (Seite im Hintergrund, Fenster im
   Selbsttest). Layout nie nach Visible der Kinder ordnen, sondern eigenen Zustand führen (ErgSoll, subGpuOffen,
   bandErgGezeigt, gerStand).
10. Seiten, die sich selbst ordnen (ModulSeite.Ordne, OrdneErgebnis), hängen an content.Resize und ClientSizeChanged:
    Erscheint die senkrechte Bildlaufleiste, ändert sich nur die Innenfläche.
11. Der Selbsttest baut seit 4.08 die ganze Oberfläche auf (NeueOberflaeche in GuiSelbsttest.cs, ohne Anzeige, mit
    eigenem Datenordner und abgeschalteter Update-Prüfung). Was der Konstruktor von DiagGui aufruft, muss ohne Windows,
    ohne Netz und ohne Systemordner laufen.
12. Mock in einem It gilt im Pester-Nachbau der Sandbox über das It hinaus (echtes Pester begrenzt ihn): Ein neuer Test
    mit Mock Get-CimInstance lässt in der Sandbox einen Nachbarn bestehen, der sonst an WMI scheitert.
13. Ein selbst gezeichnetes Element nie genau so groß machen wie seine Form: Geglättete Kontur und Fokusrahmen brauchen
    Rand im Element (ToggleSwitch.Rand, bis 4.08 rechts und unten abgeschnitten).
14. Lage aus dem gemessenen Text setzen (GetPreferredSize), nicht aus der Größe eines Felds mit AutoSize: Die stellt
    sich erst beim nächsten Layout ein (Kopf der Modulseiten, Lücke rechts bis 4.08).
15. Ein Stand, der entscheidet, ob eine Arbeit entfallen kann, darf nichts zählen, was diese Arbeit selbst verändert
    und der Start wieder herstellt (Datenpflege und leerer Ordner Laufzeit\<PC>, 4.07 und 4.08).
16. Die Oberfläche nennt keine angenommenen Werte: kein fester freier Platz für ein Ziel, das nicht abgefragt wird,
    kein "ausreichend" ohne Messung (Vorgabe 11 gilt auch für die Seite System-Umzug).

17. Eine Zeile mit Kontrollkästchen je Datensatz in einem nativen Listenfeld meldet ihren Haken beim Einfügen und beim
    Anlegen des Fensters: Wer dort alle Haken zählt, zählt quadratisch (Seite Änderungen bis 4.09). Für lange Listen
    ZeilenListe nehmen und Zustand in eigenen Mengen halten.
18. TextRenderer.DrawText beachtet keine Verschiebung des Graphics-Objekts: Selbst gezeichneter Inhalt in einem Bereich
    mit Bildlauf bekommt die Bildlaufposition als Versatz (DbDetailInhalt), Kindelemente stehen um sie versetzt.
19. Ein Protokoll anderer PCs ist auf diesem PC nicht zurücknehmbar, auf seinem PC aber schon: Der Datenordner wandert
    mit dem Stick. Aufräumen wählt solche Dateien deshalb nie von selbst.
20. Die Sandbox-Fotos brauchen für Seiten mit laufender Live-Ansicht liveRunning = false vor dem Schließen, sonst wartet
    OnClosing vier Minuten auf den Arbeitsprozess.
21. Die erste Abfrage einer WMI-Leistungsklasse (Win32_PerfFormatted*) kann minutenlang hängen, wenn WMI die Zählerliste
    neu aufbaut. Neue Abfragen dieser Art mit Zeitlimit (Muster Get-ThermalZoneData, Get-StorageTempReadings) oder über PDH.
22. Aufrufe in native Treiber (LibreHardwareMonitor, P/Invoke) können eine AccessViolationException auslösen, die ein
    gewöhnliches catch in .NET 4 nicht erreicht: Der Prozess endet mit 0xE0434352. Solche Aufrufe in eine Methode mit
    [HandleProcessCorruptedStateExceptions, SecurityCritical] legen (Muster DiagSensors.SafeUpdate).
23. Tip() bricht lange Hinweise um: Im Selbsttest Hinweistexte mit StartsWith oder Contains prüfen, nicht mit ==.
24. Der Selbsttest startet ohne Skript, die Seite Optimierung hat dann keinen Katalog (chkOptRestore und ihre
    Einträge fehlen). Gemeinsamer Code wie UpdateSummary darf solche Felder nicht voraussetzen (bis 4.13 blieb die
    Fußzeile dort leer).
25. LibreHardwareMonitor nie wieder in einem Aufruf mit allen Gruppen öffnen: Eine hängende Gruppe (PawnIO, SMBus,
    SMART) nimmt sonst alle Werte mit. Neue Gruppen in $script:SensorStufen und DiagSensors.GroupTypes eintragen. Die
    Setter IsXxxEnabled legen eine Gruppe erst an, wenn der Computer offen ist; IsGpuEnabled braucht die CPU-Gruppe.
26. In ListenSeite steuert der eigene Zustand SeitenteilAus das Ausblenden; Spaltenbreiten der Datenbank nur über
    dbSpaltenBreiten (Ausgangswerte) und OrdneDbSpalten ändern, sonst bleiben ausgeblendete Spalten auf 0.
27. Cache-Schlüssel nie aus vollen Pfaden bilden: Der Windows-Ordner heißt je nach PC C:\Windows oder C:\WINDOWS, der
    Stick wechselt den PC (Get-CachedTypeKey nimmt nur Dateinamen in Kleinschreibung).
28. Einen Befehl, den es im Testmodul oder in einem Hilfsmodus nicht gibt, nicht einfach aufrufen und den Fehler fangen:
    Der fehlende Befehl startet die Befehlssuche von PowerShell (Sekunden). Vorher Test-Path function:Name.
29. Die Laufansicht hat ab 4.16 keinen Reiter Sensoren mehr (Befunde, Tests, Leistung, Protokoll; ReiterProtokoll = 3).
    @@SENSLEAD und @@SENSLIM gehen an chartLive, @@SENSDEF/@@SENSVAL/@@SENSBAD an HandleLiveLine; während eines Laufs
    führt nur der Eintrag Sensoren live der Seitenleiste zu einer Seite (laufSensorenOffen), alle anderen zur Laufansicht.
30. Dateien im Datenordner, die überschrieben werden (Einstellungen.json, Geraete.json, Voreinstellungen.json,
    Netzwerk.json), nur mit SchreibeDateiSicher (Oberfläche) bzw. Write-TextFileSafe (Arbeitsprozess) schreiben.
31. Datenbank ab 4.17: Die Kopfzeile eines Geräts ist kein Lauf (DbZeile.Geraet). DbMarkierte und SelectedDbEntry
    liefern nur Läufe; wer das markierte Gerät braucht, nimmt DbMarkiertesGeraet. Ihr E ist der Lauf mit den gezeigten
    Messwerten (Haken, Dashboard), Neu der neueste Lauf (Datum, Verlauf). Markierung über den Neuaufbau mit
    DbMarkSchluessel (Gerät über seinen Schlüssel).
32. Gesamtläufe der Tests laufen ab 4.17 gleichzeitig (bis zu sechs). Ein neuer Fall braucht nur einen Eintrag in
    $global:LaufFaelle; er darf nichts außerhalb seines eigenen Ordners (Wurzel, TEMP, Datenordner) schreiben.
33. Projektdateien nie mit sed -i, head/tail oder cat aus Git Bash umschreiben: Sie werden dabei zu LF ohne CR (Vorgabe
    10). Mit dem Edit-Werkzeug oder in PowerShell mit [IO.File] und UTF-8 mit BOM schreiben, absolute Pfade (die
    aktuelle .NET-Ablage ist nicht der Ordner der PowerShell). In PowerShell keine Hilfsfunktion R nennen (Alias von
    Invoke-History).
34. Ab 4.18 merken sich tests\Hilfen.ps1 Teile, Funktionen und Modulblöcke je Testlauf ($global:MinibenchTest*). Wer in
    einer Testdatei src-Dateien ändert und danach neu lädt, muss diese Zwischenspeicher leeren.
35. Der Selbsttest der Oberfläche läuft unter Testen.ps1 vorab in einem eigenen Prozess (tests\GuiVorab.ps1,
    MINIBENCH_GUI_VORAB). Eine Änderung an GuiSelbsttest.cs während eines Testlaufs wirkt erst im nächsten Lauf.
    Knöpfe einer nicht sichtbaren Seite im Selbsttest über Klick() auslösen, PerformClick wirkt dort nicht.
36. Invoke-External legt Prozesse in eine Prozessgruppe, die nur bei Frist oder Überspringen beendet wird. Ein
    Unterprozess, der die Ausgabe-Pipe offen hält, verlängert ein reguläres Ende um höchstens 30 s und kostet dann die
    Ausgabe.

37. Ergebnisseite ab 4.19: Der Aufbau von Diagnosebericht.txt ist ein Vertrag (Kopf, Doppelstriche, Tabellen; Selbsttest
    Lauf.Textbericht und Gesamtläufe). Neue Warnungen brauchen eine Regel in BefundHilfe.cs, besondere Fälle vor den
    allgemeinen ihres Bereichs; Befunde.Ratschlaege prüft alle Add-Finding-Texte.
38. Auf einer Leinwand nur über Mal schreiben (Mal.Text, Zeile, Absatz). Sie malt in BufferedGraphics: Auf einem Bitmap
    glättet GDI die Schrift gegen Schwarz. TextRenderer beachtet keine Verschiebung des Graphics-Objekts. Trefferflächen über
    l.Treffer mit Hinweis; Texte prüft der Selbsttest über Mal.Mitschrift.
39. Verbrauch.cs und das Verbrauchsmodell in PowerShell müssen gleich rechnen: Änderungen immer an beiden Stellen.
40. Aktionen der Datenbank (Kontextmenü, Entf, F2) gelten der Liste DbListe: neben Ergebnis und Vergleich lvGer, sonst lvDb.
    Neue Aktionen nie fest an lvDb binden.
41. Nach ReloadDb sind alle DbEntry neue Objekte. Wer Läufe behält, ordnet sie über Path neu zu (AktuelleEintraege), nie über
    die Objekte vergleichen.
42. Control.Enter meldet WinForms auch, wenn der Fokus beim Öffnen eines anderen Elements wandert: Für "Klick daneben
    schließt" zusätzlich Control.MouseButtons prüfen. Überlappende Elemente nimmt DrawToBitmap falsch auf; Aufnahmen.cs
    nutzt dafür PrintWindow (Eintrag Geraete:).
43. Knöpfe in Dialogen nie mit b.Width oder b.Height vor dem Einfügen ins Formular platzieren: AutoSize wächst erst danach.
    UI.DialogKnoepfe setzt feste Größen aus der bevorzugten Größe (Selbsttest Dialog.Knoepfe).
44. Ändert ein Resize-Handler die Breite von Elementen in einem Bereich mit Bildlauf, danach PerformLayout aufrufen, sonst
    bleibt eine waagerechte Bildlaufleiste stehen. Eine Leinwand nach dem Ändern der Breite mit Neu() ganz malen.
45. Befundtexte sind ein Vertrag mit BefundHilfe.cs: Wird ein Wortlaut geändert, muss Schluessel alte und neue Fassung gleich
    behandeln (laufWorte), sonst gelten alte Befunde als neu. Ältere Berichte behalten ihren Wortlaut.
46. sed -i aus Git Bash entfernt unter Windows die Wagenrückläufe: Dateien danach auf CRLF prüfen (git ls-files --eol).

## Letzter Commit
Release v4.26 (lokal von Bauen.cmd). Vorgänger: e130803 Release v4.25, 3d8e8ce Vorabversion v4.24. Davor:
Vorabversion v4.24 (lokal von Bauen.cmd). Vorgänger: 5b62cc2 Vorabversion v4.23, e2de32a Vorabversion v4.22, 6bf4ea4 Vorabversion v4.21, 1b333d4 Vorabversion v4.20, ab6b9e9 Vorabversion v4.19, f0d8ef7 Release v4.18. Davor:
Release-Commit v4.18 (lokal von Bauen.cmd, Tag und Übertragung mit Veroeffentlichen.ps1). Vorgänger:
2e81a04 Doku: Befunde 23 bis 26 aus den Läufen vom 07.12.2026 (6600K),
73ce80a Doku: Ideen 28 bis 37 nach der Durchsicht von 4.17,
a25b2d7 Release v4.17: Datenbank je Gerät, Startseite in voller Breite, einheitliche Seiten, schnellere Tests,
30e0e13 Release v4.16: Praxistest 6600K: schnellerer Start, Sensoren live während des Laufs,
e954e22 Release v4.15: Praxistest vom 04.12.2026: Sensoren stufenweise, kein Stillstand vor dem Benchmark, Datenbank aufgeräumt,
640c4f9 Doku: Deck-Zugang über deck.ps1, Ideen 20 bis 27,
8a79ed4 Release v4.14: Was ist neu beim Update, Tasten in der Datenbank, hervorgehobene Kurven,
79709e2 Release v4.13: Praxistest vom 20.11.2026: Sensorfehler im Grafiktreiber beendet den Lauf nicht mehr,
c4a9829 Release v4.12: Praxistest 4.11: kürzere Läufe, PawnIO still, eigener Schritt für Windows.old,
594bd08 Release v4.11: Sicherheit und Rücknahme: Befunde der Gesamtprüfung behoben (nicht veröffentlicht),
05ca12f Release v4.10: Sensoren, Datenbank und Änderungen im Stil der übrigen Seiten, Protokoll aufräumen
