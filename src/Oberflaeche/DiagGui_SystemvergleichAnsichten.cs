// Seite Vergleich, Ansichten Messwerte, Sensoren, Hardware und Befunde (Teilklasse DiagGui, ab v4.20)
public partial class DiagGui
{
    internal bool vglNurAbweichung, vglSensorLast = true, vglMitHinweisen;
    // Bericht und Befunde je Lauf, erst beim Öffnen der Ansicht gelesen
    Dictionary<string, ErgebnisDaten> vglDaten = new Dictionary<string, ErgebnisDaten>();
    ErgebnisDaten VglDaten(int i)
    {
        DbEntry e = vglLaeufe[i]; ErgebnisDaten d; if (vglDaten.TryGetValue(e.Path, out d) && Object.ReferenceEquals(d.Eintrag, e)) return d;
        d = ErgebnisAusEintrag(e); Vervollstaendige(d); vglDaten[e.Path] = d; return d;
    }

    // Spaltenköpfe mit Farbmarke und Name, rechtsbündig über den Werten
    void MaleVglKopf(Leinwand l, Graphics g, string titel, int x, int y, int w0, int ws, int h, bool links)
    {
        Mal.Zeile(g, titel, Mal.F(9f, true), UI.Muted, new Rectangle(x, y, w0, h), -1); Font f = Mal.F(9f, true);
        for (int i = 0; i < vglLaeufe.Count; i++)
        {
            Rectangle r = new Rectangle(x + w0 + i * ws + (links ? 0 : UI.S(12)), y, ws - UI.S(12), h); string n = VglName(i); int m = UI.S(14), nw = Math.Min(r.Width - m, Mal.Breite(g, n, f) + 2), sx = links ? r.X : r.Right - nw - m;
            Mal.Flaeche(g, new Rectangle(sx, r.Y + (h - UI.S(9)) / 2, UI.S(9), UI.S(9)), VglFarbe(i), 2); Mal.Zeile(g, n, f, i == 0 ? UI.Text : UI.Muted, new Rectangle(sx + m, r.Y, nw, h), -1); l.Treffer(new Rectangle(sx, r.Y, nw + m, h), "", n + (i == 0 ? ", Basis (100 %)" : ""), null);
        }
    }

    // ------------------------------------------------------------ Messwerte
    // Zeile: Name, Einheit, Nachkommastellen, 1 = weniger ist besser, 0 = mehr ist besser, 2 = ohne Wertung; dazu der Wert je Lauf
    class VglZeile { public string Name = "", Einheit = "", Tipp = ""; public int Stellen, Art; public double[] V; }

    // Die Datenbank speichert nur Anteile über null; ein gemessener Wert von 0 % steht im Bericht des Laufs
    double VglRuckler(int i)
    {
        double v; if (vglLaeufe[i].Werte.TryGetValue("GPU|STUTTER", out v)) return v; if (!(vglLaeufe[i].Get("GPU|REND") > 0)) return double.NaN;
        foreach (BerichtMesswert m in VglDaten(i).Bericht.Messwerte) if (m.Messung.StartsWith("Mikroruckler-Anteil", StringComparison.Ordinal)) return m.Wert; return double.NaN;
    }

