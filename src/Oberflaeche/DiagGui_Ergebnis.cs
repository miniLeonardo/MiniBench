// Ergebnisseite (Teilklasse DiagGui): Rahmen, Laufauswahl und Daten. Die Ansichten stehen in DiagGui_Ergebnis<Ansicht>.cs.
public partial class DiagGui
{
    // ------------------------------------------------------------ Ergebnisseite (ab v3.9, Seite ab v4.08, Ansichten ab v4.19)
    // Ab v4.19 zeigt die Seite den ganzen Bericht eines Laufs in Ansichten: Übersicht, Befunde, Messwerte, Sensoren,
    // Energie (ab v4.20), Verlauf und Details. Bis v4.18 stand hier nur das Urteil, alles Weitere öffnete den Browser. Gezeigt werden kann jeder
    // Lauf der Datenbank: Werte aus dem Datenbankeintrag, alles Übrige liest LaufBericht aus der Laufdatei (bis v4.23 aus Textbericht,
    // KI-Datei und Anhang.zip). Fehlt etwas, sagt die Ansicht, was fehlt (Vorgabe 11).
    // Die Ansichten malt eine Leinwand (Leinwand.cs) unter Kopf und Reiterleiste. Lage und Größe setzt OrdneErgebnis.
    internal ReiterLeiste ergReiter;
    internal Leinwand ergFlaeche;
    internal Button btnErgLauf, btnErgWeiter, btnErgZurueck;
    Button btnDashAgain;
    internal TextBox txtErgRoh;                                              // Rohtext der Ansicht Details, liegt auf der Leinwand
    Rectangle ergRohPlatz = Rectangle.Empty;
    internal const int ANS_UEBERSICHT = 0, ANS_BEFUNDE = 1, ANS_MESSWERTE = 2, ANS_SENSOREN = 3, ANS_ENERGIE = 4, ANS_VERLAUF = 5, ANS_DETAILS = 6;

    static readonly string[] resGruppen = new string[] { "CPU", "GPU", "RAM", "Laufwerke" };
    static readonly string[] resNamen = new string[] { "Prozessor", "Grafik", "Arbeitsspeicher", "Laufwerke" };
    static string GruppenName(string g) { int i = Array.IndexOf(resGruppen, g); return i >= 0 ? resNamen[i] : g; }

    // Was die Ergebnisseite zeigt: Werte des eben beendeten Laufs (VomLauf) oder eines Datenbankeintrags
    internal class ErgebnisDaten
    {
        public DbEntry Eintrag;
        public bool VomLauf;
        public int NK = -1, NW = -1, NI = -1;                                // -1: Zähler nicht gespeichert
        public List<string[]> Befunde = new List<string[]>();                // Stufe, Bereich, Text
        public Dictionary<string, double> Pct = new Dictionary<string, double>();
        public bool HatVergleich;                                            // Prozentwerte je Gruppe liegen vor
        public string RefName = "", Html = "", Ordner = "", Ki = "", Datum = "", Dauer = "";
        public int Score;
        // ab v4.21: Referenz, auf die Pct umgerechnet ist (null = Referenz des Laufs), und die Werte des Laufs selbst
        public Referenz Ref; public Dictionary<string, double> PctLauf; public string RefLauf = "";
        // ab v4.19, erst beim Anzeigen gefüllt (Vervollstaendige)
        public bool Voll;
        public List<BefundInfo> Infos = new List<BefundInfo>();              // alle Befunde mit Erklärung, kritische zuerst
        public List<DbEntry> Laeufe = new List<DbEntry>();                   // Läufe dieses Geräts, ältester zuerst
        public DbEntry Vor, VorBench, VorDiagnose;                           // Lauf davor, letzter davor mit Benchmark, letzter davor mit Befunden
        public Dictionary<string, bool> VorBefunde;                          // Schlüssel der Befunde des Laufs davor, null = unbekannt
        LaufBericht bericht;
        public LaufBericht Bericht { get { if (bericht == null) bericht = LaufBericht.Lade(Ordner, Eintrag != null ? Eintrag.Platzhalter : null); return bericht; } }
        public string Name { get { return Eintrag != null ? Eintrag.DisplayName : Environment.MachineName; } }
        public int Aufgaben { get { int n = 0; foreach (BefundInfo b in Infos) if (b.Wichtig && b.Kopf == null) n++; return n; } }   // ohne die gebündelten
        public int Wichtig { get { int n = 0; foreach (BefundInfo b in Infos) if (b.Wichtig) n++; return n; } }
        // Prozent der Referenz insgesamt: gewichtet wie die Punktzahl (Prozessor und Grafik doppelt, Arbeitsspeicher einfach)
        public double Ganz
        {
            get
            {
                double s = 0, w = 0, p;
                if (Pct.TryGetValue("CPU", out p)) { s += 2 * p; w += 2; }
                if (Pct.TryGetValue("GPU", out p)) { s += 2 * p; w += 2; }
                if (Pct.TryGetValue("RAM", out p)) { s += p; w += 1; }
                return w > 0 ? s / w : double.NaN;
            }
        }
    }
    internal ErgebnisDaten erg;                                              // gezeigter Lauf
    internal ErgebnisDaten ergEigen;                                         // letzter Lauf dieses PCs (Eintrag "Ergebnisse" der Seitenleiste)
    internal int ergebnisPage = -1, ergebnisAufbauten;
    internal NavItem navErgebnis;
    bool ergVeraltet, ergBewegung;
    // Zustand der Ansichten; gilt bis zum Wechsel auf einen anderen Lauf
    internal bool ergBuendelAuf;                                            // zusammengehörige Befunde aufgeklappt
    internal int ergBefund, ergAbschnitt = -1;                               // Abschnitt der Details, -1 = der erste
    internal string ergKomponente = "CPU", ergLaufwerk = "", ergFilter = "", ergMess = "";   // ergMess: aufgeklappter Messwert, leer = Hauptwert, "-" = keiner
    internal bool ergSensorLast = true, ergRohtext;

