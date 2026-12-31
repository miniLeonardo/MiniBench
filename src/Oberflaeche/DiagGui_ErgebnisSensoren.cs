// Ergebnisseite, Ansicht Sensoren (Teilklasse DiagGui)
public partial class DiagGui
{
    static void Reihe(List<KurvenReihe> r, BerichtVerlauf v, string spalte, string name, string einheit, string gruppe) { if (v.Hat(spalte)) r.Add(new KurvenReihe(name, einheit, Mal.Komponente(gruppe), v.Reihe(spalte))); }

    // Grafik: Werte der Grafikkarte; gibt es keine, die der Prozessorgrafik
    static string GpuSpalte(BerichtVerlauf v, string art) { return v.Hat("Gpu" + art) ? "Gpu" + art : "IGpu" + art; }

    static List<KurvenReihe> TempReihen(BerichtVerlauf v)
    {
        List<KurvenReihe> r = new List<KurvenReihe>();
        // Ohne CPU-Sensor bleibt die Thermalzone des Mainboards. Sie steht auf vielen PCs fest und heißt deshalb auch so.
        if (v.Hat("CpuTemp")) Reihe(r, v, "CpuTemp", "Prozessor", "°C", "CPU"); else Reihe(r, v, "Temp", "Thermalzone", "°C", "");
        Reihe(r, v, GpuSpalte(v, "Temp"), "Grafik", "°C", "GPU");
        return r;
    }

    // Temperaturgrenze des Prozessors laut Lasttest, NaN = unbekannt
    double CpuGrenze()
    {
        if (!erg.Bericht.VerlaufLasttest.Hat("CpuTemp")) return double.NaN;
        double t = erg.Eintrag != null ? erg.Eintrag.FeldZahl("Sensoren.Last.TjMax") : double.NaN; if (t > 0) return t;
        BerichtAbschnitt a = erg.Bericht.Abschnitt("Lasttest"); System.Text.RegularExpressions.Match m = Finde(a != null ? a.Rohtext : "", @"Temperatur \(Sensoren\): max [\d,]+ °C, Grenze (\d+) °C");
        return m.Success ? double.Parse(m.Groups[1].Value, CultureInfo.InvariantCulture) : double.NaN;
    }
    bool CpuGrenzeAngenommen() { BerichtAbschnitt a = erg.Bericht.Abschnitt("Lasttest"); return a != null && a.Rohtext.IndexOf("(Annahme", StringComparison.Ordinal) >= 0; }

