// Einordnung der Befunde für die Ergebnisseite (ab v4.19): betroffene Komponente, passender Abschnitt des Berichts und
// was zu tun ist. Die Schritte sind feste Texte je Art des Befunds; Messwerte stehen nur im Befund selbst.
// Neue Befunde im Skript (Add-Finding) hier ergänzen. Ohne passende Regel nennt die Seite nur den Befund und den Abschnitt.
public class BefundInfo
{
    public string Stufe = "", Bereich = "", Text = "", Titel = "", Rest = "";
    public string Komponente = "";                  // CPU, GPU, RAM, Laufwerke oder leer
    public string Abschnitt = "";                   // Anfang der Abschnittsüberschrift im Bericht
    public string[] Schritte = new string[0];
    public int Seite = -1;                          // Seite des Programms, die weiterhilft (Nummer wie in der Seitenleiste)
    public string SeiteText = "";
    public BefundInfo Kopf;                         // Befund, zu dem dieser gehört (Überhitzung), null = eigenständig
    public List<BefundInfo> Folgen = new List<BefundInfo>();
    public bool Wichtig { get { return Stufe == "KRITISCH" || Stufe == "WARNUNG"; } }
    public string StufeWort { get { return Stufe == "KRITISCH" ? "Kritisch" : Stufe == "WARNUNG" ? "Warnung" : "Hinweis"; } }
    public string StufeFarbe { get { return Stufe == "KRITISCH" ? "crit" : Stufe == "WARNUNG" ? "warn" : "info"; } }
    public string Symbol
    {
        get
        {
            if (Komponente.Length > 0) return Mal.KomponenteSymbol(Komponente);
            switch (Bereich)
            {
                case "Sicherheit": return UI.IcoShield;
                case "Updates": return UI.IcoRefresh;
                case "Dienste": case "Geräte": case "Treiber": return UI.IcoGear;
                case "Netzwerk": return UI.IcoWlan;
                case "Reparatur": case "Systemdateien": return UI.IcoWartung;
                case "Absturz": case "Stabilität": return UI.IcoBell;
                case "Lasttest": return UI.IcoFlame;
                case "Sensoren": return UI.IcoSens;
                case "Akku": return UI.IcoBlitz;
                default: return UI.IcoDiag;
            }
        }
    }
}

public static class BefundHilfe
{
    class Regel
    {
        public string Bereich, Muster, Komponente, Abschnitt; public int Seite; public string SeiteText; public string[] Schritte;
        public Regel(string bereich, string muster, string komponente, string abschnitt, int seite, string seiteText, params string[] schritte) { Bereich = bereich; Muster = muster; Komponente = komponente; Abschnitt = abschnitt; Seite = seite; SeiteText = seiteText; Schritte = schritte; }
    }
    const int BENCH = 2, LAST = 3, WARTUNG = 4, TOOLS = 6, SENS = 7, AEND = 10;

