// Seite Vergleich (Teilklasse DiagGui): bis zu sechs Läufe der Datenbank nebeneinander (ab v4.19)
public partial class DiagGui
{
    // Bis v4.18 öffnete jeder Vergleich das HTML-Dashboard im Browser. Es bleibt über den Knopf erreichbar und zeigt auch mehr
    // als sechs Läufe; im Fenster sind sechs die Grenze, weil sich mehr Farben nicht sicher unterscheiden lassen.
    internal Panel vglSeite; internal Leinwand vglFlaeche; internal Button btnVglWahl, btnVglWeiter; internal Label lblVglTitel, lblVglMeta;
    internal int vergleichPage = -1; internal List<DbEntry> vglLaeufe = new List<DbEntry>(); int vglGewaehlt; bool ordnetVergleich;
    // ab v4.20: Ansichten wie auf der Ergebnisseite; Läufe lassen sich hier hinzufügen, entfernen und als Basis setzen. Jeder
    // Lauf behält seine Farbe, auch wenn sich die Reihenfolge ändert.
    internal ReiterLeiste vglReiter; internal Button btnVglPlus; Dictionary<string, int> vglFarben = new Dictionary<string, int>();
    internal const int VGL_UEBERSICHT = 0, VGL_MESSWERTE = 1, VGL_SENSOREN = 2, VGL_HARDWARE = 3, VGL_BEFUNDE = 4;

    Control BuildVergleichPage()
    {
        vglSeite = new Panel(); vglSeite.BackColor = UI.Bg; vglSeite.Size = new Size(UI.S(UI.Gruppenbreite), UI.S(400));
        lblVglTitel = Lbl("Vergleich", UI.SchriftTitel, true, UI.Text); lblVglMeta = Lbl("", UI.SchriftText, false, UI.Muted); lblVglMeta.AutoSize = false; lblVglMeta.AutoEllipsis = true; lblVglMeta.TextAlign = ContentAlignment.MiddleLeft;
        btnVglPlus = UI.Secondary("Hinzufügen  \u25BE"); btnVglPlus.Click += delegate { VergleichMenue().Show(btnVglPlus, new Point(0, btnVglPlus.Height + UI.S(2))); }; Tip(btnVglPlus, "Nimmt die neueste Prüfung eines Geräts oder eine Referenz in den Vergleich auf, höchstens sechs.");
        btnVglWahl = UI.Secondary("Prüfungen wählen ..."); btnVglWahl.Click += delegate { OeffneGeraete(); }; Tip(btnVglWahl, "Öffnet die Geräteliste: Jede ausgewählte Prüfung steht im Vergleich.");
        btnVglWeiter = UI.Secondary("HTML-Dashboard"); btnVglWeiter.Click += delegate { List<string> p = new List<string>(); foreach (DbEntry e in vglLaeufe) p.Add(e.Path); HtmlDashboard(p, false); };
        Tip(btnVglWeiter, "Öffnet denselben Vergleich als HTML-Datei im Browser, zum Speichern oder für mehr als sechs Prüfungen.");
        foreach (Control c in new Control[] { lblVglTitel, lblVglMeta, btnVglPlus, btnVglWahl, btnVglWeiter }) { c.Margin = new Padding(0); vglSeite.Controls.Add(c); }
        vglReiter = new ReiterLeiste(); vglReiter.BackColor = UI.Bg; vglReiter.Tipp = tip;
        foreach (string[] x in new string[][] { new string[] { "Übersicht", UI.IcoErgebnis, "Punktzahl, Hauptwerte und Eignung nach Einsatz." }, new string[] { "Messwerte", UI.IcoSpeed, "Alle Messwerte nebeneinander, mit Abstand zur Basis und Bestwert." }, new string[] { "Sensoren", UI.IcoSens, "Temperatur, Leistung und Takt aller Prüfungen in gemeinsamen Diagrammen." }, new string[] { "Hardware", UI.IcoDiag, "Ausstattung und Windows im direkten Vergleich." }, new string[] { "Befunde", UI.IcoWarnung, "Welcher Befund bei welcher Prüfung vorkommt." } }) { ReiterLeiste.Reiter t = new ReiterLeiste.Reiter(); t.Text = x[0]; t.Symbol = x[1]; t.Tipp = x[2]; vglReiter.Alle.Add(t); }
        Tip(vglReiter, "Ansichten des Vergleichs. Mit den Pfeiltasten wechseln."); vglReiter.Gewaehlt += delegate { if (curPage == vergleichPage) content.AutoScrollPosition = new Point(0, 0); OrdneVergleich(true); }; vglSeite.Controls.Add(vglReiter);
        vglFlaeche = new Leinwand(); vglFlaeche.BackColor = UI.Bg; vglFlaeche.Tipp = tip; vglFlaeche.AccessibleName = "Vergleich"; vglFlaeche.Zeichner = MaleVergleich; Tip(vglFlaeche, "Vergleich der gewählten Prüfungen."); vglSeite.Controls.Add(vglFlaeche);
        if (content != null) content.ClientSizeChanged += delegate { if (curPage == vergleichPage) OrdneVergleich(false); };
        return vglSeite;
    }