    Control BuildResultDashboard()
    {
        Panel p = new Panel(); p.BackColor = UI.Bg; p.Size = new Size(UI.S(UI.Gruppenbreite), UI.S(400));

        lblDashTitle = Lbl("Ergebnis", UI.SchriftTitel, true, UI.Text);
        lblDashMeta = Lbl("", UI.SchriftText, false, UI.Muted); lblDashMeta.AutoSize = false; lblDashMeta.AutoEllipsis = true; lblDashMeta.TextAlign = ContentAlignment.MiddleLeft;
        btnErgZurueck = UI.Secondary("\u2190 Zurück"); btnErgZurueck.AccessibleName = "Zurück";
        btnErgZurueck.Click += delegate { ErgZurueck(); };
        Tip(btnErgZurueck, "Zurück zur vorher gezeigten Prüfung.");
        btnErgLauf = UI.Secondary("Prüfung");
        btnErgLauf.Click += delegate { ZeigeLaufwahl(); };
        Tip(btnErgLauf, "Zeigt eine andere Prüfung dieses Geräts. Andere Geräte stehen links in der Geräteliste.");
        btnDashAgain = UI.Secondary("Erneut messen");
        btnDashAgain.Click += delegate { ErneutMessen(); };
        Tip(btnDashAgain, "Startet den gewählten Ablauf noch einmal, mit derselben Übersicht vor dem Start wie der Startknopf. Ist links kein Modul ausgewählt, werden die messenden Module dieser Prüfung ausgewählt (Diagnose, Benchmark, Lasttest).");
        btnErgWeiter = UI.Secondary("Exportieren ...");
        btnErgWeiter.Click += delegate { ZeigeWeitergeben(); };
        Tip(btnErgWeiter, "Exportiert diese Prüfung als Bericht (HTML oder Text), Ergebnisdatei oder Minibench-Paket oder öffnet den Bericht im Browser.");
        btnErgRef = UI.Secondary("Referenz");
        btnErgRef.Click += delegate { ZeigeReferenzMenue(); };
        Tip(btnErgRef, "Wählt, womit alle Prozentwerte verglichen werden, oder legt diese Prüfung als eigene Referenz fest.");
        // Mit GrowOnly (Vorgabe) blieb der Knopf in v4.21 so breit wie der längste Text, den er einmal trug
        btnErgRef.AutoSizeMode = AutoSizeMode.GrowAndShrink; btnErgLauf.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        foreach (Control c in new Control[] { btnErgZurueck, lblDashTitle, btnErgLauf, lblDashMeta, btnErgRef, btnDashAgain, btnErgWeiter }) { c.Margin = new Padding(0); p.Controls.Add(c); }

        ErgZeige(btnErgZurueck, false);

        ergReiter = new ReiterLeiste(); ergReiter.BackColor = UI.Bg; ergReiter.Tipp = tip;
        string[][] r = new string[][] {
            new string[] { "Übersicht", UI.IcoErgebnis, "Punktzahl, Komponenten im Vergleich zur Referenz, wichtigste Befunde und Temperatur." },
            new string[] { "Befunde", UI.IcoWarnung, "Alle Befunde dieser Prüfung mit Zeitpunkten und den nächsten Schritten." },
            new string[] { "Messwerte", UI.IcoSpeed, "Alle Werte des Benchmarks je Komponente, gegen Referenz, letzte Prüfung und andere Geräte." },
            new string[] { "Sensoren", UI.IcoSens, "Temperatur, Takt und Leistung während Benchmark und Lasttest." },
            new string[] { "Energie", UI.IcoBlitz, "Geschätzter Verbrauch, Netzteil, Stromkosten im Jahr, Effizienz und Akku." },
            new string[] { "Verlauf", UI.IcoRefresh, "Alle Prüfungen dieses Geräts im zeitlichen Verlauf." },
            new string[] { "Details", UI.IcoDokument, "Alle Abschnitte des Berichts." } };
        foreach (string[] x in r) { ReiterLeiste.Reiter t = new ReiterLeiste.Reiter(); t.Text = x[0]; t.Symbol = x[1]; t.Tipp = x[2]; ergReiter.Alle.Add(t); }
        Tip(ergReiter, "Ansichten dieser Prüfung. Mit den Pfeiltasten wechseln.");
        ergReiter.Gewaehlt += delegate { if (ergFlaeche != null) { ergFlaeche.Anteil = 1; Bewegung.Stoppe(resultDashboard); } if (curPage == ergebnisPage) content.AutoScrollPosition = new Point(0, 0); OrdneErgebnis(true); };
        p.Controls.Add(ergReiter);

        ergFlaeche = new Leinwand(); ergFlaeche.BackColor = UI.Bg; ergFlaeche.Tipp = tip; ergFlaeche.AccessibleName = "Ergebnis"; ergFlaeche.Zeichner = MaleErgebnis;
        Tip(ergFlaeche, "Werte der gezeigten Prüfung. Tab wechselt zwischen den anklickbaren Feldern, Enter öffnet.");
        txtErgRoh = new TextBox(); txtErgRoh.Multiline = true; txtErgRoh.ReadOnly = true; txtErgRoh.WordWrap = false; txtErgRoh.ScrollBars = ScrollBars.Both; txtErgRoh.BorderStyle = BorderStyle.None; txtErgRoh.Font = new Font("Consolas", 9f); txtErgRoh.Visible = false;
        Tip(txtErgRoh, "Text dieses Abschnitts, wie er im Bericht steht. Markieren und kopieren ist möglich.");
        ergFlaeche.Controls.Add(txtErgRoh); BaueEnergieFelder();
        p.Controls.Add(ergFlaeche);

        if (content != null)
        {
            content.Resize += delegate { if (curPage == ergebnisPage) OrdneErgebnis(); };
            content.ClientSizeChanged += delegate { if (curPage == ergebnisPage) OrdneErgebnis(); };
        }
        return p;
    }

    int MaleErgebnis(Leinwand l, Graphics g, int w)
    {
        ergRohPlatz = Rectangle.Empty; ergPlaetze.Clear();
        if (erg == null) return UI.S(60);
        switch (ergReiter.Wahl)
        {
            case ANS_BEFUNDE: return MaleBefunde(l, g, w);
            case ANS_MESSWERTE: return MaleMesswerte(l, g, w);
            case ANS_SENSOREN: return MaleSensoren(l, g, w);
            case ANS_ENERGIE: return MaleEnergie(l, g, w);
            case ANS_VERLAUF: return MaleVerlauf(l, g, w);
            case ANS_DETAILS: return MaleDetails(l, g, w);
            default: return MaleUebersicht(l, g, w);
        }
    }

