// Alle Geräte und Läufe als Tabelle (Seite "Alle Geräte", bis v4.21 "Datenbank") und die Aktionen der Datenbank, die auch die
// Geräteliste neben dem Ergebnis nutzt (DiagGui_Geraete.cs). Teilklasse DiagGui
public partial class DiagGui
{
    // ab v4.10: Zeile der Datenbankliste. Gruppe = Kopfzeile (Gerät oder Referenzen), sonst ein Lauf darunter. Bis v4.09
    // ein natives Listenfeld mit eigenen Gruppenköpfen (DbListView).
    // ab v4.17 (Wunsch Leonardo vom 07.12.2026): Die Zeile eines Geräts (Geraet) zeigt das Gerät, nicht mehr seinen
    // neuesten Lauf: Datum des letzten Laufs (Neu), die neuesten gemessenen Benchmarkwerte (E, Bench) und die Befunde des
    // neuesten Laufs mit Befunden (Befund). Aufgeklappt stehen darunter alle Läufe, auch der neueste. Der Haken der Zeile
    // nimmt das Gerät mit seinem neuesten Benchmark ins Dashboard (E). Bis v4.16 stand die Zeile für den neuesten Lauf,
    // und beim 6600K blieben Punkte und Messwerte leer, weil sein neuester Lauf nur ein Lasttest war.
    public class DbZeile : ListenZeile
    {
        public DbEntry E; public string Key = "", Name = ""; public bool Gruppe; public int Anzahl = 1;
        // Lauf, aus dem die Hardware der Gerätezeile stammt: der neueste mit Hardwareangaben (ab v4.15, Deck-Karte 239).
        // Der neueste Lauf selbst kann ohne sie sein (nur Optimierung oder Wartung).
        public DbEntry Hw;
        public bool Geraet; public DbEntry Neu, Bench, Befund;
    }

    internal ListenSeite dbSeite;
    internal DetailKarte dbDetail;
    internal HashSet<string> dbHaken = new HashSet<string>();
    internal LinkLabel lnkDbName, lnkDbRef, lnkDbBasis, lnkDbExport, lnkDbDelete;
    Button btnDbFolder; internal Button btnDbEinzeln;
    Label lblDbHint;
    FlowLayoutPanel dbFuss;

    static string DbKey(DbEntry e) { return e.IsReference ? "REF" : (String.IsNullOrEmpty(e.GeraetKey) ? "PC:" + (e.Computer ?? "").ToUpperInvariant() : e.GeraetKey); }

    // Liste, auf die sich Kontextmenü, Tasten und Aktionen beziehen: neben Ergebnis und Vergleich die Geräteliste, sonst die Tabelle
    internal ZeilenListe DbListe { get { return lvGer != null && gerStand != GER_AUS ? lvGer : lvDb; } }

    // markierte Läufe (Zeilen der Liste), in der Reihenfolge der Liste. Ab v4.17 ohne Zeilen von Geräten: Bericht, Ordner,
    // Export, Referenz und Entfernen gelten nur für Läufe.
    internal List<DbEntry> DbMarkierte()
    {
        List<DbEntry> l = new List<DbEntry>();
        ZeilenListe lv = DbListe;
        if (lv != null) foreach (ListenZeile z in lv.Zeilen) if (lv.Markiert.Contains(z)) { DbZeile d = z as DbZeile; if (d != null && d.E != null && !d.Geraet) l.Add(d.E); }
        return l;
    }
    internal DbZeile DbMarkierteZeile() { ZeilenListe lv = DbListe; if (lv == null) return null; List<ListenZeile> m = lv.Markiert; return m.Count == 1 ? m[0] as DbZeile : null; }
    // genau eine Zeile markiert, und sie gehört zu einem Gerät
    internal DbZeile DbMarkiertesGeraet() { DbZeile z = DbMarkierteZeile(); return z != null && z.Geraet ? z : null; }

    HashSet<string> expandedGroups = new HashSet<string>();

    List<string> GetExpandableKeys()
    {
        List<string> keys = new List<string>();
        Dictionary<string, int> counts = new Dictionary<string, int>();
        foreach (DbEntry e in db)
        {
            string k = DbKey(e);
            if (!counts.ContainsKey(k)) counts[k] = 0;
            counts[k]++;
        }
        // ab v4.17 lässt sich jedes Gerät aufklappen (darunter stehen alle seine Läufe), die Referenzen ab zwei Einträgen
        foreach (KeyValuePair<string, int> kv in counts)
        {
            if (kv.Value > 1 || kv.Key != "REF") keys.Add(kv.Key);
        }
        return keys;
    }

    void SetAllGroupsCollapsed(bool collapse)
    {
        if (collapse)
        {
            expandedGroups.Clear();
        }
        else
        {
            foreach (string k in GetExpandableKeys())
            {
                expandedGroups.Add(k);
            }
        }
        FillDbList();
    }

    void ToggleAllGroups()
    {
        List<string> expandable = GetExpandableKeys();
        bool anyCollapsed = (expandedGroups.Count < expandable.Count);
        SetAllGroupsCollapsed(!anyCollapsed);
    }

    void ToggleGroup(string k)
    {
        if (expandedGroups.Contains(k))
            expandedGroups.Remove(k);
        else
            expandedGroups.Add(k);
        FillDbList();
    }

    void UpdateToggleGroupsButton()
    {
        if (btnToggleGroups == null) return;
        List<string> expandable = GetExpandableKeys();
        if (expandable.Count == 0)
        {
            btnToggleGroups.Enabled = false;
            btnToggleGroups.Text = "Alle aufklappen";
            Tip(btnToggleGroups, "Keine Gerätegruppen mit mehreren Prüfungen vorhanden.");
            return;
        }
        btnToggleGroups.Enabled = true;
        bool anyCollapsed = (expandedGroups.Count < expandable.Count);
        btnToggleGroups.Text = anyCollapsed ? "Alle aufklappen" : "Alle einklappen";
        Tip(btnToggleGroups, anyCollapsed ? "Klappt alle Geräte auf." : "Klappt alle Geräte ein.");
    }

    int dbSortCol = -1;
    bool dbSortAsc = true;
    Button btnRename;
    internal Button btnCompare, btnDashboard, btnVerlauf, btnOpenReport, btnExport, btnSetRef, btnToggleGroups;

    // Spalte: 0 System, 1 Datum, 2 Punkte, 3 CPU, 4 GPU, 5 RAM, 6 CPU multi, 7 RAM lesen, 8 Grafiktest, 9 Befunde
    internal void OnDbColumnClick(int spalte)
    {
        if (spalte == dbSortCol)
        {
            dbSortAsc = !dbSortAsc;
        }
        else
        {
            dbSortCol = spalte;
            dbSortAsc = (spalte == 0 || spalte == 3 || spalte == 4 || spalte == 5);
        }
        FillDbList();
    }

    string PromptInput(string prompt, string title, string defaultValue)
    {
        Form dlg = new Form();
        dlg.Text = title;
        dlg.FormBorderStyle = FormBorderStyle.FixedDialog;
        dlg.MaximizeBox = false; dlg.MinimizeBox = false;
        dlg.StartPosition = FormStartPosition.CenterParent;
        dlg.ClientSize = new Size(UI.S(440), UI.S(145));
        dlg.BackColor = UI.Bg; dlg.Font = new Font("Segoe UI", 9f);

        Label lbl = new Label();
        lbl.Text = prompt;
        lbl.Location = new Point(UI.S(16), UI.S(14));
        lbl.Size = new Size(UI.S(408), TextRenderer.MeasureText(prompt, dlg.Font, new Size(UI.S(408), int.MaxValue), TextFormatFlags.WordBreak).Height + UI.S(4));

        TextBox tb = new TextBox();
        tb.Text = defaultValue ?? "";
        tb.Location = new Point(UI.S(16), lbl.Bottom + UI.S(6));
        tb.Size = new Size(UI.S(408), UI.S(24));
        tb.BackColor = UI.Panel;
        tb.ForeColor = UI.Text;
        tb.BorderStyle = BorderStyle.FixedSingle;

        Button btnOk = UI.Primary("Speichern");
        btnOk.DialogResult = DialogResult.OK;

        Button btnCancel = UI.Secondary("Abbrechen");
        btnCancel.DialogResult = DialogResult.Cancel;
        dlg.ClientSize = new Size(UI.S(440), UI.DialogKnoepfe(UI.S(440), UI.S(16), tb.Bottom + UI.S(18), btnCancel, btnOk));

        dlg.Controls.Add(lbl); dlg.Controls.Add(tb); dlg.Controls.Add(btnOk); dlg.Controls.Add(btnCancel);
        dlg.AcceptButton = btnOk; dlg.CancelButton = btnCancel;
        UI.ThemeDialog(dlg);

        return dlg.ShowDialog(this) == DialogResult.OK ? tb.Text : null;
    }

    void RenameSelectedEntry()
    {
        DbEntry target = null;
        DbZeile lvi = DbMarkierteZeile();
        if (lvi != null) target = lvi.E;
        else if (CheckedEntries().Count == 1) { target = CheckedEntries()[0]; foreach (ListenZeile z in DbListe.Zeilen) { DbZeile d = z as DbZeile; if (d != null && d.E == target) { lvi = d; break; } } }
        if (target == null || target.IsReference) return;

        // Zeile eines Geräts: Der Name gilt für alle Läufe des Geräts
        bool isMasterGroup = lvi != null && lvi.Geraet;
        List<string> pathsToRename = new List<string>();
        string currentName = "";

        if (isMasterGroup)
        {
            string devKey = !String.IsNullOrEmpty(target.GeraetKey) ? target.GeraetKey : "PC:" + (target.Computer ?? "").ToUpperInvariant();
            foreach (DbEntry e in db)
            {
                if (e.IsReference) continue;
                string ek = !String.IsNullOrEmpty(e.GeraetKey) ? e.GeraetKey : "PC:" + (e.Computer ?? "").ToUpperInvariant();
                if (ek == devKey)
                {
                    if (!String.IsNullOrEmpty(e.Path) && !pathsToRename.Contains(e.Path)) pathsToRename.Add(e.Path);
                    if (String.IsNullOrEmpty(currentName) && !String.IsNullOrEmpty(e.Name)) currentName = e.Name;
                }
            }
        }

        if (pathsToRename.Count == 0 && !String.IsNullOrEmpty(target.Path))
        {
            pathsToRename.Add(target.Path);
        }
        if (String.IsNullOrEmpty(currentName)) currentName = target.DisplayName;

        string promptText = (isMasterGroup && pathsToRename.Count > 1)
            ? "Anzeigename für dieses Gerät (" + pathsToRename.Count + " Prüfungen) eingeben:\r\nRechnername bleibt: " + target.Computer
            : "Anzeigename für dieses System eingeben (z. B. Vor Reinigung oder Neuer Treiber):\r\nRechnername bleibt: " + target.Computer;

        string newName = PromptInput(promptText, "Systemnamen bearbeiten", currentName);
        if (newName == null) return;
        newName = newName.Trim();
        if (newName.Length == 0 || newName == currentName) return;

        // ab 3.54: Datenbankdatei und Berichtsordner bekommen den neuen Namen (Name_Datum_Zeit), über den Arbeitsprozess
        // ein führendes - hielte powershell.exe -File für einen Parameternamen
        newName = newName.Replace("\"", "'").Replace("\r", " ").Replace("\n", " ").TrimEnd('\\').Trim().TrimStart('-', ' ');
        if (newName.Length == 0) return;
        List<string> lines;
        string res = RunHelperPumped("-Umbenennen " + Q(String.Join("|", pathsToRename.ToArray())) + " -NeuerName " + Q(newName), out lines, 120);
        ReloadDb();
        if (!res.StartsWith("1")) UI.Hinweis("Der Name konnte nicht geändert werden.\r\n\r\n" + String.Join("\r\n", lines.ToArray()), "Systemnamen bearbeiten", this);
    }

