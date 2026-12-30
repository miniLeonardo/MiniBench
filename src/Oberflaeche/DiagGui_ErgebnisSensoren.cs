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
        // Quelle der Werte
        string q = erg.Eintrag != null ? erg.Eintrag.FeldText(last ? "Sensoren.Last.Quelle" : "Sensoren.Benchmark.Quelle") : ""; if (q.Length > 0) y += Mal.Absatz(g, q, Mal.F(9f, false), UI.Muted, UI.S(4), y, w - UI.S(8), 0) + UI.S(8); else y -= gap;
        return y;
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