    // Lage und Größe aller Teile der Ergebnisseite. neu = true: Inhalt hat sich geändert, sonst nur bei anderer Breite neu malen
    bool ordnetErgebnis;
    void OrdneErgebnis() { OrdneErgebnis(false); }
    // Baut neu auf und hält das genannte Feld an seinem Platz im Fenster: Klappt weiter oben etwas zu, springt der Inhalt sonst weg
    void OrdneUndHalte(string feld)
    {
        int vor = ergFlaeche.LageVon(feld); OrdneErgebnis(true); int nach = ergFlaeche.LageVon(feld);
        if (vor >= 0 && nach >= 0 && vor != nach) content.AutoScrollPosition = new Point(0, Math.Max(0, -content.AutoScrollPosition.Y + nach - vor));
    }
    internal void OrdneErgebnis(bool neu)
    {
        if (resultDashboard == null || ordnetErgebnis) return;
        ordnetErgebnis = true;
        try
        {
            // Die Höhe des Inhalts entscheidet über die Bildlaufleiste, die Leiste über die Breite: höchstens dreimal ordnen
            for (int versuch = 0; versuch < 3; versuch++)
            {
                int w = SeitenBreite(), gap = UI.S(UI.Abstand3);
                Size st = lblDashTitle.PreferredSize, sl = btnErgLauf.PreferredSize, sa = btnDashAgain.PreferredSize, sw = btnErgWeiter.PreferredSize;
                int h = Math.Max(UI.S(36), Math.Max(st.Height, sl.Height)), rx = w;
                int lx = 0; if (ErgSoll(btnErgZurueck)) { Size sz = btnErgZurueck.PreferredSize; btnErgZurueck.SetBounds(0, (h - sz.Height) / 2, sz.Width, sz.Height); lx = sz.Width + UI.S(12); }
                lblDashTitle.Location = new Point(lx, (h - st.Height) / 2);
                btnErgWeiter.SetBounds(rx - sw.Width, (h - sw.Height) / 2, sw.Width, sw.Height); rx -= sw.Width + UI.S(8);
                if (ErgSoll(btnDashAgain)) { btnDashAgain.SetBounds(rx - sa.Width, (h - sa.Height) / 2, sa.Width, sa.Height); rx -= sa.Width + UI.S(8); }
                btnErgLauf.SetBounds(lx + st.Width + UI.S(12), (h - sl.Height) / 2, sl.Width, sl.Height);
                // Im schmalen Fenster nennt der Knopf nur "Referenz"; der Name steht im Hinweis beim Überfahren
                SetzeReferenzKnopf(false); if (rx - btnErgRef.PreferredSize.Width - btnErgLauf.Right < UI.S(190)) SetzeReferenzKnopf(true);
                Size sr = btnErgRef.PreferredSize; btnErgRef.SetBounds(rx - sr.Width, (h - sr.Height) / 2, sr.Width, sr.Height); rx -= sr.Width + UI.S(8);
                int mx = btnErgLauf.Right + UI.S(12); int mb = rx - mx - UI.S(4);
                // Bleibt neben den Knöpfen zu wenig Platz (ab v4.26 mit Zurück), steht die Angabe zu Gerät und Modulen in einer eigenen Zeile
                bool darunter = mb < UI.S(170); if (darunter) lblDashMeta.SetBounds(0, h + UI.S(4), w, UI.S(22)); else lblDashMeta.SetBounds(mx, 0, mb, h);
                int y = h + UI.S(darunter ? 32 : 10);
                ergReiter.SetBounds(0, y, w, UI.S(46)); y += ergReiter.Height + gap;
                bool breiter = ergFlaeche.Width != w; ergFlaeche.Location = new Point(0, y); if (breiter) ergFlaeche.Width = w;
                if (neu || breiter) ergFlaeche.Neu();
                neu = false;
                bool roh = !ergRohPlatz.IsEmpty; if (roh) txtErgRoh.Bounds = ergRohPlatz; ErgZeige(txtErgRoh, roh);
                foreach (Control c in new Control[] { txtWatt, cmbKlasse, txtStdLeer, txtStdVoll, txtPreis }) { Rectangle ep; bool da = ergPlaetze.TryGetValue(c, out ep); if (da && c.Bounds != ep) c.Bounds = ep; ErgZeige(c, da); }
                Size s = new Size(w, y + ergFlaeche.Height + UI.S(4));
                if (resultDashboard.Size != s) resultDashboard.Size = s;
                if (SeitenBreite() == w) break;
            }
        }
        finally { ordnetErgebnis = false; }
    }

    // Gewollte Sichtbarkeit: Visible eines Elements ist falsch, solange seine Seite nicht angezeigt wird, die Seite wird aber
    // auch im Hintergrund geordnet (nach einem Lauf, vor dem ersten Öffnen).
    Dictionary<Control, bool> ergSoll = new Dictionary<Control, bool>();
    void ErgZeige(Control c, bool v) { ergSoll[c] = v; c.Visible = v; }
    internal bool ErgSoll(Control c) { bool v; return !ergSoll.TryGetValue(c, out v) || v; }

    // Grund hinter den Karten: Ergebnis und Vergleich liegen auf der Fensterfarbe, alle anderen Seiten auf einer Karte
    void SetzeSeitengrund()
    {
        if (content == null || contentHost == null) return;
        bool frei = curPage >= 0 && (curPage == ergebnisPage || curPage == vergleichPage);
        content.BackColor = frei ? UI.Bg : UI.Panel; contentHost.BackColor = frei ? UI.Bg : UI.Line;
        foreach (Control c in new Control[] { resultDashboard, ergReiter, ergFlaeche, vglSeite, vglReiter, vglFlaeche }) if (c != null) c.BackColor = UI.Bg;
        foreach (Button b in new Button[] { btnErgZurueck, btnErgLauf, btnErgRef, btnDashAgain, btnErgWeiter, btnVglPlus, btnVglWahl, btnVglWeiter }) if (b != null) b.BackColor = UI.Panel;
        if (txtErgRoh != null) { txtErgRoh.BackColor = Mal.Grund; txtErgRoh.ForeColor = UI.Text; }
        foreach (TextBox t in new TextBox[] { txtWatt, txtStdLeer, txtStdVoll, txtPreis }) if (t != null) { t.BackColor = Mal.Grund; t.ForeColor = UI.Text; }
        if (cmbKlasse != null) { cmbKlasse.BackColor = UI.Panel; cmbKlasse.ForeColor = UI.Text; }
    }