    void OrdneVergleich(bool neu)
    {
        if (vglSeite == null || ordnetVergleich) return; ordnetVergleich = true;
        try
        {
            for (int versuch = 0; versuch < 3; versuch++)
            {
                int w = SeitenBreite(), h = UI.S(36), rx = w; Size st = lblVglTitel.PreferredSize; h = Math.Max(h, st.Height); lblVglTitel.Location = new Point(0, (h - st.Height) / 2);
                // Steht die Geräteliste daneben, braucht es keinen Knopf dorthin
                ErgZeige(btnVglWahl, gerStand != GER_DANEBEN);
                foreach (Button b in new Button[] { btnVglWeiter, btnVglWahl, btnVglPlus }) { if (!ErgSoll(b)) continue; Size s = b.PreferredSize; b.SetBounds(rx - s.Width, (h - s.Height) / 2, s.Width, s.Height); rx -= s.Width + UI.S(8); }
                lblVglMeta.SetBounds(st.Width + UI.S(12), 0, Math.Max(10, rx - st.Width - UI.S(16)), h); int y = h + UI.S(10); vglReiter.SetBounds(0, y, w, UI.S(46)); y += vglReiter.Height + UI.S(UI.Abstand3); bool breiter = vglFlaeche.Width != w; vglFlaeche.Location = new Point(0, y); if (breiter) vglFlaeche.Width = w;
                if (neu || breiter) vglFlaeche.Neu(); neu = false; Size g = new Size(w, y + vglFlaeche.Height + UI.S(4)); if (vglSeite.Size != g) vglSeite.Size = g; if (SeitenBreite() == w) break;
            }
        }
        finally { ordnetVergleich = false; }
    }

    // Vergleich mit den Läufen in l; der erste ist die Basis (100 %). Ein einzelner Lauf wird dem letzten Lauf dieses PCs
    // gegenübergestellt.
    internal void ZeigeVergleich(List<DbEntry> l)
    {
        if (running || vergleichPage < 0) return;
        List<DbEntry> r = new List<DbEntry>(); foreach (DbEntry e in l) if (e != null && e.HasBench && !r.Contains(e)) r.Add(e);
        if (r.Count < 2) { DbEntry eigen = null; foreach (DbEntry e in LaeufeVon(GetCurrentPcLastRun())) if (e.HasBench) eigen = e; if (eigen != null && !r.Contains(eigen)) r.Insert(0, eigen); }
        if (r.Count < 2) foreach (DbEntry e in NeuesteJeGeraet()) { if (r.Count >= 4) break; bool da = false; foreach (DbEntry x in r) if (x.GeraetKey == e.GeraetKey) da = true; if (!da) r.Add(e); }
        if (r.Count == 0) { UI.Hinweis("In der Datenbank gibt es noch keine Prüfung mit Benchmark.", "Vergleich", this); return; }
        SetzeVergleich(r, true);
    }

