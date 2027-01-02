// Geräteliste links neben Ergebnis und Vergleich (Teilklasse DiagGui, ab v4.22)
public partial class DiagGui
{
    // Bis v4.21 waren Ergebnis, Datenbank und Vergleich drei getrennte Seiten. Jetzt steht links die Liste aller Geräte mit
    // ihren Läufen und rechts, unverändert, die Ergebnisseite des gewählten Laufs. Ab zwei Haken zeigt die rechte Seite den
    // Vergleich. Die Liste liegt neben dem Bildlaufbereich, nicht darin: Beide rollen für sich, und die Seiten rechts
    // ordnen sich nach der verbleibenden Breite wie in einem schmaleren Fenster.
    internal const int GER_AUS = 0, GER_DANEBEN = 1, GER_STREIFEN = 2, GER_DARUEBER = 3;
    const int GerBreite = 276, GerStreifenBreite = 40;
    internal CardPanel gerLeiste; internal GeraeteStreifen gerStreifen; internal ZeilenListe lvGer; internal TextBox txtGerSuche;
    internal Button btnGerTabelle, btnGerVerwalten, btnGerZu, btnGerVergleich; internal LinkLabel lnkGerAuf; internal Label lblGerTitel, lblGerAnzahl, lblGerBand, lblGerMeldung;
    internal int gerStand = GER_AUS;
    internal bool gerZu;                 // vom Nutzer eingeklappt (Einstellung "GeraeteZu")
    internal bool gerOffen;              // bei wenig Platz über der Seite aufgeklappt, bis ein Lauf gewählt ist
    internal string gerSort = "Datum"; string gerGezeigt = ""; bool ordnetGeraete, fuelltGeraete, gerBandDa; internal System.Windows.Forms.Timer gerSchluss;