    internal List<KeyValuePair<string, List<object>>> VglTabelle()
    {
        List<KeyValuePair<string, List<object>>> r = new List<KeyValuePair<string, List<object>>>(); int n = vglLaeufe.Count; List<object> l = null; Verbrauch[] vb = new Verbrauch[n]; for (int i = 0; i < n; i++) vb[i] = Verbrauch.Aus(vglLaeufe[i]);
        Action<string> gruppe = delegate(string s) { l = new List<object>(); r.Add(new KeyValuePair<string, List<object>>(s, l)); };
        Action<string, string, int, int, string, Func<int, double>> z = delegate(string name, string einheit, int stellen, int art, string tipp, Func<int, double> f) { VglZeile q = new VglZeile(); q.Name = name; q.Einheit = einheit; q.Stellen = stellen; q.Art = art; q.Tipp = tipp; q.V = new double[n]; bool da = false; for (int i = 0; i < n; i++) { q.V[i] = f(i); da |= !double.IsNaN(q.V[i]); } if (da) l.Add(q); };
        Func<string, Func<int, double>> w = delegate(string k) { return delegate(int i) { return WertOderNaN(vglLaeufe[i].Get(k)); }; }, d = delegate(string k) { return delegate(int i) { return BestesLaufwerk(vglLaeufe[i], k); }; };
        // Ältere Läufe tragen nicht jeden Höchstwert im Datensatz, ihre Kurve aber schon
        Func<string, string, Func<int, double>> lt = delegate(string feld, string spalte) { return delegate(int i) { double v = vglLaeufe[i].FeldZahl("Sensoren.Last." + feld); if (v > 0 || vglLaeufe[i].IsReference) return v; BerichtVerlauf k = VglDaten(i).Bericht.VerlaufLasttest; v = k.Max(feld.StartsWith("Gpu", StringComparison.Ordinal) ? GpuSpalte(k, spalte) : spalte); return v > 0 ? v : double.NaN; }; };
        gruppe("CPU"); z("Ein Kern", "Punkte", 0, 0, "Rechenlast auf einem Thread", w("CPU|ST")); z("Alle Kerne", "Punkte", 0, 0, "Rechenlast auf allen Threads", w("CPU|MT")); z("AES-256 verschlüsseln", "MB/s", 0, 0, "ein Thread", w("CPU|AES")); z("SHA-256 Prüfsumme", "MB/s", 0, 0, "ein Thread", w("CPU|SHA")); z("Kompression", "MB/s", 0, 0, "Deflate auf mehreren Threads", w("CPU|DEFL"));
        gruppe("RAM"); z("Lesen", "GB/s", 1, 0, "Durchsatz", w("RAM|Lesen")); z("Schreiben", "GB/s", 1, 0, "Durchsatz", w("RAM|Schreiben")); z("Kopieren", "GB/s", 1, 0, "Durchsatz", w("RAM|Kopieren")); z("Latenz", "ns", 1, 1, "zufällige Zugriffe über 256 MB", w("RAM|Latenz"));
        gruppe("GPU"); z("Rendertest", "Bilder/s", 1, 0, "mittlere Bildrate", w("GPU|REND")); z("1-%-Low", "Bilder/s", 1, 0, "Bildrate der langsamsten 1 % der Bilder", w("GPU|REND1")); z("0,1-%-Low", "Bilder/s", 1, 0, "Bildrate der langsamsten 0,1 % der Bilder", w("GPU|REND01")); z("Mikroruckler", "%", 1, 1, "Anteil der Bilder über 50 ms", delegate(int i) { return VglRuckler(i); }); z("Grafikspeicher", "GB/s", 1, 0, "Durchsatz", w("GPU|VMB")); z("Desktop-Komposition", "Bilder/s", 0, 0, "WinSAT DWM", w("GPU|DWM"));
        gruppe("Laufwerke"); z("Lesen am Stück", "MB/s", 0, 0, "schnellstes Laufwerk", d("SR")); z("Schreiben am Stück", "MB/s", 0, 0, "schnellstes Laufwerk", d("SW")); z("4K-Zufallszugriff lesen", "IOPS", 0, 0, "ein Thread, schnellstes Laufwerk", d("R1")); z("4K-Zufallszugriff, 8 Threads", "IOPS", 0, 0, "schnellstes Laufwerk", d("R8")); z("4K-Zufallszugriff schreiben", "IOPS", 0, 0, "schnellstes Laufwerk", d("W1"));
        gruppe("Lasttest"); z("Prozessor, höchste Temperatur", "°C", 0, 1, "höchster Messwert im Lasttest", lt("CpuTempMax", "CpuTemp")); z("Grafik, höchste Temperatur", "°C", 0, 1, "höchster Messwert im Lasttest", lt("GpuTempMax", "Temp")); z("Prozessor, höchste Leistung", "W", 0, 2, "höchste Paketleistung im Lasttest", lt("CpuWMax", "CpuW")); z("Grafik, höchste Leistung", "W", 0, 2, "höchster Messwert im Lasttest", lt("GpuWMax", "W"));
        z("Taktstabilität", "%", 1, 0, "Takt am Ende gegenüber dem Beginn", delegate(int i) { double a = vglLaeufe[i].FeldZahl("Sensoren.Last.TaktAbfall"); return double.IsNaN(a) ? a : Math.Max(0, Math.Min(100, 100 - a)); }); z("Schnellster Lüfter", "U/min", 0, 2, "höchste Drehzahl im Lasttest", lt("LuefterMax", "Fan"));
        // Ohne die Leistung der Grafikkarte ist der Verbrauch unvollständig und wäre zu Unrecht der beste Wert
        gruppe("Energie"); z("Verbrauch unter Last", "W", 0, 1, "geschätzt, an der Steckdose", delegate(int i) { return vb[i].Voll.Da && !vb[i].OhneGrafik ? vb[i].Voll.AC : double.NaN; }); z("Verbrauch im Leerlauf", "W", 0, 1, "geschätzt, an der Steckdose", delegate(int i) { return vb[i].Leer.Da ? vb[i].Leer.AC : double.NaN; }); z("Prozessor, Punkte je Watt", "Pkt/W", 1, 0, "alle Kerne", delegate(int i) { return vb[i].EffCpu; }); z("Grafik, Bilder/s je Watt", "FPS/W", 2, 0, "Rendertest", delegate(int i) { return vb[i].EffGpu; }); z("System, Punkte je 100 W", "Pkt", 1, 0, "modelliert", delegate(int i) { return vb[i].OhneGrafik ? double.NaN : vb[i].EffSystem; });
        for (int i = r.Count - 1; i >= 0; i--) if (r[i].Value.Count == 0) r.RemoveAt(i);
        return r;
    }