    // Übernimmt die Auswahl. neu = false: Farben und Reiter des gezeigten Vergleichs bleiben.
    void SetzeVergleich(List<DbEntry> r, bool neu)
    {
        if (running || vergleichPage < 0 || r.Count == 0) return;
        r = AktuelleEintraege(r); if (r.Count == 0) return;
        vglGewaehlt = r.Count; if (r.Count > Mal.ReihenMax) r.RemoveRange(Mal.ReihenMax, r.Count - Mal.ReihenMax); vglLaeufe = r; if (neu) { vglFarben.Clear(); vglReiter.Setze(VGL_UEBERSICHT); } ZeigeVglStand();
    }

    // Nach dem Neuladen der Datenbank sind alle Einträge neue Objekte: Läufe über den Pfad wiederfinden, entfernte fallen weg.
    // Bis v4.21 zeigte der Vergleich einen entfernten Lauf weiter und nahm denselben Lauf ein zweites Mal auf.
    // Der gezeigte Lauf (erg.Eintrag) kann aus einer früheren Ladung stammen, deshalb gilt das auch für eine neue Auswahl.
    List<DbEntry> AktuelleEintraege(List<DbEntry> alt) { List<DbEntry> r = new List<DbEntry>(); foreach (DbEntry a in alt) foreach (DbEntry e in db) if (e.Path == a.Path) { if (!r.Contains(e)) r.Add(e); break; } return r; }

    void ErneuereVergleich()
    {
        if (vglLaeufe.Count == 0) return;
        List<DbEntry> r = AktuelleEintraege(vglLaeufe);
        vglDaten.Clear(); vglLaeufe = r; vglGewaehlt = r.Count;
        if (curPage != vergleichPage || vergleichPage < 0) return;
        if (r.Count > 1) ZeigeVglStand(); else { dbHaken.Clear(); FillDbList(); ZeigeEinzeln(r.Count == 1 ? r[0] : null); }
    }

    // Kopfzeile, Farben und Inhalt nach jeder Änderung der Auswahl
    void ZeigeVglStand()
    {
        List<string> weg = new List<string>(); foreach (string k in vglFarben.Keys) { bool da = false; foreach (DbEntry x in vglLaeufe) da |= x.Path == k; if (!da) weg.Add(k); } foreach (string k in weg) vglFarben.Remove(k);
        foreach (DbEntry x in vglLaeufe) if (!vglFarben.ContainsKey(x.Path)) { int f = 0; while (vglFarben.ContainsValue(f)) f++; vglFarben[x.Path] = f; }
        int n = vglLaeufe.Count; SetText(lblVglMeta, vglGewaehlt > n ? String.Format("{0} von {1} gewählten Prüfungen, alle zeigt das HTML-Dashboard", n, vglGewaehlt) : n == 1 ? "1 Prüfung, weitere über Hinzufügen" : n + " Prüfungen, 100 % = " + VglName(0));
        // Haken der Geräteliste und Läufe des Vergleichs sind dasselbe; nur über die Grenze hinaus angehakte bleiben zusätzlich stehen
        if (vglGewaehlt <= n) dbHaken.Clear(); foreach (DbEntry x in vglLaeufe) dbHaken.Add(x.Path);
        btnVglPlus.Enabled = n < Mal.ReihenMax; if (curPage == vergleichPage) OrdneVergleich(true); else { vglFlaeche.Neu(); ShowPage(vergleichPage); }
        FillDbList();
    }
    Color VglFarbe(int i) { int f; return Mal.Reihe(vglFarben.TryGetValue(vglLaeufe[i].Path, out f) ? f : i); }