    Control BuildDbPage()
    {
        dbSeite = new ListenSeite("Alle Geräte", "Je Gerät eine Zeile mit seinen neuesten Messwerten, aufgeklappt darunter alle seine Prüfungen. Ein Klick auf einen Spaltenkopf sortiert, ein Doppelklick auf eine Prüfung zeigt ihr Ergebnis. Zum Vergleichen Geräte oder Prüfungen auswählen.", "Im Dashboard vergleichen");
        listenSeiten.Add(dbSeite);
        btnDashboard = dbSeite.BandKnopf;
        btnDashboard.Click += delegate { VergleicheAuswahl(); };
        btnDashboard.Enabled = false;
        Tip(btnDashboard, "Stellt die ausgewählten Prüfungen im Fenster gegenüber, höchstens sechs. Eine einzelne Prüfung wird mit der letzten Prüfung dieses PCs verglichen.");
        dbSeite.BandVerweis.LinkClicked += delegate { HebeHakenAuf(); };
        Tip(dbSeite.BandVerweis, "Entfernt alle Haken.");

        lblDbHint = Lbl("Graue Einträge enthalten keine Benchmark-Werte.", UI.SchriftHinweis, false, UI.Muted); lblDbHint.Margin = new Padding(0, UI.S(6), 0, 0);
        dbSeite.Links.Controls.Add(lblDbHint);

        btnDbEinzeln = UI.Secondary("Einzelansicht"); btnDbEinzeln.Margin = new Padding(0); btnDbEinzeln.Click += delegate { ZeigeErgebnisse(false); };
        Tip(btnDbEinzeln, "Zurück zum Ergebnis einer Prüfung mit der Geräteliste links daneben.");
        Button imp = UI.Secondary("Importieren …"); imp.Margin = new Padding(UI.S(8), 0, 0, 0); imp.Click += delegate { ImportRuns(); };
        Tip(imp, "Importiert Prüfungen samt Bericht aus Ergebnisdateien, .minibench-Paketen, .zip-Archiven, .json-Dateien oder Berichtsordnern in die Datenbank.");
        btnToggleGroups = UI.Secondary("Alle aufklappen"); btnToggleGroups.Margin = new Padding(UI.S(8), 0, 0, 0); btnToggleGroups.Click += delegate { ToggleAllGroups(); };
        Tip(btnToggleGroups, "Klappt alle Geräte ein oder aus.");
        Button rel = UI.Secondary("Aktualisieren"); rel.Margin = new Padding(UI.S(8), 0, 0, 0); rel.Click += delegate { RefreshAndSync(); };
        Tip(rel, "Liest Datenbank und Referenz neu ein. Ist ein Netzlaufwerk eingerichtet und erreichbar, werden Berichte, Datenbank und Änderungsprotokolle vorher in beide Richtungen abgeglichen.");
        btnDbClean = UI.Secondary("Aufräumen …"); btnDbClean.Margin = new Padding(UI.S(8), 0, 0, 0); btnDbClean.Click += delegate { CleanData(); }; btnDbClean.Enabled = dataDir.Length > 0;
        dbSeite.Rechts.Controls.Add(btnDbEinzeln); dbSeite.Rechts.Controls.Add(imp); dbSeite.Rechts.Controls.Add(btnToggleGroups); dbSeite.Rechts.Controls.Add(rel); dbSeite.Rechts.Controls.Add(btnDbClean);

        // Fuß: Ablage und Meldung der Datenpflege
        dbFuss = new FlowLayoutPanel(); dbFuss.FlowDirection = FlowDirection.TopDown; dbFuss.WrapContents = false; dbFuss.AutoSize = true; dbFuss.AutoSizeMode = AutoSizeMode.GrowAndShrink; dbFuss.BackColor = UI.Panel;
        lblDbPath = Lbl(NasAblage.AblageText(dataDir), UI.SchriftHinweis, false, UI.Muted); lblDbPath.Margin = new Padding(0, 0, 0, 0); dbFuss.Controls.Add(lblDbPath);
        lblDbClean = Lbl(DatenpflegeInfo, UI.SchriftHinweis, false, UI.Muted); lblDbClean.Visible = DatenpflegeInfo.Length > 0; lblDbClean.Margin = new Padding(0, UI.S(2), 0, 0); dbFuss.Controls.Add(lblDbClean);
        dbSeite.Seite.Resize += delegate { int w = Math.Max(UI.S(200), dbSeite.Seite.ClientSize.Width); lblDbPath.MaximumSize = new Size(w, 0); lblDbClean.MaximumSize = new Size(w, 0); };
        dbFuss.SizeChanged += delegate { dbSeite.Ordne(); };

        lvDb = new ZeilenListe(); lvDb.Tipp = tip; lvDb.Zeichner = ZeichneDbZeile; lvDb.Mehrfach = true; lvDb.ZeilenHoehe = UI.S(44);
        lvDb.Leer = "Noch keine Prüfungen gespeichert. Die erste Prüfung mit Benchmark legt den ersten Eintrag an; \"Importieren …\" übernimmt frühere Prüfungen.";
        lvDb.Spalten.Add(new ListenSpalte("System", 0, false, 0)); lvDb.Spalten.Add(new ListenSpalte("Zuletzt", UI.S(104), false, 1));
        lvDb.Spalten.Add(new ListenSpalte("Punkte", UI.S(70), true, 2)); lvDb.Spalten.Add(new ListenSpalte("CPU multi", UI.S(80), true, 6));
        lvDb.Spalten.Add(new ListenSpalte("RAM lesen", UI.S(88), true, 7)); lvDb.Spalten.Add(new ListenSpalte("Grafik", UI.S(82), true, 8));
        lvDb.Spalten.Add(new ListenSpalte("    Befunde", UI.S(86), false, 9));
        lvDb.Spalten[6].Hinweis = "Befunde der Prüfung: kritisch / Warnungen / Hinweise. In der Zeile eines Geräts die der neuesten Prüfung mit Befunden.";
        lvDb.Spalten[5].Hinweis = "Bilder je Sekunde im Rendertest, sonst der Speicherdurchsatz der Grafikeinheit";
        dbSpaltenBreiten = new int[lvDb.Spalten.Count]; for (int i = 0; i < dbSpaltenBreiten.Length; i++) dbSpaltenBreiten[i] = lvDb.Spalten[i].Breite;
        lvDb.Resize += delegate { OrdneDbSpalten(); };
        lvDb.SpalteGeklickt += OnDbColumnClick;
        lvDb.HakenGeklickt += delegate(ListenZeile z) { if (SchalteHaken((DbZeile)z)) FillDbList(); };
        lvDb.AufklappGeklickt += delegate(ListenZeile z) { ToggleGroup(((DbZeile)z).Key); };
        // Doppelklick: Lauf öffnet sein Ergebnis im Fenster (bis v4.18 den HTML-Bericht im Browser), Gerät klappt auf oder zu (ab v4.17 steht die Gerätezeile für keinen Lauf)
        lvDb.Geoeffnet += delegate(ListenZeile z) { DbZeile d = (DbZeile)z; if (d.Geraet) ToggleGroup(d.Key); else if (d.E != null) { if (d.E.IsReference) OpenEntry(d.E); else ZeigeLauf(d.E, ANS_UEBERSICHT); } };
        lvDb.MarkierungGeaendert += delegate { UpdateDbButtons(); };
        lvDb.KeyDown += delegate(object sender, KeyEventArgs e) { if (DbTaste(e.KeyData)) e.Handled = true; };
        Tip(lvDb, "Alle gespeicherten Geräte und Prüfungen. Ein Klick auf die Spaltenköpfe sortiert nach Datum, Gesamtwertung oder Messwert; nach CPU, GPU und RAM sortiert das Kontextmenü. Tasten: Leertaste setzt oder entfernt den Haken der markierten Prüfungen, Entf entfernt sie (mit Rückfrage), F2 benennt um.");

        lvDb.ContextMenu = DbMenue(false);

        // Detailbereich rechts: der markierte Lauf mit den Aktionen, die bis v4.09 im Menü "Aktionen" standen
        dbDetail = new DetailKarte(); dbDetail.Zeichne = ZeichneDbDetail; dbDetail.AutoScroll = true; dbDetail.Padding = new Padding(0);
        dbDetail.Scroll += delegate { dbDetail.Invalidate(); }; dbDetail.MouseWheel += delegate { dbDetail.Invalidate(); };
        dbSeite.SeitenteilBreite = 320;
        // im niedrigen Fenster bekommt die Liste den Platz; die Aktionen gibt es auch im Kontextmenü (ab v4.15, Deck-Karte 239)
        dbSeite.SeitenteilMinHoehe = 420;
        lnkDbName = KartenVerweis("Name ändern"); lnkDbName.Margin = new Padding(0); lnkDbName.LinkClicked += delegate { RenameSelectedEntry(); };
        Tip(lnkDbName, "Ändert den Anzeigenamen des markierten Systems (F2). In der Zeile eines Geräts gilt der Name für alle seine Prüfungen.");
        btnOpenReport = UI.Secondary("Ergebnis ansehen"); btnOpenReport.Margin = new Padding(0);
        btnOpenReport.Click += delegate { DbEntry s = SelectedDbEntry(); if (s != null) ZeigeLauf(s, ANS_UEBERSICHT); };
        Tip(btnOpenReport, "Zeigt die markierte Prüfung im Fenster: Übersicht, Befunde, Messwerte, Sensoren, Verlauf und Details. Eine HTML-Ansicht für den Browser steht im Kontextmenü.");
        btnVerlauf = UI.Secondary("Verlauf"); btnVerlauf.Margin = new Padding(0);
        btnVerlauf.Click += delegate { OpenDeviceHistory(); };
        Tip(btnVerlauf, "Zeigt Punkte und Messwerte des markierten Geräts über alle seine Prüfungen.");
        btnDbFolder = UI.Secondary("Ordner"); btnDbFolder.Margin = new Padding(0);
        btnDbFolder.Click += delegate { DbEntry s = SelectedDbEntry(); if (s != null) OpenEntryFolder(s); };
        Tip(btnDbFolder, "Öffnet den Berichtsordner der markierten Prüfung im Explorer.");
        lnkDbRef = KartenVerweis("Als Referenz festlegen"); lnkDbRef.LinkClicked += delegate { SetSelectedAsReference(); };
        Tip(lnkDbRef, "Legt das markierte System als dauerhafte Vergleichsreferenz (100 %) fest.");
        lnkDbBasis = KartenVerweis("Als Basis vergleichen"); lnkDbBasis.LinkClicked += delegate { VergleicheMitBasis(); };
        Tip(lnkDbBasis, "Vergleicht mit der markierten Prüfung als Basis (100 %), zusammen mit den ausgewählten Prüfungen. Die gespeicherte Referenz bleibt unverändert.");
        lnkDbExport = KartenVerweis("Als Paket exportieren …"); lnkDbExport.LinkClicked += delegate { ExportSelected(); };
        Tip(lnkDbExport, "Exportiert die markierte Prüfung als eigenständiges Paket.");
        lnkDbDelete = KartenVerweis("Prüfung entfernen …"); lnkDbDelete.LinkClicked += delegate { DeleteSelected(); };
        Tip(lnkDbDelete, "Verschiebt die markierte Prüfung oder die ausgewählten Prüfungen samt Berichtsordner ins Archiv des Datenordners (mit Rückfrage).");
        foreach (LinkLabel l in new LinkLabel[] { lnkDbRef, lnkDbBasis, lnkDbExport, lnkDbDelete }) l.Margin = new Padding(0);
        foreach (Button b in new Button[] { btnOpenReport, btnVerlauf, btnDbFolder }) b.Padding = new Padding(UI.S(6), UI.S(3), UI.S(6), UI.S(3));
        foreach (Control c in new Control[] { lnkDbName, btnOpenReport, btnVerlauf, btnDbFolder, lnkDbRef, lnkDbBasis, lnkDbExport, lnkDbDelete }) dbDetail.Controls.Add(c);
        dbDetail.Resize += delegate { OrdneDbDetail(); };

        // unbenutzte Knöpfe früherer Versionen bleiben als Felder für die Hinweise bestehen
        btnSetRef = UI.Secondary("Als Referenz ..."); Tip(btnSetRef, "Legt das markierte System als dauerhafte Vergleichsreferenz fest.");
        btnRename = UI.Secondary("Name ändern ..."); Tip(btnRename, "Ändert den Anzeigenamen des markierten Systems.");
        btnExport = UI.Secondary("Als Paket exportieren ..."); Tip(btnExport, "Exportiert die markierte Prüfung als eigenständiges Paket.");
        btnCompare = UI.Secondary("Vergleichen");

        dbSeite.Fuege(lvDb, dbDetail, dbFuss);
        FillDbList();
        return dbSeite.Seite;
    }

