// Ergebnisseite, Ansicht Verlauf (Teilklasse DiagGui)
public partial class DiagGui
{
    // Windows-Build, BIOS und Grafiktreiber je Lauf: aus der Datenbank (ab v4.18), sonst aus dem Bericht. Der Bericht wird je
    // Lauf nur einmal gelesen.
    Dictionary<string, string[]> laufStand = new Dictionary<string, string[]>();
    string[] LaufStand(DbEntry e)
    {
        string[] r; if (laufStand.TryGetValue(e.Path, out r)) return r;
        r = new string[] { e.FeldText("Hardware.WinBuild"), e.FeldText("Hardware.BiosVersion"), "" };
        string o = EintragOrdner(e); if (o.Length > 0) { string[] k = LaufBericht.Kurzdaten(o); if (r[0].Length == 0) r[0] = k[0]; if (r[1].Length == 0) r[1] = k[1]; r[2] = k[2]; }
        if (r[0].Length == 0) { System.Text.RegularExpressions.Match m = Finde(e.FeldText("Hardware.Betriebssystem"), @"Build (\d+)"); if (m.Success) r[0] = m.Groups[1].Value; }
        r[0] = r[0].Split('.')[0];
        laufStand[e.Path] = r; return r;
    }

    // Was sich am Gerät gegenüber dem Lauf davor geändert hat: [Kurztext für die Marke, Text für die Liste]
    List<string[]> LaufAenderungen(DbEntry alt, DbEntry neu)
    {
        List<string[]> r = new List<string[]>(); if (alt == null) return r; string[] a = LaufStand(alt), b = LaufStand(neu);
        Action<string, string, string> pruefe = delegate(string name, string x, string y) { if (x.Length > 0 && y.Length > 0 && x != y) r.Add(new string[] { name + " " + y, name + " " + x + " auf " + y }); };
        pruefe("Windows-Build", a[0], b[0]); pruefe("BIOS", a[1], b[1]); pruefe("Grafiktreiber", a[2], b[2]);
        pruefe("Prozessor", DbEntry.CleanCpuName(alt.Cpu), DbEntry.CleanCpuName(neu.Cpu)); pruefe("Grafik", GpuKurz(alt.Gpu), GpuKurz(neu.Gpu)); pruefe("Speicher", alt.Ram, neu.Ram);
        return r;
    }

    int MaleVerlauf(Leinwand l, Graphics g, int w)
    {
        int gap = UI.S(14), y = 0; List<DbEntry> alle = erg.Laeufe, bench = new List<DbEntry>(); foreach (DbEntry e in alle) if (e.OverallScore > 0 && DatumVon(e.Datum) != DateTime.MinValue) bench.Add(e);
        if (alle.Count == 0) { Rectangle k = new Rectangle(0, 0, w, UI.S(110)); Diagramm.Leer(g, Mal.KarteMitTitel(g, k, "Verlauf", ""), "Diese Prüfung steht nicht in der Datenbank, deshalb gibt es keinen Verlauf."); return k.Bottom; }
        if (bench.Count >= 2) { y += MalePunkteVerlauf(l, g, new Rectangle(0, y, w, UI.S(352)), bench) + gap; y += MaleKleineVerlaeufe(l, g, y, w, gap, bench) + gap; y += MaleLastVerlaeufe(l, g, y, w, gap, alle); }
        else
        {
            Rectangle k = new Rectangle(0, y, w, UI.S(100)); Diagramm.Leer(g, Mal.KarteMitTitel(g, k, "Punkte gesamt", ""), bench.Count == 1 ? "Bisher gibt es eine Prüfung mit Benchmark. Ab der zweiten zeigt diese Ansicht den Verlauf der Punktzahl." : "Es gibt noch keine Prüfung dieses Geräts mit Benchmark.");
            y += k.Height + gap;
        }
        return y + MaleLaufliste(l, g, y, w, alle);
    }