    // Reihenfolge zählt: Die erste passende Regel gilt. Bereich und Muster sind reguläre Ausdrücke ohne Groß- und Kleinschreibung.
    static readonly Regel[] regeln = new Regel[] {
        // Ohne Handlungsbedarf oder mit eigenem Rat; diese Fälle müssen vor den allgemeinen Regeln ihres Bereichs stehen
        new Regel("Absturz", "von Hand beendet", "", "", -1, "", "Kein Handlungsbedarf: Die vorige Prüfung wurde abgebrochen, es handelt sich nicht um einen Absturz des PCs."),
        new Regel("Leistung|Benchmark", "übersprungen|konnte nicht ausgeführt werden", "", "", BENCH, "Benchmark öffnen", "Der Schritt lief nicht, sein Messwert fehlt. Bei Bedarf den Benchmark wiederholen."),
        new Regel("Leistung|Benchmark", "Hintergrundlast|ohne Unterbrechung|Benchmark-Start lag|Grundlast", "", "Benchmark: Auswertung", BENCH, "Benchmark öffnen", "Andere Programme schließen und nach dem Windows-Start einige Minuten warten.", "Dann den Benchmark wiederholen."),
        new Regel("Leistung", "Laptop GPU.*angebunden|Max-Q.*angebunden", "GPU", "Benchmark: Grafik", -1, "", "Im Notebook ist der Grafikchip fest eingebaut, weniger Leitungen sind dort meist so vorgesehen. Es gibt keinen Steckplatz zu prüfen."),
        new Regel("Leistung", "Rendertest", "GPU", "Benchmark: Grafik", BENCH, "Benchmark öffnen", "Andere Programme schließen und den Benchmark Grafik wiederholen.", "Bleibt der Rückstand, Grafiktreiber und Temperatur der Grafikkarte prüfen."),
        new Regel("Leistung", "^RAM", "RAM", "Benchmark: Arbeitsspeicher", BENCH, "Benchmark öffnen", "Andere Programme schließen und den Benchmark Arbeitsspeicher wiederholen.", "Bleibt der Rückstand, im BIOS prüfen, ob XMP oder EXPO noch eingeschaltet ist."),
        new Regel("Lasttest", "Leistungsgrenze statt Hitze", "CPU", "Lasttest", SENS, "Sensoren live", "Die Kühlung ist nicht die Ursache: Der Prozessor erreicht seine Leistungsgrenze.", "Notebook mit dem mitgelieferten Netzteil betreiben und im Herstellerprogramm das Profil Leistung wählen.", "Desktop-PC: Leistungsgrenzen (PL1 und PL2 bzw. PPT) im BIOS prüfen."),
        new Regel("Sensoren", "CPU-Temperatur", "CPU", "Sensoren", SENS, "Sensoren live", "Kühler auf Staub und festen Sitz prüfen.", "Im Task-Manager nach Programmen suchen, die im Hintergrund rechnen."),
        new Regel("SMART", "Airflow|Temperature_Cel", "Laufwerke", "SMART", LAST, "Lasttest öffnen", "Das Laufwerk war früher zu warm. Luftstrom am Laufwerk prüfen.", "Mit dem Lasttest Datenträger nachmessen."),
        new Regel("Datenträger", "\\(USB\\)|derzeit nicht vorhanden", "Laufwerke", "Ereignisprotokolle", -1, "", "Betroffen ist ein USB-Laufwerk oder eines, das nicht mehr angeschlossen ist. USB-Laufwerke immer über \u201EAuswerfen\u201C trennen.", "Fehlt ein eingebautes Laufwerk, Kabel und Anschluss prüfen."),
        new Regel("Grafik", "Grafiktreiber.*älter als", "GPU", "Grafik", -1, "", "Den aktuellen Treiber von der Seite des Grafikherstellers installieren, bei Notebooks zuerst auf der Seite des Geräteherstellers nachsehen."),
        new Regel("Systemdateien", "gefunden und repariert", "", "Test: Dateisystem", -1, "", "Windows neu starten, damit die Reparatur abgeschlossen wird."),
        new Regel("Systemdateien", "meist folgenlos", "", "Test: Dateisystem", WARTUNG, "Wartung öffnen", "Ohne erkennbare Störungen besteht kein Handlungsbedarf.", "Sonst auf der Seite Wartung SFC ausführen."),
        new Regel("Optimierung", "nicht möglich|nicht autorisiert|kein Parameter|Fehlercode", "", "Optimierung", -1, "", "Diese eine Einstellung ließ sich auf dem PC nicht setzen, die übrigen gelten trotzdem."),
        new Regel("Updates", "Nur Store-Apps", "", "Updates", -1, "", "Meist kein Handlungsbedarf: Windows installiert App-Updates automatisch.", "Sonst im Microsoft Store unter Bibliothek die Updates abrufen."),
        new Regel("Netzwerk", "per Firewall gesperrt", "", "Test: Netzwerk", -1, "", "Kein Handlungsbedarf, solange die Internetverbindung funktioniert: Viele Server beantworten keine Ping-Anfragen."),
        new Regel("Geräte", "Code 28", "", "Geräte", -1, "", "Chipsatz- und Gerätetreiber von der Seite des Mainboard- oder Geräteherstellers installieren.", "Danach neu starten und die Diagnose wiederholen."),
        new Regel("System", "frisch installiert", "", "System", -1, "", "Windows Update ausführen, bis nichts mehr aussteht.", "Chipsatz- und Grafiktreiber der Hersteller installieren."),
        // Arbeitsspeicher
        new Regel("RAM", "XMP|EXPO|DOCP", "RAM", "Arbeitsspeicher", TOOLS, "Tools öffnen",
            "Mit \u201EIns BIOS/UEFI neu starten\u201C auf der Seite Tools ins BIOS wechseln.", "Das Profil XMP, EXPO oder DOCP einschalten und speichern.", "Danach Benchmark und Lasttest Arbeitsspeicher wiederholen. Treten Fehler auf, das Profil wieder ausschalten."),
        new Regel("RAM|Lasttest", "Bitfehler|Hardwarefehler gemeldet", "RAM", "Test: Arbeitsspeicher", TOOLS, "Tools öffnen",
            "Wichtige Daten sichern, bis die Ursache klar ist.", "XMP oder EXPO im BIOS ausschalten und den Test wiederholen.", "Bleiben Fehler, jedes Modul einzeln mit MemTest86 prüfen und das fehlerhafte tauschen."),
        new Regel("RAM", "Nur ein Modul|Single-Channel", "RAM", "Arbeitsspeicher", -1, "", "Ein zweites, gleiches Modul verdoppelt den Durchsatz.", "Beide Module in die laut Handbuch zusammengehörenden Steckplätze setzen (meist A2 und B2)."),
        new Regel("RAM", "Teilenummern|Nenntakt", "RAM", "Arbeitsspeicher", -1, "", "Gemischte Module laufen mit den Werten des langsameren.", "Bei Abstürzen die Module einzeln prüfen, andernfalls besteht kein Handlungsbedarf."),
        new Regel("RAM", "belegt|knapp", "RAM", "Autostart", -1, "", "Im Task-Manager die Programme mit dem größten Speicherbedarf prüfen.", "Autostart-Programme reduzieren; reicht das nicht aus, Arbeitsspeicher nachrüsten."),
        new Regel("Leistung", "Speicherbandbreite", "RAM", "Arbeitsspeicher", -1, "", "Prüfen, ob beide Module in den richtigen Steckplätzen sitzen (meist A2 und B2).", "XMP oder EXPO im BIOS prüfen.", "Benchmark ohne laufende Programme wiederholen."),
        // Datenträger
        new Regel("SMART|Datenträger", "Ausfall|FAILED|schwebend|unkorrigierbar|Medienfehler|Critical Warning|Reservebl|FEHLGESCHLAGEN|unter Schwellwert|meldet Zustand", "Laufwerke", "SMART", TOOLS, "Tools öffnen",
            "Jetzt alle wichtigen Daten dieses Laufwerks sichern.", "SATA-Laufwerk: Datenkabel und Anschluss tauschen und die Diagnose wiederholen.", "Bleibt der Befund, das Laufwerk ersetzen."),
        new Regel("Datenträger", "Controllerfehler|Reset|E/A|fehlerhafter Block|Auslagerung", "Laufwerke", "Ereignisprotokolle", TOOLS, "Tools öffnen",
            "Wichtige Daten sichern, bis die Ursache klar ist.", "Firmware des Laufwerks und Chipsatztreiber aktualisieren.", "SATA: Kabel und Anschluss tauschen. NVMe: Sitz und Kühlung prüfen, Energiesparen der PCIe-Verbindung (ASPM) ausschalten."),
        new Regel("SMART|Datenträger|Speicherplatz", "Verschlei|Lebensdauer", "Laufwerke", "SMART", -1, "", "Daten regelmäßig sichern.", "Den Austausch des Laufwerks einplanen, bevor die Restlebensdauer aufgebraucht ist."),
        new Regel("SMART", "unsaubere Abschaltungen", "Laufwerke", "SMART", -1, "", "Der Zähler steigt, wenn der PC ohne Herunterfahren den Strom verliert (Netzschalter, Steckdosenleiste, Absturz).", "Windows immer herunterfahren. Steigt der Wert trotzdem, Netzteil und Abstürze prüfen."),
        new Regel("SMART", "Einschaltzyklen", "Laufwerke", "SMART", -1, "", "Kein Defekt: Das Laufwerk schaltet zwischen Zugriffen oft ab.", "Bei Bedarf in den Energieoptionen \u201EFestplatte ausschalten nach\u201C verlängern."),
        new Regel("SMART|Datenträger", "Temperatur", "Laufwerke", "SMART", LAST, "Lasttest öffnen", "Luftstrom am Laufwerk prüfen, bei NVMe einen Kühlkörper verwenden.", "Mit dem Lasttest Datenträger nachmessen."),
        new Regel("SMART", "Langtest|smartmontools|Fehlerprotokoll", "Laufwerke", "SMART", 1, "Diagnose öffnen", "Den SMART-Langtest auf der Seite Diagnose wählen und ohne andere Module laufen lassen."),
        new Regel("Speicherplatz", ".", "Laufwerke", "Datenträger und Volumes", WARTUNG, "Wartung öffnen", "Auf der Seite Wartung die Gruppe \u201EBereinigung und Speicherplatz\u201C ausführen.", "Große Dateien auf ein anderes Laufwerk verschieben. Unter 10 % freiem Platz werden SSDs langsamer."),
        new Regel("Dateisystem", ".", "Laufwerke", "Datenträger und Volumes", WARTUNG, "Wartung öffnen", "Wichtige Daten sichern.", "Auf der Seite Wartung \u201EDateisystemfehler beheben\u201C ausführen und neu starten.", "Kommt der Befund wieder, das Laufwerk mit dem SMART-Langtest prüfen."),
        new Regel("Lasttest", "Datenträger|Laufwerk", "Laufwerke", "Lasttest", TOOLS, "Tools öffnen", "Wichtige Daten sichern.", "Kabel, Anschluss und Kühlung des Laufwerks prüfen.", "Den Lasttest Datenträger wiederholen."),
        new Regel("Datenträger", ".", "Laufwerke", "Datenträger", -1, ""),
        new Regel("SMART", "CRC", "Laufwerke", "SMART", -1, "", "Der Zähler steigt bei Übertragungsfehlern zwischen Laufwerk und Mainboard, meist durch das SATA-Kabel.", "SATA-Kabel tauschen und einen anderen Anschluss verwenden.", "Alte Fehler bleiben im Zähler stehen. Steigt er nach dem Tausch nicht weiter, ist die Ursache behoben."),
        new Regel("Leistung", "Dieser PC ist jetzt die Referenz", "", "Benchmark: Auswertung", -1, ""),
        new Regel("Leistung", "Datenträger|SSD|HDD|liest sequentiell|KIOXIA", "Laufwerke", "Benchmark: Datenträger", BENCH, "Benchmark öffnen", "Freien Platz und Temperatur des Laufwerks prüfen, beides bremst SSDs.", "NVMe: Steckplatz laut Handbuch prüfen, manche teilen sich die Anbindung oder laufen mit einer älteren PCIe-Generation.", "Benchmark Datenträger ohne laufende Programme wiederholen."),
        new Regel("Lasttest", "Hintergrundlast|gleichmäßig|Drosselnachweis nicht", "", "Lasttest", LAST, "Lasttest öffnen", "Andere Programme schließen und den Lasttest wiederholen, falls das Ergebnis als Nachweis dienen soll."),
        // Grafik
        new Regel("Leistung|Grafik", "Monitor hängt|Anschluss|umstecken", "GPU", "Grafik", -1, "", "PC ausschalten und das Monitorkabel an einen Ausgang der Grafikkarte stecken.", "Danach den Benchmark Grafik wiederholen."),
        new Regel("Grafik", "Bildratengrenze", "GPU", "Benchmark: Grafik", BENCH, "Benchmark öffnen", "Im Grafiktreiber Bildratenlimit und vertikale Synchronisation ausschalten.", "Danach den Benchmark Grafik wiederholen, bis dahin ist der Messwert zu niedrig."),
        new Regel("Grafik", "Hz", "GPU", "Grafik", -1, "", "Windows-Einstellungen, System, Anzeige, Erweiterte Anzeige: die höchste Bildwiederholrate wählen.", "Fehlt sie dort, ein passendes DisplayPort- oder HDMI-Kabel verwenden."),
        new Regel("Grafik", "Resizable BAR|SAM", "GPU", "Grafik", TOOLS, "Tools öffnen", "Im BIOS CSM ausschalten.", "\u201EAbove 4G Decoding\u201C und \u201EResizable BAR\u201C einschalten.", "Danach den Benchmark Grafik wiederholen."),
        new Regel("Grafik", "Bildfehler", "GPU", "Benchmark: Grafik", LAST, "Lasttest öffnen", "Übertaktung von Grafikchip und Grafikspeicher zurücknehmen.", "Temperatur im Lasttest prüfen, Kühler reinigen.", "Bleiben Bildfehler bei Standardtakt, ist die Grafikkarte defekt."),
        new Regel("Grafik", "Treiber|TDR|4101", "GPU", "Grafik", TOOLS, "Tools öffnen", "Grafiktreiber vollständig neu installieren (DDU auf der Seite Tools, danach der Treiber des Herstellers).", "Übertaktung zurücknehmen.", "Bleibt der Fehler, Stromanschlüsse der Karte und Netzteil prüfen."),
        new Regel("Leistung", "PCIe|angebunden|Bilder/s|Grafik|Rendertest", "GPU", "Benchmark: Grafik", -1, "", "Karte in den obersten x16-Steckplatz setzen und fest einrasten.", "Ohne Riser-Kabel gegenprüfen.", "Benchmark Grafik wiederholen."),
        new Regel("Lasttest", "Grafik|Bilder", "GPU", "Lasttest", SENS, "Sensoren live", "Kühler und Lüfter der Grafikkarte reinigen, Luftstrom im Gehäuse prüfen.", "Lüfterkurve und Leistungsgrenze im Treiber prüfen."),
        new Regel("Grafik", ".", "GPU", "Grafik", -1, ""),
        // Prozessor
        new Regel("Lasttest", "Rechenfehler", "CPU", "Lasttest", TOOLS, "Tools öffnen", "Übertaktung, Undervolting und Curve Optimizer im BIOS zurücknehmen.", "Kühlung und Netzteil prüfen.", "Den Lasttest Prozessor wiederholen, bis er ohne Fehler bleibt."),
        new Regel("Lasttest", "CPU|Prozessor|Takt|Thermalzone|Kühlung", "CPU", "Lasttest", SENS, "Sensoren live", "Kühler auf Staub und festen Sitz prüfen, Lüfterdrehzahl unter Last beobachten.", "Wärmeleitpaste erneuern, wenn sie mehrere Jahre alt ist.", "Danach den Lasttest wiederholen."),
        new Regel("Leistung", "CPU|Kern|AES|Basistakt", "CPU", "Prozessor", WARTUNG, "Wartung öffnen", "Energieplan auf Ausbalanciert oder Höchstleistung stellen, Notebook ans Netzteil anschließen.", "Temperatur unter Last prüfen.", "Benchmark ohne laufende Programme wiederholen."),
        new Regel("Benchmark", "CPU", "CPU", "Benchmark: Auswertung", LAST, "Lasttest öffnen", "Kühlung prüfen und den Lasttest Prozessor laufen lassen."),
        new Regel("Benchmark", "Grafikkarte", "GPU", "Benchmark: Auswertung", LAST, "Lasttest öffnen", "Kühlung prüfen und den Lasttest Grafik laufen lassen."),
        new Regel("Benchmark", "Datenträger", "Laufwerke", "Benchmark: Auswertung", -1, "", "Kühlkörper und Luftstrom am Laufwerk prüfen."),
        new Regel("CPU", ".", "CPU", "Prozessor", TOOLS, "Tools öffnen", "Virtualisierung im BIOS einschalten, falls WSL, Hyper-V oder die Sandbox gebraucht werden."),
        new Regel("Benchmark|Leistung|Prozessor|Arbeitsspeicher", ".", "", "Benchmark: Auswertung", BENCH, "Benchmark öffnen", "Andere Programme schließen, Notebook ans Netzteil anschließen und die Messung wiederholen."),
        // Stabilität
        new Regel(".", "WHEA", "", "Ereignisprotokolle", TOOLS, "Tools öffnen", "Übertaktung, XMP oder EXPO im BIOS zurücknehmen und beobachten, ob weitere Fehler auftreten.", "Kühlung und Netzteil prüfen.", "Lasttest Prozessor und Arbeitsspeicher laufen lassen."),
        new Regel("Absturz|Stabilität", "Absturzabbilder sind deaktiviert", "", "Absturzabbilder", -1, "", "Systemeigenschaften, Erweitert, Starten und Wiederherstellen: Kernelspeicherabbild oder Automatisch wählen."),
        new Regel("Absturz|Stabilität", "Bluescreen|Abbild|Herunterfahren|Abschalten|Kernel|Kernel-Power|abgestürzt|endete", "", "Absturzabbilder", LAST, "Lasttest öffnen", "Stoppcode und Zeitpunkt in den Details prüfen und mit den zu dieser Zeit laufenden Programmen abgleichen.", "Treiber und BIOS aktualisieren, Übertaktung zurücknehmen.", "Lasttest laufen lassen, um Kühlung, Netzteil und Speicher zu prüfen."),
        new Regel("Stabilität", "Programm|Zuverlässigkeit", "", "Absturzabbilder", -1, "", "In den Details nachsehen, welches Programm betroffen ist.", "Dieses Programm aktualisieren oder neu installieren."),
        // Windows
        new Regel("Updates", "Installationsfehler|fehlgeschlagen", "", "Updates", WARTUNG, "Wartung öffnen", "Geräte neu starten und die Updatesuche wiederholen.", "Bleibt der Fehler, auf der Seite Wartung die Gruppe Windows Update ausführen."),
        new Regel("Updates", ".", "", "Updates", -1, "", "Windows-Einstellungen, Windows Update: Updates installieren und neu starten."),
        new Regel("System", "Neustart ausstehend|kein Neustart", "", "System", -1, "", "Windows neu starten (\u201ENeu starten\u201C, nicht Herunterfahren)."),
        new Regel("Reparatur", "Wiederherstellungspunkt", "", "Reparatur", -1, "", "Systemeigenschaften, Computerschutz: den Schutz für das Systemlaufwerk einschalten und Speicherplatz zuteilen."),
        new Regel("Reparatur", "Neustart erforderlich", "", "Reparatur", -1, "", "Windows neu starten, damit die Reparaturen wirksam werden."),
        new Regel("System", "WMI", "", "System", WARTUNG, "Wartung öffnen", "Auf der Seite Wartung das WMI-Repository prüfen und reparieren."),
        new Regel("System", "Dateien des Werkzeugs", "", "Rückstandskontrolle", AEND, "Änderungen öffnen", "Reste über die Seite Änderungen oder die Einstellung Hilfswerkzeuge entfernen."),
        new Regel("Systemdateien", ".", "", "Test: Dateisystem", WARTUNG, "Wartung öffnen", "Auf der Seite Wartung zuerst DISM, dann SFC ausführen.", "Neu starten und die Diagnose wiederholen.", "Bleibt der Befund, Windows mit dem Installationsmedium über die vorhandene Installation einrichten (Dateien und Apps behalten)."),
        new Regel("Dienste", ".", "", "Ereignisprotokolle", -1, "", "In den Details nachsehen, welcher Dienst betroffen ist.", "Gehört er zu einem Programm, dieses aktualisieren oder deinstallieren. Einzelne Abstürze sind meist harmlos."),
        new Regel("Geräte", "Code 22", "", "Geräte", -1, "", "Das Gerät ist absichtlich deaktiviert. Wird es gebraucht, im Geräte-Manager wieder aktivieren."),
        new Regel("Geräte", ".", "", "Geräte", -1, "", "USB-Gerät: ab- und an einem anderen Anschluss wieder anstecken.", "Im Geräte-Manager den Treiber aktualisieren oder das Gerät deinstallieren und neu starten."),
        new Regel("Treiber", ".", "", "Geräte und Treiber", -1, "", "Unsignierte Treiber in den Details ansehen. Unbekannte Einträge aktualisieren oder deinstallieren."),
        new Regel("Firmware", "Legacy", "", "System", -1, "", "Windows läuft im alten BIOS-Modus. Nur bei einer Neuinstallation auf UEFI umstellen, sonst startet Windows nicht mehr."),
        new Regel("Firmware", ".", "", "System", -1, "", "BIOS-Version auf der Seite des Mainboard- oder Geräteherstellers prüfen.", "Nur aktualisieren, wenn der Hersteller Fehler oder Sicherheitslücken nennt, die dieses Gerät betreffen."),
        // Sicherheit und Netzwerk
        new Regel("Sicherheit", "Bedrohung", "", "Sicherheit", -1, "", "Windows-Sicherheit öffnen und den Schutzverlauf prüfen.", "Eine vollständige Überprüfung und die Offlineüberprüfung ausführen."),
        new Regel("Sicherheit", "Echtzeitschutz|Signaturen", "", "Sicherheit", -1, "", "Windows-Sicherheit, Viren- und Bedrohungsschutz: Echtzeitschutz einschalten und Signaturen aktualisieren."),
        new Regel("Sicherheit", "Firewall", "", "Sicherheit", -1, "", "Windows-Sicherheit, Firewall- und Netzwerkschutz: das genannte Profil einschalten."),
        new Regel("Sicherheit", "SMBv1", "", "Sicherheit", -1, "", "Windows-Features: \u201EUnterstützung für die SMB 1.0/CIFS-Dateifreigabe\u201C abwählen und neu starten.", "Vorher prüfen, ob ein altes NAS oder ein alter Drucker es braucht."),
        new Regel("Sicherheit", "UAC|Benutzerkonten", "", "Sicherheit", -1, "", "Systemsteuerung, Benutzerkonten: Einstellungen der Benutzerkontensteuerung auf die Vorgabe stellen."),
        new Regel("Sicherheit", "Secure Boot|TPM", "", "Sicherheit", TOOLS, "Tools öffnen", "Im BIOS TPM (fTPM oder PTT) und Secure Boot einschalten.", "Ist BitLocker aktiv, vorher den Wiederherstellungsschlüssel sichern."),
        new Regel("Netzwerk", "Verhandlungsrate|gebremst", "", "Netzwerkkonfiguration", -1, "", "Netzwerkkabel tauschen (Cat 5e oder besser) und einen anderen Anschluss am Router verwenden."),
        new Regel("Netzwerk", "DNS|HTTP|Internet|Paketverlust|Ping", "", "Test: Netzwerk", -1, "", "Router neu starten und an einem anderen Gerät gegenprüfen.", "Über Kabel statt WLAN testen.", "VPN, Proxy und fremde Firewall vorübergehend ausschalten."),
        new Regel("Akku", ".", "", "Akku", -1, "", "Ab 30 % Verschleiß ist die Laufzeit spürbar kürzer, ab 50 % ist der Austausch zu empfehlen."),
        new Regel("Sensoren", ".", "", "Sensoren", -1, ""),
        new Regel("Optimierung", ".", "", "Optimierung", AEND, "Änderungen öffnen", "Auf der Seite Änderungen lassen sich die Einstellungen dieser Prüfung rückgängig machen."),
        new Regel("Ablauf", "Skriptfehler|kein Ergebnis", "", "", -1, "", "Die Prüfung wiederholen. Bleibt der Fehler, die Ergebnisdatei prüfen (Rohdaten, Checkpoint.log)."),
    };