    // Kontextmenü eines Laufs oder Geräts, für die Tabelle und (liste) für die Geräteliste neben dem Ergebnis
    internal ContextMenu DbMenue(bool liste)
    {
        ContextMenu cm = new ContextMenu();
        MenuItem miErgebnis = new MenuItem("Ergebnis ansehen", delegate { DbZeile gz = DbMarkiertesGeraet(); DbEntry s = gz != null ? gz.E : SelectedDbEntry(); if (s != null) ZeigeLauf(s, ANS_UEBERSICHT); });
        MenuItem miDashboard = new MenuItem("Vergleichen", delegate { VergleicheAuswahl(); });
        MenuItem miHistory = new MenuItem("Verlauf des Geräts", delegate { OpenDeviceHistory(); });
        MenuItem miHtmlDash = new MenuItem("HTML-Dashboard im Browser", delegate { OpenDashboard(); });
        MenuItem miSetRef = new MenuItem("Als Referenz festlegen", delegate { SetSelectedAsReference(); });
        MenuItem miDashboardBase = new MenuItem("Als Basis vergleichen", delegate { VergleicheMitBasis(); });
        MenuItem miExpandAll = new MenuItem("Alle aufklappen", delegate { SetAllGroupsCollapsed(false); });
        MenuItem miCollapseAll = new MenuItem("Alle einklappen", delegate { SetAllGroupsCollapsed(true); });
        MenuItem miSort = new MenuItem("Sortieren nach");
        miSort.MenuItems.Add(new MenuItem("Prozessor", delegate { OnDbColumnClick(3); }));
        miSort.MenuItems.Add(new MenuItem("Grafik", delegate { OnDbColumnClick(4); }));
        miSort.MenuItems.Add(new MenuItem("Arbeitsspeicher", delegate { OnDbColumnClick(5); }));
        miSort.MenuItems.Add(new MenuItem("Datum, neueste zuerst", delegate { dbSortCol = -1; dbSortAsc = true; FillDbList(); }));
        MenuItem miRename = new MenuItem("Name ändern ...", delegate { RenameSelectedEntry(); });
        MenuItem miOpen = new MenuItem("Im Browser ansehen (HTML)", delegate { DbEntry s = SelectedDbEntry(); if (s != null) OpenEntry(s); });
        MenuItem miFolder = new MenuItem("Berichtsordner öffnen", delegate { DbEntry s = SelectedDbEntry(); if (s != null) OpenEntryFolder(s); });
        MenuItem miExport = new MenuItem("Als Paket exportieren ...", delegate { ExportSelected(); });
        MenuItem miDelete = new MenuItem("Aus Datenbank entfernen", delegate { DeleteSelected(); });
        cm.MenuItems.AddRange(new MenuItem[] { miErgebnis, miHistory, miDashboard, miDashboardBase, miSetRef, new MenuItem("-") });
        // Auf- und Zuklappen und Sortieren stehen in der Geräteliste im Menü "Verwalten"
        if (!liste) cm.MenuItems.AddRange(new MenuItem[] { miExpandAll, miCollapseAll, miSort, new MenuItem("-") });
        cm.MenuItems.AddRange(new MenuItem[] { miRename, miOpen, miHtmlDash, miFolder, miExport, new MenuItem("-"), miDelete });
        cm.Popup += delegate {
            List<string> expandable = GetExpandableKeys();
            miExpandAll.Enabled = expandable.Count > 0 && expandedGroups.Count < expandable.Count;
            miCollapseAll.Enabled = expandable.Count > 0 && expandedGroups.Count > 0;
            List<DbEntry> selL = DbMarkierte(), chkL = CheckedEntries();
            int selN = selL.Count, chkN = chkL.Count;
            // Ohne Benchmark-Werte gibt es nichts zu vergleichen und keine Referenz
            DbEntry eins = selN == 1 ? selL[0] : selN == 0 && chkN == 1 ? chkL[0] : null; bool werte = eins != null && eins.HasBench;
            miDashboard.Enabled = chkN >= 1 || selL.Exists(delegate(DbEntry e) { return e.HasBench; });
            miHistory.Enabled = (GetSelectedDeviceTarget() != null);
            miSetRef.Enabled = werte;
            miDashboardBase.Enabled = werte;
            DbEntry selTarget = null;
            if (selN == 1) selTarget = selL[0];
            else if (chkN == 1) selTarget = chkL[0];
            miRename.Enabled = DbMarkiertesGeraet() != null || (selTarget != null && !selTarget.IsReference && (selN == 1 || (selN == 0 && chkN == 1)));
            miOpen.Enabled = selN == 1; miFolder.Enabled = selN == 1; miErgebnis.Enabled = DbMarkiertesGeraet() != null || (selN == 1 && !selL[0].IsReference);
            miExport.Enabled = selN == 1 || (selN == 0 && chkN == 1);
            // In der Geräteliste stehen Haken für den Vergleich; dort gilt Entfernen nur dem markierten Lauf
            if (liste) chkN = 0;
            miDelete.Enabled = chkN >= 1 || selN >= 1;
            miDelete.Text = chkN > 1 ? String.Format("Ausgewählte Prüfungen entfernen ({0})", chkN) : "Aus Datenbank entfernen";
        };
        return cm;
    }

    // Schmale Liste (ab v4.15, Deck-Karte 239): Bis v4.14 blieben alle Messspalten stehen, und der Gerätename schrumpfte im
    // kleinen Fenster auf wenige Buchstaben. Jetzt entfallen zuerst RAM lesen, dann CPU multi, dann Grafik, solange der
    // Name sonst schmaler als 220 Punkte würde. Punkte, Datum und Befunde bleiben immer.
    internal int[] dbSpaltenBreiten;
    static readonly int[] dbEntbehrlich = new int[] { 4, 3, 5 };
    internal void OrdneDbSpalten()
    {
        if (lvDb == null || dbSpaltenBreiten == null || lvDb.Width <= 0) return;
        int fest = 0;
        for (int i = 1; i < lvDb.Spalten.Count; i++) { lvDb.Spalten[i].Breite = dbSpaltenBreiten[i]; fest += dbSpaltenBreiten[i]; }
        int frei = lvDb.Width - UI.S(80);
        foreach (int i in dbEntbehrlich)
        {
            if (frei - fest >= UI.S(220)) break;
            fest -= dbSpaltenBreiten[i]; lvDb.Spalten[i].Breite = 0;
        }
        lvDb.Invalidate();
    }

    // Befunde "0 / 2 / 5" farbig: kritisch rot und Warnungen gelb, sobald es welche gibt
    static void ZeichneBefunde(Graphics g, string befunde, Rectangle r, bool blass)
    {
        string[] t = (befunde ?? "").Split('/');
        int k, w, h;
        if (t.Length != 3 || !int.TryParse(t[0].Trim(), out k) || !int.TryParse(t[1].Trim(), out w) || !int.TryParse(t[2].Trim(), out h)) { ZeilenListe.Schreibe(g, befunde, ZeilenListe.FKlein, r, UI.Muted, false); return; }
        int x = r.X;
        string[] teile = new string[] { k.ToString(), "/", w.ToString(), "/", h.ToString() };
        Color[] farbe = new Color[] { k > 0 && !blass ? UI.Crit : UI.Muted, UI.Muted, w > 0 && !blass ? UI.Warn : UI.Muted, UI.Muted, UI.Muted };
        for (int i = 0; i < teile.Length; i++)
        {
            Font f = (i == 0 && k > 0) || (i == 2 && w > 0) ? ZeilenListe.FKopf : ZeilenListe.FKlein;
            int tw = TextRenderer.MeasureText(g, teile[i], f, new Size(int.MaxValue, int.MaxValue), TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix).Width;
            TextRenderer.DrawText(g, teile[i], f, new Rectangle(x, r.Y, tw + UI.S(2), r.Height), farbe[i], TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix);
            x += tw + UI.S(4);
        }
    }

    static string DbHardware(DbEntry e)
    {
        List<string> t = new List<string>();
        string c = DbEntry.CleanCpuName(e.Cpu); if (c.Length > 0) t.Add(c);
        if (e.Gpu.Length > 0) t.Add(e.Gpu);
        if (e.Ram.Length > 0) t.Add(e.Ram);
        return String.Join("  ·  ", t.ToArray());
    }

    static string DbGrafikWert(DbEntry e) { return e.Get("GPU|REND") > 0 ? Num(e.Get("GPU|REND"), "N0") + " FPS" : (e.Get("GPU|VMB") > 0 ? Num(e.Get("GPU|VMB"), "N0") + " GB/s" : ""); }