    int MaleVglMesswerte(Leinwand l, Graphics g, int w)
    {
        int n = vglLaeufe.Count, gap = UI.S(14), y = 0, zh = UI.S(46), kopf = UI.S(30); Rectangle a = Diagramm.Wahl(l, g, "Alle Messwerte", !vglNurAbweichung, 0, 0, "Alle Messwerte", "Zeigt jeden Messwert.", delegate { vglNurAbweichung = false; OrdneVergleich(true); }); a = Diagramm.Wahl(l, g, "Nur Unterschiede ab 10 %", vglNurAbweichung, a.Right + UI.S(8), 0, "Nur Unterschiede", "Blendet Zeilen aus, in denen alle Prüfungen weniger als 10 % auseinanderliegen.", delegate { vglNurAbweichung = true; OrdneVergleich(true); });
        Mal.Zeile(g, w > UI.S(820) ? "Balken: Anteil am besten Wert. Grün hinterlegt: bester Wert. Prozent: Abstand zur Basis" : "Grün hinterlegt: bester Wert", Mal.F(9f, false), UI.Muted, new Rectangle(a.Right + UI.S(12), 0, w - a.Right - UI.S(12), a.Height), 1); y = a.Height + gap; int gezeigt = 0;
        foreach (KeyValuePair<string, List<object>> gr in VglTabelle())
        {
            List<VglZeile> z = new List<VglZeile>(); foreach (object o in gr.Value) { VglZeile q = (VglZeile)o; double lo = double.MaxValue, hi = double.MinValue; int da = 0; foreach (double v in q.V) if (!double.IsNaN(v)) { da++; lo = Math.Min(lo, v); hi = Math.Max(hi, v); } if (!vglNurAbweichung || (da > 1 && hi - lo >= 0.1 * Math.Max(1e-9, lo))) z.Add(q); }
            if (z.Count == 0) continue; gezeigt += z.Count; bool komp = Array.IndexOf(resGruppen, gr.Key) >= 0; string titel = gr.Key == "Lasttest" ? "Lasttest" : gr.Key == "Energie" ? "Energie, geschätzt" : GruppenName(gr.Key);
            Rectangle k = new Rectangle(0, y, w, UI.S(10) + kopf + z.Count * zh + UI.S(8)); Mal.Karte(g, k); int p = UI.S(18), x = k.X + p, b = k.Width - 2 * p, w0 = Math.Max(UI.S(170), Math.Min(UI.S(270), b * 25 / 100)), ws = (b - w0) / n, zy = k.Y + UI.S(10);
            MaleVglKopf(l, g, "", x, zy, w0, ws, kopf, false); Mal.Symbol(g, komp ? Mal.KomponenteSymbol(gr.Key) : gr.Key == "Lasttest" ? UI.IcoFlame : UI.IcoBlitz, 10.5f, UI.Accent, new Rectangle(x, zy, UI.S(18), kopf)); Mal.Zeile(g, titel, Mal.F(10.5f, true), UI.Text, new Rectangle(x + UI.S(26), zy, w0 - UI.S(26), kopf), -1); zy += kopf;
            foreach (VglZeile q in z)
            {
                // Einheit neben jedem Wert der Zeile oder, wenn sie nicht überall passt, einmal unter dem Namen
                bool passt = true; foreach (double v in q.V) if (!double.IsNaN(v) && Mal.Breite(g, Mal.Zahl(v, q.Stellen) + " " + q.Einheit, Mal.F(10f, true)) > ws - UI.S(18)) passt = false;
                using (Pen pn = new Pen(UI.Line)) g.DrawLine(pn, x, zy, k.Right - p, zy); int h1 = Mal.Zeilenhoehe(g, Mal.F(9.5f, false)), h2 = Mal.Zeilenhoehe(g, Mal.F(8.75f, false)), ty = zy + (zh - h1 - h2) / 2; string u = (passt ? "" : q.Einheit + ", ") + (q.Art == 1 ? "weniger ist besser, " : "") + q.Tipp;
                Mal.Zeile(g, q.Name, Mal.F(9.5f, false), UI.Text, new Rectangle(x, ty, w0 - UI.S(6), h1), -1); Mal.Zeile(g, u, Mal.F(8.75f, false), UI.Muted, new Rectangle(x, ty + h1, w0 - UI.S(6), h2), -1); l.Treffer(new Rectangle(x, zy + 1, w0 - UI.S(6), zh - 2), "", q.Name + " in " + q.Einheit + ": " + u, null);
                double best = double.NaN, max = 0; int da = 0; foreach (double v in q.V) if (!double.IsNaN(v)) { da++; max = Math.Max(max, v); if (double.IsNaN(best) || (q.Art == 1 ? v < best : v > best)) best = v; }
                for (int i = 0; i < n; i++)
                {
                    Rectangle c = new Rectangle(x + w0 + i * ws + UI.S(12), zy, ws - UI.S(12), zh); if (double.IsNaN(q.V[i])) { Mal.Zeile(g, "n/v", Mal.F(9.5f, false), UI.Muted, c, 1); continue; }
                    bool top = q.Art != 2 && da > 1 && q.V[i] == best, alleGleich = max == best && q.Art == 1; Font fw = Mal.F(10f, true); string t = Mal.Zahl(q.V[i], q.Stellen) + (passt ? " " + q.Einheit : ""); int tw = Mal.Breite(g, t, fw), wh = Mal.Zeilenhoehe(g, fw), wy = zy + UI.S(5); Color vf, hf; UI.BadgeColors("ok", out vf, out hf);
                    if (top && !alleGleich) Mal.Flaeche(g, new Rectangle(c.Right - tw - UI.S(7), wy, tw + UI.S(14), wh), hf, 5); Mal.Zeile(g, t, fw, top && !alleGleich ? vf : UI.Text, new Rectangle(c.X, wy, c.Width, wh), 1);
                    string ab = ""; if (i > 0 && !double.IsNaN(q.V[0])) ab = q.Einheit == "°C" || q.Einheit == "%" ? (q.V[i] - q.V[0]).ToString("+0.#;-0.#;0", Mal.De).Replace("-", "\u2212") + (q.Einheit == "%" ? " %-Pkt." : " °C") : q.V[0] > 0 ? Mal.Abstand(q.V[i], q.V[0]) : "";
                    // Schmale Spalten zeigen nur den Abstand, der Balken entfällt dort
                    int aw = Mal.Breite(g, ab, Mal.F(8.75f, false)), by = zy + zh - UI.S(9) - h2 / 2; if (ab.Length > 0) Mal.Zeile(g, ab, Mal.F(8.75f, false), UI.Muted, new Rectangle(c.Right - aw - 2, by - h2 / 2, aw + 2, h2), 1); int bw = Math.Min(UI.S(150), c.Width - Math.Max(aw, UI.S(54)) - UI.S(8)); double anteil = q.Art == 1 ? (q.V[i] > 0 ? best / q.V[i] : 1) : max > 0 ? q.V[i] / max : 0;
                    if (bw >= UI.S(30) && q.Art != 2 && da > 1) Mal.Balken(g, new Rectangle(c.Right - Math.Max(aw, UI.S(54)) - UI.S(8) - bw, by - UI.S(2), bw, UI.S(5)), Math.Max(0, Math.Min(1, anteil)), VglFarbe(i), double.NaN);
                    l.Treffer(new Rectangle(c.X, zy + 1, c.Width, zh - 2), "", VglName(i) + ", " + q.Name + ": " + Mal.Zahl(q.V[i], q.Stellen) + " " + q.Einheit + (ab.Length > 0 ? ", " + ab + " gegenüber " + VglName(0) : "") + (top ? ". Bester Wert." : ""), null);
                }
                zy += zh;
            }
            y += k.Height + gap;
        }
        if (gezeigt == 0) { Rectangle k = new Rectangle(0, y, w, UI.S(100)); Diagramm.Leer(g, Mal.KarteMitTitel(g, k, "Messwerte", ""), vglNurAbweichung ? "Kein Messwert liegt 10 % oder mehr auseinander." : "Diese Prüfungen enthalten keine Messwerte."); y += k.Height + gap; }
        return y - gap;
    }