    static bool Passt(string s, string muster) { return System.Text.RegularExpressions.Regex.IsMatch(s ?? "", muster, System.Text.RegularExpressions.RegexOptions.IgnoreCase); }

    public static BefundInfo Erklaere(string stufe, string bereich, string text)
    {
        BefundInfo b = new BefundInfo(); b.Stufe = (stufe ?? "").Trim().ToUpperInvariant(); b.Bereich = (bereich ?? "").Trim(); b.Text = (text ?? "").Trim();
        Teile(b);
        foreach (Regel r in regeln)
        {
            if (!Passt(b.Bereich, "^(" + r.Bereich + (r.Bereich == "." ? "*" : "") + ")$") || !Passt(b.Text, r.Muster)) continue;
            b.Komponente = r.Komponente; b.Abschnitt = r.Abschnitt; b.Seite = r.Seite; b.SeiteText = r.SeiteText; b.Schritte = r.Schritte; break;
        }
        return b;
    }

    // Überschrift: der erste Satz, höchstens rund 110 Zeichen; der Rest steht darunter. Punkte in Daten und Zahlen trennen nicht.
    static void Teile(BefundInfo b)
    {
        string t = b.Text;
        // Rückstand eines Laufwerks: Der Name des Laufwerks füllt sonst die ganze Überschrift, mehrere Befunde sähen gleich aus
        System.Text.RegularExpressions.Match lw = System.Text.RegularExpressions.Regex.Match(t, @"^Datenträger .+? (seq\. lesen|seq\. schreiben|4K zufällig[^:]*): ([\d.,]+) % schlechter als bei früheren (?:Läufen|Prüfungen)");
        if (lw.Success) { b.Titel = lw.Groups[1].Value.Replace("seq. lesen", "Lesen am Stück").Replace("seq. schreiben", "Schreiben am Stück") + ": " + lw.Groups[2].Value + " % langsamer als früher"; b.Rest = t; return; }
        int schnitt = -1;
        // zuerst am Satzende, sonst am Doppelpunkt
        System.Text.RegularExpressions.Match satz = System.Text.RegularExpressions.Regex.Match(t, @"(?<=[a-zäöüß\)%\d])\.\s+(?=[A-ZÄÖÜ])");
        if (satz.Success && satz.Index <= 110) schnitt = satz.Index;
        else if (t.Length > 110)
        {
            // vor einer Klammer (dann steht darunter der ganze Satz), sonst am ersten Doppelpunkt außerhalb von Anführungszeichen
            int k = t.IndexOf(" (", 40, StringComparison.Ordinal), d = -1; bool innen = false;
            for (int i = 0; i < t.Length - 1 && d < 0; i++) { if (t[i] == '"') innen = !innen; else if (!innen && t[i] == ':' && t[i + 1] == ' ' && i >= 12) d = i; }
            if (k > 0 && k <= 110 && t.IndexOf('"') < 0) { b.Titel = OhneGeraetepfad(t.Substring(0, k)); b.Rest = t; return; }
            if (d > 0 && d <= 110) schnitt = d;
        }
        if (schnitt > 0) { b.Titel = t.Substring(0, schnitt).TrimEnd('.', ':', ' '); b.Rest = t.Substring(Math.Min(t.Length, schnitt + 1)).Trim(); }
        else b.Titel = t.TrimEnd('.');
        b.Titel = OhneGeraetepfad(b.Titel);
    }
    // "Samsung SSD 860 EVO 1TB [/dev/sdb]": Den Pfad kennt nur smartctl
    static string OhneGeraetepfad(string s) { return System.Text.RegularExpressions.Regex.Replace(s, @" \[/dev/[^\]]+\]", ""); }

