# Leos Minibench: Arbeitsrahmen für jede neue Version

Gilt für jeden Agenten, der an Leos Minibench arbeitet (Claude, Antigravity). Erst lesen, dann ändern.
Den aktuellen Stand, den Aufbau der Oberfläche, offene Befunde, abgelehnte Vorschläge und Fallstricke beschreibt
Doku\Projektstand.md. Wer eine Version abschließt, aktualisiert diese Datei, damit der nächste Agent dort weitermachen
kann. Sie bleibt kurz: Was eine Version geändert hat, steht in CHANGELOG.md und Doku\Änderungen_vX.Y.txt.

## Ordner und Aufbau

src                 Quelltext. Reihenfolge der Teile in src\Bauplan.txt. Kern in src\Kern, Berichte in src\Bericht,
                    Module je Ordner src\Module\<Name> mit Vertrag.psd1 (Modulvertrag) und Ablauf.ps1,
                    Oberfläche in src\Oberflaeche (C#, Teile in der Reihenfolge aus Oberflaeche.ps1): DiagGui.cs als Rahmen
                    mit den using-Zeilen, eine Datei je Seite (DiagGui_<Seite>.cs, Teilklasse DiagGui), Bewegung.cs,
                    DiagGui_Steuerelemente.cs (Klasse UI), Übersicht in Doku\Projektstand.md,
                    Versionshistorie in src\Oberflaeche\Versionen.cs, Sensoren in src\Kern\Sensoren.ps1 und .cs,
                    Geräteliste in DiagGui_Geraete.cs, Ergebnisseite mit LaufBericht.cs, BefundHilfe.cs, Leinwand.cs, Diagramme.cs, Verbrauch.cs,
                    Datenpflege in src\Kern\Datenpflege.ps1, Softwarepakete (winget) in src\Kern\Softwarepakete.ps1,
                    Laufdatei (einzige Ausgabedatei je Lauf, ab v4.24) in src\Kern\Laufdatei.ps1, HTML auf Knopfdruck in BerichtHtml.cs,
                    Netzlaufwerk (Abgleich, Entfernen, Umbenennen von Läufen) in src\Kern\Ablage.ps1.
Bauen.cmd           fügt src zu Aktueller Build\LeosMinibench.ps1 zusammen, führt die Tests aus, übersetzt die Oberfläche vorab,
                    baut die .exe damit, schreibt
                    Stand.txt, passt README.md an (Version, Testanzahl), verschiebt den vorigen Build nach
                    Archiv\v<alte Version>, räumt Aktueller Build\Minibench-Daten auf, committet nach bestandenen
                    Tests lokal (Nachricht aus Versionen.cs). Übertragen nach GitHub mit Veroeffentlichen.ps1.
                    Bauen.cmd ohnetests baut ohne Tests und ohne Commit.
Veroeffentlichen.ps1 überträgt main und Tag, richtet gh ein und erstellt das GitHub-Release (LMB.exe als Anhang, SHA-256-Zeile für die
                    Update-Funktion, Text aus CHANGELOG.md). Ab v4.03.
Aktueller Build     nie von Hand ändern, entsteht bei jedem Bau neu. Inhalt kommt auf den USB-Stick.
tests               Pester-Tests nach Fachgebieten (keine Dateien je Version): Ablage, Ablauf, Aenderungen, Aufbau, Auswertung,
                    Bericht, Datenbank, Lauf (Gesamtläufe, nur mit -Gesamtlauf), Messung, Modulvertrag, Oberflaeche,
                    Optimierung, Praxistest, Release, Risiko, Sensoren, Werkzeuge. Testdaten unter tests\Daten.
                    Start: Testen.cmd, einzelne Dateien: Testen.cmd -Datei Oberflaeche,Release.
                    Auf ULB-PC10039 läuft Pester 6.2, auf TORRENT 6.3 (Benutzerprofil); die Tests müssen mit Pester 5 und 6 laufen.
                    Die Oberfläche wird je Testlauf einmal übersetzt (Get-GuiUebersetzung in tests\Hilfen.ps1) und mit
                    tests\Daten\Oberflaeche\GuiSelbsttest.cs geprüft; neue Verhaltensprüfungen der Oberfläche dort.
                    Aufnahmen aller Seiten hell und dunkel: tests\Aufnahmen.ps1 (nach Änderungen an der Oberfläche ansehen).
                    Linux-Sandbox (Claude): pwsh -NoProfile -File tests/Sandbox_Testen.ps1 [-Files A.Tests.ps1,...] mit
                    dem Pester-Nachbau tests\Sandbox\PesterNachbau.ps1 (verhält sich bei Mock wie Pester 6), mcs/mono.
Doku                Änderungen_vX.Y.txt, Versionshistorie.txt, Projektstand.md, Beispiele, Screenshots.
_aufnahmen          Aufnahmen der Oberfläche aus Umbauten, je Umbau ein Ordner; aufheben (Wunsch von Leonardo) und vor
                    Änderungen an der Oberfläche vergleichen. Zeigen Gerätenamen, deshalb über .gitignore ausgenommen.
Archiv\vX.Y         Sicherung jeder abgelösten Version (legt Bauen.cmd an).
Minibench-Daten     Datenordner neben der exe: Berichte, Datenbank (JSON, PC-Diagnose-DB/2), Tools mit Manifest
                    Tools.json (SHA-256), Cache, Laufzeit, Änderungen (Änderungsprotokoll), Abgleich, Archiv. Liegt immer
                    auf dem Stick. Ein NAS ist nur Spiegel: Netzwerk.json (Pfad, Benutzer, nie ein Kennwort) steht nur hier,
                    abgeglichen wird nur über Aktualisieren (Kern\Ablage.ps1). Der Start greift nie auf das NAS zu.

## Feste Vorgaben
1. Windows PowerShell 5.1 und C# 5 (Add-Type, mcs -langversion:5 zum Prüfen). Keine Installation nötig, läuft vom Stick.
2. Oberfläche und Arbeitsprozess sprechen über @@-Zeilen (Ereigniskanal). Neue Ereignisse dokumentieren und in der
   Oberfläche auswerten (Aufbau.Tests.ps1 prüft, dass jede gesendete Art ausgewertet wird).
3. Jede Systemänderung bekommt eine Risikostufe (Lesen, Ändern, Eingriff, Zerstörend) und einen Eintrag im
   Änderungsprotokoll mit Gegenbefehl, damit die Seite Änderungen sie rückgängig machen kann. Das gilt auch für
   Installationen (winget), Netzlaufwerke und Werkzeugstarts aus der Oberfläche.
4. Keine Reste auf fremden PCs: Rückstandskontrolle am Laufende. Der Nutzer kann Hilfswerkzeuge je Gerät behalten.
5. Fremdwerkzeuge nur portabel, frei weitergebbar und mit fester Prüfsumme im Manifest.
6. Texte in Oberfläche und Bericht auf Deutsch, sachlich und unpersönlich (weder du noch Sie), ohne Umgangssprache, ohne
   Versionsangaben in Hinweisen, ohne Spiegelstriche als Aufzählung, ohne Werbesprache.
7. Messungen (Benchmark, Lasttest) laufen nie parallel zu anderer Last.
8. Jedes neue Bedienelement bekommt einen Hinweis beim Überfahren (Tip(...)); Oberflaeche.Tests.ps1 prüft das.
9. Macht eine Änderung Lasttestergebnisse unvergleichbar, $script:MessreiheAb in Kern\Datenpflege.ps1 anheben.
   Betrifft eine Änderung Benchmarkwerte, vorher mit Leonardo klären, ob ältere Läufe ins Archiv sollen.
10. Neue Textdateien als UTF-8 mit BOM und CRLF anlegen (Windows PowerShell 5.1 liest Dateien ohne BOM als ANSI).
    Ausnahme: .cmd-Dateien ohne BOM (cmd.exe liest die BOM als Zeichen der ersten Zeile).
11. Berichte und Dashboard zeigen nur gemessene Werte; fehlen Messwerte, steht das da. Nichts synthetisieren.
12. Werte aus Datenbank, WMI oder Dateinamen in HTML und JavaScript immer maskieren.
13. Neuer Startparameter, der einen Hilfsmodus der Oberfläche startet: in den Sondermodus-Bedingungen von
    Oberflaeche.ps1, Grundgeruest.ps1, Testroutinen.ps1 und Sensoren.ps1 ausschließen und einem Modulvertrag oder der
    Liste $general in Modulvertrag.Tests.ps1 zuordnen. Hilfsmodi, die schon in ihrem eigenen Kernteil mit exit enden
    (-Datenpflege, -Abgleich, -Entfernen, -Umbenennen), brauchen den Ausschluss nicht; braucht der Modus keine
    Administratorrechte, in Kern\Adminrechte.ps1 eintragen.
14. Nutzerdaten nie löschen, sondern ins Archiv des Datenordners verschieben (Datenpflege, Entfernen, Abgleich).
15. Jeder neu erzeugte Dialog (`new Form()`) ruft `UI.ThemeDialog(f)` auf, um Hintergrund, Vordergrund und Kind-Elemente
    in beiden Farbschemata (Hell und Dunkel) konsistent und ohne schwarze Schrift auf dunklem Grund darzustellen.
16. Jede Wartungsmaßnahme in `src\Module\Wartung\Vertrag.psd1` gehört einer der vier Gruppen an (Systemdateien und
    Komponentenspeicher, Bereinigung und Speicherplatz, Windows Update, Netzwerk und Zeit, Dienste, Geräte und Energie)
    und führt diese als 12. Feld in der Vertragszeile.
17. CPU-Anzeigenamen in Berichten, Systemvergleich und Dashboard werden über `Get-CpuAnzeigename` bzw. äquivalente
    C#-Regeln vom Herstellerballast und Taktsuffixen befreit ("Ryzen 5 7600X", "Core i5-8265U"). Interne Rohdaten
    in der Datenbank und Metrikschlüssel bleiben unverändert.
18. Als Referenz für Vergleiche und Prozentwerte dient eine gespeicherte Referenzdatei (z.B. Referenz.json, Referenz_Desktop.json,
    Referenz_Notebook.json), nicht ein dynamischer Medianwert zur Laufzeit. Die Aktualisierung erfolgt kontrolliert auf
    Knopfdruck oder über `-MedianAktualisieren`. Welche Referenz gilt, wählt der Nutzer auf der Ergebnisseite
    (Einstellung „Referenz“, ab v4.21). Die Prozentrechnung steht zweimal, in Referenz_Vergleich.ps1 und Referenz.cs:
    immer beide ändern (Auswertung.Tests.ps1 vergleicht sie).
19. Einheitliche Fachbegriffe (Glossar, sichtbare Texte ab v4.26): *Prüfung* = eine Programmausführung (bis v4.25 „Lauf“; im
    Quelltext, in Dateinamen, Parametern und Datenbankfeldern bleibt Lauf); *Prüfpunkt* = Einzelschritt der Diagnose;
    *Ergebnisdatei* = Lauf_*.txt; *Exportieren* (nicht Weitergeben); *ausgewählt* (nicht angehakt); *System / Gerät* = ein physischer PC;
    *Modul* = Hauptbestandteil (Diagnose, Benchmark, Lasttest, Wartung, Optimierung); *Aufgabe* = Einzelschritt in der Wartung;
    *Einstellung* = Option in der Optimierung; *Vorlage* = gespeicherte Gesamtauswahl (der Begriff „Voreinstellung“ entfällt);
    *Ablauf* = gewählte Module in Ausführungsreihenfolge.
20. Jede Seite der Oberfläche steht in einer eigenen Datei DiagGui_<Seite>.cs ohne using-Zeilen (die stehen nur in
    DiagGui.cs). Keine Datei außer DiagGui_Steuerelemente.cs wächst über 2000 Zeilen (Oberflaeche.Tests.ps1 prüft das).
21. Akzentflächen und Verweise nutzen UI.Accent, AccentHover, AccentActive, AccentDark, AccentSoft und OnAccent, keine
    festen Farbwerte: Die Akzentfarbe ist wählbar (Einstellungen). Jede neue Akzentfarbe muss in beiden Farbschemata
    4,5:1 erreichen (Selbsttest Akzent.Farben).
22. Bewegung nur über Bewegung.Starte: höchstens 700 ms, endet im Zielzustand, zeigt ohne Erlaubnis (Einstellung,
    Windows ohne Animationen, Remotesitzung) sofort den Endstand. Keine eigenen Zeitgeber für Übergänge.
23. Vorschläge, die Leonardo abgelehnt hat, stehen in Doku\Projektstand.md (Abgelehnte Vorschläge): nicht umsetzen und
    nicht erneut vorschlagen.
24. Ein Lauf schreibt in seinen Berichtsordner genau eine Datei (Lauf_*.txt). Neue Ergebnisse kommen dort hinein, nicht in
    eine weitere Datei; Personenbezogenes meldet Add-Private, damit es als Platzhalter darin steht.

## Regeln für Tests
1. Nach Fachgebiet, nicht nach Version. Verhaltenstests (Funktion im Testmodul aufrufen, Ergebnis prüfen) vor Regex auf
   den Quelltext; Regex nur für echte Verträge (Parameter, Ereignisse, Projektregeln).
2. Bekannte, noch offene Fehler als Test mit -Skip und Kommentar "bekannter Fehler, Behebung offen" festhalten; mit der
   Behebung das -Skip entfernen.
3. Pester 6: Jede Attrappe mit -ParameterFilter braucht in derselben Datei eine Vorgabe-Attrappe ohne Filter für denselben
   Befehl. Ohne passende Attrappe ruft Pester 6 nicht den echten Befehl, sondern bricht ab (Aufbau.Tests.ps1 prüft das).
4. PS 5.1: Ein einzelnes [pscustomobject] hat kein .Count. Ergebnisse von Funktionen, die Listen liefern, immer mit @()
   einsammeln: $f = @(Funktion ...). Nie return ,$x verwenden.
5. PS 5.1: Group-, Where-, Sort-Object mit Eigenschaftsnamen finden keine Hashtable-Schlüssel (Skriptblöcke nutzen);
   Get-ChildItem -Include wirkt ohne -Recurse oder Platzhalter nicht. Dateien immer mit Encoding UTF8 lesen.
6. Das Testmodul nie mit dem ganzen Teil Kern\Datenordner.ps1 laden (der Teil ruft beim Laden Resolve-DataDir auf),
   sondern einzelne Funktionen. Externe Programme (winget, net.exe, nvidia-smi, powershell.exe) mocken.
7. Temporäre Ordner je Prozess anlegen (PID im Namen), nie fest; C#-Teile je Testlauf höchstens einmal übersetzen,
   unter Windows im Kindprozess. Windows-Befehle, die es unter Linux nicht gibt, per Mock ersetzen; nur wenn ein Test
   zwingend Windows braucht: Set-ItResult -Skipped mit Test-IstWindows.

## Git
Repository: https://github.com/miniLeonardo/MiniBench (Zweig main). Bauen.cmd committet nach bestandenen Tests lokal,
Veroeffentlichen.ps1 überträgt main und den Tag vX.Y. Jede Version ein Commit "Release vX.Y: <Titel aus Versionen.cs>". Vor der Arbeit
git log seit dem in Doku\Projektstand.md genannten Commit lesen.

## Vorgehen in jedem Chat
1. Zuerst lesen: dieses Dokument, Doku\Projektstand.md, Doku\Änderungen der letzten Version, git log und die
   betroffenen Teile in src. Erst danach ändern.
2. Bei zwei sinnvollen Lösungswegen kurz nachfragen, sonst begründet entscheiden.
3. Für jede neue Funktion Pester-Tests ergänzen und mit Testen.cmd (Windows) bzw. der Sandbox laufen lassen.
   "Alle Tests bestanden" nur schreiben, wenn ein Lauf das belegt, mit Zahlen.
4. Vor der Übergabe Codeprüfung auf Fehler, gefundene Fehler im Abschnitt "Gefunden und behoben" der Änderungsdatei nennen.

## Planung im Nextcloud-Deck (Claude)
Leonardos zentraler Planungsort ist das Deck seiner Nextcloud (Board "PC DiagnoseBench", ID 5, Listen
Ideen -> ▶ Für Claude -> In Arbeit -> Für Leonardo: testen & prüfen -> Fertig). Die Ideen aus Doku\Ideen.md stehen dort
als Karten mit derselben Nummer im Titel; neue Ideen bekommen eine Nummer in Ideen.md und eine Karte in "Ideen".
1. Zu Beginn jedes Chats, ohne dass Leonardo darauf hinweist, die Liste "▶ Für Claude" lesen. Die Karte
   "ℹ So funktioniert diese Liste" ist kein Auftrag. Liegen Karten dort, Leonardo kurz nennen, was ansteht, und von oben
   nach unten umsetzen; seine aktuelle Bitte im Chat geht vor, sonst gilt "Vorgehen in jedem Chat" wie oben.
2. Beim Start die Karte nach "In Arbeit", am Ende nach "Für Leonardo: testen & prüfen" (Praxistest, Entscheidung,
   Handgriff von ihm) oder "Fertig", jeweils mit kurzer Notiz (Version, Ergebnis).
3. Zugriff über das Werkzeug .\_nextcloud-deck\deck.ps1 (im Projektordner, über .gitignore vom Repository ausgenommen, Zugangsdaten nur dort, nie ausgeben
   oder committen): powershell -NoProfile -File .\_nextcloud-deck\deck.ps1 todo 5 | lists 5 | show ID |
   move ID "Liste" "Notiz" | add 5 "Liste" "Titel" "Text" "Label". Nach dem Verschieben mit lists 5 gegenprüfen.

## Abschluss jeder Version
1. Version in src\Kern\Version.ps1 erhöhen; $Vorabversion = $true nur auf Wunsch von Leonardo (dann beginnt der Titel mit
   "Vorabversion: " und Veroeffentlichen.ps1 legt ein Pre-release an).
2. Eintrag oben in src\Oberflaeche\Versionen.cs, Doku\Versionshistorie.txt und CHANGELOG.md (Release.Tests.ps1 prüft alle drei).
3. Doku\Änderungen_vX.Y.txt im Stil der bisherigen Dateien (Abschnitte, Gefunden und behoben, Grenzen, Umstieg, Quellen).
   Keine Testmatrix.
4. Doku\Projektstand.md aktualisieren (Stand, offene Befunde, Fallstricke, letzter Commit).
5. Bauen.cmd ausführen (oder Leonardo darum bitten), committet bei bestandenen Tests.
6. Veroeffentlichen.ps1 ausführen: überträgt main und Tag, richtet gh bei Bedarf ein und erstellt das GitHub-Release. Es hängt Aktueller Build\LMB.exe an und schreibt
   "SHA-256 (LMB.exe): <hash>" in den Text; ohne beides kann die Update-Funktion nicht aktualisieren.