    void ZeichneDbZeile(Graphics g, ListenZeile zeile, Rectangle r, bool markiert)
    {
        DbZeile z = (DbZeile)zeile; DbEntry e = z.E; if (e == null) return;
        Rectangle voll = new Rectangle(0, r.Y, r.Right, r.Height);
        Color c = z.Blass ? UI.Muted : UI.Text;
        Rectangle c0 = lvDb.Zelle(0, voll);
        int grenze = c0.Right - UI.S(8);
        if (z.Gruppe)
        {
            int halb = r.Height / 2;
            string et = e.IsReference ? (z.Anzahl > 1 ? z.Anzahl + " Referenzen" : "Referenz") : (z.Anzahl > 1 ? z.Anzahl + " Prüfungen" : "1 Prüfung");
            int ew = ZeilenListe.EtikettBreite(et);
            int nw = Math.Min(ZeilenListe.Breite(z.Name, ZeilenListe.FFett), Math.Max(UI.S(40), grenze - r.X - (ew > 0 ? ew + UI.S(8) : 0)));
            Rectangle oben = new Rectangle(r.X, r.Y + UI.S(4), nw, halb - UI.S(2));
            ZeilenListe.Schreibe(g, z.Name, ZeilenListe.FFett, oben, c, false);
            if (ew > 0) ZeilenListe.Etikett(g, et, e.IsReference ? "akzent" : "skip", r.X + nw + UI.S(8), oben, 0);
            ZeilenListe.Schreibe(g, DbHardware(z.Hw ?? e), ZeilenListe.FKlein, new Rectangle(r.X, r.Y + halb, grenze - r.X, halb - UI.S(4)), UI.Muted, false);
        }
        else ZeilenListe.Schreibe(g, z.Name, ZeilenListe.FText, new Rectangle(r.X, r.Y, grenze - r.X, r.Height), c, false);
        Color wc = z.Gruppe ? c : UI.Muted;
        // Gerät: Datum des letzten Laufs, Messwerte aus dem neuesten Lauf mit Benchmark (E), Befunde aus dem neuesten mit Befunden
        ZeilenListe.Schreibe(g, ShortDate(z.Geraet && z.Neu != null ? z.Neu.Datum : e.Datum), ZeilenListe.FKlein, lvDb.Zelle(1, voll), wc, false);
        ZeilenListe.Schreibe(g, e.OverallScore > 0 ? Num(e.OverallScore, "N0") : "", z.Gruppe ? ZeilenListe.FFett : ZeilenListe.FText, lvDb.Zelle(2, voll), c, true);
        ZeilenListe.Schreibe(g, Num(e.Get("CPU|MT"), "N0"), ZeilenListe.FKlein, lvDb.Zelle(3, voll), wc, true);
        ZeilenListe.Schreibe(g, Num(e.Get("RAM|Lesen"), "N1") + (e.Get("RAM|Lesen") > 0 ? " GB/s" : ""), ZeilenListe.FKlein, lvDb.Zelle(4, voll), wc, true);
        ZeilenListe.Schreibe(g, DbGrafikWert(e), ZeilenListe.FKlein, lvDb.Zelle(5, voll), wc, true);
        Rectangle cb = lvDb.Zelle(6, voll);
        DbEntry eb = z.Geraet ? z.Befund : e;
        if (eb != null) ZeichneBefunde(g, eb.Befunde, new Rectangle(cb.X + UI.S(14), cb.Y, cb.Width - UI.S(14), cb.Height), z.Blass);
    }

    // Sichtbarkeit der Aktionen als eigener Zustand: Control.Visible ist falsch, solange die Seite im Hintergrund steht
    // (Neuladen nach einem Lauf), und der Detailbereich ordnete sich dann ohne seine Knöpfe
    internal Dictionary<Control, bool> dbSoll = new Dictionary<Control, bool>();
    // Visible immer setzen: Steht die Seite im Hintergrund, liefert c.Visible false, auch wenn das Element selbst sichtbar
    // ist. Bis v4.15 blieben die Aktionen deshalb beim ersten Öffnen ohne markierten Lauf übereinander an der Ecke stehen.
    void DbZeige(Control c, bool an) { dbSoll[c] = an; c.Visible = an; }
    internal bool DbSoll(Control c) { bool an; return dbSoll.TryGetValue(c, out an) && an; }

    static bool DbHatBench(DbEntry e) { return e != null && (e.HasBench || e.OverallScore > 0); }

    // Lauf eines Geräts, der die Spalte seiner Zeile füllt (Läufe neueste zuerst): Datum und Name aus dem neuesten Lauf,
    // Befunde aus dem neuesten mit Befunden, alle Messwerte aus dem neuesten mit Benchmark. Fehlt einer, der neueste Lauf.
    internal static DbEntry DbGeraetWert(List<DbEntry> laeufe, int spalte)
    {
        if (laeufe == null || laeufe.Count == 0) return null;
        if (spalte == 0 || spalte == 1) return laeufe[0];
        // Befunde des Geräts stammen aus der letzten Diagnose: Ein späterer reiner Lasttest ohne Befund hebt sie nicht auf
        if (spalte == 9) foreach (DbEntry e in laeufe) if ((e.Befunde ?? "").Length > 0 && (e.Module ?? "").Contains("Diagnose")) return e;
        foreach (DbEntry e in laeufe)
        {
            if (spalte == 9 ? (e.Befunde ?? "").Length > 0 : DbHatBench(e)) return e;
        }
        return laeufe[0];
    }

    string DbGeraetHinweis(DbZeile z)
    {
        StringBuilder sb = new StringBuilder(z.Name);
        string hw = DbHardware(z.Hw ?? z.E); if (hw.Length > 0) sb.Append("\r\n").Append(hw);
        sb.Append("\r\n").Append(z.Anzahl == 1 ? "1 Prüfung" : z.Anzahl + " Prüfungen").Append(", zuletzt ").Append(FormatRunDate(z.Neu.Datum));
        sb.Append("\r\n").Append(z.Bench != null ? "Messwerte aus der Prüfung vom " + FormatRunDate(z.Bench.Datum) : "ohne Benchmark-Werte");
        if (z.Befund != null && z.Befund != z.Bench) sb.Append("\r\nBefunde aus der Prüfung vom ").Append(FormatRunDate(z.Befund.Datum));
        sb.Append("\r\nDer Haken nimmt das Gerät mit diesen Messwerten in den Vergleich.");
        return WrapTip(sb.ToString());
    }

    // Schlüssel, unter dem eine Markierung den Neuaufbau übersteht: ein Gerät über seinen Schlüssel (sein Lauf mit Benchmark
    // kann wechseln), sonst Art und Pfad
    static string DbMarkSchluessel(DbZeile d) { return d.Geraet ? "D|" + d.Key : (d.Gruppe ? "G|" : "L|") + d.E.Path; }

    DbZeile NeueDbZeile(DbEntry e, string name, string key, bool gruppe, int anzahl)
    {
        DbZeile z = new DbZeile(); z.E = e; z.Tag = e; z.Name = name; z.Key = key; z.Gruppe = gruppe; z.Anzahl = anzahl; z.Art = gruppe ? "geraet" : "lauf";
        z.Haken = dbHaken.Contains(e.Path) ? 1 : 0;
        bool hasBench = e.HasBench || e.OverallScore > 0;
        z.Blass = !hasBench;
        z.Hinweis = WrapTip(e.DisplayName + (e.Disk.Length > 0 ? "\r\n" + e.Disk : "") + (hasBench ? "" : "\r\n(ohne Benchmark-Werte)"));
        if (gruppe) { z.Hoehe = UI.S(44); z.Aufklappbar = anzahl > 1 || key != "REF"; z.Offen = z.Aufklappbar && expandedGroups.Contains(key); }
        else { z.Hoehe = UI.S(28); z.Ebene = 1; z.Grund = 2; }
        return z;
    }

    // gespeicherte Läufe ohne die Referenzen
    int LaufAnzahl { get { int n = 0; foreach (DbEntry e in db) if (!e.IsReference) n++; return n; } }

    // Läufe je Gerät, neueste zuerst; "REF" sind die Referenzen und stehen nicht in der Reihenfolge der Geräte
    Dictionary<string, List<DbEntry>> DbGruppen(out List<string> geraete)
    {
        Dictionary<string, List<DbEntry>> m = new Dictionary<string, List<DbEntry>>(); geraete = new List<string>();
        foreach (DbEntry e in db)
        {
            string k = DbKey(e); List<DbEntry> l;
            if (!m.TryGetValue(k, out l)) { l = new List<DbEntry>(); m[k] = l; if (k != "REF") geraete.Add(k); }
            l.Add(e);
        }
        foreach (List<DbEntry> l in m.Values) l.Sort(delegate(DbEntry a, DbEntry b) { return String.Compare(b.Datum, a.Datum, StringComparison.Ordinal); });
        return m;
    }

    static DbEntry DbLeitReferenz(List<DbEntry> l) { foreach (DbEntry e in l) if (e.DisplayName.IndexOf("Median", StringComparison.OrdinalIgnoreCase) >= 0) return e; return l[0]; }

    // ab v4.17 steht die Zeile für das Gerät: Werte aus dem neuesten Lauf mit Benchmark, darunter alle Läufe
    DbZeile NeueGeraetezeile(string k, List<DbEntry> laeufe)
    {
        DbEntry neu = laeufe[0], bench = DbGeraetWert(laeufe, 2), befund = DbGeraetWert(laeufe, 9);
        // ab v4.15: ein eigener Name (auch aus einem älteren Lauf) vor dem Namen, den ein Lauf selbst eingesetzt hat
        string name = "";
        foreach (DbEntry e in laeufe) if (!String.IsNullOrEmpty(e.Name) && DbEntry.KurzName(e.Name, e.Computer) == e.Name) { name = e.Name; break; }
        if (name.Length == 0) foreach (DbEntry e in laeufe) if (!String.IsNullOrEmpty(e.Name)) { name = e.DisplayName; break; }
        if (String.IsNullOrEmpty(name)) name = !String.IsNullOrEmpty(neu.DisplayName) ? neu.DisplayName : (!String.IsNullOrEmpty(neu.Computer) ? neu.Computer : "System");
        DbZeile z = NeueDbZeile(bench, name, k, true, laeufe.Count);
        z.Geraet = true; z.Neu = neu; z.Bench = DbHatBench(bench) ? bench : null; z.Befund = befund.Befunde.Length > 0 ? befund : null;
        foreach (DbEntry e in laeufe) if (DbHardware(e).Length > 0) { z.Hw = e; break; }
        z.Hinweis = DbGeraetHinweis(z);
        if (z.Haken == 0 && !z.Offen) foreach (DbEntry e in laeufe) if (dbHaken.Contains(e.Path)) { z.Haken = 2; break; }
        return z;
    }

    // Klick auf ein Kästchen. Am zugeklappten Gerät hebt er auch die Haken seiner älteren Läufe auf, sonst gilt er dem Lauf
    // der Zeile (beim Gerät dem neuesten mit Benchmark).
    bool SchalteHaken(DbZeile z)
    {
        if (z == null || z.E == null || String.IsNullOrEmpty(z.E.Path)) return false;
        if (z.Haken == 2) { foreach (DbEntry e in db) if (DbKey(e) == z.Key) dbHaken.Remove(e.Path); }
        else if (!dbHaken.Remove(z.E.Path)) dbHaken.Add(z.E.Path);
        return true;
    }

