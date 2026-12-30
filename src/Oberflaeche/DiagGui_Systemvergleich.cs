// Seite Vergleich (Teilklasse DiagGui): bis zu sechs Läufe der Datenbank nebeneinander (ab v4.19)
public partial class DiagGui
{
    // Bis v4.18 öffnete jeder Vergleich das HTML-Dashboard im Browser. Es bleibt über den Knopf erreichbar und zeigt auch mehr
    // als sechs Läufe; im Fenster sind sechs die Grenze, weil sich mehr Farben nicht sicher unterscheiden lassen.
    internal Panel vglSeite; internal Leinwand vglFlaeche; internal Button btnVglWahl, btnVglWeiter; Label lblVglTitel, lblVglMeta;
    internal int vergleichPage = -1; internal List<DbEntry> vglLaeufe = new List<DbEntry>(); int vglGewaehlt; bool ordnetVergleich;

    Control BuildVergleichPage()
    {
        vglSeite = new Panel(); vglSeite.BackColor = UI.Bg; vglSeite.Size = new Size(UI.S(UI.Gruppenbreite), UI.S(400));
        lblVglTitel = Lbl("Vergleich", UI.SchriftTitel, true, UI.Text); lblVglMeta = Lbl("", UI.SchriftText, false, UI.Muted); lblVglMeta.AutoSize = false; lblVglMeta.AutoEllipsis = true; lblVglMeta.TextAlign = ContentAlignment.MiddleLeft;
        btnVglWahl = UI.Secondary("Läufe wählen ..."); btnVglWahl.Click += delegate { ShowPage(9); }; Tip(btnVglWahl, "Zur Datenbank: Läufe anhaken und \u201EVergleichen\u201C wählen.");
        btnVglWeiter = UI.Secondary("HTML-Dashboard"); btnVglWeiter.Click += delegate { List<string> p = new List<string>(); foreach (DbEntry e in vglLaeufe) p.Add(e.Path); HtmlDashboard(p, false); };
        Tip(btnVglWeiter, "Öffnet denselben Vergleich als HTML-Datei im Browser, zum Weitergeben oder für mehr als sechs Läufe.");
        foreach (Control c in new Control[] { lblVglTitel, lblVglMeta, btnVglWahl, btnVglWeiter }) { c.Margin = new Padding(0); vglSeite.Controls.Add(c); }
        vglFlaeche = new Leinwand(); vglFlaeche.BackColor = UI.Bg; vglFlaeche.Tipp = tip; vglFlaeche.AccessibleName = "Vergleich"; vglFlaeche.Zeichner = MaleVergleich; Tip(vglFlaeche, "Vergleich der gewählten Läufe."); vglSeite.Controls.Add(vglFlaeche);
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
                foreach (Button b in new Button[] { btnVglWeiter, btnVglWahl }) { Size s = b.PreferredSize; b.SetBounds(rx - s.Width, (h - s.Height) / 2, s.Width, s.Height); rx -= s.Width + UI.S(8); }
                lblVglMeta.SetBounds(st.Width + UI.S(12), 0, Math.Max(10, rx - st.Width - UI.S(16)), h); int y = h + UI.S(12); bool breiter = vglFlaeche.Width != w; vglFlaeche.Location = new Point(0, y); if (breiter) vglFlaeche.Width = w;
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
        if (r.Count == 0) { UI.Hinweis("In der Datenbank gibt es noch keinen Lauf mit Benchmark.", "Vergleich", this); return; }
        vglGewaehlt = r.Count; if (r.Count > Mal.ReihenMax) r.RemoveRange(Mal.ReihenMax, r.Count - Mal.ReihenMax); vglLaeufe = r;
        SetText(lblVglMeta, vglGewaehlt > r.Count ? String.Format("{0} von {1} gewählten Läufen, alle zeigt das HTML-Dashboard", r.Count, vglGewaehlt) : r.Count == 1 ? "1 Lauf aus der Datenbank" : r.Count + " Läufe aus der Datenbank, 100 % = " + r[0].DisplayName);
        if (curPage == vergleichPage) OrdneVergleich(true); else { vglFlaeche.Neu(); ShowPage(vergleichPage); }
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
        int n = vglLaeufe.Count, gap = UI.S(14), y = 0; if (n == 0) return UI.S(80);
        // Karten der Läufe
        int sp = Math.Min(n, Math.Max(1, (w + gap) / (UI.S(300) + gap))); if (n == 4 && sp == 3) sp = 2; int kw = (w - (sp - 1) * gap) / sp, kh = UI.S(124); double basis = vglLaeufe[0].OverallScore;
        for (int i = 0; i < n; i++)
        {
            DbEntry e = vglLaeufe[i]; Rectangle r = new Rectangle((i % sp) * (kw + gap), y + (i / sp) * (kh + gap), kw, kh); Mal.Karte(g, r); Color c = Mal.Reihe(i); double p = basis > 0 && e.OverallScore > 0 ? e.OverallScore / basis * 100 : double.NaN; int d = UI.S(92); RectangleF b = new RectangleF(r.X + UI.S(18), r.Y + (kh - d) / 2f + UI.S(5), d, d);
            Mal.Bogen(g, b, d * 0.11f, double.IsNaN(p) ? 0 : p / 150, c, 100.0 / 150); Mal.Zeile(g, double.IsNaN(p) ? "" : Mal.Zahl(p, 0) + " %", Mal.F(12f, true), UI.Text, new Rectangle((int)b.X, (int)b.Y - UI.S(4), d, d), 0);
            int x = (int)b.Right + UI.S(16), tw = r.Right - UI.S(12) - x, h1 = Mal.Zeilenhoehe(g, Mal.F(10f, true)), h2 = Mal.Zeilenhoehe(g, Mal.F(14f, true)), h3 = Mal.Zeilenhoehe(g, Mal.F(9f, false)), ty = r.Y + (kh - h1 - h2 - 2 * h3) / 2;
            Mal.Zeile(g, e.DisplayName, Mal.F(10f, true), UI.Text, new Rectangle(x, ty, tw, h1), -1); ty += h1; string z = e.OverallScore > 0 ? Mal.Zahl(e.OverallScore, 0) : "ohne"; int zw = Mal.Text(g, z, Mal.F(14f, true), UI.Text, x, ty); Mal.Text(g, "Punkte", Mal.F(9f, false), UI.Muted, x + zw + UI.S(6), ty + h2 - h3 - UI.S(2)); ty += h2;
            Mal.Zeile(g, DbEntry.CleanCpuName(e.Cpu) + (e.Gpu.Length > 0 ? ", " + GpuKurz(e.Gpu) : ""), Mal.F(9f, false), UI.Muted, new Rectangle(x, ty, tw, h3), -1); Mal.Zeile(g, (e.IsReference ? "Referenz" : DatumKurz(e.Datum)) + (i == 0 ? ", Basis" : ""), Mal.F(9f, false), UI.Muted, new Rectangle(x, ty + h3, tw, h3), -1);
            l.Treffer(r, "Lauf " + i, e.CpuDisplay + ", " + e.Gpu + ", " + e.Ram + (e.IsReference ? "" : ". Öffnet diesen Lauf."), e.IsReference ? null : (Action)delegate { ZeigeLauf(e, ANS_UEBERSICHT); });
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
                int zy = i0.Y + i * zh; Mal.Zeile(g, VglName(i), Mal.F(9f, false), UI.Text, new Rectangle(i0.X, zy, wn - UI.S(8), zh), -1); bool da = !double.IsNaN(v[i]); if (da) Mal.Balken(g, new Rectangle(i0.X + wn, zy + (zh - UI.S(12)) / 2, i0.Width - wn - wv, UI.S(12)), v[i] / max, Mal.Reihe(i), double.NaN);
                Mal.Zeile(g, da ? Mal.Wert(v[i], ein[q]) : "nicht gemessen", Mal.F(9.5f, da), da ? UI.Text : UI.Muted, new Rectangle(i0.Right - wv, zy, wv, zh), 1); string t = VglName(i) + ": " + (da ? Mal.Wert(v[i], ein[q]) + (i > 0 && v[0] > 0 ? ", " + Mal.Abstand(v[i], v[0]) + " gegenüber " + VglName(0) : "") : "nicht gemessen"); l.Treffer(new Rectangle(i0.X, zy, i0.Width, zh), "", t, null);
            }
        }
        y += 2 * (bh + gap);