    int MaleSensoren(Leinwand l, Graphics g, int w)
    {
        int gap = UI.S(14), y = 0; BerichtVerlauf vb = erg.Bericht.VerlaufBenchmark, vl = erg.Bericht.VerlaufLasttest; bool hb = vb.Anzahl > 1, hl = vl.Anzahl > 1;
        if (!hb && !hl)
        {
            Rectangle k = new Rectangle(0, 0, w, UI.S(120)); bool hatte = erg.Eintrag != null && (erg.Eintrag.Module.IndexOf("Benchmark", StringComparison.Ordinal) >= 0 || erg.Eintrag.Module.IndexOf("Lasttest", StringComparison.Ordinal) >= 0);
            Diagramm.Leer(g, Mal.KarteMitTitel(g, k, "Sensoren", ""), hatte ? "Zu diesem Lauf fehlen die Sensorkurven: Der Anhang (Anhang.zip) liegt nicht im Berichtsordner, oder der Lauf stammt aus einer Version, die sie noch nicht gespeichert hat." : "Dieser Lauf enthält weder Benchmark noch Lasttest. Sensorkurven entstehen nur während dieser beiden Module."); return k.Bottom;
        }
        bool last = hl && (ergSensorLast || !hb); BerichtVerlauf v = last ? vl : vb;
        y += MaleSensorKacheln(l, g, w, gap, v, last) + gap;

        // Umschalter
        int x = 0; Rectangle kn = new Rectangle(0, y, 0, UI.S(34));
        if (hb) { kn = Diagramm.Wahl(l, g, "Benchmark", !last, x, y, "Benchmark", "Kurven während des Benchmarks.", delegate { ergSensorLast = false; OrdneErgebnis(true); }); x = kn.Right + UI.S(8); }
        if (hl) kn = Diagramm.Wahl(l, g, "Lasttest", last, x, y, "Lasttest", "Kurven während des Lasttests.", delegate { ergSensorLast = true; OrdneErgebnis(true); });
        Mal.Zeile(g, "Maus über eine Kurve zeigt den Zeitpunkt in allen Diagrammen", Mal.F(9f, false), UI.Muted, new Rectangle(kn.Right + UI.S(12), y, w - kn.Right - UI.S(12), kn.Height), 1);
        y += kn.Height + gap;

        Func<int, string> kopf = delegate(int i) { string t = Mal.Dauer((int)Math.Round(v.T[i])); return i < v.Teil.Count && v.Teil[i].Length > 0 ? t + ", " + v.Teil[i] : t; };
        List<KurvenReihe> temp = TempReihen(v); if (v.Hat("DiskTemp")) Reihe(temp, v, "DiskTemp", "Laufwerk", "°C", "Laufwerke");
        if (temp.Count > 0)
        {
            Rectangle k = new Rectangle(0, y, w, UI.S(320)); Rectangle i = Mal.KarteMitTitel(g, k, "Temperatur", ""); Diagramm.Legende(g, temp, i.X + UI.S(110), i.Right, k.Y + UI.S(16));
            double gr = last ? CpuGrenze() : double.NaN; string gt = double.IsNaN(gr) ? "" : (CpuGrenzeAngenommen() ? "gestrichelt: angenommene Grenze des Prozessors, " : "gestrichelt: Grenze des Prozessors, ") + Mal.Zahl(gr, 0) + " °C";
            Diagramm.Kurve(l, g, i, v.T, temp, gr, gt, false, true, kopf);
            if (!last) MalePhasen(g, l.Kurven[l.Kurven.Count - 1], v);
            y += k.Height + gap;
        }
        // Weitere Kurven paarweise; was nicht gemessen wurde, fehlt
        List<object[]> weitere = new List<object[]>(); List<KurvenReihe> r;
        r = new List<KurvenReihe>(); Reihe(r, v, "MHz", "Prozessor", "MHz", "CPU"); Reihe(r, v, GpuSpalte(v, "MHz"), "Grafik", "MHz", "GPU"); if (r.Count > 0) weitere.Add(new object[] { "Takt", r });
        r = new List<KurvenReihe>(); Reihe(r, v, "CpuW", "Prozessor", "W", "CPU"); Reihe(r, v, GpuSpalte(v, "W"), "Grafik", "W", "GPU"); if (r.Count > 0) weitere.Add(new object[] { "Leistung", r });
        r = new List<KurvenReihe>(); Reihe(r, v, "Last", "Prozessor", "%", "CPU"); Reihe(r, v, GpuSpalte(v, "Load"), "Grafik", "%", "GPU"); if (r.Count > 0) weitere.Add(new object[] { "Auslastung", r });
        r = new List<KurvenReihe>(); Reihe(r, v, "Fps", "Rendertest", "Bilder/s", "GPU"); if (r.Count > 0) weitere.Add(new object[] { "Bilder je Sekunde", r });
        r = new List<KurvenReihe>(); Reihe(r, v, "Fan", "Schnellster Lüfter", "U/min", "RAM"); if (r.Count > 0) weitere.Add(new object[] { "Lüfter", r });
        r = new List<KurvenReihe>(); Reihe(r, v, "DiskMBs", "Lasttest", "MB/s", "Laufwerke"); if (r.Count > 0) weitere.Add(new object[] { "Datenträger", r });
        for (int n = 0; n < weitere.Count; n++)
        {
            bool allein = n % 2 == 0 && n == weitere.Count - 1; int kw = allein ? w : (w - gap) / 2; Rectangle k = new Rectangle(n % 2 == 0 ? 0 : w - kw, y, kw, UI.S(208)); List<KurvenReihe> re = (List<KurvenReihe>)weitere[n][1]; string t = (string)weitere[n][0];
            Rectangle i = Mal.KarteMitTitel(g, k, t, ""); Diagramm.Legende(g, re, i.X + Mal.Breite(g, t, Mal.F(11f, true)) + UI.S(14), i.Right, k.Y + UI.S(16)); Diagramm.Kurve(l, g, i, v.T, re, double.NaN, "", true, true, kopf);
            if (n % 2 == 1 || allein) y += k.Height + gap;
        }
        if (temp.Count == 0 && weitere.Count == 0) { Rectangle k = new Rectangle(0, y, w, UI.S(100)); Diagramm.Leer(g, Mal.KarteMitTitel(g, k, "Keine Werte", ""), "Die Sensoren haben in diesem Lauf keine Werte geliefert."); y += k.Height + gap; }
        y += last ? MaleLastErgebnis(l, g, y, w, gap) : MaleSensorTabelle(l, g, y, w, gap, v);
        // Quelle der Werte
        string q = erg.Eintrag != null ? erg.Eintrag.FeldText(last ? "Sensoren.Last.Quelle" : "Sensoren.Benchmark.Quelle") : ""; if (q.Length > 0) y += Mal.Absatz(g, q, Mal.F(9f, false), UI.Muted, UI.S(4), y, w - UI.S(8), 0) + UI.S(8); else y -= gap;
        return y;
    }