    // Einordnung gegenüber der Referenz, nicht gegenüber einem Durchschnitt: Die Referenz ist ein bestimmter PC
    // (meist ein schneller). Bis v4.01 hieß 32 % unterdurchschnittlich, obwohl nur der Abstand zur Referenz gemeint war.
    public static string RatingWord(double pct)
    {
        if (pct >= 110) return "schneller"; if (pct >= 90) return "gleichauf"; if (pct >= 70) return "etwas langsamer";
        if (pct >= 45) return "langsamer"; return "deutlich langsamer";
    }

    // "Samsung SSD 980 1TB (931,5 GB, NVMe, Healthy); ..." -> eine kurze Pille je Laufwerk
    public static List<string> DiskPills(string disks)
    {
        List<string> res = new List<string>();
        foreach (string part in (disks ?? "").Split(';'))
        {
            string d = part.Trim(); if (d.Length == 0) continue;
            System.Text.RegularExpressions.Match m = System.Text.RegularExpressions.Regex.Match(d, @"^(.*?)\s*\((.*)\)$");
            if (!m.Success) { res.Add(d); continue; }
            // Felder mit ", " trennen: Die Größe selbst enthält ein Dezimalkomma ("1,82 TB")
            string[] f = m.Groups[2].Value.Split(new string[] { ", " }, StringSplitOptions.None);
            string txt = m.Groups[1].Value.Trim();
            if (f.Length > 1 && f[1].Trim().Length > 0 && txt.IndexOf(f[1].Trim(), StringComparison.OrdinalIgnoreCase) < 0) txt += "  ·  " + f[1].Trim();
            if (f.Length > 2 && f[2].Trim().Length > 0 && !f[2].Trim().Equals("Healthy", StringComparison.OrdinalIgnoreCase)) txt += "  ·  " + f[2].Trim();
            res.Add(txt);
        }
        return res;
    }

    // Prozent der Referenz aus der Gruppenzeile des Laufs ("112 %"), sonst NaN
    double GroupRefPct(string g)
    {
        ListViewItem h;
        if (!benchHeads.TryGetValue(g, out h) || h.SubItems.Count < 5) return double.NaN;
        string s = h.SubItems[4].Text.Replace("%", "").Trim();
        double v; return Double.TryParse(s, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.GetCultureInfo("de-DE"), out v) || Double.TryParse(s, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out v) ? v : double.NaN;
    }

    // Gehört der Datenbankeintrag zum Berichtsordner dieses Laufs? Einträge ohne Ordner (importiert, Referenz) passen nie.
    // Bis v4.06 passte ein leerer Ordner auf jeden Lauf (EndsWith("")); dann zeigte die Ergebnisseite den ersten Eintrag.
    public static bool ErgebnisOrdnerPasst(string outDir, string ordner)
    {
        if (String.IsNullOrEmpty(outDir) || String.IsNullOrEmpty(ordner)) return false;
        string a = outDir.Replace('/', '\\').TrimEnd('\\'), b = ordner.Replace('/', '\\').TrimEnd('\\');
        if (b.Length == 0) return false;
        return a.Equals(b, StringComparison.OrdinalIgnoreCase) || a.EndsWith("\\" + b, StringComparison.OrdinalIgnoreCase);
    }

    // "[WARNUNG] RAM: XMP inaktiv ..." -> Stufe, Bereich, Text (Form der Befundliste im Datenbankeintrag)
    public static string[] BefundTeile(string zeile)
    {
        System.Text.RegularExpressions.Match m = System.Text.RegularExpressions.Regex.Match(zeile ?? "", @"^\s*\[([^\]]+)\]\s*([^:]*):\s*(.*)$", System.Text.RegularExpressions.RegexOptions.Singleline);
        if (!m.Success) return new string[] { "", "", (zeile ?? "").Trim() };
        return new string[] { m.Groups[1].Value.Trim().ToUpperInvariant(), m.Groups[2].Value.Trim(), m.Groups[3].Value.Trim() };
    }

    // Befunde nach Dringlichkeit: kritische, Warnungen, Hinweise, jeweils in der Reihenfolge des Laufs
    public static List<string[]> NachDringlichkeit(List<string[]> alle)
    {
        List<string[]> r = new List<string[]>();
        foreach (string stufe in new string[] { "KRITISCH", "WARNUNG", "INFO" })
            foreach (string[] b in alle) if (b != null && b.Length >= 3 && b[0] == stufe) r.Add(b);
        return r;
    }

    // Ordner eines Datenbankeintrags auf diesem Datenträger (wie OpenEntry): relativ zum Datenordner, sonst der
    // gleichnamige Ordner unter Berichte; leer, wenn es ihn nicht gibt
    string EintragOrdner(DbEntry e)
    {
        if (e == null || e.Ordner.Length == 0) return "";
        try
        {
            string dir = System.IO.Path.IsPathRooted(e.Ordner) ? e.Ordner : System.IO.Path.Combine(dataDir, e.Ordner);
            if (!Directory.Exists(dir)) { string alt = System.IO.Path.Combine(System.IO.Path.Combine(dataDir, "Berichte"), System.IO.Path.GetFileName(e.Ordner.TrimEnd('\\', '/'))); if (Directory.Exists(alt)) dir = alt; }
            return Directory.Exists(dir) ? dir : "";
        }
        catch { return ""; }
    }