    int MalePunkteVerlauf(Leinwand l, Graphics g, Rectangle r, List<DbEntry> b)
    {
        DateTime t0 = DatumVon(b[0].Datum), t1 = DatumVon(b[b.Count - 1].Datum); int tage = (int)Math.Round((t1.Date - t0.Date).TotalDays);
        Rectangle i = Mal.KarteMitTitel(g, r, "Punkte gesamt", String.Format("{0} Prüfungen {1}, Marken zeigen Änderungen am PC", b.Count, tage == 0 ? "an einem Tag" : tage == 1 ? "in 1 Tag" : "in " + Mal.Zahl(tage, 0) + " Tagen"));
        double lo = double.MaxValue, hi = 0; foreach (DbEntry e in b) { lo = Math.Min(lo, e.OverallScore); hi = Math.Max(hi, e.OverallScore); }
        double st = Mal.Schritt(Math.Max(hi - lo, hi * 0.06) / 3), y0 = Math.Max(0, Math.Floor((lo - st * 0.6) / st) * st), y1 = Math.Ceiling(hi / st) * st; if (y1 - hi < st * 0.3) y1 += st / 2;
        Font f = Mal.F(9f, false), fb = Mal.F(11f, true); int fh = Mal.Zeilenhoehe(g, f), bh = Mal.Zeilenhoehe(g, fb), links = Mal.Breite(g, Mal.Zahl(y1, 0), f) + UI.S(12); Rectangle p = new Rectangle(i.X + links, i.Y + bh, i.Width - links, i.Height - bh - fh - UI.S(8));
        using (Pen n = new Pen(UI.Mix(UI.Panel, UI.Text, 0.10), 1f)) for (double v = y0; v <= y1 + 1e-6; v += st) { int gy = (int)(p.Bottom - (v - y0) / (y1 - y0) * p.Height); g.DrawLine(n, p.X, gy, p.Right, gy); Mal.Zeile(g, Mal.Zahl(v, 0), f, UI.Muted, new Rectangle(i.X, gy - fh / 2, links - UI.S(10), fh), 1); }
        // Zeitachse maßstäblich; Läufe kurz nacheinander rücken so weit auseinander, dass jeder Punkt erreichbar bleibt
        int rand = UI.S(34), bw = p.Width - 2 * rand; double ganz = Math.Max(1.0 / 1440, (t1 - t0).TotalDays); double mind = Math.Min(UI.S(16), bw / (double)Math.Max(1, b.Count - 1)); double[] x = new double[b.Count];
        for (int k = 0; k < b.Count; k++) { x[k] = p.X + rand + (DatumVon(b[k].Datum) - t0).TotalDays / ganz * bw; if (k > 0 && x[k] < x[k - 1] + mind) x[k] = x[k - 1] + mind; }
        double ende = p.X + rand + bw; if (x[b.Count - 1] > ende) x[b.Count - 1] = ende; for (int k = b.Count - 2; k >= 0; k--) if (x[k] > x[k + 1] - mind) x[k] = x[k + 1] - mind;
        List<double> xs = new List<double>(), ys = new List<double>(); for (int k = 0; k < b.Count; k++) { xs.Add(x[k]); ys.Add(b[k].OverallScore); }
        Diagramm.Linie(g, p, xs, ys, p.X, p.Right, y0, y1, UI.Accent, UI.SF(2.5f), 100);
        // Marken der Änderungen unten im Diagramm, höchstens zwei Zeilen; was nicht passt, steht in der Liste
        List<Rectangle> belegt = new List<Rectangle>(); int[] frei = new int[] { int.MinValue, int.MinValue }; Color mf = Mal.Reihe(2);
        for (int k = 1; k < b.Count; k++)
        {
            List<string[]> a = LaufAenderungen(b[k - 1], b[k]); if (a.Count == 0) continue;
            string t = a[0][0] + (a.Count > 1 ? " und " + (a.Count - 1) + " mehr" : ""); int tw = Mal.Breite(g, t, f) + UI.S(18), px = Math.Max(p.X, Math.Min(p.Right - tw, (int)x[k] - tw / 2)), zeile = px > frei[0] + UI.S(4) ? 0 : px > frei[1] + UI.S(4) ? 1 : -1; if (zeile < 0) continue;
            frei[zeile] = px + tw; int py = p.Bottom - UI.S(26) - zeile * UI.S(28); float yk = (float)(p.Bottom - (b[k].OverallScore - y0) / (y1 - y0) * p.Height);
            using (Pen n = new Pen(mf, UI.SF(1.2f))) { n.DashPattern = new float[] { 3f, 3f }; if (yk < py) { g.DrawLine(n, (float)x[k], yk, (float)x[k], py); belegt.Add(new Rectangle((int)x[k] - 1, (int)yk, 3, py - (int)yk)); } }
            Rectangle m = new Rectangle(px, py, tw, UI.S(22)); Mal.Flaeche(g, m, mf, 20); Mal.Zeile(g, t, f, Diagramm.AufFarbe(mf), m, 0);
            StringBuilder s = new StringBuilder("Geändert seit der Prüfung davor: "); for (int q = 0; q < a.Count; q++) s.Append(q > 0 ? ", " : "").Append(a[q][1]); l.Treffer(m, "", s.ToString() + ".", null);
        }
        // Beschriftung: erst der gezeigte Lauf, dann von rechts nach links; überlappende entfallen
        List<int> folge = new List<int>(); int gez = -1; for (int k = 0; k < b.Count; k++) if (erg.Eintrag != null && b[k].Path == erg.Eintrag.Path) gez = k; if (gez >= 0) folge.Add(gez); for (int k = b.Count - 1; k >= 0; k--) if (k != gez) folge.Add(k);
        List<Rectangle> belegtD = new List<Rectangle>();
        foreach (int k in folge)
        {
            DbEntry e = b[k]; float yk = (float)(p.Bottom - (e.OverallScore - y0) / (y1 - y0) * p.Height); bool an = k == gez;
            string t = Mal.Zahl(e.OverallScore, 0); int tw = Mal.Breite(g, t, fb); bool platz = false;
            for (int lage = 0; lage < 2 && !platz; lage++)
            {
                // über dem Punkt, sonst darunter; nie auf der Linie oder einer anderen Zahl
                Rectangle tr = new Rectangle((int)x[k] - tw / 2, lage == 0 ? (int)yk - bh - UI.S(10) : (int)yk + UI.S(10), tw, bh); if (tr.Right > i.Right) tr.X = i.Right - tw; if (tr.Bottom > p.Bottom - UI.S(28)) continue;
                platz = true; Rectangle tg = Rectangle.Inflate(tr, UI.S(4), 0); foreach (Rectangle q in belegt) if (q.IntersectsWith(tg)) platz = false;
                for (int q = 1; q < b.Count && platz; q++) for (int s = 0; s <= 40 && platz; s++) { double xl = x[q - 1] + (x[q] - x[q - 1]) * s / 40, wl = b[q - 1].OverallScore + (b[q].OverallScore - b[q - 1].OverallScore) * s / 40.0; if (tg.Contains((int)xl, (int)(p.Bottom - (wl - y0) / (y1 - y0) * p.Height))) platz = false; }
                if (platz) { Mal.Text(g, t, fb, UI.Text, tr.X, tr.Y); belegt.Add(tr); }
            }
            string d = TagInReihe(b, k); int dw = Mal.Breite(g, d, f); Rectangle dr = new Rectangle(Math.Min(i.Right - dw, (int)x[k] - dw / 2), p.Bottom + UI.S(6), dw, fh); platz = true; foreach (Rectangle q in belegtD) if (q.IntersectsWith(Rectangle.Inflate(dr, UI.S(8), 0))) platz = false; if (platz) { Mal.Text(g, d, f, an ? UI.Text : UI.Muted, dr.X, dr.Y); belegtD.Add(dr); }
        }
        for (int k = 0; k < b.Count; k++)
        {
            DbEntry e = b[k]; float yk = (float)(p.Bottom - (e.OverallScore - y0) / (y1 - y0) * p.Height); bool an = k == gez; Mal.Punkt(g, (float)x[k], yk, UI.SF(an ? 7f : 5f), UI.Accent, UI.Panel); if (an) Mal.Punkt(g, (float)x[k], yk, UI.SF(3f), UI.Panel, Color.Empty);
            Leinwand.Feld fe = l.Treffer(new Rectangle((int)x[k] - UI.S(9), (int)yk - UI.S(9), UI.S(18), UI.S(18)), "Punkt " + k, "Prüfung vom " + DatumKurz(e.Datum) + ": " + Mal.Zahl(e.OverallScore, 0) + " Punkte" + (an ? ", wird gezeigt." : ". Öffnet diese Prüfung."), an ? null : (Action)delegate { ZeigeLauf(e, ANS_VERLAUF); }); fe.Radius = 20;
        }
        return r.Height;
    }