    // ------------------------------------------------------------ Sensoren
    // Messreihe eines Laufs auf ein gemeinsames Raster gelegt: je Stelle der nächste Messpunkt, höchstens 4 s entfernt
    internal static List<double> AufRaster(BerichtVerlauf v, string spalte, List<double> raster)
    {
        List<double> r = new List<double>(), y = v.Reihe(spalte); double t0 = v.Anzahl > 0 ? v.T[0] : 0; List<double> t = new List<double>(), w = new List<double>(); for (int i = 0; i < v.Anzahl && i < y.Count; i++) if (!double.IsNaN(y[i])) { t.Add(v.T[i] - t0); w.Add(y[i]); }
        foreach (double x in raster) { int i = Leinwand.Naechster(t, x); r.Add(i >= 0 && Math.Abs(t[i] - x) <= 4 ? w[i] : double.NaN); } return r;
    }

    int MaleVglSensoren(Leinwand l, Graphics g, int w)
    {
        int n = vglLaeufe.Count, gap = UI.S(14); BerichtVerlauf[] vl = new BerichtVerlauf[n], vb = new BerichtVerlauf[n]; bool hl = false, hb = false; for (int i = 0; i < n; i++) { LaufBericht b = VglDaten(i).Bericht; vl[i] = b.VerlaufLasttest; vb[i] = b.VerlaufBenchmark; hl |= vl[i].Anzahl > 1; hb |= vb[i].Anzahl > 1; }
        if (!hl && !hb) { Rectangle k = new Rectangle(0, 0, w, UI.S(110)); Diagramm.Leer(g, Mal.KarteMitTitel(g, k, "Sensoren", ""), "Zu keiner dieser Prüfungen sind Sensorkurven gespeichert."); return k.Bottom; }
        bool last = hl && (vglSensorLast || !hb); BerichtVerlauf[] v = last ? vl : vb; int x = 0, y = 0; Rectangle kn = Rectangle.Empty;
        if (hl) { kn = Diagramm.Wahl(l, g, "Lasttest", last, x, 0, "Lasttest", "Kurven während des Lasttests.", delegate { vglSensorLast = true; OrdneVergleich(true); }); x = kn.Right + UI.S(8); } if (hb) kn = Diagramm.Wahl(l, g, "Benchmark", !last, x, 0, "Benchmark", "Kurven während des Benchmarks. Die Abschnitte sind je Prüfung verschieden lang.", delegate { vglSensorLast = false; OrdneVergleich(true); });
        string ohne = ""; double ende = 0; for (int i = 0; i < n; i++) if (v[i].Anzahl > 1) ende = Math.Max(ende, v[i].T[v[i].Anzahl - 1] - v[i].T[0]); else ohne += (ohne.Length > 0 ? ", " : "") + VglName(i);
        Mal.Zeile(g, ohne.Length > 0 ? "Ohne Kurven: " + ohne : "Zeit ab Beginn der Messung", Mal.F(9f, false), UI.Muted, new Rectangle(kn.Right + UI.S(12), 0, w - kn.Right - UI.S(12), kn.Height), 1); y = kn.Height + gap;
        // Farben der Läufe einmal oben, damit die Diagramme ohne eigene Legende auskommen
        Rectangle lk = new Rectangle(0, y, w, UI.S(44)); Mal.Karte(g, lk); MaleVglKopf(l, g, "", UI.S(18), y, 0, (w - UI.S(36)) / n, lk.Height, true); y += lk.Height + gap;
        double st = Math.Max(1, Math.Ceiling(ende / 400)); List<double> raster = new List<double>(); for (double t = 0; t <= ende + 1e-6; t += st) raster.Add(t);
        string[][] art = new string[][] { new string[] { "CpuTemp", "Prozessor, Temperatur", "°C" }, new string[] { "Temp", "Grafik, Temperatur", "°C" }, new string[] { "CpuW", "Prozessor, Leistung", "W" }, new string[] { "W", "Grafik, Leistung", "W" }, new string[] { "MHz", "Prozessor, Takt", "MHz" }, new string[] { "MHz", "Grafik, Takt", "MHz" }, new string[] { "Fps", "Bilder je Sekunde", "Bilder/s" }, new string[] { "Fan", "Schnellster Lüfter", "U/min" } }; List<object[]> k2 = new List<object[]>();
        for (int a = 0; a < art.Length; a++) { bool gpu = a == 1 || a == 3 || a == 5; List<KurvenReihe> r = new List<KurvenReihe>(); for (int i = 0; i < n; i++) { string s = gpu ? GpuSpalte(v[i], art[a][0]) : art[a][0]; if (v[i].Anzahl > 1 && v[i].Hat(s)) r.Add(new KurvenReihe(VglName(i), art[a][2], VglFarbe(i), AufRaster(v[i], s, raster))); } if (r.Count > 0) k2.Add(new object[] { art[a][1], r }); }
        for (int q = 0; q < k2.Count; q++)
        {
            bool allein = q % 2 == 0 && q == k2.Count - 1; int kw = allein ? w : (w - gap) / 2; Rectangle k = new Rectangle(q % 2 == 0 ? 0 : w - kw, y, kw, UI.S(236)); List<KurvenReihe> r = (List<KurvenReihe>)k2[q][1]; string t = (string)k2[q][0], m = "max. "; for (int i = 0; i < r.Count; i++) m += (i > 0 ? " / " : "") + Mal.Zahl(r[i].Max, 0); m += " " + r[0].Einheit; if (Mal.Breite(g, m, Mal.F(9f, false)) > kw - UI.S(60) - Mal.Breite(g, t, Mal.F(11f, true))) m = "";
            Rectangle i0 = Mal.KarteMitTitel(g, k, t, m); Diagramm.Kurve(l, g, i0, raster, r, double.NaN, "", t.IndexOf("Temperatur", StringComparison.Ordinal) < 0, true, null); if (q % 2 == 1 || allein) y += k.Height + gap;
        }
        return y - gap;
    }