    // Ergebnis aus einem Datenbankeintrag. Prozentwerte je Gruppe und der Name der Referenz stehen ab v4.08 im Feld
    // Vergleich; bei älteren Läufen holt Vervollstaendige sie aus dem Bericht.
    internal ErgebnisDaten ErgebnisAusEintrag(DbEntry e)
    {
        ErgebnisDaten d = new ErgebnisDaten();
        d.Eintrag = e; d.NK = e.NK; d.NW = e.NW; d.NI = e.NI; d.Score = (int)e.OverallScore; d.Datum = e.Datum;
        List<string[]> alle = new List<string[]>();
        foreach (string z in e.BefundListe) alle.Add(BefundTeile(z));
        d.Befunde = NachDringlichkeit(alle);
        foreach (KeyValuePair<string, double> kv in e.GruppenPct) d.Pct[kv.Key] = kv.Value;
        d.HatVergleich = e.GruppenPct.Count > 0; d.RefName = e.RefName;
        d.Ordner = EintragOrdner(e);
        SetzeErgebnisDateien(d);
        return d;
    }

    static void SetzeErgebnisDateien(ErgebnisDaten d)
    {
        if (d.Ordner.Length == 0 || !Directory.Exists(d.Ordner)) return;
        string html = System.IO.Path.Combine(d.Ordner, "Diagnosebericht.html"); if (File.Exists(html)) d.Html = html;
        d.Ki = LaufBericht.Laufdatei(d.Ordner); if (d.Ki.Length > 0) return;
        try { foreach (string k in Directory.GetFiles(d.Ordner, "KI-Analyse_*.txt")) if (k.IndexOf("Kurz", StringComparison.OrdinalIgnoreCase) < 0) { d.Ki = k; break; } } catch { }
    }