    int MaleKleineVerlaeufe(Leinwand l, Graphics g, int y, int w, int gap, List<DbEntry> b)
    {
        int kw = (w - 3 * gap) / 4, kh = UI.S(156); DateTime t0 = DatumVon(b[0].Datum);
        for (int n = 0; n < 4; n++)
        {
            string s = resGruppen[n]; Rectangle r = new Rectangle(n * (kw + gap), y, n == 3 ? w - 3 * (kw + gap) : kw, kh); Mal.Karte(g, r); Color c = Mal.Komponente(s);
            List<double> xs = new List<double>(), ys = new List<double>(); string erstes = ""; double erster = double.NaN, letzter = double.NaN;
            foreach (DbEntry e in b) { double v = HauptwertVon(e, s); if (double.IsNaN(v)) continue; if (double.IsNaN(erster)) { erster = v; erstes = TagInReihe(b, b.IndexOf(e)); } letzter = v; xs.Add((DatumVon(e.Datum) - t0).TotalDays); ys.Add(v); }
            int x = r.X + UI.S(16), bw = r.Width - UI.S(32), h1 = Mal.Zeilenhoehe(g, Mal.F(10f, true)), ty = r.Y + UI.S(14); string z = double.IsNaN(letzter) ? "" : Mal.Wert(letzter, RangEinheit(s)); int zw = Mal.Breite(g, z, Mal.F(10f, true)) + UI.S(2);
            Mal.Symbol(g, Mal.KomponenteSymbol(s), 10f, c, new Rectangle(x, ty, UI.S(16), h1)); Mal.Zeile(g, GruppenNameFuer(g, s, Mal.F(9.5f, true), bw - UI.S(26) - zw), Mal.F(9.5f, true), UI.Text, new Rectangle(x + UI.S(22), ty, bw - UI.S(26) - zw, h1), -1); Mal.Zeile(g, z, Mal.F(10f, true), UI.Text, new Rectangle(r.Right - UI.S(16) - zw, ty, zw, h1), 1);
            if (xs.Count > 0) Diagramm.Mini(g, new Rectangle(x, ty + h1 + UI.S(8), bw, UI.S(66)), xs, ys, c, double.NaN);
            string t = xs.Count == 0 ? "nicht gemessen" : xs.Count == 1 ? "ein Messwert" : Mal.Abstand(letzter, erster) == "0,0 %" ? "unverändert seit " + erstes : Mal.Abstand(letzter, erster) + " seit " + erstes;
            Mal.Zeile(g, t, Mal.F(9f, false), UI.Muted, new Rectangle(x, r.Bottom - UI.S(32), bw, UI.S(20)), -1);
            l.Treffer(r, "Verlauf " + s, GruppenName(s) + ": " + (s == "CPU" ? "Punkte mit allen Kernen" : s == "GPU" ? "Bilder je Sekunde im Rendertest" : s == "RAM" ? "Lesen in GB/s" : "Lesen am Stück, schnellstes Laufwerk") + " in allen Prüfungen. Öffnet die Messwerte.", xs.Count > 0 ? (Action)delegate { ergKomponente = s; ergReiter.Waehle(ANS_MESSWERTE); } : null);
        }
        return kh;
    }

