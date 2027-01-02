// Selbsttest der Oberfläche (ab v3.53). Wird von tests/Hilfen.ps1 zusammen mit den Dateien aus src/Oberflaeche zu einer
// eigenen exe übersetzt (keine using-Zeilen: es gelten die von DiagGui.cs am Anfang derselben Übersetzungseinheit).
// Ausgabe je Fall eine Zeile: OK|Name oder FEHL|Name|Grund. Argument 1: Projektordner (für Testdaten aus src).
public static class GuiSelbsttest
{
    static System.Collections.Generic.List<string> outLines = new System.Collections.Generic.List<string>();
    static string root = "";

    [System.STAThread]
    public static int Main(string[] args)
    {
        if (args.Length > 1 && args[0] == "-Verbrauch") { root = args[1]; return RechneVerbrauch(); }
        if (args.Length > 1 && args[0] == "-Referenz") { root = args[1]; return RechneReferenz(); }
        if (args.Length > 1 && args[0] == "-LiesBericht") { System.Console.OutputEncoding = System.Text.Encoding.UTF8; return LiesBericht(args[1]); }
        root = args.Length > 0 ? args[0] : "";
        if (args.Length > 1 && args[1].IndexOf('/') > 0) { fallTeil = int.Parse(args[1].Split('/')[0]); fallTeile = int.Parse(args[1].Split('/')[1]); }
        System.Threading.Thread.CurrentThread.CurrentCulture = new System.Globalization.CultureInfo("de-DE");
        Fall("UI.Skalierung", UiSkalierung);
        Fall("UI.Farbschema", UiFarbschema);
        Fall("ToggleSwitch", ToggleSchalter);
        Fall("ToggleSwitch.Rand", ToggleRand);
        Fall("FluentCard", FluentKarte);
        Fall("Hinweise.Umbruch", HinweisUmbruch);
        Fall("Grafikauswahl.Abgleich", GrafikAbgleich);
        Fall("Softwarepakete.Auswahl", SoftwareAuswahl);
        Fall("Softwarepakete.Ereignisse", SoftwareEreignisse);
        Fall("Datenbank.Referenzen", DatenbankReferenzen);
        Fall("Aenderungen.Softwarepaket", AenderungSoftwarepaket);
        Fall("Netzlaufwerk.Pfad", NasPfad);
        Fall("Netzlaufwerk.Konfiguration", NasKonfiguration);
        Fall("Netzlaufwerk.Ergebnis", NasErgebnis);
        Fall("Wartung.Vertragszeile", WartungVertragszeile);
        Fall("Dialog.Farbschema", DialogFarbschema);
        Fall("Oberflaeche.Kontrast", Kontrast);
        Fall("Startknopf.Beschriftung", StartknopfBeschriftung);
        Fall("Zeitangabe.Minuten", Zeitangabe);
        Fall("Lasttest.Gesamtdauer", LasttestGesamtdauer);
        Fall("Lasttest.Seite", LasttestSeite);
        Fall("Lasttest.Sensoren", LasttestSensoren);
        Fall("Startuebersicht", Startuebersicht);
        Fall("Wartung.Detailtext", WartungDetailtext);
        Fall("Voreinstellung.Altwerte", VoreinstellungAltwerte);
        Fall("Laufwerk.Kurzname", LaufwerkKurzname);
        Fall("Ablage.Kurzform", AblageKurzform);
        Fall("Etikett.Risikostufe", EtikettRisikostufe);
        Fall("Aufklappgruppe", Aufklappgruppe);
        Fall("Diagnose.Profile", DiagnoseProfile);
        Fall("Etikett.Schreibweise", EtikettSchreibweise);
        Fall("Karte", KarteRahmen);
        Fall("StartseitenElemente", StartseitenElemente);
        Fall("UI.VersionNumber", UiVersionsvergleich);
        Fall("SettingRow.Dynamik", SettingRowDynamik);
        Fall("CategoryPickerItem.Kurztitel", CategoryPickerKurztitel);
        Fall("UI.SkalierungDpi", UiSkalierungDpi);
        Fall("UI.IconByName", UiSymbolNachName);
        Fall("Update.Versionsvergleich", UpdateVersionsvergleich);
        Fall("Ergebnis.Einordnung", ErgebnisEinordnung);
        Fall("Ergebnis.Laufwerkspillen", ErgebnisLaufwerkspillen);
        Fall("Optimierung.Sperre", OptimierungSperre);
        Fall("Optimierung.Zaehler", OptimierungZaehler);
        Fall("Tools.Platzhalter", ToolsPlatzhalter);
        Fall("Tools.Raster", ToolsRaster);
        Fall("Softwarepakete.Liste", SoftwareListe);
        Fall("Softwarepakete.Installiert", SoftwareInstalliert);
        Fall("Update.Release", UpdateRelease);
        Fall("Referenz.Median", ReferenzMedian);
        Fall("Akzent.Farben", AkzentFarben);
        Fall("Akzent.Windows", AkzentWindows);
        Fall("Bewegung.Zeitgeber", BewegungZeitgeber);
        Fall("Bewegung.Abgeschaltet", BewegungAbgeschaltet);
        Fall("Ringanzeige", RingBogen);
        Fall("Ergebnis.Ordner", ErgebnisOrdner);
        Fall("Einstellungen.Werte", EinstellungenWerte);
        Fall("Modulseite.Rahmen", ModulseiteRahmen);
        Fall("Laufwerkszeile", LaufwerkszeileSchalter);
        Fall("Umfang.Auswahl", UmfangAuswahl);
        Fall("Umbruch.Hoehe", UmbruchHoehe);
        Fall("Ergebnis.Befundzeile", ErgebnisBefundzeile);
        Fall("Benchmark.Seite", BenchmarkSeite);
        Fall("Diagnose.Seite", DiagnoseSeite);
        Fall("Ergebnis.Seitenleiste", ErgebnisSeitenleiste);
        Fall("Ergebnis.Datenbank", ErgebnisDatenbank);
        Fall("Umzug.Seite", UmzugSeite);
        Fall("Umzug.Platz", UmzugPlatz);
        Fall("Modulseite.Kopf", ModulseiteKopf);
        Fall("Liste.Zeilen", ListeZeilen);
        Fall("Aenderungen.Buendelung", AenderungenBuendelung);
        Fall("Aenderungen.Seite", AenderungenSeite);
        Fall("Sensoren.Seite", SensorenSeite);
        Fall("Geraete.Liste", GeraeteListe);
        Fall("Geraete.OhneBenchmark", GeraeteOhneBenchmark);
        Fall("Dialog.Knoepfe", DialogKnoepfePruefen);
        Fall("Darstellung.Startseite", DarstellungStartseite);
        Fall("Startseite.Bauteile", StartseiteBauteile);
        Fall("Geraete.Vergleich", GeraeteVergleich);
        Fall("Geraete.Lage", GeraeteLage);
        Fall("Datenbank.Seite", DatenbankSeite);
        Fall("Datenbank.KleinesFenster", DatenbankKleinesFenster);
        Fall("Versionen.Spaeter", VersionenSpaeter);
        Fall("Hintergrund.Sperre", HintergrundSperre);
        Fall("Update.Pruefsumme", UpdatePruefsumme);
        Fall("Tastenkuerzel", Tastenkuerzel);
        Fall("Ergebnis.Dauer", ErgebnisDauer);
        Fall("Startseite.Neuaufbau", StartseiteNeuaufbau);
        Fall("Aenderungen.Geraet", AenderungenGeraet);
        Fall("Update.WasIstNeu", UpdateWasIstNeu);
        Fall("Datenbank.Tasten", DatenbankTasten);
        Fall("Datenbank.Geraet", DatenbankGeraet);
        Fall("Seiten.Einheitlich", SeitenEinheitlich);
        Fall("Sensoren.Hervorhebung", SensorenHervorhebung);
        Fall("Sensoren.ImLauf", SensorenImLauf);
        Fall("Einstellungen.SicherSchreiben", EinstellungenSicherSchreiben);
        Fall("Hintergrund.Startknopf", HintergrundStartknopf);
        Fall("Befunde.Titel", BefundeTitel);
        Fall("Befunde.Ratschlaege", BefundeRatschlaege);
        Fall("Lauf.Textbericht", LaufTextbericht);
        Fall("Lauf.KiDatei", LaufKiDatei);
        Fall("Lauf.Anhang", LaufAnhang);
        Fall("Lauf.Laufdatei", LaufLaufdatei);
        Fall("Ergebnis.Ansichten", ErgebnisAnsichten);
        Fall("Befund.Buendel", BefundBuendel);
        Fall("Sensoren.Abschnitte", SensorAbschnitte);
        Fall("Details.Gruppen", DetailGruppen);
        Fall("Ergebnis.Laufwahl", ErgebnisLaufwahl);
        Fall("Ergebnis.Rueckweg", ErgebnisRueckweg);
        Fall("Vergleich.Seite", VergleichSeite);
        Fall("Vergleich.Ansichten", VergleichAnsichten);
        Fall("Verbrauch.Modell", VerbrauchModell);
        Fall("Ergebnis.Energie", ErgebnisEnergie);
        Fall("Lauf.StartUndAkku", LaufStartUndAkku);
        Fall("Ergebnis.Referenz", ErgebnisReferenz);
        Fall("Ergebnis.Messwertwahl", ErgebnisMesswertwahl);
        Fall("Ergebnis.Systemstart", ErgebnisSystemstart);
        Fall("Ergebnis.Lasttest", ErgebnisLasttest);
        Fall("Befunde.Verweis", BefundeVerweis);
        Fall("Lauf.Weitergeben", LaufWeitergeben);
        Fall("Vorabversion.Kennzeichen", VorabKennzeichen);
        Fall("Wartung.Schnellstart", WartungSchnellstart);
        Fall("Umzug.ScanHintergrund", UmzugScanHintergrund);
        foreach (string l in outLines) System.Console.WriteLine(l);
        return 0;
    }

    delegate void Pruefung();
    // ab v4.18 mit Dauer je Fall (Zeile ZEIT|Name|ms, Get-GuiSelbsttest legt sie in MinibenchGuiSelbsttestZeit ab)
    // Zweites Argument "2/4": nur jeder vierte Fall ab dem zweiten, damit sich der Selbsttest auf Prozesse aufteilen lässt
    static int fallNr, fallTeil = 1, fallTeile = 1;
    static void Fall(string name, Pruefung p)
    {
        if (fallNr++ % fallTeile != fallTeil - 1) return;
        System.Diagnostics.Stopwatch uhr = System.Diagnostics.Stopwatch.StartNew();
        try { p(); outLines.Add("OK|" + name); }
        catch (System.Exception ex) { outLines.Add("FEHL|" + name + "|" + ex.Message.Replace("\r", " ").Replace("\n", " ")); }
        outLines.Add("ZEIT|" + name + "|" + uhr.ElapsedMilliseconds.ToString(System.Globalization.CultureInfo.InvariantCulture));
    }
    static void Ist(bool bedingung, string text) { if (!bedingung) throw new System.Exception(text); }

    // ab v4.11: Protokoll gehört über die Gerätekennung zu diesem PC (auch nach Umbenennen), "fehlgeschlagen" bleibt offen
    static void AenderungenGeraet()
    {
        string alt = ChangeEntry.EigeneGeraetId;
        try
        {
            string hier = System.Environment.MachineName;
            ChangeEntry.EigeneGeraetId = "G-EIGEN";
            Ist(ChangeEntry.IstDiesesGeraet("ALTERNAME", "G-EIGEN"), "umbenannter PC mit gleicher Kennung gilt als dieser PC");
            Ist(!ChangeEntry.IstDiesesGeraet(hier, "G-FREMD"), "gleicher Name, andere Kennung gilt als anderer PC");
            Ist(ChangeEntry.IstDiesesGeraet(hier, ""), "Protokoll ohne Kennung: Name entscheidet");
            Ist(!ChangeEntry.IstDiesesGeraet("ANDERER", ""), "Protokoll ohne Kennung, anderer Name");
            ChangeEntry.EigeneGeraetId = "";
            Ist(ChangeEntry.IstDiesesGeraet(hier, "G-FREMD"), "eigene Kennung unbekannt: Name entscheidet");
            ChangeEntry.EigeneGeraetId = "G-EIGEN";
            ChangeEntry a = new ChangeEntry(); a.Computer = "ALTERNAME"; a.GeraetId = "G-EIGEN"; a.Status = "fehlgeschlagen"; a.FilePath = "x.json"; a.Lauf = "2026-11-01 10:00:00";
            Ist(a.Undoable, "fehlgeschlagener Eintrag dieses Geräts ist erneut zurücknehmbar");
            List<ChangeLauf> l = ChangeLauf.Gruppiere(new List<ChangeEntry> { a }, null);
            Ist(l.Count == 1 && l[0].DieserPc && l[0].Aktiv == 1, "Lauf mit offenem Eintrag gehört zu diesem PC");
            Ist(ChangeLauf.Aufzuraeumen(l, true, 0, true, System.DateTime.Now).Count == 0, "Aufräumen lässt offenes Protokoll dieses Geräts liegen");
        }
        finally { ChangeEntry.EigeneGeraetId = alt; }
    }

    static void UiSkalierung()
    {
        float alt = UI.DpiScale;
        try
        {
            UI.DpiScale = 1.0f; Ist(UI.S(100) == 100 && UI.SF(50f) == 50f, "100 %");
            UI.DpiScale = 1.5f; Ist(UI.S(100) == 150 && UI.S(74) == 111 && UI.SF(10f) == 15f, "150 %");
            UI.DpiScale = 2.0f; Ist(UI.S(100) == 200 && UI.SF(10f) == 20f, "200 %");
        }
        finally { UI.DpiScale = alt; }
    }

    static void UiFarbschema()
    {
        UI.SetTheme(false);
        Ist(!UI.IsDark && UI.Bg.GetBrightness() > 0.8f && UI.Text.GetBrightness() < 0.3f, "hell: heller Grund, dunkle Schrift");
        UI.SetTheme(true);
        Ist(UI.IsDark && UI.Bg.GetBrightness() < 0.3f && UI.Text.GetBrightness() > 0.8f, "dunkel: dunkler Grund, helle Schrift");
        UI.SetTheme(false);
    }

    static void ToggleSchalter()
    {
        using (ToggleSwitch t = new ToggleSwitch())
        {
            int n = 0; t.CheckedChanged += delegate { n++; };
            Ist(!t.Checked, "Vorgabe aus");
            t.Checked = true; Ist(t.Checked && n == 1, "Einschalten meldet CheckedChanged");
            t.Checked = true; Ist(n == 1, "gleicher Wert meldet nichts");
        }
    }

    // ab v4.09: Die Pille liegt mit Abstand im Element. Bis v4.08 füllte sie es ganz aus; Kontur und Fokusrahmen lagen
    // auf oder außerhalb der Kante und wurden rechts und unten abgeschnitten. In der Zeile steht sie an derselben Stelle.
    static void ToggleRand()
    {
        using (ToggleSwitch t = new ToggleSwitch())
        {
            Rectangle p = t.Pille; int r = UI.S(ToggleSwitch.Rand);
            Ist(p.Width == UI.S(38) && p.Height == UI.S(20), "Pille 38 x 20: " + p);
            Ist(r >= 3 && p.Left >= r && p.Top >= r && p.Right <= t.Width - r && p.Bottom <= t.Height - r, "Abstand der Pille zur Kante: " + p + " in " + t.Size);
            Ist(p.Left - UI.S(2) >= 0 && p.Top - UI.S(2) >= 0 && p.Right + UI.S(2) <= t.Width - 1 && p.Bottom + UI.S(2) <= t.Height - 1, "Fokusrahmen liegt im Element");
            // von außen kleiner gesetzt: Die Pille schrumpft mit, statt an der Kante abgeschnitten zu werden
            t.Size = new Size(UI.S(30), UI.S(16));
            p = t.Pille;
            Ist(p.Left >= r && p.Top >= r && p.Right <= t.Width - r && p.Bottom <= t.Height - r, "kleines Element: Pille bleibt innen: " + p);
        }
        using (ToggleSwitch sw = new ToggleSwitch())
        using (SettingRow row = new SettingRow("Titel", "Beschreibung der Zeile", sw))
        {
            row.Width = 500;
            Ist(sw.Left + sw.Pille.Right == row.Width - UI.S(16), "Pille endet wie bisher 16 px vor dem Rand der Zeile: " + (sw.Left + sw.Pille.Right));
            Ist(sw.Left >= 0 && sw.Right <= row.Width && sw.Top >= 0 && sw.Bottom <= row.Height, "Schalter liegt ganz in der Zeile: " + sw.Bounds + " in " + row.Size);
            Badge b = new Badge("2 Min.", "skip"); row.AddBadge(b);
            Ist(b.Right == sw.Left + sw.Pille.Left - UI.S(10), "Etikett 10 px links der Pille: " + b.Right);
        }
        using (FluentCard c = new FluentCard("Testkarte", "Beschreibung", UI.IcoDiag))
        {
            c.Width = 400;
            Ist(c.Toggle.Left >= 0 && c.Toggle.Right <= c.Width && c.Toggle.Top >= 0 && c.Toggle.Bottom <= c.Height, "Schalter liegt ganz in der Karte");
        }
    }

    static void FluentKarte()
    {
        using (FluentCard c = new FluentCard("Testkarte", "Beschreibung", UI.IcoDiag))
        {
            int n = 0; c.CheckedChanged += delegate { n++; };
            Ist(c.Title == "Testkarte" && c.Description == "Beschreibung" && !c.Checked, "Titel, Text, Vorgabe aus");
            c.Checked = true; Ist(c.Checked && n == 1, "Haken meldet CheckedChanged");
        }
    }

    static void HinweisUmbruch()
    {
        string lang = "";
        for (int i = 0; i < 60; i++) lang += (i > 0 ? " " : "") + "wort";
        string w = DiagGui.WrapTip(lang + "\r\nzweiter Absatz");
        foreach (string l in w.Split(new string[] { "\r\n" }, System.StringSplitOptions.None)) Ist(l.Length <= 90, "Zeile über 90 Zeichen: " + l.Length);
        Ist(w.EndsWith("\r\nzweiter Absatz"), "vorhandener Umbruch bleibt");
        Ist(DiagGui.WrapTip("") == "" && DiagGui.WrapTip(null) == "", "leer bleibt leer");
    }

    static ComboBox Box(int n, int sel)
    {
        ComboBox c = new ComboBox();
        for (int i = 0; i < n; i++) c.Items.Add("Eintrag " + i);
        c.SelectedIndex = sel;
        return c;
    }

    // Benchmark und Lasttest halten Auflösung, Anzeige und Grafikeinheit gleich, in beide Richtungen (Fehler bis 3.52:
    // die Wahl auf der Seite Lasttest sprang auf den Wert des Benchmarks zurück)
    static void GrafikAbgleich()
    {
        ComboBox[] bench = new ComboBox[] { Box(2, 0), Box(3, 0), Box(3, 0) };
        ComboBox[] last = new ComboBox[] { Box(2, 0), Box(3, 0), Box(3, 0) };
        last[2].SelectedIndex = 2;
        DiagGui.CopySelection(last, bench);
        Ist(bench[2].SelectedIndex == 2, "Lasttest -> Benchmark: Grafikeinheit übernommen");
        Ist(last[2].SelectedIndex == 2, "Lasttest behält seine Wahl");
        bench[0].SelectedIndex = 1;
        DiagGui.CopySelection(bench, last);
        Ist(last[0].SelectedIndex == 1 && last[2].SelectedIndex == 2, "Benchmark -> Lasttest: Auflösung übernommen, Grafikeinheit gleich");
        // fehlende Liste (keine Grafikauswahl) und Index außerhalb der Zielliste bleiben ohne Wirkung
        ComboBox[] kurz = new ComboBox[] { Box(2, 1), null, Box(1, 0) };
        DiagGui.CopySelection(last, kurz);
        Ist(kurz[0].SelectedIndex == 1, "erste Liste übernommen");
        Ist(kurz[2].SelectedIndex == 0, "ungültiger Index wird nicht übernommen");
        DiagGui.CopySelection(null, bench); DiagGui.CopySelection(bench, null);
    }

    static void SoftwareAuswahl()
    {
        string[] ids = new string[] { "Google.Chrome", "7zip.7zip", "VideoLAN.VLC" };
        string[] names = new string[] { "Google Chrome", "7-Zip; \"x\"=y", "VLC" };
        string spec = DiagGui.WingetSpec(new System.Collections.Generic.List<int>(new int[] { 0, 1, 7 }), ids, names);
        Ist(spec == "Google.Chrome=Google Chrome;7zip.7zip=7-Zip, 'x'-y", "Spezifikation: " + spec);
        // je Paket list (120 s) + install (1200 s) + list (120 s) im Arbeitsprozess
        Ist(DiagGui.WingetTimeoutSec(3) >= 3 * (120 + 1200 + 120) + 60, "Frist der Oberfläche liegt über den Fristen des Arbeitsprozesses");
    }

    static void SoftwareEreignisse()
    {
        string st, tx;
        Ist(DiagGui.ParseWingetEvent("@@PAKET|1|2|Google.Chrome|installiert|Google Chrome installiert¦ok", out st, out tx), "Paketereignis erkannt");
        Ist(st == "installiert" && tx == "Google Chrome installiert|ok", "Status und Text: " + st + " / " + tx);
        Ist(!DiagGui.ParseWingetEvent("@@RESULT|1|0|0", out st, out tx), "anderes Ereignis wird nicht gelesen");
        Ist(!DiagGui.ParseWingetEvent("@@PAKET|1|2", out st, out tx), "unvollständige Zeile wird nicht gelesen");
    }

    static void DatenbankReferenzen()
    {
        string dir = System.IO.Path.Combine(System.IO.Path.Combine(System.IO.Path.Combine(root, "src"), "Daten"), "Referenzen");
        System.Collections.Generic.List<DbEntry> l = DbEntry.Load(dir);
        Ist(l.Count >= 5, "mindestens 5 Referenzprofile, gelesen: " + l.Count);
        foreach (DbEntry e in l)
        {
            Ist(e.Name.Length > 0 && e.Computer.Length > 0 && e.Cpu.Length > 0 && e.Werte.Count > 0, "Profil vollständig: " + e.Path);
            Ist(e.Kerne > 0 && e.Threads > 0, "Kerne und Threads vorhanden: " + e.Path);
        }
    }