    // Schmaler Streifen anstelle der Liste: ein Klick öffnet sie
    public class GeraeteStreifen : Control
    {
        bool drueber;
        public GeraeteStreifen()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.Selectable, true);
            Cursor = Cursors.Hand; TabStop = true; AccessibleRole = AccessibleRole.PushButton; AccessibleName = "Geräteliste öffnen";
        }
        protected override void OnMouseEnter(EventArgs e) { drueber = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { drueber = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnGotFocus(EventArgs e) { Invalidate(); base.OnGotFocus(e); }
        protected override void OnLostFocus(EventArgs e) { Invalidate(); base.OnLostFocus(e); }
        protected override void OnKeyDown(KeyEventArgs e) { if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Space) { e.Handled = true; OnClick(EventArgs.Empty); } base.OnKeyDown(e); }
        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics; g.SmoothingMode = SmoothingMode.AntiAlias; g.Clear(UI.Bg);
            using (GraphicsPath p = UI.Round(new RectangleF(0.5f, 0.5f, Width - 2, Height - 2), UI.SF(8)))
            {
                using (SolidBrush b = new SolidBrush(drueber ? UI.Mix(UI.Panel, UI.Text, 0.05) : UI.Panel)) g.FillPath(b, p);
                using (Pen pen = new Pen(Focused ? UI.Accent : UI.Line, 1f)) g.DrawPath(pen, p);
            }
            Mal.Symbol(g, "\uE76C", 9f, UI.Accent, new Rectangle(0, UI.S(12), Width, UI.S(22)));
            // Text von oben nach unten, mit GDI+ gedreht (TextRenderer kann das nicht)
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
            using (Font f = new Font("Segoe UI Semibold", 9.5f)) using (SolidBrush b = new SolidBrush(UI.Text)) using (StringFormat sf = new StringFormat(StringFormatFlags.DirectionVertical | StringFormatFlags.NoWrap))
            {
                sf.LineAlignment = StringAlignment.Center;
                g.DrawString("Geräte", f, b, new RectangleF(0, UI.S(42), Width, Math.Max(0, Height - UI.S(50))), sf);
            }
        }
    }

    void BaueGeraeteliste()
    {
        gerZu = Convert.ToString(LiesEinstellung(SettingsFile, "GeraeteZu"), CultureInfo.InvariantCulture) == "True";
        gerLeiste = new CardPanel(); gerLeiste.Padding = new Padding(0); gerLeiste.Width = UI.S(GerBreite); gerLeiste.Visible = false;
        gerStreifen = new GeraeteStreifen(); gerStreifen.Width = UI.S(GerStreifenBreite); gerStreifen.Dock = DockStyle.Left; gerStreifen.Visible = false;
        gerStreifen.Click += delegate { if (gerStand == GER_DARUEBER) { gerOffen = false; OrdneGeraete(); } else OeffneGeraete(); };
        Tip(gerStreifen, "Öffnet die Liste aller Geräte und Prüfungen.");

        lblGerTitel = Lbl("Geräte", 11.5f, true, UI.Text); lblGerAnzahl = Lbl("", UI.SchriftHinweis, false, UI.Muted); lblGerAnzahl.AutoSize = false; lblGerAnzahl.AutoEllipsis = true; lblGerAnzahl.TextAlign = ContentAlignment.MiddleLeft;
        btnGerZu = UI.Secondary("\uE76B"); btnGerZu.Font = new Font(UI.SymbolFontFamily, 8.5f); btnGerZu.AutoSize = false; btnGerZu.Padding = new Padding(0); btnGerZu.AccessibleName = "Geräteliste einklappen";
        btnGerZu.Click += delegate { KlappeGeraeteZu(); }; Tip(btnGerZu, "Klappt die Geräteliste ein. Der Streifen am Rand öffnet sie wieder.");
        btnGerTabelle = UI.Secondary("Tabelle"); btnGerTabelle.Click += delegate { ShowPage(9); };
        Tip(btnGerTabelle, "Zeigt alle Geräte und Prüfungen als breite Tabelle mit Messwerten, nach jeder Spalte sortierbar.");
        btnGerVerwalten = UI.Secondary("Verwalten  \u25BE"); btnGerVerwalten.Click += delegate { VerwaltenMenue().Show(btnGerVerwalten, new Point(0, btnGerVerwalten.Height + UI.S(2))); };
        Tip(btnGerVerwalten, "Prüfungen importieren, mit dem Netzlaufwerk abgleichen, aufräumen und die Liste sortieren. Aktionen für eine einzelne Prüfung stehen im Kontextmenü der Liste (rechte Maustaste).");
        foreach (Button b in new Button[] { btnGerTabelle, btnGerVerwalten }) { b.Font = new Font("Segoe UI", 9f); b.Padding = new Padding(UI.S(4), UI.S(1), UI.S(4), UI.S(1)); }
        txtGerSuche = new TextBox(); txtGerSuche.BorderStyle = BorderStyle.FixedSingle; txtGerSuche.BackColor = UI.Panel; txtGerSuche.ForeColor = UI.Text; txtGerSuche.Font = new Font("Segoe UI", 9.5f); txtGerSuche.AccessibleName = "Geräte suchen";
        txtGerSuche.TextChanged += delegate { FillGeraete(); };
        txtGerSuche.HandleCreated += delegate { try { SendeText(txtGerSuche.Handle, 0x1501, (IntPtr)1, "Gerät oder Bauteil suchen"); } catch { } };
        Tip(txtGerSuche, "Zeigt nur Geräte und Prüfungen, die alle eingegebenen Wörter enthalten: Name, Prozessor, Grafik, Arbeitsspeicher, Laufwerke oder Datum (31.12.2026).");

        lvGer = new ZeilenListe(); lvGer.Tipp = tip; lvGer.Rahmen = false; lvGer.Zeichner = ZeichneGeraetezeile; lvGer.ZeilenHoehe = UI.S(48); lvGer.AccessibleName = "Geräte und Prüfungen";
        Tip(lvGer, "Ein Klick auf ein Gerät zeigt die Prüfung, deren Punkte in der Zeile stehen, der Pfeil klappt alle Prüfungen auf. Zwei oder mehr Haken zeigen den Vergleich. Tasten: Pfeiltasten markieren, Enter öffnet, Leertaste setzt den Haken, F2 benennt um, Entf entfernt eine Prüfung (mit Rückfrage).");
        lvGer.HakenGeklickt += delegate(ListenZeile z) { if (SchalteHaken((DbZeile)z)) WendeHakenAn(); };
        lvGer.AufklappGeklickt += delegate(ListenZeile z) { ToggleGroup(((DbZeile)z).Key); };
        // Die linke Maustaste öffnet, die rechte markiert nur für das Kontextmenü; mit den Pfeiltasten öffnet erst Enter
        lvGer.MarkierungGeaendert += delegate { if ((Control.MouseButtons & MouseButtons.Left) != 0 && lvGer.Markiert.Count == 1) OeffneZeile((DbZeile)lvGer.Markiert[0]); };
        lvGer.Geoeffnet += delegate(ListenZeile z) { DbZeile d = (DbZeile)z; if (!OeffneZeile(d) && d.Aufklappbar) ToggleGroup(d.Key); };
        lvGer.KeyDown += delegate(object sender, KeyEventArgs e) { if (DbTaste(e.KeyData)) e.Handled = true; };
        lvGer.ContextMenu = DbMenue(true);

        lblGerBand = Lbl("", UI.SchriftHinweis, true, UI.Accent); lblGerBand.Tag = "accent"; lblGerBand.AutoSize = false; lblGerBand.AutoEllipsis = true; lblGerBand.TextAlign = ContentAlignment.MiddleLeft;
        lnkGerAuf = KartenVerweis("Aufheben"); lnkGerAuf.Margin = new Padding(0); lnkGerAuf.LinkClicked += delegate { HebeHakenAuf(); }; Tip(lnkGerAuf, "Entfernt alle Haken. Ein gezeigter Vergleich endet, rechts steht wieder eine einzelne Prüfung.");
        btnGerVergleich = UI.Primary("Vergleich zeigen"); btnGerVergleich.AutoSize = false; btnGerVergleich.Font = new Font("Segoe UI Semibold", 9f); btnGerVergleich.Padding = new Padding(0); btnGerVergleich.Click += delegate { VergleicheAusListe(); };
        Tip(btnGerVergleich, "Zeigt die ausgewählten Prüfungen nebeneinander, höchstens sechs. Ist nur eine ausgewählt, wird die gezeigte Prüfung ergänzt.");
        lblGerMeldung = Lbl("", UI.SchriftHinweis, false, UI.Muted); lblGerMeldung.AutoSize = false;
        if (lblDbPath != null) lblDbPath.TextChanged += delegate { OrdneGerInhalt(); };

        foreach (Control c in new Control[] { lblGerTitel, lblGerAnzahl, btnGerZu, btnGerTabelle, btnGerVerwalten, txtGerSuche, lvGer, lblGerBand, lnkGerAuf, btnGerVergleich, lblGerMeldung }) { c.Margin = new Padding(0); gerLeiste.Controls.Add(c); }
        gerLeiste.Resize += delegate { OrdneGerInhalt(); };
        contentHost.Controls.Add(gerLeiste); contentHost.Controls.Add(gerStreifen);
        contentHost.Resize += delegate { OrdneGeraete(); };
        // Ein Klick in die Seite schließt die aufgeklappte Liste. Nur mit gedrückter Maustaste: WinForms meldet Enter auch, wenn
        // beim Öffnen der Liste der Fokus wandert.
        content.Enter += delegate { if (gerOffen && Control.MouseButtons != MouseButtons.None) { gerOffen = false; OrdneGeraete(); } };
        FillGeraete();
    }

    [DllImport("user32.dll", CharSet = CharSet.Unicode, EntryPoint = "SendMessageW")]
    static extern IntPtr SendeText(IntPtr h, int m, IntPtr w, string l);

    // ------------------------------------------------------------ Lage
    bool GerSeite { get { return curPage >= 0 && (curPage == ergebnisPage || curPage == vergleichPage); } }
    // Platz für die Liste neben einer Seite mit voller Mindestbreite samt Rand und Bildlaufleiste
    bool GerPasst { get { return contentHost.ClientSize.Width - UI.S(GerBreite) >= UI.S(UI.Gruppenbreite) + content.Padding.Horizontal + UI.S(4) + SystemInformation.VerticalScrollBarWidth; } }

    internal void OrdneGeraete()
    {
        if (gerLeiste == null || contentHost == null || ordnetGeraete) return;
        ordnetGeraete = true;
        try
        {
            if (!GerSeite || (!gerZu && GerPasst)) gerOffen = false;
            int neu = !GerSeite ? GER_AUS : !gerZu && GerPasst ? GER_DANEBEN : gerOffen ? GER_DARUEBER : GER_STREIFEN;
            contentHost.SuspendLayout();
            if (neu == GER_DANEBEN) { gerLeiste.Dock = DockStyle.Left; gerLeiste.Width = UI.S(GerBreite); if (gerStand != neu) gerLeiste.SendToBack(); }
            else if (neu == GER_DARUEBER)
            {
                // über der Seite, nicht im Umbruch: Die Seite rechts behält ihre Breite
                gerLeiste.Dock = DockStyle.None; gerLeiste.SetBounds(1 + UI.S(GerStreifenBreite), 1, UI.S(GerBreite), Math.Max(UI.S(200), contentHost.ClientSize.Height - 2)); gerLeiste.BringToFront();
            }
            bool anders = gerStand != neu; gerStand = neu;
            gerStreifen.Visible = neu == GER_STREIFEN || neu == GER_DARUEBER; gerLeiste.Visible = neu == GER_DANEBEN || neu == GER_DARUEBER;
            contentHost.ResumeLayout(true);
            if (anders && neu == GER_AUS && curPage == 9) UpdateDbButtons();
        }
        finally { ordnetGeraete = false; }
        OrdneGerInhalt();
    }

    internal void OrdneGerInhalt()
    {
        if (lvGer == null || gerLeiste.Width < UI.S(120)) return;
        int p = UI.S(12), w = gerLeiste.Width - 2 * p, y = UI.S(10), hz = UI.S(26);
        btnGerZu.SetBounds(gerLeiste.Width - p - UI.S(28), y, UI.S(28), hz);
        Size st = lblGerTitel.PreferredSize; lblGerTitel.Location = new Point(p - UI.S(2), y + (hz - st.Height) / 2); lblGerAnzahl.SetBounds(p + st.Width + UI.S(4), y, Math.Max(10, btnGerZu.Left - p - st.Width - UI.S(8)), hz); y += hz + UI.S(8);
        Size s1 = btnGerTabelle.PreferredSize, s2 = btnGerVerwalten.PreferredSize; btnGerTabelle.SetBounds(p, y, s1.Width, s1.Height); btnGerVerwalten.SetBounds(p + s1.Width + UI.S(8), y, s2.Width, s2.Height); y += Math.Max(s1.Height, s2.Height) + UI.S(8);
        txtGerSuche.SetBounds(p, y, w, txtGerSuche.Height); y += txtGerSuche.Height + UI.S(8);
        int unten = gerLeiste.Height - UI.S(8);
        // Meldungen des Abgleichs: nur, wenn mehr dasteht als der Ort der Daten
        string m = lblDbPath == null || lblDbPath.Text == NasAblage.AblageText(dataDir) ? "" : lblDbPath.Text; if (m.StartsWith(NasAblage.AblageText(dataDir), StringComparison.Ordinal)) m = m.Substring(NasAblage.AblageText(dataDir).Length).Trim(' ', '\u00B7');
        SetText(lblGerMeldung, m); ErgZeige(lblGerMeldung, m.Length > 0);
        if (m.Length > 0) { int h = Math.Min(UI.S(72), TextRenderer.MeasureText(m, lblGerMeldung.Font, new Size(w, int.MaxValue), TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix).Height + UI.S(4)); unten -= h; lblGerMeldung.SetBounds(p, unten, w, h); unten -= UI.S(6); }
        if (gerBandDa)
        {
            bool knopf = ErgSoll(btnGerVergleich); if (knopf) { unten -= UI.S(30); btnGerVergleich.SetBounds(p, unten, w, UI.S(30)); unten -= UI.S(4); }
            Size sl = lnkGerAuf.PreferredSize; int h = Math.Max(UI.S(22), sl.Height); unten -= h; lnkGerAuf.Location = new Point(gerLeiste.Width - p - sl.Width, unten + (h - sl.Height) / 2); lblGerBand.SetBounds(p - UI.S(2), unten, Math.Max(10, w - sl.Width - UI.S(4)), h); unten -= UI.S(6);
        }
        lvGer.SetBounds(1, y, gerLeiste.Width - 3, Math.Max(UI.S(60), unten - y));
    }

    void KlappeGeraeteZu()
    {
        if (gerStand == GER_DARUEBER) gerOffen = false;
        else { gerZu = true; SchreibeEinstellung(SettingsFile, "GeraeteZu", gerZu); }
        OrdneGeraete(); if (gerStreifen.CanFocus) gerStreifen.Focus();
    }

    // Zeigt die Liste, wo auch immer Platz ist; schluessel klappt ein Gerät auf
    internal void OeffneGeraete(string schluessel = "")
    {
        if (gerLeiste == null || !GerSeite) return;
        if (schluessel.Length > 0 && expandedGroups.Add(schluessel)) FillDbList();
        if (gerSchluss != null) gerSchluss.Stop();
        if (GerPasst) { if (gerZu) { gerZu = false; SchreibeEinstellung(SettingsFile, "GeraeteZu", gerZu); } } else gerOffen = true;
        OrdneGeraete(); if (lvGer.CanFocus) lvGer.Focus();
    }

    // ------------------------------------------------------------ Inhalt
    static string GerSuchtext(DbEntry e) { return e.Name + " " + e.Computer + " " + e.Cpu + " " + e.Gpu + " " + e.Ram + " " + e.Disk + " " + DatumKurz(e.Datum).Split(' ')[0] + " " + ModuleKurz(e.Module); }
    static bool GerPasstZu(string text, string[] woerter) { foreach (string w in woerter) if (text.IndexOf(w, StringComparison.CurrentCultureIgnoreCase) < 0) return false; return true; }

    // Dieser PC oben, danach die anderen Geräte nach der gewählten Reihenfolge, am Ende die Referenzen
    internal void FillGeraete()
    {
        if (lvGer == null || fuelltGeraete) return;
        fuelltGeraete = true;
        try
        {
            List<string> folge; Dictionary<string, List<DbEntry>> m = DbGruppen(out folge);
            DbEntry eigen = GetCurrentPcLastRun(); string ich = eigen != null ? DbKey(eigen) : "";
            string[] woerter = txtGerSuche.Text.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            List<DbZeile> koepfe = new List<DbZeile>(); foreach (string k in folge) koepfe.Add(NeueGeraetezeile(k, m[k]));
            koepfe.Sort(delegate(DbZeile a, DbZeile b)
            {
                if ((a.Key == ich) != (b.Key == ich)) return a.Key == ich ? -1 : 1;
                int c = gerSort == "Name" ? String.Compare(a.Name, b.Name, StringComparison.CurrentCultureIgnoreCase) : gerSort == "Punkte" ? b.E.OverallScore.CompareTo(a.E.OverallScore) : 0;
                return c != 0 ? c : String.Compare(b.Neu.Datum, a.Neu.Datum, StringComparison.Ordinal);
            });
            lvGer.Zeilen.Clear(); int geraete = koepfe.Count, laeufe = 0, treffer = 0;
            foreach (DbZeile z in koepfe)
            {
                List<DbEntry> alle = m[z.Key], zeigen = alle; laeufe += alle.Count; bool offen = z.Offen;
                if (woerter.Length > 0)
                {
                    // Passt schon das Gerät, bleiben alle seine Läufe; sonst nur die passenden, gleich aufgeklappt
                    if (!GerPasstZu(z.Name + " " + (z.Hw != null ? GerSuchtext(z.Hw) : ""), woerter)) { zeigen = alle.FindAll(delegate(DbEntry e) { return GerPasstZu(z.Name + " " + GerSuchtext(e), woerter); }); offen = true; }
                    if (zeigen.Count == 0) continue;
                }
                treffer++; z.Hoehe = UI.S(52); z.Offen = offen; if (z.Key == ich) z.Hinweis = "Dieser PC\r\n" + z.Hinweis; SperreOhneWerte(z); lvGer.Zeilen.Add(z);
                if (offen) foreach (DbEntry e in zeigen) { DbZeile l = NeueDbZeile(e, e.DisplayName, z.Key, false, 1); l.Hoehe = UI.S(44); SperreOhneWerte(l); lvGer.Zeilen.Add(l); }
            }
            List<DbEntry> refs;
            if (m.TryGetValue("REF", out refs))
            {
                if (woerter.Length > 0) refs = refs.FindAll(delegate(DbEntry e) { return GerPasstZu(GerSuchtext(e), woerter); });
                if (refs.Count > 0)
                {
                    DbZeile k = NeueDbZeile(DbLeitReferenz(refs), "Referenzen", "REF", true, refs.Count); k.Haken = -1; k.Hoehe = UI.S(34); k.Waehlbar = false; k.Grund = 1; k.Aufklappbar = true; k.Offen = expandedGroups.Contains("REF") || woerter.Length > 0;
                    k.Hinweis = "Gespeicherte Referenzen und Medianwerte. Ein Klick nimmt sie in den Vergleich auf."; lvGer.Zeilen.Add(k);
                    if (k.Offen) foreach (DbEntry e in refs) { DbZeile l = NeueDbZeile(e, e.DisplayName, "REF", false, 1); l.Hoehe = UI.S(44); SperreOhneWerte(l); lvGer.Zeilen.Add(l); }
                }
            }
            lvGer.Leer = woerter.Length > 0 ? "Kein Gerät passt zur Suche." : "Noch keine Prüfungen gespeichert.";
            SetText(lblGerAnzahl, woerter.Length > 0 ? treffer + " von " + geraete : geraete + "  \u00B7  " + Mehrzahl(laeufe, "Prüfung", "Prüfungen"));
            lvGer.Aktualisiere();
        }
        finally { fuelltGeraete = false; }
        ZeigeGerStand();
    }

    // Ein Lauf ohne Messwerte lässt sich ansehen, aber nicht vergleichen
    static void SperreOhneWerte(DbZeile z) { if (z.E.HasBench || z.Haken > 0) return; z.Haken = 0; z.Gesperrt = true; z.Hinweis += "\r\nOhne Benchmark-Werte kein Vergleich."; }

    bool GerZeigt(DbZeile z)
    {
        if (z == null || erg == null || erg.Eintrag == null || curPage == vergleichPage) return false;
        if (!z.Gruppe) return z.E.Path == erg.Eintrag.Path;
        return z.Geraet && !z.Offen && DbKey(erg.Eintrag) == z.Key;
    }

    // Markierung, Band und Farben der Liste nach jedem Wechsel rechts
    internal void ZeigeGerStand()
    {
        if (lvGer == null || fuelltGeraete) return;
        // Ein älterer Lauf steht nur aufgeklappt in der Liste: beim Wechsel dorthin einmal aufklappen, danach entscheidet der Nutzer
        string jetzt = GerSeite && curPage == ergebnisPage && erg != null && erg.Eintrag != null ? erg.Eintrag.Path : "";
        if (jetzt.Length > 0 && jetzt != gerGezeigt)
        {
            gerGezeigt = jetzt; string k = DbKey(erg.Eintrag); List<DbEntry> l = LaeufeVon(erg.Eintrag);
            if (l.Count > 1 && l[l.Count - 1].Path != jetzt && expandedGroups.Add(k)) { FillDbList(); return; }
        }
        List<ListenZeile> wahl = new List<ListenZeile>(); foreach (ListenZeile z in lvGer.Zeilen) if (GerZeigt((DbZeile)z)) wahl.Add(z);
        lvGer.MarkiereMehrere(wahl); if (wahl.Count > 0) lvGer.Zeige(wahl[0]);

        List<DbEntry> an = VergleichbareHaken(); int n = an.Count; bool vergleich = curPage == vergleichPage;
        gerBandDa = dbHaken.Count > 0;
        SetText(lblGerBand, vergleich ? Mehrzahl(vglLaeufe.Count, "Prüfung", "Prüfungen") + " im Vergleich" : dbHaken.Count == 1 ? "1 Prüfung ausgewählt" : dbHaken.Count + " Prüfungen ausgewählt");
        bool dazu = n == 1 && erg != null && erg.Eintrag != null && erg.Eintrag.HasBench && erg.Eintrag.Path != an[0].Path;
        SetText(btnGerVergleich, n == 1 ? "Mit gezeigter Prüfung vergleichen" : "Vergleich zeigen");
        ErgZeige(lblGerBand, gerBandDa); ErgZeige(lnkGerAuf, gerBandDa); ErgZeige(btnGerVergleich, gerBandDa && !vergleich && (n > 1 || dazu));
        OrdneGerInhalt(); lvGer.Invalidate();
    }

    void ZeichneGeraetezeile(Graphics g, ListenZeile zeile, Rectangle r, bool markiert)
    {
        DbZeile z = (DbZeile)zeile; DbEntry e = z.E; if (e == null) return;
        int rechts = r.Right - UI.S(10), h1 = ZeilenListe.FFett.Height, h2 = ZeilenListe.FKlein.Height, y1 = r.Y + (r.Height - h1 - h2 - UI.S(1)) / 2, y2 = y1 + h1 + UI.S(1);
        Color c = z.Blass ? UI.Muted : UI.Text;
        if (z.Gruppe && !z.Geraet)
        {
            ZeilenListe.Schreibe(g, z.Name, ZeilenListe.FKopf, new Rectangle(r.X, r.Y, rechts - r.X - UI.S(30), r.Height), UI.Muted, false);
            ZeilenListe.Schreibe(g, z.Anzahl.ToString(Mal.De), ZeilenListe.FKlein, new Rectangle(rechts - UI.S(30), r.Y, UI.S(30), r.Height), UI.Muted, true); return;
        }
        // Streifen links: der gezeigte Lauf in Akzentfarbe, im Vergleich jeder Lauf in seiner Farbe
        Color streifen = Color.Empty;
        if (curPage == vergleichPage) { for (int i = vglLaeufe.Count - 1; i >= 0; i--) if (z.Gruppe ? !z.Offen && DbKey(vglLaeufe[i]) == z.Key : vglLaeufe[i].Path == e.Path) streifen = VglFarbe(i); }
        else if (GerZeigt(z)) streifen = UI.Accent;
        if (!streifen.IsEmpty) using (SolidBrush b = new SolidBrush(streifen)) g.FillRectangle(b, 0, r.Y + UI.S(6), UI.S(4), r.Height - UI.S(12));
        string punkte = e.OverallScore > 0 ? Num(e.OverallScore, "N0") : ""; int pw = Math.Max(ZeilenListe.Breite(punkte, ZeilenListe.FFett), ZeilenListe.Breite(punkte, ZeilenListe.FText)); if (pw > 0) pw += UI.S(2);
        if (pw > 0) ZeilenListe.Schreibe(g, punkte, z.Gruppe ? ZeilenListe.FFett : ZeilenListe.FText, new Rectangle(rechts - pw, y1, pw, h1), c, true);
        // Punkt vor den Punkten: Befunde, bei denen etwas zu tun ist
        DbEntry b0 = z.Geraet ? z.Befund : e; int px = rechts - pw - (pw > 0 ? UI.S(4) : 0);
        if (b0 != null && !e.IsReference && (b0.NK > 0 || b0.NW > 0)) { px -= UI.S(10); using (SolidBrush b = new SolidBrush(b0.NK > 0 ? UI.Crit : UI.Warn)) g.FillEllipse(b, px, y1 + (h1 - UI.S(8)) / 2f, UI.S(8), UI.S(8)); }
        if (z.Geraet)
        {
            ZeilenListe.Schreibe(g, z.Name, ZeilenListe.FFett, new Rectangle(r.X, y1, px - UI.S(4) - r.X, h1), c, false);
            int x = r.X; DbEntry hw = z.Hw ?? e; bool ich = z.Hinweis.StartsWith("Dieser PC", StringComparison.Ordinal);
            if (ich) { int w = ZeilenListe.Breite("Dieser PC", ZeilenListe.FKopf); ZeilenListe.Schreibe(g, "Dieser PC", ZeilenListe.FKopf, new Rectangle(x, y2, w, h2), UI.Accent, false); x += w; }
            string teile = DbEntry.CleanCpuName(hw.Cpu); if (!ich && hw.Gpu.Length > 0) teile += (teile.Length > 0 ? ", " : "") + GpuKurz(hw.Gpu);
            ZeilenListe.Schreibe(g, teile, ZeilenListe.FKlein, new Rectangle(x, y2, rechts - x, h2), UI.Muted, false); return;
        }
        ZeilenListe.Schreibe(g, e.IsReference ? z.Name : DatumKurz(e.Datum), ZeilenListe.FText, new Rectangle(r.X, y1, px - UI.S(4) - r.X, h1), c, false);
        // Ein eigener Name des Laufs ("Vor Reinigung") steht vor den Modulen
        string zwei = e.IsReference ? DbEntry.CleanCpuName(e.Cpu) : ModuleKurz(e.Module); DbZeile kopf = null; foreach (ListenZeile q in lvGer.Zeilen) { DbZeile d = (DbZeile)q; if (d.Geraet && d.Key == z.Key) { kopf = d; break; } }
        if (!e.IsReference && kopf != null && e.Name.Length > 0 && e.DisplayName != kopf.Name && e.DisplayName != e.Computer) zwei = e.DisplayName + (zwei.Length > 0 ? ", " + zwei : "");
        ZeilenListe.Schreibe(g, zwei, ZeilenListe.FKlein, new Rectangle(r.X, y2, rechts - r.X, h2), UI.Muted, false);
    }

    // ------------------------------------------------------------ Bedienung
    // Zeigt den Lauf der Zeile rechts, der gewählte Reiter bleibt. Beim Gerät ist das der Lauf, dessen Punkte in der Zeile stehen
    // (der neueste mit Benchmark): Ein späterer reiner Lasttest zeigte sonst "ohne Punktzahl" neben 8.872 Punkten.
    // false, wenn er schon zu sehen ist oder es keinen gibt.
    // Eine Referenz hat weder Befunde noch Bericht: Sie lässt sich nur vergleichen, der Klick hakt sie an oder ab.
    internal bool OeffneZeile(DbZeile z)
    {
        DbEntry e = z == null || (z.Gruppe && !z.Geraet) ? null : z.E; if (e == null || running) return false;
        if (e.IsReference) { if (!z.Gesperrt && SchalteHaken(z)) WendeHakenAn(); return true; }
        bool schon = curPage == ergebnisPage && erg != null && erg.Eintrag != null && erg.Eintrag.Path == e.Path;
        if (!schon) ZeigeLauf(e, -1);
        // Erst nach der Zeit eines Doppelklicks schließen: Sonst träfe der zweite Klick die Seite darunter
        if (gerOffen) { if (gerSchluss == null) { gerSchluss = new System.Windows.Forms.Timer(); gerSchluss.Interval = SystemInformation.DoubleClickTime + 50; gerSchluss.Tick += delegate { gerSchluss.Stop(); if (gerOffen) { gerOffen = false; OrdneGeraete(); } }; } gerSchluss.Stop(); gerSchluss.Start(); }
        return !schon;
    }

    List<DbEntry> VergleichbareHaken() { return CheckedEntries().FindAll(delegate(DbEntry e) { return e.HasBench; }); }

    // Nach einem Klick auf ein Kästchen: Ab zwei Läufen steht rechts der Vergleich. Neue Läufe kommen hinten dazu, Basis,
    // Farben und Reiter bleiben. Bleibt einer übrig, zeigt die Seite ihn allein.
    internal void WendeHakenAn()
    {
        List<DbEntry> an = VergleichbareHaken(), l = new List<DbEntry>();
        if (curPage == vergleichPage) foreach (DbEntry e in vglLaeufe) if (an.Contains(e)) l.Add(e);
        foreach (DbEntry e in an) if (!l.Contains(e)) l.Add(e);
        if (l.Count > 1) { SetzeVergleich(l, curPage != vergleichPage); return; }
        if (curPage == vergleichPage) { FillDbList(); ZeigeEinzeln(l.Count == 1 ? l[0] : null); return; }
        FillDbList();
    }

    // Ende eines Vergleichs: der übrige Lauf, sonst der zuletzt gezeigte
    void ZeigeEinzeln(DbEntry e) { if (e != null && !e.IsReference) ZeigeLauf(e, -1); else ZeigeErgebnisse(false); }

    void VergleicheAusListe()
    {
        List<DbEntry> l = VergleichbareHaken(); if (l.Count == 1 && erg != null && erg.Eintrag != null && erg.Eintrag.HasBench && !l.Contains(erg.Eintrag)) l.Insert(0, erg.Eintrag);
        if (l.Count > 1) SetzeVergleich(l, true);
    }

    internal void HebeHakenAuf() { dbHaken.Clear(); FillDbList(); if (curPage == vergleichPage) ZeigeErgebnisse(false); }

    // Eintrag "Ergebnisse": der letzte Lauf dieses PCs; ohne eigenen Lauf die Tabelle aller Geräte. eigener = false kehrt zu
    // dem Lauf zurück, der zuletzt zu sehen war.
    internal void ZeigeErgebnisse(bool eigener)
    {
        if (running) { ZeigeLaufansicht(); return; }
        if (!eigener && erg != null && ergebnisPage >= 0) { ShowPage(ergebnisPage); return; }
        if (ergEigen == null) LadeErgebnisAusDatenbank();
        if (ergEigen != null) ZeigeLetztesErgebnis(); else ShowPage(9);
    }

    internal ContextMenu VerwaltenMenue()
    {
        ContextMenu m = new ContextMenu();
        m.MenuItems.Add(new MenuItem("Prüfungen importieren ...", delegate { ImportRuns(); }));
        m.MenuItems.Add(new MenuItem("Aktualisieren und abgleichen", delegate { RefreshAndSync(); }));
        MenuItem auf = new MenuItem("Aufräumen ...", delegate { CleanData(); }); auf.Enabled = dataDir.Length > 0; m.MenuItems.Add(auf);
        m.MenuItems.Add(new MenuItem("HTML-Dashboard aller Geräte im Browser", delegate { HtmlDashboard(new List<string>(), false); }));
        m.MenuItems.Add(new MenuItem("-"));
        MenuItem s = new MenuItem("Sortieren nach"); foreach (string[] x in new string[][] { new string[] { "Datum", "Letzte Prüfung" }, new string[] { "Punkte", "Punkten" }, new string[] { "Name", "Namen" } }) { string w = x[0]; MenuItem i = new MenuItem(x[1], delegate { gerSort = w; FillGeraete(); }); i.RadioCheck = true; i.Checked = gerSort == w; s.MenuItems.Add(i); } m.MenuItems.Add(s);
        List<string> k = GetExpandableKeys(); MenuItem a = new MenuItem("Alle aufklappen", delegate { SetAllGroupsCollapsed(false); }), z = new MenuItem("Alle einklappen", delegate { SetAllGroupsCollapsed(true); }); a.Enabled = k.Count > expandedGroups.Count; z.Enabled = expandedGroups.Count > 0; m.MenuItems.Add(a); m.MenuItems.Add(z);
        return m;
    }
}
