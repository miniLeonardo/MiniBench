# Changelog - Leos Minibench

Alle wesentlichen Änderungen an Leos Minibench werden in diesem Dokument festgehalten.

## v4.26 (02.01.2027)

Der Weg zurück aus älteren Ergebnissen funktioniert, und die Bezeichnungen im Programm sind sachlicher: „Prüfung“ statt „Lauf“, „Exportieren“ statt „Weitergeben“.

### Neu
* **Zurück:** Der Knopf oben links auf der Ergebnisseite führt zur vorher gezeigten Prüfung, in dieselbe Ansicht oder in den Vergleich.

### Geändert
* **Prüfung statt Lauf:** in Oberfläche, Bericht, Dashboard und Konsole. Die Einzelschritte der Diagnose heißen „Prüfpunkte“. Dateinamen (`Lauf_<Datum>_<Uhrzeit>.txt`) und Startparameter bleiben, ältere Ergebnisse lassen sich unverändert lesen.
* **Exportieren statt Weitergeben:** Bericht, Ergebnisdatei und Minibench-Paket.
* **Texte:** Hinweise, Anleitungen und Befunde einheitlich und sachlich.

### Behoben
* **Ergebnisse:** Säulen der Messwerte und Miniverlauf endeten bei der gezeigten Prüfung. Von der ältesten führte kein Weg zurück.
* **Startseite:** Sie nannte jede Änderung umkehrbar. Eingriffe sichert nur der Wiederherstellungspunkt ab.

## v4.25 (31.12.2026)

**Voller Release nach sechs Vorabversionen.** Bericht, Verlauf und Vergleich stehen im Programmfenster. Die Liste nennt auch, was sich seit 4.18, dem letzten vollen Release, geändert hat.

### Neu in 4.25
* **Befunde gebündelt:** Bremst Überhitzung den Prozessor, stehen die dazugehörigen Rückstände als ein Befund mit Ursache und nächsten Schritten da, aufklappbar.
* **Messwerte:** Ein Klick auf eine Zeile zeigt Erläuterung, Vergleichswerte, Rang und die letzten Läufe direkt darunter. Neue Spalte „Platz“.
* **Sensoren:** Die Kurven zeigen, welcher Teil des Benchmarks oder Lasttests gerade lief.
* **Details:** Abschnitte in Gruppen, ein Punkt markiert Abschnitte mit Warnungen.

### Neu seit 4.18
* **Ergebnisse:** alle Geräte und Läufe in einer Liste, daneben Übersicht, Befunde, Messwerte, Sensoren, Energie, Verlauf und Details; ab zwei Haken der Vergleich (bis zu sechs Läufe).
* **Startseite:** Zeichnung der verbauten Teile mit Warnzeichen.
* **Referenz:** auf der Ergebnisseite wählen und festlegen, alle Prozentwerte rechnen sofort um.
* **Eine Datei je Lauf:** `Lauf_<Datum>_<Uhrzeit>.txt` mit Platzhaltern statt Namen und Seriennummern. HTML- und Textbericht entstehen auf Wunsch unter Weitergeben.
* **Arbeitsspeicher und Startzeit:** Modell und Timings je Modul, Startzeit nach BIOS, Windows und Autostart.
* **Start:** Die Oberfläche liegt der exe übersetzt bei, der erste Start einer Version ist rund 4 Sekunden kürzer.

### Behoben
* **Befunde:** Zwei Rückstände desselben Laufwerks hatten abgeschnitten dieselbe Überschrift.
* **Mikroruckler:** Weniger als früher wurden als Verschlechterung gemeldet.
* **Sensoren:** „0 W“ bei nicht lesbarem Leistungssensor.
* **Startparameter -BenchmarkKurz:** brach die Messung des Prozessors ab.
* **Seit 4.18:** Prozessorgrafik auf PCs mit virtueller Anzeige doppelt gemessen, Mikroruckler im Grafikvergleich verkehrt gewertet, abgeschnittenes Startfenster und abgeschnittene Dialoge bei hoher Skalierung.

## v4.24 (31.12.2026), Vorabversion

**Sechste Vorabversion.** Ein Lauf schreibt nur noch eine Datei, die Ergebnisseite und KI gleichermaßen lesen. Der HTML-Bericht entsteht nur auf Wunsch. Die Update-Funktion bietet sie nicht an.

### Neu
* **Laufdatei:** `Lauf_<Datum>_<Uhrzeit>.txt` ersetzt HTML-Bericht, Textbericht, KI-Datei, Anhang.zip und Datenbank.json im Berichtsordner.
* **Bericht auf Knopfdruck:** HTML und Text entstehen unter Ergebnisse, Weitergeben.
* **Import:** Eine einzelne Laufdatei genügt.

### Verbessert
* **Datenschutz:** Platzhalter in der Datei, echte Namen auf der Ergebnisseite.
* **Start:** Die Oberfläche liegt der exe übersetzt bei, der erste Start einer Version ist rund 4 Sekunden kürzer.

### Behoben
* **Benchmark und Lasttest:** Prozessorgrafik lief auf PCs mit virtueller Anzeige doppelt.
* **Diagnose:** XMP-Rat bei verlötetem Speicher, doppeltes „Datenträger:“, Nullzeichen aus Laufwerksnamen.

## v4.23 (31.12.2026), Vorabversion

**Fünfte Vorabversion.** Die Startseite zeigt die verbauten Teile, Start und Ergebnisse haben getrennte Aufgaben, Befunde eines vollständigen Bedientests sind behoben. Die Update-Funktion bietet sie nicht an.

### Neu
* **Start:** Zeichnung des Mainboards mit Prozessor, Arbeitsspeicher, Laufwerken und Grafik, auch ohne Lauf und bei kleinem Fenster.

### Verbessert
* **Start und Ergebnisse getrennt:** Messwerte, Verlauf, Vergleich und Bericht stehen nur noch auf der Seite Ergebnisse.
* **Geräteliste:** Ein Klick zeigt den Lauf mit den Punkten der Zeile; Befunde stammen aus der letzten Diagnose.
* **Wartung und Optimierung:** wachsen mit dem Fenster.

### Behoben
* **Dialoge:** abgeschnittene Knöpfe bei hoher Skalierung.
* **Start:** alte Farben nach dem Farbwechsel, waagerechtes Rollen im kleinsten Fenster.
* **Ergebnisse:** Suche traf Uhrzeiten, Läufe ohne Benchmark waren als Vergleich oder Referenz wählbar.
* **Kleinigkeiten:** Hinweis der Seite Benchmark, Knopf „Als Vorlage speichern“, Prozentangabe bei Energie, Prozessornamen.

## v4.22 (31.12.2026), Vorabversion

**Vierte Vorabversion.** Ergebnis, Datenbank und Vergleich sind eine Seite (Idee 57). Die Update-Funktion bietet sie nicht an.

### Neu
* **Ergebnisse:** links alle Geräte mit ihren Läufen, rechts unverändert die Ergebnisseite; ein Eintrag in der Seitenleiste.
* **Vergleich aus der Liste:** ab zwei Haken steht rechts der Vergleich.
* **Suche:** nach Gerät, Bauteil oder Datum.

### Verbessert
* **Wenig Platz:** Die Liste wird zum Streifen und klappt über der Seite auf.
* **Alle Geräte:** Die bisherige Seite Datenbank bleibt als breite Tabelle erreichbar.

### Behoben
* **Vergleich:** entfernte Läufe blieben stehen, derselbe Lauf ließ sich doppelt aufnehmen.
* **Knopf „Referenz“:** blieb nach einem langen Namen zu breit.

## v4.21 (31.12.2026), Vorabversion

**Dritte Vorabversion.** Die Referenz wird auf der Ergebnisseite gewählt, fehlende Angaben aus dem HTML-Bericht stehen im Fenster, das Startfenster passt bei hoher Skalierung. Die Update-Funktion bietet sie nicht an.

### Neu
* **Referenz wählen und festlegen:** direkt auf der Ergebnisseite; alle Prozentwerte rechnen sofort um.
* **Startzeit:** nach BIOS, Windows und Autostart aufgeschlüsselt, auf der Übersicht und in den Details.
* **Steckbrief:** Gerät, Windows und Messung auf einer Seite.

### Verbessert
* **Messwerte:** Spalte „Typisch“, Tabelle aller Laufwerke, Rang und letzte Läufe je Messwert.
* **Sensoren und Befunde:** Gesamtergebnis des Lasttests, Herstellerseiten per Knopf.

### Behoben
* **Startfenster:** abgeschnittene Texte bei Skalierung ab 150 %.
* **Grafikvergleich:** Mikroruckler zählten verkehrt herum mit und drückten den Prozentwert.

## v4.20 (31.12.2026), Vorabversion

**Zweite Vorabversion.** Was HTML-Bericht und Dashboard zeigen, steht jetzt auch im Hauptfenster (Ideen 55 und 56). Die Update-Funktion bietet sie nicht an.

### Neu
* **Energie:** Stromverbrauchsrechner, Verbrauch je Bauteil, Netzteil, Effizienz und Akku als eigene Ansicht der Ergebnisseite.
* **Vergleich:** Übersicht, Messwerte, Sensoren, Hardware und Befunde für bis zu sechs Läufe; Läufe hinzufügen, entfernen, Basis wechseln.
* **Arbeitsspeicher:** Hersteller, Modell, Latenz laut Teilenummer und Timings aus dem SPD-Chip, im Bericht und im Vergleich.

### Verbessert
* **Übersicht, Befunde, Sensoren, Verlauf, Details:** Kennzahlen, Filter, Höchst- und Mittelwerte, Systemstart als Grafik, Zeitbedarf je Schritt.

### Behoben
* **Verschleiß:** SMART gilt auch in der Oberfläche vor dem Windows-Zähler.
* **Prozessornamen:** ohne „13th Gen“ und ohne den Zusatz „w/ Radeon …“.

## v4.19 (31.12.2026), Vorabversion

**Vorabversion zum Ausprobieren.** Die Update-Funktion bietet sie nicht an; der volle Release folgt mit höherer Nummer (Idee 55).

### Neu
* **Ergebnis im Hauptfenster:** der ganze Bericht eines Laufs in sechs Ansichten (Übersicht, Befunde, Messwerte, Sensoren, Verlauf, Details). Nach einem Lauf öffnet kein Browser mehr.
* **Ältere Läufe:** Jeder Lauf der Datenbank öffnet im Fenster, per Doppelklick in der Datenbank oder über die Auswahl oben auf der Seite. Ohne Textbericht dient die KI-Datei als Quelle.
* **Befunde:** Zeitachse aus den Windows-Protokollen, nächste Schritte je Befund, Vergleich mit dem letzten Lauf davor.
* **Vergleich:** bis zu sechs Läufe nebeneinander im Fenster, das HTML-Dashboard weiter per Knopf.
* **Weitergeben:** HTML-Bericht, Textbericht, KI-Datei oder Paket des gezeigten Laufs speichern.

### Unverändert
* Der HTML-Bericht entsteht weiterhin bei jedem Lauf. Messverfahren, Datenbank und Berichtsformate sind gleich geblieben.

### Bau und Tests
* **Vorabversionen:** Schalter in src\Kern\Version.ps1; Veroeffentlichen.ps1 legt damit ein GitHub-Pre-release an.
* **Aufnahmen aller Seiten** per Skript (tests\Aufnahmen.ps1), hell und dunkel.

## v4.18 (12.12.2026)

Befunde 23 bis 26 aus den Läufen vom 07.12.2026 auf dem PC mit Core i5-6600K und die Deck-Karten aus „Für Claude“ (Ideen 2, 23, 28, 33, 34, 35).

### Behoben
* **Verschleiß der Datenträger:** kein falscher kritischer Befund „Verschleiß 100 %“ mehr, wenn SMART für dasselbe Laufwerk etwas anderes meldet; dann gilt SMART. Unplausible geschriebene Mengen stehen als „Einheit unklar“ da.
* **Zuverlässigkeitszähler in der Diagnose:** Frist von 15 s, und auf einem PC, auf dem sie nicht antworten, bleiben sie aus (wie bei den Sensoren).
* **Einzelkerntakt:** keine falsche Warnung mehr durch Taktwerte, die erst nach dem Ende der Last ankommen; bei normaler Punktzahl nur ein Hinweis.
* **Gerätename:** Ein in der Datenbank geänderter Name gilt auch für künftige Läufe.

### Verbessert
* **Wartung:** „Schnellstart deaktivieren“ ist gesperrt und als „bereits aktiv“ markiert, wenn der Schnellstart schon aus ist.
* **Ergebnisseite:** lange Befunde mit „…“ nach drei Zeilen, voller Text im Hinweis.
* **System-Umzug:** Schnell-Scan im Hintergrund mit Abbrechen.
* **Externe Programme:** Zeitlimit und Überspringen beenden auch Unterprozesse.
* **Tests und Bauen:** Testmodule aus einem Zwischenspeicher; Bauen.cmd übernimmt einen grünen Lauf von Testen.cmd -Gesamtlauf auf demselben Stand.

## v4.17 (07.12.2026)

Rückmeldungen zur Durchsicht aller Seiten nach 4.16 und zur Dauer von Bauen.cmd.

### Verbessert
* **Datenbank:** Die Zeile eines Geräts zeigt das Gerät mit den Messwerten seines neuesten Laufs mit Benchmark und den Befunden seines neuesten Laufs mit Befunden; aufgeklappt stehen alle Läufe darunter. Der Detailbereich zeigt für ein markiertes Gerät Hardware, Läufe und Messwerte mit Datum.
* **Startseite:** nutzt die Fensterbreite; Schnell behebbar ist ohne Befund eine Zeile hoch, die Werkzeuge stehen nebeneinander.
* **Wartung und Optimierung:** Anzahl und Dauer rechts im Kopf, Verweise ohne Unterstreichung, Wiederherstellungspunkt als Schalter. Softwarepakete auf der Seite Tools als Schalter.
* **Texte:** gekürzte Beschreibungen der Windows-Schnellstarter und Sensorwerkzeuge; „Sensoren eingeschränkt“ und „rücknehmbar“ statt „Eingeschränkt“ und „offen“.
* **Tests:** Gesamtläufe gleichzeitig und mit einmal erzeugtem Testskript (121 s statt 371 s).

## v4.16 (07.12.2026)

Rückmeldungen aus Läufen auf dem PC mit Core i5-6600K (langer Start, lange Initialisierung von Benchmark und Lasttest) und Deck-Karte 243.

### Neu
* **Sensoren live während des Laufs:** Die Seitenleiste führt während eines Laufs zur Seite Sensoren live, gefüllt mit den Werten, die der Lauf ohnehin liest (Kennzahlen, Kurven über den ganzen Lauf, Abbruchschwelle, alle Sensoren). Der Reiter Sensoren der Laufansicht entfällt.

### Verbessert
* **Start:** Die übersetzte Oberfläche im Cache gilt auf jedem PC; der Schlüssel hängt nicht mehr an der Schreibweise des Windows-Ordners.
* **Benchmark und Lasttest:** Sensorgruppen, die auf einem PC nicht antworten, bleiben dort 14 Tage aus (Geraete.json, Feld SensorAus). Keine Wartezeit mehr auf Datenträgertemperaturen vor der Last, Akku nur einmal je Lauf, freier Arbeitsspeicher ohne WMI.

### Behoben
* **Datenbank:** Aktionen des Detailbereichs lagen beim ersten Öffnen ohne markierten Lauf übereinander.
* **Einstellungsdateien:** werden über eine Zwischendatei gespeichert; ein gezogener Stick hinterlässt keine leere Datei mehr.
## v4.15 (04.12.2026)

Rückmeldungen aus Läufen auf einem PC mit Core i5-6600K (ASRock Z170, GeForce GTX 1060, frisches Windows 11) und Deck-Karte 239.

### Behoben
* **Sensoren mit PawnIO:** LibreHardwareMonitor öffnet stufenweise (Prozessor, dann jede Gruppe einzeln mit Zeitlimit). Eine Gruppe, die nicht antwortet, bleibt aus; die übrigen Werte laufen weiter. Bisher hing das Öffnen 30 s und lieferte danach gar nichts.
* **Stillstand vor dem Benchmark:** ACPI-Thermalzonen über PDH statt WMI, Zuverlässigkeitszähler der Datenträger im Hintergrund.
* **Einzelkerntakt:** keine falsche Warnung mehr, wenn der Lastthread zwischen den Kernen wandert.
* **PCIe-Anbindung:** wird während des Rendertests gelesen, zweimal, der höhere Wert gilt.
* **Optimierung:** Energiesparen der Netzwerkadapter lässt sich wieder abschalten und zurücknehmen; reservierter Speicher während laufender Updates gilt als übersprungen.

### Verbessert
* **Hintergrundlast:** Gesamtlast und Verursacher aus demselben Messfenster, eigener Prozess und Rest werden genannt.
* **Datenbank:** keine doppelten Hardwareangaben im Namen, Hardwarezeile auch nach einem Lauf ohne Hardwaredaten, Datenordner nur einmal, im kleinen Fenster schmalere Liste ohne Detailbereich.
* **KI-Datei:** nennt die Seite Wartung. **Startprotokoll:** eigene Phase für den Schreibtest im Datenordner.
## v4.14 (24.11.2026)

Sechs Ideen aus der Gesamtprüfung vom 19.11.2026, ausgewählt im Planungsboard.

### Neu
* **Was ist neu beim Update:** Die Rückfrage vor dem Update zeigt den Text des Releases (höchstens 15 Zeilen, mit Bildlauf).
* **Datenbank mit der Tastatur:** Entf entfernt die angehakten oder markierten Läufe (mit Rückfrage), die Leertaste hakt alle markierten Läufe an oder ab.
* **Sensoren live:** Ein Klick auf eine Kennzahl hebt ihre Kurve im Verlauf hervor, ein zweiter Klick nimmt das zurück.

### Verbessert
* **Startknopf:** Läuft im Hintergrund eine Sicherung, eine Installation oder ein Update-Download, nennt die Fußzeile das vorab, Startknopf und Live-Ansicht sind ausgegraut.
* **Import:** Ein Lauf desselben Geräts gilt auch unter anderem Computernamen als schon vorhanden (Gerätekennung und Datum).
* **Veröffentlichen:** prüft zusätzlich das Skript und das in LMB.exe eingebettete Skript gegen Stand.txt.

