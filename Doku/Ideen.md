# Ideensammlung

Gesammelte Vorschläge, die weder abgelehnt (Doku\Projektstand.md, Abgelehnte Vorschläge) noch schon umgesetzt sind.
Nichts davon ungefragt bauen; Leonardo wählt aus. Gewählte Ideen mit Version markieren, abgelehnte nach
Projektstand.md (Abgelehnte Vorschläge) verschieben.
Seit 21.11.2026 stehen alle Ideen auch als Karten im Nextcloud-Deck (Board "PC DiagnoseBench", gleiche Nummer im
Titel). Datei und Deck parallel pflegen, Ablauf in AGENTS.md (Planung im Nextcloud-Deck).

## Aus der Gesamtprüfung vom 19.11.2026

### Robustheit
1. Gemeinsame atomare JSON-Schreibfunktion (temporäre Datei, dann File.Replace) für Datenbank, Geraete.json,
   Tools.json, Netzwerk.json, Stand.json und Änderungsprotokolle. Heute gemischt: WriteAllText direkt oder Copy über
   das Ziel.
2. Invoke-External mit Job Object, damit alle Kindprozesse (winget, PawnIO-Setup, DISM, SFC) mit der Frist enden
   (behebt zugleich Befund G1 in Doku\Pruefung_4.10.md). **Umgesetzt in 4.18.**
3. Rücknahme-Vertragstest: Jede -Art aus Add-ChangeRecord, die kein Hinweis ist, braucht einen Zweig in
   Undo-ChangeRecord oder Undo-OptChange.
4. Aufbau-Test gegen die Einzelobjekt-Falle von PS 5.1: `$x = ... | Where-Object` ohne @() gefolgt von `$x[0]` oder
   `.Count` (hätte Befund A5 gefunden).
5. Import gehärtet: Duplikatprüfung zusätzlich über GeraetId plus Datum. **Umgesetzt in 4.14.**
6. Änderungsprotokoll mit Status "erneut versuchen" statt endgültigem "fehlgeschlagen" (Teil davon in 4.11).

### Bau, Test, Release
7. Vorabprüfung in Veroeffentlichen.ps1: exe-SHA gleich Stand.txt gleich eingebettete .ps1, Tag auf HEAD, Zweig main,
   Windows-Testzeile mit 0 Fehlschlägen (Teil davon in 4.11). **Umgesetzt in 4.14.**
8. Liste bekannter Sandbox-Abweichungen (tests\Sandbox\Erwartet.txt): Sandbox_Testen.ps1 meldet nur Abweichungen und
   endet sonst mit 0.
9. Bauen.cmd schreibt neue Dateien zuerst in einen Zwischenordner und tauscht am Ende per Umbenennen.
10. Test in Release.Tests: Zu jeder Version in Versionen.cs ab 3.83 existiert ein git-Tag.

### Bedienung
11. "Was ist neu" in der Update-Rückfrage: AvailableUpdateBody wird geholt, aber nirgends gezeigt. **Umgesetzt in 4.14.**
12. Hinweis am Startknopf statt stiller Sperre, solange Sicherung oder Installation im Hintergrund läuft
    ("Start nach Ende der Sicherung möglich"). **Umgesetzt in 4.14.**
13. Live-Ansicht: "Min/Max zurücksetzen" an den Kennzahlen, neuer Messabschnitt ohne Neustart samt PawnIO.
14. Kennzahlkachel der Seite Sensoren live anklickbar: hebt die zugehörige Kurve im Verlauf hervor. **Umgesetzt in 4.14.**
15. Tastatur in der Datenbank: Entf für "Lauf entfernen …" (mit Rückfrage), Leertaste hakt alle markierten Zeilen an. **Umgesetzt in 4.14.**

### Daten und Wartung
16. Herkunft je Wert in Datenbank und Dashboard ("gemessen" oder "geschätzt"), damit Bericht und Dashboard
    Schätzwerte kennzeichnen oder ausblenden (Vorgabe 11).
17. Netzwerkkonfiguration vor "Netzwerk zurücksetzen" und "DNS über HTTPS" als Datei ins Änderungsverzeichnis, mit
    automatischer Rücknahme (Sicherung selbst in 4.11).