    // Höchst- und Mittelwerte je Teil des Benchmarks (ab v4.20); Spalten ohne einen Messwert entfallen
    int MaleSensorTabelle(Leinwand l, Graphics g, int y, int w, int gap, BerichtVerlauf v)
    {
        string gt = GpuSpalte(v, "Temp"), gm = GpuSpalte(v, "MHz"), gw = GpuSpalte(v, "W"); string[][] alle = new string[][] { new string[] { "MHz", "Takt Ø", "MHz", "m" }, new string[] { "CpuTemp", "Prozessor max.", "°C", "" }, new string[] { "CpuW", "Leistung max.", "W", "" }, new string[] { gt, "Grafik max.", "°C", "" }, new string[] { gm, "Grafiktakt Ø", "MHz", "m" }, new string[] { gw, "Leistung max.", "W", "" }, new string[] { "Fan", "Lüfter max.", "U/min", "" }, new string[] { "DiskTemp", "Laufwerk max.", "°C", "" } };
        List<string[]> sp = new List<string[]>(); foreach (string[] s in alle) if (v.Hat(s[0])) sp.Add(s); List<string> teile = new List<string>(); foreach (string t in v.Teil) if (t.Length > 0 && !teile.Contains(t)) teile.Add(t); if (sp.Count == 0 || teile.Count == 0) return 0;
        int zh = UI.S(34); Rectangle k = new Rectangle(0, y, w, UI.S(50) + UI.S(28) + teile.Count * zh + UI.S(10)); Rectangle i = Mal.KarteMitTitel(g, k, "Werte je Abschnitt", ""); int wn = Math.Min(UI.S(170), i.Width * 20 / 100), wd = UI.S(56), ws = (i.Width - wn - wd) / sp.Count, zy = i.Y - UI.S(4); Font fk = Mal.F(9f, true);
        Mal.Zeile(g, "Abschnitt", fk, UI.Muted, new Rectangle(i.X, zy, wn, UI.S(28)), -1); Mal.Zeile(g, "Dauer", fk, UI.Muted, new Rectangle(i.X + wn, zy, wd, UI.S(28)), 1); for (int s = 0; s < sp.Count; s++) Mal.Zeile(g, sp[s][1], fk, UI.Muted, new Rectangle(i.X + wn + wd + s * ws, zy, ws, UI.S(28)), 1); zy += UI.S(28);
        foreach (string t in teile)
        {
            double von = double.NaN, bis = double.NaN; for (int n = 0; n < v.Anzahl; n++) if (v.Teil[n] == t) { if (double.IsNaN(von)) von = v.T[n]; bis = v.T[n]; }
            using (Pen p = new Pen(UI.Line)) g.DrawLine(p, i.X, zy, i.Right, zy); Mal.Zeile(g, t, Mal.F(9.5f, false), UI.Text, new Rectangle(i.X, zy, wn, zh), -1); Mal.Zeile(g, Mal.Dauer((int)Math.Round(bis - von)), Mal.F(9.5f, false), UI.Text, new Rectangle(i.X + wn, zy, wd, zh), 1);
            for (int s = 0; s < sp.Count; s++)
            {
                List<double> r = v.Reihe(sp[s][0]); double max = double.NaN, summe = 0; int zahl = 0; for (int n = 0; n < v.Anzahl && n < r.Count; n++) if (v.Teil[n] == t && !double.IsNaN(r[n])) { summe += r[n]; zahl++; if (double.IsNaN(max) || r[n] > max) max = r[n]; }
                Mal.Zeile(g, zahl == 0 ? "n/v" : Mal.Zahl(sp[s][3] == "m" ? summe / zahl : max, 0) + " " + sp[s][2], Mal.F(9.5f, false), zahl == 0 ? UI.Muted : UI.Text, new Rectangle(i.X + wn + wd + s * ws, zy, ws, zh), 1);
            }
            zy += zh;
        }
        return k.Height + gap;
    }