## v4.13 (21.11.2026)

Rückmeldung aus einem Praxistest auf einem fremden PC (Ryzen 5 5600XT, Radeon RX 9060 XT).

### Behoben
* **Lauf ohne Bericht beim CPU-Benchmark:** Ein Speicherfehler im AMD-Grafiktreiber beim Auslesen der Sensoren (LibreHardwareMonitor, ADL2_Adapter_FrameMetrics_Get) beendete den Arbeitsprozess. Das Gerät wird jetzt für den Rest des Laufs nicht mehr abgefragt, GPU-Werte kommen aus dem Windows-Grafiktreiber, der Lauf geht weiter.
* **Absturzanalyse:** Ein Absturz des Arbeitsprozesses galt als Systemabsturz, wenn Windows später neu gestartet wurde, und der nächste Lauf ließ den CPU-Benchmark aus. Jetzt wird der Prozessabsturz mit Fehlermeldung genannt und nichts ausgelassen.
* **Laufansicht:** nennt einen Absturz des Arbeitsprozesses als solchen.

## v4.12 (19.11.2026)

Rückmeldungen aus dem ersten Praxistest mit 4.11.

### Neu
* **Wartung „Papierkorb, Windows.old und ESD-Dateien löschen“:** eigener Schritt für die drei Kategorien mit dem meisten Platz, nicht vorausgewählt und nicht umkehrbar. Die Datenträgerbereinigung lässt sie weiter aus.

### Verbessert
* **Laufzeit:** Die Wartung übernimmt den DISM-ScanHealth-Zustand der Diagnose desselben Laufs, statt ScanHealth zu wiederholen.
* **PawnIO:** Installation und Entfernung ohne Anzeige und ohne Abbruch durch „Überspringen“, Entfernung nur im Abschluss; ein Rest eines abgebrochenen Laufs wird weiterverwendet statt deinstalliert und neu installiert.

### Behoben
* **Pause vor dem CPU-Benchmark:** Die erste WMI-Abfrage der ACPI-Thermalzonen dauerte auf einem Notebook 102 s. Sie läuft jetzt mit 5 Sekunden Zeitlimit; ohne Antwort oder ohne Zone fragt der Lauf nicht mehr nach.

## v4.11 (19.11.2026)

Fehlerbehebungsversion nach der Gesamtprüfung vom 19.11.2026 (Doku\Pruefung_4.10.md). Keine neuen Funktionen.

### Behoben
* **PawnIO:** wurde auch bei der Wahl „nein“ installiert; jetzt nur mit Zustimmung.
* **Wiederherstellungspunkt:** „Alte Wiederherstellungspunkte löschen“ löschte den Punkt des eigenen Laufs; alte Punkte gehen jetzt vorher, die Nummer zählt nur, wenn der Punkt existiert.
* **Datenträgerbereinigung:** Papierkorb, Windows.old und ESD-Installationsdateien bleiben unangetastet.
* **Computerschutz:** nur eingeschaltet, wenn er aus war, dann mit Protokolleintrag und Gegenbefehl.
* **smartmontools:** Der Deinstaller lief nie (PS-5.1-Falle), das Werkzeug konnte auf fremden PCs bleiben.
* **Import:** Ein .minibench-Paket kann nicht mehr außerhalb von Berichte schreiben oder vorhandene Berichte überschreiben.
* **Werkzeuge der Optimierung:** NVIDIA Profile Inspector 3.0.2.3 und DDU 18.1.5.3 nur mit fester Prüfsumme.
* **Bericht:** Verbrauchsstufen ohne Messwert als „nicht gemessen“, Netzteil-Warnung nur mit eingegebener Nennleistung; „Seit dem letzten Lauf“ ohne falschen Windows-Build, Texte und Referenzname maskiert.
* **Rückgängig:** erneuter Versuch nach Fehlschlag, verzögerter Dienststart, angepasste Energiepläne, selbst angelegte Registry-Schlüssel; Zuordnung der Protokolle über die Gerätekennung.
* **Wartung:** alle Schritte im Änderungsprotokoll, Sicherung der IP-Konfiguration vor dem Netzwerk-Reset, Shader-Caches nur in den Cache-Ordnern des angemeldeten Benutzers.
* **Messung:** Hybrid-Erkennung über echte Kerntypen, frisch abgefragter freier RAM für Lasttest und RAM-Test, Lasttest-Mediane in „Median aktualisieren“.
* **Oberfläche:** Umzug und Installationen sperren Messungen und fragen beim Schließen; Update nur mit Prüfsumme, Download im Hintergrund mit Fortschritt; kein Einfrieren bei Hilfsabläufen; F5 und Strg+Eingabe überall; Laufdauer über einer Stunde.
* **Bau und Release:** Exit-Code der Tests erfasst nicht geladene Testdateien; Veroeffentlichen.ps1 prüft Zweig, Prüfsumme der exe, Tag und Windows-Tests; .gitattributes für Zeilenenden; Archiv ohne Löschen; kein Rechnername in Stand.txt.

## v4.10 (15.11.2026)

### Neu
* **Protokoll aufräumen:** „Aufräumen …“ auf der Seite Änderungen verschiebt erledigte Läufe (älter als 30, 90 oder 180 Tage) und auf Wunsch die Protokolle anderer PCs nach Minibench-Daten\Archiv\Änderungen. Gelöscht wird nichts, aktive Änderungen dieses PCs bleiben immer.
* **Kennzahlen der Sensoren:** sechs Leitwerte mit Min und Max seit dem Start über Verlauf und Sensorliste.
* **Detailbereich der Datenbank:** markierter Lauf mit Punktzahl, gespeichertem Vergleich mit der Referenz, Hardware, Befunden und allen Aktionen.

### Verbessert
* **Seite Änderungen:** zuerst nur dieser PC, gebündelt nach Lauf und Maßnahme, Einzelwerte erst beim Aufklappen, Haken an Lauf und Maßnahme, Band für die Auswahl; „Alle PCs“ nur zur Ansicht.
* **Seite Sensoren live:** Karten für Verlauf, alle Sensoren, Sensorwerkzeuge, Einstellungen (Schalter) und Aufzeichnung im Rahmen der Modulseiten.
* **Seite Datenbank:** Gerät mit Hardware in einer Zeile, ältere Läufe darunter, Band für angehakte Läufe; Sortieren, Doppelklick, F2, Eingabetaste und Kontextmenü wie bisher.
* **Optimierung:** Nach „Rückgängig“ sind zurückgenommene Einstellungen sofort wieder wählbar.
* **Start:** Versionshistorie entsteht erst beim ersten Öffnen der Seite Info und Versionen.

### Behoben
* **Seite Änderungen:** lange Wartezeit beim Öffnen mit vielen Einträgen (eine Zeile mit Kontrollkästchen je Eintrag aller PCs, Neuzählung aller Haken je Zeile).
* **Sensoren:** Die Aufzeichnung endete nach 50.000 Messzeilen ohne Meldung.

## v4.09 (13.11.2026)

### Verbessert
* **Seite Lasttest:** Karte Komponenten mit Zeilen und Schaltern, Dauer und Einstellungen unter ihrer Komponente, rechts Abbruchschwelle und Sensoren, Seitenkopf mit Anzahl und Gesamtdauer.
* **Seite System-Umzug:** Benutzer-Bibliotheken, System und Programme und Zusatzordner als Zeilen mit Schaltern, rechts Zielmedium und Sicherung mit Fortschritt; nach dem Schnell-Scan Ordner und Größe je Bibliothek, Profile und Zusatzordner als Auswahlzeilen.
* **Gemeinsamer Rahmen:** Beide Seiten nutzen DiagGui_Modulseite.cs wie Benchmark und Diagnose, unter 900 px Seitenbreite eine Spalte. Vorlagen, Zeitschätzung, Startparameter und Umfang der Sicherung unverändert.

### Behoben
* **Schalter:** auf allen Seiten rechts und unten leicht abgeschnitten (die Pille füllte ihr Element ganz aus).
* **Datenpflege:** lief bei jedem Start, weil der gespeicherte Stand den leeren Ordner Laufzeit\<PC> mitzählte, den sie selbst entfernt und der Start wieder anlegt.
* **System-Umzug:** erfundene Angaben zum freien Platz (Netzlaufwerk fest 100 GB, ohne Ziel „Ausreichend“), Gesamtgröße 0,0 GB vor dem Schnell-Scan, FAT32-Warnung bei exFAT, Start ohne Auswahl nach einem Scan mit Zusatzordnern.
* **Seitenkopf:** Lücke rechts neben Anzahl und Dauer, wenn der Text kürzer wurde (Benchmark, Diagnose).

## v4.08 (12.11.2026)

### Neu
* **Ergebnis als Seite:** Eintrag „Ergebnis“ in der Seitenleiste unter Start mit der Punktzahl; die Seite bleibt erreichbar, die Fußleiste bleibt sichtbar, die Bewegung läuft nur beim ersten Anzeigen nach einem Lauf.
* **Letzter Lauf aus der Datenbank:** Nach dem Programmstart zeigt „Ergebnis“ den letzten Lauf dieses PCs; Startseite und Seite Benchmark führen dorthin.
* **Zurück zum Ergebnis:** „Referenz ändern“ öffnet die Seite Benchmark mit einem Band, das zurückführt. „Erneut messen“ ersetzt „Zurück“.
* **Datenbank:** Der Lauf speichert den Vergleich mit der Referenz (Name, Prozent je Gruppe) als optionales Feld, Format weiter PC-Diagnose-DB/2. Ältere Läufe zeigen „nicht gespeichert“.
* **Startfenster:** zeigt die Version des geladenen Skripts und nennt die Abweichung, wenn neben LMB.exe ein Skript einer anderen Version liegt.

### Verbessert
* **Seite Benchmark:** Karte Messungen mit Zeilen und Schaltern, Rendertest und Laufwerke unter ihrer Messung, rechts Referenz und letztes Ergebnis, ganze Breite.
* **Seite Diagnose:** Umfang als Auswahl mit drei Feldern, Prüfungen immer sichtbar als Zeilen mit Schalter und Dauer, rechts Ausführung, Zusätze, Zeiträume.
* **Gemeinsamer Rahmen** für beide Seiten (DiagGui_Modulseite.cs), unter 900 px Seitenbreite eine Spalte. Vorlagen, Zeitschätzung und Startparameter unverändert.

### Behoben
* **Ergebnisseite:** Kopfkarte unter Windows unten rund 130 px leer (Bildlaufleiste, Titel abgeschnitten); „Alle Befunde im Bericht“ über statt unter dem Text; zuletzt gewähltes Modul blieb markiert; „100 % =“ nannte den Namen der gespeicherten Referenz nicht.
* **Startprogramm:** Ein zweiter Start von LMB.exe hielt die Dateien einer laufenden Instanz für Reste (Prozessname LMB statt LeosMinibench).

## v4.07 (10.11.2026)

### Neu
* **Akzentfarbe:** in den Einstellungen wählbar (Blau, Türkis, Violett, Pink, Orange, wie Windows), wirkt sofort, in beiden Farbschemata mit geprüftem Kontrast.
* **Ergebnisseite:** Punktzahl zählt hoch, Balken füllen sich, Ringanzeige je Komponente (voller Ring = 100 % der Referenz).
* **Seitenwechsel:** kurze Überblendung; „Animationen“ in den Einstellungen schaltet jede Bewegung ab.

### Verbessert
* **Startzeit:** Hardwareabfrage nur mit den gebrauchten Eigenschaften, Datenpflege nur bei geändertem Datenstand, Datenbank und Änderungsprotokoll gleichzeitig geladen. Die Oberfläche selbst liegt bereits als DLL im Cache und wird nur beim ersten Start einer Version übersetzt.
* **Start.log:** Dauer der Hardwareabfrage und Aufbauzeit je Seite.
* **Quelltext:** eine Datei je Seite der Oberfläche (Teilklasse DiagGui), ohne Änderung am Verhalten.
* **Doku:** Projektstand.md auf Stand, Aufbau, offene Befunde, abgelehnte Vorschläge und Fallstricke gekürzt.

### Behoben
* **Ergebnisseite:** Ein Datenbankeintrag ohne Berichtsordner passte auf jeden Lauf; die Seite konnte Punktzahl und Hardware eines anderen PCs zeigen.

## v4.06 (09.11.2026)

### Behoben
* **Update-Prüfung:** „Jetzt suchen“ fragt immer neu und meldet das Ergebnis; das Ergebnis beim Start gilt höchstens zwei Stunden statt 24. Bis v4.05 fand eine kurz vor dem Release laufende Prüfung einen Tag lang kein Update.
* **Update-Prüfung:** Ausweg über github.com und den Anhang LMB.exe.sha256, wenn die GitHub-API ablehnt (60 Abfragen je Stunde und Netz) oder nicht antwortet; Frist 10 s, Systemproxy mit Anmeldung.
* **Median aktualisieren:** meldete immer „fehlgeschlagen“; jetzt das Ergebnis je Datei mit den einbezogenen Systemen.
* **Referenz:** Der Median aller Systeme überschrieb Referenz.json (eigene Referenz aus der Datenbank) und der Median der Geräteklasse ging der eigenen Referenz vor. Jetzt Referenz_Median.json, eigene Referenz zuerst, alter Median ins Archiv.
* **Median-Referenzen:** nur gemessene Lasttestwerte, keine Ersatzwerte.

### Verbessert
* **Seite Benchmark:** zeigt, welche Referenz gilt, aus welcher Datei und von wann.
* **Veröffentlichen:** Anhang LMB.exe.sha256 am Release.

## v4.05 (09.11.2026)

### Neu
* **Optimierung:** Bereits aktive Einträge stehen auf An und sind gesperrt; Vorlagen ändern sie nicht. Zähler für gewählte und bereits aktive Einträge getrennt.
* **Optimierung im Lauf:** Bereits aktive Einträge werden vor dem Lauf erkannt und übersprungen („bereits aktiv“ im Bericht); ohne offene Einträge kein Wiederherstellungspunkt.
* **Tools:** CPU-Z, GPU-Z (auch mit Versionsnummer im Dateinamen) und MSI Afterburner, erkannt im Tools-Ordner oder als Installation.
* **Softwarepakete:** 28 Programme in sechs Gruppen, Liste als Tabelle (Kern\Softwarepakete.psd1); installierte Programme werden im Hintergrund erkannt und gesperrt.

### Verbessert
* **Tools:** Kompakte Zeilen in zwei Spalten statt hoher Karten in halber Breite; Knöpfe im Seitenkopf; Abschnitt Netzlaufwerk entfällt (steht in den Einstellungen); Texte nennen die Seite Änderungen.

### Behoben
* **Tests:** Drei Fälle des Selbsttests der Oberfläche (Update.Versionsvergleich, Ergebnis.Einordnung, Ergebnis.Laufwerkspillen) fehlten in der Liste von Oberflaeche.Tests.ps1; die Prüfung „jeder Fall wird hier geprüft“ hätte unter Windows angeschlagen.

## v4.04 (08.11.2026)

### Verbessert
* **Benchmark:** Haken „Dieses System als Referenz festlegen“ entfällt; Referenz wird in der Datenbank über Aktionen festgelegt, ein Hinweis auf der Seite nennt den Weg.
* **Veröffentlichen:** Veroeffentlichen.ps1 prüft den Stand, überträgt main und Tag, richtet die GitHub CLI bei Bedarf ein und erstellt das Release in einem Aufruf.
* **Git:** Ordner „Claude outputs“ in .gitignore.

## v4.03 (08.11.2026)

### Behoben
* **Update:** Klick auf das Update öffnete nur ein PowerShell-Fenster, weil der Austausch powershell.exe statt LMB.exe ansprach. Jetzt wird LMB.exe ersetzt, das Skript daneben archiviert, Update.log geschrieben und bei Fehlern die alte Version zurückgelegt.
* **Versionsvergleich:** dezimal (4.03 < 4.1, 3.882 < 3.9) statt System.Version.
* **Grafik:** PCIe-Anbindung unter Last gemessen statt im Leerlauf danach.
* **Sensorkurven:** Legende und Abbruchschwelle überlappen nicht mehr, Abstände skalieren mit der Anzeige.

### Verbessert
* **SMART-Langtest:** wird beendet, wenn das Warten übersprungen wird oder die Datenträgermessung ansteht.
* **Datenbank:** Knöpfe erst bei Markierung; Aktionen mit Berichtsordner öffnen und Lauf löschen.
* **Ergebnisseite:** Verweis „Referenz ändern“; Referenz auf der Seite Benchmark direkt unter den Messungen.
* **Lauf:** Kopfzeile „Aufräumen“ beim Beenden der Sensoren und Entfernen vorübergehender Treiber.
* **Veröffentlichen:** Veroeffentlichen.ps1 erstellt das GitHub-Release mit LMB.exe und Prüfsumme.

## v4.02 (08.11.2026)

### Behoben
* **PawnIO:** Treiber wird am Ende des Laufs wieder entfernt; kein Fehlerfenster „Unknown argument: /VERYSILENT“ mehr (Rückgabecode 87 seit v3.84).
* **Laufwerke:** Medientyp „Unspecified“ wird über Name und Zugriffszeit als SSD oder Festplatte eingeordnet; Index und Referenzvergleich wieder vorhanden.
* **Hintergrundlast:** Verursacher nach aktueller CPU-Last statt gesammelter CPU-Zeit, ohne die eigene PowerShell.
* **Netzwerk:** Ohne DNS-Server eine Warnung statt vier.
* **Protokoll:** Abschnittszeilen nicht mehr doppelt.
* **Texte:** Einzahl bei „1 Bedrohungserkennung“ und „1 Funktionsupdate“; Autostart-Verzögerer ohne Wiederholungen und leere Klammern.

### Verbessert
* **Ergebnisseite:** Einordnung gegenüber dem Referenz-PC statt Wertung als Durchschnitt, Name der Referenz, „nicht gemessen“ für fehlende Gruppen, eine Pille je Laufwerk.
* **Einstellungen:** eine Seite mit drei Gruppen statt sechs Reitern.
* **Optimierung:** Zustand wird im Hintergrund gelesen, Knopf „Zustand prüfen“ entfällt.
* **Datenträgermessung:** Hinweis, wenn der SMART-Langtest noch läuft.