18. Eine gemeinsame Funktion für Cache-Bereinigungen (Ziele, Zielbenutzer, Ausnahmen, Protokoll) für Wartung und
    Optimierung; ungenutzte Sonderabläufe in Optimierung\Funktionen.ps1 entfallen.
19. Seite Wartung: Hinweis, wenn "Alte Wiederherstellungspunkte löschen" mit Schritten gewählt ist, deren Rückweg der
    Wiederherstellungspunkt ist.

## Nach Version 4.14 (24.11.2026)

### Daten und Sicherheit
20. Archiv zurückholen: Entfernte Läufe (Archiv\Entfernt) und archivierte Änderungsprotokolle auf den Seiten Datenbank
    und Änderungen anzeigen und mit einem Klick zurücklegen (offener Befund 11 im Projektstand). Mittel.
21. Update zurücknehmen: Die vorige LMB.exe liegt nach einem Update in Archiv\v<alte Version>; die Seite Versionen
    bietet "Vorige Version wieder einsetzen" über denselben Austausch wie das Update (Update.cmd). Klein bis mittel.

### Bedienung
22. "Was ist neu" über mehrere Versionen: Wer Versionen überspringt, sieht die Texte aller neueren Releases
    (GitHub-API /releases), nicht nur den des neuesten. Klein.
23. Schnell-Scan der Seite System-Umzug im Hintergrund statt im Oberflächen-Thread (offener Befund 6, das Fenster
    reagiert sonst nicht), als Hintergrundarbeit mit Abbrechen und Sperre wie in 4.14. Mittel. **Umgesetzt in 4.18.**
24. Tastatur vervollständigen: Strg+A markiert alle Zeilen der Datenbank, Esc hebt Markierung und Haken auf; die
    Kennzahlkacheln der Seite Sensoren live sind per Tab und Leertaste erreichbar (Grenze aus 4.14). Klein.
25. Akzentfarbe auch im HTML-Bericht und im Dashboard (offener Befund 13). Klein bis mittel.

### Bau, Test, Release
26. Veroeffentlichen.ps1 -Pruefen: alle Vorabprüfungen und der Release-Text als Vorschau, ohne Push und ohne Release.
    Klein.
27. Abgleich Ideen.md und Deck: ein Befehl im Werkzeug deck.ps1 meldet Nummern, Titel und Listen, die zwischen
    Datei und Board abweichen (z. B. verworfene Karten, die in Ideen.md noch offen stehen). Klein.

## Nach Version 4.17 (07.12.2026)

### Bedienung
28. Ergebnisseite, "Was zu tun ist": Lange Befunde enden mitten im Wort ohne Auslassungszeichen ("(ausgefa"). Mit "…"
    kürzen, den vollen Text beim Überfahren zeigen. Klein. **Umgesetzt in 4.18.**
29. Befundzahlen lesbar: Die Startseite schreibt "Befunde: 0 / 4 / 9". Stattdessen wie auf der Ergebnisseite
    "4 Warnungen · 9 Hinweise" (ohne Befund "keine"), ebenso im Detailbereich der Datenbank. Die Spalte der Datenbank
    bleibt kurz (dort sind die Zahlen schon farbig). Klein.
30. Sensorzustand oben rechts anklickbar: "Sensoren eingeschränkt" oder "Sensorfehler" führt zur Seite Sensoren live,
    an die Zeile Sensorwerkzeuge mit "holen". Bisher nennt nur der Hinweis die Abhilfe. Klein.
31. Optimierung: eigenes Symbol für die Kategorie Apps (heute dasselbe wie Tools, offener Befund 8). Klein.
32. Start ohne das ganze Skript: Ein kleiner Startteil für die Oberfläche, das Gesamtskript (2,6 MB) lesen erst die
    Arbeitsprozesse (offener Befund 5; Stick 1,0 s, ULB-PC10039 2,7 s je Start). Mittel bis groß. **Zweiter Weg umgesetzt in 4.24:** Die
    Oberfläche liegt der exe übersetzt bei, der erste Start einer Version spart rund 4 s.