    // Ergebnis des Lasttests je Komponente, wie es im Bericht steht
    int MaleLastErgebnis(Leinwand l, Graphics g, int y, int w, int gap)
    {
        BerichtAbschnitt a = erg.Bericht.Abschnitt("Lasttest"); if (a == null) return 0; List<string[]> z = new List<string[]>(); int summe = 0; Font f = Mal.F(9.5f, false); int wn = UI.S(150), ws = UI.S(110), wt = w - UI.S(36) - wn - ws;
        foreach (System.Text.RegularExpressions.Match m in System.Text.RegularExpressions.Regex.Matches(a.Rohtext, @"(?m)^  (Prozessor|Arbeitsspeicher|Grafik|Datenträger)\s*(?:\(([^)]*)\)\s*)?:\s*(\d\d:\d\d:\d\d), ([^\r\n]+)"))
        {
            string s = ""; foreach (string[] t in erg.Bericht.Tests) if (t[0].StartsWith("Lasttest " + m.Groups[1].Value, StringComparison.Ordinal)) { s = t[1]; break; }
            z.Add(new string[] { m.Groups[1].Value, s, m.Groups[4].Value, m.Groups[3].Value }); summe += Math.Max(UI.S(40), Mal.AbsatzHoehe(g, m.Groups[4].Value, f, wt, 0) + UI.S(18));
        }
        // Dauer, Hardwarefehler, Drosselnachweis und Abkühlung gelten für den ganzen Test (ab v4.21, vorher nur im HTML-Bericht)
        System.Text.RegularExpressions.Match ge = Finde(a.Rohtext, @"Gesamtdauer: (\d+:\d\d:\d\d), WHEA-Ereignisse: (\d+)"), dn = Finde(a.Rohtext, @"Drosselnachweis:\s*\r?\n\s*Ergebnis: ([^\r\n]+)"), ak = Finde(a.Rohtext, @"(?m)^\s*Abk.hlung: ([^\r\n]+)"); List<string[]> ganz = new List<string[]>();
        if (dn.Success) ganz.Add(new string[] { "Drosselung", dn.Groups[1].Value.Trim() }); if (ak.Success) ganz.Add(new string[] { "Abkühlung", ak.Groups[1].Value.Trim() });
        if (z.Count == 0) return 0; int hg = 0; foreach (string[] t in ganz) hg += Mal.AbsatzHoehe(g, t[1], f, w - UI.S(36) - wn, 0) + UI.S(18); string whea = ge.Success ? ge.Groups[2].Value : "";
        Rectangle k = new Rectangle(0, y, w, UI.S(48) + summe + hg + UI.S(8)); TimeSpan dauer; if (!ge.Success || !TimeSpan.TryParse(ge.Groups[1].Value, CultureInfo.InvariantCulture, out dauer)) dauer = TimeSpan.Zero;
        Rectangle i = Mal.KarteMitTitel(g, k, "Ergebnis des Lasttests", !ge.Success ? "" : "Dauer " + Mal.Dauer((int)dauer.TotalSeconds) + (whea == "0" ? ", keine Hardwarefehler (WHEA)" : ", " + whea + " Hardwarefehler (WHEA)")); int zy = i.Y - UI.S(4);
        foreach (string[] t in z)
        {
            int h = Math.Max(UI.S(40), Mal.AbsatzHoehe(g, t[2], f, wt, 0) + UI.S(18)); using (Pen p = new Pen(UI.Line)) g.DrawLine(p, i.X, zy, i.Right, zy); string gruppe = t[0] == "Prozessor" ? "CPU" : t[0] == "Grafik" ? "GPU" : t[0] == "Arbeitsspeicher" ? "RAM" : "Laufwerke"; int fh = Mal.Zeilenhoehe(g, f);
            Mal.Symbol(g, Mal.KomponenteSymbol(gruppe), 10f, Mal.Komponente(gruppe), new Rectangle(i.X, zy + UI.S(9), UI.S(16), fh)); Mal.Zeile(g, t[0], Mal.F(9.5f, true), UI.Text, new Rectangle(i.X + UI.S(24), zy + UI.S(9), wn - UI.S(28), fh), -1);
            if (t[1].Length > 0) { Size m = Mal.PilleMass(g, t[1]); Mal.Pille(g, t[1], t[1] == "OK" ? "ok" : t[1].StartsWith("Warn", StringComparison.OrdinalIgnoreCase) || t[1].StartsWith("Hinw", StringComparison.OrdinalIgnoreCase) ? "warn" : t[1].StartsWith("Fehl", StringComparison.OrdinalIgnoreCase) || t[1].StartsWith("Krit", StringComparison.OrdinalIgnoreCase) ? "crit" : "skip", i.X + wn, zy + UI.S(9) + (fh - m.Height) / 2); } else Mal.Zeile(g, t[3], f, UI.Muted, new Rectangle(i.X + wn, zy + UI.S(9), ws, fh), -1);
            Mal.Absatz(g, t[2], f, UI.Text, i.X + wn + ws, zy + UI.S(9), wt, 0); zy += h;
        }
        foreach (string[] t in ganz) { using (Pen p = new Pen(UI.Line)) g.DrawLine(p, i.X, zy, i.Right, zy); Mal.Absatz(g, t[0], Mal.F(9.5f, true), UI.Text, i.X, zy + UI.S(9), wn - UI.S(8), 1); zy += Mal.Absatz(g, Char.ToUpper(t[1][0], Mal.De) + t[1].Substring(1), f, UI.Text, i.X + wn, zy + UI.S(9), i.Width - wn, 0) + UI.S(18); }
        return k.Height + gap;
    }