## v4.01 (07.11.2026)

### Verbessert
* **Ergebnisseite:** Urteil aus den Befunden, die fünf wichtigsten Befunde, Leistung je Gruppe gegenüber der Referenz mit Einordnung, Kacheln mit einem Hauptwert statt drei Zahlen.
* **Einstellungen:** Bereiche links, Optionen rechts in einer Karte wie auf den übrigen Seiten; dunkle Titelleiste der Dialoge im Dunkelschema.
* **Fußleiste:** Ablauf-Vorlagen Schnellcheck, Standard, Komplett und Alles abwählen; Ablage, Anonymisierung und 1-Fenstermodus nur noch in den Einstellungen; auf Werkzeugseiten nur Ablaufzeile und Startknopf.
* **Modulwahl:** nur über den Haken in der Seitenleiste; Hinweisband „In den Ablauf aufnehmen“ auf nicht angehakten Modulseiten statt des Schalters „beim Start ausführen“.
* **Optimierung und Wartung:** Kurztitel und Symbole der Kategorien aus Katalog und Vertrag; Etikett Ändern nicht mehr in jeder Zeile.
* **Datenbank:** ohne Suchfeld, kürzere Einleitung, Knopf Aufräumen, Spalte Grafiktest.
* **Ergebnisse:** erscheinen immer im Programmfenster, Option 1-Fenstermodus entfällt.
* **Startzeit:** Einstellungszeilen ohne vorzeitiges Fensterhandle und mit gemeinsamen Schriften, Laufwerksabfrage über MSFT_PhysicalDisk, Datenpflege parallel zur Hardwareabfrage, Zeilen der Optimierung erst bei Bedarf; zusätzliche Phasen in Start.log.

### Behoben
* **Umlaute:** Doppelkodierungen in Einstellungen, Optimierung, Datenbank und Doku.
* **Einstellungen:** Schließen-Knopf abgeschnitten.
* **Skalierung 125 und 150 %:** doppelt skalierte Schrift in selbst gezeichneten Elementen.
* **Ergebnisseite:** feste Texte für DPC, Timer, ReBAR und Netzwerk unabhängig von der Messung.
* **Farbschema:** helle Ecken an Einstellungszeilen und Kategorien nach Umschalten auf Dunkel.
* **Kategorien:** „&“ erschien als Unterstrich.

## v4.0 (05.11.2026)

### Neu
* **Globales Einstellungs-Menü:** Zentraler Zahnrad-Knopf in der Kopfzeile bündelt alle übergeordneten Konfigurationen (Farbschema, Startseiten-Option, 1-Fenstermodus, Datenschutz/Anonymisierung, Pfade & Netzlaufwerk, automatische Updates sowie Über/Danksagungen); die Fußleiste ist damit auf das Wesentliche entschlackt.
* **Kurztitel & Icons für Kategorien:** Kategorielisten in Wartung und Optimierung verwenden prägnante Kurztitel und eigene Icons aus den Modulverträgen, um Textüberläufe in der Spalte zu verhindern.
* **Datenbank-Suche & dynamische Spalten:** Sofortige Filterung nach Systemname, CPU oder GPU über die neue Suchleiste; dynamische Spaltenbreiten nutzen den Fensterplatz optimal aus.
* **Tastatursteuerung:** F5 aktualisiert die Datenbank, Strg+F fokussiert das Suchfeld, Strg+Enter startet den Ablauf.
* **Barrierefreiheit:** Screenreader-Unterstützung (AccessibleRole, AccessibleName) und konsistente Tooltips auf allen interaktiven Steuerelemente.

### Verbessert
* **Einheitlicher Zeilenbaustein (SettingRow):** Dynamische Höhenanpassung beseitigt abgeschnittene Zeilentexte in Wartung und Optimierung. Festes Spaltenraster ([Zustand] → [Risiko] → [Neustart] → [Schalter]) schließt Überlappungen von Badges und Titeln verlässlich aus.
* **Entflechtung der Datenbank-Aktionen:** Checkboxen steuern ausschließlich den Mehrfachvergleich im Dashboard; Zeilen-Markierung steuert Einzelaktionen (Bericht öffnen, Verlauf, Referenz, Name ändern, Exportieren).
* **Glossar & Sprache:** Sämtliche Benutzeroberflächen-Texte wurden einheitlich auf die verbindlichen Fachbegriffe (Lauf, System, Modul, Aufgabe, Einstellung, Vorlage, Ablauf) umgestellt und von Entwicklersprache bereinigt.
* **Modul-Auswahl:** Schalter „beim Start ausführen“ entfällt zugunsten der Navigation; ein informatives Hinweispaneel („In den Ablauf aufnehmen“) weist auf konfigurierte, aber abgewählte Module hin.

### Behoben
* **Dezimaler Versionsvergleich:** Korrekte numerische Auswertung (`UI.VersionNumber`) verhindert Fehlalarme bei Versionsprüfungen (z. B. 3.882 < 3.91 < 4.0).
* **Benchmark-Zeilen in der Datenbank:** Einträge mit gültigem Gesamtergebnis werden niemals mehr fälschlich als benchmarklos ausgegraut dargestellt.

## v3.91 (31.10.2026)

### Verbessert
* **Ergebnis-Dashboard:** Kachel-Mindesthöhe auf 132 px vergrößert und Tabellenlayout auf zweispaltig mit automatischer Beschriftungsbreite und rechtsbündigen Werten umgestellt; verhindert jegliches Abschneiden von Messwerten und Befundtexten.
* **Klassifizierung entfernt:** Die subjektive Einstufung ('High-End: auch anspruchsvolle Spiele ...') wurde unter dem Gesamtergebnis entfernt; der Score steht nun sauber und ungestört im Zentrum.
* **Schlankes Master-Detail-Layout:** Zeilenhöhe auf den Seiten Optimierung und Wartung auf 42–52 px gestrafft; technische Registry-Pfade und Hintergrunddetails wurden in Tooltips ausgelagert.
* **Layout-Reihenfolge:** Kategoriewahl und Einstellungskarte stehen ab sofort ganz oben auf den Seiten Optimierung und Wartung; Voreinstellungen, Werkzeug-Aktionen und Systemwiederherstellungspunkt befinden sich aufgeräumt am Fuß der Seite.
* **Zeichensatz-Korrektur:** Sämtliche UTF-8-Darstellungsfehler (Mojibake wie 'prüfen', 'Speichern …') in Fußleiste, Einstellungsseiten und Dashboard-Grafiken wurden behoben.

## v3.9 (31.10.2026)

### Neu
* **Master-Detail-Layout für Optimierung & Wartung:** Zweispaltige Benutzerführung (Kategoriewähler links, Detailkarte rechts) löst verschachtelte Akkordeons ab; dynamische Zähler-Badges zeigen für jede Kategorie sofort die Anzahl gewählter Einstellungen an (z. B. 4/9).
* **Interaktive Schalter (ToggleSwitch):** Moderner Schalter mit Pillenform, weichem Anti-Aliasing und klarer Statusanzeige ersetzt veraltete WinForms-Checkboxen.
* **Optionaler 1-Fenstermodus & In-App Dashboard:** Diagnose- und Benchmark-Ergebnisse können direkt im Programmfenster über ein natives Dashboard mit großer Gesamtwertung, Hardware-Steckbrief und 2x3 Kacheln betrachtet werden; ein Schalter in der Fußleiste steuert den Modus.
* **Persistente Menüleiste:** Die linke Hauptnavigation bleibt auch während aktiver Durchläufe sichtbar; der aktive Arbeitsschritt wird mit einem cyanfarbenen Aktivitätsindikator hervorgehoben.
* **Moderne Schnellwahl-Pills:** Die ComboBox für Voreinstellungen wurde durch intuitive Pill-Buttons ([Minimal], [Leos Empfehlung], [Erweitert], [Auswahl aufheben]) und dynamische Profil-Pills mit [x]-Löschfunktion abgelöst.
* **Kein automatisches Browser-Popup bei Systempflege:** Reine Wartungs- oder Optimierungsdurchläufe öffnen nach Abschluss keinen Webbrowser mehr, sondern zeigen angewendete Tweaks direkt im Fenster an.

### Behoben
* **Resizable BAR / SAM-Erkennung auf AMD Radeon RX 6800:** Durch die Auswertung physischer PnP-Hardwareressourcen (pnputil) und 64-Bit-BAR1-Adressräume wird ReBAR/SAM nun zuverlässig als aktiv erkannt und mit der korrekten Größe (z. B. 16.384 MB) ausgewiesen, anstelle einer fehlerhaften Inaktivitätswarnung.

## v3.882 (29.10.2026)

### Neu
* **Bearbeitung zusammengefasster Systemnamen:** Das Umbenennen von Rechnern mit mehreren Läufen über 'Name ändern ...' (oder Taste F2) aktualisiert alle Läufe des jeweiligen Systems in einem Durchgang. Eigene Gerätenamen werden in Spalte 1 (System) sowohl im eingeklappten Zustand ('▶ Name (Anzahl)') als auch im aufgeklappten Master-Kopf bevorzugt vor dem technischen NetBIOS-/Computernamen dargestellt.
* **Schnelltaste F2 in Datenbankansicht:** Drücken von F2 bei ausgewähltem System oder Einzellauf öffnet sofort den Umbenennen-Dialog.

### Verbessert
* **Startseiten-Layout & Verlauf-Schaltfläche:** Die Spaltenaufteilung im 2x2-Grid wurde auf 55 % (links) und 45 % (rechts) optimiert. Der Tastenbereich der Kachel 'Letzter Lauf' skaliert per AutoSize exakt auf den Platzbedarf der drei Schaltflächen ('Bericht öffnen', 'Dashboard', 'Verlauf'), während das Befund-Label den verbleibenden rechten Bereich per DockStyle.Fill einnimmt. Die Schaltfläche 'Verlauf' wird auf allen DPI-Skalierungsstufen vollständig und unbeschnitten dargestellt.

## v3.881 (29.10.2026)

### Neu
* **Vollständige Systemdaten im eingeklappten Zustand:** Abkehr von nativen Win32-Gruppenköpfen (LVGS_COLLAPSED), die unter Windows alle Spalten 2–10 leerten. Eingeklappte Rechner erscheinen als vollwertige Master-Zeilen mit den Daten des neuesten Laufs in allen Spalten (Datum, Gesamt, CPU, GPU, RAM, CPU Mehrkern, RAM Lesen, GPU-Leistung, Befunde).
* **Überlaufschutz in Spalte 1 (System):** Kompaktes Format „▶ Name (Anzahl)“ bzw. „  Name“ (12–18 Zeichen) passt ohne Textabschneiden in die 135 px Spaltenbreite. Das Messdatum wird strikt in Spalte 2 ausgewiesen.
* **Sofortige Interaktion & aktive Fußleisten-Aktionen:** Eingeklappte Rechnerzeilen sind vollwertige Tabellenelemente mit Tag = neuester Lauf. Ein Klick aktiviert unverzüglich alle Aktionsknöpfe („Bericht öffnen“, „Verlauf“, „Im Dashboard vergleichen“, „Als Referenz“); Doppelklick öffnet direkt den HTML-Bericht.
* **Intuitive Aufklapp-Mechanik:** Klick auf das Pfeilsymbol „▶“ oder Doppelklick klappt das System auf („▼ Name (Anzahl)“) und listet alle Einzelläufe eingerückt („    “ + DisplayName) mit ihren spezifischen Messdaten auf. Toolbar-Knopf btnToggleGroups („Alle aufklappen“ / „Alle einklappen“), Kontextmenü und Pfeiltasten (Rechts/Links) schalten synchron um.

### Verbessert
* **Startseiten-Kachelrahmen & Layout-Padding:** Umrandungen aller vier Hauptkacheln („Letzter Lauf“, „Aufgaben“, „Schnell behebbar“, „Werkzeuge“) werden mit 1-px-Anti-Aliasing-Sicherheitsabstand und PenAlignment.Inset gezeichnet, wodurch kein Rahmen mehr beschnitten wird. Margins im 2x2-Grid harmonisiert und unterer Innenabstand des Hauptcontainers vergrößert, um bündigen Abstand zur Fußleiste zu garantieren.
* **Farbschema- und Kontrastsicherheit:** Sämtliche Tabellenzellen nutzen UI.Text und UI.SubText mit mindestens 7:1-Kontrast zum Hintergrund im Dark Mode; die Pfeilsymbole „▶“ und „▼“ sind in Hell- und Dunkelmodus kontrastreich sichtbar.

## v3.88 (29.10.2026)