    internal void VglBasis(int i) { if (i <= 0 || i >= vglLaeufe.Count) return; DbEntry e = vglLaeufe[i]; vglLaeufe.RemoveAt(i); vglLaeufe.Insert(0, e); ZeigeVglStand(); }
    internal void VglEntfernen(int i) { if (i < 0 || i >= vglLaeufe.Count || vglLaeufe.Count < 2) return; vglLaeufe.RemoveAt(i); vglGewaehlt = vglLaeufe.Count; ZeigeVglStand(); }
    internal void VglDazu(DbEntry e) { if (e == null || vglLaeufe.Contains(e) || vglLaeufe.Count >= Mal.ReihenMax) return; vglLaeufe.Add(e); vglGewaehlt = vglLaeufe.Count; ZeigeVglStand(); }

    // Neuester Lauf jedes Geräts, das noch fehlt, darunter die Referenzen
    internal ContextMenu VergleichMenue()
    {
        ContextMenu m = new ContextMenu(); int n = 0;
        foreach (DbEntry e in NeuesteJeGeraet()) { bool da = false; foreach (DbEntry x in vglLaeufe) da |= x.GeraetKey == e.GeraetKey; if (da || n >= 25) continue; DbEntry ziel = e; m.MenuItems.Add(new MenuItem(e.DisplayName + "   " + DbEntry.CleanCpuName(e.Cpu) + "   " + DatumKurz(e.Datum), delegate { VglDazu(ziel); })); n++; }
        MenuItem r = new MenuItem("Referenz"); foreach (DbEntry e in db) if (e.IsReference && e.HasBench && !vglLaeufe.Contains(e)) { DbEntry ziel = e; r.MenuItems.Add(new MenuItem(e.DisplayName, delegate { VglDazu(ziel); })); }
        if (r.MenuItems.Count > 0) { if (n > 0) m.MenuItems.Add(new MenuItem("-")); m.MenuItems.Add(r); }
        if (m.MenuItems.Count > 0) m.MenuItems.Add(new MenuItem("-")); m.MenuItems.Add(new MenuItem("Bestimmte Prüfung in der Geräteliste wählen ...", delegate { OeffneGeraete(); })); return m;
    }

    // Neuester Lauf mit Benchmark je Gerät, zuletzt gemessene zuerst
    List<DbEntry> NeuesteJeGeraet()
    {
        Dictionary<string, DbEntry> m = new Dictionary<string, DbEntry>(); foreach (DbEntry e in db) { DbEntry a; if (!e.IsReference && e.HasBench && (!m.TryGetValue(e.GeraetKey, out a) || String.Compare(e.Datum, a.Datum, StringComparison.Ordinal) > 0)) m[e.GeraetKey] = e; }
        List<DbEntry> r = new List<DbEntry>(m.Values); r.Sort(delegate(DbEntry a, DbEntry b) { return String.Compare(b.Datum, a.Datum, StringComparison.Ordinal); }); return r;
    }

    // Name im Vergleich; mehrere Läufe desselben Geräts tragen das Datum
    string VglName(int i)
    {
        DbEntry e = vglLaeufe[i]; int gleich = 0; foreach (DbEntry x in vglLaeufe) if (x.DisplayName == e.DisplayName) gleich++;
        return gleich > 1 ? e.DisplayName + " " + DatumVon(e.Datum).ToString("dd.MM.yy", CultureInfo.InvariantCulture) : e.DisplayName;
    }

    static double BestesLaufwerk(DbEntry e, string art) { double v = 0; foreach (KeyValuePair<string, double> k in e.Werte) if (k.Key.StartsWith("DISK|", StringComparison.Ordinal) && k.Key.EndsWith("|" + art, StringComparison.Ordinal)) v = Math.Max(v, k.Value); return v > 0 ? v : double.NaN; }
    static double WertOderNaN(double v) { return v > 0 ? v : double.NaN; }