    // Namen der Benchmarkteile über der Temperaturkurve
    void MalePhasen(Graphics g, Leinwand.KurvenFeld k, BerichtVerlauf v)
    {
        Font f = Mal.F(9f, false); int h = Mal.Zeilenhoehe(g, f), a = 0;
        for (int i = 1; i <= v.Anzahl; i++)
        {
            if (i < v.Anzahl && v.Teil[i] == v.Teil[a]) continue;
            int x0 = k.Plot.X + (int)((v.T[a] - k.T0) / (k.T1 - k.T0) * k.Plot.Width), x1 = i < v.Anzahl ? k.Plot.X + (int)((v.T[i] - k.T0) / (k.T1 - k.T0) * k.Plot.Width) : k.Plot.Right;
            if (a > 0) using (Pen n = new Pen(UI.Mix(Mal.Grund, UI.Text, 0.30), 1f)) { n.DashPattern = new float[] { 3f, 3f }; g.DrawLine(n, x0, k.Plot.Top, x0, k.Plot.Bottom); }
            if (Mal.Breite(g, v.Teil[a], f) + UI.S(8) < x1 - x0) Mal.Zeile(g, v.Teil[a], f, UI.Muted, new Rectangle(x0 + UI.S(4), k.Plot.Top, x1 - x0 - UI.S(4), h), -1);
            a = i;
        }
    }