    // ------------------------------------------------------------ Hardware
    int MaleVglHardware(Leinwand l, Graphics g, int w)
    {
        int n = vglLaeufe.Count; List<KeyValuePair<string, string[]>> z = new List<KeyValuePair<string, string[]>>(); Action<string, Func<int, string>> f = delegate(string name, Func<int, string> h) { string[] v = new string[n]; bool da = false; for (int i = 0; i < n; i++) { v[i] = (h(i) ?? "").Trim(); da |= v[i].Length > 0; } if (da) z.Add(new KeyValuePair<string, string[]>(name, v)); };
        Func<string, Func<int, string>> feld = delegate(string p) { return delegate(int i) { return vglLaeufe[i].FeldText(p); }; };
        f("Computername", delegate(int i) { return vglLaeufe[i].IsReference ? "Referenz" : vglLaeufe[i].Computer; }); f("Prozessor", delegate(int i) { return DbEntry.CleanCpuName(vglLaeufe[i].Cpu); }); f("Kerne / Threads", delegate(int i) { DbEntry e = vglLaeufe[i]; return e.Kerne > 0 ? e.Kerne + " / " + e.Threads : ""; }); f("Arbeitsspeicher", delegate(int i) { return vglLaeufe[i].Ram; }); f("RAM-Module", delegate(int i) { return VglRamModule(i); }); f("RAM-Timings", delegate(int i) { return vglLaeufe[i].FeldText("Hardware.RAMTimings").Replace("; ", "\n"); }); f("Grafik", delegate(int i) { return GpuKurz(vglLaeufe[i].Gpu); });
        f("Laufwerke", delegate(int i) { return String.Join("\n", DiskPills(vglLaeufe[i].Disk).ToArray()).Replace("  ·  ", ", "); }); f("Mainboard", feld("Hardware.Mainboard")); f("BIOS", delegate(int i) { return vglLaeufe[i].IsReference ? "" : LaufStand(vglLaeufe[i])[1]; }); f("Betriebssystem", delegate(int i) { return vglLaeufe[i].FeldText("Hardware.Betriebssystem").Replace("Microsoft ", ""); }); f("Windows installiert", delegate(int i) { System.Text.RegularExpressions.Match m = Finde(vglLaeufe[i].FeldText("Hardware.WindowsInstalliert"), @"^([\d.]+)(?:.*zuletzt ([\d.]+))?"); return !m.Success ? "" : m.Groups[1].Value + (m.Groups[2].Success ? "\nUpdate " + m.Groups[2].Value : ""); }); f("Grafiktreiber", delegate(int i) { return vglLaeufe[i].IsReference ? "" : LaufStand(vglLaeufe[i])[2]; });
        f("Verbrauch, geschätzt", delegate(int i) { Verbrauch v = Verbrauch.Aus(vglLaeufe[i]); return (v.Voll.Da ? "~" + Mal.Zahl(v.Voll.AC, 0) + " W unter Last" + (v.OhneGrafik ? ", ohne Grafikkarte" : "") : "") + (v.Voll.Da && v.Leer.Da ? "\n" : "") + (v.Leer.Da ? "~" + Mal.Zahl(v.Leer.AC, 0) + " W im Leerlauf" : ""); });
        f("Befunde", delegate(int i) { DbEntry e = vglLaeufe[i]; return e.NK < 0 ? "" : e.NK + " kritisch\n" + (e.NW == 1 ? "1 Warnung" : e.NW + " Warnungen") + "\n" + (e.NI == 1 ? "1 Hinweis" : e.NI + " Hinweise"); }); f("Gemessen", delegate(int i) { DbEntry e = vglLaeufe[i]; return e.IsReference ? "" : DatumKurz(e.Datum) + (e.FeldText("Version").Length > 0 ? "\nVersion " + e.FeldText("Version") : ""); });
        Font fz = Mal.F(9.5f, false); int p2 = UI.S(18), w0 = Math.Max(UI.S(120), Math.Min(UI.S(180), w * 16 / 100)), ws = (w - 2 * p2 - w0) / n, summe = 0; List<int> hoehe = new List<int>(); foreach (KeyValuePair<string, string[]> q in z) { int h = 0; foreach (string s in q.Value) h = Math.Max(h, VglAbsatz(g, s, fz, UI.Text, 0, -10000, ws - UI.S(16))); h = Math.Max(UI.S(34), h + UI.S(16)); hoehe.Add(h); summe += h; }
        Rectangle k = new Rectangle(0, 0, w, UI.S(10) + UI.S(34) + summe + UI.S(8)); Mal.Karte(g, k); int y = UI.S(10); MaleVglKopf(l, g, "Merkmal", p2, y, w0, ws, UI.S(34), true); y += UI.S(34);
        for (int r = 0; r < z.Count; r++)
        {
            using (Pen pn = new Pen(UI.Line)) g.DrawLine(pn, p2, y, w - p2, y); Mal.Zeile(g, z[r].Key, fz, UI.Muted, new Rectangle(p2, y + UI.S(8), w0 - UI.S(8), Mal.Zeilenhoehe(g, fz)), -1);
            for (int i = 0; i < n; i++) { string s = z[r].Value[i]; VglAbsatz(g, s.Length > 0 ? s : "keine Angabe", fz, s.Length > 0 ? UI.Text : UI.Muted, p2 + w0 + i * ws, y + UI.S(8), ws - UI.S(16)); } y += hoehe[r];
        }
        return k.Height;
    }
    // Genaue Module; Läufe vor v4.20 tragen sie nur im Bericht
    string VglRamModule(int i)
    {
        string t = vglLaeufe[i].FeldText("Hardware.RAMModule"); if (t.Length > 0) return t.Replace("; ", "\n"); if (vglLaeufe[i].IsReference) return "";
        BerichtAbschnitt a = VglDaten(i).Bericht.Abschnitt("Arbeitsspeicher"); BerichtBlock b = a == null ? null : a.Tabelle("Teilenummer"); if (b == null) return ""; Dictionary<string, int> n = new Dictionary<string, int>(); List<string> folge = new List<string>();
        for (int z = 0; z < b.Zeilen.Count; z++) { string k = b.Zelle(z, "Teilenummer"); if (k.Length == 0) continue; if (!n.ContainsKey(k)) { n[k] = 0; folge.Add(k); } n[k]++; }
        StringBuilder s = new StringBuilder(); foreach (string k in folge) s.Append(s.Length > 0 ? "\n" : "").Append(n[k]).Append("x ").Append(k); return s.ToString();
    }
    static int VglAbsatz(Graphics g, string s, Font f, Color c, int x, int y, int w) { int h = 0; foreach (string t in (s ?? "").Split('\n')) h += y < -5000 ? Mal.AbsatzHoehe(g, t, f, w, 0) : Mal.Absatz(g, t, f, c, x, y + h, w, 0); return h; }