    // Temperatur und Verbrauch über die Läufe (ab v4.20), sobald zwei Läufe den Wert tragen. Weniger ist hier besser.
    int MaleLastVerlaeufe(Leinwand l, Graphics g, int y, int w, int gap, List<DbEntry> b)
    {
        string[] n = new string[] { "Prozessor im Lasttest", "Grafik im Lasttest", "Verbrauch unter Last" }, e = new string[] { "°C", "°C", "W" }; Func<DbEntry, double>[] f = new Func<DbEntry, double>[] { delegate(DbEntry q) { return q.FeldZahl("Sensoren.Last.CpuTempMax"); }, delegate(DbEntry q) { return q.FeldZahl("Sensoren.Last.GpuTempMax"); }, delegate(DbEntry q) { VerbrauchStufe s = Verbrauch.Aus(q).Voll; return s.Da ? s.AC : double.NaN; } }; List<object[]> k = new List<object[]>();
        for (int i = 0; i < 3; i++) { List<double> xs = new List<double>(), ys = new List<double>(); DbEntry erster = null; foreach (DbEntry q in b) { double v = f[i](q); if (!(v > 0) || DatumVon(q.Datum) == DateTime.MinValue) continue; if (erster == null) erster = q; xs.Add((DatumVon(q.Datum) - DatumVon(erster.Datum)).TotalDays); ys.Add(v); } if (xs.Count >= 2) k.Add(new object[] { i, xs, ys, erster }); }
        if (k.Count == 0) return 0; int kw = (w - (k.Count - 1) * gap) / k.Count, kh = UI.S(148);
        for (int q = 0; q < k.Count; q++)
        {
            int i = (int)k[q][0]; List<double> xs = (List<double>)k[q][1], ys = (List<double>)k[q][2]; Rectangle r = new Rectangle(q * (kw + gap), y, q == k.Count - 1 ? w - q * (kw + gap) : kw, kh); Mal.Karte(g, r); Color c = i == 0 ? Mal.Komponente("CPU") : i == 1 ? Mal.Komponente("GPU") : UI.Accent; double a = ys[0], z = ys[ys.Count - 1];
            int x = r.X + UI.S(16), bw = r.Width - UI.S(32), h1 = Mal.Zeilenhoehe(g, Mal.F(10f, true)), ty = r.Y + UI.S(14); string t = (i == 2 ? "~" : "") + Mal.Zahl(z, 0) + " " + e[i]; int zw = Mal.Breite(g, t, Mal.F(10f, true)) + UI.S(2); Mal.Symbol(g, i == 2 ? UI.IcoBlitz : UI.IcoFlame, 10f, c, new Rectangle(x, ty, UI.S(16), h1));
            Mal.Zeile(g, n[i], Mal.F(9.5f, true), UI.Text, new Rectangle(x + UI.S(22), ty, bw - UI.S(26) - zw, h1), -1); Mal.Zeile(g, t, Mal.F(10f, true), UI.Text, new Rectangle(r.Right - UI.S(16) - zw, ty, zw, h1), 1); Diagramm.Mini(g, new Rectangle(x, ty + h1 + UI.S(8), bw, UI.S(58)), xs, ys, c, double.NaN);
            double d = Math.Round(z - a); Mal.Zeile(g, (d == 0 ? "unverändert" : (d > 0 ? "+" : "\u2212") + Mal.Zahl(Math.Abs(d), 0) + " " + e[i]) + " seit " + DatumKurz(((DbEntry)k[q][3]).Datum).Split(' ')[0] + (i == 2 ? ", geschätzt" : ""), Mal.F(9f, false), UI.Muted, new Rectangle(x, r.Bottom - UI.S(32), bw, UI.S(20)), -1); l.Treffer(r, "", n[i] + (i == 2 ? ", geschätzt an der Steckdose" : ", höchste Temperatur") + ", in allen Prüfungen mit diesem Wert.", null);
        }
        return kh + gap;
    }

