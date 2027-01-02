// Startseite mit Steckbrief und Schnellprüfungen (Teilklasse DiagGui)
public partial class DiagGui
{
    // ============================================================ Startseite (ab v3.72)
    class QuickFixItem
    {
        public string Level = "ok", Badge = "", Title = "", Desc = "", ButtonText = "", Tip = "";
        public Action Action;
    }


    Control BuildStartPage()
    {
        Panel f = new Panel(); f.Dock = DockStyle.Fill; f.BackColor = UI.Panel; f.AutoScroll = true;
        BuildStartContent(f);
        return f;
    }

    DbEntry GetCurrentPcLastRun()
    {
        DbEntry newest = null;
        DateTime newestDt = DateTime.MinValue;
        string curPc = Environment.MachineName;
        foreach (DbEntry e in db)
        {
            bool isThisPc = false;
            if (!String.IsNullOrEmpty(e.Computer) && (String.Equals(e.Computer, curPc, StringComparison.OrdinalIgnoreCase) || e.Computer.StartsWith(curPc + "_", StringComparison.OrdinalIgnoreCase)))
                isThisPc = true;
            else if (!String.IsNullOrEmpty(e.Name) && String.Equals(e.Name, curPc, StringComparison.OrdinalIgnoreCase))
                isThisPc = true;

            if (isThisPc)
            {
                DateTime dt;
                if (DateTime.TryParse(e.Datum, CultureInfo.CurrentCulture, DateTimeStyles.None, out dt) ||
                    DateTime.TryParseExact(e.Datum, "yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture, DateTimeStyles.None, out dt) ||
                    DateTime.TryParseExact(e.Datum, "yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out dt) ||
                    DateTime.TryParseExact(e.Datum, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out dt))
                {
                    if (dt > newestDt) { newestDt = dt; newest = e; }
                }
                else if (newest == null)
                {
                    newest = e;
                }
            }
        }
        return newest;
    }

    // Kinder entfernen und freigeben, Hinweise beim Überfahren vorher lösen (der ToolTip hält sonst jedes Element fest).
    // Bis v4.10 nur Controls.Clear(): Bei jedem ReloadDb blieben die alten Elemente samt Fensterhandles bestehen.
    void EntferneKinder(Control parent)
    {
        while (parent.Controls.Count > 0)
        {
            Control c = parent.Controls[parent.Controls.Count - 1];
            parent.Controls.RemoveAt(parent.Controls.Count - 1);
            LoeseTips(c);
            c.Dispose();
        }
    }

    void LoeseTips(Control c)
    {
        tip.SetToolTip(c, null);
        foreach (Control k in c.Controls) LoeseTips(k);
    }

    void BuildStartContent(Panel f)
    {
        f.SuspendLayout();
        EntferneKinder(f);
        DbEntry lastRunThisPc = GetCurrentPcLastRun();
        if (lastRunThisPc == null)
        {
            BuildStartPageA(f);
        }
        else
        {
            BuildStartPageB(f, lastRunThisPc);
        }
        f.ResumeLayout(true);
    }

    void BuildStartPageA(Panel f)
    {
        FlowLayoutPanel p = new FlowLayoutPanel();
        p.FlowDirection = FlowDirection.TopDown;
        p.WrapContents = false;
        p.AutoSize = true;
        p.BackColor = UI.Panel;
        p.Margin = new Padding(0);
        p.Padding = new Padding(0);

        // 1. Kopfbereich, darunter die Karte dieses PCs mit der Zeichnung
        FlowLayoutPanel leftHead = new FlowLayoutPanel();
        leftHead.AutoSize = true;
        leftHead.FlowDirection = FlowDirection.TopDown;
        leftHead.WrapContents = false;
        leftHead.BackColor = UI.Panel;
        leftHead.Margin = new Padding(0, 0, 0, UI.S(14));

        Label lblTitle = Lbl("Willkommen bei Leos Minibench", 15.5f, true, UI.Text);
        lblTitle.Margin = new Padding(0, 0, 0, UI.S(6));
        leftHead.Controls.Add(lblTitle);

        Label lblDesc = Lbl("Diagnose, Leistungsmessung und Wartung für diesen PC. Unten eine Aufgabe oder links einzelne Module wählen und die Prüfung unten rechts starten. Das Ergebnis enthält alle Befunde und Messwerte.", 9.25f, false, UI.Muted);
        lblDesc.MaximumSize = new Size(UI.S(760), 0);
        lblDesc.Margin = new Padding(0, 0, 0, UI.S(10));
        leftHead.Controls.Add(lblDesc);

        FlowLayoutPanel statusRow = new FlowLayoutPanel();
        statusRow.AutoSize = true;
        statusRow.WrapContents = false;
        statusRow.BackColor = UI.Panel;
        statusRow.Margin = new Padding(0);

        Label dot1 = Lbl("● ", 9f, true, UI.Ok); dot1.Margin = new Padding(0);
        Label txt1 = Lbl("Diagnose liest nur   ", 8.75f, false, UI.Muted); txt1.Margin = new Padding(0);
        Label dot2 = Lbl("● ", 9f, true, UI.Warn); dot2.Margin = new Padding(UI.S(8), 0, 0, 0);
        Label txt2 = Lbl("Änderungen sind gekennzeichnet und protokolliert", 8.75f, false, UI.Muted); txt2.Margin = new Padding(0);
        Tip(dot1, "Diagnose und Benchmark lesen nur Systemeigenschaften und verändern keine Einstellungen.");
        Tip(txt1, "Diagnose und Benchmark lesen nur Systemeigenschaften und verändern keine Einstellungen.");
        Tip(dot2, "Wartungs- und Optimierungsmaßnahmen sind gekennzeichnet und werden protokolliert. Einstellungen lassen sich einzeln zurücknehmen, Eingriffe sichert der Wiederherstellungspunkt ab.");
        Tip(txt2, "Wartungs- und Optimierungsmaßnahmen sind gekennzeichnet und werden protokolliert. Einstellungen lassen sich einzeln zurücknehmen, Eingriffe sichert der Wiederherstellungspunkt ab.");
        statusRow.Controls.Add(dot1); statusRow.Controls.Add(txt1); statusRow.Controls.Add(dot2); statusRow.Controls.Add(txt2);
        leftHead.Controls.Add(statusRow);
        p.Controls.Add(leftHead);
        startPc = StartPcKarte(null); p.Controls.Add(startPc);

        // 2. Aufgabenkarten
        Label lblStartHead = Lbl("Aufgabe wählen", 11.5f, true, UI.Text);
        lblStartHead.Margin = new Padding(0, UI.S(4), 0, UI.S(8));
        Tip(lblStartHead, "Eine Aufgabe wählen oder links einzelne Module auswählen.");
        p.Controls.Add(lblStartHead);

        TableLayoutPanel tasksGrid = new TableLayoutPanel();
        tasksGrid.Width = UI.S(UI.StartGruppenbreite);
        tasksGrid.Height = UI.S(215);
        tasksGrid.ColumnCount = 4;
        tasksGrid.RowCount = 1;
        tasksGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25f));
        tasksGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25f));
        tasksGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25f));
        tasksGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25f));
        tasksGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
        tasksGrid.Margin = new Padding(0, 0, 0, UI.S(16));

        StartTaskCard c1 = new StartTaskCard("PC prüfen", "Hardware, Treiber, Leistung und Stabilität prüfen. Ergebnis ist ein ausführlicher Bericht.", "Diagnose, Bench., Last.", "Lesen", "ok", UI.IcoDiag, true);
        c1.Dock = DockStyle.Fill; c1.Margin = new Padding(0, 0, UI.S(10), 0);
        Tip(c1, "Startet Diagnose, Benchmark und Lasttest zur vollständigen Überprüfung von Hardware, Leistung und Stabilität.");
        c1.CardClicked += delegate { SelectTask("PC prüfen"); };

        StartTaskCard c2 = new StartTaskCard("Leistung messen", "Prozessor, Speicher, Grafik und Laufwerke messen und mit anderen Systemen vergleichen.", "Benchmark · ca. 7 Min.", "Lesen", "ok", UI.IcoSpeed, false);
        c2.Dock = DockStyle.Fill; c2.Margin = new Padding(0, 0, UI.S(10), 0);
        Tip(c2, "Startet den Leistungsbenchmark für CPU, RAM, Grafikkarte und Datenträger.");
        c2.CardClicked += delegate { SelectTask("Leistung messen"); };

        StartTaskCard c3 = new StartTaskCard("Stabilität prüfen", "Volllast mit Temperatur, Takt und Fehlerprüfung. Erkennt Überhitzung und Instabilität.", "Lasttest · ab 2 Min.", "Lesen", "ok", UI.IcoFlame, false);
        c3.Dock = DockStyle.Fill; c3.Margin = new Padding(0, 0, UI.S(10), 0);
        Tip(c3, "Startet den Stabilitätstest unter Volllast zur Erkennung von Überhitzung und Instabilitäten.");
        c3.CardClicked += delegate { SelectTask("Stabilität prüfen"); };

        StartTaskCard c4 = new StartTaskCard("Warten und optimieren", "Reparieren, bereinigen und Einstellungen optimieren. Jede Änderung wird protokolliert.", "Wartung, Optimierung", "Ändert", "warn", UI.IcoWartung, false);
        c4.Dock = DockStyle.Fill; c4.Margin = new Padding(0);
        Tip(c4, "Startet Wartung und Optimierung zur Systembereinigung und Leistungsverbesserung.");
        c4.CardClicked += delegate { SelectTask("Warten und optimieren"); };

        tasksGrid.Controls.Add(c1, 0, 0);
        tasksGrid.Controls.Add(c2, 1, 0);
        tasksGrid.Controls.Add(c3, 2, 0);
        tasksGrid.Controls.Add(c4, 3, 0);
        p.Controls.Add(tasksGrid);

        // 3. Erklärbereich. Die Karte Werkzeuge daneben ist ab v4.23 weg: Sie wiederholte Einträge der Seitenleiste.
        Panel cardSteps = new Panel();
        cardSteps.Size = new Size(UI.S(UI.StartGruppenbreite), UI.S(118));
        cardSteps.BackColor = UI.Panel;
        cardSteps.Padding = new Padding(UI.S(14), UI.S(12), UI.S(14), UI.S(12));
        cardSteps.Margin = new Padding(0, 0, 0, UI.S(16));
        cardSteps.Paint += delegate(object sender, PaintEventArgs pe) {
            pe.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (GraphicsPath path = UI.Round(new RectangleF(0.5f, 0.5f, cardSteps.Width - 1.5f, cardSteps.Height - 1.5f), UI.SF(8)))
            using (Pen pen = new Pen(UI.Line)) pe.Graphics.DrawPath(pen, path);
        };

        Label lblStpHead = Lbl("Ablauf einer Prüfung", 10.5f, true, UI.Text);
        lblStpHead.Dock = DockStyle.Top;
        lblStpHead.Height = UI.S(24);
        Tip(lblStpHead, "Die drei Schritte einer Prüfung.");
        cardSteps.Controls.Add(lblStpHead);

        TableLayoutPanel stepCols = new TableLayoutPanel();
        stepCols.Dock = DockStyle.Fill;
        stepCols.ColumnCount = 3;
        stepCols.RowCount = 1;
        stepCols.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3f));
        stepCols.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3f));
        stepCols.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.4f));

        string[][] stepData = new string[][] {
            new string[] { "1", "Ablauf wählen", "In der linken Leiste auswählen, mehrere sind kombinierbar. Die zugehörige Seite zeigt die Optionen." },
            new string[] { "2", "Starten", "Startknopf unten rechts. Die Fußleiste nennt vorab die geschätzte Gesamtdauer." },
            new string[] { "3", "Ergebnis lesen", "Erscheint nach Abschluss im Programmfenster. Befunde sind nach Dringlichkeit sortiert." }
        };

        for (int i = 0; i < 3; i++)
        {
            FlowLayoutPanel sp = new FlowLayoutPanel();
            sp.Dock = DockStyle.Fill;
            sp.FlowDirection = FlowDirection.TopDown;
            sp.WrapContents = false;
            sp.BackColor = UI.Panel;
            sp.Margin = new Padding(0, 0, UI.S(6), 0);

            FlowLayoutPanel badgeRow = new FlowLayoutPanel();
            badgeRow.AutoSize = true;
            badgeRow.WrapContents = false;
            badgeRow.BackColor = UI.Panel;
            badgeRow.Margin = new Padding(0, 0, 0, UI.S(4));

            Badge bNum = new Badge(stepData[i][0], "info");
            bNum.Margin = new Padding(0, 0, UI.S(6), 0);
            Tip(bNum, "Schritt " + stepData[i][0]);
            Label stTitle = Lbl(stepData[i][1], 9f, true, UI.Text);
            Tip(stTitle, stepData[i][1]);
            badgeRow.Controls.Add(bNum);
            badgeRow.Controls.Add(stTitle);
            sp.Controls.Add(badgeRow);

            Label stDesc = Lbl(stepData[i][2], 8f, false, UI.Muted);
            stDesc.MaximumSize = new Size(UI.S(225), 0);
            Tip(stDesc, stepData[i][2]);
            sp.Controls.Add(stDesc);
            stepCols.Controls.Add(sp, i, 0);
        }
        cardSteps.Controls.Add(stepCols);
        stepCols.BringToFront();
        p.Controls.Add(cardSteps);

        // 4. Abschlussleiste
        Control fuss = BuildStartFooter();
        p.Controls.Add(fuss);

        f.Controls.Add(p);
        StelleStartseite(f, startPc, tasksGrid, cardSteps, fuss);
    }

    // Startseite eines schon geprüften PCs. Ab v4.23 klar getrennt: Start zeigt, was in diesem PC steckt, was auffällt und was
    // als Nächstes zu tun ist; Messwerte, Verlauf, Vergleich und Bericht stehen nur auf der Seite Ergebnisse. Bis v4.22
    // wiederholten vier Messwertkästen, vier Knöpfe und die Karte Werkzeuge, was dort oder in der Seitenleiste schon steht.
    void BuildStartPageB(Panel f, DbEntry lastRun)
    {
        FlowLayoutPanel p = new FlowLayoutPanel();
        p.FlowDirection = FlowDirection.TopDown;
        p.WrapContents = false;
        p.AutoSize = true;
        p.BackColor = UI.Panel;
        p.Margin = new Padding(0);
        p.Padding = new Padding(0, 0, 0, UI.S(20));

        Label lblWelcome = Lbl("Willkommen zurück", 15.5f, true, UI.Text);
        lblWelcome.Margin = new Padding(0, 0, 0, UI.S(10));
        Tip(lblWelcome, "Startübersicht für dieses bereits früher geprüfte System.");
        p.Controls.Add(lblWelcome);

        startPc = StartPcKarte(lastRun); p.Controls.Add(startPc);

        // Letzter Benchmark und Lasttest dieses PCs für die Unterzeilen der Aufgaben
        string lastBench = "", lastLoad = "";
        foreach (DbEntry e in LaeufeVon(lastRun))
        {
            string tag = DatumKurz(e.Datum).Split(' ')[0]; if (tag.Length == 10) tag = tag.Substring(0, 6);
            if (e.HasBench) lastBench = tag;
            if (e.Module.IndexOf("Lasttest", StringComparison.OrdinalIgnoreCase) >= 0) lastLoad = tag;
        }

        // Aufgaben: zwei Spalten über die ganze Breite
        CardPanel cardTasks = StartKarte("Aufgaben", "", "Aufgaben zur schnellen Auswahl und Durchführung.", UI.S(142));
        TableLayoutPanel taskList = new TableLayoutPanel();
        taskList.Dock = DockStyle.Fill; taskList.BackColor = UI.Panel; taskList.Margin = new Padding(0);
        taskList.RowCount = 2; taskList.ColumnCount = 2;
        for (int n = 0; n < 2; n++) { taskList.RowStyles.Add(new RowStyle(SizeType.Percent, 50f)); taskList.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f)); }
        Action<int, string, string, string, string, string, string> aufgabe = delegate(int platz, string name, string unter, string stufe, string farbe, string symbol, string tipp)
        {
            StartTaskRow r = new StartTaskRow(name, unter, stufe, farbe, symbol); r.Dock = DockStyle.Fill; r.Margin = new Padding(platz % 2 == 0 ? 0 : UI.S(12), 0, platz % 2 == 0 ? UI.S(12) : 0, 0);
            Tip(r, tipp); r.RowClicked += delegate { SelectTask(name); }; taskList.Controls.Add(r, platz % 2, platz / 2);
        };
        aufgabe(0, "PC prüfen", "Diagnose, Benchmark, Lasttest", "Lesen", "ok", UI.IcoDiag, "Startet Diagnose, Benchmark und Lasttest zur vollständigen Überprüfung von Hardware, Leistung und Stabilität.");
        aufgabe(1, "Leistung messen", "Benchmark · ca. 7 Min." + (lastBench.Length > 0 ? " · zuletzt " + lastBench : " · noch nie"), "Lesen", "ok", UI.IcoSpeed, "Startet den Leistungsbenchmark für CPU, RAM, Grafikkarte und Datenträger.");
        aufgabe(2, "Stabilität prüfen", "Lasttest · ab 2 Min." + (lastLoad.Length > 0 ? " · zuletzt " + lastLoad : " · noch nie"), "Lesen", "ok", UI.IcoFlame, "Startet den Stabilitätstest unter Volllast zur Erkennung von Überhitzung und Instabilitäten.");
        aufgabe(3, "Warten und optimieren", "Wartung, Optimierung", "Ändert", "warn", UI.IcoWartung, "Startet Wartung und Optimierung zur Systembereinigung und Leistungsverbesserung.");
        cardTasks.Controls.Add(taskList); taskList.BringToFront();
        p.Controls.Add(cardTasks);

        // Schnell behebbar: so hoch wie der Inhalt, ohne Befund eine Zeile
        CardPanel cardQuick = StartKarte("Schnell behebbar", "beim Start erkannt, ohne Messung", "Häufige Konfigurationsmängel, die ohne Neustart oder Messung erkennbar sind.", StartSchnellHoehe(0) - UI.S(12));
        Panel pQuickFixes = new Panel();
        pQuickFixes.Dock = DockStyle.Fill;
        pQuickFixes.BackColor = UI.Panel;
        Label lblLoad = Lbl("Konfiguration wird im Hintergrund geprüft ...", 8.5f, false, UI.Muted);
        lblLoad.Location = new Point(0, UI.S(2));
        lblLoad.AutoSize = true;
        Tip(lblLoad, "Konfiguration wird geprüft ...");
        pQuickFixes.Controls.Add(lblLoad);
        cardQuick.Controls.Add(pQuickFixes); pQuickFixes.BringToFront();
        p.Controls.Add(cardQuick);
        StartQuickFixChecks(pQuickFixes, lastLoad.Length > 0, delegate(int befunde) { if (!cardQuick.IsDisposed) cardQuick.Height = StartSchnellHoehe(befunde) - UI.S(12); });

        Control fussStart = BuildStartFooter();
        p.Controls.Add(fussStart);

        f.Controls.Add(p);
        StelleStartseite(f, startPc, cardTasks, cardQuick, fussStart);
    }

    // Karte der Startseite mit Titel links und Zusatz rechts; der Inhalt füllt den Platz darunter
    CardPanel StartKarte(string titel, string rechts, string tipp, int hoehe)
    {
        CardPanel c = new CardPanel(); c.Size = new Size(UI.S(UI.StartGruppenbreite), hoehe); c.BackColor = UI.Panel; c.Margin = new Padding(0, 0, 0, UI.S(12)); c.Padding = new Padding(UI.S(18), UI.S(12), UI.S(18), UI.S(10));
        Panel kopf = new Panel(); kopf.Dock = DockStyle.Top; kopf.Height = UI.S(26); kopf.BackColor = UI.Panel;
        Label lt = Lbl(titel, 10.5f, true, UI.Text); lt.Margin = new Padding(0); lt.Dock = DockStyle.Left; Tip(lt, tipp); kopf.Controls.Add(lt);
        if (rechts.Length > 0) { Label lr = Lbl(rechts, 8f, false, UI.Muted); lr.Margin = new Padding(0); lr.Dock = DockStyle.Right; Tip(lr, tipp); kopf.Controls.Add(lr); }
        c.Controls.Add(kopf); return c;
    }

    // ---------------------------------------------------- Dieser PC: Zeichnung mit den verbauten Teilen (ab v4.23)
    internal Leinwand startPc;

    Leinwand StartPcKarte(DbEntry lauf)
    {
        // Befunde aus dem Lauf, den auch die Geräteliste nennt: der letzten Diagnose
        DbEntry diag = null; List<BefundInfo> infos = new List<BefundInfo>();
        if (lauf != null)
        {
            List<DbEntry> neueste = LaeufeVon(lauf); neueste.Reverse(); diag = DbGeraetWert(neueste, 9);
            if (diag != null) { List<string[]> z = new List<string[]>(); foreach (string s in diag.BefundListe) z.Add(BefundTeile(s)); foreach (string[] b in NachDringlichkeit(z)) infos.Add(BefundHilfe.Erklaere(b[0], b[1], b[2])); }
        }
        Leinwand l = new Leinwand(); l.Name = "StartPc"; l.BackColor = UI.Panel; l.Tipp = tip; l.AccessibleName = "Dieser PC"; l.Margin = new Padding(0, 0, 0, UI.S(12)); l.Size = new Size(UI.S(UI.StartGruppenbreite), StartPcHoehe);
        l.Zeichner = delegate(Leinwand x, Graphics g, int w) { return MaleStartPc(x, g, w, lauf, diag, infos); };
        return l;
    }

    static int StartPcHoehe { get { return UI.S(338); } }

    // Name und Zusatz eines Bauteils ohne Messung: aus der Hardwareabfrage beim Start, sonst aus dem letzten Lauf
    string[] StartBauteil(string gruppe, DbEntry lauf)
    {
        if (gruppe == "CPU") { string n = DbEntry.CleanCpuName(HwCpu.Length > 0 || lauf == null ? HwCpu : lauf.Cpu); return new string[] { n, HwCores > 0 ? HwCores + " Kerne, " + HwThreads + " Threads" : lauf != null && lauf.Kerne > 0 ? lauf.Kerne + " Kerne, " + lauf.Threads + " Threads" : "" }; }
        // Mehr als vier Einträge meldet Windows bei verlötetem Speicher (je Chip einer): Das sind keine Module
        if (gruppe == "RAM") return new string[] { HwRam.Length > 0 || lauf == null ? HwRam : lauf.Ram, HwRiegel == 1 ? "1 Modul" : HwRiegel > 1 && HwRiegel <= 4 ? HwRiegel + " Module" : "" };
        if (gruppe == "GPU") { string n = GpuKurz(GetPrimaryGpuName()); return new string[] { n.Length > 0 || lauf == null ? n : GpuKurz(lauf.Gpu), "" }; }
        string name = ""; if (disks != null) foreach (string d in disks) { string[] x = d.Split('|'); if (x.Length >= 7 && x[6] != "1") { name = x[1]; break; } }
        string summe = GetDisksSummary(); return name.Length > 0 ? new string[] { name, summe } : new string[] { summe, "" };
    }

    int MaleStartPc(Leinwand l, Graphics g, int w, DbEntry lauf, DbEntry diag, List<BefundInfo> infos)
    {
        int hoehe = StartPcHoehe; Rectangle i = Mal.KarteMitTitel(g, new Rectangle(0, 0, w, hoehe), "Dieser PC", HwBoard.Length > 0 ? "Mainboard " + HwBoard : "");
        int fuss = UI.S(28), gap = UI.S(14), kh = (i.Height - fuss - gap) / 2, kw = Math.Min(UI.S(270), i.Width * 29 / 100);
        Dictionary<string, Rectangle> k = BauteilKacheln(i, i.Y, kw, kh, gap); Dictionary<string, bool> an = new Dictionary<string, bool>(); Dictionary<string, string[]> teil = new Dictionary<string, string[]>();
        foreach (string s in Bauteile) { teil[s] = StartBauteil(s, lauf); an[s] = teil[s][0].Length > 0; }
        Dictionary<string, Rectangle> lage = MaleBrett(g, i, k, an, HwRiegel > 0 ? HwRiegel : 2);
        bool werte = lauf != null && lauf.HasBench;
        foreach (string s in Bauteile)
        {
            string gruppe = s, name = an[s] ? teil[s][0] : "nicht erkannt"; Rectangle r = k[s]; int p = UI.S(14), x = r.X + p, b = r.Width - 2 * p, h1 = Mal.Zeilenhoehe(g, Mal.F(9.5f, false)), h3 = Mal.Zeilenhoehe(g, Mal.F(9f, false));
            int hn = Mal.AbsatzHoehe(g, name, Mal.F(11f, true), b, 2), y = r.Y + Math.Max(UI.S(6), (r.Height - h1 - UI.S(4) - hn - (teil[s][1].Length > 0 ? h3 + UI.S(2) : 0)) / 2);
            Mal.Flaeche(g, r, Mal.Kachel, 8); Mal.Rand(g, r, UI.Line, 8, 1f);
            Mal.Symbol(g, Mal.KomponenteSymbol(s), 10f, an[s] ? Mal.Komponente(s) : UI.Muted, new Rectangle(x, y, UI.S(16), h1));
            Mal.Zeile(g, GruppenName(s), Mal.F(9.5f, false), UI.Muted, new Rectangle(x + UI.S(22), y, b - UI.S(22), h1), -1); y += h1 + UI.S(4);
            y += Mal.Absatz(g, name, Mal.F(11f, true), an[s] ? UI.Text : UI.Muted, x, y, b, 2) + UI.S(2);
            Mal.Zeile(g, teil[s][1], Mal.F(9f, false), UI.Muted, new Rectangle(x, y, b, h3), -1);
            l.Treffer(r, "Bauteil " + s, name + (teil[s][1].Length > 0 ? ", " + teil[s][1] : "") + ". " + (werte ? "Öffnet die Messwerte der letzten Prüfung." : "Öffnet das Hardware-Inventar."), delegate { if (werte) ZeigeBauteil(gruppe); else ShowInventoryDialog(); });
        }
        MaleWarnzeichen(l, g, infos, lage, k, delegate(int ziel) { ZeigeStartBefund(diag, infos[ziel].Text); });

        // Fußzeile: Stand dieses PCs links, Wege zu den Einzelheiten rechts
        Font f = Mal.F(9.5f, false), ff = Mal.F(9.5f, true); int fh = Mal.Zeilenhoehe(g, f), fy = i.Bottom - fh, fx = i.X, rechts = i.Right;
        Diagramm.Verweis(l, g, "Inventar", rechts, fy, "Inventar", "Öffnet das Hardware-Inventar dieses PCs.", delegate { ShowInventoryDialog(); }); rechts -= Mal.Breite(g, "Inventar", ff) + UI.S(22);
        if (lauf == null) { Mal.Zeile(g, "Auf diesem PC wurde noch keine Prüfung durchgeführt. Die Komponenten sind ohne Messung erkannt.", f, UI.Muted, new Rectangle(fx, fy, rechts - fx, fh), -1); return hoehe; }
        Diagramm.Verweis(l, g, "Ergebnis ansehen", rechts, fy, "Ergebnis", "Zeigt die letzte Prüfung dieses PCs auf der Seite Ergebnisse: Befunde, Messwerte, Sensoren, Verlauf und Vergleich.", delegate { ZeigeLetztesErgebnis(); }); rechts -= Mal.Breite(g, "Ergebnis ansehen", ff) + UI.S(22);
        string bt = diag == null || (diag.Befunde ?? "").Length == 0 ? "" : diag.Befunde == "0 / 0 / 0" ? "Befunde: keine" : "Befunde: " + diag.Befunde;
        if (bt.Length > 0)
        {
            int bw = Mal.Breite(g, bt, ff); Mal.Text(g, bt, ff, diag.Befunde == "0 / 0 / 0" ? UI.Ok : UI.Warn, fx, fy);
            l.Treffer(new Rectangle(fx, fy, bw, fh), "Befunde", "Kritische Befunde, Warnungen und Hinweise der letzten Diagnose. Öffnet die Befunde.", delegate { ZeigeStartBefund(diag, ""); }); fx += bw + UI.S(18);
        }
        string stand = "Letzte Prüfung " + DatumKurz(lauf.Datum) + (lauf.OverallScore > 0 ? ", " + Mal.Zahl(lauf.OverallScore, 0) + " Punkte, " : ", ") + ModuleKurz(lauf.Module);
        Mal.Zeile(g, stand, f, UI.Muted, new Rectangle(fx, fy, rechts - fx, fh), -1);
        return hoehe;
    }

    void ZeigeBauteil(string gruppe) { ZeigeLetztesErgebnis(); if (erg == null || curPage != ergebnisPage) return; ergKomponente = gruppe; ergReiter.Waehle(ANS_MESSWERTE); }
    // Über den Text gesucht: Die Ergebnisseite kennt aus dem Bericht oft mehr Befunde als der Datenbankeintrag
    void ZeigeStartBefund(DbEntry lauf, string text)
    {
        ZeigeLauf(lauf, ANS_UEBERSICHT); if (erg == null || curPage != ergebnisPage) return;
        ergBefund = Math.Max(0, erg.Infos.FindIndex(delegate(BefundInfo b) { return text.Length > 0 && b.Text == text; })); ergReiter.Waehle(ANS_BEFUNDE);
    }

    // ab v4.17 wächst die Startseite mit dem Fenster bis StartBreiteMax, statt bei StartGruppenbreite stehen zu bleiben
    // (bei 1440 Punkten Fensterbreite blieb rechts ein Drittel leer). Ab v4.23 gilt das auch für die Seite eines neuen PCs.
    void StelleStartseite(Panel f, params Control[] breit)
    {
        startBreit = breit;
        if (startOrdne == null) { startOrdne = delegate { OrdneStartseite(f); }; f.Resize += startOrdne; }
        OrdneStartseite(f);
    }

    public const int StartBreiteMax = 1240;
    internal Control[] startBreit = new Control[0];
    EventHandler startOrdne;

    internal void OrdneStartseite(Panel f)
    {
        int w = StartBreite(f.ClientSize.Width);
        // Die Zeichnung ganz neu malen: Windows zeichnet beim Verbreitern sonst nur den neuen Streifen
        bool neu = false; foreach (Control c in startBreit) if (!c.IsDisposed && c.Width != w) { neu = true; c.Width = w; Leinwand l = c as Leinwand; if (l != null) l.Neu(); }
        // Ohne erneutes Anordnen bleibt nach dem Verkleinern eine waagerechte Bildlaufleiste stehen
        if (neu) f.PerformLayout();
    }

    // Breite der Startseite für die Innenbreite des Bereichs: mindestens Gruppenbreite, höchstens StartBreiteMax. Bis v4.22 war
    // StartGruppenbreite (860) die Untergrenze: Im kleinsten Fenster passte sie nicht, die Seite rollte waagerecht.
    internal static int StartBreite(int innen) { return Math.Max(UI.S(UI.Gruppenbreite), Math.Min(UI.S(StartBreiteMax), innen - UI.S(28))); }

    // Höhe der Zeile Schnell behebbar: Kopf, ohne Befund eine Textzeile, sonst bis zu zwei Befunde
    internal static int StartSchnellHoehe(int befunde)
    {
        int inhalt = befunde <= 0 ? UI.S(24) : Math.Min(2, befunde) * UI.S(62);
        return UI.S(24) + inhalt + UI.S(12 + 10) + UI.S(12);
    }

    Control BuildStartFooter()
    {
        FlowLayoutPanel foot = new FlowLayoutPanel();
        foot.Width = UI.S(UI.StartGruppenbreite);
        foot.AutoSize = true;
        foot.WrapContents = false;
        foot.BackColor = UI.Panel;
        foot.Margin = new Padding(0, UI.S(4), 0, UI.S(14));

        // ab v4.0 steht "Beim Programmstart die Startseite anzeigen" nur noch in den Einstellungen

        string seenVer = LoadSeenVersionPreference();
        bool isNew = (seenVer != this.version);

        LinkLabel lnkNew = new LinkLabel();
        lnkNew.Text = "Was ist neu";
        lnkNew.Font = new Font("Segoe UI", 9f);
        lnkNew.LinkColor = UI.Accent;
        lnkNew.ActiveLinkColor = UI.AccentHover;
        lnkNew.LinkBehavior = LinkBehavior.HoverUnderline;
        lnkNew.AutoSize = true;
        lnkNew.Margin = new Padding(0, UI.S(4), UI.S(6), 0);
        Tip(lnkNew, "Zeigt die Neuerungen dieser Version in der Versionshistorie.");
        lnkNew.LinkClicked += delegate {
            SaveSeenVersionPreference(this.version);
            ShowPage(versionPage);
        };
        foot.Controls.Add(lnkNew);

        if (isNew)
        {
            Badge bNew = new Badge("Neu", "info");
            bNew.Margin = new Padding(0, UI.S(4), UI.S(18), 0);
            Tip(bNew, "Neuerungen in Version " + this.version);
            foot.Controls.Add(bNew);
        }

        LinkLabel lnkGuide = new LinkLabel();
        lnkGuide.Text = "Kurzanleitung";
        lnkGuide.Font = new Font("Segoe UI", 9f);
        lnkGuide.LinkColor = UI.Accent;
        lnkGuide.ActiveLinkColor = UI.AccentHover;
        lnkGuide.LinkBehavior = LinkBehavior.HoverUnderline;
        lnkGuide.AutoSize = true;
        lnkGuide.Margin = new Padding(UI.S(12), UI.S(4), 0, 0);
        Tip(lnkGuide, "Öffnet eine kompakte Kurzanleitung zur Bedienung von Leos Minibench.");
        lnkGuide.LinkClicked += delegate {
            ShowGuideDialog();
        };
        foot.Controls.Add(lnkGuide);

        return foot;
    }

    void SelectTask(string name)
    {
        for (int i = 1; i <= 5 && i < nav.Count; i++) nav[i].Checked = false;

        if (name == "PC prüfen")
        {
            if (nav.Count > 1) nav[1].Checked = true;
            if (nav.Count > 2) nav[2].Checked = true;
            if (nav.Count > 3) nav[3].Checked = true;
            if (rbVoll != null) rbVoll.Checked = true;
            if (chkLCpu != null) chkLCpu.Checked = true;
            if (chkLRam != null) chkLRam.Checked = true;
            if (chkLGpu != null) chkLGpu.Checked = true;
            ShowPage(1);
        }
        else if (name == "Leistung messen")
        {
            if (nav.Count > 2) nav[2].Checked = true;
            ShowPage(2);
        }
        else if (name == "Stabilität prüfen")
        {
            if (nav.Count > 3) nav[3].Checked = true;
            if (chkLCpu != null) chkLCpu.Checked = true;
            if (chkLRam != null) chkLRam.Checked = true;
            if (chkLGpu != null) chkLGpu.Checked = true;
            ShowPage(3);
        }
        else if (name == "Warten und optimieren")
        {
            if (nav.Count > 4) nav[4].Checked = true;
            if (nav.Count > 5) nav[5].Checked = true;
            ShowPage(4);
        }
        UpdateSummary();
    }

    string GetDisksSummary()
    {
        if (this.disks == null || this.disks.Length == 0)
        {
            try
            {
                DriveInfo[] drvs = DriveInfo.GetDrives();
                long tot = 0; int cnt = 0;
                foreach (DriveInfo d in drvs)
                {
                    if (d.IsReady && d.DriveType == DriveType.Fixed) { tot += d.TotalSize; cnt++; }
                }
                if (cnt > 0)
                {
                    double tb = tot / (1024.0 * 1024.0 * 1024.0 * 1024.0);
                    return String.Format("{0}x Datenträger · {1:F1} TB", cnt, tb).Replace('.', ',');
                }
            }
            catch { }
            return "Datenträger";
        }

        int nvme = 0, sataSsd = 0, hdd = 0, other = 0;
        double totalBytes = 0;
        foreach (string d in this.disks)
        {
            string[] x = d.Split('|');
            if (x.Length < 7) continue;
            string bus = x[2], med = x[3], sizeStr = x[4];
            if (bus.IndexOf("NVMe", StringComparison.OrdinalIgnoreCase) >= 0) nvme++;
            else if (med.IndexOf("SSD", StringComparison.OrdinalIgnoreCase) >= 0) sataSsd++;
            else if (med.IndexOf("HDD", StringComparison.OrdinalIgnoreCase) >= 0) hdd++;
            else other++;

            if (sizeStr.IndexOf("TB", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                double val;
                string num = sizeStr.Replace("TB", "").Trim().Replace(',', '.');
                if (double.TryParse(num, NumberStyles.Any, CultureInfo.InvariantCulture, out val)) totalBytes += val * 1024.0 * 1024.0 * 1024.0 * 1024.0;
            }
            else if (sizeStr.IndexOf("GB", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                double val;
                string num = sizeStr.Replace("GB", "").Trim().Replace(',', '.');
                if (double.TryParse(num, NumberStyles.Any, CultureInfo.InvariantCulture, out val)) totalBytes += val * 1024.0 * 1024.0 * 1024.0;
            }
        }

        List<string> parts = new List<string>();
        if (nvme > 0) parts.Add(nvme + "x NVMe");
        if (sataSsd > 0) parts.Add(sataSsd + "x SATA-SSD");
        if (hdd > 0) parts.Add(hdd + "x HDD");
        if (parts.Count == 0 && other > 0) parts.Add(other + "x Datenträger");
        if (parts.Count == 0) return "Datenträger";

        string types = String.Join(", ", parts.ToArray());
        double totTb = totalBytes / (1024.0 * 1024.0 * 1024.0 * 1024.0);
        if (totTb >= 1.0)
        {
            return String.Format("{0} · {1:F1} TB", types, totTb).Replace('.', ',');
        }
        double totGb = totalBytes / (1024.0 * 1024.0 * 1024.0);
        if (totGb > 0)
        {
            return String.Format("{0} · {1:F0} GB", types, totGb);
        }
        return types;
    }

    void StartQuickFixChecks(Panel container, bool hadLasttestOnThisPc, Action<int> fertig = null)
    {
        if (container == null) return;
        System.ComponentModel.BackgroundWorker bw = new System.ComponentModel.BackgroundWorker();
        bw.DoWork += delegate(object sender, System.ComponentModel.DoWorkEventArgs e)
        {
            List<QuickFixItem> items = new List<QuickFixItem>();

            // 1. RAM Clock / XMP Check
            try
            {
                if (!HwIsLaptop && HwRam.Length > 0)
                {
                    if (HwRam.IndexOf("DDR4-2133", StringComparison.OrdinalIgnoreCase) >= 0 ||
                        HwRam.IndexOf("DDR4-2400", StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        QuickFixItem it = new QuickFixItem();
                        it.Level = "warn";
                        it.Badge = "Warnung";
                        it.Title = "Arbeitsspeicher läuft nur mit 2133 MT/s";
                        it.Desc = "Das XMP-Profil ist vermutlich nicht aktiv. Im BIOS einschalten, danach Lasttest Arbeitsspeicher.";
                        it.ButtonText = "Anleitung";
                        it.Action = delegate { ShowXmpInstructionsDialog(); };
                        it.Tip = "Öffnet eine Schritt-für-Schritt-Anleitung zur Aktivierung von XMP/EXPO im BIOS.";
                        items.Add(it);
                    }
                    else if (HwRam.IndexOf("DDR5-4800", StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        QuickFixItem it = new QuickFixItem();
                        it.Level = "warn";
                        it.Badge = "Warnung";
                        it.Title = "Arbeitsspeicher läuft nur mit 4800 MT/s";
                        it.Desc = "Das XMP- oder EXPO-Profil ist vermutlich nicht aktiv. Im BIOS einschalten.";
                        it.ButtonText = "Anleitung";
                        it.Action = delegate { ShowXmpInstructionsDialog(); };
                        it.Tip = "Öffnet eine Schritt-für-Schritt-Anleitung zur Aktivierung von XMP/EXPO im BIOS.";
                        items.Add(it);
                    }
                }
            }
            catch { }

            // 2. Lasttest check auf diesem PC
            try
            {
                if (!hadLasttestOnThisPc)
                {
                    QuickFixItem it = new QuickFixItem();
                    it.Level = "info";
                    it.Badge = "Hinweis";
                    it.Title = "Noch kein Lasttest auf diesem PC";
                    it.Desc = "Ein Lasttest zeigt, ob Kühlung und Netzteil für Dauerlast ausreichen.";
                    it.ButtonText = "Einrichten";
                    it.Action = delegate { SelectTask("Stabilität prüfen"); };
                    it.Tip = "Wechselt zur Einrichtung des Stabilitätstests.";
                    items.Add(it);
                }
            }
            catch { }

            // 3. BIOS Date check (> 2 Jahre)
            try
            {
                using (Microsoft.Win32.RegistryKey rk = Microsoft.Win32.Registry.LocalMachine.OpenSubKey(@"HARDWARE\DESCRIPTION\System\BIOS"))
                {
                    if (rk != null)
                    {
                        object bDate = rk.GetValue("BIOSReleaseDate");
                        if (bDate != null)
                        {
                            string sDate = bDate.ToString().Trim();
                            DateTime dtBios;
                            if (DateTime.TryParse(sDate, CultureInfo.InvariantCulture, DateTimeStyles.None, out dtBios) ||
                                DateTime.TryParse(sDate, CultureInfo.CurrentCulture, DateTimeStyles.None, out dtBios))
                            {
                                if (DateTime.Now.Subtract(dtBios).TotalDays > 730)
                                {
                                    QuickFixItem it = new QuickFixItem();
                                    it.Level = "info";
                                    it.Badge = "Hinweis";
                                    it.Title = "BIOS-Version ist über 2 Jahre alt (" + dtBios.ToString("dd.MM.yyyy") + ")";
                                    it.Desc = "Ein BIOS-Update behebt häufig Fehler und verbessert die Stabilität.";
                                    it.ButtonText = "Inventar";
                                    it.Action = delegate { ShowInventoryDialog(); };
                                    it.Tip = "Zeigt Mainboard-Modell und BIOS-Stand im Inventar an.";
                                    items.Add(it);
                                }
                            }
                        }
                    }
                }
            }
            catch { }

            // 4. LAN-Link 100 Mbit/s check
            try
            {
                foreach (System.Net.NetworkInformation.NetworkInterface nic in System.Net.NetworkInformation.NetworkInterface.GetAllNetworkInterfaces())
                {
                    if (nic.OperationalStatus == System.Net.NetworkInformation.OperationalStatus.Up &&
                        nic.NetworkInterfaceType == System.Net.NetworkInformation.NetworkInterfaceType.Ethernet)
                    {
                        if (nic.Speed == 100000000)
                        {
                            QuickFixItem it = new QuickFixItem();
                            it.Level = "warn";
                            it.Badge = "Warnung";
                            it.Title = "LAN-Verbindung verhandelt nur 100 Mbit/s";
                            it.Desc = "Netzwerkkarte oder Switch-Port ist auf 100 Mbit/s gedrosselt (Kabel oder Port prüfen).";
                            it.ButtonText = "Prüfen";
                            it.Action = delegate {
                                try { System.Diagnostics.Process.Start("ncpa.cpl"); } catch { }
                            };
                            it.Tip = "Öffnet die Windows-Netzwerkverbindungen zur Überprüfung der Verbindungseigenschaften.";
                            items.Add(it);
                            break;
                        }
                    }
                }
            }
            catch { }

            
            // 5. Minibench Update verfügbar
            try
            {
                if (HasUpdateAvailable && !String.IsNullOrEmpty(AvailableUpdateVersion))
                {
                    QuickFixItem it = new QuickFixItem();
                    it.Level = "info";
                    it.Badge = "Update";
                    it.Title = "Minibench-Update verfügbar (" + AvailableUpdateVersion + ")";
                    it.Desc = "Auf GitHub steht eine neuere Version von Leos Minibench bereit. \u201EHerunterladen\u201C tauscht die Programmdatei automatisch aus.";
                    it.ButtonText = "Herunterladen";
                    it.Action = delegate { TriggerUpdateDownload(); };
                    it.Tip = "Lädt die neue LMB.exe herunter, validiert die SHA-256-Prüfsumme und startet die Anwendung neu.";
                    items.Add(it);
                }
            }
            catch { }

            // 6. Grafiktreiber-Alter (> 18 Monate / 548 Tage)
            try
            {
                using (Microsoft.Win32.RegistryKey videoKey = Microsoft.Win32.Registry.LocalMachine.OpenSubKey(@"SYSTEM\CurrentControlSet\Control\Class\{4d36e968-e325-11ce-bfc1-08002be10318}"))
                {
                    if (videoKey != null)
                    {
                        foreach (string subName in videoKey.GetSubKeyNames())
                        {
                            if (subName.StartsWith("0"))
                            {
                                using (Microsoft.Win32.RegistryKey subKey = videoKey.OpenSubKey(subName))
                                {
                                    if (subKey == null) continue;
                                    object descObj = subKey.GetValue("DriverDesc");
                                    object dateObj = subKey.GetValue("DriverDate");
                                    object provObj = subKey.GetValue("ProviderName");
                                    string desc = descObj != null ? descObj.ToString().Trim() : "";
                                    string dateStr = dateObj != null ? dateObj.ToString().Trim() : "";
                                    string prov = provObj != null ? provObj.ToString().Trim() : "";

                                    if (String.IsNullOrEmpty(desc) || desc.IndexOf("Remote", StringComparison.OrdinalIgnoreCase) >= 0 ||
                                        desc.IndexOf("Basic Display", StringComparison.OrdinalIgnoreCase) >= 0) continue;

                                    DateTime dtDriver;
                                    if (DateTime.TryParse(dateStr, CultureInfo.InvariantCulture, DateTimeStyles.None, out dtDriver) ||
                                        DateTime.TryParse(dateStr, CultureInfo.CurrentCulture, DateTimeStyles.None, out dtDriver))
                                    {
                                        if (DateTime.Now.Subtract(dtDriver).TotalDays > 548)
                                        {
                                            string vendor = "Unbekannt";
                                            string dlUrl = "";
                                            if (desc.IndexOf("NVIDIA", StringComparison.OrdinalIgnoreCase) >= 0 || prov.IndexOf("NVIDIA", StringComparison.OrdinalIgnoreCase) >= 0)
                                            {
                                                vendor = "NVIDIA";
                                                dlUrl = "https://www.nvidia.de/Download/index.aspx";
                                            }
                                            else if (desc.IndexOf("AMD", StringComparison.OrdinalIgnoreCase) >= 0 || desc.IndexOf("Radeon", StringComparison.OrdinalIgnoreCase) >= 0 || prov.IndexOf("Advanced Micro Devices", StringComparison.OrdinalIgnoreCase) >= 0)
                                            {
                                                vendor = "AMD";
                                                dlUrl = "https://www.amd.com/de/support";
                                            }
                                            else if (desc.IndexOf("Intel", StringComparison.OrdinalIgnoreCase) >= 0 || prov.IndexOf("Intel", StringComparison.OrdinalIgnoreCase) >= 0)
                                            {
                                                vendor = "Intel";
                                                dlUrl = "https://www.intel.de/content/www/de/de/download-center/home.html";
                                            }

                                            if (!String.IsNullOrEmpty(dlUrl))
                                            {
                                                QuickFixItem it = new QuickFixItem();
                                                it.Level = "warn";
                                                it.Badge = "Treiber";
                                                it.Title = "Grafiktreiber veraltet (" + desc + ")";
                                                it.Desc = "Der installierte Grafiktreiber ist über 18 Monate alt (" + dtDriver.ToString("dd.MM.yyyy") + ")." +
                                                          (HwIsLaptop ? " Für Notebooks wird vorrangig die Treiberseite des Notebook-Herstellers empfohlen." : "");
                                                it.ButtonText = "Treiber laden";
                                                string targetUrl = dlUrl;
                                                it.Action = delegate {
                                                    try { System.Diagnostics.Process.Start(targetUrl); } catch { }
                                                };
                                                it.Tip = "\u00D6ffnet die offizielle Treiber-Downloadseite von " + vendor + " im Webbrowser.";
                                                items.Add(it);
                                                break;
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
            catch { }

            // 7. Resizable BAR / SAM Inaktiv
            try
            {
                if (HwRebarSupported && !HwRebarActive)
                {
                    QuickFixItem it = new QuickFixItem();
                    it.Level = "warn";
                    it.Badge = "Leistung";
                    it.Title = "Resizable BAR / SAM inaktiv";
                    it.Desc = "Resizable BAR wird von Grafikkarte und Plattform unterstützt, ist im BIOS aber nicht aktiviert (je nach Anwendung 5 bis 15 % weniger Leistung).";
                    it.ButtonText = "Anleitung";
                    it.Action = delegate { ShowRebarInstructionsDialog(); };
                    it.Tip = "\u00D6ffnet eine Schritt-f\u00FCr-Schritt-Anleitung zur Aktivierung von Resizable BAR / SAM im BIOS/UEFI.";
                    items.Add(it);
                }
            }
            catch { }
e.Result = items;
        };

        bw.RunWorkerCompleted += delegate(object sender, System.ComponentModel.RunWorkerCompletedEventArgs e)
        {
            if (e.Error != null || container.IsDisposed) return;
            List<QuickFixItem> items = e.Result as List<QuickFixItem>;
            if (items == null) return;

            container.SuspendLayout();
            EntferneKinder(container);

            if (items.Count == 0)
            {
                Label lblOk = Lbl("Keine Auffälligkeiten erkannt.", 9f, false, UI.Ok);
                lblOk.Location = new Point(0, UI.S(2));
                lblOk.AutoSize = true;
                Tip(lblOk, "Alle schnellen Konfigurationsprüfungen sind unauffällig.");
                container.Controls.Add(lblOk);
            }
            else
            {
                int curY = 0;
                for (int i = 0; i < items.Count && i < 2; i++)
                {
                    QuickFixItem it = items[i];
                    Panel row = new Panel();
                    row.Location = new Point(0, curY);
                    row.Width = Math.Max(UI.S(300), container.ClientSize.Width);
                    row.Height = UI.S(56);
                    row.Anchor = AnchorStyles.Left | AnchorStyles.Top | AnchorStyles.Right;

                    Color bbg = it.Level == "warn" ? (UI.IsDark ? Color.FromArgb(54, 44, 18) : Color.FromArgb(254, 249, 231)) : (UI.IsDark ? Color.FromArgb(22, 40, 60) : Color.FromArgb(235, 243, 250));
                    Color borderColor = it.Level == "warn" ? (UI.IsDark ? Color.FromArgb(217, 155, 0) : Color.FromArgb(190, 135, 0)) : (UI.IsDark ? Color.FromArgb(0, 120, 212) : Color.FromArgb(0, 100, 180));

                    Panel capturedRow = row;
                    row.Paint += delegate(object s, PaintEventArgs pe) {
                        pe.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                        using (GraphicsPath rp = UI.Round(new RectangleF(0.5f, 0.5f, capturedRow.Width - 1.5f, capturedRow.Height - 1.5f), UI.SF(6)))
                        {
                            using (SolidBrush rb = new SolidBrush(bbg)) pe.Graphics.FillPath(rb, rp);
                            using (Pen rpen = new Pen(borderColor)) pe.Graphics.DrawPath(rpen, rp);
                        }
                    };

                    Badge badge = new Badge(it.Badge, it.Level);
                    badge.Location = new Point(UI.S(10), UI.S(12));
                    Tip(badge, it.Badge + ": " + it.Title);

                    int textX = UI.S(78);
                    int actionW = UI.S(78);
                    int textW = Math.Max(UI.S(100), row.Width - textX - actionW - UI.S(10));

                    Label lblT = Lbl(it.Title, 8.75f, true, UI.Text);
                    lblT.AutoSize = false;
                    lblT.Location = new Point(textX, UI.S(8));
                    lblT.Size = new Size(textW, UI.S(18));
                    lblT.AutoEllipsis = true;
                    lblT.Anchor = AnchorStyles.Left | AnchorStyles.Top | AnchorStyles.Right;
                    Tip(lblT, it.Title);

                    Label lblD = Lbl(it.Desc, 7.75f, false, UI.Muted);
                    lblD.AutoSize = false;
                    lblD.Location = new Point(textX, UI.S(27));
                    lblD.Size = new Size(textW, UI.S(24));
                    lblD.AutoEllipsis = true;
                    lblD.Anchor = AnchorStyles.Left | AnchorStyles.Top | AnchorStyles.Right;
                    Tip(lblD, it.Desc);

                    LinkLabel lnkAct = new LinkLabel();
                    lnkAct.Text = it.ButtonText;
                    lnkAct.Font = new Font("Segoe UI Semibold", 8.75f);
                    lnkAct.LinkColor = UI.Accent;
                    lnkAct.ActiveLinkColor = UI.AccentHover;
                    lnkAct.LinkBehavior = LinkBehavior.HoverUnderline;
                    lnkAct.BackColor = bbg;
                    lnkAct.AutoSize = false;
                    lnkAct.Size = new Size(actionW, UI.S(20));
                    lnkAct.TextAlign = ContentAlignment.MiddleRight;
                    lnkAct.Location = new Point(row.Width - actionW - UI.S(10), UI.S(17));
                    lnkAct.Anchor = AnchorStyles.Right | AnchorStyles.Top;
                    Tip(lnkAct, it.Tip);
                    QuickFixItem capturedIt = it;
                    lnkAct.LinkClicked += delegate { if (capturedIt.Action != null) capturedIt.Action(); };

                    row.Resize += delegate {
                        int w = Math.Max(UI.S(100), capturedRow.Width - textX - actionW - UI.S(10));
                        lblT.Size = new Size(w, UI.S(18));
                        lblD.Size = new Size(w, UI.S(24));
                        lnkAct.Location = new Point(capturedRow.Width - actionW - UI.S(10), UI.S(17));
                    };

                    row.Controls.Add(badge);
                    row.Controls.Add(lblT);
                    row.Controls.Add(lblD);
                    row.Controls.Add(lnkAct);
                    container.Controls.Add(row);

                    curY += UI.S(62);
                }
            }
            container.ResumeLayout(true);
            if (fertig != null) fertig(items.Count);
        };

        bw.RunWorkerAsync();
    }

    void ShowInventoryDialog()
    {
        using (Form dlg = new Form())
        {
            dlg.Text = "Hardware-Inventar";
            dlg.FormBorderStyle = FormBorderStyle.FixedDialog;
            dlg.MaximizeBox = false; dlg.MinimizeBox = false;
            dlg.StartPosition = FormStartPosition.CenterParent;
            dlg.ClientSize = new Size(UI.S(560), UI.S(400));
            dlg.BackColor = UI.Bg; dlg.Font = new Font("Segoe UI", 9.5f);

            Panel p = new Panel(); p.Dock = DockStyle.Fill; p.Padding = new Padding(UI.S(16)); p.BackColor = UI.Bg;
            Label lt = Lbl("Übersicht der erkannten Hardware", 12f, true, UI.Text);
            lt.Dock = DockStyle.Top; lt.Height = UI.S(32); p.Controls.Add(lt);

            TableLayoutPanel t = new TableLayoutPanel();
            t.Dock = DockStyle.Fill; t.ColumnCount = 2; t.AutoScroll = true;
            t.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, UI.S(140)));
            t.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));

            string cleanCpu = DbEntry.CleanCpuName(HwCpu);
            string cpuVal = cleanCpu.Length > 0 ? (cleanCpu + (HwCores > 0 ? " (" + HwCores + " Kerne, " + HwThreads + " Threads)" : "")) : "Standard-Prozessor";

            string[][] rows = new string[][] {
                new string[] { "Computer", Environment.MachineName },
                new string[] { "Betriebssystem", OsName() },
                new string[] { "Prozessor", cpuVal },
                new string[] { "Mainboard", HwBoard.Length > 0 ? HwBoard : "Standard-Mainboard" },
                new string[] { "Arbeitsspeicher", HwRam.Length > 0 ? HwRam : "Arbeitsspeicher" },
                new string[] { "Grafik", GpuNames.Length > 0 ? String.Join(", ", GpuNames) : "Standard-Grafik" },
                new string[] { "Datenträger", GetDisksSummary() }
            };

            for (int i = 0; i < rows.Length; i++)
            {
                Label lKey = Lbl(rows[i][0], 9.25f, true, UI.Muted);
                lKey.Margin = new Padding(0, UI.S(6), UI.S(8), UI.S(6));
                Label lVal = Lbl(rows[i][1], 9.25f, false, UI.Text);
                lVal.Margin = new Padding(0, UI.S(6), 0, UI.S(6));
                t.Controls.Add(lKey, 0, i);
                t.Controls.Add(lVal, 1, i);
            }

            FlowLayoutPanel bf = new FlowLayoutPanel(); bf.Dock = DockStyle.Bottom; bf.Height = UI.S(44); bf.FlowDirection = FlowDirection.RightToLeft;
            Button btnClose = UI.Primary("Schließen"); btnClose.DialogResult = DialogResult.OK;
            Tip(btnClose, "Schließt das Inventarfenster.");
            bf.Controls.Add(btnClose);

            p.Controls.Add(t);
            t.BringToFront();
            p.Controls.Add(bf);
            dlg.Controls.Add(p);
            dlg.AcceptButton = btnClose;
            UI.ThemeDialog(dlg);
            dlg.ShowDialog(this);
        }
    }

    void ShowGuideDialog()
    {
        using (Form dlg = new Form())
        {
            dlg.Text = "Kurzanleitung";
            dlg.FormBorderStyle = FormBorderStyle.FixedDialog;
            dlg.MaximizeBox = false; dlg.MinimizeBox = false;
            dlg.StartPosition = FormStartPosition.CenterParent;
            dlg.ClientSize = new Size(UI.S(540), UI.S(420));
            dlg.BackColor = UI.Bg; dlg.Font = new Font("Segoe UI", 9.5f);

            Panel p = new Panel(); p.Dock = DockStyle.Fill; p.Padding = new Padding(UI.S(16)); p.BackColor = UI.Bg;
            Label lt = Lbl("Kurzanleitung zu Leos Minibench", 12f, true, UI.Text);
            lt.Dock = DockStyle.Top; lt.Height = UI.S(32); p.Controls.Add(lt);

            RichTextBox rt = new RichTextBox(); rt.ReadOnly = true; rt.BorderStyle = BorderStyle.None; rt.BackColor = UI.Bg; rt.ForeColor = UI.Text;
            rt.Dock = DockStyle.Fill; rt.Font = new Font("Segoe UI", 9.5f);
            Font fh = new Font("Segoe UI Semibold", 10f); Font fb = new Font("Segoe UI", 9f);

            string[][] steps = new string[][] {
                new string[] { "1. Ablauf wählen", "In der linken Leiste die gewünschten Module auswählen (Diagnose, Benchmark, Lasttest, Wartung oder Optimierung). Mehrere Module lassen sich beliebig kombinieren." },
                new string[] { "2. Starten", "Die Prüfung mit dem Startknopf unten rechts starten. Die Fußleiste nennt vorab die geschätzte Gesamtdauer der gewählten Module." },
                new string[] { "3. Ergebnis lesen", "Nach Abschluss erscheint das Ergebnis: Übersicht, Befunde nach Dringlichkeit, Messwerte, Sensoren, Energie, Verlauf und Details. Links steht die Liste aller Geräte und Prüfungen: Ein Klick zeigt eine andere Prüfung, zwei oder mehr Haken zeigen den Vergleich. Den HTML-Bericht erstellt der Knopf Exportieren." },
                new string[] { "4. Änderungen rückgängig machen", "Wartungs- und Optimierungsmaßnahmen werden im Änderungsprotokoll erfasst und können auf der Seite Änderungen einzeln zurückgenommen werden." }
            };

            foreach (string[] st in steps)
            {
                rt.SelectionFont = fh; rt.SelectionColor = UI.Text;
                rt.AppendText(st[0] + "\r\n");
                rt.SelectionFont = fb; rt.SelectionColor = UI.Muted;
                rt.AppendText(st[1] + "\r\n\r\n");
            }
            rt.SelectionStart = 0; rt.ScrollToCaret();

            FlowLayoutPanel bf = new FlowLayoutPanel(); bf.Dock = DockStyle.Bottom; bf.Height = UI.S(44); bf.FlowDirection = FlowDirection.RightToLeft;
            Button btnClose = UI.Primary("Schließen"); btnClose.DialogResult = DialogResult.OK;
            Tip(btnClose, "Schließt die Kurzanleitung.");
            bf.Controls.Add(btnClose);

            p.Controls.Add(rt);
            rt.BringToFront();
            p.Controls.Add(bf);
            dlg.Controls.Add(p);
            dlg.AcceptButton = btnClose;
            UI.ThemeDialog(dlg);
            dlg.ShowDialog(this);
        }
    }

    void ShowXmpInstructionsDialog()
    {
        using (Form dlg = new Form())
        {
            dlg.Text = "XMP / EXPO im BIOS aktivieren";
            dlg.FormBorderStyle = FormBorderStyle.FixedDialog;
            dlg.MaximizeBox = false; dlg.MinimizeBox = false;
            dlg.StartPosition = FormStartPosition.CenterParent;
            dlg.ClientSize = new Size(UI.S(540), UI.S(400));
            dlg.BackColor = UI.Bg; dlg.Font = new Font("Segoe UI", 9.5f);

            Panel p = new Panel(); p.Dock = DockStyle.Fill; p.Padding = new Padding(UI.S(16)); p.BackColor = UI.Bg;
            Label lt = Lbl("Arbeitsspeicher mit voller Geschwindigkeit betreiben", 12f, true, UI.Text);
            lt.Dock = DockStyle.Top; lt.Height = UI.S(32); p.Controls.Add(lt);

            RichTextBox rt = new RichTextBox(); rt.ReadOnly = true; rt.BorderStyle = BorderStyle.None; rt.BackColor = UI.Bg; rt.ForeColor = UI.Text;
            rt.Dock = DockStyle.Fill; rt.Font = new Font("Segoe UI", 9.5f);
            Font fh = new Font("Segoe UI Semibold", 10f); Font fb = new Font("Segoe UI", 9f);

            string[][] steps = new string[][] {
                new string[] { "Warum ist das wichtig?", "Ohne XMP oder EXPO arbeitet der Arbeitsspeicher nur mit dem JEDEC-Basistakt (z. B. 2133 MT/s bei DDR4 oder 4800 MT/s bei DDR5). Das verringert die Prozessor- und Spieleleistung spürbar." },
                new string[] { "Schritt 1: BIOS aufrufen", "Den Computer neu starten und beim Einschalten wiederholt die Taste Entf oder F2 drücken, um das BIOS bzw. UEFI zu öffnen." },
                new string[] { "Schritt 2: Profil auswählen", "Im Menü die Option XMP (Intel, teilweise AMD), DOCP (ASUS mit AMD) oder EXPO (AMD mit DDR5) suchen und Profil 1 wählen." },
                new string[] { "Schritt 3: Speichern und neu starten", "Mit der Taste F10 speichern und neu starten. Windows startet anschließend mit dem höheren Speichertakt." },
                new string[] { "Schritt 4: Stabilität prüfen", "In Leos Minibench einen Lasttest für den Arbeitsspeicher durchführen, um die Stabilität des Systems zu bestätigen." }
            };

            foreach (string[] st in steps)
            {
                rt.SelectionFont = fh; rt.SelectionColor = UI.Text;
                rt.AppendText(st[0] + "\r\n");
                rt.SelectionFont = fb; rt.SelectionColor = UI.Muted;
                rt.AppendText(st[1] + "\r\n\r\n");
            }
            rt.SelectionStart = 0; rt.ScrollToCaret();

            FlowLayoutPanel bf = new FlowLayoutPanel(); bf.Dock = DockStyle.Bottom; bf.Height = UI.S(44); bf.FlowDirection = FlowDirection.RightToLeft;
            Button btnClose = UI.Primary("Schließen"); btnClose.DialogResult = DialogResult.OK;
            Tip(btnClose, "Schließt die Anleitung.");
            bf.Controls.Add(btnClose);

            p.Controls.Add(rt);
            rt.BringToFront();
            p.Controls.Add(bf);
            dlg.Controls.Add(p);
            dlg.AcceptButton = btnClose;
            UI.ThemeDialog(dlg);
            dlg.ShowDialog(this);
        }
    }

    void ShowRebarInstructionsDialog()
    {
        using (Form dlg = new Form())
        {
            dlg.Text = "Resizable BAR / Smart Access Memory aktivieren";
            dlg.FormBorderStyle = FormBorderStyle.FixedDialog;
            dlg.MaximizeBox = false; dlg.MinimizeBox = false;
            dlg.StartPosition = FormStartPosition.CenterParent;
            dlg.ClientSize = new Size(UI.S(560), UI.S(440));
            dlg.BackColor = UI.Bg; dlg.Font = new Font("Segoe UI", 9.5f);

            Panel p = new Panel(); p.Dock = DockStyle.Fill; p.Padding = new Padding(UI.S(16)); p.BackColor = UI.Bg;
            Label lt = Lbl("Grafikleistung durch direkten VRAM-Zugriff steigern", 12f, true, UI.Text);
            lt.Dock = DockStyle.Top; lt.Height = UI.S(32); p.Controls.Add(lt);

            RichTextBox rt = new RichTextBox(); rt.ReadOnly = true; rt.BorderStyle = BorderStyle.None; rt.BackColor = UI.Bg; rt.ForeColor = UI.Text;
            rt.Dock = DockStyle.Fill; rt.Font = new Font("Segoe UI", 9.5f);
            Font fh = new Font("Segoe UI Semibold", 10f); Font fb = new Font("Segoe UI", 9f);

            string[][] steps = new string[][] {
                new string[] { "Was ist Resizable BAR / SAM?", "Resizable BAR (bei AMD Smart Access Memory) gibt dem Prozessor Zugriff auf den gesamten Grafikspeicher (VRAM) statt nur auf Abschnitte von 256 MB. Je nach Anwendung steigt die Leistung um 5 bis 15 %." },
                new string[] { "Schritt 1: Above 4G Decoding aktivieren", "Den PC im UEFI/BIOS starten (Taste Entf oder F2). In den PCIe- oder Grafikoptionen (oft unter 'Erweitert' bzw. 'PCI Subsystem') 'Above 4G Decoding' auf 'Aktiviert' (Enabled) stellen." },
                new string[] { "Schritt 2: Re-Size BAR Support aktivieren", "Sobald Above 4G Decoding aktiv ist, erscheint die Option 'Re-Size BAR Support'. Diese auf 'Auto' oder 'Aktiviert' (Enabled) stellen." },
                new string[] { "Schritt 3: CSM deaktivieren (reines UEFI)", "Resizable BAR erfordert den nativen UEFI-Modus mit GPT-Partitionstabelle. Das CSM (Compatibility Support Module) im Boot-Menü des BIOS deaktivieren." },
                new string[] { "Schritt 4: Speichern und neu starten", "Mit der Taste F10 speichern und neu starten. Windows initialisiert die Grafikkarte anschließend mit dem vollen BAR1-Adressfenster." }
            };

            foreach (string[] st in steps)
            {
                rt.SelectionFont = fh; rt.SelectionColor = UI.Text;
                rt.AppendText(st[0] + "\r\n");
                rt.SelectionFont = fb; rt.SelectionColor = UI.Muted;
                rt.AppendText(st[1] + "\r\n\r\n");
            }
            rt.SelectionStart = 0; rt.ScrollToCaret();

            FlowLayoutPanel bf = new FlowLayoutPanel(); bf.Dock = DockStyle.Bottom; bf.Height = UI.S(44); bf.FlowDirection = FlowDirection.RightToLeft;
            Button btnClose = UI.Primary("Schlie\u00DFen"); btnClose.DialogResult = DialogResult.OK;
            Tip(btnClose, "Schlie\u00DFt die Anleitung.");
            bf.Controls.Add(btnClose);

            p.Controls.Add(rt);
            rt.BringToFront();
            p.Controls.Add(bf);
            dlg.Controls.Add(p);
            dlg.AcceptButton = btnClose;
            UI.ThemeDialog(dlg);
            dlg.ShowDialog(this);
        }
    }
}