    internal void FillDbList()
    {
        if (lvDb == null) return;

        // Markierung über den Neuaufbau halten (Pfad und Art der Zeile)
        List<string> selKeys = new List<string>();
        foreach (ListenZeile z in lvDb.Markiert) { DbZeile d = z as DbZeile; if (d != null && d.E != null) selKeys.Add(DbMarkSchluessel(d)); }

        List<string> orderedKeys; Dictionary<string, List<DbEntry>> grpMap = DbGruppen(out orderedKeys);

        // ab v4.17 sortiert die Liste Geräte nach dem, was ihre Zeile zeigt: Datum des letzten Laufs, Messwerte des neuesten
        // Laufs mit Benchmark, Befunde des neuesten Laufs mit Befunden
        int sortSpalte = dbSortCol >= 0 ? dbSortCol : 1;
        orderedKeys.Sort(delegate(string k1, string k2) {
            DbEntry e1 = DbGeraetWert(grpMap[k1], sortSpalte);
            DbEntry e2 = DbGeraetWert(grpMap[k2], sortSpalte);
            if (e1 == null && e2 == null) return 0;
            if (e1 == null) return 1;
            if (e2 == null) return -1;
            int r = CompareDbEntries(e1, e2, dbSortCol >= 0 ? dbSortCol : 1);
            if (dbSortCol < 0) return -r;
            return dbSortAsc ? r : -r;
        });

        // ab v4.10 steht die Referenz oben (bis v4.09 am Ende der Liste)
        if (grpMap.ContainsKey("REF")) orderedKeys.Insert(0, "REF");

        lvDb.Zeilen.Clear();
        int geraete = 0;
        foreach (string k in orderedKeys)
        {
            List<DbEntry> entries = grpMap[k];
            if (entries.Count == 0) continue;

            if (k == "REF")
            {
                if (entries.Count == 1) lvDb.Zeilen.Add(NeueDbZeile(entries[0], entries[0].DisplayName, k, true, 1));
                else
                {
                    DbZeile kopf = NeueDbZeile(DbLeitReferenz(entries), "Referenz-Systeme", k, true, entries.Count);
                    lvDb.Zeilen.Add(kopf);
                    if (kopf.Offen) foreach (DbEntry e in entries) lvDb.Zeilen.Add(NeueDbZeile(e, e.DisplayName, k, false, 1));
                }
            }
            else
            {
                geraete++;
                DbZeile kopf = NeueGeraetezeile(k, entries);
                lvDb.Zeilen.Add(kopf);
                if (kopf.Offen) for (int i = 0; i < entries.Count; i++) lvDb.Zeilen.Add(NeueDbZeile(entries[i], entries[i].DisplayName, k, false, 1));
            }
        }

        // ab v4.22 bleiben Haken beim Zuklappen erhalten; das Kästchen des Geräts zeigt sie als teilweise angehakt
        HashSet<string> vorhanden = new HashSet<string>();
        foreach (DbEntry e in db) vorhanden.Add(e.Path);
        dbHaken.IntersectWith(vorhanden);
        lvDb.SortSpalte = dbSortCol < 0 ? 1 : dbSortCol; lvDb.SortAuf = dbSortCol < 0 ? false : dbSortAsc;
        lvDb.Aktualisiere();
        List<ListenZeile> wieder = new List<ListenZeile>();
        foreach (ListenZeile z in lvDb.Zeilen) { DbZeile d = (DbZeile)z; if (selKeys.Contains(DbMarkSchluessel(d))) wieder.Add(z); }
        lvDb.MarkiereMehrere(wieder);

        SetText(dbSeite.Anzahl, Mehrzahl(geraete, "Gerät", "Geräte") + "  ·  " + Mehrzahl(LaufAnzahl, "Prüfung", "Prüfungen"));
        // ab v4.15 kein zweites Mal der Datenordner im Kopf: Er steht vollständig im Fuß der Seite (Deck-Karte 239)
        SetText(dbSeite.Unter, "");
        UpdateToggleGroupsButton();
        UpdateDbButtons();
        FillGeraete();
    }

    List<DbEntry> CheckedEntries()
    {
        List<DbEntry> l = new List<DbEntry>();
        if (lvDb == null) return l;
        // in der Reihenfolge der Liste; eine Zeile je Lauf. Läufe zugeklappter Geräte folgen am Ende.
        foreach (ListenZeile z in lvDb.Zeilen) { DbZeile d = z as DbZeile; if (d != null && d.E != null && dbHaken.Contains(d.E.Path) && !l.Contains(d.E)) l.Add(d.E); }
        foreach (DbEntry e in db) if (dbHaken.Contains(e.Path) && !l.Contains(e)) l.Add(e);
        return l;
    }

    internal void UpdateDbButtons()
    {
        if (btnDashboard == null || dbSeite == null) return;
        List<DbEntry> chk = CheckedEntries();
        int chkN = chk.Count;
        int selN = DbMarkierte().Count;

        btnDashboard.Enabled = (chkN >= 1);
        btnDashboard.Text = (chkN >= 1 ? String.Format("Vergleichen ({0})", chkN) : "Vergleichen");
        List<string> namen = new List<string>(); foreach (DbEntry e in chk) if (!namen.Contains(e.DisplayName)) namen.Add(e.DisplayName);
        SetText(dbSeite.BandText, chkN == 1 ? "1 Prüfung ausgewählt" : chkN + " Prüfungen ausgewählt");
        SetText(dbSeite.BandUnter, String.Join(", ", namen.ToArray()));
        dbSeite.BandSichtbar = chkN >= 1;

        // Aktionen des Detailbereichs: für genau einen markierten Lauf; Entfernen auch für angehakte Läufe
        // ab v4.17: Ist ein Gerät markiert, gibt es nur Verlauf und Name ändern; alles andere gilt einem Lauf
        DbEntry sel = SelectedDbEntry();
        bool geraet = DbMarkiertesGeraet() != null;
        foreach (Control c in new Control[] { btnDbFolder, lnkDbRef, lnkDbBasis, lnkDbExport }) DbZeige(c, selN == 1);
        DbZeige(btnOpenReport, selN == 1 && sel != null && !sel.IsReference);
        DbZeige(btnVerlauf, (selN == 1 || geraet) && GetSelectedDeviceTarget() != null);
        DbZeige(lnkDbName, geraet || (selN == 1 && sel != null && !sel.IsReference));
        DbZeige(lnkDbDelete, selN == 1 || chkN > 0);
        SetText(lnkDbDelete, chkN > 1 ? "Ausgewählte Prüfungen entfernen (" + chkN + ") …" : chkN == 1 ? "Ausgewählte Prüfung entfernen …" : "Prüfung entfernen …");
        OrdneDbDetail();
    }

    internal DbEntry SelectedDbEntry() { List<DbEntry> m = DbMarkierte(); return m.Count == 1 ? m[0] : null; }

    // ------------------------------------------------------------ Detailbereich
    static readonly string[] dbGruppen = new string[] { "CPU", "GPU", "RAM", "Laufwerke" };

    static string DbBefundText(DbEntry e)
    {
        if (e.NK >= 0 && e.NW >= 0 && e.NI >= 0) return e.NK + " kritisch  ·  " + Mehrzahl(e.NW, "Warnung", "Warnungen") + "  ·  " + Mehrzahl(e.NI, "Hinweis", "Hinweise");
        string[] t = (e.Befunde ?? "").Split('/'); int k, w, h;
        if (t.Length == 3 && int.TryParse(t[0].Trim(), out k) && int.TryParse(t[1].Trim(), out w) && int.TryParse(t[2].Trim(), out h)) return k + " kritisch  ·  " + Mehrzahl(w, "Warnung", "Warnungen") + "  ·  " + Mehrzahl(h, "Hinweis", "Hinweise");
        return e.Befunde.Length > 0 ? e.Befunde : "nicht gespeichert";
    }