    int MaleLaufliste(Leinwand l, Graphics g, int y, int w, List<DbEntry> alle)
    {
        const int MAX = 40; int n = Math.Min(MAX, alle.Count), zh = UI.S(42), p = UI.S(18), hk = UI.S(36); Rectangle r = new Rectangle(0, y, w, hk + n * zh + UI.S(12) + (alle.Count > MAX ? UI.S(26) : 0)); Mal.Karte(g, r);
        int b = w - 2 * p, wD = UI.S(130), wP = UI.S(76), wA = UI.S(80), wB = UI.S(120), wO = UI.S(80), x0 = r.X + p, xP = x0 + wD, xA = xP + wP, xB = xA + wA + UI.S(18), xG = xB + wB, wG = b - wD - wP - wA - UI.S(18) - wB - wO; Font f = Mal.F(9f, true); int ky = y + UI.S(4);
        Mal.Zeile(g, "Prüfung", f, UI.Muted, new Rectangle(x0, ky, wD, hk - UI.S(4)), -1); Mal.Zeile(g, "Punkte", f, UI.Muted, new Rectangle(xP, ky, wP, hk - UI.S(4)), 1); Mal.Zeile(g, "Abstand", f, UI.Muted, new Rectangle(xA, ky, wA, hk - UI.S(4)), 1); Mal.Zeile(g, "Befunde", f, UI.Muted, new Rectangle(xB, ky, wB, hk - UI.S(4)), -1); Mal.Zeile(g, "Geändert seit der Prüfung davor", f, UI.Muted, new Rectangle(xG, ky, wG, hk - UI.S(4)), -1);
        int zy = y + hk;
        for (int k = alle.Count - 1; k >= alle.Count - n; k--)
        {
            DbEntry e = alle[k], vorB = null; for (int q = k - 1; q >= 0 && vorB == null; q--) if (alle[q].OverallScore > 0) vorB = alle[q]; bool an = erg.Eintrag != null && e.Path == erg.Eintrag.Path; Rectangle z = new Rectangle(r.X + UI.S(8), zy, w - UI.S(16), zh);
            if (an) Mal.Flaeche(g, new Rectangle(z.X, z.Y + 1, z.Width, z.Height - 1), UI.AccentSoft, 6); using (Pen pn = new Pen(UI.Line)) g.DrawLine(pn, x0, zy, r.Right - p, zy);
            Mal.Zeile(g, DatumKurz(e.Datum), Mal.F(9.5f, true), UI.Text, new Rectangle(x0, zy, wD, zh), -1);
            if (e.OverallScore > 0) Mal.Zeile(g, Mal.Zahl(e.OverallScore, 0), Mal.F(9.5f, true), UI.Text, new Rectangle(xP, zy, wP, zh), 1);
            if (e.OverallScore > 0 && vorB != null) Mal.Zeile(g, Mal.Abstand(e.OverallScore, vorB.OverallScore), Mal.F(9.5f, false), UI.Muted, new Rectangle(xA, zy, wA, zh), 1);
            string bt = "", bs = ""; if (e.NK > 0) { bt = e.NK + " kritisch"; bs = "crit"; } else if (e.NW > 0) { bt = e.NW == 1 ? "1 Warnung" : e.NW + " Warnungen"; bs = "warn"; } else if (e.NK == 0) { bt = "keine"; bs = "ok"; }
            if (bt.Length > 0) { Size m = Mal.PilleMass(g, bt); Mal.Pille(g, bt, bs, xB, zy + (zh - m.Height) / 2); }
            List<string[]> a = k > 0 ? LaufAenderungen(alle[k - 1], e) : new List<string[]>(); string gt = ""; foreach (string[] q in a) gt += (gt.Length > 0 ? ", " : "") + q[1]; if (gt.Length == 0) gt = k == 0 ? "erste Prüfung" : "keine Änderung erfasst";
            Mal.Zeile(g, gt, Mal.F(9.5f, false), a.Count > 0 ? UI.Text : UI.Muted, new Rectangle(xG, zy, wG, zh), -1);
            Mal.Zeile(g, an ? "gezeigt" : "Öffnen", Mal.F(9.5f, false), an ? UI.Muted : UI.Accent, new Rectangle(r.Right - p - wO, zy, wO, zh), 1);
            l.Treffer(z, "Prüfung " + k, ModuleKurz(e.Module) + ". " + gt + "." + (an ? "" : " Öffnet diese Prüfung."), an ? null : (Action)delegate { ZeigeLauf(e, ANS_UEBERSICHT); }); zy += zh;
        }
        if (alle.Count > MAX) Mal.Zeile(g, String.Format("und {0} ältere, siehe Geräteliste", alle.Count - MAX), Mal.F(9f, false), UI.Muted, new Rectangle(x0, zy, b, UI.S(26)), -1);
        return r.Height;
    }
}