    // Ein Eintrag, wie ihn Install-SoftwarePaket schreibt, erscheint auf der Seite Änderungen und ist rückgängig machbar
    static void AenderungSoftwarepaket()
    {
        string dir = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "MinibenchSelbsttest_" + System.Guid.NewGuid().ToString("N"));
        string pc = System.IO.Path.Combine(dir, "PC");
        System.IO.Directory.CreateDirectory(pc);
        try
        {
            string json = "{\"Format\":\"Minibench-Aenderungen/1\",\"Computer\":\"" + System.Environment.MachineName + "\",\"GeraetId\":\"\",\"Version\":\"3.53\",\"Lauf\":\"2026-10-09 10:00:00\",\"Bericht\":\"\",\"Eintraege\":[" +
                "{\"Id\":1,\"Zeit\":\"2026-10-09 10:01:00\",\"Modul\":\"Tools\",\"Schritt\":\"Softwarepaket\",\"Titel\":\"7-Zip installiert (winget)\",\"Risiko\":\"Eingriff\",\"Art\":\"Softwarepaket\",\"Ziel\":\"7zip.7zip\",\"Vorher\":\"nicht installiert\",\"Nachher\":\"installiert\",\"Daten\":{\"PaketId\":\"7zip.7zip\",\"Name\":\"7-Zip\"},\"Gegenbefehl\":\"winget uninstall --id 7zip.7zip -e\",\"Status\":\"aktiv\",\"Ergebnis\":\"\"}]}";
            System.IO.File.WriteAllText(System.IO.Path.Combine(pc, "20261009_100000.json"), json, new System.Text.UTF8Encoding(false));
            System.Collections.Generic.List<ChangeEntry> l = ChangeEntry.Load(dir);
            Ist(l.Count == 1, "ein Eintrag gelesen: " + l.Count);
            Ist(l[0].Art == "Softwarepaket" && l[0].Risiko == "Eingriff" && l[0].Ziel == "7zip.7zip", "Art, Risiko, Ziel");
            Ist(l[0].Undoable, "auf diesem PC rückgängig machbar");
        }
        finally { try { System.IO.Directory.Delete(dir, true); } catch { } }
    }

    // ab v3.54: Netzlaufwerk als Spiegel (NasAblage in DiagGui_Modelle.cs)
    static void NasPfad()
    {
        Ist(NasAblage.PfadFehler(@"\\TRUENAS\Multimedia\MiniBench") == "", "UNC-Pfad gültig");
        Ist(NasAblage.PfadFehler(@"\\nas\freigabe") == "", "Freigabe ohne Unterordner gültig");
        Ist(NasAblage.PfadFehler(@"\TRUENAS\Multimedia\MiniBench").Contains("nur einem"), "ein führendes \\ wird erkannt (Ordner TRUENAS auf dem Stick)");
        Ist(NasAblage.PfadFehler(@"TRUENAS\Multimedia").Length > 0, "relativer Pfad abgelehnt");
        Ist(NasAblage.PfadFehler("").Length > 0 && NasAblage.PfadFehler(null).Length > 0, "leer abgelehnt");
        Ist(NasAblage.Freigabe(@"\\TRUENAS\Multimedia\MiniBench\Daten") == @"\\TRUENAS\Multimedia", "Freigabe aus dem Pfad");
        Ist(NasAblage.Freigabe(@"I:\TRUENAS") == "", "Laufwerk hat keine Freigabe");
        Ist(!NasAblage.Erreichbar(@"\TRUENAS\Multimedia", 200), "ungültiger Pfad gilt nie als erreichbar");
        Ist(!NasAblage.OrdnerBereit(@"\TRUENAS\Multimedia", 200), "ungültiger Pfad wird nie angelegt");
        Ist(NasAblage.Vereinheitlichen(@" \\nas\daten\ ") == @"\\nas\daten" && NasAblage.Vereinheitlichen(@"Z:\") == @"Z:\" && NasAblage.Vereinheitlichen("Z:") == @"Z:\", "Pfade vereinheitlichen (Laufwerksstamm bleibt Z:\\)");
    }

    static void NasKonfiguration()
    {
        string d = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "mb_nas_" + System.Guid.NewGuid().ToString("N"));
        try
        {
            string p, b;
            Ist(!NasAblage.LeseKonfig(d, out p, out b), "ohne Netzwerk.json keine Konfiguration");
            Ist(NasAblage.AblageText(d) == "Datenordner: " + d, "ohne Netzlaufwerk nur der Datenordner");
            NasAblage.SchreibeKonfig(d, @"\\TRUENAS\Multimedia\MiniBench\", "leo");
            Ist(NasAblage.LeseKonfig(d, out p, out b) && p == @"\\TRUENAS\Multimedia\MiniBench" && b == "leo", "Pfad und Benutzer gelesen: " + p + " / " + b);
            string t = System.IO.File.ReadAllText(NasAblage.KonfigDatei(d));
            Ist(!t.ToLowerInvariant().Contains("kennwort") && !t.ToLowerInvariant().Contains("passw"), "kein Kennwort in Netzwerk.json");
            Ist(NasAblage.AblageText(d).Contains("noch nicht abgeglichen"), "noch nicht abgeglichen");
            System.IO.Directory.CreateDirectory(System.IO.Path.Combine(d, "Abgleich"));
            System.IO.File.WriteAllText(System.IO.Path.Combine(System.IO.Path.Combine(d, "Abgleich"), "Stand.json"), "{\"Format\":\"Minibench-Abgleich/1\",\"Zeit\":\"2026-10-09 14:05:33\",\"Dateien\":[]}");
            Ist(NasAblage.LetzterAbgleich(d) == "09.10.2026 14:05", "Zeit des letzten Abgleichs: " + NasAblage.LetzterAbgleich(d));
            Ist(NasAblage.AblageText(d).Contains("zuletzt abgeglichen 09.10.2026 14:05"), "Zeile nennt den letzten Abgleich");
            // Schlüssel früherer Versionen
            System.IO.File.WriteAllText(NasAblage.KonfigDatei(d), "{\"NetzwerkPfad\":\"\\\\\\\\nas\\\\daten\"}");
            Ist(NasAblage.LeseKonfig(d, out p, out b) && p == @"\\nas\daten" && b == "", "Schlüssel NetzwerkPfad: " + p);
            NasAblage.LoescheKonfig(d);
            Ist(!System.IO.File.Exists(NasAblage.KonfigDatei(d)), "Netzwerk.json gelöscht");
        }
        finally { try { System.IO.Directory.Delete(d, true); } catch { } }
    }

    static void NasErgebnis()
    {
        bool ok, erreichbar;
        string t = NasAblage.ErgebnisText("1|3|2|1|0|0|1", out ok, out erreichbar);
        Ist(ok && erreichbar && t == "3 zum Netzlaufwerk, 2 auf den Stick, 1 gelöscht, 0 Konflikte, 0 Fehler", t);
        t = NasAblage.ErgebnisText("0|0|0|0|0|0|0", out ok, out erreichbar);
        Ist(!ok && !erreichbar && t.Contains("nicht erreichbar"), t);
        t = NasAblage.ErgebnisText("0|0|0|0|0|0|1|1", out ok, out erreichbar);
        Ist(!ok && erreichbar && NasAblage.Angehalten("0|0|0|0|0|0|1|1") && t.Contains("angehalten"), "angehalten: " + t);
        Ist(!NasAblage.Angehalten("1|3|2|1|0|0|1|0") && !NasAblage.Angehalten("1|3|2|1|0|0|1"), "nicht angehalten");
        t = NasAblage.ErgebnisText("", out ok, out erreichbar);
        Ist(!ok && t.StartsWith("Keine"), t);
    }

    static void WartungVertragszeile()
    {
        string alt = "S|Wartung|Temp|Massnahme|Eingriff|nie|keins|3|0|1|Temporäre Dateien löschen";
        string neu = "S|Wartung|Temp|Massnahme|Eingriff|nie|keins|3|0|1|Temporäre Dateien löschen|Bereinigung und Speicherplatz";
        string[] xAlt = alt.Split('|');
        string[] xNeu = neu.Split('|');
        ContractStep cAlt = new ContractStep();
        cAlt.Module = xAlt[1]; cAlt.Key = xAlt[2]; cAlt.Typ = xAlt[3]; cAlt.Risiko = xAlt[4]; cAlt.Neustart = xAlt[5]; cAlt.Rueckgaengig = xAlt[6];
        int mAlt; int.TryParse(xAlt[7], out mAlt); cAlt.Minuten = mAlt; cAlt.Vorauswahl = xAlt[8] == "1"; cAlt.Ueblich = xAlt[9] == "1"; cAlt.Text = xAlt[10];
        if (xAlt.Length >= 12) cAlt.Gruppe = xAlt[11];
        Ist(cAlt.Key == "Temp" && cAlt.Gruppe == "", "alt: 11 Felder, Gruppe leer");

        ContractStep cNeu = new ContractStep();
        cNeu.Module = xNeu[1]; cNeu.Key = xNeu[2]; cNeu.Typ = xNeu[3]; cNeu.Risiko = xNeu[4]; cNeu.Neustart = xNeu[5]; cNeu.Rueckgaengig = xNeu[6];
        int mNeu; int.TryParse(xNeu[7], out mNeu); cNeu.Minuten = mNeu; cNeu.Vorauswahl = xNeu[8] == "1"; cNeu.Ueblich = xNeu[9] == "1"; cNeu.Text = xNeu[10];
        if (xNeu.Length >= 12) cNeu.Gruppe = xNeu[11];
        Ist(cNeu.Key == "Temp" && cNeu.Gruppe == "Bereinigung und Speicherplatz", "neu: 12 Felder, Gruppe gelesen");
    }

    static void DialogFarbschema()
    {
        bool altDark = UI.IsDark;
        try
        {
            UI.SetTheme(true);
            using (Form dlg = new Form())
            {
                FlowLayoutPanel p = new FlowLayoutPanel();
                Label l = new Label(); l.Text = "Beispiel";
                CheckBox cb = new CheckBox(); cb.Text = "Option";
                RadioButton rb = new RadioButton(); rb.Text = "Wahl";
                TextBox tb = new TextBox(); tb.Text = "Eingabe";
                ComboBox cmb = new ComboBox(); cmb.Items.Add("Auswahl");
                LinkLabel ll = new LinkLabel(); ll.Text = "Verweis";
                Button btn = new Button(); btn.Text = "Schaltfläche";
                p.Controls.Add(l);
                p.Controls.Add(cb);
                p.Controls.Add(rb);
                p.Controls.Add(tb);
                p.Controls.Add(cmb);
                p.Controls.Add(ll);
                p.Controls.Add(btn);
                dlg.Controls.Add(p);
                UI.ThemeDialog(dlg);

                Ist(dlg.BackColor == UI.Bg, "Dialog BackColor gesetzt");
                Ist(dlg.ForeColor != System.Drawing.Color.Black && dlg.ForeColor != System.Drawing.SystemColors.ControlText, "Dialog ForeColor nicht schwarz");

                System.Collections.Generic.Queue<System.Windows.Forms.Control> q = new System.Collections.Generic.Queue<System.Windows.Forms.Control>();
                q.Enqueue(dlg);
                while (q.Count > 0)
                {
                    System.Windows.Forms.Control c = q.Dequeue();
                    if (c != dlg)
                    {
                        Ist(c.ForeColor != System.Drawing.Color.Black &&
                            c.ForeColor != System.Drawing.SystemColors.ControlText &&
                            c.ForeColor.ToArgb() != System.Drawing.Color.Black.ToArgb(),
                            c.GetType().Name + " hat im dunklen Schema keine schwarze Schrift (ist: " + c.ForeColor + ")");
                    }
                    foreach (System.Windows.Forms.Control kind in c.Controls) q.Enqueue(kind);
                }
            }
        }
        finally
        {
            UI.SetTheme(altDark);
        }
    }

    // ab v3.64: Schrift auf Akzentflächen und gedämpfte Hinweise erreichen in beiden Farbschemata mindestens 4,5:1
    // (bis 3.63 weiße Schrift auf #4CC2FF im Dunkelschema, etwa 2:1)
    static void Kontrast()
    {
        bool alt = UI.IsDark;
        try
        {
            foreach (bool dark in new bool[] { false, true })
            {
                UI.SetTheme(dark);
                string n = dark ? "dunkel: " : "hell: ";
                Ist(UI.ContrastRatio(UI.OnAccent, UI.Accent) >= 4.5, n + "Schrift auf Primärknopf " + UI.ContrastRatio(UI.OnAccent, UI.Accent).ToString("0.0"));
                Ist(UI.ContrastRatio(UI.Muted, UI.Panel) >= 4.5, n + "Hinweis auf Seite");
                Ist(UI.ContrastRatio(UI.Text, UI.Panel) >= 7, n + "Text auf Seite");
                Color fg, bg;
                foreach (string l in new string[] { "info", "warn", "crit", "ok", "skip" }) { UI.BadgeColors(l, out fg, out bg); Ist(UI.ContrastRatio(fg, bg) >= 4.5, n + "Etikett " + l); }
                using (Button b = UI.Primary("x")) Ist(b is PrimaryButton && b.ForeColor == UI.OnAccent && b.BackColor == UI.Accent, n + "UI.Primary nutzt OnAccent");
            }
            Ist(System.Math.Abs(UI.ContrastRatio(Color.White, Color.Black) - 21) < 0.01, "Weiß auf Schwarz 21:1");
        }
        finally { UI.SetTheme(alt); }
    }

    static void StartknopfBeschriftung()
    {
        Ist(DiagGui.StartButtonText(new System.Collections.Generic.List<string>()) == "Ablauf wählen", "kein Modul");
        Ist(DiagGui.StartButtonText(null) == "Ablauf wählen", "null");
        Ist(DiagGui.StartButtonText(new System.Collections.Generic.List<string>(new string[] { "Diagnose" })) == "Diagnose starten", "ein Modul");
        Ist(DiagGui.StartButtonText(new System.Collections.Generic.List<string>(new string[] { "Diagnose", "Lasttest", "Wartung" })) == "3 Module starten", "drei Module");
    }

    static void Zeitangabe()
    {
        Ist(DiagGui.MinText(45) == "45 Min.", "45");
        Ist(DiagGui.MinText(80) == "1 Std. 20 Min.", "80");
        Ist(DiagGui.MinText(120) == "2 Std.", "120");
        Ist(DiagGui.MinText(0) == "1 Min.", "mindestens 1");
    }

    // Komponenten laufen gleichzeitig: Gesamtdauer = längste gewählte Dauer
    static void LasttestGesamtdauer()
    {
        Ist(DiagGui.LoadTotalMinutes(new bool[] { true, false, true, false }, new int[] { 2, 60, 15, 5 }) == 15, "CPU 2 und GPU 15 ergibt 15");
        Ist(DiagGui.LoadTotalMinutes(new bool[] { false, false, false, false }, new int[] { 2, 2, 2, 2 }) == 0, "nichts gewählt");
        Ist(DiagGui.LoadTotalMinutes(new bool[] { true }, new int[] { 240 }) == 240, "eine Komponente");
        Ist(DiagGui.LoadTotalMinutes(null, null) == 0, "ohne Listen");
    }

    // ab v4.09: Seite Lasttest im Muster der Seite Benchmark. Schalter und Kontrollkästchen (Werte für Vorlagen und
    // Start) bleiben gleich, Dauer und Einstellungen stehen nur unter eingeschalteten Komponenten, der Kopf nennt Anzahl
    // und Gesamtdauer, Vorlagen mit den bisherigen Schlüsseln
    static void LasttestSeite()
    {
        string d = NeuerDatenordner();
        try
        {
            using (DiagGui g = NeueOberflaeche(d, new string[] { "0|Samsung SSD 980 1TB|NVMe|SSD|931,5 GB|C:|0" }))
            {
                Ist(g.lastRows.Length == 4 && g.lastSub.Length == 4, "vier Komponenten");
                foreach (SettingRow r in g.lastRows) Ist(r.Icon.Length > 0 && r.Title.Length > 0 && r.Description.Length > 0, "Zeile mit Symbol, Titel, Beschreibung: " + r.Title);
                Ist(g.lastRows[0].Checked && g.lastRows[1].Checked && g.lastRows[2].Checked && !g.lastRows[3].Checked, "Vorgabe: Datenträger aus");
                Ist(g.lastSubOffen[0] && g.lastSubOffen[1] && g.lastSubOffen[2] && !g.lastSubOffen[3], "Einstellungen nur unter eingeschalteten Komponenten");
                Ist(g.lastSeite.Anzahl.Text == "3 von 4 Komponenten" && g.lastSeite.Dauer.Text == "Gesamtdauer 2 Min.", "Seitenkopf: " + g.lastSeite.Anzahl.Text + ", " + g.lastSeite.Dauer.Text);
                Ist(g.ModuleMinutes(2) == 3, "Schätzung des Moduls 3 Min. (Gesamtdauer und Vorbereitung): " + g.ModuleMinutes(2));
                // Schalter -> Wert
                g.lastRows[3].Toggle.UserToggle();
                System.Collections.Generic.Dictionary<string, object> v = g.CaptureSettings();
                Ist(System.Convert.ToBoolean(v["Last.Disk"]) && g.lastSubOffen[3] && g.lastSeite.Anzahl.Text == "4 von 4 Komponenten", "Datenträger an: Wert folgt, Einstellungen offen");
                foreach (string k in new string[] { "Last.CPU", "Last.CPUDauer", "Last.RAM", "Last.RAMDauer", "Last.RAMAnteil", "Last.GPU", "Last.GPUDauer", "Last.Disk", "Last.DiskDauer", "Last.Laufwerk", "Last.AbbruchCpu", "Last.AbbruchGpu" })
                    Ist(v.ContainsKey(k), "Schlüssel der Vorlagen: " + k);
                // Wert -> Schalter und Dauer (Vorlage)
                System.Collections.Generic.Dictionary<string, object> alt = new System.Collections.Generic.Dictionary<string, object>();
                alt["Last.CPU"] = false; alt["Last.RAM"] = true; alt["Last.GPU"] = true; alt["Last.Disk"] = false; alt["Last.GPUDauer"] = "15 Min."; alt["Last.RAMDauer"] = "5 Min.";
                g.ApplySettings(alt);
                Ist(!g.lastRows[0].Checked && g.lastRows[1].Checked && g.lastRows[2].Checked && !g.lastRows[3].Checked, "Vorlage stellt die Schalter");
                Ist(!g.lastSubOffen[0] && g.lastSubOffen[2] && !g.lastSubOffen[3], "Bereiche folgen der Vorlage");
                Ist(g.lastSeite.Anzahl.Text == "2 von 4 Komponenten" && g.lastSeite.Dauer.Text == "Gesamtdauer 15 Min.", "längste Dauer bestimmt die Gesamtdauer: " + g.lastSeite.Dauer.Text);
                Ist(g.ModuleMinutes(2) == 16, "Schätzung des Moduls 16 Min.: " + g.ModuleMinutes(2));
                // alle aus
                foreach (SettingRow r in g.lastRows) if (r.Checked) r.Toggle.UserToggle();
                Ist(g.lastSeite.Anzahl.Text == "0 von 4 Komponenten" && g.lastSeite.Dauer.Text == "keine Komponente gewählt", "nichts gewählt: " + g.lastSeite.Dauer.Text);
                g.ShowPage(3);
                Ist(g.lastSeite.Breite > 0 && g.lastSeite.Spalten.Width == g.lastSeite.Breite, "Seite auf Seitenbreite geordnet");
            }
        }
        finally { Raeume(d); }
    }

    // Karte Sensoren der Seite Lasttest: nennt, woher die CPU-Werte kommen, je nach Einstellung und installiertem Treiber
    static void LasttestSensoren()
    {
        string a = DiagGui.LastSensorText(true, ""), b = DiagGui.LastSensorText(true, "2.0.1"), c = DiagGui.LastSensorText(false, "2.0.1");
        Ist(a.Contains("vorübergehend installiert") && a.Contains("wieder entfernt"), "ohne installierten Treiber: " + a);
        Ist(b.Contains("PawnIO 2.0.1 ist installiert") && b.Contains("bleibt unverändert") && !b.Contains("vorübergehend"), "installierter Treiber bleibt: " + b);
        Ist(c.Contains("wird nicht verwendet") && !c.Contains("installiert"), "Treiber abgewählt: " + c);
        Ist(DiagGui.LastSensorText(true, null) == a, "ohne Angabe wie nicht installiert");
    }

    // Zusammenfassung vor dem Start nur bei Eingriffen, Neustarts oder ohne Wiederherstellungspunkt
    static void Startuebersicht()
    {
        System.Collections.Generic.List<StartPunkt> nurAendern = new System.Collections.Generic.List<StartPunkt>();
        nurAendern.Add(new StartPunkt("Wartung", "Zeit synchronisieren", "Aendern", "nie"));
        Ist(!StartUebersicht.Noetig(nurAendern, false), "nur Ändern ohne Neustart: kein Dialog");
        Ist(!StartUebersicht.Noetig(null, false), "nichts gewählt: kein Dialog");
        Ist(StartUebersicht.Noetig(nurAendern, true), "ohne Wiederherstellungspunkt: Dialog");
        System.Collections.Generic.List<StartPunkt> ein = new System.Collections.Generic.List<StartPunkt>(nurAendern);
        ein.Add(new StartPunkt("Wartung", "Systemdateien reparieren", "Eingriff", "nie"));
        Ist(StartUebersicht.Noetig(ein, false), "Eingriff: Dialog");
        System.Collections.Generic.List<StartPunkt> neu = new System.Collections.Generic.List<StartPunkt>();
        neu.Add(new StartPunkt("Optimierung", "Schnellstart aus", "Aendern", "moeglich"));
        Ist(StartUebersicht.Noetig(neu, false), "Neustart möglich: Dialog");
        string t = StartUebersicht.Text(new System.Collections.Generic.List<string>(new string[] { "Diagnose", "Wartung" }), "ca. 40 Min.", ein,
            new System.Collections.Generic.List<string>(new string[] { "Wartung|0" }), null);
        Ist(t.StartsWith("Ablauf: Diagnose  →  Wartung, ca. 40 Min."), "Ablauf und Dauer");
        Ist(t.Contains("1 Eingriff ohne automatisches Rückgängig") && t.Contains("Systemdateien reparieren (Wartung)"), "Eingriff genannt");
        Ist(t.Contains("Wartung: Es wird KEIN Wiederherstellungspunkt angelegt."), "Wiederherstellungspunkt");
        Ist(!t.Contains("Zeit synchronisieren"), "Ändern ohne Neustart steht nicht in der Liste");
        Ist(!System.Text.RegularExpressions.Regex.IsMatch(t, @"(^|\n)\s*[-–] "), "ohne Spiegelstriche");
    }

    static void WartungDetailtext()
    {
        string[] a = DiagGui.SplitDetail("Systemdateien reparieren (sfc /scannow, nach DISM)");
        Ist(a[0] == "Systemdateien reparieren" && a[1] == "sfc /scannow, nach DISM", "Titel und Befehl getrennt");
        string[] b = DiagGui.SplitDetail("Netzwerk zurücksetzen (DNS-Cache, Winsock, TCP/IP), Neustart nötig");
        Ist(b[0] == "Netzwerk zurücksetzen" && b[1] == "DNS-Cache, Winsock, TCP/IP", "Neustart steht als Etikett, nicht im Text");
        string[] c = DiagGui.SplitDetail("Windows-Zeit neu synchronisieren");
        Ist(c[0] == "Windows-Zeit neu synchronisieren" && c[1] == "", "ohne Klammer");
        string[] d = DiagGui.SplitDetail("Datenträgerbereinigung (cleanmgr mit allen Kategorien außer Downloads)");
        Ist(d[0] == "Datenträgerbereinigung" && d[1].StartsWith("cleanmgr"), "cleanmgr");
        Ist(DiagGui.SplitDetail(null)[0] == "", "null");
    }

    // Voreinstellungen vor v3.64 speichern die alten Texte der Auswahllisten
    static void VoreinstellungAltwerte()
    {
        Ist(DiagGui.SameChoice("2 Min.", "2 Minuten"), "2 Minuten");
        Ist(DiagGui.SameChoice("120 Min.", "120 Minuten"), "120 Minuten");
        Ist(DiagGui.SameChoice("Automatisch", "automatisch (TjMax, sonst 100 °C)"), "automatisch");
        Ist(!DiagGui.SameChoice("5 Min.", "2 Minuten"), "andere Zahl");
        Ist(!DiagGui.SameChoice("25 %", "25 Minuten"), "andere Einheit");
        Ist(!DiagGui.SameChoice("", "2 Minuten") && !DiagGui.SameChoice("2 Min.", null), "leer");
    }

    static void LaufwerkKurzname()
    {
        Ist(DiagGui.ShortDiskName("NVMe PC SN820 NVMe WD 4096GB") == "PC SN820 WD", DiagGui.ShortDiskName("NVMe PC SN820 NVMe WD 4096GB"));
        Ist(DiagGui.ShortDiskName("Samsung SSD 870 EVO 1TB") == "Samsung SSD 870 EVO", "Samsung");
        Ist(DiagGui.ShortDiskName("NVMe") == "NVMe", "nichts übrig: Originalname");
    }

    static void AblageKurzform()
    {
        Ist(DiagGui.AblageKurz("\\\\nas.example.org\\home\\nutzer\\Desktop\\LMB\\Minibench-Daten") == "Ablage: ...\\LMB\\Minibench-Daten", DiagGui.AblageKurz("\\\\nas.example.org\\home\\nutzer\\Desktop\\LMB\\Minibench-Daten"));
        Ist(DiagGui.AblageKurz("E:\\Minibench-Daten") == "Ablage: E:\\Minibench-Daten", "Stick");
        Ist(DiagGui.AblageKurz("") == "Ablage: kein Datenordner", "leer");
    }

    static void EtikettRisikostufe()
    {
        Ist(UI.RiskLevel("Aendern") == "info" && UI.RiskLevel("Eingriff") == "warn" && UI.RiskLevel("Zerstoerend") == "crit" && UI.RiskLevel("Lesen") == "ok", "Stufen");
        using (Badge b = new Badge("Eingriff", "warn"))
        {
            Ist(b.Visible && b.Width > b.Height && b.Level == "warn", "sichtbar und breiter als hoch");
            b.Text = ""; Ist(!b.Visible, "ohne Text unsichtbar");
            b.Text = "bereits aktiv"; Ist(b.Visible, "wieder sichtbar");
        }
    }

    static void Aufklappgruppe()
    {
        using (GroupHeader h = new GroupHeader("Prüfungen"))
        {
            int n = 0; h.Toggled += delegate { n++; };
            Ist(!h.Expanded, "Vorgabe zu");
            System.Reflection.MethodInfo flip = typeof(GroupHeader).GetMethod("Flip", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            flip.Invoke(h, null);
            Ist(h.Expanded && n == 1, "Klick klappt auf und meldet Toggled");
            h.Expanded = false; Ist(!h.Expanded && n == 1, "Setzen von außen meldet nichts");
            h.CountText = "2 von 4 gewählt"; Ist(h.CountText == "2 von 4 gewählt", "Zähler");
        }
    }

    // Profile der Diagnose: Schätzung passt zur Fußleiste (vorher drei verschiedene Zeitangaben)
    static void DiagnoseProfile()
    {
        Ist(DiagGui.DiagMinutes(new bool[] { true, true, true, true, true, true, true, true }) == 14, "Vollständig 14 Min.");
        Ist(DiagGui.DiagMinutes(new bool[] { true, true, false, false, false, true, true, false }) == 6, "Schnell 6 Min.");
        Ist(DiagGui.DiagMinutes(null) == 0, "ohne Prüfungen Grundzeit");
    }

    // ab v3.65: Stufen in der Laufansicht wie die Etiketten der Einstellungsseiten
    static void EtikettSchreibweise()
    {
        Ist(DiagGui.BadgeCase("KRITISCH") == "Kritisch", "KRITISCH");
        Ist(DiagGui.BadgeCase("warnung") == "Warnung", "warnung");
        Ist(DiagGui.BadgeCase("OK") == "OK" && DiagGui.BadgeCase("ok") == "OK", "OK bleibt Kürzel");
        Ist(DiagGui.BadgeCase(null) == "" && DiagGui.BadgeCase("  ") == "", "leer");
    }

    // ab v3.65: Karten haben den Grund der Seite und lassen Platz für den Rahmen
    static void KarteRahmen()
    {
        using (CardPanel c = new CardPanel())
        {
            Ist(c.BackColor == UI.Panel, "Grund wie die Seite");
            Ist(c.Padding.Left >= UI.S(8) && c.Padding.Top >= UI.S(8), "Innenabstand für den Rahmen");
        }
    }

    // ab v3.72: Startseiten-Elemente (PillLabel, StartTaskCard, StartTaskRow) unterstützen transparente Hintergründe
    static void StartseitenElemente()
    {
        using (PillLabel pill = new PillLabel("Ryzen 5 5600"))
        {
            Ist(pill.Text == "Ryzen 5 5600" && pill.BackColor == Color.Transparent, "PillLabel transparent");
        }
        using (StartTaskCard card = new StartTaskCard("Test", "Beschreibung", "Fußzeile", "Badge", "ok", UI.IcoDiag, true))
        {
            Ist(card.Title == "Test" && card.Recommended, "StartTaskCard initialisiert");
            Ist(card.Width >= UI.S(200), "StartTaskCard vergrößert");
        }
        using (StartTaskRow row = new StartTaskRow("Test", "Untertitel", "Badge", "warn", UI.IcoSpeed))
        {
            Ist(row.Subtitle == "Untertitel" && row.BackColor == Color.Transparent, "StartTaskRow transparent");
        }
        Ist(UI.StartGruppenbreite >= 860, "StartGruppenbreite mindestens 860");
        string[] origGpu = DiagGui.GpuNames;
        try
        {
            DiagGui.GpuNames = new string[] { "Virtual Desktop Monitor", "AMD Radeon RX 6800" };
            Ist(DiagGui.GetPrimaryGpuName() == "AMD Radeon RX 6800", "GetPrimaryGpuName bevorzugt dGPU vor virtueller GPU");
            DiagGui.GpuNames = new string[] { "Parsec Virtual Display Adapter", "Intel(R) UHD Graphics 770" };
            Ist(DiagGui.GetPrimaryGpuName() == "Intel(R) UHD Graphics 770", "GetPrimaryGpuName bevorzugt iGPU vor virtueller GPU");
        }
        finally
        {
            DiagGui.GpuNames = origGpu;
        }
    }

    // ab v4.0: Dezimale Versionsnummer zur verlässlichen Größenordnung (z. B. 3.882 < 3.9 < 3.91 < 4.0)
    // ab v4.01: Katalog und Vertrag nennen Symbole beim Namen; unbekannt oder leer ergibt den Ersatz
    static void UiSymbolNachName()
    {
        Ist(UI.IconByName("IcoShield", "x") == UI.IcoShield, "IcoShield nicht aufgelöst");
        Ist(UI.IconByName("IcoSpeed", "x") == UI.IcoSpeed, "IcoSpeed nicht aufgelöst");
        Ist(UI.IconByName("IcoAdmin", "x") == UI.IcoAdmin, "IcoAdmin nicht aufgelöst");
        Ist(UI.IconByName("GibtEsNicht", "x") == "x", "unbekannter Name muss den Ersatz liefern");
        Ist(UI.IconByName("", "x") == "x", "leerer Name muss den Ersatz liefern");
    }

    static void UiVersionsvergleich()
    {
        Ist(UI.VersionNumber("3.882") < UI.VersionNumber("3.9"), "3.882 < 3.9");
        Ist(UI.VersionNumber("3.9") < UI.VersionNumber("3.91"), "3.9 < 3.91");
        Ist(UI.VersionNumber("3.91") < UI.VersionNumber("4.0"), "3.91 < 4.0");
        Ist(UI.VersionNumber("v3.91") == UI.VersionNumber("3.91"), "v3.91 == 3.91");
        Ist(UI.VersionNumber("4.0") == 4.0, "4.0 == 4.0");
    }

    // ab v4.0: SettingRow Dynamik (deterministische Spalten, kein 52px-Deckel, Badge nicht bei 0,0)
    static void SettingRowDynamik()
    {
        using (ToggleSwitch sw = new ToggleSwitch())
        using (SettingRow row = new SettingRow("Langer Titel für dynamische Prüfung", "Eine längere Beschreibung für dynamische Höhenberechnung.", sw))
        {
            row.Width = 900; int flach = row.Height; row.Width = 300; int hoch = row.Height; Ist(hoch > flach, "Zeile wird schmaler höher: " + flach + " und " + hoch);
            row.Width = 900; Ist(row.Height == flach, "und breiter wieder flach: " + row.Height);
            row.Width = 500;
            Badge b = new Badge("", "ok");
            row.AddBadge(b);
            b.Text = "gesetzt";
            Ist(b.Left > 100, "Badge sitzt rechts");
            Ist(row.Height >= UI.S(42), "Mindesthöhe");
        }
    }

    // ab v4.0: CategoryPickerItem nutzt Kurztitel falls vorhanden
    static void CategoryPickerKurztitel()
    {
        using (CategoryPickerItem c = new CategoryPickerItem("Systemdateien und Komponentenspeicher", UI.IcoFolder, "Systemdateien"))
        {
            Ist(c.ShortTitle == "Systemdateien", "Kurztitel bevorzugt");
        }
        using (CategoryPickerItem c = new CategoryPickerItem("Datenschutz", UI.IcoShield))
        {
            Ist(c.ShortTitle == "Datenschutz", "Fallback auf Titel");
        }
    }

    // ab v4.0: UI.SkalierungDpi verifiziert Skalierung bei 100 % und 150 %
    static void UiSkalierungDpi()
    {
        float alt = UI.DpiScale;
        try
        {
            UI.DpiScale = 1.0f;
            int s100 = UI.S(200);
            UI.DpiScale = 1.5f;
            int s150 = UI.S(200);
            Ist(s100 == 200 && s150 == 300, "150 % entspricht dem 1.5-fachen");
        }
        finally { UI.DpiScale = alt; }
    }

    // ab v4.03: Versionen dezimal vergleichen (System.Version hielt 4.03 für neuer als 4.1)
    static void UpdateVersionsvergleich()
    {
        Ist(DiagGui.IsNewerVersion("v4.1", "4.03"), "4.1 ist neuer als 4.03");
        Ist(!DiagGui.IsNewerVersion("v4.03", "4.1"), "4.03 ist nicht neuer als 4.1");
        Ist(DiagGui.IsNewerVersion("3.9", "3.882"), "3.9 ist neuer als 3.882");
        Ist(DiagGui.IsNewerVersion("v4.03", "4.02"), "4.03 ist neuer als 4.02");
        Ist(!DiagGui.IsNewerVersion("v4.02", "4.02"), "gleiche Version ist nicht neuer");
    }

    // ab v4.02: Einordnung gegenüber dem Referenz-PC ohne Wertung als Durchschnitt
    static void ErgebnisEinordnung()
    {
        Ist(DiagGui.RatingWord(32) == "deutlich langsamer", "32 %: " + DiagGui.RatingWord(32));
        Ist(DiagGui.RatingWord(64) == "langsamer", "64 %: " + DiagGui.RatingWord(64));
        Ist(DiagGui.RatingWord(95) == "gleichauf", "95 %: " + DiagGui.RatingWord(95));
        Ist(DiagGui.RatingWord(118) == "schneller", "118 %: " + DiagGui.RatingWord(118));
    }

    // ab v4.02: eine Pille je Laufwerk; Dezimalkomma der Größe darf die Felder nicht trennen
    static void ErgebnisLaufwerkspillen()
    {
        System.Collections.Generic.List<string> p = DiagGui.DiskPills("ST2000DX001 (1,82 TB, SATA, Healthy); Samsung SSD 980 1TB (931,5 GB, NVMe, Warning)");
        Ist(p.Count == 2, "zwei Pillen erwartet, " + p.Count);
        Ist(p[0] == "ST2000DX001  ·  SATA", "erste Pille: " + p[0]);
        Ist(p[1].EndsWith("NVMe  ·  Warning"), "Zustand außer Healthy wird genannt: " + p[1]);
    }

    // ab v4.05: bereits aktive Einträge der Optimierung stehen auf An, sind gesperrt und laufen nicht mit
    static OptItem NeuerOptEintrag(string id, string kat)
    {
        OptItem it = new OptItem(); it.Id = id; it.Kat = kat;
        it.Box = new CheckBox(); it.Toggle = new ToggleSwitch();
        DiagGui.VerbindeOptEintrag(it, null);
        return it;
    }

    static void OptimierungSperre()
    {
        OptItem a = NeuerOptEintrag("A", "K"), b = NeuerOptEintrag("B", "K");
        System.Collections.Generic.List<OptItem> l = new System.Collections.Generic.List<OptItem>(new OptItem[] { a, b });
        a.Box.Checked = true; b.Box.Checked = true;
        Ist(a.Toggle.Checked && b.Toggle.Checked, "Haken und Schalter verbunden");
        DiagGui.SperreOptEintrag(a, true);
        Ist(a.Toggle.Checked && a.Toggle.Locked && a.Gesperrt, "gesperrt steht auf An");
        Ist(a.Toggle.Enabled, "gesperrt ist nicht ausgegraut (Enabled)");
        a.Toggle.UserToggle();
        Ist(a.Toggle.Checked, "Klick ändert gesperrten Schalter nicht");
        SettingRow row = new SettingRow("A", "", a.Toggle);
        row.Checked = row.Checked; // Zeile reicht Klicks über UserToggle weiter
        System.Reflection.MethodInfo klick = typeof(SettingRow).GetMethod("OnMouseClick", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
        klick.Invoke(row, new object[] { new MouseEventArgs(MouseButtons.Left, 1, 5, 5, 0) });
        Ist(a.Toggle.Checked, "Klick auf die Zeile ändert gesperrten Schalter nicht");
        // Vorlage "Alles abwählen": Auswahl ändert sich, Anzeige des gesperrten Eintrags nicht
        a.Box.Checked = false; b.Box.Checked = false;
        Ist(a.Toggle.Checked && !b.Toggle.Checked, "Vorlage lässt gesperrten Schalter auf An");
        a.Box.Checked = true;
        System.Collections.Generic.List<string> ids = DiagGui.GewaehlteOptIds(l);
        Ist(ids.Count == 0, "gesperrte Einträge gehen nicht in den Lauf: " + string.Join(",", ids.ToArray()));
        b.Box.Checked = true;
        ids = DiagGui.GewaehlteOptIds(l);
        Ist(ids.Count == 1 && ids[0] == "B", "nur offene Einträge im Lauf");
        // Entsperren (z. B. Zustand teilweise) zeigt wieder die Auswahl
        a.Box.Checked = false;
        DiagGui.SperreOptEintrag(a, false);
        Ist(!a.Toggle.Checked && !a.Toggle.Locked, "entsperrt folgt der Auswahl");
        a.Toggle.UserToggle();
        Ist(a.Box.Checked, "entsperrt wieder umschaltbar");
        Ist(DiagGui.OptGesperrtHinweis.Contains("Seite \u00C4nderungen"), "Hinweis nennt die Seite Änderungen");
    }

    static void OptimierungZaehler()
    {
        System.Collections.Generic.List<OptItem> l = new System.Collections.Generic.List<OptItem>();
        for (int i = 0; i < 17; i++) l.Add(NeuerOptEintrag("E" + i, "Datenschutz"));
        l.Add(NeuerOptEintrag("X", "Andere"));
        for (int i = 0; i < 3; i++) l[i].Box.Checked = true;
        for (int i = 10; i < 15; i++) DiagGui.SperreOptEintrag(l[i], true);
        l[10].Box.Checked = true; // gewählt und gesperrt zählt als aktiv, nicht als gewählt
        int[] z = DiagGui.OptZaehler(l, "Datenschutz");
        Ist(z[0] == 3 && z[1] == 5 && z[2] == 17, "Zähler: " + z[0] + "/" + z[1] + "/" + z[2]);
        Ist(DiagGui.OptZaehlerText(z) == "3 gew\u00E4hlt \u00B7 5 bereits aktiv \u00B7 17 Eintr\u00E4ge", "Text: " + DiagGui.OptZaehlerText(z));
        Ist(DiagGui.OptZaehlerText(new int[] { 0, 0, 7 }) == "0 gew\u00E4hlt \u00B7 7 Eintr\u00E4ge", "ohne aktive kein Teil bereits aktiv");
        using (CategoryPickerItem p = new CategoryPickerItem("Datenschutz", UI.IcoShield, "Datenschutz"))
        {
            p.SetCounts(z[0], z[2], z[1]);
            Ist(p.CheckedCount == 3 && p.TotalCount == 17 && p.ActiveCount == 5, "Seitenleiste erhält gewählt, gesamt und aktiv");
            p.Width = UI.S(254); p.Height = UI.S(40);
            using (Bitmap bmp = new Bitmap(p.Width, p.Height)) p.DrawToBitmap(bmp, new Rectangle(0, 0, p.Width, p.Height));
        }
    }

    // ab v4.05: GPU-Z liegt mit Versionsnummer im Namen vor (GPU-Z.2.71.0.exe); bei mehreren gilt die neueste
    static void ToolsPlatzhalter()
    {
        Ist(DiagGui.NeuesteDatei(new string[] { @"T\GPU-Z.2.9.0.exe", @"T\GPU-Z.2.71.0.exe", @"T\GPU-Z.2.70.1.exe" }) == @"T\GPU-Z.2.71.0.exe", "höchste Version (2.71.0 vor 2.9.0)");
        Ist(DiagGui.NeuesteDatei(new string[] { @"T\GPU-Z.exe", @"T\GPU-Z.2.1.exe" }) == @"T\GPU-Z.2.1.exe", "Datei ohne Nummer zuletzt");
        Ist(DiagGui.NeuesteDatei(new string[0]) == null, "leere Liste");
        string d = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "MinibenchTools_" + System.Diagnostics.Process.GetCurrentProcess().Id);
        try
        {
            System.IO.Directory.CreateDirectory(d);
            foreach (string n in new string[] { "GPU-Z.2.70.0.exe", "GPU-Z.2.71.0.exe", "cpuz_x32.exe", "cpuz_x64.exe" }) System.IO.File.WriteAllText(System.IO.Path.Combine(d, n), "");
            Ist(System.IO.Path.GetFileName(DiagGui.SucheProgramm(d, new string[] { "GPU-Z*.exe" })) == "GPU-Z.2.71.0.exe", "Platzhalter findet die neueste Datei");
            Ist(System.IO.Path.GetFileName(DiagGui.SucheProgramm(d, new string[] { "cpuz_x64.exe", "cpuz_x32.exe" })) == "cpuz_x64.exe", "Reihenfolge der Namen ist Vorrang");
            Ist(DiagGui.SucheProgramm(d, new string[] { "MSIAfterburner.exe" }) == null, "fehlende Datei");
            Ist(DiagGui.SucheProgramm(System.IO.Path.Combine(d, "fehlt"), new string[] { "GPU-Z*.exe" }) == null, "fehlender Ordner");
        }
        finally { try { System.IO.Directory.Delete(d, true); } catch { } }
    }

    static void ToolsRaster()
    {
        Ist(DiagGui.ToolSpalten(UI.S(1100)) == 2, "breites Fenster: zwei Spalten");
        Ist(DiagGui.ToolSpalten(UI.S(780)) == 1, "schmales Fenster: eine Spalte");
        using (ToolRow r = new ToolRow("CPU-Z", "Prozessor", UI.IcoCpu))
        {
            Ist(r.Height <= UI.S(52), "Zeile deutlich unter 68 px: " + r.Height);
            Button b = UI.Primary("Starten"), m = UI.Secondary("\u2026");
            r.MainButton = b; r.MoreButton = m; r.Width = UI.S(500);
            Ist(m.Right <= r.Width && b.Right <= m.Left, "Knöpfe rechts, \u2026 ganz außen");
            r.StatusText = "bereit, portabel"; r.StatusLevel = "ok";
            using (Bitmap bmp = new Bitmap(r.Width, r.Height)) r.DrawToBitmap(bmp, new Rectangle(0, 0, r.Width, r.Height));
        }
    }

    static void SoftwareListe()
    {
        System.Collections.Generic.List<string> g = new System.Collections.Generic.List<string>();
        System.Collections.Generic.List<string[]> p = new System.Collections.Generic.List<string[]>();
        DiagGui.LiesPaketListe(new string[] { "G|Browser", "G|Medien", "P|Browser|Google.Chrome|Google Chrome|Webbrowser", "P|Medien|VideoLAN.VLC|VLC|Wiedergabe", "P|Neu|X.Y||ohne Name", "kaputt", "P|Browser||leer|x" }, g, p);
        Ist(g.Count == 3 && g[0] == "Browser" && g[1] == "Medien" && g[2] == "Neu", "Gruppen in Reihenfolge, unbekannte am Ende: " + string.Join(",", g.ToArray()));
        Ist(p.Count == 3, "Pakete ohne Id werden übergangen: " + p.Count);
        Ist(p[2][2] == "X.Y", "ohne Namen gilt die Id");
    }

    static void SoftwareInstalliert()
    {
        string id; bool inst;
        Ist(DiagGui.ParsePaketZustand("@@PAKZ|7zip.7zip|installiert", out id, out inst) && id == "7zip.7zip" && inst, "installiert");
        Ist(DiagGui.ParsePaketZustand("@@PAKZ|VideoLAN.VLC|nicht installiert", out id, out inst) && !inst, "nicht installiert");
        Ist(!DiagGui.ParsePaketZustand("@@RESULT|2", out id, out inst) && !DiagGui.ParsePaketZustand("@@PAKZ||x", out id, out inst), "andere Zeilen");
        CheckBox a = new CheckBox(), b = new CheckBox();
        CheckBox[] l = new CheckBox[] { a, b };
        a.Checked = true; b.Checked = true;
        DiagGui.MarkierePaket(a, true);
        Ist(a.Checked && !a.AutoCheck && a.Enabled && a.ForeColor == UI.Ok, "installiert: Haken gesperrt, grün, nicht ausgegraut");
        System.Collections.Generic.List<int> sel = DiagGui.AuswahlPakete(l);
        Ist(sel.Count == 1 && sel[0] == 1, "installierte gehen nicht in die Installation");
        DiagGui.MarkierePaket(a, false);
        Ist(!a.Checked && a.AutoCheck, "nach Deinstallation wieder wählbar");
        DiagGui.MarkierePaket(b, false);
        Ist(b.Checked && b.AutoCheck, "nie installiert markiertes Paket behält die Auswahl");
    }

    // ab v4.06: Update-Prüfung liest Tag, Adresse und Prüfsumme aus Text, digest oder LMB.exe.sha256
    static void UpdateRelease()
    {
        string h = "f663f67d146bd8d7ae4544ed9b4c473c06f2cec1c59220dde518555c9adbdcf5";
        DiagGui.UpdateInfo u = DiagGui.LiesReleaseJson("{\"tag_name\":\"v4.06\",\"body\":\"Text\\n\\nSHA-256 (LMB.exe): " + h.ToUpperInvariant() + "\\n\",\"assets\":[{\"name\":\"LMB.exe\",\"browser_download_url\":\"https://x/LMB.exe\"}]}");
        Ist(u.Tag == "v4.06" && u.Url == "https://x/LMB.exe" && u.Sha256 == h && u.Fehler == "", "Prüfsumme aus dem Text: " + u.Sha256);
        u = DiagGui.LiesReleaseJson("{\"tag_name\":\"v4.05\",\"body\":\"Release v4.05\",\"assets\":[{\"name\":\"LMB.exe\",\"browser_download_url\":\"https://x/LMB.exe\",\"digest\":\"sha256:" + h + "\"}]}");
        Ist(u.Sha256 == h, "Prüfsumme aus digest, wenn der Text keine nennt");
        u = DiagGui.LiesReleaseJson("{\"message\":\"API rate limit exceeded\"}");
        Ist(u.Tag == "" && u.Fehler.Length > 0, "Antwort ohne Release ist ein Fehler");
        Ist(DiagGui.TagAusAdresse("https://github.com/miniLeonardo/MiniBench/releases/tag/v4.05") == "v4.05", "Tag aus der Weiterleitung");
        Ist(DiagGui.TagAusAdresse("https://github.com/miniLeonardo/MiniBench/releases") == "", "ohne Tag leer");
        Ist(DiagGui.ShaAusText(h + "  LMB.exe\n") == h, "Format von LMB.exe.sha256");
        Ist(DiagGui.DownloadAdresse("v4.06") == "https://github.com/miniLeonardo/MiniBench/releases/download/v4.06/LMB.exe", "Download-Adresse");
        Ist(DiagGui.UpdateCacheStunden <= 2, "Cache höchstens zwei Stunden");
        Ist(DiagGui.IsNewerVersion("4.05", "4.04") && !DiagGui.IsNewerVersion("v4.04".TrimStart('v'), "4.05"), "Vergleich");
    }

    // ab v4.06: Meldung von "Median aktualisieren" aus dem Ergebnis (vorher immer "fehlgeschlagen")
    static void ReferenzMedian()
    {
        System.Collections.Generic.List<string> l = new System.Collections.Generic.List<string>(new string[] { "Referenz_Median.json: Median aller Systeme aus 5 Systemen, 23 Messgrößen (A, B)" });
        string t = DiagGui.MedianErgebnisText("3 Median-Referenzen gespeichert", l);
        Ist(t.StartsWith("3 Median-Referenzen gespeichert.") && t.Contains("Referenz_Median.json"), "Ergebnis und Zeilen: " + t);
        Ist(DiagGui.MedianErgebnisText("", new System.Collections.Generic.List<string>()).Contains("kein Ergebnis"), "ohne Ergebnis");
    }
    // ab v4.07: jede Akzentfarbe ist in beiden Farbschemata lesbar, Blau bleibt der bisherige Stand
    static void AkzentFarben()
    {
        bool alt = UI.IsDark; string altA = UI.Akzent;
        try
        {
            UI.Akzent = "Blau"; UI.SetTheme(false);
            Ist(UI.Accent == Color.FromArgb(0, 103, 192) && UI.AccentSoft == Color.FromArgb(235, 243, 251), "Blau hell unverändert");
            UI.SetTheme(true);
            Ist(UI.Accent == Color.FromArgb(76, 194, 255) && UI.AccentHover == Color.FromArgb(96, 205, 255), "Blau dunkel unverändert");
            Ist(UI.AkzentNamen.Length >= 5 && UI.AkzentNamen[0] == "Blau", "Liste beginnt mit Blau");
            foreach (string name in UI.AkzentNamen)
                foreach (bool dark in new bool[] { false, true })
                {
                    UI.Akzent = name; UI.SetTheme(dark);
                    string n = name + (dark ? " dunkel: " : " hell: ");
                    Ist(UI.ContrastRatio(UI.OnAccent, UI.Accent) >= 4.5, n + "Schrift auf Knopf " + UI.ContrastRatio(UI.OnAccent, UI.Accent).ToString("0.0"));
                    Ist(UI.ContrastRatio(UI.Accent, UI.Panel) >= 4.5, n + "Verweis auf Seite " + UI.ContrastRatio(UI.Accent, UI.Panel).ToString("0.0"));
                    Ist(UI.ContrastRatio(UI.Accent, UI.AccentSoft) >= 3.5, n + "Akzent auf weicher Fläche " + UI.ContrastRatio(UI.Accent, UI.AccentSoft).ToString("0.0"));
                    Ist(UI.ContrastRatio(UI.Text, UI.AccentSoft) >= 7, n + "Text auf weicher Fläche");
                    Ist(UI.ContrastRatio(UI.OnAccent, UI.AccentHover) >= 4.5, n + "Schrift auf Knopf unter der Maus");
                    using (Button b = UI.Primary("x")) Ist(b.BackColor == UI.Accent && b.ForeColor == UI.OnAccent, n + "Primärknopf folgt dem Akzent");
                }
            Ist(UI.AkzentGueltig("violett") == "Violett" && UI.AkzentGueltig("gibt es nicht") == "Blau" && UI.AkzentGueltig(null) == "Blau", "unbekannte Namen fallen auf Blau");
            UI.Akzent = "Pink"; UI.SetTheme(false); Color pinkHell = UI.Accent; UI.SetTheme(true);
            Ist(UI.Accent != pinkHell, "eigener Ton je Farbschema");
        }
        finally { UI.Akzent = altA; UI.SetTheme(alt); }
    }

    // Akzentfarbe aus Windows: Byte-Reihenfolge ABGR, beliebige Farben werden auf lesbaren Kontrast gebracht
    static void AkzentWindows()
    {
        Ist(UI.AusAbgr(0xFF0078D7) == Color.FromArgb(0xD7, 0x78, 0x00), "ABGR gelesen");
        foreach (Color c in new Color[] { Color.Yellow, Color.White, Color.Black, Color.FromArgb(0, 120, 215), Color.Lime, Color.FromArgb(40, 0, 60) })
            foreach (bool dark in new bool[] { false, true })
            {
                Color x = UI.MitKontrast(c, dark);
                Color flaeche = dark ? Color.FromArgb(36, 37, 38) : Color.White, schrift = dark ? Color.FromArgb(18, 19, 20) : Color.White;
                Ist(UI.ContrastRatio(x, flaeche) >= 4.5 && UI.ContrastRatio(schrift, x) >= 4.5, "Kontrast für " + c + (dark ? " dunkel" : " hell"));
            }
        Ist(UI.Mix(Color.Black, Color.White, 0.5) == Color.FromArgb(128, 128, 128) && UI.Mix(Color.Red, Color.Blue, 0) == Color.FromArgb(255, 0, 0), "Mischen");
    }

    // Übergänge enden immer im Zielzustand, der Zeitgeber steht danach still, ein neuer Lauf ersetzt den alten
    static void BewegungZeitgeber()
    {
        bool alt = Bewegung.Aktiv;
        try
        {
            Bewegung.Aktiv = true;
            if (!Bewegung.Erlaubt) return;   // Remotesitzung oder Windows ohne Animationen: nichts zu prüfen
            object ziel = new object();
            System.Collections.Generic.List<double> werte = new System.Collections.Generic.List<double>(); int ende = 0;
            Bewegung.Starte(ziel, 200, delegate(double t) { werte.Add(t); }, delegate { ende++; });
            Ist(werte.Count == 1 && werte[0] == 0 && Bewegung.Laufend == 1, "beginnt bei 0");
            long start = Bewegung.Jetzt;
            Bewegung.Tick(start + 100);
            Ist(werte.Count == 2 && werte[1] > 0.8 && werte[1] < 1, "läuft sanft aus: nach der halben Zeit über 80 % (" + werte[1] + ")");
            Bewegung.Tick(start + 5000);
            Ist(werte[werte.Count - 1] == 1.0 && ende == 1 && Bewegung.Laufend == 0, "endet genau im Ziel und meldet das Ende einmal");
            Bewegung.Tick(start + 6000);
            Ist(ende == 1, "kein zweites Ende");
            int a = 0, b = 0;
            Bewegung.Starte(ziel, 200, delegate(double t) { a++; });
            Bewegung.Starte(ziel, 200, delegate(double t) { b++; });
            Bewegung.Tick(Bewegung.Jetzt + 5000);
            Ist(Bewegung.Laufend == 0 && a == 1 && b == 2, "neuer Lauf ersetzt den alten (a " + a + ", b " + b + ")");
            Bewegung.Starte(ziel, 200, delegate(double t) { throw new System.Exception("x"); });
            Ist(Bewegung.Laufend == 0, "Fehler im ersten Schritt startet nichts");
            Ist(Bewegung.Verlauf(0) == 0 && Bewegung.Verlauf(1) == 1 && Bewegung.Verlauf(2) == 1 && Bewegung.Verlauf(0.25) < Bewegung.Verlauf(0.5), "Verlauf steigt von 0 auf 1");
            Ist(Bewegung.DauerErgebnis <= 800 && Bewegung.DauerSeite <= 200, "kurze Dauer");
        }
        finally { Bewegung.Aktiv = alt; }
    }

    // Abgeschaltet gilt sofort der Endstand, nichts läuft nach
    static void BewegungAbgeschaltet()
    {
        bool alt = Bewegung.Aktiv;
        try
        {
            Bewegung.Aktiv = false;
            double letzter = -1; int ende = 0;
            Bewegung.Starte(new object(), 500, delegate(double t) { letzter = t; }, delegate { ende++; });
            Ist(letzter == 1.0 && ende == 1 && Bewegung.Laufend == 0, "sofort Endstand");
            using (Panel p = new Panel()) Ist(Ueberblendung.Aufnahme(p) == null, "keine Aufnahme für die Überblendung");
            using (PercentBar pb = new PercentBar()) { pb.Percent = 80; Ist(pb.Anteil == 1, "Balken zeigt ohne Bewegung den vollen Wert"); pb.Anteil = 5; Ist(pb.Anteil == 1, "Anteil begrenzt"); }
        }
        finally { Bewegung.Aktiv = alt; }
    }

    static void RingBogen()
    {
        Ist(RingAnzeige.Bogen(50, 1) == 180f && RingAnzeige.Bogen(100, 1) == 360f && RingAnzeige.Bogen(150, 1) == 360f, "voller Ring = 100 %, darüber bleibt er voll");
        Ist(RingAnzeige.Bogen(80, 0.5) == 144f && RingAnzeige.Bogen(80, 0) == 0f && RingAnzeige.Bogen(-5, 1) == 0f, "Anteil und Untergrenze");
        using (RingAnzeige r = new RingAnzeige())
        {
            r.Percent = 76; Ist(r.Anteil == 1 && r.Percent == 76, "Vorgabe zeigt den Wert ganz");
            r.Anteil = -1; Ist(r.Anteil == 0, "Anteil nicht unter 0");
            using (Bitmap b = new Bitmap(r.Width, r.Height)) r.DrawToBitmap(b, new Rectangle(0, 0, r.Width, r.Height));
        }
    }

    // bis v4.06 passte ein Datenbankeintrag ohne Ordner auf jeden Lauf (EndsWith(""))
    static void ErgebnisOrdner()
    {
        Ist(!DiagGui.ErgebnisOrdnerPasst(@"E:\Minibench-Daten\Berichte\PC1_20261110_101500", ""), "leerer Ordner passt nie");
        Ist(!DiagGui.ErgebnisOrdnerPasst(@"E:\Minibench-Daten\Berichte\PC1_20261110_101500", null) && !DiagGui.ErgebnisOrdnerPasst("", "x"), "ohne Angaben kein Treffer");
        Ist(DiagGui.ErgebnisOrdnerPasst(@"E:\Minibench-Daten\Berichte\PC1_20261110_101500", @"Berichte\PC1_20261110_101500"), "relativer Ordner");
        Ist(DiagGui.ErgebnisOrdnerPasst(@"E:\Minibench-Daten\Berichte\PC1_20261110_101500\", @"e:\minibench-daten\Berichte\PC1_20261110_101500"), "ganzer Pfad, Groß- und Kleinschreibung, Trenner am Ende");
        Ist(DiagGui.ErgebnisOrdnerPasst("E:/Minibench-Daten/Berichte/PC1_20261110_101500", "PC1_20261110_101500"), "nur der Ordnername");
        Ist(!DiagGui.ErgebnisOrdnerPasst(@"E:\Berichte\XPC1_20261110_101500", "PC1_20261110_101500"), "kein Treffer auf ein Namensende");
    }

    // Akzentfarbe und Animationen stehen in Einstellungen.json neben den bisherigen Schlüsseln
    static void EinstellungenWerte()
    {
        string f = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "MinibenchEinst_" + System.Guid.NewGuid().ToString("N") + ".json");
        try
        {
            Ist(DiagGui.LiesEinstellung(f, "Akzent") == null, "fehlende Datei");
            System.IO.File.WriteAllText(f, "{\"DarkMode\":true,\"GeseheneVersion\":\"3.72\"}", System.Text.Encoding.UTF8);
            DiagGui.SchreibeEinstellung(f, "Akzent", "Violett");
            DiagGui.SchreibeEinstellung(f, "Animationen", false);
            Ist((DiagGui.LiesEinstellung(f, "Akzent") as string) == "Violett", "Akzent gelesen");
            Ist(System.Convert.ToBoolean(DiagGui.LiesEinstellung(f, "Animationen")) == false, "Animationen gelesen");
            Ist(System.Convert.ToBoolean(DiagGui.LiesEinstellung(f, "DarkMode")) && (DiagGui.LiesEinstellung(f, "GeseheneVersion") as string) == "3.72", "vorhandene Schlüssel bleiben");
            System.IO.File.WriteAllText(f, "kaputt");
            Ist(DiagGui.LiesEinstellung(f, "Akzent") == null, "beschädigte Datei");
            DiagGui.SchreibeEinstellung(f, "Akzent", "Pink");
            Ist((DiagGui.LiesEinstellung(f, "Akzent") as string) == "Pink", "beschädigte Datei wird neu angelegt");
            DiagGui.SchreibeEinstellung("", "Akzent", "Pink");
        }
        finally { try { System.IO.File.Delete(f); } catch { } }
    }

    // ------------------------------------------------------------ ab v4.08: Modulseiten, Ergebnis als Seite
    static string NeuerDatenordner()
    {
        string d = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "MinibenchGui_" + System.Diagnostics.Process.GetCurrentProcess().Id + "_" + System.Guid.NewGuid().ToString("N"));
        System.IO.Directory.CreateDirectory(System.IO.Path.Combine(d, "Datenbank"));
        // Update-Prüfung aus (kein Netzwerk im Test), Farbschema fest
        System.IO.File.WriteAllText(System.IO.Path.Combine(d, "Einstellungen.json"), "{\"DarkMode\":false,\"UpdatePruefung\":false,\"StartseiteZeigen\":true}", System.Text.Encoding.UTF8);
        return d;
    }
    static void Raeume(string d) { try { System.IO.Directory.Delete(d, true); } catch { } }
    static DiagGui NeueOberflaeche(string d, string[] disks) { return new DiagGui("", "", "", d, "4.10", disks ?? new string[0], new string[0], "G-test"); }

    // Datenbankeintrag dieses PCs; mitVergleich und mitBefunden steuern die Felder, die es erst ab 4.08 bzw. bei Läufen gibt
    static void SchreibeLauf(string d, string datum, bool mitVergleich, bool mitBefunden, bool mitWerten = true)
    {
        string pc = System.Environment.MachineName;
        System.Text.StringBuilder b = new System.Text.StringBuilder();
        b.Append("{\"Format\":\"PC-Diagnose-DB/2\",\"Name\":\"\",\"Computer\":\"").Append(pc).Append("\",\"Datum\":\"").Append(datum).Append("\",\"Quelle\":\"Lauf\",\"Module\":\"Diagnose + Benchmark\",");
        b.Append("\"Hardware\":{\"CPU\":\"AMD Ryzen 5 7600X\",\"Kerne\":6,\"Threads\":12,\"RAM\":\"32 GB DDR5-6000\",\"GPU\":\"Radeon RX 6800\",\"Datentraeger\":\"Samsung SSD 980 1TB (931,5 GB, NVMe, Healthy)\"},");
        b.Append(mitWerten ? "\"Werte\":{\"CPU|MT\":32433,\"CPU|ST\":3086,\"RAM|Lesen\":61.2,\"GPU|REND\":131.2}," : "\"Werte\":{},").Append("\"Ordner\":\"Berichte\\\\X_").Append(datum.Replace(" ", "_").Replace(":", "")).Append("\"");
        if (mitBefunden) b.Append(",\"Befunde\":{\"Kritisch\":1,\"Warnungen\":1,\"Hinweise\":2,\"Liste\":[\"[INFO] Start: Schnellstart ist aktiv.\",\"[WARNUNG] RAM: XMP inaktiv: 2133 statt 3200 MT/s.\",\"[KRITISCH] SMART: Samsung SSD 980 1TB: SMART-Gesamtstatus FAILED.\",\"[INFO] Treiber: alt.\"]}");
        if (mitVergleich) b.Append(",\"Vergleich\":{\"Referenz\":\"Median Desktop-PCs (7 Systeme)\",\"Stand\":\"2026-11-10\",\"Gruppen\":{\"CPU\":103,\"GPU\":237,\"RAM\":174}}");
        b.Append("}");
        System.IO.File.WriteAllText(System.IO.Path.Combine(System.IO.Path.Combine(d, "Datenbank"), pc + "_" + datum.Replace("-", "").Replace(" ", "_").Replace(":", "") + ".json"), b.ToString(), new System.Text.UTF8Encoding(false));
    }

    // Sichtbarkeit des Elements selbst, unabhängig von den Eltern (Control.Visible liefert false, solange ein Elternteil verborgen ist).
    // .NET Framework: interner Zustand 2 (STATE_VISIBLE); Mono hat GetState nicht, dort gilt die Prüfung als bestanden.
    static bool EigeneSichtbarkeit(Control c)
    {
        System.Reflection.MethodInfo m = typeof(Control).GetMethod("GetState", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic, null, new System.Type[] { typeof(int) }, null);
        if (m == null) return false;
        return (bool)m.Invoke(c, new object[] { 2 });
    }

    static bool HatText(Control c, string teil)
    {
        if (c is Label && c.Text.IndexOf(teil, System.StringComparison.Ordinal) >= 0) return true;
        foreach (Control k in c.Controls) if (HatText(k, teil)) return true;
        return false;
    }

    // Gemeinsamer Rahmen der Seiten Benchmark und Diagnose: Spalten, Karte, Unterbereich, Felder mit Umbruch
    static void ModulseiteRahmen()
    {
        int[] b = DiagGui.ModulSeite.SpaltenBreiten(UI.S(1100), UI.S(16));
        Ist(b[0] > b[1] && b[0] + b[1] + UI.S(16) == UI.S(1100), "zwei Spalten füllen die Breite: " + b[0] + " + " + b[1]);
        Ist(System.Math.Abs(b[0] * 100 / (b[0] + b[1]) - 60) <= 1, "links rund 60 %");
        int[] s = DiagGui.ModulSeite.SpaltenBreiten(UI.S(880), UI.S(16));
        Ist(s[0] == UI.S(880) && s[1] == UI.S(880), "unter 900 px eine Spalte in voller Breite");
        DiagGui.ZeilenKarte k = new DiagGui.ZeilenKarte("Messungen");
        using (k.Karte)
        {
            SettingRow r1 = k.Zeile(new SettingRow("Prozessor", "Einzel- und Mehrkern")), r2 = k.Zeile(new SettingRow("Grafik", "Rendertest"));
            UnterBereich u = k.Zeile(new UnterBereich());
            FeldReihe fr = new FeldReihe();
            ComboBox c1 = new DarkComboBox(), c2 = new DarkComboBox(), c3 = new DarkComboBox(); c1.Width = UI.S(230); c2.Width = UI.S(120); c3.Width = UI.S(140);
            fr.Feld("Grafikeinheit", c1); fr.Feld("Auflösung", c2); fr.Feld("Anzeige", c3);
            u.Inhalt.Controls.Add(fr);
            k.Breite(UI.S(640)); k.Karte.PerformLayout(); k.Breite(UI.S(640));
            Ist(k.Karte.Width == UI.S(640) && r1.Width == k.Innenbreite && r2.Width == k.Innenbreite, "Zeilen in Innenbreite");
            Ist(u.Width == k.Innenbreite - u.Margin.Horizontal && u.Margin.Left > 0, "Unterbereich eingerückt");
            Ist(fr.Zeilen == 1, "drei Felder nebeneinander bei 640 px: " + fr.Zeilen);
            int h1 = fr.Height;
            k.Breite(UI.S(420)); k.Karte.PerformLayout(); k.Breite(UI.S(420));
            Ist(fr.Zeilen == 2 && fr.Height > h1, "Umbruch bei 420 px: " + fr.Zeilen + " Zeilen");
            k.Breite(UI.S(640)); k.Karte.PerformLayout(); k.Breite(UI.S(640));
            Ist(fr.Zeilen == 1 && fr.Height == h1, "nach dem Verbreitern wieder eine Zeile und die alte Höhe");
            k.MinHoehe = UI.S(900);
            Ist(k.Karte.Height == UI.S(900), "Mindesthöhe für gleich hohe Karten");
        }
        using (SettingRow r = new SettingRow("Laufwerke", "Lesen und Schreiben"))
        {
            Ist(r.Icon == "", "ohne Symbol wie bisher");
            r.Icon = UI.IcoDisk; r.Width = UI.S(500);
            r.AddBadge(new Badge("läuft nebenher", "skip")); Badge d = new Badge("2 Min.", "skip"); r.AddBadge(d);
            Ist(d.Right <= r.Toggle.Left && d.Left > r.Controls[1].Left, "Dauer steht direkt neben dem Schalter");
            using (Bitmap bmp = new Bitmap(r.Width, r.Height)) r.DrawToBitmap(bmp, new Rectangle(0, 0, r.Width, r.Height));
        }
    }

    static void LaufwerkszeileSchalter()
    {
        using (LaufwerkZeile z = new LaufwerkZeile("Samsung SSD 980 1TB", "NVMe", "C: 300 GB frei", true))
        {
            int n = 0; z.CheckedChanged += delegate { n++; };
            Ist(z.Checked && z.Laufwerk == "Samsung SSD 980 1TB" && z.Anbindung == "NVMe", "Anfangszustand");
            z.Checked = true; Ist(n == 0, "gleicher Wert meldet nichts");
            z.Checked = false; Ist(!z.Checked && n == 1, "abgewählt, ein Ereignis");
            z.Width = UI.S(420);
            using (Bitmap bmp = new Bitmap(z.Width, z.Height)) z.DrawToBitmap(bmp, new Rectangle(0, 0, z.Width, z.Height));
        }
        using (LaufwerkZeile z = new LaufwerkZeile(null, null, null, false)) { z.Width = UI.S(200); using (Bitmap bmp = new Bitmap(z.Width, z.Height)) z.DrawToBitmap(bmp, new Rectangle(0, 0, z.Width, z.Height)); }
    }

    static void UmfangAuswahl()
    {
        using (FeldAuswahl f = new FeldAuswahl(new string[] { "Schnell", "Vollständig", "Eigene Auswahl" }, new string[] { "", "", "Prüfungen einzeln wählen" }))
        {
            int n = 0; f.SelectedChanged += delegate { n++; };
            Ist(f.Count == 3 && f.Selected == 0, "drei Felder, erstes gewählt");
            f.Selected = 2; Ist(f.Selected == 2 && n == 1, "Wahl mit Ereignis");
            f.Selected = 2; f.Selected = 7; f.Selected = -1; Ist(f.Selected == 2 && n == 1, "gleiche und ungültige Wahl ohne Wirkung");
            Ist(f.FeldBei(1) == 0 && f.FeldBei(f.Width / 2) == 1 && f.FeldBei(f.Width - 2) == 2 && f.FeldBei(f.Width + 5) == -1, "Feld an einer Stelle");
            f.SetUnterzeile(0, "4 Prüfungen  ·  ca. 4 Min."); Ist(f.Unterzeile(0).StartsWith("4 Prüfungen"), "Unterzeile");
            using (Bitmap bmp = new Bitmap(f.Width, f.Height)) f.DrawToBitmap(bmp, new Rectangle(0, 0, f.Width, f.Height));
        }
    }

    // D.1 aus 4.07: Die Pillen der Kopfkarte behielten die Höhe des ersten, schmalen Aufbaus
    static void UmbruchHoehe()
    {
        using (UmbruchPanel p = new UmbruchPanel())
        {
            p.Width = UI.S(220);
            for (int i = 0; i < 6; i++) { PillLabel l = new PillLabel("Laufwerk " + i); l.Width = UI.S(100); p.Controls.Add(l); }
            int schmal = p.Height;
            Ist(p.Zeilen == 3 && schmal > 0, "schmal: drei Zeilen, " + p.Zeilen);
            p.Width = UI.S(700);
            Ist(p.Zeilen == 1 && p.Height < schmal && p.Height * 3 <= schmal + UI.S(4), "breit: eine Zeile und entsprechend niedriger (" + p.Height + " statt " + schmal + ")");
            p.Controls.Clear();
            Ist(p.Height == 0 && p.Zeilen == 0, "leer ohne Höhe");
        }
    }

    static void ErgebnisBefundzeile()
    {
        string[] t = DiagGui.BefundTeile("[WARNUNG] RAM: XMP/EXPO inaktiv: Die Module laufen mit 2133 MT/s.");
        Ist(t[0] == "WARNUNG" && t[1] == "RAM" && t[2] == "XMP/EXPO inaktiv: Die Module laufen mit 2133 MT/s.", "Stufe, Bereich, Text: " + System.String.Join("|", t));
        t = DiagGui.BefundTeile("[kritisch] Laufwerk C: SMART meldet Fehler");
        Ist(t[0] == "KRITISCH" && t[1] == "Laufwerk C" && t[2] == "SMART meldet Fehler", "Stufe in Großbuchstaben");
        t = DiagGui.BefundTeile("freier Text"); Ist(t[0] == "" && t[2] == "freier Text", "ohne Klammer bleibt der Text");
        Ist(DiagGui.BefundTeile(null)[2] == "", "leer");
        Ist(DiagGui.DatumKurz("2026-11-10 14:20") == "10.11.2026 14:20" && DiagGui.DatumKurz("2026-11-10") == "10.11.2026" && DiagGui.DatumKurz("2026-11-10 14:20:33") == "10.11.2026 14:20", "Datum");
        Ist(DiagGui.DatumKurz("gestern") == "gestern" && DiagGui.DatumKurz(null) == "", "unbekannte Form bleibt");
        System.Collections.Generic.List<string[]> alle = new System.Collections.Generic.List<string[]>();
        alle.Add(new string[] { "INFO", "A", "h1" }); alle.Add(new string[] { "WARNUNG", "B", "w1" }); alle.Add(new string[] { "KRITISCH", "C", "k1" });
        alle.Add(new string[] { "WARNUNG", "D", "w2" }); alle.Add(new string[] { "KRITISCH", "E", "k2" }); alle.Add(null);
        System.Collections.Generic.List<string[]> w = DiagGui.NachDringlichkeit(alle);
        Ist(w.Count == 5 && w[0][2] == "k1" && w[1][2] == "k2" && w[2][2] == "w1" && w[3][2] == "w2" && w[4][2] == "h1", "kritisch, Warnung, Hinweis, sonst Reihenfolge des Laufs");
    }

    // Seite Benchmark: Schalter und Kontrollkästchen (Werte für Vorlagen und Start) bleiben gleich, Bereiche unter Grafik
    // und Laufwerken nur bei eingeschalteter Messung, Zeitschätzung und Vorlagen wie vor dem Umbau
    static void BenchmarkSeite()
    {
        string d = NeuerDatenordner();
        try
        {
            using (DiagGui g = NeueOberflaeche(d, new string[] { "0|Samsung SSD 980 1TB|NVMe|SSD|931,5 GB|C:|0", "1|SanDisk Ultra|SATA|SSD|953,9 GB|D:|0", "2|Innostor|USB|Wechselmedium|28,9 GB|H:|1", "kaputt" }))
            {
                Ist(g.benchChk.Length == 4 && g.benchRows.Length == 4, "vier Messungen");
                Ist(g.diskZeilen.Count == 3 && g.diskZeilen[0].Checked && g.diskZeilen[1].Checked && !g.diskZeilen[2].Checked, "Laufwerke: USB zunächst abgewählt, ungültige Zeile entfällt");
                Ist(g.ModuleMinutes(1) == 2 + 1 + 2 + 2, "Schätzung 7 Min.: " + g.ModuleMinutes(1));
                Ist(g.benchSeite.Anzahl.Text == "4 von 4 Messungen" && g.benchSeite.Dauer.Text == "ca. 7 Min.", "Seitenkopf: " + g.benchSeite.Anzahl.Text + ", " + g.benchSeite.Dauer.Text);
                Ist(g.benchRows[3].Description.EndsWith("2 von 3 gewählt"), "Zeile Laufwerke nennt die Auswahl: " + g.benchRows[3].Description);
                Ist(g.subGpuOffen && g.subDiskOffen, "Bereiche unter Grafik und Laufwerken offen");
                // Schalter -> Wert
                g.benchRows[2].Toggle.UserToggle();
                Ist(!g.benchChk[2].Checked && !g.subGpuOffen && g.subDiskOffen, "Grafik aus: Wert folgt, Rendertest zu");
                Ist(g.benchSeite.Anzahl.Text == "3 von 4 Messungen" && g.ModuleMinutes(1) == 5, "drei Messungen, 5 Min.");
                // Wert -> Schalter (Vorlage)
                g.benchChk[3].Checked = false;
                Ist(!g.benchRows[3].Checked && !g.subDiskOffen && g.ModuleMinutes(1) == 3, "Laufwerke über den Wert aus: Schalter folgt, Liste zu");
                g.benchChk[3].Checked = true; g.diskZeilen[2].Checked = true;
                Ist(g.ModuleMinutes(1) == 6 && g.benchRows[3].Description.EndsWith("3 von 3 gewählt"), "dritter Datenträger zählt mit");
                // Vorlagen mit den bisherigen Schlüsseln
                System.Collections.Generic.Dictionary<string, object> v = g.CaptureSettings();
                Ist(v.ContainsKey("Bench.CPU") && v.ContainsKey("Bench.Disk") && v.ContainsKey("Bench.Referenz") && v.ContainsKey("Gpu.Aufloesung") && v.ContainsKey("Gpu.Auswahl"), "Schlüssel der Vorlagen");
                Ist(System.Convert.ToBoolean(v["Bench.GPU"]) == false && System.Convert.ToBoolean(v["Bench.Disk"]), "Werte der Vorlage");
                System.Collections.Generic.Dictionary<string, object> alt = new System.Collections.Generic.Dictionary<string, object>();
                alt["Bench.CPU"] = false; alt["Bench.RAM"] = true; alt["Bench.GPU"] = true; alt["Bench.Disk"] = false; alt["Gpu.Aufloesung"] = "1920x1080"; alt["Bench.Referenz"] = "Median:Desktop";
                g.ApplySettings(alt);
                Ist(!g.benchRows[0].Checked && g.benchRows[1].Checked && g.benchRows[2].Checked && !g.benchRows[3].Checked, "gespeicherte Vorlage stellt die Schalter");
                Ist(g.subGpuOffen && !g.subDiskOffen && System.Convert.ToString(g.CaptureSettings()["Bench.Referenz"]) == "Median:Desktop" && System.Convert.ToString(g.CaptureSettings()["Gpu.Aufloesung"]) == "1920x1080", "Referenz und Rendertest aus der Vorlage");
                g.ShowPage(2);
                Ist(g.benchSeite.Breite > 0 && g.benchSeite.Spalten.Width == g.benchSeite.Breite, "Seite auf Seitenbreite geordnet");
            }
        }
        finally { Raeume(d); }
    }

    // Seite Diagnose: Profil stellt die Schalter, ein umgelegter Schalter wählt die eigene Auswahl, Vorlagen wie bisher
    static void DiagnoseSeite()
    {
        string d = NeuerDatenordner();
        try
        {
            using (DiagGui g = NeueOberflaeche(d, null))
            {
                Ist(g.rbVoll.Checked && g.segUmfang.Selected == 1, "Vorgabe Vollständig");
                Ist(g.diagRows.Length == 8 && g.diagChk.Length == 8, "acht Prüfungen");
                foreach (SettingRow r in g.diagRows) Ist(r.Checked && r.Icon.Length > 0 && r.Title.Length > 0 && r.Description.Length > 0, "Zeile mit Symbol, Kurztitel, Beschreibung: " + r.Title);
                Ist(g.diagSeite.Anzahl.Text == "8 von 8 Prüfpunkte", g.diagSeite.Anzahl.Text);
                Ist(g.segUmfang.Unterzeile(0).StartsWith("4 Prüfpunkte") && g.segUmfang.Unterzeile(1).StartsWith("8 Prüfpunkte"), "Felder nennen Anzahl und Dauer: " + g.segUmfang.Unterzeile(0));
                int voll = g.ModuleMinutes(0);
                Ist(voll == 14 - 5, "Vollständig parallel 9 Min.: " + voll);
                g.chkFast.Checked = false;
                Ist(g.ModuleMinutes(0) == 14, "ohne parallele Ausführung 14 Min.");
                g.chkFast.Checked = true;
                // Auswahl des Umfangs -> Optionsfeld -> Schalter
                g.segUmfang.Selected = 0;
                Ist(g.rbSchnell.Checked && !g.rbVoll.Checked, "Schnell gewählt");
                Ist(g.diagRows[0].Checked && g.diagRows[1].Checked && !g.diagRows[2].Checked && !g.diagRows[3].Checked && !g.diagRows[4].Checked && g.diagRows[5].Checked && g.diagRows[6].Checked && !g.diagRows[7].Checked, "Profil Schnell stellt die Schalter");
                Ist(g.rbSchnell.Checked, "das Profil bleibt Schnell, auch wenn es Schalter umgestellt hat");
                Ist(g.diagSeite.Anzahl.Text == "4 von 8 Prüfpunkte", g.diagSeite.Anzahl.Text);
                // Schalter umlegen -> eigene Auswahl, die anderen Schalter bleiben
                g.diagRows[2].Toggle.UserToggle();
                Ist(g.rbCustom.Checked && g.segUmfang.Selected == 2, "umgelegter Schalter wechselt zur eigenen Auswahl");
                Ist(g.diagChk[2].Checked && g.diagChk[0].Checked && !g.diagChk[3].Checked, "nur diese Prüfung geändert");
                // Optionsfeld von außen (Vorlage, Startseite)
                g.rbVoll.Checked = true;
                Ist(g.segUmfang.Selected == 1 && !g.rbCustom.Checked, "Auswahl folgt dem Optionsfeld");
                foreach (SettingRow r in g.diagRows) Ist(r.Checked, "Vollständig: alle an");
                System.Collections.Generic.Dictionary<string, object> alt = new System.Collections.Generic.Dictionary<string, object>();
                alt["Diag.Profil"] = "Benutzerdefiniert"; alt["Diag.Ereignisse"] = true; alt["Diag.Updatesuche"] = false; alt["Diag.Integritaet"] = false; alt["Diag.Defender"] = true;
                alt["Diag.SmartLang"] = false; alt["Diag.Netzwerk"] = false; alt["Diag.RamTest"] = false; alt["Diag.Energieanalyse"] = false; alt["Diag.SchnellerModus"] = false; alt["Diag.Speicherdiagnose"] = true;
                g.ApplySettings(alt);
                Ist(g.rbCustom.Checked && g.segUmfang.Selected == 2, "Vorlage mit eigener Auswahl");
                Ist(g.diagRows[0].Checked && !g.diagRows[1].Checked && g.diagRows[3].Checked && !g.diagRows[7].Checked && !g.chkFast.Checked, "Vorlage stellt Schalter und Ausführung");
                System.Collections.Generic.Dictionary<string, object> v = g.CaptureSettings();
                Ist(System.Convert.ToString(v["Diag.Profil"]) == "Benutzerdefiniert" && System.Convert.ToBoolean(v["Diag.Defender"]) && System.Convert.ToBoolean(v["Diag.Speicherdiagnose"]) && !System.Convert.ToBoolean(v["Diag.SchnellerModus"]), "Vorlage wieder gelesen");
                alt.Clear(); alt["Diag.Profil"] = "Funktionstest";
                g.ApplySettings(alt);
                Ist(g.rbSchnell.Checked, "Vorlage vor v3.64 mit entfallenem Profil lädt als Schnell");
            }
            int n = 0; foreach (bool b in DiagGui.diagNebenher) if (b) n++;
            Ist(DiagGui.diagNebenher.Length == 8 && n == 4, "vier Prüfungen laufen nebenher");
        }
        finally { Raeume(d); }
    }

    // Eintrag Ergebnis in der Seitenleiste, Rückkehr ohne Neuaufbau, Band auf der Seite Benchmark
    static void ErgebnisSeitenleiste()
    {
        string d = NeuerDatenordner();
        try
        {
            using (DiagGui g = NeueOberflaeche(d, null))
            {
                Ist(g.erg == null && g.navErgebnis.Hint == "" && EigeneSichtbarkeit(g.navErgebnis), "ohne Lauf steht der Eintrag Ergebnisse da, ohne Punktzahl");
                Ist(g.ergebnisPage > 5 && g.nav.Count == 11 && !g.nav.Contains(g.navErgebnis), "Ergebnis ist eine eigene Seite hinter den bisherigen, die Stellen der Module bleiben");
                g.ZeigeLetztesErgebnis();
                Ist(g.curPage != g.ergebnisPage, "ohne Ergebnis bleibt die Seite");
                g.ZeigeErgebnisse(true); Ist(g.curPage == 9 && g.navErgebnis.Selected && g.gerStand == DiagGui.GER_AUS, "ohne eigenen Lauf führt der Eintrag zur Tabelle aller Geräte"); g.ShowPage(0);
                SchreibeLauf(d, "2026-11-10 14:20", true, true);
                g.ReloadDb();
                Ist(g.erg != null && !g.erg.VomLauf, "Lauf aus der Datenbank übernommen"); Ist(g.navDb.Parent == null && g.nav[9] == g.navDb, "Tabelle ohne eigenen Eintrag, ihre Stelle bleibt");
                Ist(g.navErgebnis.Hint == g.erg.Score.ToString("N0", System.Globalization.CultureInfo.GetCultureInfo("de-DE")) && g.erg.Score > 0 && g.navErgebnis.HintPille, "Punktzahl als Pille: " + g.navErgebnis.Hint);
                Ist(g.ergebnisAufbauten == 0, "Aufbau erst beim Öffnen der Seite");
                g.ZeigeLetztesErgebnis();
                Ist(g.curPage == g.ergebnisPage && g.navErgebnis.Selected && g.ergebnisAufbauten == 1, "Seite gezeigt, Eintrag markiert, einmal aufgebaut");
                for (int i = 0; i < g.nav.Count; i++) Ist(!g.nav[i].Selected, "kein Modul markiert, solange das Ergebnis zu sehen ist");
                g.ShowPage(3); Ist(!g.navErgebnis.Selected && g.nav[3].Selected, "Wechsel weg");
                g.ShowPage(g.ergebnisPage);
                Ist(g.ergebnisAufbauten == 1, "Rückkehr ohne Neuaufbau");
                // neuer Lauf in der Datenbank: Seite baut einmal neu
                SchreibeLauf(d, "2026-11-11 09:00", false, true);
                g.ReloadDb(); g.ShowPage(g.ergebnisPage);
                Ist(g.erg.Datum == "2026-11-11 09:00" && g.ergebnisAufbauten == 2, "neuer letzter Lauf, ein weiterer Aufbau");
            }
        }
        finally { Raeume(d); }
    }

    // Ergebnis aus einem Datenbankeintrag mit den Feldern von 4.08 und aus älteren Einträgen ohne sie
    // ab v4.18 (Idee 33): Ist der Schnellstart schon aus, ist "Schnellstart deaktivieren" gesperrt wie ein bereits aktiver
    // Eintrag der Optimierung: Schalter an und gesperrt, die Aufgabe geht weder über "Alle" noch über eine Vorlage in den Lauf
    static void WartungSchnellstart()
    {
        string d = NeuerDatenordner();
        try
        {
            DiagGui.SchnellstartAusVorgabe = true;
            using (DiagGui g = NeueOberflaeche(d, null))
            {
                int i = System.Array.IndexOf(g.repKeys, "Schnellstart");
                Ist(i >= 0 && g.repGesperrt[i], "Schnellstart gesperrt");
                Ist(g.repToggles[i].Checked && g.repToggles[i].Locked, "Schalter steht auf An und ist gesperrt");
                Ist(!g.repChk[i].Checked, "Aufgabe ist nicht gewählt");
                g.repChk[i].Checked = true;
                Ist(!g.repChk[i].Checked && g.repToggles[i].Checked, "Wählen (Vorlage, Alle) bleibt ohne Wirkung");
                g.repToggles[i].UserToggle();
                Ist(g.repToggles[i].Checked && !g.repChk[i].Checked, "Klick ändert den gesperrten Schalter nicht");
                int andere = System.Array.IndexOf(g.repKeys, "Energieplaene");
                g.repChk[andere].Checked = true;
                Ist(g.repToggles[andere].Checked && !g.repGesperrt[andere], "andere Aufgaben bleiben wählbar");
                Ist(g.tip.GetToolTip(g.repToggles[i]).Replace("\r\n", " ").Contains("schon so eingestellt"), "Hinweis nennt den Grund");
            }
            DiagGui.SchnellstartAusVorgabe = false;
            using (DiagGui g = NeueOberflaeche(d, null))
            {
                int i = System.Array.IndexOf(g.repKeys, "Schnellstart");
                Ist(!g.repGesperrt[i] && !g.repToggles[i].Locked, "Schnellstart an: Aufgabe wählbar");
                g.repChk[i].Checked = true;
                Ist(g.repChk[i].Checked && g.repToggles[i].Checked, "wählbar wie bisher");
            }
        }
        finally { DiagGui.SchnellstartAusVorgabe = null; try { System.IO.Directory.Delete(d, true); } catch { } }
    }

    // ab v4.19: Titel und Rest eines Befunds. Ein langer Text wird an einer sinnvollen Stelle geteilt, nie mitten im Wort;
    // der volle Text bleibt erhalten.
    static void BefundeTitel()
    {
        BefundInfo b = BefundHilfe.Erklaere("INFO", "SMART", "Samsung SSD 860 EVO 1TB [/dev/sdb]: ungewöhnlich viele Einschaltzyklen (137.869 bei 22.339 Betriebsstunden), meist durch Energiesparfunktionen des Notebooks.");
        Ist(b.Titel == "Samsung SSD 860 EVO 1TB: ungewöhnlich viele Einschaltzyklen" && b.Rest == b.Text, "Titel ohne Gerätepfad, mit Inhalt: " + b.Titel);
        b = BefundHilfe.Erklaere("WARNUNG", "Absturz", "Letzter Lauf endete während \"Reparatur: Dienste\": Der PC wurde ohne reguläres Herunterfahren neu gestartet, siehe Ereignisprotokoll und die Datei Checkpoint.log.");
        Ist(b.Titel == "Letzter Lauf endete während \"Reparatur: Dienste\"", "Doppelpunkt in Anführungszeichen trennt nicht: " + b.Titel);
        b = BefundHilfe.Erklaere("WARNUNG", "RAM", "XMP inaktiv."); Ist(b.Titel == "XMP inaktiv" && b.Rest == "", "kurzer Befund ganz im Titel: " + b.Titel + "|" + b.Rest);
        b = BefundHilfe.Erklaere(null, null, null); Ist(b.Titel == "" && b.Schritte != null, "leer");
        Ist(BefundHilfe.Schluessel("Datenträger", "NVMe Reset: 2x, zuletzt 10.11.2026 10:01.") == BefundHilfe.Schluessel("Datenträger", "NVMe Reset: 5x, zuletzt 15.11.2026 09:00."), "gleicher Befund trotz anderer Zahlen");
    }

    // ab v4.19: Die nächsten Schritte passen zum Befund. Geprüft sind die Fälle, in denen eine allgemeine Regel falsch riete.
    static void BefundeRatschlaege()
    {
        Ist(GleicherBefund("Datenträger: E/A wiederholt (disk 153): 237x", "E/A wiederholt (disk 153): 9x") && GleicherBefund("Datenträger: fehlerhafter Block", "Fehlerhafter Block") && !GleicherBefund("Datenträger: ", "Fehlerhafter Block"), "Befund aus v4.23 und v4.24 gilt als derselbe");
        string s = Rat("Lasttest", "CPU-Takt fällt unter Last um 21 % bei 71 °C: Leistungsgrenze statt Hitze.");
        Ist(s.Contains("Kühlung ist nicht die Ursache") && !s.Contains("Staub"), "Leistungsgrenze: kein Rat zur Kühlerreinigung: " + s);
        Ist(Rat("Lasttest", "Prozessor drosselt bei 100 °C.").Contains("Staub"), "Hitze: Kühler prüfen");
        s = Rat("Leistung", "Beim Benchmark-Start lag bereits 34 % CPU-Last an."); Ist(s.Contains("Andere Programme") && !s.Contains("Kühl"), "Hintergrundlast: " + s);
        s = Rat("Leistung", "GeForce MX150 Laptop GPU nur mit PCIe 3.0 x4 angebunden."); Ist(!s.Contains("x16-Steckplatz") && s.Contains("fest eingebaut"), "Notebook: kein Rat zum Steckplatz: " + s);
        s = Rat("Leistung", "GPU Rendertest 0,1-%-Low: 19 % schlechter als bei früheren Läufen auf diesem PC."); Ist(!s.Contains("Steckplatz") && s.Contains("wiederholen"), "Rendertest: " + s);
        Ist(!Rat("Grafik", "Grafiktreiber ist älter als 12 Monate.").Contains("DDU"), "alter Treiber: kein DDU");
        // jede Warnung und jeder kritische Befund, den der Quelltext melden kann, hat mindestens einen Schritt
        int n = 0; System.Text.StringBuilder ohne = new System.Text.StringBuilder();
        foreach (string f in System.IO.Directory.GetFiles(System.IO.Path.Combine(root, "src"), "*.ps1", System.IO.SearchOption.AllDirectories))
            foreach (System.Text.RegularExpressions.Match m in System.Text.RegularExpressions.Regex.Matches(System.IO.File.ReadAllText(f), @"Add-Finding (KRITISCH|WARNUNG) '([^']+)' \(?'((?:[^']|'')+)'"))
            {
                // zwei Texte bestehen fast nur aus Platzhaltern; für sie steht hier ein Beispiel
                n++; string t = m.Groups[3].Value.StartsWith("{0} ({1}): {2}") ? "GeForce RTX 3060 (Grafikkarte): Bildratengrenze aktiv: 238 Bilder/s" : m.Groups[3].Value.StartsWith("{0} {1} in den") ? "2 Bedrohungserkennungen in den letzten 14 Tagen." : System.Text.RegularExpressions.Regex.Replace(m.Groups[3].Value.Replace("''", "'"), @"\{\d[^}]*\}", "1");
                if (BefundHilfe.Erklaere(m.Groups[1].Value, m.Groups[2].Value, t).Schritte.Length == 0) ohne.Append(" [" + m.Groups[2].Value + ": " + t + "]");
            }
        Ist(n > 60 && ohne.Length == 0, n + " Befunde geprüft, ohne Schritt:" + ohne);
    }
    static bool GleicherBefund(string a, string b) { return BefundHilfe.Schluessel("Datenträger", a) == BefundHilfe.Schluessel("Datenträger", b); }
    static string Rat(string bereich, string text) { return System.String.Join(" ", BefundHilfe.Erklaere("WARNUNG", bereich, text).Schritte); }

    // Testlauf unter tests/Daten/Lauf/Ergebnisseite in den Berichtsordner eines Laufs legen. art: "txt" Textbericht und
    // Anhang.zip, "ki" nur KI-Datei, "leer" leerer Ordner
    static string SchreibeBericht(string d, string datum, string art)
    {
        string q = System.IO.Path.Combine(System.IO.Path.Combine(System.IO.Path.Combine(System.IO.Path.Combine(root, "tests"), "Daten"), "Lauf"), "Ergebnisseite");
        string z = System.IO.Path.Combine(System.IO.Path.Combine(d, "Berichte"), "X_" + datum.Replace(" ", "_").Replace(":", "")); System.IO.Directory.CreateDirectory(z);
        if (art == "leer") return z;
        if (art == "lauf")
        {
            // Laufdatei ab v4.24 aus denselben Testdaten: Kopf, Zeiten, Rohdaten und Ende wie in Bericht\\KI-Datei.ps1
            string r = new string('#', 100), nl = "\r\n"; System.Func<string, string> kopf = delegate(string s) { return nl + r + nl + "#  " + s + nl + r + nl; };
            string t = System.IO.File.ReadAllText(System.IO.Path.Combine(q, "KI-Analyse_20261110_1420.txt")).Replace("Bitte auswerten.", "Namen und Seriennummern: durch Platzhalter ersetzt (Test)" + nl + "Bitte auswerten.").Replace("MUSTER0001", "<SERIENNR-1>").TrimEnd();
            t = t.Replace(r + nl + "#  TESTERGEBNISSE", r + nl + "#  ZEITBEDARF" + nl + r + nl + "  Zeitbedarf der Abschnitte:" + nl + "    System und Betriebssystem                               00:00:03" + nl + nl + r + nl + "#  TESTERGEBNISSE") + nl + kopf("ROHDATEN");
            foreach (string c in System.IO.Directory.GetFiles(q, "*.csv")) t += nl + ("--- DATEI: " + System.IO.Path.GetFileName(c) + " ").PadRight(100, '-') + nl + System.IO.File.ReadAllText(c).TrimEnd() + nl;
            System.IO.File.WriteAllText(System.IO.Path.Combine(z, "Lauf_20261110_1420.txt"), t + kopf("ENDE DER DATEN") + "Ende" + nl, new System.Text.UTF8Encoding(true)); return z;
        }
        System.IO.File.Copy(System.IO.Path.Combine(q, "KI-Analyse_20261110_1420.txt"), System.IO.Path.Combine(z, "KI-Analyse_20261110_1420.txt"), true);
        if (art == "ki") return z;
        System.IO.File.Copy(System.IO.Path.Combine(q, "Diagnosebericht.txt"), System.IO.Path.Combine(z, "Diagnosebericht.txt"), true);
        using (System.IO.FileStream f = new System.IO.FileStream(System.IO.Path.Combine(z, "Anhang.zip"), System.IO.FileMode.Create))
        using (System.IO.Compression.ZipArchive a = new System.IO.Compression.ZipArchive(f, System.IO.Compression.ZipArchiveMode.Create))
            foreach (string c in System.IO.Directory.GetFiles(q, "*.csv")) { byte[] b = System.IO.File.ReadAllBytes(c); using (System.IO.Stream o = a.CreateEntry(System.IO.Path.GetFileName(c)).Open()) o.Write(b, 0, b.Length); }
        return z;
    }

    // ab v4.19: Aufbau des Textberichts, den die Ergebnisseite liest (Vertrag mit Berichtshilfen.ps1)
    static void LaufTextbericht()
    {
        string d = NeuerDatenordner();
        try
        {
            LaufBericht b = LaufBericht.Lade(SchreibeBericht(d, "2026-11-10 14:20", "txt"));
            Ist(b.HatText && b.HatAnhang && !b.Anonym && b.Version == "4.09" && b.Start == "10.11.2026 14:20" && b.Ende == "14:27" && b.Dauer == "00:07:28", "Kopf: " + b.Version + ", " + b.Start + ", " + b.Dauer);
            Ist(b.Module.StartsWith("Diagnose (Vollständig)") && b.Zuverlaessigkeit.StartsWith("10,0 von 10"), "Module und Zuverlässigkeit: " + b.Module + ", " + b.Zuverlaessigkeit);
            Ist(b.NK == 1 && b.NW == 2 && b.NI == 2 && b.Befunde.Count == 5, "Zähler und Befunde: " + b.Befunde.Count);
            Ist(b.Befunde[1][0] == "WARNUNG" && b.Befunde[1][1] == "RAM" && b.Befunde[1][2] == "XMP inaktiv: 2133 statt 3200 MT/s.", "Befund in drei Teilen: " + System.String.Join("|", b.Befunde[1]));
            Ist(b.Zeiten.Count == 5 && b.Zeiten[4].Value == 65, "Zeitbedarf: " + b.Zeiten.Count);
            Ist(b.Abschnitte.Count == 5 && b.Abschnitte[1].Titel == "Sicherheit, TPM, Secure Boot, BitLocker", "Abschnitte mit lesbarem Titel: " + b.Abschnitte[1].Titel);
            Ist(b.Abschnitt("System").Wert("Build") == "26300.9974", "Schlüsselzeile");
            BerichtBlock t = b.Abschnitt("Datenträger").Tabelle("FriendlyName");
            Ist(t != null && t.Zeilen.Count == 2 && t.Zelle(1, "FriendlyName") == "Samsung SSD 860 EVO 1TB" && t.Zelle(0, "Größe") == "931,5 GB" && t.Zelle(0, "HealthStatus") == "Healthy", "Tabelle: " + (t == null ? "fehlt" : t.Zelle(1, "FriendlyName") + "|" + t.Zelle(0, "Größe")));
            t = b.Abschnitt("Datenträger").Tabelle("PartitionStyle"); Ist(t != null && t.Titel == "Partitionsschema" && t.Zelle(0, "IsBoot") == "True" && t.Zelle(1, "IsSystem") == "False", "rechtsbündige Spalten");
            Ist(b.EreignisTage == 14 && b.Ereignisse.Count == 2 && b.Ereignisse[1].Zeit == new System.DateTime(2026, 11, 8, 10, 1, 12) && b.Ereignisse[1].Id == "129" && b.Ereignisse[1].Meldung.StartsWith("Ein Zurücksetzen"), "Ereignisse zeitlich geordnet: " + b.Ereignisse.Count);
            Ist(b.RefName == "Median Desktop-PCs (7 Systeme)" && b.Gruppen["GPU"] == 237 && b.Gruppen.Count == 4, "Vergleich mit der Referenz aus dem Text: " + b.RefName);
            string[] k = LaufBericht.Kurzdaten(b.Ordner); Ist(k[0] == "26300" && k[1] == "F33", "Windows-Build und BIOS für den Verlauf: " + System.String.Join("|", k));
        }
        finally { Raeume(d); }
    }

    // ab v4.19: Ohne Textbericht (Importe aus Sicherungen) liefert die KI-Datei dieselben Teile
    static void LaufKiDatei()
    {
        string d = NeuerDatenordner();
        try
        {
            LaufBericht b = LaufBericht.Lade(SchreibeBericht(d, "2026-11-10 14:20", "ki"));
            Ist(b.HatText && b.Anonym && b.Version == "4.09" && b.Abschnitte.Count == 5 && b.Befunde.Count == 5 && b.NK == 1, "Kopf, Befunde, Abschnitte: " + b.Abschnitte.Count + ", " + b.Befunde.Count + ", v" + b.Version);
            Ist(b.Abschnitt("System").Wert("Computername") == "<PC>", "Platzhalter bleiben stehen");
            Ist(b.Tests.Count >= 2 && b.Tests[b.Tests.Count - 1][1] == "Hinweis", "Einzeltests: " + b.Tests.Count);
            Ist(!b.HatAnhang && b.Messwerte.Count == 0 && b.VerlaufLasttest.Anzahl == 0 && b.Bildzeiten.Count == 0, "ohne Anhang keine Messreihen");
        }
        finally { Raeume(d); }
    }

    // ab v4.24: eine Datei je Lauf; sie liefert dasselbe wie Textbericht und Anhang, die Zuordnung setzt die echten Namen ein
    static void LaufLaufdatei()
    {
        string d = NeuerDatenordner();
        try
        {
            LaufBericht a = LaufBericht.Lade(SchreibeBericht(d, "2026-11-08 09:00", "txt")); string o = SchreibeBericht(d, "2026-11-10 14:20", "lauf");
            System.Collections.Generic.Dictionary<string, string> n = new System.Collections.Generic.Dictionary<string, string>(); n["<PC>"] = "PC-MUSTER"; n["<SERIENNR-1>"] = "MUSTER0001";
            LaufBericht b = LaufBericht.Lade(o, n);
            Ist(b.HatText && b.HatAnhang && !b.Anonym && b.Datei.EndsWith("Lauf_20261110_1420.txt") && b.Version == a.Version && b.Start == a.Start && b.Dauer == a.Dauer && b.NK == a.NK && b.NW == a.NW && b.NI == a.NI, "Kopf: " + b.Version + ", " + b.Start + ", " + b.NK + "/" + b.NW + "/" + b.NI);
            Ist(b.Befunde.Count == a.Befunde.Count && b.Abschnitte.Count == a.Abschnitte.Count && b.Ereignisse.Count == a.Ereignisse.Count && b.Zeiten.Count == 1 && b.Zeiten[0].Value == 3, "Befunde, Abschnitte, Ereignisse, Zeiten: " + b.Befunde.Count + ", " + b.Abschnitte.Count + ", " + b.Zeiten.Count);
            Ist(b.Messwerte.Count == a.Messwerte.Count && b.Messwerte.Count == 7 && b.VerlaufLasttest.Anzahl == a.VerlaufLasttest.Anzahl && b.VerlaufLasttest.Anzahl > 2 && b.VerlaufBenchmark.Anzahl == a.VerlaufBenchmark.Anzahl && b.Bildzeiten.Count == a.Bildzeiten.Count && b.Tests.Count == a.Tests.Count, "Messreihen: " + b.Messwerte.Count + ", " + b.VerlaufLasttest.Anzahl + ", " + b.Bildzeiten.Count);
            Ist(b.Abschnitt("System").Wert("Computername") == "PC-MUSTER" && b.Rohtext.Contains("MUSTER0001") && !b.Rohtext.Contains("<SERIENNR"), "echte Namen aus der Zuordnung");
            string[] k = LaufBericht.Kurzdaten(o); Ist(k[0] == "26300" && k[1] == "F33", "Kurzdaten: " + System.String.Join("|", k));
            b = LaufBericht.Lade(o); Ist(b.Anonym && b.Abschnitt("System").Wert("Computername") == "<PC>", "ohne Zuordnung bleiben die Platzhalter stehen");
            string h = BerichtHtml.Erzeuge(b, "PC <b>&");
            Ist(h.StartsWith("<!DOCTYPE html>") && h.Contains("PC &lt;b&gt;&amp;") && !h.Contains("<PC>") && !h.Contains("<b>&") && h.Contains("<svg") && h.Contains("Samsung SSD 860 EVO 1TB") && h.Contains("SMART-Gesamtstatus FAILED"), "HTML maskiert, mit Kurven, Tabellen und Befunden");
            Ist(h.IndexOf("NaN") < 0 && h.IndexOf("http") < 0, "HTML ohne leere Zahlen und ohne Verweise nach außen");
            System.IO.File.WriteAllText(System.IO.Path.Combine(o, "Lauf_20261110_1420.txt"), "kaputt"); b = LaufBericht.Lade(o); Ist(!b.HatText && b.Messwerte.Count == 0, "unlesbare Datei: leer, keine Ausnahme");
        }
        finally { Raeume(d); }
    }

    // ab v4.19: Messreihen aus Anhang.zip; beschädigte und fehlende Dateien ergeben leere Listen, keine Ausnahme
    static void LaufAnhang()
    {
        string d = NeuerDatenordner();
        try
        {
            string o = SchreibeBericht(d, "2026-11-10 14:20", "txt"); LaufBericht b = LaufBericht.Lade(o);
            BerichtMesswert m = b.Messwert("CPU", "Mehrkern"); Ist(b.Messwerte.Count == 7 && m != null && m.Wert == 32433 && m.Referenz == 103 && m.Hinweis == "12 Threads; \"Probe\"", "Messwert mit Referenz und maskiertem Hinweis: " + b.Messwerte.Count);
            Ist(double.IsNaN(b.Messwert("GPU", "Rendertest 1-%-Low (Grafikkarte)").Referenz), "ohne Referenz: nicht 0 %");
            Ist(b.Messwerte[5].Laufwerk == "Samsung SSD 980 1TB (C:)" && b.Messwerte[5].Art == "seq. lesen", "Laufwerk und Art getrennt: " + b.Messwerte[5].Laufwerk);
            BerichtVerlauf v = b.VerlaufLasttest; Ist(v.Anzahl == 40 && v.Hat("CpuTemp") && v.Max("CpuTemp") == 74 && !v.Hat("Gibtesnicht") && double.IsNaN(v.Reihe("GpuTemp")[0]), "Lasttest: " + v.Anzahl + ", max " + v.Max("CpuTemp"));
            v = b.VerlaufBenchmark; for (int i = 1; i < v.Anzahl; i++) Ist(v.T[i] > v.T[i - 1], "Abschnitte des Benchmarks folgen zeitlich aufeinander, Stelle " + i);
            Ist(v.Anzahl == 16 && b.Bildzeiten.Count == 1 && b.Bildzeiten[0].Key == "Radeon RX 6800" && b.Bildzeiten[0].Value.Count == 120, "Bildzeiten");
            System.IO.File.WriteAllText(System.IO.Path.Combine(o, "Anhang.zip"), "kein Archiv"); System.IO.File.WriteAllText(System.IO.Path.Combine(o, "Diagnosebericht.txt"), new string('=', 100) + "\n  A\n" + new string('=', 100));
            b = LaufBericht.Lade(o); Ist(b.Messwerte.Count == 0 && b.VerlaufBenchmark.Anzahl == 0 && b.Bildzeiten.Count == 0 && b.Befunde.Count == 0 && b.NK == -1, "beschädigte Dateien: leer statt Ausnahme");
            b = LaufBericht.Lade(System.IO.Path.Combine(d, "fehlt")); Ist(!b.HatText && !b.HatAnhang && b.Tests.Count == 0, "Ordner fehlt"); Ist(!LaufBericht.Lade(null).HatText, "ohne Ordner");
        }
        finally { Raeume(d); }
    }

    // Texte, die eine Ansicht malt; bricht ab, wenn die Zeichenroutine eine Ausnahme hatte
    static string Gemalt(Leinwand l)
    {
        Mal.Mitschrift = new System.Collections.Generic.List<string>();
        try { l.Neu(); Ist(l.FehlerText.Length == 0, "Ausnahme beim Malen: " + l.FehlerText.Replace("\r\n", " ")); return System.String.Join("\n", Mal.Mitschrift.ToArray()); }
        finally { Mal.Mitschrift = null; }
    }
    static string Ansicht(DiagGui g, DbEntry e, int a) { g.ZeigeLauf(e, a); return Gemalt(g.ergFlaeche); }
    static DbEntry Lauf(DiagGui g, string datum) { foreach (DbEntry e in g.db) if (e.Datum == datum) return e; throw new System.Exception("Lauf fehlt: " + datum); }

    // ab v4.19 (Idee 55): Jeder Lauf öffnet in jeder Ansicht im Fenster, mit Textbericht, nur mit KI-Datei und ohne beides
    static void ErgebnisAnsichten()
    {
        string d = NeuerDatenordner();
        try
        {
            SchreibeLauf(d, "2026-11-10 14:20", true, true); SchreibeBericht(d, "2026-11-10 14:20", "txt");
            SchreibeLauf(d, "2026-11-08 09:00", false, true); SchreibeBericht(d, "2026-11-08 09:00", "ki");
            SchreibeLauf(d, "2026-10-21 17:36", false, false); SchreibeLauf(d, "2026-10-20 08:00", false, false, false);
            using (DiagGui g = NeueOberflaeche(d, null))
            {
                DbEntry e = Lauf(g, "2026-11-10 14:20");
                string t = Ansicht(g, e, 0);
                Ist(t.Contains("32.433") && t.Contains("SMART-Gesamtstatus FAILED") && t.Contains("Temperatur im Lasttest") && t.Contains("103 %"), "Übersicht: Punkte, Befund, Temperatur, Prozent: " + t);
                t = Ansicht(g, e, 1); Ist(t.Contains("Zeitliche Einordnung") && t.Contains("Was tun") && t.Contains("Schnellstart ist aktiv"), "Befunde: Zeitachse, Schritte, auch Hinweise");
                Ist(g.ergFlaeche.Klicke("Filter Warnungen") && !Gemalt(g.ergFlaeche).Contains("Schnellstart ist aktiv") && g.erg.Infos[g.ergBefund].Stufe == "WARNUNG", "Filter zeigt nur Warnungen und wählt eine aus");
                Ist(g.ergFlaeche.Klicke("Filter Alle") && Gemalt(g.ergFlaeche).Contains("Schnellstart ist aktiv"), "Filter aufgehoben");
                Ist(g.ergFlaeche.Klicke("Befund 1") && g.ergBefund == 1 && Gemalt(g.ergFlaeche).Contains("schon bei der Prüfung vom 08.11.2026"), "Klick wählt den Befund, schon im Lauf davor");
                Ist(g.ergFlaeche.Klicke("Befund 2") && Gemalt(g.ergFlaeche).Contains("neu seit"), "neu gegenüber dem Lauf davor");
                t = Ansicht(g, e, 2); Ist(t.Contains("Mehrkern") && t.Contains("Unter allen Geräten") && t.Contains("Gegen Referenz"), "Messwerte");
                Ist(DiagGui.TagKurz(new DateTime(2026, 11, 8), new DateTime(2026, 12, 4)) == "08.11." && DiagGui.TagKurz(new DateTime(2020, 11, 8), new DateTime(2026, 12, 4)) == "08.11.20", "Tag mit Jahr, sobald die Läufe in verschiedenen Jahren liegen"); string felder = ""; foreach (Leinwand.Feld f in g.ergFlaeche.Felder) felder += f.Name + (f.Klick != null ? "*" : "") + ","; Ist(g.ergFlaeche.Klicke("Komponente GPU") && g.ergKomponente == "GPU", "Klick wählt die Komponente: " + felder); t = Gemalt(g.ergFlaeche); Ist(t.Contains("131,2 FPS") && t.Contains("n/v") && !t.Contains("0,0 FPS"), "Grafik: fehlender 1-%-Low-Wert ist nicht 0");
                t = Ansicht(g, e, 3); Ist(g.ergFlaeche.Kurven.Count > 0 && t.Contains("74 °C"), "Sensoren: Kurven und Höchstwert");
                t = Ansicht(g, e, 4); Ist(t.Contains("Stromverbrauch") && t.Contains("fehlen Messwerte"), "Energie: ohne Leistungswerte steht das da");
                t = Ansicht(g, e, 5); Ist(t.Contains("Geändert seit der Prüfung davor") && t.Contains("21.10.2026 17:36"), "Verlauf: alle Läufe");
                t = Ansicht(g, e, 6); Ist(t.Contains("Steckbrief") && g.ergFlaeche.Klicke("Abschnitt 0"), "Details beginnen mit dem Steckbrief"); t = Gemalt(g.ergFlaeche); Ist(t.Contains("Computername") && t.Contains("PC-MUSTER") && g.ergFlaeche.Klicke("Abschnitt 2"), "Details"); t = Gemalt(g.ergFlaeche);
                Ist(t.Contains("Seriennummer") && t.Contains("in Ordnung") && !t.Contains("FriendlyName") && !t.Contains("Healthy"), "Tabellen mit deutschen Spalten und Werten");
                Ist(g.ergebnisAufbauten > 0 && g.erg.Ordner.Length > 0 && g.erg.Html.Length == 0, "kein HTML-Bericht nötig");
                e = Lauf(g, "2026-11-08 09:00"); for (int a = 0; a < 7; a++) t = Ansicht(g, e, a);
                Ist(t.Contains("stehen als Platzhalter"), "Details nennen den Grund für Platzhalter");
                foreach (string datum in new string[] { "2026-10-21 17:36", "2026-10-20 08:00" }) { e = Lauf(g, datum); for (int a = 0; a < 7; a++) Ansicht(g, e, a); }
                t = Ansicht(g, e, 1); Ist(!t.Contains("SMART") && t.Trim().Length > 0, "Lauf ohne Befunde sagt, was fehlt: " + t);
                t = Ansicht(g, e, 3); Ist(g.ergFlaeche.Kurven.Count == 0 && t.Trim().Length > 0, "ohne Anhang keine Kurven, aber ein Text: " + t);
                foreach (int breite in new int[] { 620, 900, 1600 }) { g.ergFlaeche.Width = breite; e = Lauf(g, "2026-11-10 14:20"); for (int a = 0; a < 7; a++) Ansicht(g, e, a); }
            }
        }
        finally { Raeume(d); }
    }

    // ab v4.19: Auswahl eines älteren Laufs, Lauf eines anderen Geräts, Reiter mit der Tastatur
    static void ErgebnisLaufwahl()
    {
        string d = NeuerDatenordner();
        try
        {
            SchreibeLauf(d, "2026-11-10 14:20", true, true); SchreibeLauf(d, "2026-11-02 19:05", false, true);
            string db = System.IO.Path.Combine(d, "Datenbank"), pc = System.Environment.MachineName;
            foreach (string f in System.IO.Directory.GetFiles(db, "*20261102*.json")) System.IO.File.WriteAllText(System.IO.Path.Combine(db, "FREMD_20261101_1000.json"), System.IO.File.ReadAllText(f).Replace("\"" + pc + "\"", "\"FREMD\"").Replace("2026-11-02 19:05", "2026-11-01 10:00").Replace("Ryzen 5 7600X", "Ryzen 9 3900X"));
            using (DiagGui g = NeueOberflaeche(d, null))
            {
                g.ZeigeLetztesErgebnis(); Ist(g.erg.Datum == "2026-11-10 14:20" && g.btnErgLauf.Text.StartsWith("10.11.2026 14:20"), "zuerst der letzte Lauf");
                using (ContextMenu m = g.LaufMenue()) { Ist(m.MenuItems.Count == 4 && m.MenuItems[0].Checked && m.MenuItems[1].Text.StartsWith("02.11.2026 19:05"), "Auswahl: zwei Läufe, Trenner, anderes Gerät: " + m.MenuItems.Count); m.MenuItems[1].PerformClick(); }
                Ist(g.erg.Datum == "2026-11-02 19:05" && g.navErgebnis.Selected && !g.ErgFremd, "älterer Lauf dieses PCs");
                g.ZeigeLetztesErgebnis(); Ist(g.erg.Datum == "2026-11-10 14:20", "Eintrag Ergebnis führt zum letzten Lauf zurück");
                g.ZeigeLauf(Lauf(g, "2026-11-01 10:00"), 0); Ist(g.ErgFremd && g.navErgebnis.Selected && !g.nav[9].Selected, "Lauf eines anderen Geräts gehört zum selben Eintrag");
                g.ReloadDb(); Ist(g.erg.Datum == "2026-11-01 10:00", "Neuladen der Datenbank behält den gezeigten Lauf");
                g.ergReiter.Waehle(4); Ist(g.ergReiter.Wahl == 4 && g.ergFlaeche.FehlerText.Length == 0, "Reiter gewechselt"); g.ergReiter.Waehle(9); Ist(g.ergReiter.Wahl == 4, "ungültiger Reiter ohne Wirkung");
            }
        }
        finally { Raeume(d); }
    }

    // ab v4.19: Vergleich im Fenster, höchstens sechs Läufe; ein einzelner Lauf wird ergänzt
    static void VergleichSeite()
    {
        string d = NeuerDatenordner();
        try
        {
            for (int i = 1; i <= 8; i++) SchreibeLauf(d, "2026-11-0" + i + " 10:00", i % 2 == 0, true);
            using (DiagGui g = NeueOberflaeche(d, null))
            {
                System.Collections.Generic.List<DbEntry> l = new System.Collections.Generic.List<DbEntry>(); l.Add(Lauf(g, "2026-11-02 10:00")); g.ZeigeVergleich(l);
                Ist(g.curPage == g.vergleichPage && g.vglLaeufe.Count == 2 && g.navErgebnis.Selected, "ein Lauf: der letzte dieses PCs kommt dazu: " + g.vglLaeufe.Count);
                string t = Gemalt(g.vglFlaeche); Ist(t.Contains("Prozessor") && t.Contains("Gaming") && t.Contains("nicht gemessen"), "Vergleich gemalt, fehlende Laufwerkswerte benannt");
                l.Clear(); foreach (DbEntry e in g.db) if (!e.IsReference) l.Add(e); g.ZeigeVergleich(l);
                Ist(g.vglLaeufe.Count == 6 && Mal.ReihenMax == 6, "höchstens sechs: " + g.vglLaeufe.Count); Gemalt(g.vglFlaeche);
            }
        }
        finally { Raeume(d); }
    }

    // ab v4.20: Lauf mit Sensorwerten, Laufwerken und Verbrauch; teil ersetzt den Abschnitt "Verbrauch"
    static void SchreibeEnergieLauf(string d, string datum, string verbrauch, string leerGpu)
    {
        SchreibeLauf(d, datum, false, true); string p = System.IO.Path.Combine(System.IO.Path.Combine(d, "Datenbank"), System.Environment.MachineName + "_" + datum.Replace("-", "").Replace(" ", "_").Replace(":", "") + ".json"), t = System.IO.File.ReadAllText(p);
        t = t.Substring(0, t.Length - 1) + ",\"Sensoren\":{\"Leerlauf\":{\"CpuW\":24" + leerGpu + "},\"Last\":{\"CpuWMax\":82,\"GpuWMax\":190,\"CpuTempMax\":76}" + verbrauch + "}}"; System.IO.File.WriteAllText(p, t, new System.Text.UTF8Encoding(false));
    }

    // Beide Fassungen des Verbrauchsmodells rechnen dieselben Fälle; Sensoren.Tests.ps1 übergibt die Werte aus PowerShell
    static void VerbrauchModell()
    {
        string[] z = System.IO.File.ReadAllLines(System.IO.Path.Combine(System.IO.Path.Combine(System.IO.Path.Combine(System.IO.Path.Combine(root, "tests"), "Daten"), "Oberflaeche"), "Verbrauch.csv")); Ist(z.Length > 8, "Fälle gelesen");
        System.Globalization.CultureInfo inv = System.Globalization.CultureInfo.InvariantCulture; System.Text.StringBuilder s = new System.Text.StringBuilder();
        for (int i = 1; i < z.Length; i++)
        {
            string[] f = z[i].Split(';'); bool nb = f[1] == "1", leer = f[2] == "1"; VerbrauchStufe v = VerbrauchFall(f); Ist(v.Da && v.AC > v.DC, f[0] + ": " + v.Grund);
            Ist(System.Math.Abs(v.Cpu + v.Gpu + v.Ram + v.Disk + v.Rest - v.DC) < 0.3, f[0] + ": Teile ergeben die Summe");
        }
        double last; Ist(Verbrauch.Wirkungsgrad(325, 650, "80 PLUS Bronze", false, out last) == 88.5 && last == 50, "Wirkungsgrad bei halber Last"); Ist(Verbrauch.KlasseIndex("Gold") == 4 && Verbrauch.KlasseIndex("") == 2, "Klasse in kurzer Schreibweise, sonst Bronze");
        Ist(System.Math.Abs(Verbrauch.KwhImJahr(50, 4, 250, 2) - 255.5) < 0.001, "Kilowattstunden im Jahr"); Ist(Verbrauch.IstGrafikkarte("AMD Radeon RX 6800") && !Verbrauch.IstGrafikkarte("AMD Radeon 780M Graphics") && !Verbrauch.IstGrafikkarte("Intel UHD Graphics 620"), "Grafikkarte oder Prozessorgrafik");
    }
    static VerbrauchStufe VerbrauchFall(string[] f)
    {
        System.Globalization.CultureInfo inv = System.Globalization.CultureInfo.InvariantCulture; bool leer = f[2] == "1"; DbEntry e = new DbEntry(); e.Gpu = f[5]; System.Collections.Generic.Dictionary<string, object> roh = new System.Collections.Generic.Dictionary<string, object>(), sens = new System.Collections.Generic.Dictionary<string, object>(), teil = new System.Collections.Generic.Dictionary<string, object>();
        teil[leer ? "CpuW" : "CpuWMax"] = double.Parse(f[3], inv); if (f[4] != "0") teil[leer ? "GpuW" : "GpuWMax"] = double.Parse(f[4], inv); sens[leer ? "Leerlauf" : "Last"] = teil; roh["Sensoren"] = sens; if (f[1] == "1") roh["Akku"] = new object[] { "Akku" };
        System.Collections.ArrayList l = new System.Collections.ArrayList(); foreach (string k in f[6].Split(',')) { System.Collections.Generic.Dictionary<string, object> q = new System.Collections.Generic.Dictionary<string, object>(); q["Klasse"] = k; l.Add(q); } roh["Laufwerke"] = l; e.Roh = roh;
        Verbrauch v = Verbrauch.Aus(e); return v.Mit(leer ? v.Leer : v.Voll, int.Parse(f[7], inv), f[8]);
    }

    // Ansicht Energie: gespeicherter Wert gilt, eigenes Netzteil rechnet neu, ungültige Eingaben ändern nichts
    static void ErgebnisEnergie()
    {
        string d = NeuerDatenordner();
        try
        {
            string vb = ",\"Verbrauch\":{\"IsNotebook\":false,\"PsuWattage\":650,\"PsuRating\":\"80 PLUS Bronze\",\"PsuEingegeben\":false,\"Leerlauf\":{\"P_DC\":72,\"P_AC\":87,\"WirkungsgradProzent\":83.4,\"CpuW\":24,\"GpuW\":16},\"Volllast\":{\"P_DC\":357,\"P_AC\":404,\"WirkungsgradProzent\":88.2,\"CpuW\":82,\"GpuW\":219}}";
            SchreibeEnergieLauf(d, "2026-11-10 14:20", vb, ",\"GpuW\":12"); SchreibeEnergieLauf(d, "2026-11-08 09:00", "", ""); SchreibeLauf(d, "2026-11-02 08:00", false, true);
            using (DiagGui g = NeueOberflaeche(d, null))
            {
                DbEntry e = Lauf(g, "2026-11-10 14:20"); string t = Ansicht(g, e, 4);
                Ist(t.Contains("~404 W") && t.Contains("~87 W") && t.Contains("Stromkosten im Jahr") && EigeneSichtbarkeit(g.txtWatt) && EigeneSichtbarkeit(g.cmbKlasse) && EigeneSichtbarkeit(g.txtPreis), "gespeicherte Werte und Eingabefelder: " + t);
                foreach (Control c in new Control[] { g.txtWatt, g.cmbKlasse, g.txtStdLeer, g.txtStdVoll, g.txtPreis }) Ist(g.tip.GetToolTip(c).Length > 0 && c.AccessibleName.Length > 0, "Hinweis und Name: " + c.AccessibleName);
                g.txtStdLeer.Text = "4"; g.txtStdVoll.Text = "2"; g.txtPreis.Text = "30"; t = Gemalt(g.ergFlaeche); Ist(t.Contains("126,58 €") && t.Contains("422 kWh"), "(87 W x 4 h + 404 W x 2 h) x 365 Tage zu 30 ct: " + t);
                g.txtPreis.Text = "abc"; Ist(Gemalt(g.ergFlaeche).Contains("126,58 €"), "ungültiger Preis lässt den letzten Wert stehen"); g.txtPreis.Text = "30"; g.txtStdLeer.Text = "23"; Ist(Gemalt(g.ergFlaeche).Contains("mehr als 24 Stunden"), "zu viele Stunden"); g.txtStdLeer.Text = "4";
                g.txtWatt.Text = "400"; t = Gemalt(g.ergFlaeche); Ist(g.EnergieStufe(false).AC != 404 && t.Contains("89 % ausgelastet") && t.Contains("wenig Reserve") && System.IO.File.ReadAllText(System.IO.Path.Combine(d, "Einstellungen.json")).Contains("PsuWattage"), "eigenes Netzteil: neu gerechnet, gewarnt, gespeichert: " + t);
                g.txtWatt.Text = "5"; Ist(g.EnergieStufe(false).Last > 88, "ungültige Nennleistung ohne Wirkung"); g.txtWatt.Text = ""; Ist(double.IsNaN(g.EnergieStufe(false).Last), "ohne Nennleistung keine Auslastung");
                t = Ansicht(g, Lauf(g, "2026-11-08 09:00"), 4); Ist(!g.EnergieStufe(true).Da && t.Contains("Grafikkarte im Leerlauf wurde nicht gemessen") && g.EnergieStufe(false).Da && !EigeneSichtbarkeit(g.txtPreis), "Leerlauf ohne Messwert der Grafikkarte bleibt leer");
                t = Ansicht(g, Lauf(g, "2026-11-02 08:00"), 4); Ist(t.Contains("fehlen Messwerte") && !EigeneSichtbarkeit(g.txtWatt), "ohne Leistungswerte steht das da"); Ansicht(g, e, 0); Ist(!EigeneSichtbarkeit(g.txtWatt) && Gemalt(g.ergFlaeche).Contains("Verbrauch unter Last") && g.ergFlaeche.Klicke("Kennzahl Verbrauch unter Last") && g.ergReiter.Wahl == 4, "Kennzahl führt zur Ansicht Energie");
            }
        }
        finally { Raeume(d); }
    }

    // Systemstart und Akku aus dem Textbericht
    static void LaufStartUndAkku()
    {
        string s = new string('=', 100), o = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "mb_start_" + System.Diagnostics.Process.GetCurrentProcess().Id); System.IO.Directory.CreateDirectory(o);
        try
        {
            System.IO.File.WriteAllText(System.IO.Path.Combine(o, "Diagnosebericht.txt"), s + "\r\n  SYSTEM UND BETRIEBSSYSTEM\r\n" + s + "\r\n--- System-Startzeit ---------------------------------------------------------------------------------\r\nGesamte Startzeit     : 1.034,7 s bis Bereitschaft (Windows: 23,6 s, Kernel: 9,1 s, Desktop: 14,5 s, BIOS: 11,1 s)\r\nAutostart-Verzögerer  : 3 Anwendung(en) >= 1,0 s\r\n    Steam.exe: 60,2 s\r\n    msmpeng.exe\": 3,2 s ()\r\n    MsMpEng.exe: 55,7 s (längster von 2 Starts)\r\n\r\n" +
                s + "\r\n  AKKU\r\n" + s + "\r\nAkku                    : Primary\r\nDesignkapazität         : 42.158 mWh (höchster Wert aus dem Verlauf)\r\nVolle Ladekapazität     : 41.040 mWh\r\nVerschleiß              : 2,7 %\r\nLadezyklen              : nicht gemeldet\r\n\r\n--- Kapazitätsverlauf Primary ------------------------------------------------------------------------\r\n" +
                "Zeitraum                  Volle Ladung mWh Design mWh Verschleiß %\r\n--------                  ---------------- ---------- ------------\r\n2024-03-04 bis 2024-03-12 42.158           42.158     0,0         \r\n2026-11-18 bis 2026-11-18 21.460           21.460     0,0         \r\n", new System.Text.UTF8Encoding(true));
            LaufBericht b = LaufBericht.Lade(o); BerichtStart t = b.Systemstart; Ist(t.Da && t.Gesamt == 1034.7 && t.Bios == 11.1 && t.Kernel == 9.1 && t.Desktop == 14.5, "Startzeit: " + t.Gesamt + ", " + t.Bios);
            Ist(t.Bremsen.Count == 2 && t.Bremsen[0].Key == "Steam.exe" && t.Bremsen[1].Value == 55.7, "Programme mit langem Start, gleiche zusammengefasst: " + t.Bremsen.Count);
            Ist(t.Windows == 23.6 && t.BisDesktop == 20.2 && t.Starts.Count == 1 && t.Starts["MsMpEng.exe"] == 2, "Windows gesamt, Desktop, Zahl der Starts: " + t.Windows + ", " + t.BisDesktop + ", " + t.Starts.Count);
            Ist(b.Akkus.Count == 1 && b.Akkus[0].Design == 42.158 && b.Akkus[0].Verlauf.Count == 2 && b.Akkus[0].Verlauf[1].Value == 21.46 && b.Akkus[0].Widerspruch, "Akku mit Verlauf und widersprüchlicher Angabe: " + b.Akkus.Count);
            string kopf = "Laufwerk     Verschleiß %\r\n--------     ------------\r\n", smart = s + "\r\n  SMART-DATEN (SMARTMONTOOLS)\r\n" + s + "\r\nLaufwerk            Restleben %\r\n--------            -----------\r\n";
            string platte = s + "\r\n  DATENTRÄGER UND VOLUMES\r\n" + s + "\r\n--- Zuverlässigkeitszähler (Windows Storage) -------------------------------------------------------\r\n" + kopf + "SSD Eins              100\r\nSSD Zwei               12\r\n\r\n";
            System.IO.File.WriteAllText(System.IO.Path.Combine(o, "Diagnosebericht.txt"), platte + smart + "SSD Eins [/dev/sda] 100        \r\nSSD Zwei [/dev/sdb]            \r\n", new System.Text.UTF8Encoding(true)); b = LaufBericht.Lade(o); KeyValuePair<string, double>? vs = b.HoechsterVerschleiss();
            Ist(vs != null && vs.Value.Key == "SSD Zwei" && vs.Value.Value == 12 && b.SmartGiltFuer == "SSD Eins", "SMART gilt vor dem Windows-Zähler: " + (vs == null ? "leer" : vs.Value.Key + " " + vs.Value.Value) + ", " + b.SmartGiltFuer);
            System.IO.File.WriteAllText(System.IO.Path.Combine(o, "Diagnosebericht.txt"), platte, new System.Text.UTF8Encoding(true)); vs = LaufBericht.Lade(o).HoechsterVerschleiss(); Ist(vs != null && vs.Value.Value == 100, "ohne SMART-Daten gilt Windows");
            Ist(!LaufBericht.Lade(null).Systemstart.Da && LaufBericht.Lade(null).Akkus.Count == 0 && LaufBericht.Lade(null).HoechsterVerschleiss() == null, "ohne Bericht keine Werte");
        }
        finally { System.IO.Directory.Delete(o, true); }
    }

    // ab v4.20: alle Ansichten des Vergleichs, Basis, Entfernen, Hinzufügen und feste Farben
    static void VergleichAnsichten()
    {
        string d = NeuerDatenordner();
        try
        {
            SchreibeEnergieLauf(d, "2026-11-10 14:20", "", ",\"GpuW\":12"); SchreibeBericht(d, "2026-11-10 14:20", "txt"); SchreibeLauf(d, "2026-11-08 09:00", false, true); SchreibeBericht(d, "2026-11-08 09:00", "txt"); SchreibeLauf(d, "2026-10-21 17:36", false, false);
            string db = System.IO.Path.Combine(d, "Datenbank"), pc = System.Environment.MachineName; foreach (string f in System.IO.Directory.GetFiles(db, "*20261108*.json")) System.IO.File.WriteAllText(f, System.IO.File.ReadAllText(f).Replace("32433", "16216"));
            using (DiagGui g = NeueOberflaeche(d, null))
            {
                System.Collections.Generic.List<DbEntry> l = new System.Collections.Generic.List<DbEntry>(); foreach (string x in new string[] { "2026-11-10 14:20", "2026-11-08 09:00", "2026-10-21 17:36" }) l.Add(Lauf(g, x)); g.ZeigeVergleich(l);
                for (int a = 0; a < 5; a++) foreach (int breite in new int[] { 620, 1100, 1600 }) { g.vglReiter.Waehle(a); g.vglFlaeche.Width = breite; Ist(Gemalt(g.vglFlaeche).Trim().Length > 0, "Ansicht " + a + " bei " + breite); }
                g.vglReiter.Waehle(DiagGui.VGL_MESSWERTE); string t = Gemalt(g.vglFlaeche); Ist(t.Contains("Alle Kerne") && t.Contains("\u221250,0 %") && t.Contains("76 °C") && t.Contains("n/v"), "Messwerte mit Abstand zur Basis, Lücken benannt: " + t);
                Ist(g.vglFlaeche.Klicke("Nur Unterschiede") && !Gemalt(g.vglFlaeche).Contains("Ein Kern"), "nur Unterschiede ab 10 %"); g.vglFlaeche.Klicke("Alle Messwerte");
                g.vglReiter.Waehle(DiagGui.VGL_SENSOREN); Gemalt(g.vglFlaeche); Ist(g.vglFlaeche.Kurven.Count >= 2 && g.vglFlaeche.Kurven[0].Reihen.Count == 2, "Kurven beider Läufe in einem Diagramm: " + g.vglFlaeche.Kurven.Count); Color c0 = g.vglFlaeche.Kurven[0].Reihen[1].Farbe;
                g.VglBasis(1); Ist(g.vglLaeufe[0].Datum == "2026-11-08 09:00" && g.lblVglMeta.Text.Contains("100 %"), "neue Basis"); g.vglReiter.Waehle(DiagGui.VGL_SENSOREN); Gemalt(g.vglFlaeche); Ist(g.vglFlaeche.Kurven[0].Reihen[0].Farbe == c0, "der Lauf behält seine Farbe");
                g.vglReiter.Waehle(DiagGui.VGL_BEFUNDE); t = Gemalt(g.vglFlaeche); Ist(t.Contains("XMP inaktiv") && !t.Contains("Schnellstart ist aktiv") && t.Contains("Ohne gespeicherte Befunde"), "Befunde ohne Hinweise: " + t); Ist(g.vglFlaeche.Klicke("Mit Hinweisen") && Gemalt(g.vglFlaeche).Contains("Schnellstart ist aktiv"), "mit Hinweisen");
                g.vglReiter.Waehle(DiagGui.VGL_HARDWARE); Ist(Gemalt(g.vglFlaeche).Contains("Ryzen 5 7600X"), "Hardware");
                g.VglEntfernen(2); g.VglEntfernen(1); g.VglEntfernen(0); Ist(g.vglLaeufe.Count == 1, "der letzte Lauf bleibt"); g.VglDazu(Lauf(g, "2026-11-10 14:20")); g.VglDazu(Lauf(g, "2026-11-10 14:20")); Ist(g.vglLaeufe.Count == 2, "hinzugefügt, nicht doppelt"); using (ContextMenu m = g.VergleichMenue()) Ist(m.MenuItems.Count >= 1, "Menü zum Hinzufügen");
            }
            System.Collections.Generic.List<double> raster = new System.Collections.Generic.List<double>(); for (int i = 0; i <= 20; i += 2) raster.Add(i); BerichtVerlauf v = new BerichtVerlauf(); v.T.AddRange(new double[] { 100, 103, 118 }); v.Spalten["CpuTemp"] = new System.Collections.Generic.List<double>(new double[] { 40, 50, 60 });
            System.Collections.Generic.List<double> r = DiagGui.AufRaster(v, "CpuTemp", raster); Ist(r[0] == 40 && r[1] == 50 && double.IsNaN(r[5]) && r[9] == 60, "Raster ab Beginn der Messung, Lücken über 4 s bleiben offen");
        }
        finally { Raeume(d); }
    }

    // ab v4.19: Dialog Weitergeben nennt nur, was es für den Lauf gibt
    static void LaufWeitergeben()
    {
        string d = NeuerDatenordner();
        try
        {
            SchreibeLauf(d, "2026-11-10 14:20", true, true); string o = SchreibeBericht(d, "2026-11-10 14:20", "txt");
            using (DiagGui g = NeueOberflaeche(d, null))
            {
                g.ZeigeLetztesErgebnis(); System.Collections.Generic.List<DiagGui.WeitergabeArt> w = g.Weitergaben();
                Ist(w.Count == 4 && w[0].Da && w[0].Datei.Length == 0 && w[0].Erzeuge().StartsWith("<!DOCTYPE html>") && w[1].Da && w[2].Da && w[3].Da, "ohne HTML-Datei entsteht der Bericht auf Knopfdruck");
                foreach (DiagGui.WeitergabeArt a in w) Ist(a.Vorschlag.IndexOfAny(System.IO.Path.GetInvalidFileNameChars()) < 0 && a.Vorschlag.Length > 4, "Dateiname: " + a.Vorschlag);
                using (Form f = g.BaueWeitergeben())
                {
                    Leinwand l = null; foreach (Control c in f.Controls) if (c is Leinwand) l = (Leinwand)c;
                    Ist(l != null && !l.HatFeld("gibt es nicht") && !Gemalt(l).Contains("nicht vorhanden"), "alle vier Arten vorhanden");
                    foreach (Control c in f.Controls) if (c is Button) Ist(c.Bottom <= f.ClientSize.Height && c.Top >= l.Bottom && g.tip.GetToolTip(c).Length > 0, "Knopf liegt frei und hat einen Hinweis: " + c.Text);
                }
                System.IO.File.WriteAllText(System.IO.Path.Combine(o, "Diagnosebericht.html"), "<html></html>"); g.ReloadDb(); g.ZeigeLetztesErgebnis(); Ist(g.Weitergaben()[0].Datei.EndsWith("Diagnosebericht.html"), "vorhandener HTML-Bericht geht vor");
                SchreibeBericht(d, "2026-11-10 14:20", "lauf"); g.ReloadDb(); g.ZeigeLetztesErgebnis(); w = g.Weitergaben(); Ist(w[2].Vorschlag == "Lauf_20261110_1420.txt" && w[2].Datei.EndsWith(w[2].Vorschlag), "Laufdatei: " + w[2].Vorschlag);
                System.IO.Directory.Delete(o, true); g.ReloadDb(); g.ZeigeLetztesErgebnis(); w = g.Weitergaben(); Ist(!w[0].Da && !w[1].Da && !w[2].Da, "ohne Berichtsordner fehlen die Fassungen"); using (Form f = g.BaueWeitergeben()) foreach (Control c in f.Controls) if (c is Leinwand) Ist(Gemalt((Leinwand)c).Contains("nicht vorhanden"), "fehlende Art benannt");
            }
        }
        finally { Raeume(d); }
    }

    // ab v4.19: Vorabversion steht in Titelzeile und Kopfzeile, sonst nirgends ein Kennzeichen
    static void VorabKennzeichen()
    {
        string d = NeuerDatenordner(); bool alt = DiagGui.Vorab;
        try
        {
            DiagGui.Vorab = true; using (DiagGui g = NeueOberflaeche(d, null)) Ist(g.Text.EndsWith("4.10 Vorabversion") && g.badgeVorab != null && g.badgeVorab.Text == "Vorabversion 4.10" && g.tip.GetToolTip(g.badgeVorab).Length > 0, "Kennzeichen: " + g.Text);
            DiagGui.Vorab = false; using (DiagGui g = NeueOberflaeche(d, null)) Ist(g.Text.EndsWith("4.10") && g.badgeVorab == null, "voller Release ohne Kennzeichen: " + g.Text);
        }
        finally { DiagGui.Vorab = alt; Raeume(d); }
    }

    // Aufruf mit -Verbrauch: Ergebnis des Modells je Zeile aus Verbrauch.csv für den Vergleich in Sensoren.Tests.ps1
    static int RechneVerbrauch()
    {
        string[] z = System.IO.File.ReadAllLines(System.IO.Path.Combine(System.IO.Path.Combine(System.IO.Path.Combine(System.IO.Path.Combine(root, "tests"), "Daten"), "Oberflaeche"), "Verbrauch.csv"));
        for (int i = 1; i < z.Length; i++) { VerbrauchStufe v = VerbrauchFall(z[i].Split(';')); System.Console.WriteLine(System.String.Format(System.Globalization.CultureInfo.InvariantCulture, "VERBRAUCH|{0}|{1}|{2}|{3}", i, v.DC, v.AC, v.Eta)); } return 0;
    }

    // Aufruf mit -Referenz <Projektordner>: Prozent je Messwert und je Gruppe aus Referenz.csv für den Vergleich mit PowerShell
    static int RechneReferenz()
    {
        System.Globalization.CultureInfo inv = System.Globalization.CultureInfo.InvariantCulture; DbEntry e = new DbEntry(); Referenz r = new Referenz();
        string[] z = System.IO.File.ReadAllLines(System.IO.Path.Combine(System.IO.Path.Combine(System.IO.Path.Combine(System.IO.Path.Combine(root, "tests"), "Daten"), "Oberflaeche"), "Referenz.csv"));
        for (int i = 1; i < z.Length; i++) { string[] s = z[i].Split(';'); e.Werte[s[0]] = double.Parse(s[1], inv); if (s[2].Length > 0) r.Werte[s[0]] = double.Parse(s[2], inv); }
        foreach (System.Collections.Generic.KeyValuePair<string, double> w in e.Werte) { double p = r.Prozent(w.Key, w.Value); System.Console.WriteLine("WERT;" + w.Key + ";" + (double.IsNaN(p) ? "" : p.ToString(inv))); }
        foreach (System.Collections.Generic.KeyValuePair<string, double> g in r.Gruppen(e)) System.Console.WriteLine("GRUPPE;" + g.Key + ";" + g.Value.ToString(inv)); return 0;
    }

    // ab v4.21: Referenz auf der Ergebnisseite wählen, festlegen und aufheben
    static void ErgebnisReferenz()
    {
        string d = NeuerDatenordner();
        try
        {
            SchreibeLauf(d, "2026-11-08 09:00", true, true); SchreibeLauf(d, "2026-11-10 14:20", true, true); SchreibeBericht(d, "2026-11-10 14:20", "txt");
            string db = System.IO.Path.Combine(d, "Datenbank"), refDatei = System.IO.Path.Combine(d, "Referenz.json"), archiv = System.IO.Path.Combine(System.IO.Path.Combine(d, "Archiv"), "Referenz");
            foreach (string f in System.IO.Directory.GetFiles(db, "*20261108*.json")) System.IO.File.WriteAllText(f, System.IO.File.ReadAllText(f).Replace("32433", "16216.5").Replace("3086", "1543"));
            string alt;
            using (DiagGui g = NeueOberflaeche(d, null))
            {
                // breit genug, damit der Knopf neben der Geräteliste den Namen der Referenz nennt; schmaler steht dort nur "Referenz"
                g.Size = new Size(UI.S(1750), UI.S(900)); g.ZeigeLetztesErgebnis(); DbEntry frueher = Lauf(g, "2026-11-08 09:00");
                Ist(g.refWahl == DiagGui.REF_LAUF && g.erg.Pct["CPU"] == 103 && g.btnErgRef.Text.Contains("Referenz: Median Desktop-PCs"), "Vorgabe: Referenz der Messung: " + g.btnErgRef.Text);
                using (ContextMenu m = g.ReferenzMenue())
                {
                    Ist(m.MenuItems.Count == 11 && m.MenuItems[0].Checked && m.MenuItems[0].Text.Contains("Median Desktop-PCs"), "Menü: " + m.MenuItems.Count);
                    Ist(!m.MenuItems[1].Enabled && !m.MenuItems[2].Enabled && m.MenuItems[6].MenuItems.Count == 1 && m.MenuItems[8].Enabled && !m.MenuItems[9].Enabled, "nur wählbar, was es gibt");
                    m.MenuItems[6].MenuItems[0].PerformClick();
                }
                Ist(g.refWahl == frueher.Path && g.erg.Pct["CPU"] == 200 && g.erg.Pct["RAM"] == 100 && g.erg.Pct["GPU"] == 100, "anderer Lauf als Referenz: CPU " + g.erg.Pct["CPU"]);
                string t = Ansicht(g, g.erg.Eintrag, 2); Ist(t.Contains("200 %"), "Messwerte rechnen mit: " + t); string name; Ist(g.GruppenGegen(g.erg.Eintrag, out name)["CPU"] == 200, "Datenbank und Seite Benchmark zeigen dasselbe");
                g.SetzeReferenz(DiagGui.REF_LAUF); Ist(g.erg.Pct["CPU"] == 103 && g.erg.Pct["GPU"] == 237, "zurück zur Referenz der Messung");
                Ist(g.SpeichereReferenz(frueher) == "" && System.IO.File.Exists(refDatei) && !System.IO.Directory.Exists(archiv) && g.refWahl == DiagGui.REF_GESPEICHERT && g.erg.Pct["CPU"] == 200, "eigene Referenz festgelegt und gewählt");
                alt = System.IO.File.ReadAllText(refDatei); Ist(g.SpeichereReferenz(Lauf(g, "2026-11-10 14:20")) == "" && g.erg.Pct["CPU"] == 100, "neue Referenz gilt sofort");
                string[] a = System.IO.Directory.GetFiles(archiv); Ist(a.Length == 1 && System.IO.File.ReadAllText(a[0]) == alt, "die bisherige Referenz liegt unverändert im Archiv");
            }
            using (DiagGui g = NeueOberflaeche(d, null))
            {
                g.ZeigeLetztesErgebnis(); Ist(g.refWahl == DiagGui.REF_GESPEICHERT && g.erg.Pct["CPU"] == 100, "Wahl gilt nach dem Neustart");
                Ist(g.EntferneReferenz() == "" && !System.IO.File.Exists(refDatei) && System.IO.Directory.GetFiles(archiv).Length == 2, "aufgehoben, Datei im Archiv");
                Ist(g.erg.Pct["CPU"] == 103 && g.erg.RefName.StartsWith("Median Desktop-PCs"), "ohne gespeicherte Referenz gilt die der Messung");
                g.SetzeReferenz("C:\\gibt\\es\\nicht.json"); Ist(g.erg.Pct["CPU"] == 103, "gelöschter Lauf als Referenz: die der Messung");
            }
        }
        finally { Raeume(d); }
    }

    // ab v4.26: Von einem älteren Lauf führt der Weg zurück, im Diagramm, über den Miniverlauf und mit dem Knopf Zurück. Bis v4.25
    // endeten beide Diagramme beim gezeigten Lauf; beim ältesten blieb nichts mehr anzuklicken.
    static bool KlickeSaeule(DiagGui g, string tag) { Gemalt(g.ergFlaeche); foreach (Leinwand.Feld f in g.ergFlaeche.Felder) if (f.Klick != null && f.Name.StartsWith("Säule ") && f.Tipp.Contains("vom " + tag)) { f.Klick(); return true; } return false; }
    static void ErgebnisRueckweg()
    {
        Ist(DiagGui.SaeulenAb(3, 6, 0) == 0 && DiagGui.SaeulenAb(8, 6, 7) == 2 && DiagGui.SaeulenAb(8, 6, 2) == 2 && DiagGui.SaeulenAb(8, 6, -1) == 2 && DiagGui.SaeulenAb(8, 6, 0) == 0, "Ausschnitt nahe am Ende");
        Ist(DiagGui.SaeulenAb(20, 6, 10) == 7 && DiagGui.SaeulenAb(20, 6, 1) == 0 && DiagGui.SaeulenAb(20, 6, 13) == 10, "gezeigter Lauf in der Mitte");
        string d = NeuerDatenordner();
        try
        {
            string[] tage = new string[] { "2026-11-01 10:00", "2026-11-02 10:00", "2026-11-03 10:00", "2026-11-04 10:00", "2026-11-05 10:00", "2026-11-06 10:00", "2026-11-07 10:00", "2026-11-08 10:00", "2026-11-09 10:00" };
            foreach (string t in tage) SchreibeLauf(d, t, true, true);
            using (DiagGui g = NeueOberflaeche(d, null))
            {
                g.ZeigeLetztesErgebnis(); Ist(!g.ErgSoll(g.btnErgZurueck), "zu Beginn kein Rückweg");
                g.ergReiter.Waehle(2); g.ergFlaeche.Klicke("Messwert CPU|ST"); Ist(Gemalt(g.ergFlaeche).Contains("In den letzten"), "Säulen der letzten Läufe");
                Ist(KlickeSaeule(g, "06.11.") && g.erg.Datum == "2026-11-06 10:00" && g.ergReiter.Wahl == 2, "Klick auf eine Säule zeigt den Lauf: " + g.erg.Datum);
                string s = Gemalt(g.ergFlaeche); string felder = ""; foreach (Leinwand.Feld f in g.ergFlaeche.Felder) felder += f.Name + " (" + f.Tipp + "), ";
                Ist(g.ErgSoll(g.btnErgZurueck) && g.tip.GetToolTip(g.btnErgZurueck).Contains("09.11."), "Knopf Zurück nennt das Ziel: " + g.tip.GetToolTip(g.btnErgZurueck));
                Ist(KlickeSaeule(g, "09.11.") && g.erg.Datum == "2026-11-09 10:00", "neuere Säulen bleiben anklickbar: " + felder);
                // der älteste Lauf: Säulen und Miniverlauf bleiben, der Miniverlauf öffnet den Verlauf
                g.ZeigeLauf(Lauf(g, tage[0]), 2); s = Gemalt(g.ergFlaeche); Ist(s.Contains("von 9 Prüfungen") && KlickeSaeule(g, "02.11."), "ältester Lauf zeigt neuere Säulen: " + s);
                s = Ansicht(g, Lauf(g, tage[0]), 0); Ist(s.Contains("9 Prüfungen seit") && g.ergFlaeche.Klicke("Miniverlauf") && g.ergReiter.Wahl == 5, "Miniverlauf auch beim ältesten Lauf: " + s);
                // Rückweg Station für Station, mit der Ansicht; entfernte Läufe werden übersprungen
                g.ZeigeLetztesErgebnis(); g.ergReiter.Waehle(5); g.ZeigeLauf(Lauf(g, tage[3]), 0); g.ZeigeLauf(Lauf(g, tage[1]), 1);
                System.IO.File.Delete(Lauf(g, tage[3]).Path); g.ReloadDb();
                g.btnErgZurueck.PerformClick(); if (g.erg.Datum != tage[8]) g.ErgZurueck();
                Ist(g.erg.Datum == tage[8] && g.ergReiter.Wahl == 5 && !g.ErgSoll(g.btnErgZurueck), "zurück zum letzten Lauf in die Ansicht Verlauf, danach kein Ziel mehr: " + g.erg.Datum + ", " + g.ergReiter.Wahl);
                // derselbe Lauf noch einmal: keine Station
                g.ZeigeLauf(Lauf(g, tage[8]), 2); Ist(!g.ErgSoll(g.btnErgZurueck), "derselbe Lauf ist kein Schritt");
                // aus dem Vergleich geöffnet: zurück zum Vergleich
                g.ZeigeVergleich(new List<DbEntry>(new DbEntry[] { Lauf(g, tage[8]), Lauf(g, tage[0]) })); Ist(g.curPage == g.vergleichPage, "Vergleich offen");
                g.ZeigeLauf(Lauf(g, tage[0]), 0); Ist(g.curPage == g.ergebnisPage && g.tip.GetToolTip(g.btnErgZurueck).Contains("Vergleich"), "Ziel Vergleich: " + g.tip.GetToolTip(g.btnErgZurueck));
                g.ErgZurueck(); Ist(g.curPage == g.vergleichPage && g.vglLaeufe.Count == 2, "zurück im Vergleich");
                g.ZeigeLetztesErgebnis(); Ist(!g.ErgSoll(g.btnErgZurueck), "Eintrag Ergebnisse beginnt neu"); g.ErgZurueck(); Ist(g.erg.Datum == tage[8], "ohne Ziel ohne Wirkung");
                g.ZeigeLauf(Lauf(g, tage[0]), 0); Ist(g.btnErgZurueck.Right <= g.lblDashTitle.Left && g.lblDashTitle.Right <= g.btnErgLauf.Left + 2, "Kopf: Zurück, Titel, Auswahl ohne Überdeckung: " + g.btnErgZurueck.Bounds + g.lblDashTitle.Bounds + g.btnErgLauf.Bounds);
                Ist(g.lblDashMeta.Width >= UI.S(150) && g.lblDashMeta.Bottom <= g.ergReiter.Top && (g.lblDashMeta.Left >= g.btnErgLauf.Right || g.lblDashMeta.Top >= g.btnErgLauf.Bottom), "Angabe zum Gerät lesbar: " + g.lblDashMeta.Bounds);
            }
        }
        finally { Raeume(d); }
        // Befunde mit altem und neuem Wortlaut gelten als derselbe Befund, ihre Auswertung versteht beide
        string a = BefundHilfe.Schluessel("Leistung", "CPU Mehrkern: 23 % schlechter als bei früheren Läufen auf diesem PC (1)."), b = BefundHilfe.Schluessel("Leistung", "CPU Mehrkern: 19 % schlechter als bei früheren Prüfungen auf diesem PC (2).");
        Ist(a == b, "Schlüssel alt und neu: " + a + " / " + b);
        Ist(BefundHilfe.Schluessel("Absturz", "Letzter Lauf endete während \"X\" um 01.11.: Grund") == BefundHilfe.Schluessel("Absturz", "Letzte Prüfung endete während \"X\" um 02.11.: Grund"), "Absturz alt und neu");
        foreach (string w in new string[] { "Läufen", "Prüfungen" }) { string n; double p; Ist(BefundHilfe.Rueckstand("CPU Mehrkern: 23 % schlechter als bei früheren " + w + " auf diesem PC (1).", out n, out p) && n == "CPU Mehrkern" && p == 23, "Rückstand gelesen: " + w); Ist(BefundHilfe.Erklaere("WARNUNG", "Leistung", "Datenträger Muster SSD (C:) 4K zufällig QD1: 22 % schlechter als bei früheren " + w + " auf diesem PC (1).").Titel == "4K zufällig QD1: 22 % langsamer als früher", "Überschrift: " + w); }
    }

    // ab v4.21: Ein Klick auf einen Messwert zeigt Rang und Verlauf dieses Werts
    static void ErgebnisMesswertwahl()
    {
        string d = NeuerDatenordner();
        try
        {
            SchreibeLauf(d, "2026-11-10 14:20", true, true); SchreibeBericht(d, "2026-11-10 14:20", "txt");
            using (DiagGui g = NeueOberflaeche(d, null))
            {
                Ansicht(g, Lauf(g, "2026-11-10 14:20"), 2); Ist(g.ergFlaeche.Klicke("Messwert CPU|ST") && g.ergMess == "CPU|ST" && Gemalt(g.ergFlaeche).Contains("3.086"), "Messwert gewählt: " + g.ergMess);
                string t = Gemalt(g.ergFlaeche); Ist(t.Contains("Rechenleistung eines einzelnen Kerns") && t.Contains("Unter allen Geräten") && t.Contains("Diese Prüfung"), "Zeile klappt Erläuterung, Rang und Verlauf auf: " + t);
                // ab v4.25: ein zweiter Klick klappt zu, ein Klick auf eine andere Zeile öffnet diese
                Ist(g.ergFlaeche.Klicke("Messwert CPU|ST") && !Gemalt(g.ergFlaeche).Contains("Unter allen Geräten"), "zweiter Klick klappt zu");
                Ist(g.ergFlaeche.Klicke("Messwert CPU|MT") && Gemalt(g.ergFlaeche).Contains("Rechenleistung aller Kerne"), "andere Zeile öffnen");
                Ist(g.ergFlaeche.Klicke("Komponente Laufwerke") && Gemalt(g.ergFlaeche).Contains("Lesen großer, zusammenhängender Dateien"), "Laufwerk: die erste Zeile ist offen");
                g.ergFlaeche.Klicke("Komponente CPU"); foreach (int b in new int[] { 520, 900, 1500 }) { g.ergFlaeche.Width = b; Ist(Gemalt(g.ergFlaeche).Contains("32.433"), "Breite " + b); }
                foreach (string k in new string[] { "CPU", "RAM", "GPU", "Laufwerke" }) foreach (BerichtMesswert m in g.WerteFuer(k)) { string n = m.Messung; foreach (string[] a in DiagGui.diskArten) if (a[0] == m.Art) n = a[3]; Ist(DiagGui.MessText(n).Length > 0, "Erläuterung fehlt: " + m.Messung); }
            }
        }
        finally { Raeume(d); }
    }

    // ab v4.25: Belegt der Lasttest eine Überhitzung, stehen die passenden Befunde darunter; Laufwerke bleiben für sich
    static void BefundBuendel()
    {
        System.Collections.Generic.List<BefundInfo> l = new System.Collections.Generic.List<BefundInfo>();
        string[][] z = new string[][] {
            new string[] { "WARNUNG", "Leistung", "CPU Mehrkern: 23 % schlechter als bei früheren Läufen auf diesem PC (32.775 Punkte statt Median 42.579,5 Punkte)." },
            new string[] { "WARNUNG", "Lasttest", "Thermische Drosselung belegt: Der CPU-Takt fällt unter Dauerlast um 44 % (Ø 1.657 auf 921 MHz), während die CPU-Temperatur 36 % der Zeit an der Grenze liegt (max 100 °C, Grenze 100 °C)." },
            new string[] { "WARNUNG", "Leistung", "Datenträger Muster SSD (C:) 4K zufällig QD1: 22 % schlechter als bei früheren Läufen auf diesem PC (14.124 IOPS statt Median 18.037,0 IOPS)." },
            new string[] { "WARNUNG", "Leistung", "GPU Rendertest (Prozessorgrafik): 26 % schlechter als bei früheren Läufen auf diesem PC (17 Bilder/s statt Median 23,1 Bilder/s)." },
            new string[] { "WARNUNG", "Leistung", "GPU Rendertest (Grafikkarte): 12 % schlechter als bei früheren Läufen auf diesem PC (80 Bilder/s statt Median 91,0 Bilder/s)." },
            new string[] { "INFO", "Lasttest", "Muster (Grafikkarte): Die Bilder/s fielen unter Dauerlast um 50 % (erste gegen letzte Minute). Hinweis auf thermische Drosselung oder eine Leistungsgrenze der Grafik." } };
        foreach (string[] s in z) l.Add(BefundHilfe.Erklaere(s[0], s[1], s[2])); BefundHilfe.Buendle(l);
        Ist(l[1].Folgen.Count == 3 && l[0].Kopf == l[1] && l[3].Kopf == l[1] && l[5].Kopf == l[1], "CPU, Prozessorgrafik und Bildrate unter Last gehören dazu: " + l[1].Folgen.Count);
        Ist(l[2].Titel == "4K zufällig QD1: 22 % langsamer als früher" && l[2].Rest == z[2][2], "Laufwerk: Überschrift nennt die Messung: " + l[2].Titel);
        Ist(l[2].Kopf == null && l[4].Kopf == null, "Laufwerk und eigenständige Grafikkarte bleiben für sich"); Ist(l[1].Titel == "Überhitzung: Takt fällt unter Last um 44 %" && l[1].Rest == z[1][2], "Überschrift: " + l[1].Titel);
        string name; double p; Ist(BefundHilfe.Rueckstand(z[0][2], out name, out p) && name == "CPU Mehrkern" && p == 23, "Rückstand gelesen: " + name + " " + p);
        BefundInfo ohne = BefundHilfe.Erklaere(z[0][0], z[0][1], z[0][2]); System.Collections.Generic.List<BefundInfo> nur = new System.Collections.Generic.List<BefundInfo>(); nur.Add(ohne); BefundHilfe.Buendle(nur); Ist(ohne.Kopf == null, "ohne belegte Drosselung kein Bündel");

        string d = NeuerDatenordner();
        try
        {
            SchreibeLauf(d, "2026-11-10 14:20", true, true); string o = SchreibeBericht(d, "2026-11-10 14:20", "txt"), f = System.IO.Path.Combine(o, "Diagnosebericht.txt"), t = System.IO.File.ReadAllText(f, System.Text.Encoding.UTF8), marke = "  [WARNUNG ] RAM", neu = "";
            foreach (string[] s in z) neu += "  [" + s[0].PadRight(8) + "] " + s[1].PadRight(14) + s[2] + "\r\n"; Ist(t.Contains(marke), "Testbericht"); System.IO.File.WriteAllText(f, t.Insert(t.IndexOf(marke, System.StringComparison.Ordinal), neu), new System.Text.UTF8Encoding(true));
            using (DiagGui g = NeueOberflaeche(d, null))
            {
                DbEntry e = Lauf(g, "2026-11-10 14:20"); t = Ansicht(g, e, 0); Ist(t.Contains("3 weitere Befunde passen dazu") && !t.Contains("CPU Mehrkern: 23"), "Übersicht nennt das Bündel einmal: " + t);
                t = Ansicht(g, e, DiagGui.ANS_BEFUNDE); int k = g.erg.Infos.FindIndex(delegate(BefundInfo b) { return b.Folgen.Count > 0; }), folge = g.erg.Infos.IndexOf(g.erg.Infos[k].Folgen[0]);
                Ist(k >= 0 && !g.ergBuendelAuf && !g.ergFlaeche.HatFeld("Befund " + folge) && g.ergFlaeche.HatFeld("Bündel"), "zunächst zugeklappt");
                Ist(g.ergFlaeche.Klicke("Bündel") && g.ergFlaeche.Klicke("Befund " + folge) && g.ergBefund == folge, "aufgeklappt und gewählt"); t = Gemalt(g.ergFlaeche); Ist(t.Contains("Passt zu: Überhitzung"), "Befund nennt seinen Kopf: " + t);
                Ist(g.ergFlaeche.Klicke("Bündel") && g.ergBefund == k && !g.ergBuendelAuf, "Zuklappen wählt den Kopf"); t = Gemalt(g.ergFlaeche); Ist(t.Contains("Nach der Reinigung den Benchmark wiederholen"), "Kopf zeigt alle zugehörigen Werte");
                Ist(g.ergFlaeche.Klicke("Folge " + folge) && g.ergBefund == folge && g.ergBuendelAuf, "Sprung aus der Karte klappt auf");
                int hinweise = 0, gesehen = 0; foreach (BefundInfo b in g.erg.Infos) if (b.Stufe == "INFO") hinweise++; Ist(g.ergFlaeche.Klicke("Filter Hinweise"), "Filter"); Gemalt(g.ergFlaeche); foreach (Leinwand.Feld x in g.ergFlaeche.Felder) if (x.Name.StartsWith("Befund ")) gesehen++;
                Ist(gesehen == hinweise, "gefiltert fehlt kein Hinweis: " + gesehen + " von " + hinweise); foreach (int b in new int[] { 620, 1000, 1600 }) { g.ergFlaeche.Width = b; Gemalt(g.ergFlaeche); }
            }
        }
        finally { Raeume(d); }
    }

    // ab v4.25: Die Kurven zeigen, was gerade lief; gleichzeitige Teile des Lasttests stehen untereinander
    static void SensorAbschnitte()
    {
        string d = NeuerDatenordner();
        try
        {
            SchreibeLauf(d, "2026-11-10 14:20", true, true); string o = SchreibeBericht(d, "2026-11-10 14:20", "txt");
            using (DiagGui g = NeueOberflaeche(d, null))
            {
                string t = Ansicht(g, Lauf(g, "2026-11-10 14:20"), 3); System.Collections.Generic.List<KurvenAbschnitt> a = g.AbschnitteVon(g.erg.Bericht.VerlaufBenchmark, false);
                Ist(a.Count == 2 && a[0].Name == "Prozessor" && a[1].Gruppe == "RAM" && a[0].Bis == a[1].Von && a[0].Tipp.Contains("höchstens 68 °C"), "Benchmark: zwei Teile nacheinander, " + a.Count + " " + (a.Count > 0 ? a[0].Tipp : ""));
                g.ergFlaeche.Klicke("Benchmark"); Ist(Gemalt(g.ergFlaeche).Contains("Arbeitsspeicher"), "Namen über der Kurve");
                BerichtVerlauf v = new BerichtVerlauf(); for (int i = 0; i <= 40; i++) { v.T.Add(i * 5); v.Teil.Add(""); }
                BerichtAbschnitt b = g.erg.Bericht.Abschnitt("Lasttest"); if (b == null) { b = new BerichtAbschnitt(); b.Titel = "Lasttest"; g.erg.Bericht.Abschnitte.Add(b); }
                b.Rohtext = "  Prozessor      : 00:02:03, 20 Threads\r\n  Grafik         : 00:01:00, Karte\r\n  Grafik         : 00:01:30, Prozessorgrafik\r\n"; a = g.AbschnitteVon(v, true);
                Ist(a.Count == 3 && a[0].Bis == 123 && a[1].Bis == 90 && a[2].Name == "Abkühlung" && a[2].Von == 123 && a[2].Bis == 200, "Lasttest: gemessene Dauer je Teil, danach Abkühlung: " + a.Count);
                Ist(Diagramm.AbschnittHoehe(a) > Diagramm.AbschnittHoehe(g.AbschnitteVon(g.erg.Bericht.VerlaufBenchmark, false)), "gleichzeitige Teile in eigenen Zeilen");
                b.Rohtext = ""; Ist(g.AbschnitteVon(v, true).Count == 0, "ohne Angaben im Bericht keine Abschnitte");
                v = LaufBericht.LiesVerlauf("\"T\";\"CpuW\";\"GpuW\"\r\n\"0\";\"0\";\"0\"\r\n\"2\";\"0\";\"35\"\r\n"); Ist(double.IsNaN(v.Max("CpuW")) && v.Max("GpuW") == 35, "Prozessorleistung 0 W gilt als nicht gemessen: " + v.Max("CpuW"));
            }
        }
        finally { Raeume(d); }
    }

    // ab v4.25: Liste der Details in Gruppen; jeder Abschnitt, den das Skript schreibt, hat eine
    static void DetailGruppen()
    {
        string[][] soll = new string[][] { new string[] { "Steckbrief", "0" }, new string[] { "Prozessor", "1" }, new string[] { "Grafik und Monitore", "1" }, new string[] { "System und Betriebssystem", "2" }, new string[] { "Sicherheit, TPM, Secure Boot, BitLocker", "2" }, new string[] { "Benchmark: Grafik", "3" }, new string[] { "Test: Netzwerk", "3" }, new string[] { "Windows-Speicherdiagnose (frühere Ergebnisse)", "3" }, new string[] { "Ereignisprotokolle (letzte 14 Tage)", "4" }, new string[] { "Rückstandskontrolle", "5" }, new string[] { "Etwas Neues", "6" } };
        foreach (string[] s in soll) Ist(DiagGui.DetailGruppe(s[0]) == int.Parse(s[1]), s[0] + ": " + DiagGui.detailGruppen[DiagGui.DetailGruppe(s[0])]);
        foreach (string f in System.IO.Directory.GetFiles(System.IO.Path.Combine(root, "src"), "*.ps1", System.IO.SearchOption.AllDirectories))
            foreach (System.Text.RegularExpressions.Match m in System.Text.RegularExpressions.Regex.Matches(System.IO.File.ReadAllText(f), @"(?m)^\s*(?:[^#\r\n]*[;{]\s*)?Section '([^']+)'")) Ist(DiagGui.DetailGruppe(m.Groups[1].Value) < 6, "Abschnitt ohne Gruppe: " + m.Groups[1].Value);
        string d = NeuerDatenordner();
        try
        {
            SchreibeLauf(d, "2026-11-10 14:20", true, true); SchreibeBericht(d, "2026-11-10 14:20", "txt");
            using (DiagGui g = NeueOberflaeche(d, null))
            {
                string t = Ansicht(g, Lauf(g, "2026-11-10 14:20"), DiagGui.ANS_DETAILS); int a = t.IndexOf("Überblick"), b = t.IndexOf("Hardware"); Ist(a >= 0 && b > a, "Überschriften der Gruppen: " + t);
                int zahl = 0; foreach (Leinwand.Feld f in g.ergFlaeche.Felder) if (f.Name.StartsWith("Abschnitt ")) zahl++; Ist(zahl == g.DetailAnzahl, "jeder Abschnitt steht genau einmal in der Liste: " + zahl + " von " + g.DetailAnzahl);
            }
        }
        finally { Raeume(d); }
    }

    static void ErsetzeBericht(string ordner, string anhang)
    {
        string f = System.IO.Path.Combine(ordner, "Diagnosebericht.txt"); string t = System.IO.File.ReadAllText(f, System.Text.Encoding.UTF8).TrimEnd(), kopf = anhang.Substring(0, anhang.IndexOf("---", System.StringComparison.Ordinal) < 0 ? 0 : anhang.IndexOf("---", System.StringComparison.Ordinal));
        // Gibt es den Abschnitt schon, kommt der neue Block an seinen Anfang
        int i = kopf.Length > 0 ? t.IndexOf(kopf, System.StringComparison.Ordinal) : -1; System.IO.File.WriteAllText(f, i >= 0 ? t.Substring(0, i) + anhang + "\r\n" + t.Substring(i + kopf.Length) : t + "\r\n\r\n" + anhang, new System.Text.UTF8Encoding(true));
    }

    // ab v4.21: aufgeschlüsselte Startzeit auf der Übersicht und als Seite der Details, Steckbrief
    static void ErgebnisSystemstart()
    {
        string d = NeuerDatenordner(), s = new string('=', 100);
        try
        {
            SchreibeLauf(d, "2026-11-10 14:20", true, true); SchreibeLauf(d, "2026-11-08 09:00", true, true); SchreibeLauf(d, "2026-11-07 09:00", true, true); SchreibeBericht(d, "2026-11-07 09:00", "txt");
            string kopf = s + "\r\n  SYSTEM UND BETRIEBSSYSTEM\r\n" + s + "\r\n--- System-Startzeit ---------------------------------------------------------------------------------\r\n";
            ErsetzeBericht(SchreibeBericht(d, "2026-11-10 14:20", "txt"), kopf + "Gesamte Startzeit     : 34,7 s bis Bereitschaft (Windows: 23,6 s, Kernel: 9,1 s, Desktop: 14,5 s, BIOS: 11,1 s)\r\nAutostart-Verzögerer  : 2 Anwendung(en) >= 1,0 s\r\n    Steam.exe: 60,2 s\r\n    MsMpEng.exe: 55,7 s (längster von 2 Starts)\r\n");
            ErsetzeBericht(SchreibeBericht(d, "2026-11-08 09:00", "txt"), kopf + "Gesamte Startzeit     : 1.034,7 s bis Bereitschaft (Windows: 23,6 s, Kernel: 9,1 s, Desktop: 14,5 s, BIOS: 1.011,1 s)\r\n");
            using (DiagGui g = NeueOberflaeche(d, null))
            {
                DbEntry e = Lauf(g, "2026-11-10 14:20"); string t = Ansicht(g, e, 0);
                Ist(t.Contains("Systemstart in 34,7 s") && t.Contains("BIOS 11,1 s (32 %)") && t.Contains("Autostart und Dienste 14,5 s (42 %)") && t.Contains("Desktop sichtbar nach 20,2 s"), "Übersicht mit Phasen: " + t);
                Ist(g.ergFlaeche.Klicke("Systemstart") && g.ergAbschnitt == g.DetailIndex("Systemstart"), "Verweis zu den Details"); t = Gemalt(g.ergFlaeche);
                Ist(t.Contains("Alles geladen nach") && t.Contains("Programme mit langem Start") && t.Contains("längster von 2 Starts") && t.Contains("Selbsttest der Hardware"), "Details: " + t);
                g.ergAbschnitt = -1; t = Ansicht(g, e, DiagGui.ANS_DETAILS); Ist(g.ergAbschnitt == g.DetailIndex("Steckbrief") && t.Contains("Steckbrief") && t.Contains("Diagnose + Benchmark"), "Steckbrief zuerst: " + t);
                for (int i = 0; i < g.DetailAnzahl; i++) { g.ergAbschnitt = i; Ist(Gemalt(g.ergFlaeche).Length > 0, "Abschnitt " + i); }
                t = Ansicht(g, Lauf(g, "2026-11-08 09:00"), 0); Ist(t.Contains("ungewöhnlich lang"), "Hinweis auf offenes BIOS-Menü: " + t);
                t = Ansicht(g, Lauf(g, "2026-11-07 09:00"), 0); Ist(!t.Contains("Systemstart in") && g.DetailIndex("Systemstart") == -1, "ohne Messung keine Karte");
            }
        }
        finally { Raeume(d); }
    }

    // ab v4.21: Dauer, Hardwarefehler, Drosselung und Abkühlung unter den Komponenten
    static void ErgebnisLasttest()
    {
        string d = NeuerDatenordner(), s = new string('=', 100);
        try
        {
            SchreibeLauf(d, "2026-11-10 14:20", true, true); string o = SchreibeBericht(d, "2026-11-10 14:20", "txt");
            ErsetzeBericht(o, s + "\r\n  LASTTEST (CPU 2 MIN.)\r\n" + s + "\r\nGesamtdauer: 00:02:01, WHEA-Ereignisse: 0\r\n\r\nKomponente Status Ergebnis\r\n---------- ------ --------\r\nCPU        OK     4 Threads, 0 Rechenfehler\r\n\r\n  Prozessor       : 00:02:01, 4 Threads, 0 Rechenfehler\r\n\r\nDrosselnachweis:\r\n  Ergebnis: kein veränderlicher Taktwert verfügbar\r\nAbkühlung: 33 s nach Lastende 31 °C, 26 K unter dem Höchstwert\r\n");
            using (DiagGui g = NeueOberflaeche(d, null))
            {
                string t = Ansicht(g, Lauf(g, "2026-11-10 14:20"), 3); if (!t.Contains("Ergebnis des Lasttests")) { g.ergFlaeche.Klicke("Lasttest"); t = Gemalt(g.ergFlaeche); }
                Ist(t.Contains("Ergebnis des Lasttests") && t.Contains("2:01") && t.Contains("keine Hardwarefehler") && t.Contains("Kein veränderlicher Taktwert") && t.Contains("26 K unter dem Höchstwert"), "Lasttest: " + t);
            }
        }
        finally { Raeume(d); }
    }

    static void BefundeVerweis()
    {
        Ist(DiagGui.BefundVerweis("BIOS prüfen: https://www.example.com/support/x570.") == "https://www.example.com/support/x570", "Adresse ohne Satzpunkt");
        Ist(DiagGui.BefundVerweis("siehe (http://example.com/a?b=1)") == "http://example.com/a?b=1", "Adresse in Klammern");
        foreach (string x in new string[] { "", "ohne Adresse", "file:///C:/Windows/notepad.exe", "ms-settings:about", "https://" }) Ist(DiagGui.BefundVerweis(x) == "", "kein Verweis: " + x);
    }

    // Aufruf mit -LiesBericht <Ordner>: Kennzahlen eines echten Berichts für die Gesamtläufe (tests/Lauf.Tests.ps1)
    static int LiesBericht(string ordner)
    {
        LaufBericht b = LaufBericht.Lade(ordner); System.Console.WriteLine("Version=" + b.Version + ";Dauer=" + b.Dauer + ";Befunde=" + b.Befunde.Count + ";Gezaehlt=" + (b.NK + b.NW + b.NI) + ";Abschnitte=" + b.Abschnitte.Count + ";Zeiten=" + b.Zeiten.Count +
            ";Messwerte=" + b.Messwerte.Count + ";Lasttest=" + b.VerlaufLasttest.Anzahl + ";Tests=" + b.Tests.Count); return 0;
    }

    static void ErgebnisDatenbank()
    {
        string d = NeuerDatenordner();
        try
        {
            using (DiagGui g = NeueOberflaeche(d, null))
            {
                SchreibeLauf(d, "2026-11-10 14:20", true, true);
                g.ReloadDb(); g.ZeigeLetztesErgebnis();
                Ist(g.erg.HatVergleich && g.erg.Pct.Count == 3 && g.erg.Pct["CPU"] == 103 && g.erg.Pct["GPU"] == 237 && g.erg.Pct["RAM"] == 174, "Prozent je Gruppe wie gespeichert");
                Ist(g.erg.RefName == "Median Desktop-PCs (7 Systeme)", "Name der Referenz: " + g.erg.RefName);
                Ist(g.erg.NK == 1 && g.erg.NW == 1 && g.erg.NI == 2 && g.erg.Befunde.Count == 4 && g.erg.Befunde[0][0] == "KRITISCH" && g.erg.Befunde[1][1] == "RAM" && g.erg.Wichtig == 2, "Befunde: kritisch zuerst, Hinweise am Ende");
                string t = Gemalt(g.ergFlaeche);
                Ist(t.Contains("103 %") && t.Contains("SMART-Gesamtstatus FAILED") && t.Contains("XMP inaktiv"), "Übersicht zeigt Prozent und wichtige Befunde");
                Ist(g.ergReiter.Alle[1].Zahl == "2" && g.ergReiter.Alle[1].Stufe == "crit", "Reiter Befunde nennt die wichtigen: " + g.ergReiter.Alle[1].Zahl);
                Ist(System.Math.Abs(g.erg.Ganz - (2 * 103 + 2 * 237 + 174) / 5.0) < 0.01, "Prozent insgesamt gewichtet wie die Punktzahl: " + g.erg.Ganz);
                Ist(g.resultDashboard.Height >= g.ergFlaeche.Bottom && g.ergFlaeche.Top >= g.ergReiter.Bottom, "Kopf, Reiter und Fläche untereinander");

                // Lauf vor 4.08: Befunde gespeichert, Vergleich nicht
                SchreibeLauf(d, "2026-11-11 08:00", false, true);
                g.ReloadDb();
                Ist(!g.erg.HatVergleich && g.erg.Pct.Count == 0 && double.IsNaN(g.erg.Ganz), "ohne Feld Vergleich keine Prozentwerte");
                Ist(!Gemalt(g.ergFlaeche).Contains("103 %") && g.erg.Befunde.Count == 4, "keine Prozentzahl eines anderen Laufs, Befunde bleiben");

                // Eintrag ohne Befunde (Import): nichts erfinden
                SchreibeLauf(d, "2026-11-12 08:00", false, false);
                g.ReloadDb();
                Ist(g.erg.NK < 0 && g.erg.Befunde.Count == 0 && g.ergReiter.Alle[1].Zahl == "", "ohne Befunde");
                Ist(Gemalt(g.ergFlaeche).Contains("nicht gespeichert"), "Übersicht nennt das Fehlen");
            }
            // Lesen der Datenbank selbst: alte Einträge bleiben vollständig, neue Felder sind optional
            SchreibeLauf(d, "2026-11-09 08:00", true, true);
            System.Collections.Generic.List<DbEntry> l = DbEntry.Load(System.IO.Path.Combine(d, "Datenbank"));
            Ist(l.Count == 4, "vier Einträge");
            int mit = 0; foreach (DbEntry e in l) { Ist(e.HasBench && e.Get("CPU|MT") == 32433, "Werte gelesen"); if (e.HatVergleich) mit++; else Ist(e.GruppenPct.Count == 0 && e.RefName == "", "ohne Feld leer"); }
            Ist(mit == 2, "zwei Einträge mit Vergleich: " + mit);
            foreach (string f in System.IO.Directory.GetFiles(System.IO.Path.Combine(root, "tests/Daten/Datenbank".Replace('/', System.IO.Path.DirectorySeparatorChar)), "*.json"))
            {
                string ziel = System.IO.Path.Combine(System.IO.Path.Combine(d, "Datenbank"), System.IO.Path.GetFileName(f)); System.IO.File.Copy(f, ziel, true);
            }
            l = DbEntry.Load(System.IO.Path.Combine(d, "Datenbank"));
            Ist(l.Count == 7, "Einträge im Format 1 und 2 nebeneinander: " + l.Count);
            foreach (DbEntry e in l) if (System.IO.Path.GetFileName(e.Path).StartsWith("TORRENT_20260930")) Ist(!e.HatVergleich && e.NW >= 0 && e.BefundListe.Count > 0, "Eintrag im Format 1: Befunde gelesen, kein Vergleich");
        }
        finally { Raeume(d); }
    }

    // ab v4.09: Seite System-Umzug im Muster der Seite Benchmark. Zeilen mit Schaltern je Bibliothek und Bereich, der Kopf
    // nennt die Anzahl; die Bereiche unter Profile und WLAN stehen nur bei eingeschalteter Zeile. Ohne Schnell-Scan nennt
    // die Seite keine Größe.
    static void UmzugSeite()
    {
        string d = NeuerDatenordner();
        try
        {
            using (DiagGui g = NeueOberflaeche(d, null))
            {
                Ist(g.umzugLibRows.Length == 6 && g.umzugSysRows.Length == 4, "sechs Bibliotheken, vier Bereiche");
                foreach (SettingRow r in g.umzugLibRows) Ist(r.Icon.Length > 0 && r.Title.Length > 0 && r.Description.Length > 0, "Zeile mit Symbol, Titel, Beschreibung: " + r.Title);
                foreach (SettingRow r in g.umzugSysRows) Ist(r.Icon.Length > 0 && r.Title.Length > 0 && r.Description.Length > 0, "Zeile mit Symbol, Titel, Beschreibung: " + r.Title);
                Ist(g.umzugLibRows[0].Checked && !g.umzugLibRows[2].Checked && g.umzugLibRows[5].Checked, "Downloads zunächst aus");
                Ist(g.umzugSysRows[0].Checked && g.umzugSysRows[1].Checked && !g.umzugSysRows[2].Checked && g.umzugSysRows[3].Checked, "Profile zunächst aus");
                Ist(g.umzugSeite.Anzahl.Text == "8 von 10 Bereichen", g.umzugSeite.Anzahl.Text);
                Ist(g.umzugSeite.Dauer.Text == "Größe nach dem Schnell-Scan" && g.lblUmzugGroesse.Text == "Gesamtgröße: nach dem Schnell-Scan", "ohne Scan keine Größe: " + g.lblUmzugGroesse.Text);
                Ist(g.lblUmzugPlatz.Text.Length > 0 && !g.lblUmzugPlatz.Text.Contains("usreichend"), "ohne Scan kein Urteil zum Platz: " + g.lblUmzugPlatz.Text);
                Ist(!g.subUmzugProfileOffen && g.subUmzugWlanOffen, "Bereich unter WLAN offen, unter Profile zu");
                g.umzugSysRows[3].Toggle.UserToggle();
                Ist(!g.subUmzugWlanOffen && g.umzugSeite.Anzahl.Text == "7 von 10 Bereichen", "WLAN aus: Bereich zu, " + g.umzugSeite.Anzahl.Text);
                g.umzugSysRows[2].Toggle.UserToggle(); g.umzugLibRows[2].Toggle.UserToggle();
                Ist(g.subUmzugProfileOffen && g.umzugSeite.Anzahl.Text == "9 von 10 Bereichen", "Profile und Downloads an: " + g.umzugSeite.Anzahl.Text);
                Ist(g.karteUmzugZusatz != null && HatText(g.karteUmzugZusatz.Karte, "Schnell-Scan"), "Karte Zusatzordner nennt den Schnell-Scan");
                // Farbschema wechseln: Die Seite rechnet neu, ohne Fehler und mit gleichem Stand
                g.umzugRechne();
                Ist(g.umzugSeite.Anzahl.Text == "9 von 10 Bereichen", "nach erneutem Rechnen gleich");
                g.ShowPage(8);
                Ist(g.umzugSeite.Breite > 0 && g.umzugSeite.Spalten.Width == g.umzugSeite.Breite, "Seite auf Seitenbreite geordnet");
            }
        }
        finally { Raeume(d); }
    }

    // Zeile zum freien Platz: "ausreichend" nur mit gemessenem Umfang und gemessenem freiem Platz. Bis v4.08 stand bei
    // einem Netzlaufwerk fest "100,0 GB (Ausreichend)" und ohne Zielmedium "0,0 GB (Ausreichend)".
    // ab v4.18 (Idee 23): Der Schnell-Scan läuft im Hintergrund. Der Klick kehrt sofort zurück, die Hintergrundarbeit sperrt
    // Lauf und Sicherung, ein zweiter Klick bricht ab, ein vollständiger Scan füllt Profile und Zusatzordner.
    static bool WarteBis(Func<bool> bedingung, int ms)
    {
        System.Diagnostics.Stopwatch sw = System.Diagnostics.Stopwatch.StartNew();
        while (!bedingung() && sw.ElapsedMilliseconds < ms) { Application.DoEvents(); System.Threading.Thread.Sleep(10); }
        return bedingung();
    }

    // Klick ohne sichtbare Seite (PerformClick wirkt nur bei sichtbaren Knöpfen)
    static void Klick(Button b)
    {
        typeof(Button).GetMethod("OnClick", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic).Invoke(b, new object[] { EventArgs.Empty });
    }

    // Auswahlzeile (LaufwerkZeile) mit dem Ordner als Tag oder dem Titel
    static bool HatZeile(Control c, string pfad)
    {
        if (c is LaufwerkZeile && (pfad.Equals(c.Tag as string) || pfad == c.AccessibleName)) return true;
        foreach (Control k in c.Controls) if (HatZeile(k, pfad)) return true;
        return false;
    }

    static void UmzugScanHintergrund()
    {
        string d = NeuerDatenordner();
        string zusatz = System.IO.Path.Combine(d, "Projekte");
        System.IO.Directory.CreateDirectory(zusatz);
        System.Threading.ManualResetEvent frei = new System.Threading.ManualResetEvent(false);
        try
        {
            DiagGui.UmzugScanVorgabe = delegate(Func<bool> abbruch) {
                // wartet, bis der Test ihn freigibt oder abbricht
                while (!abbruch() && !frei.WaitOne(10)) { }
                DiagGui.UmzugScanErgebnis r = new DiagGui.UmzugScanErgebnis();
                r.LibPfad = new string[] { d, "", "", "", "", "" };
                r.LibGroesse = new long[] { 3 * 1048576L, 0, 0, 0, 0, 0 };
                r.Browser.Add("Mozilla Firefox");
                r.ZusatzPfad.Add(zusatz); r.ZusatzGroesse.Add(2 * 1048576L);
                return r;
            };
            using (DiagGui g = NeueOberflaeche(d, null))
            {
                IntPtr griff = g.Handle; // BeginInvoke braucht das Fenster
                string knopf = g.btnUmzugScan.Text;
                Klick(g.btnUmzugScan);
                Ist(g.hintergrund != null && g.hintergrund.Beschreibung.Contains("Schnell-Scan"), "Scan belegt die Hintergrundarbeit");
                Ist(g.btnUmzugScan.Text == "Scan abbrechen" && g.btnUmzugScan.Enabled, "Knopf bricht ab: " + g.btnUmzugScan.Text);
                Ist(g.HintergrundSperre("Die Prüfung").Contains("Schnell-Scan"), "Lauf wartet auf den Scan");
                Ist(g.tip.GetToolTip(g.btnUmzugScan).Contains("Bricht"), "Hinweis am Abbruchknopf");
                Klick(g.btnUmzugScan);
                Ist(WarteBis(delegate { return g.hintergrund == null; }, 5000), "Abbruch beendet die Hintergrundarbeit");
                Ist(g.lblUmzugScanInfo.Text.Contains("abgebrochen") && g.btnUmzugScan.Text == knopf && g.btnUmzugScan.Enabled, "abgebrochen, Knopf wieder Schnell-Scan: " + g.lblUmzugScanInfo.Text);
                Ist(!HatZeile(g.karteUmzugZusatz.Karte, zusatz) && !g.lblUmzugGroesse.Text.Contains("rund"), "abgebrochener Scan übernimmt nichts");

                frei.Set();
                Klick(g.btnUmzugScan);
                Ist(WarteBis(delegate { return g.hintergrund == null; }, 5000), "Scan endet");
                Ist(g.lblUmzugScanInfo.Text.StartsWith("\u2713 Scan abgeschlossen: 2 "), "Ergebnis übernommen: " + g.lblUmzugScanInfo.Text);
                Ist(HatZeile(g.karteUmzugZusatz.Karte, zusatz), "Zusatzordner aus dem Scan");
                Ist(HatZeile(g.subUmzugProfile.Inhalt, "Webbrowser"), "Profilzeile aus dem Scan");
                Ist(g.lblUmzugGroesse.Text.StartsWith("Gesamtgr\u00F6\u00DFe: rund"), "Größe nach dem Scan: " + g.lblUmzugGroesse.Text);
            }
        }
        finally { DiagGui.UmzugScanVorgabe = null; frei.Set(); Raeume(d); }
    }

    static void UmzugPlatz()
    {
        int st; long gb = 1073741824L;
        Ist(DiagGui.UmzugPlatzText("", "", 0, 5 * gb, true, out st) == "Kein Zielmedium gewählt" && st == 3, "ohne Ziel");
        string n = DiagGui.UmzugPlatzText("\\\\nas\\sicherung", "Netzwerk", 0, 5 * gb, true, out st);
        Ist(n.Contains("nicht geprüft") && !n.Contains("GB") && st == 0, "Netzlaufwerk ohne erfundenen Platz: " + n);
        string u = DiagGui.UmzugPlatzText("\\\\server\\ordner", "", 0, 5 * gb, true, out st);
        Ist(u.Contains("nicht lesbar") && st == 0, "Freigabe ohne lesbares Laufwerk: " + u);
        string ok = DiagGui.UmzugPlatzText("E:\\", "exFAT", 29 * gb, 5 * gb, true, out st);
        Ist(ok == "Frei auf dem Ziel: 29,0 GB, ausreichend" && st == 1, "genug Platz: " + ok);
        string eng = DiagGui.UmzugPlatzText("E:\\", "exFAT", 3 * gb, 5 * gb, true, out st);
        Ist(eng == "Frei auf dem Ziel: 3,0 GB, nicht ausreichend" && st == 2, "zu wenig Platz: " + eng);
        string vor = DiagGui.UmzugPlatzText("E:\\", "exFAT", 29 * gb, 30 * 1048576L, false, out st);
        Ist(vor == "Frei auf dem Ziel: 29,0 GB" && st == 0, "vor dem Scan ohne Urteil: " + vor);
        string vorEng = DiagGui.UmzugPlatzText("E:\\", "exFAT", gb / 100, 30 * 1048576L, false, out st);
        Ist(vorEng.EndsWith("nicht ausreichend") && st == 2, "zu wenig Platz schon für die geschätzten Bereiche: " + vorEng);
    }

    // Kopf der Modulseiten: Anzahl und Dauer stehen rechtsbündig, auch wenn der Text kürzer wird (bis v4.08 blieb dann
    // rechts eine Lücke, weil sich die Lage nach der noch nicht angepassten Größe eines Felds richtete)
    static void ModulseiteKopf()
    {
        string d = NeuerDatenordner();
        try
        {
            using (DiagGui g = NeueOberflaeche(d, null))
            {
                DiagGui.ModulSeite m = g.umzugSeite;
                m.Ordne(1000);
                Ist(m.Anzahl.Left + m.Anzahl.GetPreferredSize(Size.Empty).Width == 1000 && m.Dauer.Left + m.Dauer.GetPreferredSize(Size.Empty).Width == 1000, "rechtsbündig bei 1000");
                int vorher = m.Dauer.Left;
                m.Dauer.Text = "rund 2 GB";
                Ist(m.Dauer.Left > vorher && m.Dauer.Left + m.Dauer.GetPreferredSize(Size.Empty).Width == 1000, "kürzerer Text rückt nach rechts: " + m.Dauer.Left);
                Ist(m.Dauer.Top >= m.Anzahl.Top + m.Anzahl.GetPreferredSize(Size.Empty).Height, "Dauer steht unter der Anzahl");
                Ist(m.Kopf.Height >= m.Dauer.Top + m.Dauer.GetPreferredSize(Size.Empty).Height, "Kopf so hoch wie beide Zeilen");
            }
        }
        finally { Raeume(d); }
    }

    // Selbst gezeichnete Liste (ab v4.10): Maße, Markierung, Ereignisse, Höhe ohne eigenen Bildlauf
    static void ListeZeilen()
    {
        ZeilenListe l = new ZeilenListe(); l.Size = new Size(600, 200); l.ZeilenHoehe = 30;
        l.Spalten.Add(new ListenSpalte("Name", 0, false, 0)); l.Spalten.Add(new ListenSpalte("Wert", 100, true, 7));
        for (int i = 0; i < 20; i++) { ListenZeile z = new ListenZeile(); z.Tag = i; z.Haken = 0; z.Aufklappbar = i == 0; l.Zeilen.Add(z); }
        l.Aktualisiere();
        Ist(l.InhaltHoehe == 600 && l.KopfHoehe > 0, "Inhalt 20 Zeilen: " + l.InhaltHoehe);
        Rectangle r = new Rectangle(0, 0, 580, 30);
        Rectangle c1 = l.Zelle(1, r), c0 = l.Zelle(0, r);
        Ist(c1.Width == 100 && c1.Right <= 580 && c0.Right == c1.X && c0.X == 0, "Spalte 1 rechts, Spalte 0 nimmt den Rest: " + c0 + " " + c1);
        l.Rollen = 100000;
        Ist(l.Rollen == l.InhaltHoehe - (200 - l.KopfHoehe - 2), "Bildlauf endet am Inhalt: " + l.Rollen);
        int haken = 0, auf = 0, mark = 0;
        l.HakenGeklickt += delegate(ListenZeile z) { haken++; }; l.AufklappGeklickt += delegate(ListenZeile z) { auf++; }; l.MarkierungGeaendert += delegate { mark++; };
        l.Zeilen[3].Gesperrt = true;
        l.LoeseHaken(l.Zeilen[2]); l.LoeseHaken(l.Zeilen[3]); l.LoeseAufklappen(l.Zeilen[0]); l.LoeseAufklappen(l.Zeilen[1]);
        Ist(haken == 1 && auf == 1, "gesperrtes Kästchen und Zeile ohne Pfeil melden nichts: " + haken + "/" + auf);
        l.Markiere(l.Zeilen[5], true);
        Ist(mark == 1 && l.Markiert.Count == 1 && l.Fokus == l.Zeilen[5], "Markierung");
        l.Zeilen.RemoveAt(5); l.Aktualisiere();
        Ist(l.Markiert.Count == 0 && l.Fokus == null, "entfernte Zeile ist nicht mehr markiert");
        ZeilenListe a = new ZeilenListe(); a.AutoHoehe = true; a.Rahmen = false; a.ZeilenHoehe = 26;
        for (int i = 0; i < 7; i++) a.Zeilen.Add(new ListenZeile());
        a.Aktualisiere();
        Ist(a.Height == 7 * 26, "Höhe folgt dem Inhalt: " + a.Height);
        KennzahlZeile k = new KennzahlZeile(new string[] { "A", "B" }, new string[] { "W", "W" }, new Color[] { Color.Red, Color.Blue });
        Ist(k.Wert(0) == "" && k.Anzahl == 2, "Kennzahl beginnt ohne Wert");
        k.Setze(1, "42", "Min 1"); Ist(k.Wert(1) == "42" && k.Unter(1) == "Min 1", "Kennzahl gesetzt");
        k.Leere(); Ist(k.Wert(1) == "", "Kennzahl geleert");
    }

    static ChangeEntry Aend(string datei, string pc, string lauf, int id, string schritt, string titel, string art, string status)
    {
        ChangeEntry c = new ChangeEntry(); c.FilePath = datei; c.Computer = pc; c.Lauf = lauf; c.Id = id; c.Zeit = lauf; c.Schritt = schritt; c.Titel = titel; c.Art = art; c.Status = status;
        c.Modul = "Optimierung"; c.Risiko = "Aendern"; c.Ziel = "HKLM:\\Ziel" + id; c.Vorher = "1"; c.Nachher = "0";
        return c;
    }

    // Bündelung des Änderungsprotokolls nach Lauf und Maßnahme und die Regeln des Aufräumens (wie Move-ChangeArchiv)
    static void AenderungenBuendelung()
    {
        string pc = System.Environment.MachineName;
        System.Collections.Generic.List<ChangeEntry> e = new System.Collections.Generic.List<ChangeEntry>();
        e.Add(Aend("a.json", pc, "2026-11-10 14:31:00", 2, "Telemetrie", "Diagnosedaten auf das Minimum", "Registry", "aktiv"));
        e.Add(Aend("a.json", pc, "2026-11-10 14:31:00", 1, "Telemetrie", "Diagnosedaten auf das Minimum", "Registry", "aktiv"));
        e.Add(Aend("a.json", pc, "2026-11-10 14:31:00", 3, "Dienste", "Dienste auf manuell", "Dienststart", "aktiv"));
        e.Add(Aend("a.json", pc, "2026-11-10 14:31:00", 4, "Dienste", "Dienste auf manuell", "Dienststart", "rückgängig"));
        e.Add(Aend("a.json", pc, "2026-11-10 14:31:00", 5, "Punkt", "Wiederherstellungspunkt", "Wiederherstellungspunkt", "nur Hinweis"));
        e.Add(Aend("b.json", pc, "2026-09-01 10:00:00", 1, "X", "Alt", "Registry", "rückgängig"));
        e.Add(Aend("c.json", "ANDERER-PC", "2026-11-12 09:00:00", 1, "X", "Fremd", "Registry", "aktiv"));
        System.Collections.Generic.List<string[]> dateien = new System.Collections.Generic.List<string[]>();
        dateien.Add(new string[] { "leer.json", pc, "2026-08-01 08:00:00" });
        System.Collections.Generic.List<ChangeLauf> l = ChangeLauf.Gruppiere(e, dateien);
        Ist(l.Count == 4 && l[0].FilePath == "c.json" && l[1].FilePath == "a.json" && l[3].FilePath == "leer.json", "vier Läufe, neueste zuerst: " + l.Count + " " + l[0].FilePath);
        ChangeLauf a = l[1];
        Ist(a.Massnahmen.Count == 3 && a.Massnahmen[0].Eintraege.Count == 2 && a.Massnahmen[0].Eintraege[0].Id == 1, "Maßnahmen in der Reihenfolge des Laufs");
        Ist(a.Massnahmen[0].Umfang == "2 Registry-Werte" && a.Massnahmen[1].Umfang == "2 Dienste" && a.Massnahmen[2].Umfang == "HKLM:\\Ziel5", "Umfang: " + a.Massnahmen[0].Umfang + " / " + a.Massnahmen[2].Umfang);
        Ist(a.Massnahmen[0].StatusText == "aktiv" && a.Massnahmen[1].StatusText == "1 von 2 aktiv" && a.Massnahmen[1].Gemischt, "Status der Maßnahme: " + a.Massnahmen[1].StatusText);
        Ist(a.Aktiv == 3 && a.StatusText.StartsWith("3 aktiv") && a.DieserPc && !l[0].DieserPc && a.Module == "Optimierung", "Lauf: " + a.StatusText);
        System.DateTime jetzt = new System.DateTime(2026, 11, 15);
        System.Collections.Generic.List<ChangeLauf> erl = ChangeLauf.Aufzuraeumen(l, true, 30, false, jetzt);
        Ist(erl.Count == 2 && erl.Contains(l[2]) && erl.Contains(l[3]), "erledigt und älter als 30 Tage: der alte und der leere Lauf, " + erl.Count);
        Ist(ChangeLauf.Aufzuraeumen(l, true, 90, false, jetzt).Count == 1, "älter als 90 Tage nur der leere Lauf");
        System.Collections.Generic.List<ChangeLauf> and = ChangeLauf.Aufzuraeumen(l, false, 0, true, jetzt);
        Ist(and.Count == 1 && and[0] == l[0], "andere PCs auch mit aktiven Einträgen");
        Ist(!ChangeLauf.Aufzuraeumen(l, true, 0, true, jetzt).Contains(a), "aktive Änderungen dieses PCs bleiben immer");
        Ist(DiagGui.ChgAufraeumArg(true, 30, true) == "Erledigt:30;Andere" && DiagGui.ChgAufraeumArg(false, 0, true) == "Andere" && DiagGui.ChgAufraeumArg(false, 0, false) == "", "Argument für den Arbeitsprozess");
    }

    static void SchreibeAenderungen(string d, string pc, string datei, string lauf, int massnahmen, int je, string status)
    {
        string dir = System.IO.Path.Combine(System.IO.Path.Combine(d, "Änderungen"), pc);
        System.IO.Directory.CreateDirectory(dir);
        System.Text.StringBuilder b = new System.Text.StringBuilder();
        b.Append("{\"Format\":\"Minibench-Aenderungen/1\",\"Computer\":\"").Append(pc).Append("\",\"GeraetId\":\"").Append(pc == System.Environment.MachineName ? "G-test" : "G-" + pc).Append("\",\"Version\":\"4.10\",\"Lauf\":\"").Append(lauf).Append("\",\"Eintraege\":[");
        int id = 0;
        for (int m = 0; m < massnahmen; m++)
            for (int k = 0; k < je; k++)
            {
                id++; if (id > 1) b.Append(",");
                b.Append("{\"Id\":").Append(id).Append(",\"Zeit\":\"").Append(lauf).Append("\",\"Modul\":\"Optimierung\",\"Schritt\":\"S").Append(m).Append("\",\"Titel\":\"Maßnahme ").Append(m + 1)
                    .Append("\",\"Risiko\":\"Aendern\",\"Art\":\"Registry\",\"Ziel\":\"HKLM:\\\\Test\\\\W").Append(id).Append("\",\"Vorher\":\"1\",\"Nachher\":\"0\",\"Gegenbefehl\":\"x\",\"Status\":\"").Append(status).Append("\",\"Ergebnis\":\"\"}");
            }
        b.Append("]}");
        System.IO.File.WriteAllText(System.IO.Path.Combine(dir, datei), b.ToString(), new System.Text.UTF8Encoding(false));
    }

    static int Zaehle(ZeilenListe l, string art) { int n = 0; foreach (ListenZeile z in l.Zeilen) if (z.Art == art) n++; return n; }
    static DiagGui.ChgZeile ChgErste(DiagGui g, string art) { foreach (ListenZeile z in g.lvChg.Zeilen) if (z.Art == art) return (DiagGui.ChgZeile)z; return null; }

    // Seite Änderungen (ab v4.10): zuerst nur dieser PC, gebündelt; Einträge erst beim Aufklappen; dreiwertige Haken; Band;
    // andere PCs nur zur Ansicht; Aufbau auch mit über tausend Einträgen ohne Wartezeit
    static void AenderungenSeite()
    {
        string d = NeuerDatenordner(); string pc = System.Environment.MachineName;
        try
        {
            SchreibeAenderungen(d, pc, "20261110_143100.json", "2026-11-10 14:31:00", 20, 3, "aktiv");
            SchreibeAenderungen(d, pc, "20261001_100000.json", "2026-10-01 10:00:00", 2, 1, "rückgängig");
            for (int i = 0; i < 8; i++) SchreibeAenderungen(d, "FREMD" + i, "20261020_12000" + i + ".json", "2026-10-20 12:00:0" + i, 40, 4, "aktiv");
            using (DiagGui g = NeueOberflaeche(d, null))
            {
                Ist(g.changeLaeufe.Count == 10 && !g.chgAllePcs, "zehn Läufe geladen, Ansicht dieser PC");
                Ist(Zaehle(g.lvChg, "lauf") == 2 && Zaehle(g.lvChg, "andere") == 1, "zwei Läufe dieses PCs und die Zeile der anderen PCs: " + g.lvChg.Zeilen.Count);
                Ist(Zaehle(g.lvChg, "massnahme") == DiagGui.ChgMassnahmenZuerst && Zaehle(g.lvChg, "mehr") == 1 && Zaehle(g.lvChg, "eintrag") == 0, "neuester Lauf aufgeklappt mit den ersten Maßnahmen, noch ohne Einträge");
                Ist(g.chgSeite.Anzahl.Text.StartsWith("60 Änderungen") && g.chgSeite.Unter.Text.StartsWith("1.342 Einträge"), "Kopf: " + g.chgSeite.Anzahl.Text + " / " + g.chgSeite.Unter.Text);
                Ist(!g.chgSeite.BandSichtbar && !g.btnUndo.Enabled, "ohne Haken kein Band");
                DiagGui.ChgZeile m = ChgErste(g, "massnahme");
                g.ChgKlappe(m);
                Ist(Zaehle(g.lvChg, "eintrag") == 3, "Einträge entstehen beim Aufklappen der Maßnahme");
                g.ChgHakenUm(ChgErste(g, "eintrag"));
                Ist(ChgErste(g, "massnahme").Haken == 2 && ChgErste(g, "lauf").Haken == 2 && g.chgHaken.Count == 1, "ein Eintrag: Maßnahme und Lauf teilweise");
                Ist(g.chgSeite.BandSichtbar && g.btnUndo.Enabled && g.chgSeite.BandText.Text == "1 Änderung ausgewählt", "Band: " + g.chgSeite.BandText.Text);
                g.ChgHakenUm(ChgErste(g, "massnahme"));
                Ist(ChgErste(g, "massnahme").Haken == 1 && g.chgHaken.Count == 3, "Haken an der Maßnahme wählt alle ihre Einträge");
                g.ChgHakenUm(ChgErste(g, "lauf"));
                Ist(ChgErste(g, "lauf").Haken == 1 && g.chgHaken.Count == 60 && g.btnUndo.Text.StartsWith("60 "), "Haken am Lauf wählt alles Zurücknehmbare: " + g.chgHaken.Count);
                g.ChgHakenUm(ChgErste(g, "lauf"));
                Ist(g.chgHaken.Count == 0 && !g.chgSeite.BandSichtbar, "zweiter Klick hebt auf");
                DiagGui.ChgZeile mehr = ChgErste(g, "mehr");
                g.ChgVerweis(mehr);
                Ist(Zaehle(g.lvChg, "massnahme") == 20 && Zaehle(g.lvChg, "mehr") == 0, "weitere Maßnahmen anzeigen");
                DiagGui.ChgZeile alt = null; foreach (ListenZeile z in g.lvChg.Zeilen) if (z.Art == "lauf") alt = (DiagGui.ChgZeile)z;
                Ist(alt.Gesperrt && alt.Haken == 0, "Lauf ohne aktive Einträge ist gesperrt");
                g.ChgVerweis(ChgErste(g, "andere"));
                Ist(g.chgAllePcs && g.chgUmfang.Selected == 1 && Zaehle(g.lvChg, "lauf") == 10 && Zaehle(g.lvChg, "andere") == 0, "Alle PCs zeigt zehn Läufe");
                DiagGui.ChgZeile fremd = null; foreach (ListenZeile z in g.lvChg.Zeilen) { DiagGui.ChgZeile c = (DiagGui.ChgZeile)z; if (c.Art == "lauf" && !c.Lauf.DieserPc) { fremd = c; break; } }
                Ist(fremd != null && fremd.Gesperrt, "Läufe anderer PCs lassen sich nicht anhaken");
                g.ChgHakenUm(fremd);
                Ist(g.chgHaken.Count == 0, "Klick auf gesperrten Lauf ändert nichts");
                // alle Läufe aufklappen: rund 400 Zeilen aus 1.342 Einträgen, ohne spürbare Wartezeit
                foreach (ChangeLauf l in g.changeLaeufe) { g.chgOffen.Add(l.FilePath); g.chgAlles.Add(l.FilePath); }
                g.FillChangeList();
                Ist(Zaehle(g.lvChg, "massnahme") == 342 && g.chgAufbauMs < 1500, "Aufbau mit allen Maßnahmen: " + Zaehle(g.lvChg, "massnahme") + " Zeilen in " + g.chgAufbauMs + " ms");
            }
        }
        finally { Raeume(d); }
    }

    // Seite Sensoren live (ab v4.10): Schalter und Auswahllisten gleich, Werte der Liste, Kennzahlen, volle Aufzeichnung
    static void SensorenSeite()
    {
        string d = NeuerDatenordner();
        try
        {
            using (DiagGui g = NeueOberflaeche(d, null))
            {
                Ist(g.sensSeite != null && g.sensSeite.KartenLinks.Count == 2 && g.sensSeite.KartenRechts.Count == 3, "zwei Karten links, drei rechts");
                Ist(g.rowSensTreiber.Checked == (g.cmbDriver.SelectedIndex == 0) && g.rowSensBehalten.Checked == (g.cmbKeep.SelectedIndex == 1), "Schalter zeigen die Werte der Auswahllisten");
                g.rowSensTreiber.Toggle.Checked = false; g.rowSensBehalten.Toggle.Checked = true;
                Ist(g.cmbDriver.SelectedIndex == 1 && g.cmbKeep.SelectedIndex == 1, "Schalter setzen die Auswahllisten");
                g.cmbDriver.SelectedIndex = 0; g.cmbKeep.SelectedIndex = 0;
                Ist(g.rowSensTreiber.Checked && !g.rowSensBehalten.Checked, "Auswahllisten (Vorlage, Geraete.json) setzen die Schalter");
                Ist(g.sensKpi.Wert(0) == "" && g.lvSens.Zeilen.Count == 0, "ohne Messung keine Werte");
                g.HandleLiveLine("@@SENSDEF|0|Prozessor|Ryzen|Temperatur|Core|°C|LHM");
                g.HandleLiveLine("@@SENSDEF|1|Prozessor|Ryzen|Grenzwert|TjMax|°C|Hersteller");
                g.HandleLiveLine("@@SENSDEF|2|Grafik|Radeon|Temperatur|GPU Core|°C|LHM");
                g.HandleLiveLine("@@SENSVAL|0|0:61;1:95;2:48");
                g.HandleLiveLine("@@SENSVAL|2|0:66;2:47");
                g.HandleLiveLine("@@SENSBAD|2|255|außerhalb des Bereichs");
                g.HandleLiveLine("@@SENSLEAD|0|61|4200|70||||900");
                g.HandleLiveLine("@@SENSLEAD|2|66|4300|82||||950||5000");
                g.FillSensList(); g.UpdateSensStand();
                Ist(g.sensWerte.Count == 3 && g.sensGruppen.Count == 2 && g.lvSens.Zeilen.Count == 5, "zwei Gruppen mit drei Werten: " + g.lvSens.Zeilen.Count);
                Ist(g.sensWerte[0].Aktuell == "66 °C" && g.sensWerte[0].Min == "61 °C" && g.sensWerte[0].Max == "66 °C", "Aktuell, Min, Max: " + g.sensWerte[0].Aktuell + " " + g.sensWerte[0].Min);
                Ist(g.sensWerte[1].Blass && g.sensWerte[1].Art == "Grenzwert (Hersteller)" && g.sensWerte[2].Unplausibel && g.sensWerte[2].Hinweis.Contains("255"), "Grenzwert grau, verworfener Wert mit Grund");
                Ist(g.sensKpi.Wert(0) == "66" && g.sensKpi.Unter(0).StartsWith("Min 61") && g.sensKpi.Unter(1).StartsWith("höchster Kern") && g.sensKpi.Wert(3) == "", "Kennzahlen: " + g.sensKpi.Wert(0) + " / " + g.sensKpi.Unter(0) + " / GPU ohne Wert");
                Ist(g.sensKpi.Wert(5) == "950", "Lüfter: " + g.sensKpi.Wert(5));
                g.sensZu.Add(g.sensGruppen[0]); g.FillSensList();
                Ist(g.lvSens.Zeilen.Count == 3 && !g.lvSens.Zeilen[0].Offen, "zugeklappte Gruppe zeigt nur ihren Kopf");
                Ist(g.lblSensAufz.Text.StartsWith("Dauer 2 s") && g.lblSensAufz.Text.Contains("2 Messzeilen") && !g.sensVoll, "Aufzeichnung: " + g.lblSensAufz.Text);
                for (int i = 0; i < DiagGui.SensZeilenMax; i++) g.HandleLiveLine("@@SENSVAL|" + (3 + i) + "|0:60");
                g.UpdateSensStand();
                Ist(g.sensVoll && g.lblSensAufz.Text.Contains("50.000 Messzeilen"), "volle Aufzeichnung wird gemeldet: " + g.lblSensAufz.Text);
            }
        }
        finally { Raeume(d); }
    }

    // Seite Sensoren live während eines Laufs (ab v4.16, Deck-Karte 243): Seitenleiste führt hin, Werte kommen aus dem Lauf
    static void SensorenImLauf()
    {
        string d = NeuerDatenordner();
        try
        {
            using (DiagGui g = NeueOberflaeche(d, null))
            {
                g.running = true;
                g.SensorenFuerLaufVorbereiten();
                Ist(g.btnLive.Text == "Zurück zur Prüfung" && g.btnLive.Enabled && g.chartLive.WindowSec == 0, "Knopf führt zurück zum Lauf, Kurve über den ganzen Lauf");
                StringBuilder log = new StringBuilder();
                g.HandleLine("@@SENSDEF|0|CPU|Core i5-6600K|Temperatur|CPU Package|°C|LHM", log);
                g.HandleLine("@@SENSDEF|1|GPU|GeForce GTX 1060 6GB|Temperatur|GPU Core|°C|LHM", log);
                g.HandleLine("@@SENSVAL|0|0:45;1:42", log);
                g.HandleLine("@@SENSLIM|100|90|100", log);
                g.HandleLine("@@SENSLEAD|0|45|4401|58|42|2114|111|900|100", log);
                g.FillSensList();
                Ist(g.sensWerte.Count == 2 && g.sensWerte[0].Aktuell == "45 °C" && g.lvSens.Zeilen.Count == 4, "Liste aus dem Lauf: " + g.lvSens.Zeilen.Count);
                Ist(g.sensKpi.Wert(0) == "45" && g.chartLive.Count == 1 && g.chartLive.CpuLimit == 100, "Kennzahlen, Kurve und Abbruchschwelle aus dem Lauf");
                Ist(log.Length == 0, "Sensorzeilen landen nicht im Protokoll");
                g.ZeigeSensorenImLauf();
                Ist(g.laufSensorenOffen && g.curPage == g.nav.IndexOf(g.navSens), "Seitenleiste zeigt die Seite Sensoren live");
                g.ZeigeLaufansicht();
                Ist(!g.laufSensorenOffen, "zurück zur Laufansicht");
                g.running = false;
                g.SetzeSensorSeiteLauf(false);
                Ist(g.btnLive.Text == "Live-Ansicht starten" && g.sensWerte.Count == 2, "nach dem Lauf: Live-Ansicht wieder startbar, Werte des Laufs bleiben");
            }
        }
        finally { Raeume(d); }
    }

    // ab v4.16: Einstellungen über eine Zwischendatei schreiben (leere Einstellungen.json nach gezogenem Stick)
    static void EinstellungenSicherSchreiben()
    {
        string d = NeuerDatenordner();
        try
        {
            string f = System.IO.Path.Combine(d, "Einstellungen.json");
            DiagGui.SchreibeEinstellung(f, "Akzent", "Pink");
            Ist((DiagGui.LiesEinstellung(f, "Akzent") as string) == "Pink" && System.Convert.ToBoolean(DiagGui.LiesEinstellung(f, "UpdatePruefung")) == false, "Wert geschrieben, übrige Schlüssel erhalten");
            Ist(!System.IO.File.Exists(f + ".neu"), "keine Zwischendatei nach dem Austausch");
            // eine liegengebliebene Zwischendatei eines abgebrochenen Schreibens stört nicht
            System.IO.File.WriteAllText(f + ".neu", "", System.Text.Encoding.UTF8);
            DiagGui.SchreibeEinstellung(f, "Akzent", "Blau");
            Ist((DiagGui.LiesEinstellung(f, "Akzent") as string) == "Blau" && !System.IO.File.Exists(f + ".neu"), "Rest eines abgebrochenen Schreibens wird ersetzt");
            string neu = System.IO.Path.Combine(d, "Neu.json");
            DiagGui.SchreibeDateiSicher(neu, "{}", System.Text.Encoding.UTF8);
            Ist(System.IO.File.Exists(neu) && !System.IO.File.Exists(neu + ".neu"), "neue Datei ohne Zwischendatei");
        }
        finally { Raeume(d); }
    }

    static DiagGui.DbZeile DbErste(DiagGui g, bool gruppe) { foreach (ListenZeile z in g.lvDb.Zeilen) { DiagGui.DbZeile x = (DiagGui.DbZeile)z; if (x.Gruppe == gruppe) return x; } return null; }
    // n-ter Lauf unter dem Gerät (0 = neuester)
    static DiagGui.DbZeile DbLauf(DiagGui g, int n) { foreach (ListenZeile z in g.lvDb.Zeilen) { DiagGui.DbZeile x = (DiagGui.DbZeile)z; if (!x.Gruppe && n-- == 0) return x; } return null; }

    // ab v4.22: Geräteliste neben Ergebnis und Vergleich
    static void SchreibeFremd(string d, string pc, string datum, string cpu)
    {
        SchreibeLauf(d, datum, false, true); string db = System.IO.Path.Combine(d, "Datenbank"), stempel = datum.Replace("-", "").Replace(" ", "_").Replace(":", ""), ich = System.Environment.MachineName, q = System.IO.Path.Combine(db, ich + "_" + stempel + ".json");
        System.IO.File.WriteAllText(System.IO.Path.Combine(db, pc + "_" + stempel + ".json"), System.IO.File.ReadAllText(q).Replace("\"" + ich + "\"", "\"" + pc + "\"").Replace("Ryzen 5 7600X", cpu)); System.IO.File.Delete(q);
    }
    static DiagGui.DbZeile GerZeile(DiagGui g, string datum) { foreach (ListenZeile z in g.lvGer.Zeilen) { DiagGui.DbZeile x = (DiagGui.DbZeile)z; if (!x.Gruppe && x.E.Datum == datum) return x; } return null; }
    static DiagGui.DbZeile GerGeraet(DiagGui g, string name) { foreach (ListenZeile z in g.lvGer.Zeilen) { DiagGui.DbZeile x = (DiagGui.DbZeile)z; if (x.Gruppe && x.Name == name) return x; } return null; }

    static void GeraeteListe()
    {
        string d = NeuerDatenordner();
        try
        {
            SchreibeFremd(d, "FREMD", "2026-11-20 10:00", "Ryzen 9 3900X"); SchreibeFremd(d, "ALT", "2026-01-05 10:00", "Ryzen 7 2700");
            SchreibeLauf(d, "2026-11-10 14:20", true, true); SchreibeLauf(d, "2026-11-02 19:05", false, true); SchreibeLauf(d, "2026-10-21 17:36", false, false, false);
            using (DiagGui g = NeueOberflaeche(d, null))
            {
                g.Size = new Size(UI.S(1500), UI.S(900)); g.ZeigeErgebnisse(true); string ich = System.Environment.MachineName;
                Ist(g.gerStand == DiagGui.GER_DANEBEN && EigeneSichtbarkeit(g.gerLeiste) && !EigeneSichtbarkeit(g.gerStreifen) && g.gerLeiste.Parent == g.contentHost, "breites Fenster: Liste daneben, Stand " + g.gerStand);
                Ist(g.lvGer.Zeilen.Count == 3 && ((DiagGui.DbZeile)g.lvGer.Zeilen[0]).Name == ich && ((DiagGui.DbZeile)g.lvGer.Zeilen[1]).Name == "FREMD" && ((DiagGui.DbZeile)g.lvGer.Zeilen[2]).Name == "ALT", "dieser PC oben, danach nach letztem Lauf");
                Ist(g.lvGer.Markiert.Count == 1 && g.lvGer.Markiert[0] == g.lvGer.Zeilen[0] && g.lblGerAnzahl.Text.StartsWith("3") && g.lblGerAnzahl.Text.EndsWith("5 Prüfungen"), "gezeigtes Gerät markiert: " + g.lblGerAnzahl.Text);
                g.ergReiter.Waehle(2); g.lvGer.LoeseOeffnen(GerGeraet(g, "FREMD"));
                Ist(g.curPage == g.ergebnisPage && g.erg.Datum == "2026-11-20 10:00" && g.ergReiter.Wahl == 2 && g.lvGer.Markiert.Count == 1 && ((DiagGui.DbZeile)g.lvGer.Markiert[0]).Name == "FREMD", "anderes Gerät rechts, der Reiter bleibt");
                g.lvGer.LoeseAufklappen(GerGeraet(g, ich)); Ist(GerZeile(g, "2026-11-02 19:05") != null, "aufgeklappt stehen die Läufe darunter"); g.lvGer.LoeseOeffnen(GerZeile(g, "2026-11-02 19:05")); Ist(g.erg.Datum == "2026-11-02 19:05" && g.lvGer.Markiert[0] == GerZeile(g, "2026-11-02 19:05"), "älterer Lauf gezeigt und markiert");
                g.lvGer.LoeseAufklappen(GerGeraet(g, ich)); Ist(g.lvGer.Markiert.Count == 1 && g.lvGer.Markiert[0] == GerGeraet(g, ich), "zugeklappt steht die Markierung am Gerät");
                g.ZeigeLauf(Lauf(g, "2026-11-10 14:20"), -1); g.ZeigeLauf(Lauf(g, "2026-11-02 19:05"), -1); Ist(GerZeile(g, "2026-11-02 19:05") != null, "ein älterer Lauf klappt sein Gerät auf");
                Ist(GerZeile(g, "2026-10-21 17:36").Gesperrt, "ohne Messwerte kein Kästchen zum Anhaken");
                g.txtGerSuche.Text = "3900x"; Ist(g.lvGer.Zeilen.Count == 1 && ((DiagGui.DbZeile)g.lvGer.Zeilen[0]).Name == "FREMD" && g.lblGerAnzahl.Text == "1 von 3", "Suche nach Bauteil: " + g.lblGerAnzahl.Text);
                g.txtGerSuche.Text = "02.11.2026"; Ist(g.lvGer.Zeilen.Count == 2 && GerZeile(g, "2026-11-02 19:05") != null, "Suche nach Datum zeigt nur den Lauf: " + g.lvGer.Zeilen.Count); g.txtGerSuche.Text = "gibtesnicht"; Ist(g.lvGer.Zeilen.Count == 0 && g.lvGer.Leer.Contains("Suche"), "kein Treffer"); g.txtGerSuche.Text = "";
                // Aktionen beziehen sich auf die Zeile der Geräteliste, in der Tabelle auf die Tabelle
                Ist(g.DbListe == g.lvGer && g.DbMarkierte().Count == 1 && g.DbMarkierte()[0].Datum == "2026-11-02 19:05", "Aktionen gelten dem gezeigten Lauf");
                System.Collections.Generic.List<string> m = new System.Collections.Generic.List<string>(); UI.Meldungsprotokoll = m; UI.MeldungsAntwort = false;
                g.lvGer.LoeseHaken(GerZeile(g, "2026-11-10 14:20")); Ist(g.DbTaste(Keys.Delete) && m.Count == 1 && m[0].Contains("2026-11-02 19:05") && !m[0].Contains("2026-11-10"), "Entf gilt dem markierten Lauf, nicht den Haken für den Vergleich: " + (m.Count > 0 ? m[0] : "keine Frage"));
                g.HebeHakenAuf(); g.lvGer.LoeseAufklappen(GerGeraet(g, ich)); Ist(g.DbTaste(Keys.Delete) && m.Count == 1, "am Gerät entfernt Entf nichts");
                g.ShowPage(9); Ist(g.gerStand == DiagGui.GER_AUS && g.DbListe == g.lvDb && g.navErgebnis.Selected, "Tabelle ohne Liste daneben, derselbe Eintrag"); g.ZeigeErgebnisse(false); Ist(g.curPage == g.ergebnisPage && g.erg.Datum == "2026-11-02 19:05", "Einzelansicht kehrt zum gezeigten Lauf zurück");
                using (ContextMenu v = g.VerwaltenMenue()) Ist(v.MenuItems.Count >= 7, "Menü Verwalten"); using (ContextMenu k = g.DbMenue(true)) using (ContextMenu t = g.DbMenue(false)) Ist(k.MenuItems.Count < t.MenuItems.Count, "Kontextmenü der Liste ohne Sortieren");
                foreach (Control c in new Control[] { g.lvGer, g.txtGerSuche, g.btnGerTabelle, g.btnGerVerwalten, g.btnGerZu, g.btnGerVergleich, g.lnkGerAuf, g.gerStreifen, g.btnDbEinzeln }) Ist(g.tip.GetToolTip(c).Length > 0, "Hinweis fehlt: " + c.GetType().Name + " " + c.Text);
                using (Bitmap b = new Bitmap(g.lvGer.Width, 400)) g.lvGer.DrawToBitmap(b, new Rectangle(0, 0, b.Width, b.Height));
            }
        }
        finally { UI.Meldungsprotokoll = null; Raeume(d); }
    }

    // Der neueste Lauf eines Geräts hat keinen Benchmark: Die Zeile zeigt und öffnet den letzten mit Punkten
    static void GeraeteOhneBenchmark()
    {
        string d = NeuerDatenordner();
        try
        {
            SchreibeLauf(d, "2026-11-10 14:20", true, true); SchreibeLauf(d, "2026-11-12 09:00", false, true, false);
            using (DiagGui g = NeueOberflaeche(d, null))
            {
                string ich = System.Environment.MachineName; g.Size = new Size(UI.S(1500), UI.S(900)); g.ZeigeLauf(Lauf(g, "2026-11-12 09:00"), -1);
                g.lvGer.LoeseOeffnen(GerGeraet(g, ich)); Ist(g.erg.Datum == "2026-11-10 14:20", "Klick auf das Gerät zeigt den Lauf mit den Punkten der Zeile: " + g.erg.Datum);
                System.Reflection.MethodInfo auf = typeof(ContextMenu).GetMethod("OnPopup", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
                using (ContextMenu m = g.DbMenue(true))
                {
                    g.ZeigeLauf(Lauf(g, "2026-11-12 09:00"), -1); auf.Invoke(m, new object[] { EventArgs.Empty });
                    foreach (MenuItem i in m.MenuItems) if (i.Text == "Vergleichen" || i.Text.StartsWith("Als Referenz")) Ist(!i.Enabled, "ohne Benchmark gesperrt: " + i.Text);
                    g.ZeigeLauf(Lauf(g, "2026-11-10 14:20"), -1); auf.Invoke(m, new object[] { EventArgs.Empty });
                    foreach (MenuItem i in m.MenuItems) if (i.Text == "Vergleichen" || i.Text.StartsWith("Als Referenz")) Ist(i.Enabled, "mit Benchmark wählbar: " + i.Text);
                }
            }
            DbEntry last = new DbEntry(), diag = new DbEntry(); last.Module = "Lasttest"; last.Befunde = "0 / 0 / 0"; diag.Module = "Diagnose + Benchmark"; diag.Befunde = "1 / 10 / 7";
            Ist(DiagGui.DbGeraetWert(new System.Collections.Generic.List<DbEntry>(new DbEntry[] { last, diag }), 9) == diag, "Befunde des Geräts aus der letzten Diagnose");
            Ist(DiagGui.DbGeraetWert(new System.Collections.Generic.List<DbEntry>(new DbEntry[] { last }), 9) == last, "ohne Diagnose der neueste Lauf mit Befunden");
            Ist(DbEntry.CleanCpuName("AMD Ryzen 7 2700 Eight-Core Processor") == "Ryzen 7 2700" && DbEntry.CleanCpuName("Ryzen 7 2700 Eight-Core (8 Kerne, 16 Threads)") == "Ryzen 7 2700", "Kernzahl in Worten: " + DbEntry.CleanCpuName("AMD Ryzen 7 2700 Eight-Core Processor"));
        }
        finally { Raeume(d); }
    }

    // Knöpfe der Meldungen liegen bei jeder Skalierung ganz im Fenster, unter dem Text und ohne Überlappung
    static void DialogKnoepfePruefen()
    {
        float alt = UI.DpiScale;
        try
        {
            foreach (float s in new float[] { 1f, 1.5f, 2f }) foreach (string text in new string[] { "Kurz.", "Ein langer Text, der mehrere Zeilen braucht. Datenbankeintrag und Berichtsordner werden verschoben und lassen sich von dort zurückholen, bis sie jemand löscht." })
            {
                UI.DpiScale = s; Button ja = UI.Primary("Ja"), nein = UI.Secondary("Nein"), ab = UI.Secondary("Abbrechen");
                using (Form f = UI.MeldungsFenster(text, "Titel", null, UI.S(500), ab, nein, ja))
                {
                    f.CreateControl(); f.PerformLayout(); Control l = null; foreach (Control c in f.Controls) if (c is Label) l = c;
                    foreach (Button b in new Button[] { ja, nein, ab }) Ist(b.Left >= 0 && b.Right < f.ClientSize.Width && b.Bottom < f.ClientSize.Height && b.Top >= l.Bottom && b.Height == ja.Height && b.Width >= b.GetPreferredSize(Size.Empty).Width, "Knopf " + b.Text + " bei " + s + ": " + b.Bounds + " in " + f.ClientSize);
                    Ist(ja.Right < nein.Left && nein.Right < ab.Left, "Knöpfe überlappen bei " + s);
                }
            }
        }
        finally { UI.DpiScale = alt; }
    }

    // Nach dem Wechsel des Farbschemas trägt die Startseite die Farben des neuen Schemas
    static void DarstellungStartseite()
    {
        string d = NeuerDatenordner(); bool alt = UI.IsDark;
        try
        {
            SchreibeLauf(d, "2026-11-10 14:20", true, true);
            using (DiagGui g = NeueOberflaeche(d, null))
                foreach (bool dunkel in new bool[] { true, false })
                {
                    g.WendeFarbschemaAn(dunkel, false);
                    using (Bitmap b = g.startPc.Bild()) Ist(b.GetPixel(b.Width / 2, UI.S(5)).ToArgb() == UI.Panel.ToArgb(), "Karte dieses PCs, dunkel " + dunkel + ": " + b.GetPixel(b.Width / 2, UI.S(5)));
                }
        }
        finally { UI.SetTheme(alt); Raeume(d); }
    }

    // Startseite: Zeichnung mit den verbauten Teilen auch ohne Lauf, Wege zur Ergebnisseite, kein Messwert je Bauteil
    static void StartseiteBauteile()
    {
        string d = NeuerDatenordner(); string cpu = DiagGui.HwCpu, ram = DiagGui.HwRam; string[] gpu = DiagGui.GpuNames; int riegel = DiagGui.HwRiegel;
        try
        {
            DiagGui.HwCpu = "AMD Ryzen 7 2700 Eight-Core Processor"; DiagGui.HwRam = "32 GB DDR4-3200"; DiagGui.HwRiegel = 2; DiagGui.GpuNames = new string[] { "AMD Radeon RX 6800" };
            using (DiagGui g = NeueOberflaeche(d, null))
            {
                Mal.Mitschrift = new System.Collections.Generic.List<string>(); g.startPc.Neu(); string s = String.Join("|", Mal.Mitschrift.ToArray()); Mal.Mitschrift = null;
                Ist(g.startPc.FehlerText.Length == 0, "ohne Lauf: " + g.startPc.FehlerText);
                Ist(s.Contains("Ryzen 7 2700|") && s.Contains("Radeon RX 6800") && s.Contains("32 GB DDR4-3200") && s.Contains("2 Module") && s.Contains("|GPU") && s.Contains("noch keine Prüfung"), "neuer PC: " + s);
                foreach (string f in new string[] { "CPU", "RAM", "GPU", "Laufwerke" }) Ist(g.startPc.HatFeld("Bauteil " + f), "Feld " + f); Ist(!g.startPc.HatFeld("Ergebnis"), "ohne Lauf kein Verweis auf ein Ergebnis");
            }
            SchreibeLauf(d, "2026-11-10 14:20", true, true);
            using (DiagGui g = NeueOberflaeche(d, null))
            {
                Mal.Mitschrift = new System.Collections.Generic.List<string>(); g.startPc.Neu(); string s = String.Join("|", Mal.Mitschrift.ToArray()); Mal.Mitschrift = null;
                Ist(g.startPc.FehlerText.Length == 0 && s.Contains("Letzte Prüfung 10.11.2026 14:20") && !s.Contains("GB/s") && !s.Contains("FPS"), "geprüfter PC ohne Messwerte je Bauteil: " + s + g.startPc.FehlerText);
                Ist(g.startPc.Klicke("Ergebnis") && g.curPage == g.ergebnisPage && g.ergReiter.Wahl == DiagGui.ANS_UEBERSICHT, "Ergebnis ansehen führt zur Übersicht");
                g.ShowPage(0); Ist(g.startPc.Klicke("Bauteil GPU") && g.curPage == g.ergebnisPage && g.ergReiter.Wahl == DiagGui.ANS_MESSWERTE && g.ergKomponente == "GPU", "Bauteil führt zu seinen Messwerten");
                if (g.startPc.HatFeld("Befunde")) { g.ShowPage(0); Ist(g.startPc.Klicke("Befunde") && g.ergReiter.Wahl == DiagGui.ANS_BEFUNDE, "Befunde führen zu den Befunden"); }
                g.ShowPage(0); Panel f = (Panel)g.pages[0];
                foreach (int b in new int[] { 1500, 1160, 1300, 1900, 1160 }) { g.Size = new Size(UI.S(b), UI.S(700)); g.PerformLayout(); Ist(!f.HorizontalScroll.Visible && g.startPc.Right <= f.ClientSize.Width, "Fenster " + b + ": waagerechte Leiste " + f.HorizontalScroll.Visible + ", Karte bis " + g.startPc.Right + " von " + f.ClientSize.Width); }
                foreach (int seite in new int[] { 1, 2, 3, 4, 6 })
                {
                    g.Size = new Size(UI.S(1700), UI.S(700)); g.ShowPage(seite); g.PerformLayout(); int gross = g.pages[seite].Width; g.Size = new Size(UI.S(1200), UI.S(700)); g.PerformLayout();
                    Ist(!g.content.HorizontalScroll.Visible && g.pages[seite].Right <= g.content.ClientSize.Width, "Seite " + seite + ": waagerechte Leiste " + g.content.HorizontalScroll.Visible + ", Inhalt bis " + g.pages[seite].Right + " von " + g.content.ClientSize.Width);
                    Ist(gross > g.pages[seite].Width, "Seite " + seite + " wächst mit dem Fenster: " + gross + " und " + g.pages[seite].Width);
                }
                foreach (int b in new int[] { UI.Gruppenbreite, 1000, DiagGui.StartBreiteMax }) { g.startPc.Width = UI.S(b); g.startPc.Neu(); Ist(g.startPc.FehlerText.Length == 0 && g.startPc.HatFeld("Bauteil CPU"), "Breite " + b + ": " + g.startPc.FehlerText); }
            }
        }
        finally { DiagGui.HwCpu = cpu; DiagGui.HwRam = ram; DiagGui.HwRiegel = riegel; DiagGui.GpuNames = gpu; Mal.Mitschrift = null; Raeume(d); }
    }

    // Haken der Liste und Läufe des Vergleichs sind dasselbe, in beiden Richtungen
    static void GeraeteVergleich()
    {
        string d = NeuerDatenordner();
        try
        {
            SchreibeFremd(d, "FREMD", "2026-11-20 10:00", "Ryzen 9 3900X"); SchreibeFremd(d, "ALT", "2026-01-05 10:00", "Ryzen 7 2700"); SchreibeLauf(d, "2026-11-10 14:20", true, true); SchreibeLauf(d, "2026-11-02 19:05", false, true);
            using (DiagGui g = NeueOberflaeche(d, null))
            {
                string ich = System.Environment.MachineName; g.Size = new Size(UI.S(1500), UI.S(900)); g.ZeigeErgebnisse(true);
                g.lvGer.LoeseHaken(GerGeraet(g, "FREMD")); Ist(g.curPage == g.ergebnisPage && g.lblGerBand.Text == "1 Prüfung ausgewählt" && g.btnGerVergleich.Text == "Mit gezeigter Prüfung vergleichen", "ein Haken: noch kein Vergleich, Angebot mit dem gezeigten Lauf: " + g.btnGerVergleich.Text);
                g.lvGer.LoeseHaken(GerGeraet(g, "ALT")); Ist(g.curPage == g.vergleichPage && g.vglLaeufe.Count == 2 && g.lblGerBand.Text == "2 Prüfungen im Vergleich" && g.lvGer.Markiert.Count == 0, "zwei Haken: Vergleich rechts"); DbEntry basis = g.vglLaeufe[0];
                g.vglReiter.Waehle(DiagGui.VGL_MESSWERTE); g.lvGer.LoeseHaken(GerGeraet(g, ich)); Ist(g.vglLaeufe.Count == 3 && g.vglLaeufe[0] == basis && g.vglReiter.Wahl == DiagGui.VGL_MESSWERTE, "dritter Lauf kommt dazu, Basis und Reiter bleiben");
                g.VglEntfernen(2); Ist(g.dbHaken.Count == 2 && GerGeraet(g, ich).Haken == 0, "rechts entfernt: der Haken links entfällt"); g.VglDazu(Lauf(g, "2026-11-02 19:05")); Ist(g.dbHaken.Count == 3 && GerGeraet(g, ich).Haken == 2, "rechts hinzugefügt: Gerät teilweise angehakt");
                g.lvGer.LoeseOeffnen(GerGeraet(g, "FREMD")); Ist(g.curPage == g.ergebnisPage && g.dbHaken.Count == 3 && g.btnGerVergleich.Text == "Vergleich zeigen", "Klick zeigt einen Lauf allein, die Haken bleiben"); g.btnGerVergleich.PerformClick();
                // Einträge sind nach dem Neuladen neue Objekte; ein entfernter Lauf fällt aus dem Vergleich
                g.lvGer.LoeseHaken(GerGeraet(g, ich)); if (g.curPage != g.vergleichPage) g.lvGer.LoeseHaken(GerGeraet(g, "ALT")); int n = g.vglLaeufe.Count; g.ReloadDb(); Ist(g.vglLaeufe.Count == n && g.db.Contains(g.vglLaeufe[0]), "neu geladen: dieselben Läufe als neue Einträge");
                string weg = g.vglLaeufe[1].Path; System.IO.File.Delete(weg); g.ReloadDb(); foreach (DbEntry e in g.vglLaeufe) Ist(e.Path != weg, "entfernter Lauf nicht mehr im Vergleich"); Ist(g.vglLaeufe.Count == n - 1, "Vergleich ohne den entfernten Lauf: " + g.vglLaeufe.Count);
                g.HebeHakenAuf(); Ist(g.curPage == g.ergebnisPage && g.dbHaken.Count == 0 && g.erg != null, "Aufheben beendet den Vergleich");
                // Der gezeigte Lauf eines anderen Geräts stammt nach dem Neuladen noch aus der früheren Ladung
                DbEntry fremd = null, meiner = Lauf(g, "2026-11-10 14:20"); foreach (DbEntry e in g.db) if (e.Computer != ich) fremd = e;
                g.ZeigeLauf(fremd, -1); g.ReloadDb(); g.lvGer.LoeseHaken(GerGeraet(g, ich)); g.btnGerVergleich.PerformClick(); if (g.curPage != g.vergleichPage) Klick(g.btnGerVergleich);
                Ist(g.curPage == g.vergleichPage && g.vglLaeufe.Count == 2 && g.vglLaeufe[0].Path == fremd.Path && g.db.Contains(g.vglLaeufe[0]) && g.db.Contains(g.vglLaeufe[1]), "gezeigter Lauf nach dem Neuladen als aktueller Eintrag im Vergleich");
            }
        }
        finally { Raeume(d); }
    }

    // Wenig Platz: Streifen statt Liste, auf Wunsch über der Seite; eingeklappt bleibt gespeichert
    static void GeraeteLage()
    {
        string d = NeuerDatenordner();
        try
        {
            SchreibeLauf(d, "2026-11-10 14:20", true, true); SchreibeFremd(d, "FREMD", "2026-11-20 10:00", "Ryzen 9 3900X");
            using (DiagGui g = NeueOberflaeche(d, null))
            {
                g.MinimumSize = Size.Empty; g.Size = new Size(UI.S(1160), UI.S(760)); g.ZeigeErgebnisse(true);
                Ist(g.gerStand == DiagGui.GER_STREIFEN && EigeneSichtbarkeit(g.gerStreifen) && !EigeneSichtbarkeit(g.gerLeiste) && g.lvGer.Markiert.Count == 1, "schmal: Streifen, Stand " + g.gerStand); int breite = g.content.Width;
                g.OeffneGeraete(); Ist(g.gerStand == DiagGui.GER_DARUEBER && g.gerLeiste.Dock == DockStyle.None && g.content.Width == breite && g.contentHost.Controls.GetChildIndex(g.gerLeiste) == 0, "aufgeklappt über der Seite, deren Breite bleibt");
                g.lvGer.LoeseOeffnen(GerGeraet(g, "FREMD")); Ist(g.erg.Datum == "2026-11-20 10:00" && g.gerSchluss != null && g.gerSchluss.Enabled, "Wahl zeigt den Lauf, die Liste schließt nach der Zeit eines Doppelklicks"); g.gerSchluss.Stop();
                g.btnGerZu.PerformClick(); if (g.gerOffen) typeof(DiagGui).GetMethod("KlappeGeraeteZu", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic).Invoke(g, null); Ist(g.gerStand == DiagGui.GER_STREIFEN && !g.gerZu, "Schließen der aufgeklappten Liste ist keine Einstellung");
                g.Size = new Size(UI.S(1500), UI.S(900)); g.OrdneGeraete(); Ist(g.gerStand == DiagGui.GER_DANEBEN && g.content.Width <= g.contentHost.ClientSize.Width - g.gerLeiste.Width, "breiter: wieder daneben");
                typeof(DiagGui).GetMethod("KlappeGeraeteZu", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic).Invoke(g, null); Ist(g.gerStand == DiagGui.GER_STREIFEN && g.gerZu, "vom Nutzer eingeklappt");
                g.ShowPage(1); Ist(g.gerStand == DiagGui.GER_AUS && !EigeneSichtbarkeit(g.gerLeiste) && !EigeneSichtbarkeit(g.gerStreifen), "andere Seiten ohne Liste");
                using (Bitmap b = new Bitmap(40, 300)) { g.gerStreifen.Height = 300; g.gerStreifen.DrawToBitmap(b, new Rectangle(0, 0, 40, 300)); }
            }
            using (DiagGui g = NeueOberflaeche(d, null)) { g.Size = new Size(UI.S(1500), UI.S(900)); g.ZeigeErgebnisse(true); Ist(g.gerZu && g.gerStand == DiagGui.GER_STREIFEN, "eingeklappt auch nach dem Neustart"); g.OeffneGeraete(); Ist(!g.gerZu && g.gerStand == DiagGui.GER_DANEBEN, "Streifen öffnet die Liste wieder"); }
        }
        finally { Raeume(d); }
    }

    // Seite Datenbank (ab v4.10, ab v4.17 ist die Zeile des Geräts kein Lauf mehr, aufgeklappt stehen alle Läufe darunter);
    // Haken und Band; Markierung und Detailbereich
    static void DatenbankSeite()
    {
        string d = NeuerDatenordner();
        try
        {
            SchreibeLauf(d, "2026-11-10 14:20", true, true); SchreibeLauf(d, "2026-11-02 19:05", false, true); SchreibeLauf(d, "2026-10-21 17:36", false, false);
            using (DiagGui g = NeueOberflaeche(d, null))
            {
                DiagGui.DbZeile kopf = DbErste(g, true);
                Ist(g.lvDb.Zeilen.Count == 1 && kopf.Geraet && kopf.Anzahl == 3 && kopf.Aufklappbar && kopf.Neu.Datum == "2026-11-10 14:20" && kopf.Bench.Datum == "2026-11-10 14:20", "ein Gerät mit drei Läufen, Messwerte aus dem neuesten Lauf mit Benchmark");
                Ist(g.dbSeite.Anzahl.Text.StartsWith("1 Gerät") && g.dbSeite.Anzahl.Text.EndsWith("3 Prüfungen"), "Kopf: " + g.dbSeite.Anzahl.Text);
                Ist(!g.dbSeite.BandSichtbar && !g.btnDashboard.Enabled && g.SelectedDbEntry() == null && !g.DbSoll(g.btnOpenReport) && !g.DbSoll(g.lnkDbDelete), "ohne Haken und Markierung keine Aktionen");
                // ab v4.16: Die Seite steht im Hintergrund; die Aktionen dürfen trotzdem nicht selbst sichtbar bleiben (lagen bis v4.15 beim ersten Öffnen übereinander)
                Ist(!EigeneSichtbarkeit(g.btnOpenReport) && !EigeneSichtbarkeit(g.lnkDbName) && !EigeneSichtbarkeit(g.lnkDbDelete), "Aktionen ohne Markierung verborgen, auch solange die Seite im Hintergrund steht");
                g.lvDb.LoeseAufklappen(DbErste(g, true));
                Ist(g.lvDb.Zeilen.Count == 4 && DbLauf(g, 0).E.Datum == "2026-11-10 14:20" && DbLauf(g, 1).E.Datum == "2026-11-02 19:05", "aufgeklappt folgen alle Läufe, auch der neueste");
                g.lvDb.LoeseHaken(DbErste(g, true)); g.lvDb.LoeseHaken(DbLauf(g, 1));
                Ist(g.dbHaken.Count == 2 && g.dbSeite.BandSichtbar && g.btnDashboard.Enabled && g.btnDashboard.Text == "Vergleichen (2)" && g.dbSeite.BandText.Text == "2 Prüfungen ausgewählt", "Band: " + g.dbSeite.BandText.Text + " / " + g.btnDashboard.Text);
                g.lvDb.Markiere(DbLauf(g, 1), true);
                Ist(g.SelectedDbEntry() != null && g.SelectedDbEntry().Datum == "2026-11-02 19:05" && g.DbMarkierte().Count == 1, "Markierung liefert den Lauf");
                // die Seite steht im Hintergrund (Visible der Kinder ist falsch): Die Aktionen gelten trotzdem als sichtbar und werden geordnet
                Ist(g.DbSoll(g.btnOpenReport) && g.DbSoll(g.btnVerlauf) && g.DbSoll(g.lnkDbName) && g.DbSoll(g.lnkDbDelete) && g.btnOpenReport.Top > 60, "Aktionen des markierten Laufs: " + g.btnOpenReport.Top);
                g.lvDb.LoeseAufklappen(DbErste(g, true));
                Ist(g.lvDb.Zeilen.Count == 1 && g.dbHaken.Count == 2 && g.btnDashboard.Text == "Vergleichen (2)", "Haken bleiben beim Zuklappen");
                g.lvDb.LoeseHaken(DbErste(g, true)); Ist(DbErste(g, true).Haken == 2 && g.dbHaken.Count == 1, "teilweise angehakt: ein älterer Lauf"); g.lvDb.LoeseHaken(DbErste(g, true)); Ist(DbErste(g, true).Haken == 0 && g.dbHaken.Count == 0, "der Klick hebt auch ihn auf");
                g.lvDb.Markiere(DbErste(g, true), true);
                Ist(g.SelectedDbEntry() == null && g.DbMarkierte().Count == 0 && g.DbMarkiertesGeraet() != null, "Zeile des Geräts ist kein Lauf");
                Ist(g.DbSoll(g.btnVerlauf) && g.DbSoll(g.lnkDbName) && !g.DbSoll(g.btnOpenReport) && !g.DbSoll(g.lnkDbExport) && !g.DbSoll(g.lnkDbRef), "Gerät markiert: Verlauf und Name ändern, keine Aktionen eines Laufs");
                g.OnDbColumnClick(2);
                Ist(g.lvDb.SortSpalte == 2 && g.DbMarkiertesGeraet() != null, "Sortieren hält die Markierung");
                g.OrdneDbDetail();
                Ist(g.dbDetail.AutoScrollMinSize.Height > 100, "Detailbereich misst seinen Inhalt: " + g.dbDetail.AutoScrollMinSize.Height);
            }
        }
        finally { Raeume(d); }
    }

    // ab v4.15 (Deck-Karte 239): Namen ohne doppelte Hardware, schmale Liste ohne entbehrliche Spalten, im niedrigen Fenster
    // ohne Detailbereich
    static void DatenbankKleinesFenster()
    {
        Ist(DbEntry.KurzName("TORRENT (Ryzen 5 7600X, 32 GB DDR5-6000, Radeon RX 6800)", "TORRENT") == "TORRENT", "automatischer Name wird gekürzt");
        Ist(DbEntry.KurzName("DESKTOP-5F7D9V7 ()", "DESKTOP-5F7D9V7") == "DESKTOP-5F7D9V7", "leere Klammer entfällt");
        Ist(DbEntry.KurzName("TORRENT (alt)", "TORRENT") == "TORRENT (alt)", "eigener Name mit Klammer bleibt");
        Ist(DbEntry.KurzName("Alex PC", "DESKTOP-F9HRMRR") == "Alex PC", "eigener Name bleibt");
        Ist(DbEntry.KurzName("", "PC") == "", "ohne Namen leer");
        string d = NeuerDatenordner();
        try
        {
            SchreibeLauf(d, "2026-11-10 14:20", true, true); SchreibeLauf(d, "2026-11-02 19:05", false, true);
            using (DiagGui g = NeueOberflaeche(d, null))
            {
                // die Seite legt die Liste (wie beim Ändern der Fenstergröße)
                g.dbSeite.Seite.Size = new Size(UI.S(1500), UI.S(1000)); g.dbSeite.Ordne();
                Ist(g.lvDb.Spalten[3].Breite > 0 && g.lvDb.Spalten[4].Breite > 0 && g.lvDb.Spalten[5].Breite > 0, "breit: alle Spalten, Liste " + g.lvDb.Width);
                g.dbSeite.Seite.Size = new Size(UI.S(700), UI.S(1000)); g.dbSeite.Ordne();
                int nw = g.lvDb.Zelle(0, new Rectangle(0, 0, g.lvDb.Width, 40)).Width;
                Ist(g.lvDb.Spalten[4].Breite == 0 && g.lvDb.Spalten[3].Breite == 0 && nw >= UI.S(220), "schmal: RAM lesen und CPU multi entfallen, der Name behält 220 Punkte: " + nw);
                Ist(g.lvDb.Spalten[1].Breite > 0 && g.lvDb.Spalten[2].Breite > 0 && g.lvDb.Spalten[5].Breite > 0 && g.lvDb.Spalten[6].Breite > 0, "Datum, Punkte, Grafik und Befunde bleiben");
                g.dbSeite.Seite.Size = new Size(UI.S(1500), UI.S(1000)); g.dbSeite.Ordne();
                Ist(g.lvDb.Spalten[3].Breite > 0 && g.lvDb.Spalten[4].Breite > 0, "wieder breit: Spalten zurück");
                Ist(g.dbSeite.Unter.Text == "" && g.dbSeite.Anzahl.Text.Length > 0, "Datenordner nur im Fuß, nicht noch einmal im Kopf");
                g.dbSeite.Seite.Size = new Size(UI.S(700), UI.S(520)); g.dbSeite.Ordne();
                Ist(g.dbSeite.SeitenteilAus && g.lvDb.Height > UI.S(150), "niedrig: Liste ohne Detailbereich, Höhe " + g.lvDb.Height);
                g.dbSeite.Seite.Size = new Size(UI.S(700), UI.S(1100)); g.dbSeite.Ordne();
                Ist(!g.dbSeite.SeitenteilAus && g.dbDetail.Top > g.lvDb.Bottom, "hoch genug: Detailbereich unter der Liste");
            }
        }
        finally { Raeume(d); }
    }

    // Seite Versionen entsteht erst beim ersten Öffnen (ab v4.10)
    static void VersionenSpaeter()
    {
        string d = NeuerDatenordner();
        try
        {
            using (DiagGui g = NeueOberflaeche(d, null))
            {
                Ist(!g.versionenGefuellt, "beim Start noch nicht gefüllt");
                g.ShowPage(g.versionPage);
                Ist(g.versionenGefuellt, "nach dem Öffnen gefüllt");
                g.ShowPage(0);
            }
        }
        finally { Raeume(d); }
    }

    // ------------------------------------------------------------ ab v4.11: Befunde der Gesamtprüfung 4.10
    // C1: Solange System-Umzug, winget oder Update-Download laufen, starten weder Lauf noch Live-Ansicht; Schließen fragt nach
    static void HintergrundSperre()
    {
        string d = NeuerDatenordner();
        System.Collections.Generic.List<string> m = new System.Collections.Generic.List<string>();
        try
        {
            using (DiagGui g = NeueOberflaeche(d, null))
            {
                UI.Meldungsprotokoll = m; UI.MeldungsAntwort = false;
                Ist(g.HintergrundSperre("Die Prüfung") == "" && g.hintergrund == null, "ohne Hintergrundarbeit frei");
                DiagGui.HintergrundArbeit h = g.HintergrundBeginnen("Die Sicherung für den System-Umzug");
                Ist(h != null && g.HintergrundBeginnen("Die Installation über winget") == null && g.hintergrund == h, "höchstens eine Hintergrundarbeit");
                g.StartRun();
                Ist(m.Count == 1 && m[0].Contains("Die Sicherung für den System-Umzug läuft noch") && m[0].Contains("Die Prüfung startet erst danach") && !g.running, "Lauf verweigert: " + (m.Count > 0 ? m[0] : "keine Meldung"));
                g.StartLive();
                Ist(m.Count == 2 && m[1].Contains("Die Live-Ansicht startet erst danach") && !g.liveRunning, "Live-Ansicht verweigert");
                bool abgebrochen = false;
                h.Abbrechen = delegate { abgebrochen = true; };
                FormClosingEventArgs e = new FormClosingEventArgs(CloseReason.UserClosing, false);
                g.OnClosing(g, e);
                Ist(e.Cancel && !abgebrochen && !h.Abgebrochen && g.hintergrund == h && m.Count == 3 && m[2].Contains("Abbrechen und schließen"), "Schließen fragt nach, Nein lässt die Arbeit weiterlaufen");
                UI.MeldungsAntwort = true;
                e = new FormClosingEventArgs(CloseReason.UserClosing, false);
                g.OnClosing(g, e);
                Ist(!e.Cancel && abgebrochen && h.Abgebrochen && g.hintergrund == null, "Ja beendet die Hintergrundarbeit");
                g.HintergrundEnde(h);
                Ist(g.HintergrundSperre("Die Prüfung") == "", "danach wieder frei");
            }
        }
        finally { UI.Meldungsprotokoll = null; UI.MeldungsAntwort = false; Raeume(d); }
    }

    // C2: Ohne bekannte SHA-256 kein Austausch, die Datei wird verworfen; C3: Fortschritt im Etikett
    static void UpdatePruefsumme()
    {
        string d = NeuerDatenordner();
        string f = System.IO.Path.Combine(d, "LMB.exe");
        string altUrl = DiagGui.AvailableUpdateUrl, altSha = DiagGui.AvailableUpdateSha256, altVer = DiagGui.AvailableUpdateVersion;
        System.Collections.Generic.List<string> m = new System.Collections.Generic.List<string>();
        try
        {
            string meldung;
            System.IO.File.WriteAllText(f, "neue Version");
            Ist(!DiagGui.PruefeUpdateDatei(f, "", out meldung) && !System.IO.File.Exists(f) && meldung.Contains("Release ohne Prüfsumme, Update von Hand") && meldung.Contains("verworfen"), "ohne Prüfsumme verworfen: " + meldung);
            System.IO.File.WriteAllText(f, "neue Version");
            Ist(!DiagGui.PruefeUpdateDatei(f, new string('0', 64), out meldung) && !System.IO.File.Exists(f) && meldung.Contains("Sicherheitsprüfung fehlgeschlagen"), "falsche Prüfsumme verworfen");
            System.IO.File.WriteAllText(f, "neue Version");
            string sha;
            using (System.Security.Cryptography.SHA256 s = System.Security.Cryptography.SHA256.Create())
                sha = System.BitConverter.ToString(s.ComputeHash(System.IO.File.ReadAllBytes(f))).Replace("-", "");
            Ist(DiagGui.PruefeUpdateDatei(f, sha, out meldung) && System.IO.File.Exists(f) && meldung == "", "passende Prüfsumme (Großbuchstaben) wird angenommen");
            Ist(!DiagGui.PruefeUpdateDatei(System.IO.Path.Combine(d, "fehlt.exe"), sha, out meldung), "fehlende Datei");
            Ist(DiagGui.UpdateFortschrittText(50, 200) == "Update wird geladen: 25 %", DiagGui.UpdateFortschrittText(50, 200));
            Ist(DiagGui.UpdateFortschrittText(1572864, -1) == "Update wird geladen: 1,5 MB", DiagGui.UpdateFortschrittText(1572864, -1));
            using (DiagGui g = NeueOberflaeche(d, null))
            {
                UI.Meldungsprotokoll = m;
                DiagGui.AvailableUpdateUrl = "https://example.invalid/LMB.exe"; DiagGui.AvailableUpdateSha256 = ""; DiagGui.AvailableUpdateVersion = "v9.99";
                g.TriggerUpdateDownload();
                Ist(m.Count == 1 && m[0].Contains("Release ohne Prüfsumme, Update von Hand") && m[0].Contains("releases/tag/v9.99"), "Meldung ohne Prüfsumme: " + (m.Count > 0 ? m[0] : "keine"));
                Ist(g.hintergrund == null && !System.IO.Directory.Exists(System.IO.Path.Combine(d, "Update")), "ohne Prüfsumme wird nichts heruntergeladen");
            }
        }
        finally
        {
            UI.Meldungsprotokoll = null;
            DiagGui.AvailableUpdateUrl = altUrl; DiagGui.AvailableUpdateSha256 = altSha; DiagGui.AvailableUpdateVersion = altVer;
            Raeume(d);
        }
    }

    // ab v4.14 (Idee 11): Die Update-Rückfrage nennt, was die neue Version bringt
    static void UpdateWasIstNeu()
    {
        string body = "Rückmeldung aus einem Praxistest.\n\n### Behoben\n* **Lauf ohne Bericht:** Ein `Speicherfehler` beendete den Lauf.\n* **Absturzanalyse:** nennt [den Prozess](https://x/y).\n\n**Download:** LMB.exe herunterladen und starten.\n\nSHA-256 (LMB.exe): " + new string('a', 64) + "\n";
        string t = DiagGui.WasIstNeuText(body, "v9.99");
        Ist(t == "Rückmeldung aus einem Praxistest.\r\n\r\nBehoben\r\nLauf ohne Bericht: Ein Speicherfehler beendete den Lauf.\r\nAbsturzanalyse: nennt den Prozess.", "Klartext ohne Download und Prüfsumme: " + t.Replace("\r\n", "¶"));
        Ist(DiagGui.WasIstNeuText("", "v9.99") == "" && DiagGui.WasIstNeuText(null, "") == "", "ohne Text leer");
        Ist(DiagGui.WasIstNeuText("SHA-256 (LMB.exe): " + new string('b', 64), "v9.99") == "", "nur Prüfsumme ergibt leer");
        System.Text.StringBuilder lang = new System.Text.StringBuilder("### Neu\n");
        for (int i = 1; i <= 30; i++) lang.Append("* Punkt " + i + "\n");
        string k = DiagGui.WasIstNeuText(lang.ToString(), "v9.99");
        Ist(k.Contains("Punkt 14") && !k.Contains("Punkt 15\r\n") && !k.Contains("Punkt 16") && k.EndsWith("releases/tag/v9.99."), "gekürzt auf " + DiagGui.WasIstNeuZeilen + " Zeilen mit Verweis: " + k.Replace("\r\n", "¶"));

        string d = NeuerDatenordner();
        string altUrl = DiagGui.AvailableUpdateUrl, altSha = DiagGui.AvailableUpdateSha256, altVer = DiagGui.AvailableUpdateVersion, altBody = DiagGui.AvailableUpdateBody;
        System.Collections.Generic.List<string> m = new System.Collections.Generic.List<string>();
        try
        {
            using (DiagGui g = NeueOberflaeche(d, null))
            {
                UI.Meldungsprotokoll = m; UI.MeldungsAntwort = false;
                DiagGui.AvailableUpdateUrl = "https://example.invalid/LMB.exe"; DiagGui.AvailableUpdateSha256 = new string('c', 64); DiagGui.AvailableUpdateVersion = "v9.99"; DiagGui.AvailableUpdateBody = body;
                g.TriggerUpdateDownload();
                Ist(m.Count == 1 && m[0].StartsWith("Minibench Update|Update auf Version v9.99") && m[0].Contains("Was ist neu in 9.99:\r\nRückmeldung aus einem Praxistest.") && !m[0].Contains("SHA-256 (LMB.exe)"), "Rückfrage mit Was ist neu: " + (m.Count > 0 ? m[0] : "keine"));
                Ist(g.hintergrund == null, "Nein lädt nichts");
                DiagGui.AvailableUpdateBody = "";
                g.TriggerUpdateDownload();
                Ist(m.Count == 2 && m[1].StartsWith("Minibench Update|Update auf Version v9.99") && !m[1].Contains("Was ist neu"), "ohne Text die bisherige Rückfrage");
            }
        }
        finally
        {
            UI.Meldungsprotokoll = null; UI.MeldungsAntwort = false;
            DiagGui.AvailableUpdateUrl = altUrl; DiagGui.AvailableUpdateSha256 = altSha; DiagGui.AvailableUpdateVersion = altVer; DiagGui.AvailableUpdateBody = altBody;
            Raeume(d);
        }
    }

    // ab v4.17: Startseite mit der Fensterbreite, Schnell behebbar ohne Befund eine Zeile, Wartung und Optimierung mit
    // Anzahl und Dauer im Kopf, Softwarepakete als Schalter, Sensorzustand im Kopf mit dem Wort Sensoren
    static void SeitenEinheitlich()
    {
        SchalterKaestchen s = new SchalterKaestchen("Adobe Acrobat Reader"); s.Size = new Size(UI.S(172), UI.S(26)); s.Checked = true;
        DiagGui.MarkierePaket(s, true);
        Ist(s.Gesperrt && s.Checked && s.ForeColor == UI.Ok && s.Pille.Right < s.Width / 3, "Paket als Schalter: installiert gesperrt und grün");
        using (Bitmap bmp = new Bitmap(s.Width, s.Height)) s.DrawToBitmap(bmp, new Rectangle(0, 0, s.Width, s.Height));
        Ist(DiagGui.StartBreite(UI.S(2400)) == UI.S(DiagGui.StartBreiteMax) && DiagGui.StartBreite(UI.S(500)) == UI.S(UI.Gruppenbreite) && DiagGui.StartBreite(UI.S(1100)) == UI.S(1100) - UI.S(28), "Startseite wächst mit dem Fenster: " + DiagGui.StartBreite(UI.S(1100)));
        Ist(DiagGui.StartSchnellHoehe(0) < UI.S(110) && DiagGui.StartSchnellHoehe(1) > DiagGui.StartSchnellHoehe(0) && DiagGui.StartSchnellHoehe(5) == DiagGui.StartSchnellHoehe(2), "Schnell behebbar ohne Befund niedrig: " + DiagGui.StartSchnellHoehe(0));
        string d = NeuerDatenordner();
        string[] altKatalog = DiagGui.OptKatalog;
        // kleiner Katalog: zwei Einstellungen, eine davon in der Vorlage Minimal
        DiagGui.OptKatalog = new string[] { "K|Dat|Datenschutz|Telemetrie und Werbung|Datenschutz|", "E|A|Dat|Aendern|nein|MSE|0||2|Eintrag A|Hinweis A", "E|B|Dat|Aendern|nein|E|0||1|Eintrag B|Hinweis B" };
        try
        {
            using (DiagGui g = NeueOberflaeche(d, null))
            {
                Ist(g.lblRepAnzahl != null && g.lblRepAnzahl.Text.EndsWith(" Aufgaben") && g.lblRepDauer.Text.Length > 0, "Wartung: " + (g.lblRepAnzahl == null ? "kein Kopf" : g.lblRepAnzahl.Text + " / " + g.lblRepDauer.Text));
                Ist(g.lblOptAnzahl != null && g.lblOptAnzahl.Text == "1 von 2 Einstellungen" && g.lblOptDauer.Text.StartsWith("ca. "), "Optimierung: " + (g.lblOptAnzahl == null ? "kein Kopf" : g.lblOptAnzahl.Text + " / " + g.lblOptDauer.Text));
                Ist(g.badgeSensStatus.Text.Contains("Sensor"), "Kopf nennt die Sensoren: " + g.badgeSensStatus.Text);
            }
        }
        finally { DiagGui.OptKatalog = altKatalog; Raeume(d); }
    }

    // ab v4.17: Die Zeile eines Geräts zeigt das Gerät. War sein neuester Lauf ohne Benchmark (nur Lasttest), kommen die
    // Messwerte aus dem neuesten Lauf mit Benchmark statt leerer Spalten; der Haken nimmt diesen Lauf ins Dashboard.
    static void DatenbankGeraet()
    {
        string d = NeuerDatenordner();
        try
        {
            SchreibeLauf(d, "2026-11-12 09:00", false, false, false); SchreibeLauf(d, "2026-11-10 14:20", true, true);
            using (DiagGui g = NeueOberflaeche(d, null))
            {
                DiagGui.DbZeile kopf = DbErste(g, true);
                Ist(kopf != null && kopf.Geraet && kopf.Anzahl == 2 && kopf.Neu.Datum == "2026-11-12 09:00", "Gerät mit zwei Läufen, zuletzt am 12.11.");
                Ist(kopf.Bench != null && kopf.Bench.Datum == "2026-11-10 14:20" && kopf.E == kopf.Bench && !kopf.Blass, "Messwerte aus dem Lauf mit Benchmark, Zeile nicht blass");
                Ist(kopf.Befund != null && kopf.Befund.Datum == "2026-11-10 14:20", "Befunde aus dem neuesten Lauf mit Befunden");
                Ist(kopf.Hinweis.Contains("zuletzt") && kopf.Hinweis.Contains("Messwerte aus der Prüfung vom"), "Hinweis nennt, woher die Werte stammen: " + kopf.Hinweis);
                Ist(DiagGui.DbGeraetWert(new List<DbEntry> { kopf.Neu, kopf.Bench }, 1) == kopf.Neu && DiagGui.DbGeraetWert(new List<DbEntry> { kopf.Neu, kopf.Bench }, 6) == kopf.Bench, "Datum vom neuesten Lauf, CPU-Wert vom Lauf mit Benchmark");
                g.lvDb.LoeseHaken(kopf);
                Ist(g.dbHaken.Count == 1 && g.btnDashboard.Enabled && g.btnDashboard.Text == "Vergleichen (1)", "Haken am Gerät: " + g.btnDashboard.Text);
                Ist(g.dbHaken.Contains(kopf.Bench.Path), "der Haken gilt dem Lauf mit den Messwerten");
                g.lvDb.Markiere(DbErste(g, true), true);
                g.OrdneDbDetail();
                Ist(g.DbMarkiertesGeraet() != null && g.dbDetail.AutoScrollMinSize.Height > 100, "Detailbereich zeigt das Gerät: " + g.dbDetail.AutoScrollMinSize.Height);
                using (Bitmap bmp = new Bitmap(Math.Max(1, g.dbDetail.ClientSize.Width), 600)) using (Graphics gr = Graphics.FromImage(bmp))
                    typeof(DiagGui).GetMethod("ZeichneDbDetail", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic).Invoke(g, new object[] { gr });
            }
        }
        finally { Raeume(d); }
    }

    // ab v4.14 (Idee 15): Leertaste hakt alle markierten Läufe an oder ab, Entf entfernt markierte Läufe mit Rückfrage
    static void DatenbankTasten()
    {
        string d = NeuerDatenordner();
        System.Collections.Generic.List<string> m = new System.Collections.Generic.List<string>();
        try
        {
            SchreibeLauf(d, "2026-11-10 14:20", true, true); SchreibeLauf(d, "2026-11-02 19:05", false, true); SchreibeLauf(d, "2026-10-21 17:36", false, false);
            using (DiagGui g = NeueOberflaeche(d, null))
            {
                UI.Meldungsprotokoll = m; UI.MeldungsAntwort = false;
                g.lvDb.LoeseAufklappen(DbErste(g, true));
                Ist(g.lvDb.Zeilen.Count == 4, "aufgeklappt das Gerät und drei Läufe");
                g.lvDb.Markiere(g.lvDb.Zeilen[0], true);
                Ist(!g.DbTaste(Keys.Space) && g.dbHaken.Count == 0, "eine markierte Zeile: Leertaste bleibt bei der Liste");
                g.lvDb.MarkiereMehrere(new List<ListenZeile>(g.lvDb.Zeilen));
                Ist(g.DbTaste(Keys.Space) && g.dbHaken.Count == 3 && g.btnDashboard.Text == "Vergleichen (3)", "Leertaste hakt alle drei an: " + g.dbHaken.Count);
                Ist(g.DbMarkierte().Count == 3, "Markierung bleibt nach dem Neuaufbau");
                Ist(g.DbTaste(Keys.Space) && g.dbHaken.Count == 0, "zweimal: alle Haken entfallen");
                g.lvDb.LoeseHaken(g.lvDb.Zeilen[1]);
                Ist(g.dbHaken.Count == 1 && g.DbTaste(Keys.Space) && g.dbHaken.Count == 3, "teilweise angehakt: alle werden gesetzt");
                g.dbHaken.Clear(); g.FillDbList();
                g.lvDb.MarkiereMehrere(new List<ListenZeile> { g.lvDb.Zeilen[2], g.lvDb.Zeilen[3] });
                Ist(g.DbTaste(Keys.Delete) && m.Count == 1 && m[0].StartsWith("Prüfungen entfernen|Diese 2 Prüfungen entfernen?") && m[0].Contains("2026-11-02 19:05") && m[0].Contains("2026-10-21 17:36"), "Entf fragt für beide markierten Läufe: " + (m.Count > 0 ? m[0] : "keine Meldung"));
                Ist(g.db.Count == 3, "ohne Zustimmung wird nichts entfernt");
                g.lvDb.LoeseHaken(g.lvDb.Zeilen[0]);
                Ist(g.DbTaste(Keys.Delete) && m.Count == 2 && m[1].StartsWith("Prüfungen entfernen|Diese Prüfung entfernen?") && m[1].Contains("2026-11-10 14:20"), "angehakte Läufe gehen vor markierten");
                // Verdrahtung: die Taste erreicht DbTaste über KeyDown der Liste
                g.dbHaken.Clear(); g.FillDbList();
                g.lvDb.MarkiereMehrere(new List<ListenZeile>(g.lvDb.Zeilen));
                typeof(Control).GetMethod("OnKeyDown", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic).Invoke(g.lvDb, new object[] { new KeyEventArgs(Keys.Space) });
                Ist(g.dbHaken.Count == 3, "Leertaste über die Liste: " + g.dbHaken.Count);
                Ist(g.tip.GetToolTip(g.lvDb).Contains("Entf"), "Hinweis der Liste nennt die Tasten");
            }
        }
        finally { UI.Meldungsprotokoll = null; UI.MeldungsAntwort = false; Raeume(d); }
    }

    // ab v4.14 (Idee 14): Klick auf eine Kennzahl hebt ihre Kurve hervor, ein zweiter hebt auf; Lüfter hat keine Kurve
    static void SensorenHervorhebung()
    {
        string d = NeuerDatenordner();
        try
        {
            using (DiagGui g = NeueOberflaeche(d, null))
            {
                Ist(g.chartLive.HervorgehobeneSpalte == -1 && g.sensKpi.Hervorgehoben == -1, "anfangs nichts hervorgehoben");
                Ist(g.sensKpi.IstWaehlbar(0) && g.sensKpi.IstWaehlbar(4) && !g.sensKpi.IstWaehlbar(5), "Kacheln mit Kurve wählbar, Lüfter nicht");
                g.sensKpi.LoeseKachel(3);
                Ist(g.chartLive.HervorgehobeneSpalte == 4 && g.sensKpi.Hervorgehoben == 3, "GPU-Temperatur hebt Spalte 4 hervor: " + g.chartLive.HervorgehobeneSpalte);
                g.sensKpi.LoeseKachel(4);
                Ist(g.chartLive.HervorgehobeneSpalte == 6 && g.sensKpi.Hervorgehoben == 4, "andere Kachel wechselt: GPU-Leistung Spalte 6");
                g.sensKpi.LoeseKachel(5);
                Ist(g.chartLive.HervorgehobeneSpalte == 6, "Lüfter löst nichts aus");
                g.sensKpi.LoeseKachel(4);
                Ist(g.chartLive.HervorgehobeneSpalte == -1 && g.sensKpi.Hervorgehoben == -1, "zweiter Klick hebt auf");
                g.sensKpi.Width = UI.S(800);
                Ist(g.sensKpi.KachelBei(new Point(g.sensKpi.Kachel(2).X + 5, g.sensKpi.Kachel(2).Y + 5)) == 2 && g.sensKpi.KachelBei(new Point(-1, -1)) == -1, "Treffer nach Lage der Kachel");
                // Zeichnen mit Hervorhebung wirft nicht
                g.chartLive.Size = new Size(600, 330);
                g.HandleLiveLine("@@SENSLEAD|0|61|4200|70|50|1800|120|900");
                g.HandleLiveLine("@@SENSLEAD|2|66|4300|82|55|1900|150|950");
                g.sensKpi.LoeseKachel(0);
                using (Bitmap b = new Bitmap(600, 330)) g.chartLive.DrawToBitmap(b, new Rectangle(0, 0, 600, 330));
                using (Bitmap b = new Bitmap(g.sensKpi.Width, g.sensKpi.Height)) g.sensKpi.DrawToBitmap(b, new Rectangle(0, 0, b.Width, b.Height));
            }
        }
        finally { Raeume(d); }
    }

    // ab v4.14 (Idee 12): Fußzeile und Knöpfe zeigen die Sperre durch eine Hintergrundarbeit schon vor dem Klick
    static void HintergrundStartknopf()
    {
        string d = NeuerDatenordner();
        try
        {
            using (DiagGui g = NeueOberflaeche(d, null))
            {
                g.nav[2].Checked = true; g.UpdateSummary();
                Ist(g.btnStart.Enabled && g.btnLive.Enabled, "ohne Hintergrundarbeit startbar: " + g.lblSel.Text + " / Start " + g.btnStart.Enabled + " (" + g.btnStart.Text + ") / Live " + g.btnLive.Enabled + " / Benchmark " + g.nav[2].Checked);
                string vorher = g.lblSel.Text;
                DiagGui.HintergrundArbeit h = g.HintergrundBeginnen("Die Sicherung für den System-Umzug");
                Ist(!g.btnStart.Enabled && g.lblSel.Text == "Die Sicherung für den System-Umzug läuft noch, Start danach möglich", "Fußzeile: " + g.lblSel.Text);
                Ist(g.tip.GetToolTip(g.btnStart).Contains("Die Prüfung startet erst danach"), "Hinweis am Startknopf: " + g.tip.GetToolTip(g.btnStart));
                Ist(!g.btnLive.Enabled && g.tip.GetToolTip(g.btnLive).Contains("Die Live-Ansicht startet erst danach") && g.lblSensInfo.Text.StartsWith("Die Sicherung für den System-Umzug läuft noch"), "Live-Ansicht gesperrt: " + g.lblSensInfo.Text);
                g.HintergrundEnde(h);
                Ist(g.btnStart.Enabled && g.lblSel.Text == vorher && g.btnLive.Enabled && g.tip.GetToolTip(g.btnLive).StartsWith("Startet oder beendet") && g.lblSensInfo.Text == "Live-Ansicht nicht gestartet.", "frei: Live " + g.btnLive.Enabled + " Info " + g.lblSensInfo.Text + " Tipp " + g.tip.GetToolTip(g.btnLive));
                g.nav[2].Checked = false; g.UpdateSummary();
                h = g.HintergrundBeginnen("Die Installation über winget");
                Ist(!g.btnStart.Enabled && g.lblSel.Text == "Noch kein Ablauf gewählt", "ohne Ablauf bleibt der bisherige Text");
                g.HintergrundEnde(h);
            }
        }
        finally { Raeume(d); }
    }

    // C5: F5 und Strg+Eingabe über ProcessCmdKey, damit sie auch mit Fokus in einem Kind wirken
    static void Tastenkuerzel()
    {
        string d = NeuerDatenordner();
        try
        {
            using (DiagGui g = NeueOberflaeche(d, null))
            using (TextBox tb = new TextBox())
            {
                System.Reflection.MethodInfo mi = typeof(DiagGui).GetMethod("ProcessCmdKey", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic, null, new System.Type[] { typeof(Message).MakeByRefType(), typeof(Keys) }, null);
                Ist(mi != null && mi.DeclaringType == typeof(DiagGui), "DiagGui überschreibt ProcessCmdKey");
                Ist((bool)mi.Invoke(g, new object[] { new Message(), Keys.F5 }), "ProcessCmdKey behandelt F5");
                tb.Multiline = true;
                Ist(g.Tastenkuerzel(Keys.F5, tb), "F5 wirkt auch mit Fokus im Textfeld");
                Ist(!g.Tastenkuerzel(Keys.Control | Keys.Enter, tb), "Strg+Eingabe bleibt im mehrzeiligen Textfeld ein Zeilenumbruch");
                Ist(!g.Tastenkuerzel(Keys.Enter, null) && !g.Tastenkuerzel(Keys.A, null) && !g.Tastenkuerzel(Keys.Shift | Keys.F5, null), "andere Tasten gehen an das Element");
            }
        }
        finally { Raeume(d); }
    }

    // C6: Dauer des Laufs über eine Stunde
    static void ErgebnisDauer()
    {
        Ist(DiagGui.LaufDauerText(System.TimeSpan.FromSeconds(3912)) == "1:05:12 Std.", DiagGui.LaufDauerText(System.TimeSpan.FromSeconds(3912)));
        Ist(DiagGui.LaufDauerText(System.TimeSpan.FromSeconds(75)) == "01:15 Min.", DiagGui.LaufDauerText(System.TimeSpan.FromSeconds(75)));
        Ist(DiagGui.LaufDauerText(System.TimeSpan.FromSeconds(3599)) == "59:59 Min.", "knapp unter einer Stunde");
        Ist(DiagGui.LaufDauerText(System.TimeSpan.FromHours(25.5)) == "25:30:00 Std.", DiagGui.LaufDauerText(System.TimeSpan.FromHours(25.5)));
        Ist(DiagGui.LaufDauerText(System.TimeSpan.FromSeconds(-5)) == "00:00 Min.", "negative Dauer");
    }

    [System.Runtime.InteropServices.DllImport("user32.dll")]
    static extern int GetGuiResources(System.IntPtr prozess, int art);
    static int ZaehleElemente(Control c) { int n = 1; foreach (Control k in c.Controls) n += ZaehleElemente(k); return n; }
    static Control MitHinweis(ToolTip t, Control c)
    {
        foreach (Control k in c.Controls)
        {
            if (t.GetToolTip(k).Length > 0) return k;
            Control x = MitHinweis(t, k); if (x != null) return x;
        }
        return null;
    }

    // C7: Startseite gibt beim Neuaufbau die alten Elemente frei und löst ihre Hinweise; Handles wachsen nicht
    static void StartseiteNeuaufbau()
    {
        string d = NeuerDatenordner();
        try
        {
            SchreibeLauf(d, "2026-11-10 14:20", true, true);
            using (DiagGui g = NeueOberflaeche(d, null))
            {
                Control start = g.pages[0];
                g.CreateControl();
                g.ReloadDb();
                int n1 = ZaehleElemente(start);
                Control alt = MitHinweis(g.tip, start);
                Ist(alt != null && n1 > 20, "Startseite mit Elementen und Hinweisen: " + n1);
                System.IntPtr ich = System.Diagnostics.Process.GetCurrentProcess().Handle;
                int user1 = GetGuiResources(ich, 1), gdi1 = GetGuiResources(ich, 0);
                for (int i = 0; i < 5; i++) g.ReloadDb();
                int n2 = ZaehleElemente(start), user2 = GetGuiResources(ich, 1), gdi2 = GetGuiResources(ich, 0);
                Ist(n2 == n1, "Anzahl der Elemente bleibt gleich: " + n1 + " -> " + n2);
                Ist(alt.IsDisposed && alt.Parent == null, "altes Element freigegeben");
                Ist(g.tip.GetToolTip(alt) == "", "Hinweis des alten Elements gelöst");
                Ist(user2 - user1 < 30, "USER-Objekte wachsen nicht: " + user1 + " -> " + user2);
                Ist(gdi2 - gdi1 < 60, "GDI-Objekte wachsen nicht: " + gdi1 + " -> " + gdi2);
            }
        }
        finally { Raeume(d); }
    }
}