    int MaleVergleich(Leinwand l, Graphics g, int w)
    {
        if (vglLaeufe.Count == 0) return UI.S(80);
        switch (vglReiter.Wahl) { case VGL_MESSWERTE: return MaleVglMesswerte(l, g, w); case VGL_SENSOREN: return MaleVglSensoren(l, g, w); case VGL_HARDWARE: return MaleVglHardware(l, g, w); case VGL_BEFUNDE: return MaleVglBefunde(l, g, w); default: return MaleVglUebersicht(l, g, w); }
    }

    int MaleVglUebersicht(Leinwand l, Graphics g, int w)
    {
        int n = vglLaeufe.Count, gap = UI.S(14), y = 0; if (n == 0) return UI.S(80);
        // Karten der Läufe
        int sp = Math.Min(n, Math.Max(1, (w + gap) / (UI.S(300) + gap))); if (n == 4 && sp == 3) sp = 2; int kw = (w - (sp - 1) * gap) / sp, kh = UI.S(150); double basis = vglLaeufe[0].OverallScore;
        for (int i = 0; i < n; i++)
        {
            DbEntry e = vglLaeufe[i]; Rectangle r = new Rectangle((i % sp) * (kw + gap), y + (i / sp) * (kh + gap), kw, kh); Mal.Karte(g, r); Color c = VglFarbe(i); double p = basis > 0 && e.OverallScore > 0 ? e.OverallScore / basis * 100 : double.NaN; int d = UI.S(92), fuss = UI.S(30); RectangleF b = new RectangleF(r.X + UI.S(18), r.Y + (kh - fuss - d) / 2f + UI.S(7), d, d);
            Mal.Bogen(g, b, d * 0.11f, double.IsNaN(p) ? 0 : p / 150, c, 100.0 / 150); Mal.Zeile(g, double.IsNaN(p) ? "" : Mal.Zahl(p, 0) + " %", Mal.F(12f, true), UI.Text, new Rectangle((int)b.X, (int)b.Y - UI.S(4), d, d), 0);
            int x = (int)b.Right + UI.S(16), tw = r.Right - UI.S(12) - x, h1 = Mal.Zeilenhoehe(g, Mal.F(10f, true)), h2 = Mal.Zeilenhoehe(g, Mal.F(14f, true)), h3 = Mal.Zeilenhoehe(g, Mal.F(9f, false)), ty = r.Y + UI.S(4) + (kh - fuss - h1 - h2 - 2 * h3) / 2;
            Mal.Zeile(g, VglName(i), Mal.F(10f, true), UI.Text, new Rectangle(x, ty, tw, h1), -1); ty += h1; string z = e.OverallScore > 0 ? Mal.Zahl(e.OverallScore, 0) : "ohne"; int zw = Mal.Text(g, z, Mal.F(14f, true), UI.Text, x, ty); Mal.Text(g, "Punkte", Mal.F(9f, false), UI.Muted, x + zw + UI.S(6), ty + h2 - h3 - UI.S(2)); ty += h2;
            Mal.Zeile(g, DbEntry.CleanCpuName(e.Cpu) + (e.Gpu.Length > 0 ? ", " + GpuKurz(e.Gpu) : ""), Mal.F(9f, false), UI.Muted, new Rectangle(x, ty, tw, h3), -1); Mal.Zeile(g, e.IsReference ? "Referenz" : DatumKurz(e.Datum), Mal.F(9f, false), UI.Muted, new Rectangle(x, ty + h3, tw, h3), -1);
            l.Treffer(new Rectangle(r.X, r.Y, r.Width, kh - fuss), "Prüfung " + i, e.CpuDisplay + ", " + e.Gpu + ", " + e.Ram + (e.IsReference ? "" : ". Öffnet diese Prüfung."), e.IsReference ? null : (Action)delegate { ZeigeLauf(e, ANS_UEBERSICHT); });
            int nr = i, fy = r.Bottom - fuss + UI.S(4); if (i == 0) Mal.Text(g, "Basis, 100 %", Mal.F(9f, true), UI.Text, x, fy); else { int bw0 = Mal.Breite(g, "Als Basis", Mal.F(9f, false)); Diagramm.Verweis(l, g, "Als Basis", x + bw0, fy, "Basis " + i, "Rechnet alle Prozentwerte gegenüber dieser Prüfung.", delegate { VglBasis(nr); }); }
            if (n > 1) Diagramm.Verweis(l, g, "Entfernen", r.Right - UI.S(14), fy, "Entfernen " + i, "Entfernt die Prüfung aus dem Vergleich. In der Datenbank bleibt sie erhalten.", delegate { VglEntfernen(nr); });
        }
        y += ((n + sp - 1) / sp) * (kh + gap);

        // Hauptwerte als Balken
        string[] art = new string[] { "alle Kerne", "Rendertest", "Lesen", "4K-Zufallszugriff, bestes Laufwerk" }; string[] ein = new string[] { "Punkte", "Bilder/s", "GB/s", "IOPS" }; int bw = (w - gap) / 2, zh = UI.S(30), bh = UI.S(52) + n * zh + UI.S(12);
        for (int q = 0; q < 4; q++)
        {
            Rectangle r = new Rectangle((q % 2) * (bw + gap), y + (q / 2) * (bh + gap), bw, bh); Rectangle i0 = Mal.KarteMitTitel(g, r, "", art[q]); Mal.Symbol(g, Mal.KomponenteSymbol(resGruppen[q]), 11f, UI.Accent, new Rectangle(i0.X, r.Y + UI.S(14), UI.S(18), Mal.Zeilenhoehe(g, Mal.F(11f, true)))); Mal.Text(g, resNamen[q], Mal.F(11f, true), UI.Text, i0.X + UI.S(28), r.Y + UI.S(14));
            double[] v = new double[n]; double max = 0; for (int i = 0; i < n; i++) { v[i] = q == 3 ? BestesLaufwerk(vglLaeufe[i], "R1") : HauptwertVon(vglLaeufe[i], resGruppen[q]); if (v[i] > max) max = v[i]; }
            int wn = Math.Min(UI.S(170), i0.Width * 30 / 100), wv = UI.S(108);
            for (int i = 0; i < n; i++)
            {
                int zy = i0.Y + i * zh; Mal.Zeile(g, VglName(i), Mal.F(9f, false), UI.Text, new Rectangle(i0.X, zy, wn - UI.S(8), zh), -1); bool da = !double.IsNaN(v[i]); if (da) Mal.Balken(g, new Rectangle(i0.X + wn, zy + (zh - UI.S(12)) / 2, i0.Width - wn - wv, UI.S(12)), v[i] / max, VglFarbe(i), double.NaN);
                Mal.Zeile(g, da ? Mal.Wert(v[i], ein[q]) : "nicht gemessen", Mal.F(9.5f, da), da ? UI.Text : UI.Muted, new Rectangle(i0.Right - wv, zy, wv, zh), 1); string t = VglName(i) + ": " + (da ? Mal.Wert(v[i], ein[q]) + (i > 0 && v[0] > 0 ? ", " + Mal.Abstand(v[i], v[0]) + " gegenüber " + VglName(0) : "") : "nicht gemessen"); l.Treffer(new Rectangle(i0.X, zy, i0.Width, zh), "", t, null);
            }
        }
        y += 2 * (bh + gap);

        return y + MaleVglProfile(l, g, y, w, gap);
    }