    // Zeichnet den Inhalt des Detailbereichs ab der Höhe oben (Bildlauf) und liefert die untere Kante; g == null misst nur
    int DbDetailInhalt(Graphics g, int oben)
    {
        int x = UI.S(16), w = Math.Max(UI.S(120), dbDetail.ClientSize.Width - UI.S(32)), y = oben + UI.S(14);
        List<DbEntry> m = DbMarkierte();
        // ab v4.17: Ein markiertes Gerät zeigt das Gerät selbst, Messwerte aus seinem neuesten Lauf mit Benchmark
        DbZeile gz = DbMarkiertesGeraet();
        TextFormatFlags um = TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding;
        if (gz == null && m.Count != 1)
        {
            string t = m.Count == 0 ? "Eine Prüfung markieren, um Einzelheiten und Aktionen zu sehen." : m.Count + " Prüfungen markiert. Zum Vergleichen auswählen oder das Kontextmenü nutzen.";
            int th = TextRenderer.MeasureText(t, ZeilenListe.FText, new Size(w, int.MaxValue), um).Height;
            if (g != null) TextRenderer.DrawText(g, t, ZeilenListe.FText, new Rectangle(x, y, w, th), UI.Muted, um);
            return y + th + UI.S(12);
        }
        DbZeile z = gz ?? DbMarkierteZeile();
        DbEntry e = gz != null ? (gz.Bench ?? gz.Neu ?? gz.E) : m[0];
        using (Font fn = new Font("Segoe UI Semibold", 11.5f)) using (Font fp = new Font("Segoe UI", 18f, FontStyle.Bold))
        {
            string name = z != null && (z.Gruppe || z.Geraet) ? z.Name : e.DisplayName;
            int nh = fn.Height + UI.S(2);
            if (g != null) ZeilenListe.Schreibe(g, name, fn, new Rectangle(x - UI.S(2), y, w - (DbSoll(lnkDbName) ? lnkDbName.PreferredSize.Width + UI.S(8) : 0), nh), UI.Text, false);
            y += nh + UI.S(2);
            string zeile = gz != null
                ? Mehrzahl(gz.Anzahl, "Prüfung", "Prüfungen") + "  ·  zuletzt " + FormatRunDate((gz.Neu ?? e).Datum) + (gz.Bench != null ? "\r\nMesswerte aus dem Benchmark vom " + FormatRunDate(gz.Bench.Datum) : "")
                : FormatRunDate(e.Datum) + (z != null && z.Gruppe && z.Anzahl > 1 && !e.IsReference ? "  ·  neuester von " + z.Anzahl + " Prüfungen" : "") + (e.Module.Length > 0 ? "\r\n" + e.Module : "");
            Size zs = TextRenderer.MeasureText(zeile, ZeilenListe.FKlein, new Size(w, int.MaxValue), um);
            int zh = Math.Min(zs.Height, ZeilenListe.FKlein.Height * 4 + UI.S(2));
            if (g != null) TextRenderer.DrawText(g, zeile, ZeilenListe.FKlein, new Rectangle(x, y, w, zh), UI.Muted, um);
            y += zh + UI.S(10);
            if (e.OverallScore > 0 && (gz == null || gz.Bench != null))
            {
                string p = Num(e.OverallScore, "N0"); int ph = fp.Height;
                if (g != null)
                {
                    int pw = TextRenderer.MeasureText(g, p, fp, new Size(int.MaxValue, int.MaxValue), TextFormatFlags.NoPadding).Width;
                    TextRenderer.DrawText(g, p, fp, new Rectangle(x - UI.S(3), y, w, ph), UI.Accent, TextFormatFlags.Left | TextFormatFlags.NoPrefix);
                    TextRenderer.DrawText(g, "Punkte", ZeilenListe.FKlein, new Rectangle(x + pw + UI.S(8), y + ph - ZeilenListe.FKlein.Height - UI.S(5), UI.S(80), ZeilenListe.FKlein.Height + 2), UI.Muted, TextFormatFlags.Left);
                }
                y += ph + UI.S(4);
            }
            else
            {
                if (g != null) TextRenderer.DrawText(g, "ohne Benchmark-Werte", ZeilenListe.FText, new Rectangle(x, y, w, UI.S(20)), UI.Muted, TextFormatFlags.Left);
                y += UI.S(24);
            }
            // Vergleich mit der gewählten Referenz (ab v4.21), sonst wie mit dem Lauf gespeichert (ab v4.08)
            string refName; Dictionary<string, double> gruppen = GruppenGegen(e, out refName);
            if (gruppen.Count > 0 && (gz == null || gz.Bench != null))
            {
                if (g != null) ZeilenListe.Schreibe(g, "gegen " + (refName.Length > 0 ? refName : "die Referenz der Prüfung"), ZeilenListe.FKlein, new Rectangle(x, y, w, UI.S(18)), UI.Muted, false);
                y += UI.S(20);
                List<string> keys = new List<string>(); foreach (string k in dbGruppen) if (gruppen.ContainsKey(k)) keys.Add(k);
                foreach (string k in gruppen.Keys) if (!keys.Contains(k)) keys.Add(k);
                foreach (string k in keys)
                {
                    if (g != null)
                    {
                        double pct = gruppen[k]; int lw = UI.S(104), vw = UI.S(48), bh = UI.S(6);
                        ZeilenListe.Schreibe(g, GroupName(k), ZeilenListe.FKlein, new Rectangle(x, y, lw, UI.S(20)), UI.Text, false);
                        ZeilenListe.Schreibe(g, pct.ToString("0", CultureInfo.GetCultureInfo("de-DE")) + " %", ZeilenListe.FKlein, new Rectangle(x + w - vw, y, vw, UI.S(20)), UI.Text, true);
                        Rectangle bar = new Rectangle(x + lw, y + (UI.S(20) - bh) / 2, Math.Max(UI.S(20), w - lw - vw - UI.S(6)), bh);
                        // Balken bis 200 %, Marke bei 100 %
                        using (SolidBrush bb = new SolidBrush(UI.Mix(UI.Panel, UI.Muted, 0.28))) g.FillRectangle(bb, bar);
                        using (SolidBrush bf = new SolidBrush(pct >= 95 ? UI.Ok : pct >= 70 ? UI.Warn : UI.Crit)) g.FillRectangle(bf, bar.X, bar.Y, (int)(bar.Width * Math.Min(200.0, Math.Max(0.0, pct)) / 200.0), bar.Height);
                        using (SolidBrush bm = new SolidBrush(UI.Text)) g.FillRectangle(bm, bar.X + bar.Width / 2, bar.Y - UI.S(2), Math.Max(1, UI.S(1)), bar.Height + UI.S(4));
                    }
                    y += UI.S(22);
                }
            }
            else if (e.OverallScore > 0 && !e.IsReference && (gz == null || gz.Bench != null))
            {
                string t = "Vergleich mit der Referenz: nicht gespeichert (Prüfung vor Version 4.08 oder Import). Die Werte stehen im Bericht.";
                int th = TextRenderer.MeasureText(t, ZeilenListe.FKlein, new Size(w, int.MaxValue), um).Height;
                if (g != null) TextRenderer.DrawText(g, t, ZeilenListe.FKlein, new Rectangle(x, y, w, th), UI.Muted, um);
                y += th + UI.S(2);
            }
            y += UI.S(6);
            if (g != null) using (Pen pl = new Pen(UI.Line)) g.DrawLine(pl, x, y, x + w, y);
            y += UI.S(8);
            string[] kn = new string[] { "Prozessor", "Grafik", "Speicher", "Laufwerke", "Befunde" };
            DbEntry hw = z != null && (z.Gruppe || z.Geraet) && z.Hw != null && DbHardware(e).Length == 0 ? z.Hw : e;
            string befunde = e.IsReference ? "" : DbBefundText(e);
            if (gz != null) befunde = gz.Befund == null ? "" : DbBefundText(gz.Befund) + (gz.Befund != gz.Bench ? " (Prüfung vom " + FormatRunDate(gz.Befund.Datum) + ")" : "");
            string[] kw = new string[] { hw.CpuDisplay, hw.Gpu, hw.Ram, hw.Disk.Length > 0 ? hw.Disk : e.Disk, befunde };
            int kl = UI.S(74);
            for (int i = 0; i < kn.Length; i++)
            {
                if (kw[i].Length == 0) continue;
                Size ws = TextRenderer.MeasureText(kw[i], ZeilenListe.FKlein, new Size(w - kl, int.MaxValue), um);
                int wh = Math.Min(Math.Max(ws.Height, ZeilenListe.FKlein.Height), ZeilenListe.FKlein.Height * 3 + UI.S(2));
                if (g != null)
                {
                    TextRenderer.DrawText(g, kn[i], ZeilenListe.FKlein, new Rectangle(x, y, kl, wh), UI.Muted, TextFormatFlags.Left | TextFormatFlags.NoPrefix);
                    TextRenderer.DrawText(g, kw[i], ZeilenListe.FKlein, new Rectangle(x + kl, y, w - kl, wh), UI.Text, um);
                }
                y += wh + UI.S(4);
            }
            if (gz != null)
            {
                string t = "Aufgeklappt stehen darunter alle Prüfungen des Geräts. Der Haken nimmt das Gerät mit diesen Messwerten in den Vergleich.";
                y += UI.S(6);
                int th = TextRenderer.MeasureText(t, ZeilenListe.FKlein, new Size(w, int.MaxValue), um).Height;
                if (g != null) TextRenderer.DrawText(g, t, ZeilenListe.FKlein, new Rectangle(x, y, w, th), UI.Muted, um);
                y += th + UI.S(2);
            }
        }
        return y + UI.S(8);
    }

    void ZeichneDbDetail(Graphics g) { DbDetailInhalt(g, dbDetail.AutoScrollPosition.Y); }

    // Knöpfe und Verweise unter dem gezeichneten Inhalt
    internal void OrdneDbDetail()
    {
        if (dbDetail == null || lnkDbName == null) return;
        // Lagen im Bildlauf: Kindelemente stehen um die Bildlaufposition versetzt
        int ab = dbDetail.AutoScrollPosition.Y;
        int x = UI.S(16), y = DbDetailInhalt(null, ab), w = Math.Max(UI.S(120), dbDetail.ClientSize.Width - UI.S(32));
        lnkDbName.Location = new Point(dbDetail.ClientSize.Width - UI.S(16) - lnkDbName.PreferredSize.Width, ab + UI.S(18));
        int bx = x, zeile = 0;
        foreach (Button b in new Button[] { btnOpenReport, btnVerlauf, btnDbFolder })
        {
            if (!DbSoll(b)) continue;
            Size s = b.GetPreferredSize(Size.Empty);
            if (bx > x && bx + s.Width > x + w) { bx = x; y += zeile + UI.S(6); zeile = 0; }
            b.Location = new Point(bx, y); bx += s.Width + UI.S(8); zeile = Math.Max(zeile, s.Height);
        }
        if (zeile > 0) y += zeile + UI.S(12);
        foreach (LinkLabel l in new LinkLabel[] { lnkDbRef, lnkDbBasis, lnkDbExport, lnkDbDelete })
        {
            if (!DbSoll(l)) continue;
            l.Location = new Point(x - UI.S(2), y); y += l.PreferredSize.Height + UI.S(6);
        }
        Size min = new Size(0, y - ab + UI.S(8));
        if (dbDetail.AutoScrollMinSize != min) dbDetail.AutoScrollMinSize = min;
        dbDetail.Invalidate();
    }