    // ------------------------------------------------------------ Befunde
    // Jeder Befund eine Zeile, je Lauf eine Marke: So fällt auf, was mehrere Geräte betrifft und was nur eines
    int MaleVglBefunde(Leinwand l, Graphics g, int w)
    {
        int n = vglLaeufe.Count, gap = UI.S(14); List<string> folge = new List<string>(); Dictionary<string, BefundInfo[]> alle = new Dictionary<string, BefundInfo[]>(); int hinweise = 0; string ohne = "";
        for (int i = 0; i < n; i++)
        {
            ErgebnisDaten d = VglDaten(i); if (d.Infos.Count == 0 && !(d.NK == 0 && d.NW == 0 && d.NI == 0)) ohne += (ohne.Length > 0 ? ", " : "") + VglName(i);
            foreach (BefundInfo b in d.Infos) { string s = BefundHilfe.Schluessel(b.Bereich, b.Text); BefundInfo[] a; if (!alle.TryGetValue(s, out a)) { a = new BefundInfo[n]; alle[s] = a; folge.Add(s); } if (a[i] == null) a[i] = b; }
        }
        List<object[]> z = new List<object[]>(); foreach (string s in folge) { BefundInfo erster = null; int zahl = 0, rang = 9; foreach (BefundInfo b in alle[s]) if (b != null) { zahl++; int r = b.Stufe == "KRITISCH" ? 0 : b.Stufe == "WARNUNG" ? 1 : 2; if (r < rang) { rang = r; erster = b; } } if (rang == 2) hinweise++; if (rang < 2 || vglMitHinweisen) z.Add(new object[] { rang * 100 - zahl, z.Count, erster, alle[s] }); }
        z.Sort(delegate(object[] a, object[] b) { int c = ((int)a[0]).CompareTo((int)b[0]); return c != 0 ? c : ((int)a[1]).CompareTo((int)b[1]); });
        Rectangle kn = Diagramm.Wahl(l, g, "Kritisch und Warnungen", !vglMitHinweisen, 0, 0, "Ohne Hinweise", "Zeigt nur Befunde mit Handlungsbedarf.", delegate { vglMitHinweisen = false; OrdneVergleich(true); }); if (hinweise > 0) kn = Diagramm.Wahl(l, g, "Mit " + hinweise + " Hinweisen", vglMitHinweisen, kn.Right + UI.S(8), 0, "Mit Hinweisen", "Zeigt auch reine Hinweise.", delegate { vglMitHinweisen = true; OrdneVergleich(true); });
        if (ohne.Length > 0) Mal.Zeile(g, "Ohne gespeicherte Befunde: " + ohne, Mal.F(9f, false), UI.Muted, new Rectangle(kn.Right + UI.S(12), 0, w - kn.Right - UI.S(12), kn.Height), 1); int y = kn.Height + gap;
        if (z.Count == 0) { Rectangle k0 = new Rectangle(0, y, w, UI.S(100)); Diagramm.Leer(g, Mal.KarteMitTitel(g, k0, "Befunde", ""), alle.Count > 0 ? "Keine kritischen Befunde und keine Warnungen." : "Zu diesen Prüfungen sind keine Befunde gespeichert."); return k0.Bottom; }
        int p = UI.S(18), ws = Math.Min(UI.S(130), (w - 2 * p) * 60 / 100 / n), w0 = w - 2 * p - n * ws, zh = UI.S(46), kopf = UI.S(34); Rectangle k = new Rectangle(0, y, w, UI.S(8) + kopf + z.Count * zh + UI.S(8)); Mal.Karte(g, k); int zy = y + UI.S(8); MaleVglKopf(l, g, "Befund", p, zy, w0, ws, kopf, false); zy += kopf;
        foreach (object[] o in z)
        {
            BefundInfo b = (BefundInfo)o[2]; BefundInfo[] a = (BefundInfo[])o[3]; using (Pen pn = new Pen(UI.Line)) g.DrawLine(pn, p, zy, w - p, zy); int h1 = Mal.Zeilenhoehe(g, Mal.F(9.5f, true)), h2 = Mal.Zeilenhoehe(g, Mal.F(8.75f, false)), ty = zy + (zh - h1 - h2) / 2; Color v, h; UI.BadgeColors(b.StufeFarbe, out v, out h);
            Mal.Zeile(g, b.Titel, Mal.F(9.5f, true), UI.Text, new Rectangle(p, ty, w0 - UI.S(10), h1), -1); Mal.Zeile(g, b.StufeWort + ", " + b.Bereich, Mal.F(8.75f, false), v, new Rectangle(p, ty + h1, w0 - UI.S(10), h2), -1); l.Treffer(new Rectangle(p, zy + 1, w0 - UI.S(10), zh - 2), "", b.Text, null);
            for (int i = 0; i < n; i++)
            {
                if (a[i] == null) { Mal.Zeile(g, "\u2013", Mal.F(9.5f, false), UI.Muted, new Rectangle(p + w0 + i * ws, zy, ws, zh), 1); continue; } int d = UI.S(28); Rectangle m = new Rectangle(p + w0 + (i + 1) * ws - d, zy + (zh - d) / 2, d, d); Mal.Marke(g, a[i].Symbol, a[i].StufeFarbe, m); int nr = i; BefundInfo ziel = a[i];
                l.Treffer(m, "Befund " + VglName(i), VglName(i) + ": " + a[i].Text + " Öffnet den Befund.", delegate { ErgebnisDaten e = VglDaten(nr); int q = e.Infos.IndexOf(ziel); ZeigeLauf(e.Eintrag, ANS_BEFUNDE); ergBefund = Math.Max(0, q); OrdneErgebnis(true); });
            }
            zy += zh;
        }
        return k.Bottom;
    }
}