    // Abstand zu früheren Läufen auf diesem PC (Wortlaut aus Grundgeruest.ps1, bis v4.25 "Läufen"): Name des Messwerts und Rückstand in Prozent
    public static bool Rueckstand(string text, out string name, out double prozent)
    {
        System.Text.RegularExpressions.Match m = System.Text.RegularExpressions.Regex.Match(text ?? "", @"^(.+?): ([\d.,]+) % schlechter als bei früheren (?:Läufen|Prüfungen)");
        name = m.Success ? m.Groups[1].Value : ""; prozent = m.Success ? LaufBericht.ZahlDe(m.Groups[2].Value) : double.NaN; return m.Success;
    }

    // Bündelt Befunde mit derselben Ursache (ab v4.25): Belegt der Lasttest eine thermische Drosselung, stehen die Befunde
    // darunter, die dazu passen. Laufwerke, Arbeitsspeicher und eine eigenständige Grafikkarte mit Rückstand im Benchmark
    // bleiben für sich: Dafür belegt der Drosselnachweis des Prozessors nichts.
    public static void Buendle(List<BefundInfo> l)
    {
        BefundInfo k = null; foreach (BefundInfo b in l) { b.Kopf = null; b.Folgen.Clear(); if (k == null && b.Bereich == "Lasttest" && b.Text.StartsWith("Thermische Drosselung belegt", StringComparison.OrdinalIgnoreCase)) k = b; }
        if (k == null) return;
        System.Text.RegularExpressions.Match m = System.Text.RegularExpressions.Regex.Match(k.Text, @"Takt fällt unter Dauerlast um ([\d.,]+) %");
        k.Titel = "Überhitzung" + (m.Success ? ": Takt fällt unter Last um " + m.Groups[1].Value + " %" : ""); k.Rest = k.Text;
        foreach (BefundInfo b in l) if (!Object.ReferenceEquals(b, k) && PasstZurHitze(b)) { b.Kopf = k; k.Folgen.Add(b); }
    }
    static bool PasstZurHitze(BefundInfo b)
    {
        if (b.Bereich == "Leistung") { string n; double p; return Rueckstand(b.Text, out n, out p) && (n.StartsWith("CPU", StringComparison.Ordinal) || (n.StartsWith("GPU", StringComparison.Ordinal) && n.IndexOf("Prozessorgrafik", StringComparison.Ordinal) >= 0)); }
        if (b.Bereich == "Benchmark") return Passt(b.Text, "^Die (CPU|Grafikkarte) erreichte während des Benchmarks");
        return b.Bereich == "Lasttest" && Passt(b.Text, "Bilder/s fielen unter Dauerlast.*thermische Drosselung");
    }