    // Ergebnis des eben beendeten Laufs: Zähler, Befunde und Prozentwerte aus der Laufansicht, Hardware und Messwerte aus
    // dem Datenbankeintrag dieses Laufs (falls geschrieben)
    ErgebnisDaten ErgebnisAusLauf(DbEntry e)
    {
        ErgebnisDaten d = new ErgebnisDaten();
        d.Eintrag = e; d.VomLauf = true; d.NK = nK; d.NW = nW; d.NI = nI; d.Score = e != null ? (int)e.OverallScore : 0;
        d.Datum = e != null ? e.Datum : DateTime.Now.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture);
        List<string[]> alle = new List<string[]>();
        if (lvFind != null)
            foreach (ListViewItem it in lvFind.Items)
                alle.Add(new string[] { it.SubItems[0].Text.ToUpperInvariant(), it.SubItems.Count > 1 ? it.SubItems[1].Text : "", it.SubItems.Count > 2 ? it.SubItems[2].Text : "" });
        d.Befunde = NachDringlichkeit(alle);
        foreach (string g in resGruppen) { double p = GroupRefPct(g); if (!double.IsNaN(p)) d.Pct[g] = p; }
        d.HatVergleich = d.Pct.Count > 0;
        d.RefName = e != null ? e.RefName : "";
        d.Html = htmlPath ?? ""; d.Ordner = outDir ?? ""; d.Ki = kiPath ?? "";
        if (runStarted != DateTime.MinValue) d.Dauer = LaufDauerText(DateTime.Now - runStarted);
        return d;
    }

    // Dauer eines Laufs: "1:05:12 Std." ab einer Stunde, sonst "mm:ss Min." (bis v4.10 {0:mm\:ss}: nur 0 bis 59 Minuten)
    public static string LaufDauerText(TimeSpan t)
    {
        if (t < TimeSpan.Zero) t = TimeSpan.Zero;
        CultureInfo inv = CultureInfo.InvariantCulture;
        if (t.TotalHours >= 1) return String.Format(inv, "{0}:{1:00}:{2:00} Std.", (int)Math.Floor(t.TotalHours), t.Minutes, t.Seconds);
        return String.Format(inv, "{0:00}:{1:00} Min.", t.Minutes, t.Seconds);
    }

    // Zeitpunkt eines Datenbankeintrags; MinValue, wenn er nicht lesbar ist
    public static DateTime DatumVon(string datum)
    {
        DateTime t;
        return DateTime.TryParseExact((datum ?? "").Trim(), new string[] { "yyyy-MM-dd HH:mm:ss", "yyyy-MM-dd HH:mm", "yyyy-MM-dd" }, CultureInfo.InvariantCulture, DateTimeStyles.None, out t) ? t : DateTime.MinValue;
    }
    // Tag und Monat; mit Jahr, sobald der Vergleichstag in einem anderen Jahr liegt
    internal static string TagKurz(DateTime t, DateTime gegen) { return t.ToString(t.Year == gegen.Year ? "dd.MM." : "dd.MM.yy", CultureInfo.InvariantCulture); }
    // Tag eines Laufs in einer nach Datum geordneten Reihe: alle mit Jahr, wenn die Reihe über einen Jahreswechsel geht
    static string TagInReihe(List<DbEntry> reihe, int n) { DateTime a = DatumVon(reihe[0].Datum), z = DatumVon(reihe[reihe.Count - 1].Datum), t = DatumVon(reihe[n].Datum); return TagKurz(t, a.Year == z.Year ? t : t.Year == a.Year ? z : a); }
    static string TagText(DateTime t) { return t.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture); }

    // "Diagnose (schnell) + Benchmark (CPU, Disk) + Reparatur (Zeit), schneller Modus" -> "Diagnose, Benchmark, Wartung"
    public static string ModuleKurz(string module)
    {
        List<string> r = new List<string>();
        foreach (string teil in System.Text.RegularExpressions.Regex.Replace(module ?? "", @"\([^)]*\)", "").Split('+'))
        {
            string t = teil.Split(',')[0].Trim(); if (t == "Reparatur") t = "Wartung";
            if (t.Length > 0 && !r.Contains(t)) r.Add(t);
        }
        return String.Join(", ", r.ToArray());
    }

    // Grafikchip ohne Hersteller und Schutzzeichen: "AMD Radeon RX 6800" -> "Radeon RX 6800"
    public static string GpuKurz(string gpu)
    {
        string s = System.Text.RegularExpressions.Regex.Replace(gpu ?? "", @"\((R|TM|r|tm)\)", "");
        s = System.Text.RegularExpressions.Regex.Replace(s, @"\b(NVIDIA|AMD|Intel|Qualcomm)\b\s*", "");
        return System.Text.RegularExpressions.Regex.Replace(s, @"\s+", " ").Trim();
    }

    // Läufe desselben Geräts, ältester zuerst. Referenzen und Einträge ohne Zuordnung stehen für sich allein.
    List<DbEntry> LaeufeVon(DbEntry e)
    {
        List<DbEntry> r = new List<DbEntry>();
        if (e == null) return r;
        if (!e.IsReference && !String.IsNullOrEmpty(e.GeraetKey)) foreach (DbEntry x in db) if (!x.IsReference && x.GeraetKey == e.GeraetKey) r.Add(x);
        if (!r.Contains(e)) r.Add(e);
        r.Sort(delegate(DbEntry a, DbEntry b) { int c = String.Compare(a.Datum, b.Datum, StringComparison.Ordinal); return c != 0 ? c : String.Compare(a.Path, b.Path, StringComparison.Ordinal); });
        return r;
    }

    // Füllt, was erst die Anzeige braucht: Bericht aus dem Ordner, alle Befunde mit Erklärung, Läufe des Geräts, Lauf davor
    void Vervollstaendige(ErgebnisDaten d)
    {
        if (d == null || d.Voll) return;
        d.Voll = true; LaufBericht b = d.Bericht;
        if (d.Pct.Count == 0 && b.Gruppen.Count > 0) { foreach (KeyValuePair<string, double> kv in b.Gruppen) d.Pct[kv.Key] = kv.Value; d.HatVergleich = true; }
        if (d.RefName.Length == 0) d.RefName = b.RefName;
        if (d.NK < 0 && b.NK >= 0) { d.NK = b.NK; d.NW = b.NW; d.NI = b.NI; }
        // Der Bericht nennt alle Befunde; der Datenbankeintrag älterer Läufe höchstens die wichtigsten. Stehen im Bericht
        // Platzhalter statt Namen, gewinnt eine gleich lange Liste der Datenbank.
        List<string[]> alle = d.Befunde;
        if (b.Befunde.Count > alle.Count || (b.Befunde.Count == alle.Count && !b.Anonym && !d.VomLauf)) alle = NachDringlichkeit(b.Befunde);
        d.Befunde = alle; d.Infos.Clear();
        foreach (string[] z in alle) d.Infos.Add(BefundHilfe.Erklaere(z[0], z[1], z[2]));
        BefundHilfe.Buendle(d.Infos);
        if (d.Dauer.Length == 0 && b.Dauer.Length > 0) { TimeSpan t; if (TimeSpan.TryParse(b.Dauer, CultureInfo.InvariantCulture, out t)) d.Dauer = LaufDauerText(t); }
        d.Laeufe = LaeufeVon(d.Eintrag);
        int i = d.Eintrag != null ? d.Laeufe.IndexOf(d.Eintrag) : -1;
        d.Vor = i > 0 ? d.Laeufe[i - 1] : null; d.VorBench = null;
        for (int k = i - 1; k >= 0; k--) if (d.Laeufe[k].OverallScore > 0) { d.VorBench = d.Laeufe[k]; break; }
        // Befunde des letzten Laufs davor mit Diagnose: Nur dort lässt sich sagen, ob ein Befund neu ist
        d.VorBefunde = null;
        for (int k = i - 1; k >= 0; k--)
        {
            if (d.Laeufe[k].Module.IndexOf("Diagnose", StringComparison.OrdinalIgnoreCase) < 0) continue;
            List<string[]> vb = new List<string[]>(); foreach (string z in d.Laeufe[k].BefundListe) vb.Add(BefundTeile(z));
            if (vb.Count == 0) { string o = EintragOrdner(d.Laeufe[k]); if (o.Length > 0) vb = LaufBericht.Lade(o, d.Laeufe[k].Platzhalter).Befunde; }
            if (vb.Count == 0) continue;
            d.VorBefunde = new Dictionary<string, bool>(); d.VorDiagnose = d.Laeufe[k];
            foreach (string[] z in vb) d.VorBefunde[BefundHilfe.Schluessel(z[1], z[2])] = true;
            break;
        }
    }

    // Eintrag in der Seitenleiste: die Punktzahl dieses PCs als Pille. Ab v4.22 immer sichtbar, weil er auch zu den Läufen
    // anderer Geräte führt (bis v4.21 erst mit einem Ergebnis dieses PCs, daneben der eigene Eintrag Datenbank).
    void SetzeErgebnisNav()
    {
        if (navErgebnis == null) return;
        ErgebnisDaten d = ergEigen; bool da = d != null;
        string h = da && d.Score > 0 ? d.Score.ToString("N0", Mal.De) : "";
        if (navErgebnis.Hint != h) { navErgebnis.Hint = h; navErgebnis.Invalidate(); }
        Tip(navErgebnis, !da ? "Ergebnisse aller gespeicherten Geräte ansehen, vergleichen und verwalten. Von diesem PC gibt es noch keine Prüfung." : "Ergebnisse aller Geräte ansehen und vergleichen. Zuerst erscheint " + (d.VomLauf ? "die soeben abgeschlossene Prüfung" : "die letzte Prüfung dieses PCs aus der Datenbank") + " (" + DatumKurz(d.Datum) + ").");
    }

    // Letzter Lauf dieses PCs aus der Datenbank als Ergebnis (nach dem Programmstart, nach Änderungen an der Datenbank
    // und nach einem Lauf ohne Ergebnisseite). Ein Ergebnis des eben beendeten Laufs bleibt stehen, ebenso ein anderer
    // Lauf, der gerade gezeigt wird, solange es ihn noch gibt.
    internal void LadeErgebnisAusDatenbank()
    {
        if (running) return;
        bool eigenGezeigt = erg == null || Object.ReferenceEquals(erg, ergEigen);
        if (ergEigen == null || !ergEigen.VomLauf)
        {
            DbEntry e = GetCurrentPcLastRun();
            ergEigen = e != null ? ErgebnisAusEintrag(e) : null;
        }
        else if (ergEigen.Eintrag != null) { foreach (DbEntry x in db) if (x.Path == ergEigen.Eintrag.Path) { ergEigen.Eintrag = x; break; } ergEigen.Voll = false; }
        if (!eigenGezeigt)
        {
            DbEntry neu = null; if (erg.Eintrag != null) foreach (DbEntry x in db) if (x.Path == erg.Eintrag.Path) { neu = x; break; }
            erg = neu != null ? ErgebnisAusEintrag(neu) : ergEigen;
        }
        else erg = ergEigen;
        ergVeraltet = erg != null; ergBewegung = false;
        SetzeErgebnisNav();
        if (curPage == ergebnisPage && ergebnisPage >= 0)
        {
            if (erg == null) ShowPage(9);
            else { FuelleErgebnis(); ZeigeGerStand(); }
        }
    }

    // Öffnet die Ergebnisseite mit dem letzten Lauf dieses PCs (Seitenleiste, Startseite, Kasten auf der Seite Benchmark)
    internal void ZeigeLetztesErgebnis()
    {
        if (running) return;
        if (ergEigen == null) LadeErgebnisAusDatenbank();
        if (ergEigen == null || ergebnisPage < 0) return;
        ergWeg.Clear();
        if (!Object.ReferenceEquals(erg, ergEigen)) { WechsleLauf(ergEigen); ergReiter.Setze(ANS_UEBERSICHT); }
        SetzeZurueck(); ShowPage(ergebnisPage);
    }

    void WechsleLauf(ErgebnisDaten d)
    {
        erg = d; ergVeraltet = true; ergBewegung = false; ergBefund = 0; ergBuendelAuf = false; ergAbschnitt = -1; ergKomponente = "CPU"; ergLaufwerk = ""; ergMess = ""; ergFilter = ""; ergSensorLast = true; ergRohtext = false;
    }

    // Öffnet einen beliebigen Lauf der Datenbank in der Ergebnisseite; ansicht < 0 behält den gewählten Reiter
    internal void ZeigeLauf(DbEntry e, int ansicht)
    {
        if (running || e == null || ergebnisPage < 0) return;
        if (erg == null || erg.Eintrag == null || erg.Eintrag.Path != e.Path || curPage != ergebnisPage) MerkeWeg();
        if (erg == null || erg.Eintrag == null || erg.Eintrag.Path != e.Path)
            WechsleLauf(ergEigen != null && ergEigen.Eintrag != null && ergEigen.Eintrag.Path == e.Path ? ergEigen : ErgebnisAusEintrag(e));
        ZeigeGewaehlten(ansicht);
    }

    void ZeigeGewaehlten(int ansicht)
    {
        if (ansicht >= 0) { ergReiter.Setze(ansicht); ergVeraltet = true; }
        SetzeZurueck();
        if (curPage == ergebnisPage) { content.AutoScrollPosition = new Point(0, 0); FuelleErgebnis(); SetzeNavWahl(); }
        else ShowPage(ergebnisPage);
    }

    // Weg zurück (ab v4.26): Wer aus einem Diagramm, der Liste oder dem Vergleich einen anderen Lauf öffnet, kommt mit dem Knopf
    // Zurück an dieselbe Stelle. Von anderen Seiten (Start, Alle Geräte) und über den Eintrag Ergebnisse beginnt der Weg neu.
    class ErgStation { public string Pfad = ""; public int Ansicht, Bildlauf; public bool Vergleich; }
    List<ErgStation> ergWeg = new List<ErgStation>();
    void MerkeWeg()
    {
        ErgStation s = new ErgStation();
        if (curPage == vergleichPage && vergleichPage >= 0 && dbHaken.Count > 1) s.Vergleich = true;
        else if (curPage == ergebnisPage && erg != null) { s.Pfad = erg.Eintrag != null ? erg.Eintrag.Path : ""; s.Ansicht = ergReiter.Wahl; s.Bildlauf = -content.AutoScrollPosition.Y; }
        else { ergWeg.Clear(); return; }
        ergWeg.Add(s); if (ergWeg.Count > 30) ergWeg.RemoveAt(0);
    }

    // Lauf einer Station; leerer Pfad = Lauf dieses PCs, der nicht in der Datenbank steht. null, wenn es ihn nicht mehr gibt
    ErgebnisDaten StationDaten(ErgStation s)
    {
        if (ergEigen != null && (ergEigen.Eintrag != null ? ergEigen.Eintrag.Path : "") == s.Pfad) return ergEigen;
        foreach (DbEntry e in db) if (e.Path == s.Pfad) return ErgebnisAusEintrag(e);
        return null;
    }

    internal void ErgZurueck()
    {
        if (running || ergebnisPage < 0) return;
        while (ergWeg.Count > 0)
        {
            ErgStation s = ergWeg[ergWeg.Count - 1]; ergWeg.RemoveAt(ergWeg.Count - 1);
            if (s.Vergleich) { if (AktuelleEintraege(vglLaeufe).Count < 2) continue; SetzeVergleich(new List<DbEntry>(vglLaeufe), false); return; }
            ErgebnisDaten d = StationDaten(s); if (d == null) continue;      // inzwischen entfernt: die Station davor
            WechsleLauf(d); ZeigeGewaehlten(s.Ansicht); content.AutoScrollPosition = new Point(0, s.Bildlauf); return;
        }
        SetzeZurueck(); OrdneErgebnis();
    }

    void SetzeZurueck()
    {
        if (btnErgZurueck == null) return;
        bool da = ergWeg.Count > 0; ErgZeige(btnErgZurueck, da); if (!da) return;
        ErgStation s = ergWeg[ergWeg.Count - 1]; string ziel = "zur vorher gezeigten Prüfung";
        if (s.Vergleich) ziel = "zum Vergleich"; else foreach (DbEntry e in db) if (e.Path == s.Pfad) ziel = "zur Prüfung vom " + DatumKurz(e.Datum) + " (" + e.DisplayName + ")";
        Tip(btnErgZurueck, "Zurück " + ziel + ".");
    }

    // Lauf eines anderen Geräts: ohne "Erneut messen" und ohne das Netzteil dieses PCs
    internal bool ErgFremd { get { return erg != null && !Object.ReferenceEquals(erg, ergEigen) && (ergEigen == null || ergEigen.Eintrag == null || erg.Eintrag == null || ergEigen.Eintrag.GeraetKey != erg.Eintrag.GeraetKey); } }
    void SetzeNavWahl()
    {
        for (int k = 0; k < nav.Count; k++) nav[k].Selected = k == curPage;
        // Ergebnis, Vergleich und die Tabelle aller Geräte gehören zu einem Eintrag
        if (navErgebnis != null) navErgebnis.Selected = curPage == 9 || GerSeite;
        ZeigeGerStand();
    }

    // Auswahl eines Laufs desselben Geräts, neuester zuerst
    internal ContextMenu LaufMenue()
    {
        ContextMenu m = new ContextMenu(); if (erg == null) return m;
        List<DbEntry> l = erg.Laeufe; int n = 0;
        for (int i = l.Count - 1; i >= 0 && n < 25; i--, n++)
        {
            DbEntry e = l[i]; string t = DatumKurz(e.Datum), k = ModuleKurz(e.Module);
            if (e.OverallScore > 0) t += "   " + e.OverallScore.ToString("N0", Mal.De) + " Punkte";
            if (k.Length > 0) t += "   " + k;
            MenuItem mi = new MenuItem(t, delegate { ZeigeLauf(e, -1); }); mi.Checked = erg.Eintrag != null && e.Path == erg.Eintrag.Path; mi.RadioCheck = true; m.MenuItems.Add(mi);
        }
        if (l.Count > n) m.MenuItems.Add(new MenuItem(String.Format("{0} weitere in der Geräteliste ...", l.Count - n), delegate { OeffneGeraete(DbKey(erg.Eintrag)); }));
        if (n > 0) m.MenuItems.Add(new MenuItem("-"));
        m.MenuItems.Add(new MenuItem("Prüfung eines anderen Geräts wählen ...", delegate { OeffneGeraete(); }));
        return m;
    }
    void ZeigeLaufwahl() { if (erg != null) LaufMenue().Show(btnErgLauf, new Point(0, btnErgLauf.Height + UI.S(2))); }

    // "Erneut messen": derselbe Weg wie der Startknopf. Ist kein Modul angehakt (Ergebnis aus der Datenbank nach dem
    // Programmstart), werden die messenden Module des gezeigten Laufs angehakt; Wartung und Optimierung nie von selbst.
    void ErneutMessen()
    {
        if (running) return;
        if (SelectedModules().Count == 0)
        {
            string m = erg != null && erg.Eintrag != null ? erg.Eintrag.Module : "";
            bool etwas = false;
            string[] namen = new string[] { "Diagnose", "Benchmark", "Lasttest" };
            for (int i = 0; i < namen.Length; i++) if (m.IndexOf(namen[i], StringComparison.OrdinalIgnoreCase) >= 0) { nav[i + 1].Checked = true; etwas = true; }
            if (!etwas) nav[2].Checked = true;
        }
        StartRun();
    }

    // Zeigt die Ergebnisseite nach einem Lauf. Bogen und Balken laufen dabei einmal auf ihren Wert (ab v4.07), bei jeder
    // späteren Rückkehr steht sofort der Endstand (ab v4.08).
    void ZeigeErgebnis()
    {
        if (resultDashboard == null || ergebnisPage < 0) return;
        ShowPage(ergebnisPage);
        contentHost.Visible = true; if (foot != null) foot.Visible = true;
    }

    // Die Werte selbst stehen schon fest; ohne Bewegung (Einstellungen, Remotesitzung) erscheint sofort der Endstand.
    void StarteErgebnisBewegung()
    {
        Bewegung.Starte(resultDashboard, Bewegung.DauerErgebnis, delegate(double t) { ergFlaeche.Anteil = t; ergFlaeche.NurMalen(); });
    }

    // Beim Wechsel auf die Seite (aus ShowPage): Inhalt nur aufbauen, wenn sich das Ergebnis geändert hat
    void ErgebnisSeiteGezeigt()
    {
        if (erg == null) return;
        if (ergVeraltet) FuelleErgebnis(); else OrdneErgebnis();
        if (ergBewegung) { ergBewegung = false; StarteErgebnisBewegung(); }
    }

    // Nach einem Lauf: Ergebnis aus dem Lauf übernehmen und die Seite aufbauen; die Bewegung startet beim Anzeigen
    void PopulateResultDashboard()
    {
        ReloadDb();
        DbEntry e = null;
        if (!String.IsNullOrEmpty(outDir))
            foreach (DbEntry dbe in db) { if (ErgebnisOrdnerPasst(outDir, dbe.Ordner)) { e = dbe; break; } }
        ergEigen = ErgebnisAusLauf(e); ergWeg.Clear(); SetzeZurueck();
        WechsleLauf(ergEigen); ergReiter.Setze(ANS_UEBERSICHT);
        FuelleErgebnis();
        ergBewegung = true;
        SetzeErgebnisNav();
        FuelleLetztesErgebnis();
    }

    void FuelleErgebnis()
    {
        if (erg == null || resultDashboard == null) return;
        ergVeraltet = false; ergebnisAufbauten++;
        Vervollstaendige(erg); WendeReferenzAn(erg);
        SetText(btnErgLauf, DatumKurz(erg.Datum) + "  \u25BE");
        string m = ModuleKurz(erg.Eintrag != null ? erg.Eintrag.Module : erg.Bericht.Module);
        SetText(lblDashMeta, erg.Name + (m.Length > 0 ? ", " + m : "") + (erg.Dauer.Length > 0 ? " in " + erg.Dauer : ""));
        Tip(lblDashMeta, lblDashMeta.Text + (erg.Bericht.Version.Length > 0 ? ". Gemessen mit Version " + erg.Bericht.Version + "." : "."));
        ErgZeige(btnDashAgain, !ErgFremd);
        ReiterLeiste.Reiter rb = ergReiter.Alle[ANS_BEFUNDE]; int n = erg.Wichtig; rb.Zahl = n > 0 ? n.ToString(Mal.De) : ""; rb.Stufe = erg.NK > 0 ? "crit" : "warn"; ergReiter.Invalidate();
        SetzeSeitengrund();
        OrdneErgebnis(true);
    }

    // Prozent der Referenz für eine Gruppe des gezeigten Ergebnisses, sonst NaN
    double ErgPct(string g) { double p; return erg != null && erg.Pct.TryGetValue(g, out p) ? p : double.NaN; }
}