        // Weitere Messwerte: Name, Einheit, kleiner ist besser, Werte
        List<object[]> z2 = new List<object[]>();
        Action<string, string, bool, Func<DbEntry, double>> zeile = delegate(string name, string einheit, bool klein, Func<DbEntry, double> f) { double[] v = new double[n]; bool da = false; for (int i = 0; i < n; i++) { v[i] = f(vglLaeufe[i]); da |= !double.IsNaN(v[i]); } if (da) z2.Add(new object[] { name, einheit, klein, v }); };
        zeile("Prozessor, ein Kern", "Punkte", false, delegate(DbEntry e) { return WertOderNaN(e.Get("CPU|ST")); }); zeile("AES-256 verschlüsseln", "MB/s", false, delegate(DbEntry e) { return WertOderNaN(e.Get("CPU|AES")); }); zeile("Kompression", "MB/s", false, delegate(DbEntry e) { return WertOderNaN(e.Get("CPU|DEFL")); });
        zeile("Rendertest, 1-%-Low", "Bilder/s", false, delegate(DbEntry e) { return WertOderNaN(e.Get("GPU|REND1")); }); zeile("Grafikspeicher", "GB/s", false, delegate(DbEntry e) { return WertOderNaN(e.Get("GPU|VMB")); }); zeile("Arbeitsspeicher schreiben", "GB/s", false, delegate(DbEntry e) { return WertOderNaN(e.Get("RAM|Schreiben")); });
        zeile("Latenz, weniger ist besser", "ns", true, delegate(DbEntry e) { return WertOderNaN(e.Get("RAM|Latenz")); }); zeile("Laufwerk, Lesen am Stück", "MB/s", false, delegate(DbEntry e) { return BestesLaufwerk(e, "SR"); }); zeile("Laufwerk, Schreiben am Stück", "MB/s", false, delegate(DbEntry e) { return BestesLaufwerk(e, "SW"); });
        zeile("Höchste Temperatur Prozessor im Lasttest", "°C", true, delegate(DbEntry e) { return e.FeldZahl("Sensoren.Last.CpuTempMax"); }); zeile("Höchste Temperatur Grafik im Lasttest", "°C", true, delegate(DbEntry e) { return e.FeldZahl("Sensoren.Last.GpuTempMax"); });
        if (z2.Count == 0) return y - gap;
        int th = UI.S(40); Rectangle k = new Rectangle(0, y, w, UI.S(48) + UI.S(32) + z2.Count * th + UI.S(10)); Rectangle t0 = Mal.KarteMitTitel(g, k, "Weitere Messwerte", "grün: bester Wert"); int w0 = Math.Min(UI.S(290), t0.Width * 28 / 100), ws = (t0.Width - w0) / n, ty0 = t0.Y;
        Mal.Zeile(g, "Messgröße", Mal.F(9f, true), UI.Muted, new Rectangle(t0.X, ty0, w0, UI.S(28)), -1); for (int i = 0; i < n; i++) { Rectangle r = new Rectangle(t0.X + w0 + i * ws + UI.S(16), ty0, ws - UI.S(16), UI.S(28)); string nm = VglName(i); int nw = Math.Min(r.Width - UI.S(14), Mal.Breite(g, nm, Mal.F(9f, true)) + 2); Mal.Flaeche(g, new Rectangle(r.Right - nw - UI.S(14), r.Y + UI.S(10), UI.S(8), UI.S(8)), Mal.Reihe(i), 2); Mal.Zeile(g, nm, Mal.F(9f, true), UI.Muted, new Rectangle(r.Right - nw, r.Y, nw, r.Height), 1); } ty0 += UI.S(28);
        foreach (object[] o in z2)
        {
            using (Pen p = new Pen(UI.Line)) g.DrawLine(p, t0.X, ty0, t0.Right, ty0); Mal.Zeile(g, (string)o[0], Mal.F(9.5f, false), UI.Text, new Rectangle(t0.X, ty0, w0, th), -1); double[] v = (double[])o[3]; bool klein = (bool)o[2]; double best = double.NaN; int da = 0; foreach (double x in v) if (!double.IsNaN(x)) { da++; if (double.IsNaN(best) || (klein ? x < best : x > best)) best = x; }
            for (int i = 0; i < n; i++) { bool fehlt = double.IsNaN(v[i]), an = !fehlt && da > 1 && v[i] == best; Rectangle r = new Rectangle(t0.X + w0 + i * ws, ty0, ws, th); string t = fehlt ? "n/v" : Mal.Wert(v[i], (string)o[1]); if (an) { Size m = Mal.PilleMass(g, t); Mal.Pille(g, t, "ok", r.Right - m.Width, ty0 + (th - m.Height) / 2); } else Mal.Zeile(g, t, Mal.F(9.5f, false), fehlt ? UI.Muted : UI.Text, r, 1); }
            ty0 += th;
        }
        return y + k.Height;
    }
}