    // Vergleichsschlüssel für "schon beim vorigen Lauf": Bereich und Text ohne Zahlen und Daten
    // Bis v4.25 hieß die Prüfung in den Befundtexten Lauf; beide Wortlaute gelten als derselbe Befund.
    static readonly string[] laufWorte = new string[] { "früheren Läufen", "früheren Prüfungen", "Letzter Lauf endete", "Letzte Prüfung endete", "Der letzte Lauf ist", "Die letzte Prüfung ist",
        "Ein früherer Lauf", "Eine frühere Prüfung", "des letzten unterbrochenen Laufs", "der letzten unterbrochenen Prüfung", "in diesem Lauf", "in dieser Prüfung", "früherer Läufe", "früherer Prüfungen" };
    public static string Schluessel(string bereich, string text)
    {
        // bis v4.23 begannen Ereignisse der Datenträger mit "Datenträger: "; ohne das Wort gelten sie weiter als derselbe Befund
        string s = text ?? ""; if (s.StartsWith("Datenträger: ", StringComparison.Ordinal)) s = Char.ToUpper(s[13 < s.Length ? 13 : 0]) + s.Substring(Math.Min(s.Length, 14));
        for (int i = 0; i < laufWorte.Length; i += 2) s = s.Replace(laufWorte[i], laufWorte[i + 1]);
        string t = System.Text.RegularExpressions.Regex.Replace(s, @"[\d.,:]+", "#");
        return (bereich ?? "").Trim() + "|" + (t.Length > 48 ? t.Substring(0, 48) : t);
    }
}