    // Eignung nach Einsatz gegenüber der Basis, mit denselben Gewichten wie auf der Ergebnisseite. Fehlt ein Teil, gibt es
    // keinen Wert (Vorgabe 11).
    int MaleVglProfile(Leinwand l, Graphics g, int y, int w, int gap)
    {
        int n = vglLaeufe.Count; string[] name = new string[] { "Gaming", "Büro und Desktop", "Workstation" }, kurz = new string[] { "70 % Grafik, 20 % Prozessor", "45 % Laufwerk, 35 % Prozessor", "60 % Prozessor, 15 % Speicher" }; double[][] p = new double[3][]; bool da = false; for (int q = 0; q < 3; q++) p[q] = new double[n];
        for (int i = 0; i < n; i++)
        {
            double st = VglPct(i, "CPU|ST"), mt = VglPct(i, "CPU|MT"), gpu = VglPct(i, "GPU|REND"), lesen = VglPct(i, "RAM|Lesen"), lat = VglPct(i, "RAM|Latenz"), r1 = VglPct(i, "R1"), sr = VglPct(i, "SR"); if (!double.IsNaN(lat)) lat = 10000 / lat;
            p[0][i] = Profil(new double[] { 0.7, 0.2, 0.1 }, new double[] { gpu, st, lesen }); p[1][i] = Profil(new double[] { 0.45, 0.35, 0.2 }, new double[] { r1, st, lat }); p[2][i] = Profil(new double[] { 0.6, 0.15, 0.1, 0.1, 0.05 }, new double[] { mt, lesen, sr, gpu, st }); for (int q = 0; q < 3; q++) da |= !double.IsNaN(p[q][i]);
        }
        if (!da) return -gap;
        bool eng = w < UI.S(900); int sp = eng ? 1 : 3, kw = (w - (sp - 1) * gap) / sp, zh = UI.S(30), kh = UI.S(74) + n * zh + UI.S(10);
        for (int q = 0; q < 3; q++)
        {
            Rectangle r = new Rectangle((q % sp) * (kw + gap), y + (q / sp) * (kh + gap), kw, kh), i0 = Mal.KarteMitTitel(g, r, name[q], ""); Mal.Zeile(g, kurz[q], Mal.F(9f, false), UI.Muted, new Rectangle(i0.X, i0.Y - UI.S(6), i0.Width, UI.S(20)), -1); double max = 100; for (int i = 0; i < n; i++) if (p[q][i] > max) max = p[q][i]; int wn = i0.Width * 38 / 100, wv = UI.S(62);
            for (int i = 0; i < n; i++) { int zy = i0.Y + UI.S(20) + i * zh; bool d = !double.IsNaN(p[q][i]); Mal.Zeile(g, VglName(i), Mal.F(9f, false), UI.Text, new Rectangle(i0.X, zy, wn - UI.S(8), zh), -1); if (d) { Mal.Balken(g, new Rectangle(i0.X + wn, zy + (zh - UI.S(10)) / 2, i0.Width - wn - wv, UI.S(10)), p[q][i] / max, VglFarbe(i), 100 / max); Mal.Zeile(g, Mal.Zahl(p[q][i], 0) + " %", Mal.F(9.5f, true), UI.Text, new Rectangle(i0.Right - wv, zy, wv, zh), 1); } else Mal.Zeile(g, "nicht alle Teile gemessen", Mal.F(9f, false), UI.Muted, new Rectangle(i0.X + wn, zy, i0.Width - wn, zh), 1); }
            l.Treffer(r, "", "Eignung in Prozent der Basis: " + kurz[q] + ", der Rest aus Arbeitsspeicher, Laufwerk und Grafik.", null);
        }
        return ((3 + sp - 1) / sp) * (kh + gap) - gap;
    }
    // Messwert eines Laufs in Prozent der Basis; R1 und SR meinen das beste Laufwerk
    double VglPct(int i, string k) { Func<DbEntry, double> f = delegate(DbEntry e) { return k.Length == 2 ? BestesLaufwerk(e, k) : WertOderNaN(e.Get(k)); }; double v = f(vglLaeufe[i]), b = f(vglLaeufe[0]); return b > 0 && v > 0 ? v / b * 100 : double.NaN; }
}