    int MaleSensorKacheln(Leinwand l, Graphics g, int w, int gap, BerichtVerlauf v, bool last)
    {
        List<object[]> k = new List<object[]>(); DbEntry e = erg.Eintrag; double gr = CpuGrenze(); string zeit = last ? "im Lasttest" : "im Benchmark";
        double c = v.Max("CpuTemp"); if (!double.IsNaN(c)) k.Add(new object[] { "CPU", "Prozessor, höchste Temperatur", Mal.Zahl(c, 0) + " °C", double.IsNaN(gr) ? c / 100 : c / gr, double.IsNaN(gr) ? zeit : c >= gr ? "an der Grenze von " + Mal.Zahl(gr, 0) + " °C" : Mal.Zahl(gr - c, 0) + " °C unter der Grenze", "Höchster Messwert des Prozessors " + zeit + "." });
        else k.Add(new object[] { "CPU", "Prozessor, höchste Temperatur", "", 0.0, "kein Sensor lesbar", "Die Temperatur des Prozessors liest nur LibreHardwareMonitor mit dem Treiber PawnIO (Seite Sensoren live)." });
        double t = v.Max(GpuSpalte(v, "Temp")); if (!double.IsNaN(t)) k.Add(new object[] { "GPU", "Grafik, höchste Temperatur", Mal.Zahl(t, 0) + " °C", t / 100, GpuKurz(e != null ? e.FeldText("Hardware.GPUGemessen") : ""), "Höchster Messwert der Grafik " + zeit + ". Der Balken reicht bis 100 °C." });
        double d = v.Max("DiskTemp"); if (!double.IsNaN(d)) k.Add(new object[] { "Laufwerke", "Laufwerk, höchste Temperatur", Mal.Zahl(d, 0) + " °C", d / 100, d >= 70 ? "NVMe drosseln ab etwa 70 °C" : "wärmstes Laufwerk", "Höchster Messwert aller Laufwerke " + zeit + ". Der Balken reicht bis 100 °C." });
        double ab = e != null && last ? e.FeldZahl("Sensoren.Last.TaktAbfall") : double.NaN; string dr = e != null && last ? e.FeldText("Sensoren.Last.Drosselung") : "";
        if (!double.IsNaN(ab)) { double s = Math.Max(0, Math.Min(100, 100 - ab)); k.Add(new object[] { "", "Taktstabilität", Mal.Zahl(s, 0) + " %", s / 100, dr == "keine" ? "keine Drosselung" : dr.Length > 0 ? "Drosselung: " + dr : "", "Takt des Prozessors im letzten Viertel des Lasttests gegenüber dem Beginn." }); }
        else { double wm = v.Max("CpuW"); if (!double.IsNaN(wm)) k.Add(new object[] { "", "Prozessor, höchste Leistung", Mal.Zahl(wm, 0) + " W", double.NaN, zeit, "Höchste gemessene Paketleistung des Prozessors." }); else { double mt = v.Max("MHz"); if (!double.IsNaN(mt)) k.Add(new object[] { "", "Prozessor, höchster Takt", Mal.Wert(mt, "MHz"), double.NaN, zeit, "Höchster Takt laut Windows-Leistungszähler." }); } }
        int kw = (w - (k.Count - 1) * gap) / k.Count, kh = UI.S(106);
        for (int i = 0; i < k.Count; i++)
        {
            string gruppe = (string)k[i][0], wert = (string)k[i][2]; double anteil = (double)k[i][3]; Color f = Mal.Komponente(gruppe); Rectangle r = new Rectangle(i * (kw + gap), 0, i == k.Count - 1 ? w - i * (kw + gap) : kw, kh); Mal.Karte(g, r);
            int x = r.X + UI.S(16), b = r.Width - UI.S(32), h1 = Mal.Zeilenhoehe(g, Mal.F(9f, false)), h2 = Mal.Zeilenhoehe(g, Mal.F(17f, true)), y = r.Y + UI.S(12);
            Mal.Symbol(g, gruppe.Length > 0 ? Mal.KomponenteSymbol(gruppe) : UI.IcoSpeed, 10f, f, new Rectangle(x, y, UI.S(16), h1)); string kn = (string)k[i][1]; if (Mal.Breite(g, kn, Mal.F(9f, false)) > b - UI.S(22) && kn.IndexOf(',') > 0) kn = kn.Substring(0, kn.IndexOf(',')) + " max."; Mal.Zeile(g, kn, Mal.F(9f, false), UI.Muted, new Rectangle(x + UI.S(22), y, b - UI.S(22), h1), -1); y += h1 + UI.S(1);
            Mal.Zeile(g, wert.Length > 0 ? wert : "nicht gemessen", Mal.F(wert.Length > 0 ? 17f : 11f, true), wert.Length > 0 ? UI.Text : UI.Muted, new Rectangle(x, y, b, h2), -1); y += h2 + UI.S(2);
            if (wert.Length > 0 && !double.IsNaN(anteil)) Mal.Balken(g, new Rectangle(x, y, b, UI.S(7)), anteil, f, double.NaN);
            Mal.Zeile(g, (string)k[i][4], Mal.F(9f, false), UI.Muted, new Rectangle(x, y + UI.S(11), b, h1), -1); l.Treffer(r, "", (string)k[i][5], null);
        }
        return kh;
    }
}