### Daten und Wartung
33. Wartung: "Schnellstart deaktivieren" als "bereits aktiv" sperren, wenn der Schnellstart schon aus ist, wie in der
    Optimierung (offener Befund 13). Klein. **Umgesetzt in 4.18.**

### Bau, Test, Release
34. Bauen.cmd übernimmt einen grünen Testlauf: Lief Testen.cmd kurz zuvor ohne Fehlschlag auf demselben Stand
    (Prüfsumme über src und tests, mit Gesamtläufen), baut Bauen.cmd ohne zweiten Testlauf und nennt den übernommenen
    Lauf in Stand.txt. Spart den doppelten Testlauf (rund 7 Minuten). Klein bis mittel. **Umgesetzt in 4.18**
    (Prüfsumme auch über Doku und die Skripte im Projektordner, Lauf höchstens 24 Stunden alt).
35. Langsame Testdateien kürzen: Nach den Gesamtläufen kosten Sensoren 55 s, Bericht 37 s, Oberfläche 36 s und Ablage
    32 s. Nach dem Profil je Test Wartezeiten und Fristen mocken, wo sie nicht selbst geprüft werden. Klein bis mittel. **Teilweise umgesetzt in 4.18**
    (Testmodule aus einem Zwischenspeicher, Selbsttest parallel; der ganze Lauf ist kaum kürzer, siehe Änderungen_v4.18.txt).
36. Aufnahmen aller Seiten per Skript: Die Oberfläche mit einer Kopie der Daten aufbauen und jede Seite per
    DrawToBitmap aufnehmen, hell und dunkel, nach Möglichkeit auch bei 125 und 150 %. Für die Sichtprüfung nach jeder
    Version (offene Befunde 1 bis 3 und 22) und aktuelle Bilder in der README (offener Befund 12). Mittel. **Umgesetzt in
    4.19** (tests\Aufnahmen.ps1; 125 und 150 % nur für die gemalten Flächen, neue Bilder in der README stehen aus).
37. Neue Version per Skript anlegen: erhöht Version.ps1 und legt die Einträge in Versionen.cs, Versionshistorie.txt,
    CHANGELOG.md und Änderungen_vX.Y.txt als Gerüst an. In 4.17 gingen dabei von Hand zwei Überschriften verloren. Klein.

## Nach Version 4.18 (Dezember 2026)

### Bedienung
(Die Nummern 38 bis 54 stehen nur im Deck.)
55. Ergebnisse vollständig im Hauptfenster: Bericht, Verlauf und Vergleich ohne Browser, externer Bericht nur zum
    Weitergeben. Groß. **Umgesetzt in der Vorabversion 4.19.** Offen für den vollen Release: Rückmeldungen aus der
    Vorabversion. HTML-Bericht nur noch auf Wunsch seit 4.24.
56. Mehr Angaben zum Arbeitsspeicher im Bericht: Taktrate, wichtigste Timings (CL, tRCD, tRP, tRAS) und genaues Modell
    je Modul. Teilenummer, Nenn- und Betriebstakt stehen schon im Textbericht, die Timings fehlen. Wunsch von Leonardo
    vom 31.12.2026, nachrangig. Mittel. **Umgesetzt in der Vorabversion 4.20** (Timings nur für das JEDEC-Grundprofil).

57. Ergebnis, Datenbank und Vergleich zu einer Seite zusammenführen: links alle Geräte mit ihren Läufen, rechts die
    heutigen Ergebnisansichten; mehrere Geräte markiert ergibt den Vergleich in denselben Reitern (Wunsch Leonardo,
    31.12.2026). Groß. **Umgesetzt in der Vorabversion 4.22.**

58. Eine Ausgabedatei je Lauf, die Oberfläche und KI gleichermaßen lesen (Wunsch Leonardo, 31.12.2026). Groß. **Umgesetzt
    in der Vorabversion 4.24.**

## Früher vorgeschlagen, nicht gewählt (15.11.2026, nicht abgelehnt)
"Ergebnis ansehen" für jeden Lauf der Datenbank, Veränderung zum vorigen Lauf, Suchfelder und Filter in Sensorliste,
Datenbank und Änderungen, wählbares Zeitfenster der Kurven.