    static string ShortDate(string d)
    {
        DateTime t;
        if (DateTime.TryParseExact(d, "yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out t)) return t.ToString("dd.MM.yy HH:mm");
        return d;
    }

    static string Num(double v, string fmt) { return v > 0 ? v.ToString(fmt, CultureInfo.GetCultureInfo("de-DE")) : ""; }

    static string FormatGroupDate(string d)
    {
        if (String.IsNullOrEmpty(d)) return "";
        DateTime dt;
        if (DateTime.TryParseExact(d, "yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out dt) ||
            DateTime.TryParseExact(d, "yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture, DateTimeStyles.None, out dt) ||
            DateTime.TryParse(d, CultureInfo.InvariantCulture, DateTimeStyles.None, out dt))
        {
            return dt.ToString("dd.MM.yyyy");
        }
        string[] parts = d.Split(' ', 'T');
        if (parts.Length > 0 && parts[0].Contains("-"))
        {
            string[] dp = parts[0].Split('-');
            if (dp.Length == 3) return dp[2] + "." + dp[1] + "." + dp[0];
        }
        return d;
    }

    static int CompareDbEntries(DbEntry dx, DbEntry dy, int col)
    {
        if (dx == null && dy == null) return 0;
        if (dx == null) return -1;
        if (dy == null) return 1;
        int res = 0;
        switch (col)
        {
            case 0:
                res = String.Compare(dx.DisplayName, dy.DisplayName, StringComparison.CurrentCultureIgnoreCase);
                break;
            case 1:
                res = String.Compare(dx.Datum, dy.Datum, StringComparison.Ordinal);
                break;
            case 2:
                res = dx.OverallScore.CompareTo(dy.OverallScore);
                break;
            case 3:
                res = String.Compare(dx.Cpu, dy.Cpu, StringComparison.CurrentCultureIgnoreCase);
                break;
            case 4:
                res = String.Compare(dx.Gpu, dy.Gpu, StringComparison.CurrentCultureIgnoreCase);
                break;
            case 5:
                res = String.Compare(dx.Ram, dy.Ram, StringComparison.CurrentCultureIgnoreCase);
                break;
            case 6:
                res = dx.Get("CPU|MT").CompareTo(dy.Get("CPU|MT"));
                break;
            case 7:
                res = dx.Get("RAM|Lesen").CompareTo(dy.Get("RAM|Lesen"));
                break;
            case 8:
                double gx = dx.Get("GPU|REND") > 0 ? dx.Get("GPU|REND") : dx.Get("GPU|VMB");
                double gy = dy.Get("GPU|REND") > 0 ? dy.Get("GPU|REND") : dy.Get("GPU|VMB");
                res = gx.CompareTo(gy);
                break;
            case 9:
                res = String.Compare(dx.Befunde, dy.Befunde, StringComparison.OrdinalIgnoreCase);
                break;
            default:
                res = String.Compare(dx.Datum, dy.Datum, StringComparison.Ordinal);
                break;
        }
        return res;
    }

    // Berichtsordner eines Laufs im Explorer (auch für Einträge mit altem UNC-Pfad, dann der gleichnamige Ordner im Datenordner)
    void OpenEntryFolder(DbEntry e)
    {
        if (e == null) return;
        if (e.Ordner.Length > 0)
        {
            string dir = System.IO.Path.IsPathRooted(e.Ordner) ? e.Ordner : System.IO.Path.Combine(dataDir, e.Ordner);
            if (!Directory.Exists(dir)) { string alt = System.IO.Path.Combine(System.IO.Path.Combine(dataDir, "Berichte"), System.IO.Path.GetFileName(e.Ordner.TrimEnd('\\', '/'))); if (Directory.Exists(alt)) dir = alt; }
            if (Directory.Exists(dir)) { OpenShell(dir); return; }
        }
        OpenSelect(e.Path);
    }
    void ShowSetRefMenu()
    {
        ContextMenu m = new ContextMenu();
        m.MenuItems.Add("Als Referenz festlegen", delegate { SetSelectedAsReference(); });
        m.MenuItems.Add("Als Basis vergleichen", delegate { VergleicheMitBasis(); });
        m.Show(btnSetRef, new Point(0, btnSetRef.Height));
    }

    void SetSelectedAsReference()
    {
        DbEntry target = null;
        if (DbMarkierte().Count > 0) target = DbMarkierte()[0];
        else if (CheckedEntries().Count == 1) target = CheckedEntries()[0];
        LegeReferenzFest(target);
    }

    // ab v4.19 im Fenster (Seite Vergleich); bis v4.18 öffnete jeder Vergleich das HTML-Dashboard im Browser
    void VergleicheMitBasis()
    {
        DbEntry basis = DbMarkierte().Count > 0 ? DbMarkierte()[0] : CheckedEntries().Count == 1 ? CheckedEntries()[0] : null; if (basis == null) return;
        List<DbEntry> l = new List<DbEntry>(); l.Add(basis); foreach (DbEntry e in CheckedEntries()) if (!l.Contains(e)) l.Add(e);
        if (l.Count == 1) foreach (DbEntry e in NeuesteJeGeraet()) { if (l.Count >= 4) break; if (e.GeraetKey != basis.GeraetKey) l.Add(e); }
        ZeigeVergleich(l);
    }
    void VergleicheAuswahl() { List<DbEntry> l = CheckedEntries(); if (l.Count == 0) l.AddRange(DbMarkierte()); ZeigeVergleich(l); }

    void OpenEntry(DbEntry e)
    {
        if (e == null) return;
        if (e.Ordner.Length > 0)
        {
            string dir = System.IO.Path.IsPathRooted(e.Ordner) ? e.Ordner : System.IO.Path.Combine(dataDir, e.Ordner);
            // Einträge aus der Zeit, als die Ablage auf dem NAS lag, können einen UNC-Pfad tragen: dann der gleichnamige Ordner auf dem Stick
            if (!Directory.Exists(dir)) { string alt = System.IO.Path.Combine(System.IO.Path.Combine(dataDir, "Berichte"), System.IO.Path.GetFileName(e.Ordner.TrimEnd('\\', '/'))); if (Directory.Exists(alt)) dir = alt; }
            string html = System.IO.Path.Combine(dir, "Diagnosebericht.html");
            if (File.Exists(html)) { OpenShell(html); return; }
            // ab v4.24 entsteht die Seite erst jetzt aus der Laufdatei
            LaufBericht b = LaufBericht.Lade(dir, e.Platzhalter); if (b.HatText) { string f = SchreibeAnsicht("Bericht.html", BerichtHtml.Erzeuge(b, e.DisplayName)); if (f.Length > 0) { OpenShell(f); return; } }
            if (Directory.Exists(dir)) { OpenShell(dir); return; }
        }
        OpenSelect(e.Path);
    }

    DbEntry GetSelectedDeviceTarget()
    {
        List<DbEntry> targets = new List<DbEntry>();
        DbZeile gz = DbMarkiertesGeraet();
        if (gz != null) return gz.Neu ?? gz.E;
        if (lvDb != null)
        {
            List<DbEntry> quelle = DbMarkierte();
            if (quelle.Count == 0) quelle = CheckedEntries();
            foreach (DbEntry e in quelle) if (e != null && !e.IsReference) targets.Add(e);
        }
        if (targets.Count == 0) return null;
        string firstKey = !String.IsNullOrEmpty(targets[0].GeraetKey) ? targets[0].GeraetKey : targets[0].Computer;
        if (String.IsNullOrEmpty(firstKey) || firstKey == "REF") return null;
        for (int i = 1; i < targets.Count; i++)
        {
            string k = !String.IsNullOrEmpty(targets[i].GeraetKey) ? targets[i].GeraetKey : targets[i].Computer;
            if (!String.Equals(k, firstKey, StringComparison.OrdinalIgnoreCase)) return null;
        }
        return targets[0];
    }

    // Verlauf eines Geräts im Fenster: sein neuester Lauf, Ansicht Verlauf
    public void OpenDeviceHistory(DbEntry specificTarget = null)
    {
        DbEntry target = specificTarget != null ? specificTarget : GetSelectedDeviceTarget(); if (target == null || String.IsNullOrEmpty(target.GeraetKey)) return;
        List<DbEntry> l = LaeufeVon(target); ZeigeLauf(l.Count > 0 ? l[l.Count - 1] : target, ANS_VERLAUF);
    }

    void OpenDashboard()
    {
        List<DbEntry> sel = CheckedEntries(); if (sel.Count == 0) sel.AddRange(DbMarkierte());
        List<string> p = new List<string>(); foreach (DbEntry e in sel) p.Add(e.Path);
        HtmlDashboard(p, false);
    }

    // HTML-Dashboard im Browser mit den Läufen in pfade (leer = alle), auf Wunsch als Verlauf
    void HtmlDashboard(List<string> pfade, bool verlauf)
    {
        Cursor = Cursors.WaitCursor;
        List<string> lines = new List<string>(); string res = "", args = "-Dashboard" + (verlauf ? " -DashboardModus Verlauf" : "");
        if (pfade.Count > 0) args += " -DashboardSysteme \"" + String.Join(";", pfade.ToArray()) + "\"";
        try { res = RunHelper(args, out lines); }
        catch (Exception ex) { lines.Add("Dashboard-Aufruf fehlgeschlagen: " + ex.Message); }
        Cursor = Cursors.Default;
        if (res.Length > 0 && File.Exists(res)) { OpenShell(res); return; }
        string alt = System.IO.Path.Combine(dataDir, "Berichte\\Dashboard.html");
        if (File.Exists(alt)) OpenShell(alt);
        else UI.Hinweis("Das Dashboard konnte nicht geöffnet werden.\r\n\r\n" + String.Join("\r\n", lines.ToArray()), "Leos Minibench", this);
    }

    // ab v4.14: Tasten der Datenbankliste. F2 benennt um (wie bisher). Entf entfernt die angehakten Läufe, ohne Haken die
    // markierten (immer mit Rückfrage). Leertaste bei mehreren markierten Zeilen: Sind alle angehakt, entfallen die Haken,
    // sonst werden alle gesetzt; bei einer Zeile hakt die Liste selbst die Zeile mit dem Fokus an (Liste.cs). Die Zeile
    // eines Geräts steht wie beim Klick auf ihr Kästchen für seinen neuesten Lauf mit Benchmark (ab v4.17).
    internal bool DbTaste(Keys k)
    {
        if (lvDb == null) return false;
        ZeilenListe lv = DbListe; bool liste = lv == lvGer;
        if (k == Keys.F2 && lv.Markiert.Count == 1) { RenameSelectedEntry(); return true; }
        if (k == Keys.Delete && liste) { if (DbMarkierte().Count == 1) DeleteSelected(true); return true; }
        if (k == Keys.Delete && (lvDb.Markiert.Count > 0 || CheckedEntries().Count > 0)) { DeleteSelected(true); return true; }
        if (k == Keys.Space && !liste && lvDb.Markiert.Count > 1)
        {
            List<string> pfade = new List<string>();
            foreach (ListenZeile z in lvDb.Markiert) { DbZeile d = z as DbZeile; if (d != null && d.E != null && !String.IsNullOrEmpty(d.E.Path) && !pfade.Contains(d.E.Path)) pfade.Add(d.E.Path); }
            if (pfade.Count == 0) return true;
            bool alle = true;
            foreach (string p in pfade) if (!dbHaken.Contains(p)) { alle = false; break; }
            foreach (string p in pfade) { if (alle) dbHaken.Remove(p); else dbHaken.Add(p); }
            FillDbList();
            return true;
        }
        return false;
    }

    // ab 3.54: Eintrag und Berichtsordner ins Archiv (Minibench-Daten\Archiv\Entfernt), über den Arbeitsprozess.
    // ab v4.14 mit markierteOhneHaken (Taste Entf): ohne angehakte Läufe gelten alle markierten, nicht nur genau einer.
    void DeleteSelected(bool markierteOhneHaken = false)
    {
        // Neben dem Ergebnis stehen Haken für den Vergleich: dort gilt nur der markierte Lauf
        List<DbEntry> sel = DbListe == lvGer ? new List<DbEntry>() : CheckedEntries();
        if (sel.Count == 0 && (DbMarkierte().Count == 1 || markierteOhneHaken))
            foreach (DbEntry m in DbMarkierte()) if (!String.IsNullOrEmpty(m.Path) && !sel.Contains(m)) sel.Add(m);
        if (sel.Count == 0) return;
        StringBuilder sb = new StringBuilder();
        foreach (DbEntry e in sel) sb.AppendLine("·  " + e.DisplayName + "  " + e.Datum);
        string nas, ben; bool mitNas = NasAblage.LeseKonfig(dataDir, out nas, out ben);
        string msg = (sel.Count > 1 ? "Diese " + sel.Count + " Prüfungen entfernen?" : "Diese Prüfung entfernen?") + "\r\n\r\n" + sb.ToString() + "\r\nDatenbankeintrag und Berichtsordner werden nach Minibench-Daten\\Archiv\\Entfernt verschoben und lassen sich von dort zurückholen."
            + (mitNas ? " Auf dem Netzlaufwerk verschwinden sie beim nächsten Aktualisieren (dort ebenfalls ins Archiv)." : "");
        if (!UI.Ask(msg, "Prüfungen entfernen", this)) return;
        List<string> paths = new List<string>();
        foreach (DbEntry e in sel) paths.Add(e.Path);
        List<string> lines;
        string res = RunHelperPumped("-Entfernen " + Q(String.Join("|", paths.ToArray())), out lines, 300);
        ReloadDb();
        string[] r = res.Split('|');
        if (r.Length < 2 || r[1] != "0") UI.Hinweis(lines.Count > 0 ? String.Join("\r\n", lines.ToArray()) : "Keine Rückmeldung vom Arbeitsprozess.", "Prüfungen entfernen", this);
    }
    bool abgleichLaeuft = false;
    void RefreshAndSync()
    {
        if (abgleichLaeuft) return;
        abgleichLaeuft = true;
        try { AbgleichenUndLaden(); } finally { abgleichLaeuft = false; }
    }

    void AbgleichenUndLaden()
    {
        string pfad, benutzer;
        if (dataDir.Length == 0 || !NasAblage.LeseKonfig(dataDir, out pfad, out benutzer)) { ReloadDb(); return; }
        string fehler = NasAblage.PfadFehler(pfad);
        if (fehler.Length > 0) { ReloadDb(); UI.Hinweis("Der gespeicherte Pfad des Netzlaufwerks ist nicht verwendbar: " + fehler + "\r\n\r\nDer Pfad lässt sich unter \"Netzlaufwerk ...\" korrigieren.", "Aktualisieren", this); return; }
        SetText(lblDbPath, "Netzlaufwerk " + pfad + " wird geprüft ...");
        bool warAn = Enabled; Enabled = false;
        bool da;
        try { da = NasAblage.Erreichbar(pfad, 6000); } finally { Enabled = warAn; }
        if (!da && benutzer.Length > 0)
        {
            string pw = PromptPassword(pfad, benutzer);
            if (pw != null)
            {
                string err = NasAblage.Verbinden(pfad, benutzer, pw);
                Enabled = false;
                try { da = err.Length == 0 && NasAblage.Erreichbar(pfad, 6000); } finally { Enabled = warAn; }
                if (!da && err.Length > 0) UI.Hinweis(err, "Netzlaufwerk verbinden", this);
            }
        }
        if (!da)
        {
            ReloadDb();
            SetText(lblDbPath, NasAblage.AblageText(dataDir) + "   ·   gerade nicht erreichbar");
            return;
        }
        List<string> lines;
        string res = RunHelperPumped("-Abgleich", out lines, 3600, lblDbPath);
        string[] r0 = res.Split('|');
        if (r0.Length >= 7 && r0[6] == "0")
        {
            // Freigabe erreichbar, Ordner aber weg, obwohl schon abgeglichen: nicht stillschweigend neu anlegen
            string frage = "Die Freigabe ist erreichbar, der Ordner " + pfad + " aber nicht, obwohl schon abgeglichen wurde.\r\n\r\n"
                + "Ist die Freigabe richtig eingehängt und der Ordner nicht verschoben? Nur wenn das Netzlaufwerk neu eingerichtet wurde: "
                + "Ordner neu anlegen und beide Seiten zusammenführen? Dabei wird nichts gelöscht.";
            if (UI.Ask(frage, "Abgleich mit dem Netzlaufwerk", this))
                res = RunHelperPumped("-Abgleich -AbgleichNeu", out lines, 3600, lblDbPath);
            else { ReloadDb(); SetText(lblDbPath, NasAblage.AblageText(dataDir) + "   ·   Ordner auf dem Netzlaufwerk fehlt, nichts geändert"); return; }
        }
        if (NasAblage.Angehalten(res))
        {
            // Schutz vor Massenlöschung: nichts wurde geändert; nur auf ausdrücklichen Wunsch fortsetzen
            string frage = "Der Abgleich wurde angehalten, nichts wurde geändert:\r\n\r\n" + String.Join("\r\n", lines.ToArray())
                + "\r\n\r\nIst die Freigabe richtig eingehängt und der Ordner nicht verschoben?\r\n\r\n"
                + "Ja: Die Daten wurden bewusst entfernt. Die fehlenden Dateien werden auf der anderen Seite ins Archiv verschoben (Archiv\\Abgleich).\r\n"
                + "Nein: Beide Seiten zusammenführen, nichts entfernen (z. B. Netzlaufwerk neu eingerichtet oder geleert).\r\n"
                + "Abbrechen: nichts tun.";
            DialogResult wahl = UI.Ask3(frage, "Abgleich mit dem Netzlaufwerk", this);
            if (wahl == DialogResult.Yes) res = RunHelperPumped("-Abgleich -AbgleichLoeschen", out lines, 3600, lblDbPath);
            else if (wahl == DialogResult.No) res = RunHelperPumped("-Abgleich -AbgleichNeu", out lines, 3600, lblDbPath);
            else { ReloadDb(); SetText(lblDbPath, NasAblage.AblageText(dataDir) + "   ·   Abgleich angehalten, nichts geändert"); return; }
        }
        ReloadDb();
        bool ok, erreichbar;
        string kurz = NasAblage.ErgebnisText(res, out ok, out erreichbar);
        SetText(lblDbPath, NasAblage.AblageText(dataDir) + "   ·   " + kurz);
        // Konflikte, Fehler und Abbrüche anzeigen; ein reiner Abgleich ohne Besonderheiten steht nur in der Zeile
        string[] x = res.Split('|');
        bool besonders = !ok || !erreichbar || (x.Length >= 6 && (x[4] != "0" || x[5] != "0"));
        if (besonders) UI.Hinweis(kurz + (lines.Count > 0 ? "\r\n\r\n" + String.Join("\r\n", lines.ToArray()) : "") + "\r\n\r\nProtokoll: Minibench-Daten\\Abgleich\\Abgleich.log", "Abgleich mit dem Netzlaufwerk", this);
    }

    void CleanData()
    {
        if (dataDir.Length == 0) return;
        if (!UI.Ask("Nicht vergleichbare, abgebrochene und unvollständige Prüfungen nach Minibench-Daten\\Archiv verschieben?\r\n\r\nGelöscht wird nichts außer älteren Übersetzungen im Cache. Das Protokoll steht in Archiv\\Datenpflege.log.", "Daten aufräumen", this)) return;
        Cursor = Cursors.WaitCursor;
        List<string> lines = new List<string>(); string res = "";
        try { res = RunHelper("-Datenpflege", out lines); }
        catch (Exception ex) { lines.Add("Datenpflege fehlgeschlagen: " + ex.Message); }
        Cursor = Cursors.Default;
        ReloadDb();
        if (res.Length > 0) SetText(lblDbClean, "Datenpflege: " + res.Split('|')[0]);
        UI.Hinweis(lines.Count > 0 ? String.Join("\r\n", lines.ToArray()) : "Nichts zu archivieren.", "Daten aufräumen", this);
    }

    void ExportSelected()
    {
        DbEntry target = null;
        if (DbMarkierte().Count == 1) target = DbMarkierte()[0];
        else if (CheckedEntries().Count == 1) target = CheckedEntries()[0];
        if (target == null) return;

        using (SaveFileDialog sfd = new SaveFileDialog())
        {
            sfd.Title = "Prüfung als Minibench-Paket exportieren";
            sfd.Filter = "Minibench-Paket (*.minibench)|*.minibench|ZIP-Archiv (*.zip)|*.zip|Alle Dateien (*.*)|*.*";
            sfd.FilterIndex = 1;
            string safeDate = target.Datum != null ? target.Datum.Replace("-", "").Replace(":", "").Replace(" ", "_") : "Prüfung";
            sfd.FileName = (target.Computer ?? "System") + "_" + safeDate + ".minibench";
            if (sfd.ShowDialog(this) != DialogResult.OK) return;

            Cursor = Cursors.WaitCursor;
            List<string> lines;
            string res = RunHelper("-ExportLauf " + Q(target.Path) + " -ExportZiel " + Q(sfd.FileName), out lines);
            Cursor = Cursors.Default;
            UI.Hinweis(lines.Count > 0 ? String.Join("\r\n", lines.ToArray()) : "Export abgeschlossen.", "Als Paket exportieren", this);
        }
    }

    void ImportRuns()
    {
        if (dbDir.Length == 0) { UI.Hinweis("Kein Datenordner verfügbar.", "Leos Minibench", this); return; }
        Form dlg = new Form();
        dlg.Text = "Prüfungen importieren";
        dlg.FormBorderStyle = FormBorderStyle.FixedDialog;
        dlg.MaximizeBox = false; dlg.MinimizeBox = false;
        dlg.StartPosition = FormStartPosition.CenterParent;
        dlg.ClientSize = new Size(UI.S(480), UI.S(160));
        dlg.BackColor = UI.Bg; dlg.Font = new Font("Segoe UI", 9.5f);

        Label lbl = new Label();
        lbl.Text = "Einzelne Dateien oder einen ganzen Berichtsordner importieren?\r\n\r\nUnterstützt werden Ergebnisdateien (Lauf_*.txt), Pakete (.minibench, .zip) und Datenbankdateien (.json).";
        lbl.Location = new Point(UI.S(16), UI.S(14));
        lbl.Size = new Size(UI.S(448), TextRenderer.MeasureText(lbl.Text, dlg.Font, new Size(UI.S(448), int.MaxValue), TextFormatFlags.WordBreak).Height + UI.S(4));
        lbl.ForeColor = UI.Text;

        Button btnFiles = UI.Primary("Dateien wählen ...");

        Button btnFolder = UI.Secondary("Ordner wählen ...");

        Button btnCancel = UI.Secondary("Abbrechen");
        btnCancel.DialogResult = DialogResult.Cancel;
        dlg.ClientSize = new Size(UI.S(480), UI.DialogKnoepfe(UI.S(480), UI.S(16), lbl.Bottom + UI.S(18), btnCancel, btnFolder, btnFiles));

        int choice = 0;
        btnFiles.Click += delegate { choice = 1; dlg.DialogResult = DialogResult.OK; dlg.Close(); };
        btnFolder.Click += delegate { choice = 2; dlg.DialogResult = DialogResult.OK; dlg.Close(); };

        dlg.Controls.Add(lbl); dlg.Controls.Add(btnFiles); dlg.Controls.Add(btnFolder); dlg.Controls.Add(btnCancel);
        dlg.CancelButton = btnCancel;
        UI.ThemeDialog(dlg);

        if (dlg.ShowDialog(this) != DialogResult.OK || choice == 0) return;

        string targetPaths = "";
        if (choice == 1)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Title = "Ergebnisdateien zum Importieren wählen";
                ofd.Filter = "Unterstützte Dateien (*.txt;*.minibench;*.zip;*.json)|Lauf_*.txt;*.minibench;*.zip;*.json|Ergebnisdateien (*.txt)|*.txt|Minibench-Pakete (*.minibench)|*.minibench|ZIP-Archive (*.zip)|*.zip|Datenbankdateien (*.json)|*.json|Alle Dateien (*.*)|*.*";
                ofd.Multiselect = true;
                if (ofd.ShowDialog(this) != DialogResult.OK || ofd.FileNames.Length == 0) return;
                targetPaths = String.Join("|", ofd.FileNames);
            }
        }
        else if (choice == 2)
        {
            using (FolderBrowserDialog fb = new FolderBrowserDialog())
            {
                fb.Description = "Berichtsordner einer früheren Prüfung oder einen übergeordneten Ordner wählen";
                if (fb.ShowDialog(this) != DialogResult.OK || string.IsNullOrEmpty(fb.SelectedPath)) return;
                targetPaths = fb.SelectedPath.TrimEnd('\\');
            }
        }
        if (targetPaths.Length == 0) return;

        Cursor = Cursors.WaitCursor;
        List<string> lines = new List<string>();
        try { RunHelper("-ImportOrdner " + Q(targetPaths), out lines); }
        catch (Exception ex) { lines.Add("Import fehlgeschlagen: " + ex.Message); }
        Cursor = Cursors.Default;
        ReloadDb();
        UI.Hinweis(lines.Count > 0 ? String.Join("\r\n", lines.ToArray()) : "Nichts importiert.", "Import", this);
    }
}