### Neu
* **Einklappbare Gerätegruppen in der Datenbank:** Native Win32-Unterstützung (LVGS_COLLAPSIBLE) mit Windows-Chevrons für lvDb. Systeme mit mehreren Läufen und Referenzsysteme starten standardmäßig kompakt eingeklappt; neue Toolbar- und Kontextmenü-Aktionen „Alle aufklappen / Alle einklappen“ ermöglichen schnelles Umschalten zwischen kompakter Geräteübersicht und voller Laufshistorie.
* **Dark-Mode-Kontrast für Gruppenköpfe:** Die Gruppenüberschriften der Datenbank-ListView werden im Dark Mode mit hohem Kontrast (>= 7:1) in Akzentfarbe (UI.Accent / #4CC2FF) und Textweiß (UI.Text) gezeichnet. Dadurch wird das unlesbare Dunkelblau (#005599) des Windows-Aero-Themes auf dunklem Grund eliminiert.
* **Startseiten-Layout der Kachel „Letzter Lauf“:** Die Zeile der Schnellaktionen wurde gegen Textumbruch gehärtet. Der Befundstatus (lblBef, z. B. Befunde: 0 / 2 / 7) erhält eine gesicherte Mindestbreite und bricht niemals mehrzeilig oder zeichenweise um. Die Schaltfläche „Im Dashboard vergleichen“ wurde auf „Dashboard“ gekürzt und alle Buttons kompakt ausgerichtet.
* **Robuste Grafikkarten-Erkennung:** Kopf-Steckbrief und Systemübersicht filtern virtuelle Display-Treiber (Virtual Desktop Monitor, Parsec, spacedesk, IddSampleDriver, Remote Desktop) aus und bevorzugen automatisch reale dedizierte Grafikkarten (dGPU, z. B. Radeon RX 6800) bzw. reale Hardware-Beschleuniger vor virtuellen Adaptern.
* **Benchmark-Stabilität & Hintergrundlast:** Der Mehrkern-Skalierungsbefund stuft Leistungsabfälle bei erkannter Grundlast (> 15 % CPU oder aktive Hintergrunddienste) sachlich als INFO statt als Warnung ein.
* **Zeichensatz- und Mojibake-Bereinigung:** Beseitigung sämtlicher doppelter UTF-8-Kodierungen in HTML-Berichten (Add-BenchResult: Läufen, rüheren Läufen), Systemvergleichs-Bausteinen und Dashboard-Diagrammen. Robuste Unicode-Escape-Sequenzen für KPI-Delta-Pfeile (↑, ↓, →).

## v3.87 (2026-10-29)

### Neu
* **ListViewGroup-Gruppierung in der Datenbank:** Die Datenbank-ListView (lvDb) gruppiert alle Läufe automatisch nach Geräten (ListViewGroup) über die Hardware-Signatur (Geraet.Id) oder den Computernamen. Gruppenköpfe zeigen Gerätename, Anzahl der Läufe und das Datum des jüngsten Laufs (z. B. TORRENT  •  4 Läufe  •  zuletzt 29.10.2026). Alle Referenzsysteme werden am Ende in einer geschlossenen Gruppe gebündelt. Spaltensortierung sortiert innerhalb der Gruppen; voller Kontrast im Hell- und Dunkelmodus.
* **Verlauf-Aktionen in Datenbank & Startseite:** Neue Schaltfläche „Verlauf“ und Kontextmenüeintrag „Geräte-Verlauf im Dashboard öffnen“ in der Datenbankansicht öffnen das Dashboard direkt im Verlaufsmodus für das markierte Gerät. Kachel „Letzter Lauf“ auf der Startseite bietet direkten Zugriff auf den Verlauf und zeigt farbige Trend-Pfeile (↑ +X %, ↓ -X %) für die vier Kern-KPIs (Gesamt, CPU Mehrkern, RAM Lesen, Grafik) gegen den direkten Vorläufer desselben Rechners.
* **Interaktiver Verlaufsmodus im Dashboard:** Timeline-Vergleich aller chronologischen Läufe eines PCs (Aufruf via -DashboardModus Verlauf oder ?mode=history). Spalten von links (ältester Lauf) nach rechts (neuester Lauf) mit relativen Delta-Badges zum vorherigen Lauf. Zeile „Geändert (Inventar)“ listet Modifikationen an BIOS, Grafiktreiber, Windows-Build und RAM-Takt übersichtlich auf. Zeitreihen-Liniendiagramme für Gesamtpunktzahl, CPU ST/MT, Grafik-FPS, SSD 4K, SSD- und Akku-Verschleiß sowie Höchsttemperaturen (mit striktem Vergleichbarkeitsfilter). Einzellauf-Faktenhinweis informiert sachlich, wenn noch keine Vergleichsläufe vorliegen.
* **Neuer Berichtsabschnitt „Seit dem letzten Lauf“:** Kompakte Gegenüberstellung der Kernmesswerte und erkannten Hardware-/Systemänderungen zum vorigen Lauf im HTML-Diagnosebericht vor dem Benchmark sowie strukturierter Export in die anonymisierte KI-Zusammenfassung (KI-Datei.ps1).
* **Strikte 3-Läufe-Regel für Trend-Befunde:** Warnbefunde zu schleichender Leistungsverschlechterung oder steigenden CPU-Temperaturen unter gleicher Last werden erst ab mindestens drei vorliegenden Läufen erzeugt, wenn der Temperaturanstieg die statistische Messstreuung signifikant übersteigt (> doppelte Standardabweichung und mindestens 8 K).
* **Lineare SSD-Verschleiß-Hochrechnung:** Prognose der Restlebensdauer basierend auf SMART-Verschleißwerten (Percentage Used / TBW) und dem Zeitabstand zwischen den Läufen, transparent ausgewiesen als geschätzte Hochrechnung des bisherigen Schreibaufkommens.
## v3.86 (29.10.2026)

### Neu
* **Asynchrone Update-Prüfung & Self-Replace:** Automatische, lautlose GitHub-Versionsprüfung im Hintergrund mit 24-Stunden-Cache; dezente Badge-Anzeige in der Kopfzeile und Update-Kachel auf der Startseite. Vollautomatischer Download von LMB.exe nach Minibench-Daten\Update\, SHA-256-Prüfsummenvalidierung und sicherer Dateiaustausch bei Programmende über Update.cmd inklusive automatischer Archivierung der Vorgängerversion nach Minibench-Daten\Archiv\v<alteVersion>\.
* **Offizielle Grafiktreiber-Links & Laptop-Hinweis:** Direkte Verlinkung der offiziellen Download-Seiten von NVIDIA, AMD und Intel in Bericht und Benutzeroberfläche; dedizierte Kachel unter „Schnell behebbar“ mit Button „Treiber laden“ bei Treibern älter als 18 Monate. Auf Notebooks weist ein deutlicher Hinweis darauf hin, für Hybridgrafik vorrangig die Treiberseite des Notebook-Herstellers zu nutzen.
* **Resizable BAR / Smart Access Memory Erkennung:** Hardwareseitige Erkennung für NVIDIA (BAR1-Speichergröße via nvidia-smi) sowie AMD und Intel (64-Bit PCI-Speicherfenster über 256 MB) inklusive Validierung der Hardware-Plattformunterstützung (RTX 3000+, RX 6000+, Arc / Ryzen 3000+, Intel 10th Gen+). Bei inaktivem ReBAR erscheint eine sachliche Warnung samt interaktivem 3-Schritte-BIOS-Leitfaden.
* **System-Umzug mit WLAN-Profilen:** Lautlose Sicherung aller WLAN-Verbindungsprofile per netsh wlan. Klartext-Export von Netzwerkschlüsseln (key=clear) erfolgt strikt nur nach expliziter Bestätigung eines modalen Sicherheitsdialogs. Vollautomatischer, lautloser Import bei der Wiederherstellung auf dem Neugerät.
* **Geprüfte Sicherung & Trockenlauf für Umzug:** Verifizierter Kopiervorgang durch abschließenden Robocopy-Differenzabgleich (/L) und SHA-256-Stichprobenprüfung für ca. 20 Dateien je Bibliothek mit Prüfprotokoll (Pruefprotokoll.txt). Interaktiver Trockenlauf in Wiederherstellen.cmd [1] und Wiederherstellen.ps1 (-Trockenlauf) zeigt alle geplanten Importe tabellarisch an, ohne Dateien oder Registry-Einträge anzurühren.

### Verbessert
* **Gesamtläufe in Bauen.cmd integriert:** Die Testfälle in tests\Lauf.Tests.ps1 wurden aktualisiert (veraltetes -BenchmarkKurz restlos bereinigt, neue Integrationsfälle für Wartung, Diagnose und System-Umzug ergänzt) und verbindlich in Bauen.cmd eingebunden. Die Zahl der Test-Skips sank drastisch von 99 auf 4, die Ausführungszeit der Gesamtläufe wird in Stand.txt protokolliert.
## v3.85 (29.10.2026)

### Neu
* **High-End-Referenzsystem RTX 5080 & Desktop-Median:** Integration des High-End-Referenzsystems mit AMD Ryzen 7 9800X3D und NVIDIA GeForce RTX 5080 (Desktop_HighEnd.json). Das bisherige RX 6800-System bleibt als Desktop_HighEnd_RX6800.json in der Datenbank und Referenzauswahl erhalten. Der Desktop-Median (Referenz_Desktop.json) wurde über alle 4 Referenzsysteme neu berechnet und autark in das Skript eingebettet.

### Verbessert
* **UI-Standards & Ablauf-Optimierung:** Die Abschluss-Schaltfläche in der Laufansicht wurde von „Neuer Lauf“ in „Zurück“ umbenannt mit passendem Hinweis zur Rückkehr zur Startseite. Parallele lesende Prüfungen (chkFast) sind für zeitsparende Durchläufe auf Mehrkern-CPUs standardmäßig aktiviert. Der Grafikstresstest (chkLGpu) ist im Lasttest-Modul sowie in den Standardaufgaben „PC durchchecken“ und „Stabilität prüfen“ standardmäßig vorausgewählt.
* **Saubere Trennung von Diagnosebericht & internem Protokoll:** Technische Prüfsummenabweichungen oder fehlende optionale Sensortreiber werden ausschließlich im internen Ausführungsprotokoll (Start.log) erfasst und überfluten den kundenorientierten Diagnosebericht nicht mehr mit irreführenden [WARNUNG]-Meldungen.

### Behoben
* **Sensor-Manifest Selbstreparatur:** Fehlalarme durch leere SHA-256-Prüfsummen ("") im Manifest Tools.json für LibreHardwareMonitor und PawnIO behoben. Register-PinnedSensorTools und Get-VerifiedTool reparieren fehlerhafte oder leere Manifest-Einträge bei übereinstimmendem Datei-Hash lautlos zur Laufzeit.
* **Lautloser Smartctl-Lifecycle:** NSIS-Deinstallationsfenster von smartmontools während des Programmlaufs dauerhaft unterdrückt. Eine im Ordner Minibench-Daten\Tools\smartmontools\bin\ vorhandene smartctl.exe wird direkt verwendet, ohne winget aufzurufen. Erforderliche Deinstallationen finden ausschließlich am Gesamtlaufende in Abschluss.ps1 mit striktem Silent-Schalter (/S) statt.
## v3.84 (28.10.2026)

### Neu
* **Granulare Bibliotheks-Auswahl beim System-Umzug:** Individuelle Checkboxen für alle Standardbibliotheken (Desktop, Dokumente, Downloads, Bilder, Musik, Videos) mit Schnellauswahl (Alle / Keine). Der Downloads-Ordner ist standardmäßig abgewählt, um unnötige Datenberge bei Neuinstallationen zu vermeiden.
* **Echte Größenmessung im Schnell-Scan:** Vollständiger Verzicht auf statische 2-GB-Pauschalen. Beim Klick auf Schnell-Scan durchführen werden die exakten Ordnergrößen aller Bibliotheken und erkannten C:\*-Zusatzordner gemessen und dynamisch in den Checkbox-Beschriftungen sowie der Speicherplatzkalkulation angezeigt.

### Verbessert
* **GitHub-Härtung & Account-Schutz:** Striktes Verbot und vollständige .gitignore-Absicherung gegen das Einchecken von Binärarchiven (*.zip, *.7z, *.tar, *.rar), ausführbaren Dateien (*.exe, *.dll, *.sys) oder Treibern zur dauerhaften Vermeidung automatisierter GitHub-Sperren.
* **Text- & Oberflächen-Feinschliff:** Fußleisten-Option präzise und kompakt in Personenbezogene Daten entfernen umbenannt; dynamisches Layout der Fußleiste angepasst.
* **Versionsseite mit Stichpunkten:** Alle Versionseinträge auf der Seite Info und Versionen von Fließtext auf übersichtliche, lesbare Aufzählungspunkte (•) umgestellt und Zwischenabstände für schnelle Erfassbarkeit optimiert.

### Behoben
* **Lautloser Sensoren-Lifecycle:** Beseitigung störender Deinstallationsfenster von PawnIO während Prüfläufen oder beim Modulwechsel. Der Treiber bleibt während aller gewählten Schritte im Speicher und wird erst am Gesamtlaufende mit umfassenden Silent-Parametern (/VERYSILENT /SUPPRESSMSGBOXES /NORESTART /S -uninstall -silent) freigegeben; Deinstallationsstatus wird sachlich protokolliert statt blockierende Fehlerfenster zu öffnen.
* **Beseitigung von Encoding-Fehlern (Mojibake):** Historische Zeichensatzfehler in Versionen.cs restlos bereinigt und Datei als sauberes UTF-8 mit BOM gespeichert.

## v3.83 (23.10.2026)

### Neu
* **Manueller Schnell-Scan per Knopfdruck:** Der Vorab-Scan zur Erkennung vorhandener Bibliotheken, Profile und Ordner wird nicht mehr automatisch beim Betreten der Seite ausgeführt, sondern startet gezielt über die Schaltfläche `Schnell-Scan durchführen` im Sicherungsumfang.

### Verbessert
* **Kartenlayout im Lasttest-Stil:** Vereinheitlichung aller drei Umzug-Gruppen auf das `Card(content)`-Muster mit abgerundetem `CardPanel`, konsistenten Außen- und Innenabständen sowie bündigen Rahmenlinien ohne Abschneiden oder Versatz auf allen DPI-Skalierungen.

### Behoben
* **Beseitigung von Zeichensatzfehlern (Mojibake):** Durch Umstellung aller Texte und Beschriftungen der Umzugsseite auf Unicode-Escape-Sequenzen in C# wurden fehlerhafte Umlaute und Sonderzeichen restlos beseitigt.

## v3.82 (23.10.2026)

### Neu
* **Kategorisierter Schnell-Scan vor der Sicherung:** Schneller, speicherschonender Vorab-Scan zur automatischen Erkennung vorhandener Standardbibliotheken, Desktop-Layout-Eigenschaften, des Winget-Paketmanagers und installierter Anwendungsprofile (Webbrowser, Thunderbird, Entwicklungsumgebungen, Hilfswerkzeuge, Windows Terminal) mit sofortiger Anzeige von Erkennungsstatus und Anzahl.
* **Echtzeit-Protokollfenster (Live-Log):** Durchlaufendes Protokollfenster (`txtUmzugLog`) im Statusbereich der Benutzeroberfläche zeigt jeden Schritt, kopierte Dateien, Verzeichnisse und Rückmeldungen des Sicherungsprozesses in Echtzeit mit Zeitstempeln an.

### Verbessert
* **Kartenlayout & Rahmen-Bündigkeit:** Alle Kartenpanel der Umzug-Seite auf einheitliche Gruppenbreite (`grpW`) und bündige Innenabstände skaliert; Textumbrüche für alle Labels und Beschreibungen verhindern das Überlappen oder Abschneiden von Rahmenlinien.
* **Prozessablauf & Skriptarchitektur:** Einordnung von `Module\Umzug\Ablauf.ps1` vor `Ablauf\Start.ps1` im Bauplan garantiert, dass der Umzug-Hilfsmodus vor der Diagnose-Initialisierung startet und nach der Sicherung unmittelbar beendet wird.

### Behoben
* **Behebung von 15-minütiger Verzögerung & Hänger:** Beseitigung eines Programmablauf-Fehlers, durch den im Umzug-Hilfsmodus unbeabsichtigt die vollständige Systemdiagnose ausgeführt wurde; der Sicherungslauf (z. B. Desktop-Layout) schließt nun in wenigen Sekunden ab.
* **UAC-Berechtigungsabfrage:** Hilfsmodus `-Umzug` in `Adminrechte.ps1` aufgenommen, um unsichtbare UAC-Erhöhungsversuche im nicht-privilegierten Kindprozess zu verhindern.
* **Arbeitsspeicher-Spitzen beseitigt:** Entfernung synchroner rekursiver Dateizählungen (`EnumerateFiles("*", AllDirectories)`) beim Öffnen der Seite; Reduzierung des RAM-Verbrauchs auf ein Minimum.
* **Zeitbegrenzung für externe Aufrufe:** Externe Werkzeug-Aufrufe (`winget export`, `reg.exe export`) mit festen Timeouts (60s bzw. 15s) und Prozess-Terminierung gegen Hänger abgesichert.

## v3.81 (23.10.2026)

### Neu
* **Profile & Konfigurationen (Configs):** Erweiterung der selektiven Konfigurationssicherung um Webbrowser (Edge, Chrome, Brave, Firefox, Opera, Opera GX, Vivaldi), E-Mail (Thunderbird), Entwickler-Tools und Editoren (VS Code, Cursor, Notepad++, Git-Config, PowerShell-Profile), Hilfswerkzeuge (FileZilla, WinSCP, PuTTY-Sessions) sowie Windows Terminal inklusive 1-Klick-Restore im Wiederherstellungsskript.
* **Granulare Auswahl & Transparenz:** Granulare Unterauswahl für Profile und Konfigurationen; Live-Streaming der aktuell kopierten Dateien und Unterverzeichnisse während des Sicherungslaufs im Statusbereich der Benutzeroberfläche.

### Verbessert
* **Sicherungs-Performance (Multithreading):** Beschleunigung der Robocopy-Kopiervorgänge durch parallele Ausführung mit 16 Threads (/MT:16).
* **Erweiterte Blacklist für Stammordner auf C:\:** Zuverlässiger Ausschluss von Treiber-, Cache- und Einrichtungsordnern (unter anderem .cache, AMD, Intel, NVIDIA, inetpub, temp, minidump, wsl) aus der Auswahlliste.
* **Präzise Speicherplatzkalkulation:** Exakte Einberechnung der tatsächlichen Ordnergrößen ausgewählter Zusatzordner in die Gesamtvolumen-Schätzung.
* **Standard-Deaktivierung von Zusatzordnern:** Zusätzliche Stammordner auf C:\ sind standardmäßig abgewählt, um unbeabsichtigt riesige Sicherungen (z. B. Spieleordner) zu verhindern.

### Behoben
* **Ampersand-Darstellung in Optionen:** Behebung von durch WinForms-Mnemonics verschluckten Und-Zeichen (&) in Beschriftungen von Optionsfeldern (c.UseMnemonic = false).
* **Strikte Unveränderlichkeit der Quelle:** Überprüfung und Absicherung, dass sämtliche Sicherungsroutinen ausschließlich lesend auf die Quellpfade zugreifen.

## v3.8 (23.10.2026)

### Neu
* **Modul „System-Umzug & Neuinstallation“:** Neues Werkzeugmodul (src\Module\Umzug\) zur strukturierten Sicherung vor einer Windows-Neuinstallation auf USB-Wechsellaufwerke oder konfigurierte NAS-Netzlaufwerke.
* **Autarkes 1-Klick-Wiederherstellungspaket:** Erzeugt im Sicherungsordner Wiederherstellen.cmd und Wiederherstellen.ps1. Ermöglicht auf dem neu installierten PC die vollständige Wiederherstellung von Benutzerdaten, Desktop-Optik und Programmen ohne Minibench-Installation und mit dynamischer Benutzerprofilauflösung ($env:USERPROFILE).
* **Desktop-Zustand 1:1 sichern & wiederherstellen:** Sichert das aktive Hintergrundbild (Wallpaper.jpg) samt WallpaperStyle in Layout.json und exportiert Desktop-Icon-Koordinaten aus den Shell-Bags (IconPositionen.reg, Icons.json).
* **Software-Inventarisierung & Winget-Export:** Automatischer Export installierter Pakete via winget export (winget-pakete.json) sowie Registry-Vergleich mit Ausgabe von Nicht-Winget-Programme.txt für manuell zu installierende Anwendungen inklusive Download-Suchlinks.

### Verbessert
* **Dateisystem-Schutz & Kapazitätsprüfung:** Automatische Erkennung aller beschreibbaren Wechsellaufwerke, Warnung bei FAT32-Formatierung vor dem 4-GB-Dateilimit und interaktive Speicherplatzprüfung (Benötigt vs. Frei) in der Benutzeroberfläche.
* **Robocopy-Absicherung:** Verwendung von /XJ (Schutz vor Junction-Schleifen), /R:1 /W:1 /COPY:DAT (Zugriffsschutz ohne SID-Übernahme) sowie standardmäßiger Ausschluss von temporären Verzeichnissen und Browser-Caches (Temp, Cache, Code Cache, GPUCache, Service Worker, CrashDumps, 
ode_modules).
* **Zusatzordner auf Root-Ebene:** Automatischer Scan von C:\ nach benutzerdefinierten Verzeichnissen unter Ausschluss der Windows-Systemblacklist zur selektiven Sicherung nach C_Laufwerk_Zusatz\.

### Behoben
* **Vermeidung von Datenverlusten bei Neuinstallation:** Vollständige Transparenz über alle gesicherten Bibliotheken, Desktop-Zustände und Software-Bestände.

## v3.73 (17.10.2026)

### Neu
* **Kompakte Benennung in der Benutzeroberfläche:** Menüpunkt und Kopfzeilen von „Vergleichsdatenbank“ zu prägnantem „Datenbank“ und von „Systemänderungen“ zu „Änderungen“ gestrafft.
* **Neue ausführbare Hauptdatei `LMB.exe`:** Kompaktierung des Binärdateinamens von `LeosMinibench.exe` auf `LMB.exe`. Zur nahtlosen Abwärtskompatibilität stehen weiterhin `LMB.cmd` und `LeosMinibench.cmd` als Starter bereit.
* **Sensor-Fallback im Dashboard:** Liegt für ein System keine Lasttest-Verlaufsreihe vor, bindet das interaktive Dashboard automatisch die Sensortelemetrie des Benchmarks (`Sensorverlauf (Benchmark-Messung)`) ein, sodass Diagramme nicht mehr leer bleiben.

### Verbessert
* **Chronologische Systemauswahl im Dashboard:** Die System-Dropdowns und Vergleichschips sortieren gespeicherte Systeme standardmäßig absteigend nach Datum (neueste Messung ganz oben) mit Unterstützung für deutsche und ISO-Datumsformate.
* **Mathematische Modellierung der Gesamtsystem-Effizienz:** Berechnung des Gesamteffizienzindex über das gewichtete harmonische Mittel der gemessenen Benchmark-Effizienzen von Prozessor und Grafikkarte unter Berücksichtigung der 230V-Wirkleistung. Systeme mit höherer CPU- und GPU-Einzeleffizienz erzielen mathematisch garantiert stets einen höheren Gesamtindex (Behebung der Marvin-vs-TORRENT-Anomalie).
* **Workstation-Nutzungsprofil kalibriert:** Anhebung der Gewichtung für Mehrkern-Rechenleistung (`CPU_MT`) von 3,0 auf 6,0 (ca. 60–65 % Gesamteinfluss), wodurch 8- und 12-Kern-Systeme bei rechenintensiven Aufgaben den realen Leistungsvorsprung widerspiegeln.
* **Bereinigung externer Quellen:** Vollständige Entfernung privater Repository-Mirrors im Optimierungsmodul; Bezug von Fremdwerkzeugen (wie DDU) ausschließlich über offizielle Herstellerseiten, GitHub-Releases oder `winget` mit fester SHA-256-Prüfsumme im Manifest.
* **GitHub-Außenwirkung:** Vollständige Überarbeitung der `README.md` mit detaillierter Feature-Übersicht, aktualisierten Bildschirmfotos sowie respektvoller Danksagung an das Projekt Windows Optimisation Pack von Marvin700.

### Behoben
* **Leere Graphen bei reinen Benchmark-Systemen:** Dashboard zeigt nun Telemetriekurven auch dann an, wenn ausschließlich ein Benchmarklauf durchgeführt wurde.
* **Verzerrte Gesamteffizienz bei High-End-Grafikkarten:** Bisherige Spitzenlast-Nennerverzerrung durch harmonische Mittelwertbildung bereinigt.
* **Unterschätzte Mehrkernleistung bei Workstation-Workloads:** Workstation-Index spiegelt nun das reale Multithreading-Potenzial wider.

## v3.72 (16.10.2026)

* **Neue dreiteilige Startseite (Drei-Fragen-Prinzip):** Einführung einer modernen, intuitiven Einstiegsseite als Standardansicht beim Start der Oberfläche. Zwei dynamische Betriebsmodi:
  * **Zustand A (Erststart):** Hardware-Steckbrief („Dieser PC“) mit kompakter Übersicht (CPU, GPU, RAM, Laufwerke, Mainboard) und Direktlink zum Detail-Inventar; vier interaktive Aufgabenkarten („PC durchchecken“, „Leistung messen“, „Stabilität prüfen“, „Pflegen und beschleunigen“) mit Hervorhebung und Tooltips; zweispaltiger Erklärbereich („So läuft ein Durchgang“ mit 3 Schritten und „Werkzeuge“-Direktzugriff).
  * **Zustand B (Folgestarts bei vorhandener Datenbank):** Schnellübersicht der Schlüsseldaten als Badges/Pills („Willkommen zurück“); 2x2-Kachelmatrix mit Kachel „Letzter Lauf“ (Gesamtscore, CPU Mehrkern, RAM Lesen, GPU FPS, Befund-Status, Bericht öffnen und Dashboard-Vergleich), Kachel „Schnell behebbar“ (asynchron im Hintergrund geladene Konfigurationsprüfungen), kompakter Aufgabenliste mit Datum des letzten Laufs sowie Live-Status der Werkzeuge.
  * **Abschlussleiste:** Einstellung „Beim Start diese Seite zeigen“ (persistent in `Einstellungen.json`), Direktlink zur Kurzanleitung sowie „Was ist neu“ mit dynamischer Badge-Benachrichtigung für neue Versionen (`GeseheneVersion`).
* **Interaktiver Schnellstart & Ablaufsteuerung:** Direkter Klick auf eine Aufgabenkarte wählt die zugehörigen Module in der Seitenleiste an (z. B. Diagnose für PC durchchecken, Wartung und Optimierung für Pflegen), setzt empfohlene Vorgaben und navigiert sofort zur ersten Arbeitsseite; Fußleiste zeigt im Leerzustand den deaktivierten Startknopf „Ablauf wählen“ und wechselt bei Modulwahl nahtlos auf den aktiven Startknopf („Diagnose starten“).
* **Vollständige WinSAT-Bereinigung:** Vollständige Entfernung alter WinSAT-Funktionen (`-BenchGpuWahl`, `chkGpuWahl`, WinSAT-Benchmarkschritt, WinSAT-SVG und Auswertungen im Bericht) zugunsten moderner nativer Messungen.
* **Automatische Standard-Referenz:** Automatische Wahl von `Referenz_Notebook.json` (Notebooks) bzw. `Referenz_Desktop.json` (Desktop-PCs) bei Standard-Benchmarkläufen anhand der Hardware-Erkennung (`Test-IsNotebookSystem`).
* **System-Feinschliff & Konfigurationsprüfung:** Sachliche Benennung des Diagnose-Prüfschritts als „Konfigurationsprüfung“ im HTML-Bericht; asynchrone Prüfung von XMP/EXPO, BIOS-Alter und Netzwerkverbindung ohne Blockierung der Oberfläche; konsistente Anwendung von `UI.ThemeDialog` auf allen neuen Dialogen.

## v3.71 (15.10.2026)

* **Präzise Stromverbrauchsschätzung (PSU-Effizienzmodell):** Umstellung der internen DC- und externen AC-Berechnung auf ein physikalisches Hardware- und Netzteil-Modell mit 230V EU-Effizienzkurven (`Unbekannt`, `80 PLUS White`, `Bronze`, `Silver`, `Gold`, `Platinum`, `Titanium`) und linearer Stützstellen-Interpolation (5 % bis 100 % Netzteilauslastung). Interaktive Netzteil-Konfigurationsleiste direkt im HTML-Bericht (Nennleistung in Watt und Effizienzklasse) mit Live-Neuberechnung aller Verbrauchswerte, Auslastungsgrade und Stromkosten sowie browserseitiger Persistenz (`localStorage`). Detaillierte DC-Erfassung inklusive Mainboard-VRM-Wandlerverlusten, AMD-Radeon-TBP-Zuschlägen, DIMM-Arbeitsspeichermodulen, Datenträgertypen (NVMe/SATA/HDD) und Lüftern sowie automatischer Überlastwarnung (> 85 % Auslastung unter Volllast).
* **System-Startzeit & Nutzungsprofil-Transparenz:** Das Boot-Performance-Element `<details class="box grp" data-section="system">` ist im HTML-Bericht standardmäßig geöffnet. Eindeutige Trennung und verständliche Erläuterung der beiden Boot-Phasen aus Event 100: `MainPathBootTime` (Dauer bis Desktop/Login-Screen) und `BootPostBootTime` (Autostart-Initialisierung bis Leerlauf). Nutzungsprofile (`Gaming`, `Büro`, `Workstation`) im Benchmark mit transparentem Hover-Tooltip zur genauen mathematischen Zusammensetzung und Gewichtung der Komponenten.
* **Berichts-Feinschliff & Layout-Optimierung:** Nutzungsprofile mit dezentem Akzent-Hintergrund und neutrale Komponentenkarten (CPU, GPU, RAM, Laufwerke) prominent über den Benchmark-Detailtabellen wiederhergestellt; kompakte Facts-Tabelle im Systemkopf von redundanten Stromverbrauchsschätzungen bereinigt; der Block für Gesamtsystemverbrauch und interaktiven Stromkostenkalkulator steht nun direkt über dem Abschnitt „Sensoren während des Benchmarks“.
* **Dashboard & Dark Mode Korrekturen:** Horizontale und vertikale Trennlinien in Spalte 1 der Matrix-Tabelle im Dark Mode durch kontrastreiche Rahmenfarben (`#444E5E` / `#363E4D`) und `z-index`-Priorisierung repariert; Emojis (`ðŸŽ®`, `ðŸ’¼`, `ðŸš€`, `ðŸ“Š`) beibehalten.

## v3.7 (15.10.2026)

* **Schnell behebbare Konfigurationsfehler:** Automatische Erkennung typischer Einbremser: LAN-Verhandlungsrate gebremst auf 100 Mbit/s oder Halbduplex an Gigabit/2.5GbE-Adaptern, Monitor am Mainboard (iGPU) angeschlossen trotz aktiver dedizierter Grafikkarte, Hz-Bremse bei Monitoren >= 75 Hz auf 60 Hz limitiert, inaktives Speicherprofil (XMP/EXPO/DOCP) unter potentiellem Nenntakt und veraltetem BIOS (> 24 Monate) mit direkten Hersteller-Supportlinks sowie transparenter Bestätigung der Prüfung im Bericht.
* **System-Startzeit-Analyse (Boot Performance Breakdown):** Aufschlüsselung der Windows-Boot-Phasen aus Event 100 (`MainPathBootTime`, `BootPostBootTime`, `BootDuration`) und der UEFI/BIOS-POST-Zeit (`FwPOSTTime`) mit visueller Wasserfall-/Stack-Kaskade im HTML-Bericht (eingeklappt am Berichtsende); Auswertung von Autostart-Verzögerern (Event 101-110 ab 1,0 s) und robuster Fallback ohne Schätzwerte bei inaktivem Protokoll.
* **Harmonisierte Sensoren-Zustandsmaschine:** Konsistente 4-Stufen-Statuslogik (`Vollständig`, `Eingeschränkt`, `Inaktiv`, `Fehler`) im Skript und in der Benutzeroberfläche; automatische Treiberinitialisierung bei Vorliegen von Administratorrechten ohne zusätzliche Rückfragen und garantierte Treiberentladung bei Programmbeendigung.
* **Benchmark-Vereinfachung & Dashboard:** Entfernen redundanter Dropdowns und Checkboxen (Messdauer, Referenz, DB-Speicherung); Benchmark speichert immer in der Vergleichsdatenbank. Beseitigung der Scrollbars in der Vergleichsmatrix mit Wiederholung der Systemnamen am Tabellenende, gut sichtbaren Zeilentrennlinien in der Basiskolumne und metrischen Einheiten (°C, %). Stromkostenrechner standardmäßig geöffnet, Details und Zeitbedarf standardmäßig eingeklappt.
* **Modulares Dashboard:** Vollständige Zerlegung des Dashboard-Quelltexts in separate semantische Bausteine (`dashboard.html`, `dashboard.css`, `daten.js`, `matrix.js`, `profile.js`, `diagramme.js`) mit robuster Einbettung im Zusammenbau-Skript und Syntaxprüfung via `node --check` (falls Node.js verfügbar).

## v3.67 (14.10.2026)

* **Multi-System-Sensorverlauf:** Achsenbeschriftung `Temperatur (°C)` durch vergrößertes linkes Padding (75 px) und linksbündige Ausrichtung vollständig sichtbar; Tooltip mit kompakten Systemnamen (`getShortSysName`), zweizeiligem Layout ohne Einheitenumbrüche und stets vorangestelltem Basissystem (auch bei Systemen ohne Zeitreihe).
* **Differenzierte Nutzungsprofile:** Gewichtung für Gaming (70 % GPU-FPS, 20 % ST, 10 % RAM/SSD), Büro/Desktop (45 % SSD 4K-Reaktionszeit, 35 % ST, 20 % RAM-Latenz; 0 % GPU/MT) und Workstation (45 % MT, 20 % Instruktionen, 20 % RAM-Bandbreite, 15 % Dauertransfer); redundante Stromverbrauchs-Badges im Profilgitter entfernt.
* **Basissystem-Hervorhebung:** Markante Akzent-Umrandung mit Anker-Symbol im Auswahlbereich, Spaltenhervorhebung (`col-base`) mit `100 % Basis`-Badge in Hardware- und Matrix-Tabelle sowie Akzent-Rahmen in den Profilkarten.
* **Hardware-Tabelle aufgeräumt:** Redundante Berichtszeile entfernt; kompakte Datenträger-Zusammenfassung nach Typ und Gesamtkapazität (`formatDiskSummary`) mit vollständiger Modellliste im Hinweis beim Überfahren.
* **Laufzeitschätzungen kalibriert:** Diagnose-Grundzeit in der Oberfläche auf 0 Min. gesenkt, Zeitzuschläge für Dateisystem/DISM/sfc (3 Min.), SMART (2 Min.), Defender (1 Min.) und WinSAT-Benchmark (1 Min.) auf realistische SSD-Messdauern angepasst.
* **Dashboard-Feinschliff:** HTML-Kopfzeile dynamisch an die Skriptversion gekoppelt, kompakte Matrix-Tabellenzeilen und fixierte Tabellenköpfe (`position: sticky`) beim vertikalen Scrollen.

## v3.66 (14.10.2026)

* **Dark Mode beim Start:** Win32-Bildlaufleisten (`ScrollBar`) in Inhaltsbereich, Karten, Listen und Protokollfeldern werden über `SetPreferredAppMode` und `ApplyNativeControlThemes` im `OnShown`-Ereignis bereits beim ersten Öffnen der Anwendung fehlerfrei im dunklen Design gerendert.
* **Sensor-Status-Badge:** Dezentes Badge in der Kopfzeile signalisiert den aktuellen Treiberstatus (`LHM + PawnIO aktiv` in Grün bzw. `Windows-Fallback` in Gelb).
* **Dashboard-Telemetrie für Neu-Läufe:** Die Erzeugung von `Dashboard.html` erfolgt nach der Erstellung von `Anhang.zip`; `extractCsvSeries` liest Zeitreihen zusätzlich direkt aus `.minibench`-Paketen sowie dem temporären Arbeitsverzeichnis ein.
* **Dual-Achsen & Info-Kachel im Dashboard-Chart:** Canvas-Diagramm mit zwei getrennten Y-Achsen (links: Temperatur in °C, rechts: Leistung in Watt); Systeme ohne Zeitreihe zeigen eine formatierte Infokarte mit den gemessenen Peak-Werten.
* **GPU-Effizienz in FPS/Watt:** Berechnung der GPU-Effizienz (`EFF_GPU`) strikt aus Render-FPS (`GPU|REND`) geteilt durch Maximalleistung (`GpuWMax`), synthetische Renderpunkte werden nicht mehr fälschlich als FPS/Watt ausgewiesen; Beschriftung im Bericht auf `FPS/W` angepasst.
* **HTML-Bericht:** Fixierte Abschnittsnavigation (`position: sticky`) mit leichtem Schattenwurf und dezenter „Nach oben“-Schaltfläche unten rechts.
* **Vorschaubild:** Aktualisierter Screenshot der überarbeiteten Benutzeroberfläche (`Doku\Screenshots\Oberflaeche.png`).

## v3.65 (14.10.2026)

* **Einheitliche Karten:** neues Steuerelement `CardPanel` (abgerundeter Rahmen wie `FluentCard`) für die Optionen der Diagnose, die Tabellen des Lasttests, die Paketauswahl der Tools und die Listen der Laufansicht.
* **Wartung wie Optimierung:** gemeinsamer Aufbau `CategoryBlock` mit Beschreibung je Gruppe, „alle“ und „keine“, Etiketten rechts und „Alle aufklappen“.
* **Laufansicht angeglichen:** Titelgröße, Karte um die Listen, Etiketten in normaler Schreibweise (`BadgeCase`), „Bericht öffnen“ als großer Hauptknopf, Protokollfeld und Fortschrittsbalken folgen dem Farbschema.
* **Korrekturen:** Zeitangabe unter dem Diagnoseprofil mit paralleler Ausführung, „Diagnose (parallel)“ in der Fußleiste, Knöpfe der Optimierung in zwei Zeilen, Einzahl bei einem verwalteten Eintrag, Netzlaufwerk-Karte, Schildsymbol.
* **Diagnosebericht KPI-Kopfzeile:** Spaltenbreite der KPI-Karten (`.cards`) auf `minmax(120px, 1fr)` mit kompakten Abständen und Schriftgröße optimiert, sodass alle sieben Kennzahlen (inkl. Zuverlässigkeit) einzeilig ohne Zeilenumbruch dargestellt werden.
* **Tests:** zwei neue Fälle im Selbsttest der Oberfläche (Etikett.Schreibweise, Karte).

## v3.64 (14.10.2026)

* **Navigation und Kopfzeile:** Seitenleiste in die Gruppen „Ablauf“ und „Werkzeuge“ geteilt, angezeigte Seite nur über Akzentbalken, Dauer je angehaktem Modul. Flachere Kopfzeile mit Symbolknöpfen für Farbschema und Info; die Seite „Änderungen“ heißt „Systemänderungen“.
* **Fußleiste und Start:** Module in Ablaufreihenfolge mit Gesamtdauer, Startknopf mit Beschriftung nach Auswahl und Kontrast ab 4,5:1 in beiden Farbschemata (`UI.OnAccent`). Eine Zusammenfassung vor dem Start erscheint nur bei Eingriffen, Neustarts oder abgewähltem Wiederherstellungspunkt (`StartUebersicht`).
* **Diagnose:** Profile als Segmentschalter, Funktionstest und Nur Absturzanalyse in der Oberfläche entfernt (die Parameter des Skripts bleiben), „Lesende Prüfungen parallel ausführen“ statt „Schneller Modus“, Aufklappgruppe „Prüfungen“, Etiketten für verändernde Optionen.
* **Benchmark und Lasttest:** Detailzeilen statt Klammertexten, Laufwerksliste mit freiem Platz, Referenz-Zustand als eigene Zeile; Lasttest als Tabelle mit Gesamtdauer, Hinweisen am Feld, Akkuhinweis und PawnIO-Etikett.
* **Wartung, Optimierung und Tools:** Etiketten für Risikostufe, Neustart, verwaltet und Zustand (`Badge`), Aufklappgruppen (`GroupHeader`), Warnung bei Eingriffen ohne Wiederherstellungspunkt; Tools ohne doppelte Bildlaufleiste, Werkzeugkarten mit Zustand, Netzlaufwerk als eigener Bereich.
* **Tests:** 13 neue Fälle im Selbsttest der Oberfläche (Kontrast, Startknopf, Gesamtdauer, Deaktivierung, Startübersicht, alte Voreinstellungen und weitere).

## v3.63 (13.10.2026)

* **Geschätzter Gesamtsystemverbrauch (Desktop & Notebook):** Realistische Modellierung der internen Gleichstromleistung (DC) und des tatsächlichen Verbrauchs an der Steckdose (AC) unter Berücksichtigung von Sensorwerten (CPU-Package, GPU-Board), Plattformzuschlägen (Mainboard/Chipsatz, Lüfter, RAM-Auslastung, SSD-Aktivität), Wandlerverlusten (VRM) und Netzteil-Wirkungsgraden (88 % Desktop, 90 % Notebook). Transparente Tooltips schlüsseln alle Teilkomponenten detailliert auf.
* **Effizienz-Kennzahlen (Punkte pro Watt):** Faire Leistungsbewertung über Effizienz-Indizes für Mehrkern-Prozessor (`CPU|MT / CpuW`), Grafikeinheit (`GPU / GpuW`) und das Gesamtsystem (`Overall / System-Watt`). Ausweisung in HTML-Bericht und Systemvergleich.
* **Interaktiver Stromkostenrechner im HTML-Bericht:** Unmittelbare Hochrechnung der jährlichen Betriebskosten mit Anpassungsmöglichkeiten für tägliche Nutzungsdauer (Alltagsbetrieb, Volllast) und Strompreis in Cent pro Kilowattstunde zur direkten Wirtschaftlichkeitsbewertung.
* **Dashboard-Integration & Leistungskurven:** Neues Diagramm-Profil „Leistung (W)“ im Multi-System Dashboard visualisiert die Verbrauchsverläufe im Zeitreihenvergleich. System-Profilkarten, Spezifikationstabelle und Vergleichsmatrix enthalten Verbrauchskennzahlen für Leerlauf und Last.
* **Robuste Sensor-Absicherung & automatisierte Tests:** Saubere Einstufung als `n/v (kein Leistungssensor)` bei älteren oder sensorlosen Plattformen ohne Division durch Null; `Testen.cmd` schließt nach Testläufen automatisch ohne Tastendruck ab.

## v3.62 (13.10.2026)

* **Bedarfsorientierter Lauf-Export (`.minibench`):** Das `.minibench`-Austauschpaket wird nicht mehr standardmäßig bei jedem Durchlauf erzeugt, sondern nur wenn gewünscht. Neben der Vergleichsdatenbank bietet die Ergebnisansicht nach dem Lauf eine neue Schaltfläche „Lauf exportieren …“, die das Paket inklusive Datenbankeintrag und Bericht an einem frei wählbaren Ort speichert.
* **Redundante Textberichte vermieden:** Sofern der interaktive HTML-Bericht erfolgreich erzeugt wurde, entfällt das Schreiben von `Diagnosebericht.txt`. Bei Fehlern während der HTML-Erstellung fungiert die Datei weiterhin als automatischer Rückfall.
* **Kerne und Threads in allen Referenzprofilen:** Alle vorinstallierten Referenzsysteme (`Desktop_HighEnd`, `Desktop_Mittelklasse`, `MiniPC_APU`, `Notebook_Standard`, `Workstation_Mobil`) wurden um die realen Kerne und logischen Threads (`Hardware.Kerne`, `Hardware.Threads`) ergänzt und in `Kern\Referenzen_Eingebettet.ps1` synchronisiert.
* **Kompakter Lasttest als Standard (2 Minuten):** Die Vorauswahl der Testdauer auf der Seite Lasttest wurde für Prozessor, Arbeitsspeicher, Grafikkarte und Datenträger von 15 Minuten auf 2 Minuten herabgesetzt.
* **Automatischer Git-Push & Release-Workflow:** `Bauen.cmd` committet nach erfolgreichen Pester-Tests nicht nur lokal und aktualisiert `README.md`, sondern pusht das Release direkt nach GitHub (`git push`). Die Entwicklerrichtlinien in `AGENTS.md` wurden aktualisiert.

## v3.61 (13.10.2026)

* **All-in-One-Austauschformat (`.minibench`):** Jeder erfolgreiche Durchlauf erzeugt im Berichtsordner automatisch ein komprimiertes Komplettpaket (`.minibench`), das `Datenbank.json`, `Diagnosebericht.html`, `Diagnosebericht.txt`, `Anhang.zip` und Telemetrie bündelt. Über die Schaltfläche und das Kontextmenü „Lauf exportieren …“ auf der Seite Vergleichsdatenbank kann jeder Lauf exportiert werden (`-ExportLauf`). Die veraltete `KI-Kurzfassung.txt` und die zugehörige Zwischenablage-Schaltfläche wurden restlos entfernt.
* **Erweiterter Import & Doppelklick-Verknüpfung:** Der Import-Dialog unterstützt neben Verzeichnissen auch Austauschpakete (`.minibench`, `.zip`) und einzelne `.json`-Dateien. Berichtsordner werden beim Import automatisch nach `Minibench-Daten\Berichte` übertragen und das Feld `Ordner` im Datenbankeintrag verknüpft. Ein Doppelklick auf importierte Läufe in der Vergleichsdatenbank öffnet direkt den HTML-Bericht.
* **Lasttest-Telemetrie in Referenzsystemen:** Die eingebetteten Referenzprofile (`Desktop_HighEnd`, `Desktop_Mittelklasse`, `Desktop_GTX1070`, `MiniPC_APU`, `Notebook_Standard`, `Workstation_Mobil`) enthalten strukturierte Lasttest-Referenzwerte (Höchsttemperaturen, TDP/Leistungsaufnahme, Taktstabilität). HTML-Bericht und Dashboard-Matrix weisen Lasttest-Deltas (K und W) sowie Drosselungsverhalten transparent aus. `-MedianAktualisieren` ermittelt Lasttest-Mediane aus der Datenbank.
* **Unterbrechungsfreier Durchlauf-Start:** Die vorgeschalteten Bestätigungsdialoge (`AskDriver`, `AskSensorTools`) vor dem Start von Diagnose, Benchmark und Lasttest wurden entfernt. Vollständige Sensormessung mit PawnIO-Treiber ist standardmäßig aktiv (`drv = true`). Fehlen Sensorwerkzeuge, werden sie bei bestehender Internetverbindung lautlos nachgeladen, andernfalls wird ohne Blockade auf Windows-/ACPI-Sensoren zurückgegriffen. Die manuelle Treibereinstellung bleibt auf der Seite „Sensoren live“ erhalten.

## v3.6 (10.10.2026)

* **Median-Referenz je Geräteklasse:** Neben der Systemreferenz (`Referenz.json`) und dem dynamischen Gesamtmedian stehen feste Mediane für Desktop und Notebook zur Verfügung (`Referenz_Desktop.json`, `Referenz_Notebook.json`). Beide werden bei Bedarf auf Knopfdruck ("Median aktualisieren" auf der Vergleichsseite) oder über `-MedianAktualisieren` aus allen bereinigten Daten neu berechnet.
* **Wartungsmaßnahmen gegliedert:** Die 23 Maßnahmen sind in vier fachliche Gruppen gegliedert (Systemdateien und Komponentenspeicher, Bereinigung und Speicherplatz, Windows Update/Netzwerk/Zeit, Dienste/Geräte/Energie). Jede Gruppe besitzt einen ausklappbaren Bereich mit Auswahlanzeige ("x von y gewählt"). Die Schaltflächen "Übliche Auswahl" und "Keine" aktualisieren alle Gruppen.
* **Diagnose-Prüfungen beim Start eingeklappt:** Der Bereich der Prüfungen ist standardmäßig geschlossen und zeigt eine dynamische Zusammenfassung der gewählten Prüfungen und des aktiven Profils. Bei Wahl des Profils "Benutzerdefiniert" öffnet sich der Bereich automatisch.
* **Dunkles Farbschema ohne Schwarz auf Dunkel:** Dialoge und Formulare werden über die Hilfsmethode `UI.ThemeDialog` einheitlich formatiert. Kind-Elemente (Labels, CheckBoxen, RadioButtons, Eingabefelder) erhalten kontrastreiche Farben in beiden Themes.
* **Kerne und Threads in Spezifikation und Berichten:** Hardware-Objekte speichern reale Prozessorkerne und logische Threads (`Hardware.Kerne`, `Hardware.Threads`). Ältere Datensätze lesen diese aus `Diagnosebericht.txt` nach.
* **Herstellerbereinigte CPU-Anzeigenamen:** `Get-CpuAnzeigename` entfernt redundante Herstellerzusätze (Intel, AMD, Qualcomm) und Taktraten aus der Anzeige ("Ryzen 5 7600X", "Core i5-8265U", "Snapdragon X Elite X1E78100"). Die internen Datenbankschlüssel bleiben unverändert.
* **Dashboard & Telemetrie überarbeitet:** Die Profilkarten sortieren Systeme nach Punktzahl (Basissystem an seiner Punktzahl hervorgehoben). Der Multi-System-Sensorverlauf steht vor den Befunden und enthält Reiter für CPU und GPU (inklusive Takt, Leistungsaufnahme und iGPU-Metriken im Tooltip). Synthetische Kurven wurden entfernt; fehlende Werte erscheinen als Lücke in der Linie.
* **Sensor- und Praxistesthärtung:** Vor Benchmark und Lasttest prüft `Test-HintergrundlastVorMessung` die Systemlast (über 15 % unterdrückt die Leerlauf-Einstufung und hebt Warnschwellen auf 90/80 °C). Akkuverschleiß-Berechnung nutzt die historische Maximalkapazität als Fallback und warnt bei sprunghaften Abfällen. Windows 11 wird im Upgrade-Verlauf an der Buildnummer (>= 22000) erkannt. Hybridgrafik (Nvidia Optimus) markiert die dedizierte GPU als sekundär ohne primäre Desktop-Auflösung. Unplausible Sensorwerte (< 5 °C Komponententemperatur, doppelte Leerlaufspannungen > 1.5 V) werden gefiltert. Akkubetrieb während des Benchmarks wird vermerkt.

## v3.54 (09.10.2026)

* **Datenordner immer auf dem Stick:** `Resolve-DataDir` liest `Netzwerk.json` nicht mehr und ruft kein `net use`. Der Start ist ohne NAS so schnell wie mit; Tools, Cache und Laufzeit liegen immer im Datenordner auf dem Stick (vorher wurden Tools auf dem NAS gesucht, Sensoren fehlten).
* **Netzlaufwerk als Spiegel (`Kern\Ablage.ps1`):** Abgleich nur über Aktualisieren (Hilfsmodus `-Abgleich`), in beide Richtungen gegen den Stand des letzten Abgleichs (`Minibench-Daten\Abgleich\Stand.json`). Neuere Fassung gilt, ältere nach `Archiv\Abgleich\<Zeit>\Konflikte`; Löschungen werden als Verschiebung ins Archiv übertragen, Änderung schlägt Löschung. Schutz vor Massenlöschung (hält an; `-AbgleichLoeschen` bestätigt, `-AbgleichNeu` führt ohne Entfernen zusammen), Abbruch ohne Änderung bei Lesefehlern, Sperre `Abgleich.lock`, Toleranz für Zeitverschiebung auf FAT-Sticks.
* **Netzlaufwerk einrichten:** `Netzwerk.json` nur im Datenordner auf dem Stick, Kennwort nie gespeichert, Verbindung über `WNetAddConnection2` ohne `/persistent`, beim Beenden getrennt. Pfade mit nur einem führenden `\` werden abgelehnt (Ursache des Ordners `TRUENAS` auf dem Stick).
* **Vergleichsdatenbank:** Entfernen verschiebt Eintrag und Berichtsordner nach `Archiv\Entfernt\<Zeit>` (`-Entfernen`); Name ändern benennt Datenbankdatei und Berichtsordner um und führt Verweise in den Änderungsprotokollen nach (`-Umbenennen`).
* **Datenpflege:** PawnIO-Merker und `Start.log` bleiben stehen; `-Include` ohne `-Recurse` ersetzt (fand unter PS 5.1 nichts).
* **Tests:** neue Datei `Ablage.Tests.ps1`, Datenordner-Tests in `Datenbank.Tests.ps1` neu gefasst, drei Fälle im Selbsttest der Oberfläche.

## v3.53 (09.10.2026)

* **Softwarepakete (Seite Tools) über das Änderungsprotokoll:** winget läuft im Arbeitsprozess (`-SoftwareInstallieren`) mit Frist je Paket (20 Minuten) und vollständig gelesener Ausgabe. Vorher konnte die Installation unbegrenzt hängen, weil die umgeleitete Ausgabe nie gelesen wurde. Jede Installation ist ein Eingriff im Änderungsprotokoll mit Gegenbefehl `winget uninstall`; die Seite Änderungen nimmt sie zurück. Schon vorhandene Programme werden weder angefasst noch protokolliert. Vor dem Start fragt die Oberfläche nach.
* **Grafikauswahl im Lasttest:** Die Wahl auf der Seite Lasttest sprang auf den Wert des Benchmarks zurück (vertauschte Zuweisung). Beide Seiten gleichen Auflösung, Anzeige und Grafikeinheit jetzt über `CopySelection` in beide Richtungen ab.
* **Absturzabbilder:** Parameter ab 0x8000000000000000 (Kerneladressen) brachen das Lesen eines Minidumps ab.
* **Testsuite nach Fachgebieten:** Die Dateien `Version26.Tests.ps1` bis `Version352.Tests.ps1` und `Dashboard.Tests.ps1` sind aufgelöst. Neu: `Ablauf`, `Bericht`, `Messung`, `Optimierung`, `Release`; erweitert: `Oberflaeche`, `Sensoren`, `Datenbank`, `Aufbau`, `Auswertung`, `Modulvertrag`, `Werkzeuge`, `Aenderungen`. Die Oberfläche wird je Testlauf einmal übersetzt und mit einem Selbsttest geprüft. `Testen.cmd -Datei Oberflaeche,Release` startet einzelne Dateien.
* **Bauen.cmd:** Commit-Nachricht aus `Versionen.cs`, Commit nur nach bestandenen Tests, Ergebnis von `git commit` wird geprüft, keine BOM mehr am Dateianfang.

## v3.52 (07.10.2026)

* **Sensorwerkzeuge, Binaries & Cache strikt lokal gebunden (NAS-Härtung):**
  * **Trennung von Daten und Code:** Berichte ($script:ReportDir) und Datenbanken ($script:DbDir) dürfen auf konfigurierte Netzlaufwerke/NAS-Pfade zeigen. Ausführbare Dateien, Treiber und temporäre Caches ($script:LocalDataDir, $script:CacheDir, $script:ToolsDir, $script:CpDir) werden strikt lokal (auf dem USB-Stick bzw. im lokalen %TEMP% / %LOCALAPPDATA%) isoliert.
  * **Behebung von Pfadformat- & CAS-Fehlern:** Löst Ausnahmen ("Das angegebene Pfadformat wird nicht unterstützt.") und .NET Code Access Security-Blockaden beim Zugriff auf externe Werkzeuge (LibreHardwareMonitor, PawnIO, smartctl, Add-CachedType).
  * **Härtung von Get-FileSha256:** Vollständige Pfadnormalisierung via [System.IO.Path]::GetFullPath und robuste Fehlerabfangung bei Datei-Hashprüfungen.
* **Fix: Verlinkung im Dashboard auf Diagnoseberichte:**
  * **Relative Pfadauflösung:** Verlinkungen aus Dashboard.html auf Diagnosebericht.html werden relativ zu Dashboard.html aufgelöst (<Lauf-Ordner>/Diagnosebericht.html) mit standardkonformen Vorwärtsslashes (/), wodurch ERR_FILE_NOT_FOUND und doppelte Berichte/-Präfixe behoben werden.
* **Optimierte Datenpflege & Bereinigung alter/verwaister Einträge:**
  * **Archivierung verwaister DB-Einträge:** Datenbankeinträge ohne zugehörigen Berichtsordner oder mit beschädigter/leerer (0 Byte) JSON-Datei werden sauber nach Archiv\Verwaist\Datenbank bzw. Archiv\Beschaedigt\Datenbank verschoben.
  * **Gründliche Laufzeit-Bereinigung:** Verwaiste Locks (*.lock), abgebrochene Checkpoints (checkpoint*.json), temporäre Dateien (*.tmp) und Signaldaten im Verzeichnis Laufzeit/ werden rückstandslos bereinigt.
  * **Detaillierte Statusmeldung & Protokoll:** Berechnung und Anzeige des freigegebenen Speicherplatzes in Megabyte in der Benutzeroberfläche und im Protokoll Archiv\Datenpflege.log.
* **Oberflächen-Bereinigung & optimiertes Layout:**
  * **Redundante Benchmark-Checkliste entfernt:** Die veraltete Kontrollkästchen-Liste ("Bereits geprüfte Systeme einblenden") auf der Benchmark-Startseite wurde entfernt; Vergleichsaufgaben werden vollständig durch das moderne Dashboard und die Vergleichsdatenbank abgedeckt.
  * **Kategorisierte Optionen in Fluent-Karten:** Diagnose-Optionen auf der Startseite in zwei übersichtliche Karten gegliedert ("Zusatzwerkzeuge & Speicherdiagnose" und "Prüfzeiträume & Schwellenwerte").
  * **Vergrößerte Startfenstergröße:** Auf 1320x860 erweitert, um störende Scrollbalken beim ersten Starten der Anwendung vollständig zu vermeiden.
* **Vollständige Versionshistorie (1.0 bis 1.8):**
  * Lückenlose Dokumentation aller 9 Ur-Versionen von 1.0 bis 1.8 mit konkreten Changelogs und Neuerungen nachgepflegt.

## v3.51 (07.10.2026)

* **Dashboard-Berichtsverlinkung & Schnellzugriff:**
  * **Interaktive Berichtsaufrufe:** Im Multi-System-Dashboard (`Dashboard.html`) führen Klicks auf beliebige Systemnamen in Spezifikationstabelle, Profil-Cards, Benchmark-Matrix und Befundübersicht direkt zum zugehörigen Diagnosebericht (`Diagnosebericht.html`).
  * **Berichts-Buttons & Spalte:** Tabellenköpfe und eine dedizierte Diagnosebericht-Zeile bieten direkte `📄 Bericht`-Links zur schnellen Detailanalyse.
  * **Neuer 'Bericht öffnen'-Button in der Benutzeroberfläche:** Auf der Vergleichsseite (`BuildDbPage`) steht neben dem Dashboard-Button nun ein direkter Button "Bericht öffnen" zur Verfügung, der den vollständigen HTML-Bericht des ausgewählten Systems mit einem Klick im Browser öffnet.
* **Referenzsystem-Deduplizierung:**
  * **Keine doppelten Einträge:** Referenzprofile (`Desktop_HighEnd`, `Notebook_Mittelklasse`, etc.) werden beim Multi-System-Export (`Export-BenchDashboardData`) aus der Datenbankliste herausgefiltert und erscheinen im Dashboard ausschließlich einmalig in der dedizierten Sektion "Referenzprofile (Eingebettet)" mit Stern-Symbol (`⭐`).
  * **Robuste Eindeutigkeit im JavaScript:** Clientseitiges deduplizierendes System-Mapping verhindert doppelte Rendering-Einträge in Dropdowns und Kacheln.
* **Persistente Netzlaufwerk- & NAS-Verbindung:**
  * **Redundante Speicherung:** Die Netzwerkkonfiguration (`Netzwerk.json`) wird redundant an allen lokalen Speicherorten (neben der Minibench-Executable, im Datenordner, im Benutzer-Dokumentenverzeichnis und in AppData) gesichert.
  * **Automatischer Reconnect:** Beim Start von Minibench stellt `Resolve-DataDir` nicht verbundene oder abgelaufene UNC-Freigaben automatisch im Hintergrund über `net use /persistent:yes` wieder her, sodass Berichte und Datenbanken ohne manuelles erneutes Verbinden sofort bereitstehen.
  * **Dynamische Pfadaktualisierung:** Die Benutzeroberfläche aktualisiert die Pfadanzeige nach dem Wechsel des Datenordners live ohne Neustart.

## v3.5 (06.10.2026)

* **Fehlerbehebung & Optimierungs-Presets:**
  * **Entkopplung der Taskleisten-Gruppierung:** `TaskleisteGruppieren` in `Katalog.psd1` bereinigt; steuert nun ausschließlich die reine Gruppierung (`TaskbarGlomLevel`) ohne ungewollte Nebeneffekte.
  * **Eigenständiger Eintrag 'Taskleiste: Task beenden per Rechtsklick':** `TaskbarEndTask` als eigenständiger Eintrag mit Vorlagen `MSE` in Kategorie `Explorer, Taskleiste und Start` definiert; setzt `TaskbarEndTask` = 1 in `TaskbarDeveloperSettings` und `Advanced` (Gegenbefehl: 0).
  * **Schlankes Minimal-Preset als Standardvorauswahl:** Preset **Minimal** (`M`) auf ein kompaktes Basispaket gestrafft (Minimaltelemetrie, Fehlerberichte, Werbe-ID, Speicheroptimierung, TaskbarEndTask). `BuildOptPage()` wählt nun beim Start standardmäßig `ApplyOptPreset("M")` vor. "Leos Empfehlung" (`S`) bleibt das umfassende Standardpaket.
* **Erweitertes responsives Fensterlayout:**
  * **Größere Startabmessungen:** Responsiv vergrößert auf `Math.Min(UI.S(1220), (int)(WorkingArea.Width * 0.95))` Breite und `Math.Min(UI.S(740), (int)(WorkingArea.Height * 0.92))` Höhe (`MinimumSize`: `880x560`). Bietet sofort mehr Raum für Tabellen, Kacheln und Vergleiche, ohne auf 1080p-Notebooks mit Skalierung überzulaufen.
* **Modul 'Tools': Softwarepakete installieren (winget):**
  * **Integrierter Software-Paket-Manager:** Neuer Abschnitt auf der Tools-Seite zur einfachen 1-Klick-Installation populärer Standardsoftware via Windows Package Manager (`winget.exe`).
  * **Paketauswahl:** Web-Browser (Google Chrome, Mozilla Firefox, Opera), Gaming & Chat (Steam, Discord) und Produktivität (Notepad++, ONLYOFFICE Desktop Editors, 7-Zip, VLC Media Player).
  * **Hintergrundprüfung & asynchroner Installer:** Prüft beim Start im Hintergrund auf Vorhandensein von `winget.exe` (mit klarer Hinweismeldung und deaktiviertem Button, falls nicht vorhanden). Ausführung läuft asynchron mit Live-Fortschritt im UI-Status.
* **NAS- & Netzlaufwerk-Integration:**
  * **Konfigurierbare Netzlaufwerke:** Unterstützung für `Minibench-Daten\Netzwerk.json` (`NasPfad` / `NetzwerkPfad`) in `Resolve-DataDir`.
  * **Robuster lokaler Fallback:** Automatische Prüfung auf Schreibrechte (`Test-WritableDir`). Ist das NAS nicht erreichbar oder schreibgeschützt, fällt Minibench automatisch und ohne Fehlerdialog auf den lokalen Datenordner zurück.
  * **1-Klick-Einbindung im UI:** Neuer Dialog "Netzlaufwerk / NAS verbinden" auf der Tools- und Datenbankseite mit Eingabe für UNC-Pfade, optionalen Anmeldedaten (`net use`), Verbindungstest und direktem Live-Umschalten des Datenverzeichnisses.
* **Interaktive Berichtsdiagramme & Befunde-Bereinigung:**
  * **Hoverbare Sensor-Diagramme:** Sensor-Charts (Temperatur, Takt, Leistung, Auslastung) im Hauptbericht (`Diagnosebericht.html`) mit derselben interaktiven Hover-Tooltip-Logik wie im Dashboard: Beim Bewegen der Maus über Kurven oder Messpunkte werden Zeitstempel, °C, GHz und Watt an genau diesem Punkt angezeigt (100 % inline ohne externe Bibliotheken).
  * **Bereinigte Befunde-Ansicht:** Entfernung des Text-Suchfelds zugunsten aufgeräumter, praktischer Filter-Badges (Alle, Kritisch, Warnung, Info) und klarer Trefferzählung.

## v3.4 (06.10.2026)

* **Neues Modul 'Tools' in der Benutzeroberfläche:**
  * **Navigationspunkt 'Tools':** Neuer Menüpunkt in der linken Navigation direkt unter 'Optimierung' und vor 'Sensoren' mit modernem Fluent-Design (`UI.IcoTools`).
  * **Portable Werkzeuge:** Integrierte Erkennung und Starter für Revo Uninstaller Portable (`Minibench-Daten\Tools\RevoUninstaller\*.exe`), MiniTool Partition Wizard (`Minibench-Daten\Tools\PartitionWizard\*.exe`) und WizTree Portable (`Minibench-Daten\Tools\WizTree\*.exe`) inklusive Prüfung auf lokale Systeminstallationen, 'Starten (Admin)'-Schaltflächen und Schnell-Links zum Herunterladen bzw. Ordner öffnen.
  * **System-Shortcuts & Schnellstarter:**
    * 'Ins BIOS/UEFI neu starten': Führt nach Bestätigung `shutdown.exe /r /fw /t 0` aus; prüft vorab über native Win32 `GetFirmwareType` und Registry auf UEFI-Unterstützung.
    * Schnellzugriff auf native Windows-Konsolen: Datenträgerverwaltung (`diskmgmt.msc`), Geräte-Manager (`devmgmt.msc`) und Zuverlässigkeitsverlauf (`perfmon /rel`).
  * **Volle Dark-Mode- und Tooltip-Unterstützung:** Nahtlose optische Integration im Hell- und Dunkelmodus (`UI.IsDark`) sowie konsequente Tooltips (`Tip(...)`) auf allen Steuerelementen.
* **Optimierungen: 'Leos Empfehlung' erweitert:**
  * **Task beenden per Rechtsklick (`TaskbarEndTask`):** Neue Optimierung in der Kategorie `Bedienung` für Windows 11 in den Vorlagen M, S (Leos Empfehlung) und E. Ermöglicht das sofortige Beenden hängender Programme direkt über das Kontextmenü der Taskleiste (`HKCU:\Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced\TaskbarDeveloperSettings` und `HKCU:\...\Advanced`, DWord 1). Vollständig dokumentiert und rückgängig machbar.
  * **UEFI-Neustart Desktop-Shortcut (`UefiNeustart`):** Desktop-Kontextmenüeintrag für den direkten Neustart in die Firmware in den Vorlagen S und E mit Protokollierung und Wiederherstellungsoption.
* **Interaktiver Hauptbericht (Diagnosebericht.html) & Designangleichung:**
  * **Abschnitt-Navigation:** Schnelle Reiter-Leiste am Kopf des Berichts zur gezielten Ansicht von Systemübersicht, Benchmark, Befunden, Hardware oder Sensoren.
  * **Live-Suche & Stufen-Filter für Befunde:** Sofortiges Durchsuchen von Befunden nach Text und Filtern nach Schweregraden (Kritisch, Warnung, Info) mit dynamischer Trefferzählung.
  * **Interaktive Sensor-Chart Tooltips:** Pure Vanilla JavaScript Hover-Tooltips für Messpunkte in Takt-, Temperatur-, Rendertest- und Durchsatz-Diagrammen ohne externe Bibliotheken.
  * **Designangleichung & kräftige Farbwelt:** Synchronisierung der CSS-Farbpaletten von `Dashboard.html` und `Diagnosebericht.html` auf Basis von `Stil.ps1` mit satten Badges, klaren Kontrasten und gestochen scharfer Typografie.
  * **Direktverlinkung zum Vergleichsdashboard:** Neue Schaltfläche in der Bericht-Navigation und im Benchmark-Vergleichsbereich verlinkt direkt auf das interaktive `Dashboard.html` mit dem aktuellen PC als vorausgewähltem Basissystem (`?system=...`).
* **Hotfix & Detailkorrekturen:**
  * **Optimierungsauswahl 'Leos Empfehlung':** `TaskbarEndTask` und `UefiNeustart` in `defaultLeoEmpfehlung` aufgenommen und Auswahllogik in der GUI abgesichert, sodass die Option bei Wahl des Presets zuverlässig markiert wird.
  * **Symbol für Modul 'Tools':** Eigenes Segoe MDL2-Symbol `\uE71D` (AllApps, 4 Kacheln) implementiert und an die linke Navigation übergeben (eindeutige Unterscheidung von der Wartungsseite `\uE90F`).
  * **System-Vorauswahl im Dashboard:** `Dashboard.html` wertet URL-Parameter `?system=` bzw. Hash-Fragmente aus und schaltet das Basissystem automatisch auf den angegebenen PC um.

## v3.32 (06.10.2026)

* **Dark-Mode-Feinschliff für die WinForms-Oberfläche:**
  * **Native dunkle Win32-Scrollbars:** Aktivierung des Windows-eigenen Fluent-Dunkelmodus für Scrollbars über `SetPreferredAppMode(2)` (ForceDark) und `SetWindowTheme(hWnd, "DarkMode_Explorer", null)`. Beseitigt grell-weiße Scrollbalken in Inhaltsbereichen (`content`), Navigationsleisten (`left`), `ListView`-Listen und `CheckedListBox`-Steuerelementen ohne Fremdbibliotheken oder Eingriffe ins Gesamtsystem.
  * **Eigene `DarkComboBox`-Komponente:** Ersatz der standardmäßigen WinForms-ComboBoxen durch eine vollständig darkmode-fähige Dropdown-Komponente mit sauber abgedunkeltem Hintergrund (`UI.Panel`), dezentem Rahmen (`UI.Line`), hochauflösend gezeichnetem Pfeilsymbol und owner-drawn Auswahlelementen im Fluent-Design.
  * **Dunkle Tabellenköpfe (`SysHeader32`):** ListView-Spaltenköpfe werden über `EnableDarkListView` im Dark Mode sauber abgedunkelt gezeichnet (`#1C1E20` mit dezentem Segmenttrenner und Beschriftung in Segoe UI Semibold), wodurch weiße Kopfzeilen in allen Tabellen entfallen.
  * **Optimierte Textkontraste & Deaktivierte Steuerelemente:** Deaktivierte Schaltflächen (wie "Entfernen") und Optionen nutzen ein eigens gezeichnetes Farbschema (`#8C919B` auf dezentem Panel-Hintergrund) anstelle des unleserlichen Windows-GDI-Schattendrucks ("schwarzer/grauer Text auf dunklem Grund"). Diagnose-Optionen schalten bei Klick im Vorgaben-Modus barrierefrei auf benutzerdefinierte Auswahl um.
* **Konsolidierung des Systemvergleichs:**
  * **Vollständige Dashboard-Ablösung:** Das interaktive Multi-System-Dashboard deckt nun alle Funktionen des älteren Vergleichssystems ab (Hardwaredaten im Direktvergleich, lückenlose Benchmark-Matrix mit Bestwert-Hervorhebung, Befunde-Gegenüberstellung und Multi-Kurven-Telemetrie).
  * **Bereinigung redundanter Pfade:** Die statische Vergleichsfunktion wurde aus der Benutzeroberfläche und der Befehlszeile nahtlos auf das interaktive Dashboard konsolidiert.
  * **Aktualisierte Vergleichsdatenbank:** Die Vergleichsseite bietet nun eine fokussierte, einheitliche primäre Aktionsschaltfläche ("Im Dashboard vergleichen") mit dynamischer Systemanzahlanzeige sowie ein angepasstes Kontextmenü.

## v3.31 (06.10.2026)

* **Multi-System-Vergleich im interaktiven Dashboard (N >= 2):**
  * Umstellung der starren 2-System-Auswahl auf flexible Multi-System-Selektion: Ein beliebiges Basissystem plus beliebig viele Vergleichssysteme über interaktive System-Chips mit Schaltflächen zur Schnellauswahl.
  * Vollständige Hardware-Spezifikationen im Direktvergleich: Übersichtstabelle aller gewählten Systeme nebeneinander (Rechnername, CPU, RAM, GPU, Datenträger, Betriebssystem, Mainboard, Installationsdatum) äquivalent zum klassischen Vergleichsbericht.
  * Vollständige Benchmark-Matrix: Synoptische Gegenüberstellung sämtlicher vorliegender Messwerte (CPU Single/Multi/AES/SHA/Deflate, RAM Lesen/Schreiben/Kopieren/Latenz, GPU FPS/1%-Low/0,1%-Low/Mikroruckler, Datenträger sequentiell und 4K) mit automatischer Bestwert-Hervorhebung (`👑 Bestwert`).
  * Synoptischer Befund-Vergleich: Gegenüberstellung aller Diagnose-Befunde (Kritisch, Warnungen, Hinweise) aufgeschlüsselt nach den verglichenen Systemen.
  * Interaktiver Canvas-Chart für mehrere Systeme: Umschaltbare Takt- und Temperaturkurven (Temperatur-Modus, Takt-Modus, Einzel-Detailansicht) mit Farbcodierung je System und simultanem Multi-System-Tooltip beim Überfahren mit der Maus.
* **Paralleler Betriebsmodus in der Oberfläche:**
  * Gleichberechtigte Koexistenz beider Vergleichswege in der Toolbar und im Kontextmenü der Vergleichsseite:
    * *Vergleichen (Klassisch)* erzeugt den bewährten statischen `Vergleichsbericht.html`.
    * *Interaktives Dashboard* übergibt alle angehakten Systeme an `Show-BenchDashboard` und öffnet das interaktive Dashboard mit vorausgewählten Systemen.
* **Nativer Dark Mode für die MiniBench-App (DiagGui.cs):**
  * Dynamisches Farbsystem in `DiagGui_Steuerelemente.cs` (`UI.IsDark`, `UI.SetTheme(bool dark)`): Saubere Umschaltung zwischen hellem Modus (`#F9F9FB`, `#FFFFFF`, `#1C1D1F`, `#5F6368`, `#E5E7EB`, `#161E2E`) und augenschonendem dunklem Modus (`#18191A`, `#242526`, `#F5F6F7`, `#9CA3AF`, `#3A3B3C`, `#121314`) inklusive angepasster Statusfarben und Steuerflächen.
  * Titelleisten-Umschalter: Diskreter Theme-Schalter (â˜€ï¸/ðŸŒ™) in der Kopfzeile neben der Versionshistorie mit Mouseover-Tooltip (`Tip`).
  * Windows DWM Immersive Dark Mode: Dynamische Umschaltung der Windows-Fensterleiste via `DwmSetWindowAttribute` (`DWMWA_USE_IMMERSIVE_DARK_MODE`).
  * Einstellungs-Persistierung: Speicherung der gewählten Theme-Präferenz in `Minibench-Daten/Einstellungen.json` mit automatischem Fallback auf das Windows-Systemdesign (`AppsUseLightTheme`).
  * Flackerfreie Neuzeichnung durch rekursive Steuerelement-Aktualisierung und Doppelpufferung.
* **Build-Prozess & Git-Automatisierung:**
  * Erweiterung von `Bauen.cmd`: Nach erfolgreichem Bau und bestandenen Tests wird das Git-Repository geprüft, Quell- und Dokumentationsdateien gestaged und ein lokaler Release-Commit formatiert erzeugt.

## v3.3 (06.10.2026)

* **Interaktives Benchmark- & Diagnose-Dashboard:**
  * Vollständig offline-fähiges HTML5-Dashboard (`Dashboard.html`) mit reinem Vanilla-JS und modularem CSS ohne externe CDN-Abhängigkeiten.
  * Neue PowerShell-Integrationsfunktionen in `src/Bericht/Bausteine_Dashboard.ps1`: `Export-BenchDashboardData` (aggregiert Datenbankläufe, Systemmetadaten, Benchmark-Keys, Disk-Werte und Telemetrie), `Get-BenchDashboardHtmlTemplate`, `New-BenchDashboardHtml` und `Export-BenchDashboardHtml`.
  * Integration in GUI und CLI: Schaltfläche *Dashboard* mit Tooltip auf der Vergleichsseite in `DiagGui_Vergleich.cs` sowie CLI-Parameter `-Dashboard` und `-DashboardExport <Pfad>`.
* **Dual-Axis Telemetrie-Visualisierung (Pure Canvas):**
  * Hochpräziser interaktiver 2-Achsen-Canvas-Chart für Takt (GHz/MHz) und CPU-Temperatur (°C) über den Lasttest-Zeitverlauf.
  * Automatische Extraktion und Dekomprimierung von `Lasttest-Verlauf.csv` aus den Berichts-Anhängen (`Anhang.zip`).
  * Visuelle Warnbalken und Markierungen bei thermischer oder leistungsbezogener Prozessordrosselung (Thermal / Power Throttling) sowie TjMax-Referenzlinie.
  * Flüssige Hover-Fadenkreuze und Tooltip-Karten an der Cursor-Position mit exakten Sensor- und Taktratenwerten.
* **Fluent 2 / Wintoys-UI & Systemvergleich:**
  * Designkonforme Umsetzung im Fluent 2-Design: Karten mit dezentem 1px-Rahmen (`#E5E7EB`), sanften Rundungen (8–10 px) und Windows 11-Akzentblau (`#0067C0`).
  * Responsiver Theme-Switch (Dark Mode `#202020` / Light Mode `#F9F9FB`) mit `localStorage`-Persistierung.
  * Interaktive Systemauswahl: Beliebiges Zielsystem aus der lokalen Datenbank gegen alle 5 integrierten Referenzsysteme (Desktop High-End, Desktop Mittelklasse, Mini-PC, Notebook Standard, Workstation Mobil).
  * Prominente Score-Kacheln für Gaming, Büro/Desktop und Workstation sowie Komponenten-Pillen mit farblicher Trendbewertung (Grün bei Zuwachs, Rot bei Abfall).
* **UI-Bereinigung & Barrierefreiheit (Navigation & Vergleichsseite):**
  * Aufgeräumte Vergleichsdatenbank: Wartungs- und Importwerkzeuge in eine obere Werkzeugleiste (`topTools`) direkt unter dem Datenbankpfad verlegt.
  * Fokussierte Haupt-Aktionsleiste am unteren Fensterrand mit 4 Kernaktionen (*Vergleichen*, *Dashboard*, *Name ändern ...*, *Entfernen*) sowie nativem Rechtsklick-Kontextmenü für alle Zeilenaktionen.
  * Navigationsleiste ohne Untertitel-Clipping: Kurzbeschreibungen von den NavItem-Buttons entfernt, um Textabschneiden bei hohen Display-Skalierungen (150 % / 200 %) zu verhindern; Standard-Fluent-Höhe von `UI.S(40)` mit zentrierten Segoe-Icons und Checkboxen; vollständige Modulbeschreibungen weiterhin als Hover-Tooltips verfügbar.
  * Fehlerbehebung Systemvergleich im Dashboard: Beseitigung einer Namenskollision bei `$idleSens` in `Export-BenchDashboardData`, strikte Typisierung von System-IDs und defensiver String-ID-Abgleich im Frontend-JavaScript.

## v3.2 (06.10.2026)

* **Fluent 2 / Wintoys-Look & Design-Modernisierung:**
  * Modernes Windows 11 Fluent 2-Farbschema: Hintergrund `#F9F9FB`, weiße Karten mit feinem 1px-Rahmen (`#E5E7EB`), Windows 11-Akzentfarben (`#0067C0`, Hover `#005A9E`, Active `#004F8A`, Auswahl `#EBF3FB`) und weiche Pastell-Badges.
  * Neues `ToggleSwitch`-Steuerelement: Pillenförmige Spur (`UI.S(20)` Höhe, `UI.S(38)` Breite), runder Schieber mit dezentem Schatten, Windows-Akzentfüllung im aktiven Zustand, barrierefreie Tastaturbedienung mit Leertaste und Tooltip-Unterstützung.
  * Neue `FluentCard`-Komponente: Kartenansicht für Optionen im Wintoys-Stil mit Segoe-Symbol, Titel, Untertitel und eingebetteten Toggle-Schaltern oder Aktionsschaltflächen (Umschaltung per Klick auf die Karte).
  * Gestochen scharfe Segoe-Icons: Einbindung von `Segoe Fluent Icons` (mit Fallback auf `Segoe MDL2 Assets`) für Navigation und Hardware-Kategorien.
  * Modernisierte Navigation (`NavItem`): Windows 11-Sidebar-Stil mit 6 px Eckenrundung, aktivem 3 px-Akzentbalken, sanftem Auswahlhintergrund und Segoe-Icons.
* **Windows 11 DWM-Integration & Notebook-Sicherheit:**
  * Echte Windows 11-Fensterabrundung über DWM P/Invoke (`DWMWA_WINDOW_CORNER_PREFERENCE = 33`, `DWMWCP_ROUND = 2`).
  * Saubere DPI-Initialisierung über `SetProcessDpiAwarenessContext(-4)` (PerMonitorV2) und `SetProcessDpiAwareness(2)` ohne das veraltete `SetProcessDPIAware()`.
  * Dynamische Fensterberechnung anhand des sichtbaren Arbeitsbereichs (`WorkingArea * 0.94` Breite, `WorkingArea * 0.88` Höhe) und `MinimumSize` von `860x540` px gegen Überlauf auf 1080p-Notebooks bei 150 % Skalierung.
* **Zentraler DPI-Helper & Tabellen-OwnerDraw:**
  * Zentraler DPI-Helper in `UI` mit `UI.DpiScale`, `UI.S(px)` und `UI.SF(px)`.
  * Vollständig responsive Seiten Versionen, Änderungen und Vergleichsdatenbank mit `DockStyle.Fill` und automatischer Restbreiten-Ausfüllung der ListViews.
  * Tabellen-OwnerDraw in der Laufansicht mit skalierter Zeilenhöhe (`34 px`), zentrierten Badge-Pillen und verbreiterten Messwertbereichen (`48 px`) für WinSAT- und Index-Balken (`8 px` Höhe).

## v3.1 (05.10.2026)

* **Vergleichsseite & Deserialisierung:** Fehlerbehebung beim Laden von Systemen in der Benutzeroberfläche; strukturierte Fehlerbehandlung und Logging im JSON-Parser (`DbEntry.Load`).
* **Eingebettete Referenzdaten:** Fünf anonyme Referenzprofile (Desktop High-End bis Notebook Standard) direkt im Skript eingebettet; automatisches Entpacken bei leerem Datenbankordner für sofortige Systemvergleiche ab dem Erststart.
* **Prozessor-Benchmark (CPU-Regression behoben):** Verbindlicher Start über Windows PowerShell 5.1; Beseitigung von RyuJIT-Laufzeitverlangsamungen und Sensor-Abfragekollisionen unter Last.
* **Grafik-Benchmark (Robustheit bei niedrigen Bildraten):** Fehlerbehebung beim Rendertest auf Einsteiger- und Mobil-GPUs (z. B. Intel UHD Graphics 620 auf Dell-Notebooks); kein Verwerfen von Messwerten bei aktiver Vorschau; Fallback-Erkennung und erweiterte Direct3D 11 Feature-Levels (11_1, 9_3) für Hybrid-Grafiksysteme.

## v3.0 (05.10.2026)

* **Sicheres Schritt-Überspringen:** Gezieltes Überspringen langwieriger Einzelschritte (`-Skippable`) mit dynamischer Freigabe (`@@SKIP_ALLOWED`) und geordnetem Hintergrund-Job-Abbruch.
* **Frametime-Latenzen:** Erfassung von 0,1 %-Low FPS und Mikroruckler-Anteil (Frames über 50 ms) in Messwerten, Kurventabellen und HTML-Bericht.
* **Benchmark-Detailtabellen:** Bereinigte Darstellung im HTML-Bericht mit bewährter tabellarischer Struktur (Messung, Wert, Index, Referenz, Vergleich, Ergebnis) bei Beibehaltung des Gesamtleistungs-Banners und der Profilkarten.
* **Referenzprofile:** Fünf bereinigte Referenzsysteme als Standardauswahl; Desktop Mittelklasse dient als Standard-Vergleich.

## v2.95 (05.10.2026)

* **Anonyme Vergleichsdaten fest eingebaut:** Fünf bereinigte Referenzsysteme von Desktop High-End bis Notebook Standard werden bei der Ersteinrichtung automatisch in die lokale Vergleichsdatenbank kopiert.
* **Gesamtleistungs-Banner:** Prominente Leistungskarte im Header des HTML-Berichts mit Gesamtprozentwert relativ zum Referenzsystem.
* **Benchmark-Darstellung im UserBenchmark-Stil:**
  * Drei Nutzungsprofile (Gaming, Büro/Desktop, Workstation) mit gewichteten geometrischen Mittelwerten und Bewertungswörtern.
  * Prominente Komponenten-Köpfe in den Benchmark-Details mit genauer Hardwarebezeichnung, Prozentwert und Referenzbalken.
  * Modernes Spalten-Layout für Messgrößen von Prozessor, Arbeitsspeicher und Grafikkarte.
* **Wartung & Bedienung:**
  * Standardauswahl im Modul Wartung auf risikoarme Bereinigungen vorkonfiguriert.
  * Schnellwahlschalter „Übliche Auswahl“ und „Alle abwählen“ direkt über die Maßnahmenliste versetzt und mit Tooltips versehen.
  * Neue Schaltfläche „Diesen Schritt überspringen“ während des Durchlaufs mit Ereignis `@@SCHRITT_UEBERSPRINGEN`.
* **Minidump Crash Inspector:** Binäre Erkennung und Analyse von Windows-Absturzabbildern (`.dmp`) inklusive Bugcheck-Mapping und Reparaturempfehlungen in Diagnose, Bericht und KI-Datei.
* **Grafiktreiber-Gesundheitscheck:** Überprüfung auf Microsoft Basic Display Adapter, Alter des Treibers (> 18 Monate) und Treiberabstürze (Event ID 4101) mit DDU-Empfehlung.
* **Durchlaufzeit-Optimierung:** Konsequente Nutzung von Zwischenspeichern (`Get-CimCached`) für unveränderliche WMI- und CIM-Systemabfragen.

## v2.9 (05.10.2026)

* **ARM64 & High-DPI:** Hardware-Erkennung mit ARM64-Unterstützung und Warnhinweisen; Per-Monitor V2 DPI-Awareness im Anwendungsmanifest.
* **Modularisierung:** Aufteilung der C#-Oberfläche in spezialisierte Teilklassen für Steuerelemente, Modelle, Vergleich und Seiten.
* **Wartungsmodul:** Reparaturmodul in Wartung umbenannt mit 22 eigenständigen Wartungsschritten und Bereinigung der Redundanzen im Optimierungskatalog.
* **Preset Leos Empfehlung:** Neues Standard-Preset für Windows-Optimierungen.
* **Neugewichtung:** Doppelte Gewichtung von CPU und GPU sowie dreifache Gewichtung der gemessenen Renderleistung im Gesamtergebnis.
* **Vergleichsseite:** Editierbare Systembezeichnungen und interaktive Spaltensortierung in der Vergleichsdatenbank.

## v2.8 (03.10.2026)

* **Modul Optimierung:** 163 native Einstellungen in 14 Kategorien mit Vorlagen (Minimal, Standard, Erweitert), Wiederherstellungspunkt und Rückgängig-Funktion.
* **Sensoren ohne LibreHardwareMonitor:** Fallback auf Windows- und Treiberquellen für GPU-Temperatur, Takt, Lüfter und Auslastung.
* **Berichtsverbesserungen:** Diagramme ohne überlappende Texte, WinSAT-Entkopplung von Benchmark-Unterbrechungen, NVMe-Klassenschätzung.

## v2.7 (03.10.2026)

* **Bedienung & Barrierefreiheit:** Erklärung aller Bedienelemente per Maus-Tooltip.
* **Sensoren im Benchmark:** Durchgehende Aufzeichnung von Temperatur, Takt und Leistungsaufnahme während aller Messungen.
* **Datenpflege & Archivierung:** Automatische Archivierung älterer oder unvollständiger Läufe; Quell- und Build-Archivierung in `Bauen.cmd`.
* **Versionsansicht:** Neue Informationsseite mit vollständiger Versionshistorie im Programm.

## v2.67 (03.10.2026)

* **Gleichmäßige Last im eigenen Prozess:** Auslagerung von CPU- und RAM-Last in einen separaten PowerShell-Hintergrundprozess ohne Unterbrechungen durch Speicherbereinigung.
* **Optimierte Rechenschleifen:** Sinus-Berechnung als Polynom ohne wiederholte Bibliotheksaufrufe.

## v2.66 (03.10.2026)

* **Unterbrechungsmessung:** Protokollierung von Latenzspitzen über 50 ms während Last- und Benchmarks.
* **Robustes Sensor-Polling:** Toleranz bei verspäteten Abfragen und asynchrones Auslesen von Datenträgern.
* **Erweiterter KI-Auftrag:** Bereitstellung vollständiger PowerShell-Befehle und Klickpfade in der Analyse-Datei.

## v2.65 (02.10.2026)

* **Praxistest-Anpassungen:** Vollständige GPU-Messwerte, RAM-Stresstest im Hintergrund, flüssige Rendervorschau und Warnung bei aktiver Bildratengrenze.
* **Flexibler Lasttest:** Frei wählbare Dauer ab 2 Minuten und gezielte Auswahl der Grafikeinheit.

## v2.6 (02.10.2026)

* **Direct3D 11 Rendertest:** Eigener hardwarebeschleunigter 3D-Test zur Erfassung realer Bildraten.
* **Schneller Modus:** Parallele Ausführung von Routineprüfungen zur drastischen Verkürzung der Gesamtlaufzeit.
* **Zero-Footprint & Temp-Ausführung:** Vollständiger Betrieb im temporären Verzeichnis zur Entlastung des USB-Sticks.

## v2.4 (02.10.2026)

* **Hardware-Vertiefung:** Trennung von dedizierter und integrierter Grafikkarte, exakte Taktmessung über PDH, Akkubericht mit Verschleißanalyse und Standby-Sperre.

## v2.3 (01.10.2026)

* **Sensor-Integration:** Einbindung von LibreHardwareMonitor und PawnIO-Treiber mit Sicherheitsprüfungen und Hash-Validierung.
* **Echtzeitüberwachung:** Neuer Reiter für Live-Sensordaten und Drosselnachweis unter Volllast.

## v2.2 (01.10.2026)

* **Modulare Architektur:** Quelltextaufteilung (`src/`), Modulverträge (`Vertrag.psd1`), Risikoklassifizierung aller Aktionen und Pester-Testsuite.
* **Reversibilität:** Strukturiertes Änderungsprotokoll mit Rollback-Funktion.

## v2.0 - v2.1 (01.10.2026)

* **Leos Minibench:** Einführung des Namens, Single-File-EXE für USB-Betrieb, Diagnose-, Benchmark-, Lasttest- und Reparaturmodule sowie HTML-/KI-Berichte.

## v1.8 (30.09.2026)

* **Gruppierter Benchmark und Referenz:**
  * Der Benchmark ist in vier ausklappbare Blöcke gegliedert, im Bericht und in der Oberfläche. Laufwerke stehen kompakt in einer Zeile pro Laufwerk. Neue Messungen:
  * CPU: AES-256, SHA-256, Kompression
  * RAM: Kopieren
  * GPU: PCIe-Anbindung, Grafikspeicher
  * Laufwerke: 4K schreiben

## v1.7 (29.09.2026)

* **Benchmark-Korrektur und schlankere Ausgabe:**
  * Fehler behoben, durch den nur die CPU gemessen wurde. Jeder Teil des Benchmarks läuft jetzt abgesichert für sich. Die Ausgabe ist entschlackt: Im Ordner liegen nur noch der HTML- und der Textbericht, alles andere steckt in Anhang.zip.

## v1.6 (28.09.2026)

* **Benchmark und Lasttest:**
  * Benchmark für CPU (Einzel- und Mehrkern, Takt), RAM (Lesen, Schreiben, Latenz), GPU (WinSAT) und Laufwerke (sequentiell und 4K, ohne Windows-Cache). Jeder Wert bekommt einen Index für seine Hardwareklasse und wird mit früheren Läufen verglichen. PCIe-Anbindung von Grafikkarte und NVMe wird geprüft. Lasttest mit wählbarer Dauer, Takt- und Temperaturkurve, Drosselungserkennung und Abbruchknopf.

## v1.5 (27.09.2026)

* **Kurztest und neues Design:**
  * Kurztest-Modus, der alles Langwierige überspringt. Die Oberfläche ist komplett überarbeitet, mit Kacheln, Statuskarten und Reitern, und öffnet sich im Vordergrund. Die exe fordert Administratorrechte selbst an. Dazu Korrekturen aus dem Code-Review.

## v1.4 (26.09.2026)

* **Oberfläche und HTML-Bericht:**
  * Optionale grafische Oberfläche mit Live-Befunden, Testergebnissen und Protokoll. Grafischer Endbericht als HTML mit Hell- und Dunkelmodus. Ein Build-Skript kompiliert die exe direkt auf dem Desktop, ganz ohne Download.

## v1.3 (25.09.2026)

* **Absturzsicherheit und Korrekturen:**
  * Checkpoints werden direkt auf die Platte geschrieben, damit sie auch einen Absturz überstehen. Nach einem abgebrochenen Lauf startet eine Absturzanalyse: Bluescreen-Stoppcode, Kernel-Power 41, WHEA-Fehler und der Schritt, in dem der PC ausfiel. Neue Option Absturzanalyse (-AnalyzeLastRun). Behoben wurden die Fehler aus dem ersten Praxislauf: Auswertung von SFC, Fehlalarme bei NTFS und Store-Apps, SMART-Meldung, Firmwaretyp und Konsolenkodierung.

## v1.2 (24.09.2026)

* **Kodierung:**
  * Das Skript repariert sich selbst, wenn die UTF-8-Kennung (BOM) beim Kopieren verloren geht. Hashtable-Schlüssel mit Umlauten stehen jetzt in Anführungszeichen.

## v1.1 (23.09.2026)

* **Starten und Fortschritt:**
  * Start-CMD mit Menü und eine exe als Starter. Die Administratorrechte holt sich die CMD selbst, und das Fenster bleibt bei Fehlern offen. Klare Fortschrittsbalken für den Gesamtlauf und den einzelnen Schritt.

## v1.0 (22.09.2026)

* **Grundversion:**
  * Diagnoseskript für Windows 11. Es erfasst die Hardware und das System: Firmware, TPM, BitLocker, CPU, RAM-Module, GPU, Datenträger, SMART, Akku, Netzwerk, Treiber, Updates, Sicherheit, Autostart und Software. Dazu kommen Tests: WinSAT, chkdsk-Onlinescan, DISM und SFC, Defender-Schnellscan, SMART-Langtest, RAM-Mustertest, CPU-Stabilitätstest, Netzwerk- und Energieanalyse sowie die Auswertung der Ereignisprotokolle. Der komplette Bericht landet in der Zwischenablage und als Textdatei auf dem Desktop.
