// Ergebnisseite, Ansicht Übersicht (Teilklasse DiagGui)
public partial class DiagGui
{
    // ------------------------------------------------------------ Hauptwert je Komponente
    internal class Hauptwert
    {
        public string Gruppe = "", Geraet = "", Zahl = "", Einheit = "", Kurz = ""; public double Wert = double.NaN, Pct = double.NaN;
        public bool Da { get { return !double.IsNaN(Wert); } }
    }

    // Wert, der eine Komponente in Übersicht, Verlauf, Rang und Vergleich vertritt; NaN = nicht gemessen
    internal static double HauptwertVon(DbEntry e, string gruppe)
    {
        if (e == null) return double.NaN;
        double v = 0;
        if (gruppe == "CPU") v = e.Get("CPU|MT");
        else if (gruppe == "RAM") v = e.Get("RAM|Lesen");
        else if (gruppe == "GPU") v = e.Get("GPU|REND");
        else foreach (KeyValuePair<string, double> kv in e.Werte) if (kv.Key.StartsWith("DISK|", StringComparison.Ordinal) && kv.Key.EndsWith("|SR", StringComparison.Ordinal)) v = Math.Max(v, kv.Value);
        return v > 0 ? v : double.NaN;
    }

    Hauptwert HauptwertFuer(string gruppe)
    {
        Hauptwert h = new Hauptwert(); h.Gruppe = gruppe; DbEntry e = erg.Eintrag; h.Pct = ErgPct(gruppe); if (e == null) return h;
        h.Wert = HauptwertVon(e, gruppe);
        if (gruppe == "CPU") { h.Geraet = DbEntry.CleanCpuName(e.Cpu); h.Einheit = "Punkte, alle Kerne"; h.Zahl = Mal.Zahl(h.Wert, 0); }
        else if (gruppe == "RAM") { h.Geraet = e.Ram; h.Einheit = "GB/s lesen"; h.Zahl = Mal.Zahl(h.Wert, 1); }
        else if (gruppe == "GPU")
        {
            string gem = e.FeldText("Hardware.GPUGemessen"); h.Geraet = GpuKurz(gem.Length > 0 ? gem : e.Gpu); h.Einheit = "FPS im Rendertest"; h.Zahl = Mal.Zahl(h.Wert, 1);
            if (!h.Da && e.Get("GPU|VMB") > 0) { h.Wert = e.Get("GPU|VMB"); h.Zahl = Mal.Zahl(h.Wert, 1); h.Einheit = "GB/s Grafikspeicher"; }
        }
        else
        {
            h.Einheit = "MB/s lesen"; h.Zahl = Mal.Zahl(h.Wert, 0);
            double best = 0; foreach (KeyValuePair<string, Dictionary<string, double>> kv in e.LaufwerkWerte()) { double v; if (kv.Value.TryGetValue("SR", out v) && v > best) { best = v; h.Geraet = kv.Key; } }
            if (h.Geraet.Length == 0) { List<string> p = DiskPills(e.Disk); if (p.Count > 0) h.Geraet = p[0].Replace("  ·  ", ", ") + (p.Count > 1 ? " und " + (p.Count - 1) + " weitere" : ""); }
        }
        return h;
    }

    // Prozent der Referenz eines einzelnen Messwerts (bei mehreren Laufwerken oder Grafikchips der höchste), sonst NaN
    double RefPct(string gruppe, params string[] anfaenge)
    {
        double r = double.NaN;
        foreach (string a in anfaenge) foreach (BerichtMesswert m in WerteFuer(gruppe))
            if (!double.IsNaN(m.Referenz) && (m.Messung == a || m.Messung == a + " (Grafikkarte)" || m.Art == a) && (double.IsNaN(r) || m.Referenz > r)) r = m.Referenz;
        return r;
    }

    // Eignung nach Einsatz, dieselben Gewichte wie im Dashboard. NaN, wenn ein Teil fehlt: Es wird nichts ergänzt (Vorgabe 11).
    internal static double Profil(double[] gewicht, double[] pct)
    {
        double s = 0, w = 0;
        for (int i = 0; i < gewicht.Length; i++) { if (double.IsNaN(pct[i])) return double.NaN; s += gewicht[i] * pct[i]; w += gewicht[i]; }
        return w > 0 ? s / w : double.NaN;
    }

    int MaleUebersicht(Leinwand l, Graphics g, int w)
    {
        int gap = UI.S(14), y = 0; bool breit = w >= UI.S(960);
        int hoehe = breit ? UI.S(372) : UI.S(344), lw = Math.Max(UI.S(250), Math.Min(UI.S(340), w * 27 / 100));
        MaleGesamt(l, g, new Rectangle(0, y, lw, hoehe));
        MaleSchaubild(l, g, new Rectangle(lw + gap, y, w - lw - gap, hoehe), breit);
        y += hoehe + gap;
        y += MaleProfile(l, g, y, w, gap);
        y += MaleKennzahlen(l, g, y, w, gap);

        // Was zu tun ist und Temperatur nebeneinander
        BerichtVerlauf v = erg.Bericht.VerlaufLasttest; bool last = v.Anzahl > 1; if (!last) v = erg.Bericht.VerlaufBenchmark;
        List<KurvenReihe> temp = v.Anzahl > 1 ? TempReihen(v) : new List<KurvenReihe>();
        int bl = temp.Count > 0 ? (w - gap) / 2 : w;
        int zeilen = Math.Max(1, Math.Min(4, erg.Aufgaben)), h2 = Math.Max(temp.Count > 0 ? UI.S(212) : 0, UI.S(54) + zeilen * UI.S(70) + UI.S(8));
        MaleZuTun(l, g, new Rectangle(0, y, bl, h2), zeilen);
        if (temp.Count > 0)
        {
            Rectangle k = new Rectangle(bl + gap, y, w - bl - gap, h2); string titel = last ? "Temperatur im Lasttest" : "Temperatur im Benchmark";
            Rectangle i = Mal.KarteMitTitel(g, k, titel, ""); int x = i.X + Mal.Breite(g, titel, Mal.F(11f, true)) + UI.S(16);
            Diagramm.Legende(g, temp, x, i.Right, k.Y + UI.S(16));
            double grenze = last ? CpuGrenze() : double.NaN;
            Diagramm.Kurve(l, g, i, v.T, temp, grenze, "gestrichelt: Grenze des Prozessors, " + Mal.Zahl(grenze, 0) + " °C", false, false, null);
            l.Treffer(new Rectangle(k.X, k.Y, k.Width, UI.S(44)), "Temperatur", "Öffnet die Ansicht Sensoren mit Temperatur, Takt und Leistung.", delegate { ergReiter.Waehle(ANS_SENSOREN); });
        }
        return y + h2 + MaleStartKarte(l, g, y + h2 + gap, w, gap);
    }

    // Aufgeschlüsselte Startzeit unter der Übersicht (ab v4.21): Phasen und die drei langsamsten Programme
    int MaleStartKarte(Leinwand l, Graphics g, int y, int w, int gap)
    {
        BerichtStart s = erg.Bericht.Systemstart; if (!s.Da) return 0; Font f = Mal.F(9f, false); int fh = Mal.Zeilenhoehe(g, f), x = UI.S(18), b = w - 2 * x, hb;
        using (Leinwand z = new Leinwand()) using (Bitmap bm = new Bitmap(1, 1, System.Drawing.Imaging.PixelFormat.Format32bppRgb)) using (Graphics gm = Graphics.FromImage(bm)) hb = MaleStartBalken(z, gm, s, 0, 0, b); if (hb == 0) return 0;
        string prog = ""; for (int i = 0; i < s.Bremsen.Count && i < 3; i++) prog += (i > 0 ? ", " : "") + s.Bremsen[i].Key + " " + Mal.Zahl(s.Bremsen[i].Value, 1) + " s"; string hin = StartHinweis(s); if (hin.Length > 0) prog = hin; else if (prog.Length > 0) prog = "Am längsten im Autostart: " + prog;
        int hp = prog.Length > 0 ? Mal.AbsatzHoehe(g, prog, f, b, 2) + UI.S(8) : 0; Rectangle k = new Rectangle(0, y, w, UI.S(48) + hb + hp + UI.S(16)), r = Mal.KarteMitTitel(g, k, "Systemstart in " + Mal.Zahl(s.Gesamt, 1) + " s", "");
        Diagramm.Verweis(l, g, "Einzelheiten", r.Right, k.Y + UI.S(16), "Systemstart", "Öffnet die Seite Systemstart in den Details: Bedeutung der Phasen und alle Programme mit langem Start.", delegate { ZeigeDetail(DetailIndex("Systemstart")); });
        if (s.BisDesktop > 0) { string d = "Desktop sichtbar nach " + Mal.Zahl(s.BisDesktop, 1) + " s"; int dx = r.X + Mal.Breite(g, "Systemstart in " + Mal.Zahl(s.Gesamt, 1) + " s", Mal.F(11f, true)) + UI.S(14); Mal.Zeile(g, d, f, UI.Muted, new Rectangle(dx, k.Y + UI.S(16), r.Right - UI.S(90) - dx, fh), -1); }
        MaleStartBalken(l, g, s, r.X, r.Y, b); if (prog.Length > 0) Mal.Absatz(g, prog, f, hin.Length > 0 ? UI.Warn : UI.Muted, r.X, r.Y + hb + UI.S(8), b, 2);
        return k.Height + gap;
    }

    void MaleGesamt(Leinwand l, Graphics g, Rectangle r)
    {
        bool punkte = erg.Score > 0; double ganz = erg.Ganz;
        Rectangle i = Mal.KarteMitTitel(g, r, "Gesamt", "");
        // Veränderung zum letzten Lauf mit Benchmark
        if (punkte && erg.VorBench != null)
        {
            double alt = erg.VorBench.OverallScore, d = alt > 0 ? (erg.Score - alt) / alt * 100 : 0; string t = Mal.Abstand(erg.Score, alt); Size m = Mal.PilleMass(g, t);
            Rectangle p = Mal.Pille(g, t, d >= 1 ? "ok" : d <= -5 ? "warn" : "skip", r.Right - UI.S(18) - m.Width, r.Y + UI.S(13));
            l.Treffer(p, "Veränderung", "Veränderung der Punktzahl gegenüber der Prüfung vom " + DatumKurz(erg.VorBench.Datum) + " (" + Mal.Zahl(alt, 0) + " Punkte).", delegate { ergReiter.Waehle(ANS_VERLAUF); });
        }
        List<double> xs = new List<double>(), ys = new List<double>(); DateTime erster = DateTime.MinValue;
        // Immer alle Läufe (ab v4.26): Bis v4.25 endete die Linie beim gezeigten Lauf, beim ältesten fehlte sie und mit ihr der Weg zum Verlauf
        int gezeigt = -1; foreach (DbEntry e in erg.Laeufe) { DateTime t = DatumVon(e.Datum); if (e.OverallScore <= 0 || t == DateTime.MinValue) continue; if (xs.Count == 0) erster = t; if (erg.Eintrag != null && e.Path == erg.Eintrag.Path) gezeigt = xs.Count; xs.Add((t - erster).TotalDays); ys.Add(e.OverallScore); }
        bool mini = xs.Count >= 2; int unten = mini ? UI.S(88) : 0;
        int d0 = Math.Min(i.Width, i.Height - unten - UI.S(4)); d0 = Math.Min(d0, UI.S(200));
        RectangleF b = new RectangleF(i.X + (i.Width - d0) / 2f, i.Y, d0, d0);
        Mal.Bogen(g, b, d0 * 0.095f, double.IsNaN(ganz) ? 0 : ganz / 150 * l.Anteil, UI.Accent, double.IsNaN(ganz) ? double.NaN : 100.0 / 150);
        int my = (int)(b.Y + d0 * 0.32f), hz = Mal.Zeilenhoehe(g, Mal.F(24f, true)), hk = Mal.Zeilenhoehe(g, Mal.F(9.5f, false));
        if (punkte)
        {
            Mal.Zeile(g, Mal.Zahl(Math.Round(erg.Score * l.Anteil), 0), Mal.F(24f, true), UI.Text, new Rectangle((int)b.X, my, d0, hz), 0);
            Mal.Zeile(g, "Punkte", Mal.F(9.5f, false), UI.Muted, new Rectangle((int)b.X, my + hz, d0, hk), 0);
        }
        else Mal.Zeile(g, "ohne Punktzahl", Mal.F(11f, true), UI.Muted, new Rectangle((int)b.X, my + UI.S(10), d0, hz), 0);
        int ty = (int)(b.Y + d0 * 0.78f);
        if (!double.IsNaN(ganz)) { Mal.Zeile(g, Mal.Zahl(ganz * l.Anteil, 0) + " %", Mal.F(11f, true), UI.Accent, new Rectangle((int)b.X, ty, d0, UI.S(22)), 0); Mal.Zeile(g, "der Referenz", Mal.F(9f, false), UI.Muted, new Rectangle((int)b.X, ty + UI.S(21), d0, hk), 0); }
        else Mal.Zeile(g, punkte ? "ohne Vergleich" : "kein Benchmark", Mal.F(9f, false), UI.Muted, new Rectangle((int)b.X, ty + UI.S(6), d0, hk), 0);
        string erkl = punkte ? "Punktzahl aus Prozessor (alle Kerne), Grafik (Rendertest) und Arbeitsspeicher (Lesen); Prozessor und Grafik zählen doppelt." : "Diese Prüfung enthält keinen Benchmark, deshalb gibt es keine Punktzahl.";
        if (!double.IsNaN(ganz)) erkl += " Der Bogen zeigt den Abstand zur Referenz, der Strich steht bei 100 %" + (erg.RefName.Length > 0 ? " = " + erg.RefName : "") + ". Unter 100 % heißt langsamer als die Referenz, nicht defekt. Ein Klick wählt eine andere Referenz.";
        l.Treffer(Rectangle.Round(b), double.IsNaN(ganz) ? "" : "Referenz wählen", erkl, double.IsNaN(ganz) ? null : (Action)delegate { ZeigeReferenzMenue(); });
        if (mini)
        {
            int zy = i.Bottom - unten + UI.S(6); Rectangle f = new Rectangle(i.X - UI.S(6), zy - UI.S(2), i.Width + UI.S(12), unten);
            Mal.Text(g, String.Format("{0} Prüfungen seit {1}", xs.Count, TagText(erster)), Mal.F(9f, false), UI.Muted, i.X, zy);
            Diagramm.Mini(g, new Rectangle(i.X, zy + UI.S(18), i.Width, unten - UI.S(26)), xs, ys, UI.Accent, double.NaN, gezeigt);
            l.Treffer(f, "Miniverlauf", "Öffnet den Verlauf aller Prüfungen dieses Geräts." + (gezeigt >= 0 ? " Der Punkt markiert die gezeigte Prüfung." : ""), delegate { ergReiter.Waehle(ANS_VERLAUF); });
        }
    }

    void MaleSchaubild(Leinwand l, Graphics g, Rectangle r, bool brett)
    {
        Rectangle i = Mal.KarteMitTitel(g, r, ErgFremd ? erg.Name + " auf einen Blick" : "Dieser PC auf einen Blick", "");
        // Pillen mit der Zahl der Befunde, von rechts nach links
        int px = r.Right - UI.S(18), py = r.Y + UI.S(13);
        Action<string, string, int> pille = delegate(string text, string stufe, int ziel)
        {
            Size m = Mal.PilleMass(g, text); px -= m.Width; Rectangle p = Mal.Pille(g, text, stufe, px, py); px -= UI.S(6);
            l.Treffer(p, "Pille " + stufe, "Öffnet die Ansicht Befunde.", delegate { ergBefund = Math.Max(0, ziel); ergReiter.Waehle(ANS_BEFUNDE); });
        };
        if (erg.NK < 0) { Size m = Mal.PilleMass(g, "Befunde nicht gespeichert"); Mal.Pille(g, "Befunde nicht gespeichert", "skip", px - m.Width, py); }
        else if (erg.NK + erg.NW + erg.NI == 0) { Size m = Mal.PilleMass(g, "Keine Auffälligkeiten"); Mal.Pille(g, "Keine Auffälligkeiten", "ok", px - m.Width, py); }
        else
        {
            if (erg.NI > 0) pille(erg.NI == 1 ? "1 Hinweis" : erg.NI + " Hinweise", "info", ErsterBefund("INFO"));
            if (erg.NW > 0) pille(erg.NW == 1 ? "1 Warnung" : erg.NW + " Warnungen", "warn", ErsterBefund("WARNUNG"));
            if (erg.NK > 0) pille(erg.NK == 1 ? "1 kritisch" : erg.NK + " kritisch", "crit", ErsterBefund("KRITISCH"));
        }

        string[] g4 = new string[] { "CPU", "RAM", "Laufwerke", "GPU" }; Dictionary<string, Hauptwert> h = new Dictionary<string, Hauptwert>(); Dictionary<string, bool> an = new Dictionary<string, bool>();
        foreach (string s in g4) { h[s] = HauptwertFuer(s); an[s] = h[s].Da; }
        int gap = UI.S(14), kw = brett ? Math.Min(UI.S(220), i.Width * 25 / 100) : (i.Width - gap) / 2, kh = Math.Min(UI.S(134), (i.Height - gap) / 2), oben = i.Y + (i.Height - 2 * kh - gap) / 2;
        Dictionary<string, Rectangle> k = BauteilKacheln(i, oben, kw, kh, gap), lage = brett ? MaleBrett(g, i, k, an, RamModule()) : null;
        foreach (string s in g4)
        {
            string gruppe = s; Hauptwert v = h[s]; Rectangle t = k[s]; MaleHauptkachel(g, t, v, l.Anteil);
            string tipp = (v.Geraet.Length > 0 ? v.Geraet + ". " : "") + (double.IsNaN(v.Pct) ? "" : Mal.Zahl(v.Pct, 0) + " % der Referenz, " + RatingWord(v.Pct) + ". ") + (v.Da ? "Öffnet alle Messwerte dieser Komponente." : "In dieser Prüfung nicht gemessen.");
            l.Treffer(t, "Kachel " + s, tipp, v.Da ? (Action)delegate { ergKomponente = gruppe; ergReiter.Waehle(ANS_MESSWERTE); } : null);
        }
        MaleWarnzeichen(l, g, erg.Infos, lage, k, delegate(int ziel) { ergBefund = ziel; ergReiter.Waehle(ANS_BEFUNDE); });
    }

    // ---------------------------------------------------- Zeichnung des Mainboards (ab v4.23 auch auf der Startseite)
    static readonly string[] Bauteile = new string[] { "CPU", "RAM", "Laufwerke", "GPU" };

    // Vier Kacheln: links Prozessor und Laufwerke, rechts Arbeitsspeicher und Grafik; dazwischen bleibt Platz für das Mainboard
    static Dictionary<string, Rectangle> BauteilKacheln(Rectangle i, int oben, int kw, int kh, int gap)
    {
        Dictionary<string, Rectangle> k = new Dictionary<string, Rectangle>();
        k["CPU"] = new Rectangle(i.X, oben, kw, kh); k["RAM"] = new Rectangle(i.Right - kw, oben, kw, kh); k["Laufwerke"] = new Rectangle(i.X, oben + kh + gap, kw, kh); k["GPU"] = new Rectangle(i.Right - kw, oben + kh + gap, kw, kh);
        return k;
    }

    // Mainboard zwischen den Kacheln mit einer Linie von jeder Kachel zu ihrem Bauteil; liefert die Lage der Bauteile
    static Dictionary<string, Rectangle> MaleBrett(Graphics g, Rectangle i, Dictionary<string, Rectangle> k, Dictionary<string, bool> an, int riegel)
    {
        Rectangle erste = k["CPU"]; int kw = erste.Width, frei = i.Width - 2 * kw, abstand = Math.Min(UI.S(34), frei / 8);
        Rectangle br = new Rectangle(i.X + kw + abstand, erste.Y - UI.S(2), frei - 2 * abstand, k["Laufwerke"].Bottom - erste.Y + UI.S(4));
        Dictionary<string, Rectangle> lage = Diagramm.Mainboard(g, br, an, riegel);
        foreach (string s in Bauteile)
        {
            Rectangle b = lage[s], t = k[s]; bool links = s == "CPU" || s == "Laufwerke"; int ty = s == "CPU" || s == "RAM" ? b.Y + b.Height / 4 : b.Y + b.Height / 2; ty = Math.Max(t.Y + UI.S(12), Math.Min(t.Bottom - UI.S(12), ty));
            int bx = links ? b.X : s == "RAM" ? b.Right - b.Width / 5 : b.Right, by = b.Y + b.Height / 2; if (s == "CPU" || s == "RAM") by = ty;
            using (Pen n = new Pen(an[s] ? Mal.Komponente(s) : UI.Muted, UI.SF(1.5f)))
            {
                if (Math.Abs(by - ty) < 2) g.DrawLine(n, links ? t.Right : t.X, ty, bx, ty);
                else { int mx = ((links ? t.Right : t.X) + bx) / 2; g.DrawLines(n, new Point[] { new Point(links ? t.Right : t.X, ty), new Point(mx, ty), new Point(mx, by), new Point(bx, by) }); }
            }
        }
        return lage;
    }

    // Je Bauteil ein Warnzeichen für den dringlichsten Befund: am Bauteil der Zeichnung, ohne Zeichnung an der Kachel
    static void MaleWarnzeichen(Leinwand l, Graphics g, List<BefundInfo> infos, Dictionary<string, Rectangle> lage, Dictionary<string, Rectangle> k, Action<int> klick)
    {
        foreach (string s in Bauteile)
            for (int n = 0; n < infos.Count; n++)
            {
                BefundInfo f = infos[n]; if (!f.Wichtig || f.Komponente != s) continue;
                int ziel = n; Rectangle b = lage != null ? lage[s] : k[s]; Rectangle z = Diagramm.Warnzeichen(g, b.Right - (lage != null ? 0 : UI.S(14)), b.Y + (lage != null ? 0 : UI.S(14)), f.Stufe);
                Leinwand.Feld fe = l.Treffer(z, "Warnzeichen " + s, f.Text, delegate { klick(ziel); }); fe.Radius = 20; break;
            }
    }

    int ErsterBefund(string stufe) { for (int i = 0; i < erg.Infos.Count; i++) if (erg.Infos[i].Stufe == stufe) return i; return 0; }

    // Zahl der Speichermodule aus dem Bericht; ohne Angabe zwei (nur für das Schaubild)
    int RamModule()
    {
        BerichtAbschnitt a = erg.Bericht.Abschnitt("Arbeitsspeicher"); BerichtBlock t = a != null ? a.Tabelle("Steckplatz") : null;
        return t != null && t.Zeilen.Count > 0 ? t.Zeilen.Count : 2;
    }

    void MaleHauptkachel(Graphics g, Rectangle r, Hauptwert v, double anteil)
    {
        Mal.Flaeche(g, r, Mal.Kachel, 8); Mal.Rand(g, r, UI.Line, 8, 1f);
        int p = UI.S(14), x = r.X + p, w = r.Width - 2 * p, h1 = Mal.Zeilenhoehe(g, Mal.F(9.5f, false)), h2 = Mal.Zeilenhoehe(g, Mal.F(17f, true)), h3 = Mal.Zeilenhoehe(g, Mal.F(9f, false)); int hp = UI.S(22);
        bool pct = v.Da && !double.IsNaN(v.Pct); int summe = h1 + h2 + h3 + (pct ? hp : 0), y = r.Y + Math.Max(UI.S(6), (r.Height - summe) / 2);
        Mal.Symbol(g, Mal.KomponenteSymbol(v.Gruppe), 10f, v.Da ? Mal.Komponente(v.Gruppe) : UI.Muted, new Rectangle(x, y, UI.S(16), h1));
        Mal.Zeile(g, GruppenName(v.Gruppe), Mal.F(9.5f, false), UI.Muted, new Rectangle(x + UI.S(22), y, w - UI.S(22), h1), -1); y += h1;
        if (!v.Da)
        {
            Mal.Absatz(g, v.Geraet.Length > 0 ? v.Geraet : "keine Angabe", Mal.F(10f, true), UI.Text, x, y + UI.S(4), w, 2);
            Mal.Zeile(g, "nicht gemessen", Mal.F(9f, false), UI.Muted, new Rectangle(x, r.Bottom - p - h3, w, h3), -1); return;
        }
        Mal.Zeile(g, v.Zahl, Mal.F(17f, true), UI.Text, new Rectangle(x - 1, y, w, h2), -1); y += h2;
        Mal.Zeile(g, v.Einheit, Mal.F(9f, false), UI.Muted, new Rectangle(x, y, w, h3), -1); y += h3;
        if (pct)
        {
            string t = Mal.Zahl(v.Pct, 0) + " %"; int tw = Math.Max(UI.S(42), Mal.Breite(g, t, Mal.F(9.5f, true)) + UI.S(8)), bh = UI.S(8);
            // Spur bis 125 %, bei schnelleren Komponenten bis zum Wert: Der Strich bei 100 % bleibt immer sichtbar
            double max = Math.Max(125, v.Pct * 1.04); Mal.Balken(g, new Rectangle(x, y + (hp - bh) / 2 + UI.S(3), w - tw - UI.S(4), bh), v.Pct / max * anteil, Mal.Komponente(v.Gruppe), 100 / max);
            Mal.Zeile(g, t, Mal.F(9.5f, true), UI.Text, new Rectangle(r.Right - p - tw, y + UI.S(3), tw, hp), 1);
        }
    }

    // Drei Karten: Eignung nach Einsatz; entfällt ohne Referenzwerte
    int MaleProfile(Leinwand l, Graphics g, int y, int w, int gap)
    {
        double st = RefPct("CPU", "Einzelkern"), mt = RefPct("CPU", "Mehrkern"), gpu = RefPct("GPU", "Rendertest"), lat = RefPct("RAM", "Latenz"), lesen = RefPct("RAM", "Lesen"), r1 = RefPct("Laufwerke", "4K zufällig QD1"), sr = RefPct("Laufwerke", "seq. lesen");
        double[] p = new double[] {
            Profil(new double[] { 0.7, 0.2, 0.1 }, new double[] { gpu, st, lesen }),
            Profil(new double[] { 0.45, 0.35, 0.2 }, new double[] { r1, st, lat }),
            Profil(new double[] { 0.6, 0.15, 0.1, 0.1, 0.05 }, new double[] { mt, lesen, sr, gpu, st }) };
        if (double.IsNaN(p[0]) && double.IsNaN(p[1]) && double.IsNaN(p[2])) return 0;
        string[] n = new string[] { "Gaming", "Büro und Desktop", "Workstation" }, s = new string[] { "\uE7FC", "\uE821", "\uE950" };
        string[] t = new string[] { "70 % Grafik, 20 % Prozessor", "45 % Laufwerk, 35 % Prozessor", "60 % Prozessor, 15 % Speicher" };
        string[] lang = new string[] { "Rendertest 70 %, Prozessor ein Kern 20 %, Arbeitsspeicher Lesen 10 %.", "Laufwerk 4K-Zufallszugriff 45 %, Prozessor ein Kern 35 %, Latenz des Arbeitsspeichers 20 %.", "Prozessor alle Kerne 60 %, Arbeitsspeicher Lesen 15 %, Laufwerk Lesen 10 %, Rendertest 10 %, Prozessor ein Kern 5 %." };
        int kw = (w - 2 * gap) / 3, kh = UI.S(92);
        for (int i = 0; i < 3; i++)
        {
            Rectangle r = new Rectangle(i * (kw + gap), y, i == 2 ? w - 2 * (kw + gap) : kw, kh); Mal.Karte(g, r);
            Rectangle q = new Rectangle(r.X + UI.S(16), r.Y + (kh - UI.S(42)) / 2, UI.S(42), UI.S(42)); Mal.Flaeche(g, q, UI.AccentSoft, 8); Mal.Symbol(g, s[i], 14f, UI.Accent, q);
            int x = q.Right + UI.S(14), b = r.Right - UI.S(16) - x, h1 = Mal.Zeilenhoehe(g, Mal.F(14f, true)), h2 = Mal.Zeilenhoehe(g, Mal.F(9f, false)), ty = r.Y + (kh - h1 - h2 - UI.S(20)) / 2; bool da = !double.IsNaN(p[i]);
            string z = da ? Mal.Zahl(p[i] * l.Anteil, 0) + " %" : ""; int zw = Mal.Breite(g, z, Mal.F(14f, true)) + UI.S(2);
            Mal.Zeile(g, z, Mal.F(14f, true), UI.Text, new Rectangle(x + b - zw, ty, zw, h1), 1);
            string name = n[i]; if (i == 1) foreach (string kurz in new string[] { "Büro, Desktop", "Büro" }) if (Mal.Breite(g, name, Mal.F(10.5f, true)) > b - zw - UI.S(6)) name = kurz;
            Mal.Zeile(g, name, Mal.F(10.5f, true), UI.Text, new Rectangle(x, ty, b - zw - UI.S(6), h1), -1);
            if (da) { double max = Math.Max(125, p[i] * 1.04); Mal.Balken(g, new Rectangle(x, ty + h1 + UI.S(5), b, UI.S(8)), p[i] / max * l.Anteil, UI.Accent, 100 / max); }
            Mal.Zeile(g, da ? t[i] : "nicht alle Teile gemessen", Mal.F(9f, false), UI.Muted, new Rectangle(x, ty + h1 + UI.S(19), b, h2), -1);
            l.Treffer(r, "", "Prozent der Referenz, gewichtet nach Einsatz. " + lang[i], null);
        }
        return kh + gap;
    }

    // Zuverlässigkeit, Systemstart, Verbrauch und Verschleiß (ab v4.20, bis dahin nur im HTML-Bericht). Was nicht gemessen
    // wurde, bekommt keine Karte.
    int MaleKennzahlen(Leinwand l, Graphics g, int y, int w, int gap)
    {
        List<object[]> k = new List<object[]>(); LaufBericht b = erg.Bericht; System.Text.RegularExpressions.Match m = Finde(b.Zuverlaessigkeit, @"^([\d,]+) von 10(?: \((.+?)\))?");
        if (m.Success)
        {
            double z = LaufBericht.ZahlDe(m.Groups[1].Value); int a = AbschnittIndex("Absturzabbilder");
            k.Add(new object[] { UI.IcoShield, "Zuverlässigkeit", Mal.Zahl(z, 1) + " von 10", m.Groups[2].Success ? m.Groups[2].Value : "Index von Windows", z >= 8 ? "ok" : z >= 5 ? "warn" : "crit", "Stabilitätsindex von Windows: Er sinkt bei Abstürzen, Fehlern und fehlgeschlagenen Updates und steigt mit jedem Tag ohne Fehler. " + (b.ZuverlaessigkeitGruende.Length > 0 ? "Zuletzt: " + b.ZuverlaessigkeitGruende + ". " : "") + "Öffnet den Abschnitt in den Details.", a < 0 ? null : (Action)delegate { ZeigeDetail(a); } });
        }
        BerichtStart s = b.Systemstart;
        if (s.Da)
        {
            int a = DetailIndex("Systemstart"); string t = s.Bremsen.Count > 0 ? "am längsten: " + s.Bremsen[0].Key : double.IsNaN(s.Bios) ? "bis zur Bereitschaft" : "davon BIOS " + Mal.Zahl(s.Bios, 1) + " s";
            k.Add(new object[] { UI.IcoSpeed, "Systemstart", Mal.Zahl(s.Gesamt, 1) + " s", t, "", "Dauer des letzten vollständigen Starts bis zur Bereitschaft, laut Windows. Die Aufteilung steht unten auf dieser Seite und in den Details.", a < 0 ? null : (Action)delegate { ZeigeDetail(a); } });
        }
        VerbrauchStufe voll = EnergieStufe(false), leer = EnergieStufe(true);
        if (voll.Da || leer.Da) k.Add(new object[] { UI.IcoBlitz, voll.Da ? "Verbrauch unter Last" : "Verbrauch im Leerlauf", "~" + Mal.Zahl((voll.Da ? voll : leer).AC, 0) + " W", voll.Da && leer.Da ? "geschätzt, leer ~" + Mal.Zahl(leer.AC, 0) + " W" : "geschätzt", "", "Geschätzt aus der gemessenen Leistung von Prozessor und Grafik. Öffnet die Ansicht Energie mit Aufschlüsselung und Stromkosten.", (Action)delegate { ergReiter.Waehle(ANS_ENERGIE); } });
        List<BerichtAkku> akku = b.Akkus; string av = ""; if (akku.Count > 0) foreach (string[] z in akku[0].Angaben) if (z[0] == "Verschleiß") av = z[1];
        if (av.Length > 0) { double v = LaufBericht.ErsteZahl(av); bool wid = akku[0].Widerspruch; k.Add(new object[] { UI.IcoBlitz, "Akku, Verschleiß", av, wid ? "Angaben widersprüchlich" : "gegenüber Neuzustand", wid ? "warn" : v >= 50 ? "crit" : v >= 30 ? "warn" : "ok", "Verlust an Kapazität gegenüber dem Neuzustand. Öffnet den Verlauf in der Ansicht Energie.", (Action)delegate { ergReiter.Waehle(ANS_ENERGIE); } }); }
        KeyValuePair<string, double>? d = b.HoechsterVerschleiss();
        if (d != null && k.Count < 5) { int a = AbschnittIndex("Datenträger und Volumes"); double v = d.Value.Value; k.Add(new object[] { UI.IcoDisk, "Laufwerke, Verschleiß", Mal.Zahl(v, 0) + " %", b.SmartGiltFuer.Length > 0 ? "laut SMART" : v < 0.5 ? "alle auslesbaren Laufwerke" : d.Value.Key, v >= 90 ? "crit" : v >= 70 ? "warn" : "ok", (b.SmartGiltFuer.Length > 0 ? b.SmartGiltFuer + ": Windows meldet einen deutlich höheren Verschleiß als SMART, es gilt SMART. " : "") + "Höchster Verschleiß aller Laufwerke, 100 % heißt: Die vom Hersteller zugesagte Schreibmenge ist erreicht. Öffnet den Abschnitt in den Details.", a < 0 ? null : (Action)delegate { ZeigeDetail(a); } }); }
        if (k.Count == 0) return 0;
        int sp = w < UI.S(900) && k.Count > 3 ? (k.Count + 1) / 2 : k.Count, kh = UI.S(92);
        for (int i = 0; i < k.Count; i++)
        {
            int n = i / sp, inZeile = Math.Min(sp, k.Count - n * sp), kw = (w - (inZeile - 1) * gap) / inZeile, sx = i % sp; Rectangle r = new Rectangle(sx * (kw + gap), y + n * (kh + gap), sx == inZeile - 1 ? w - sx * (kw + gap) : kw, kh); Mal.Karte(g, r);
            Color v = UI.Accent, h = UI.AccentSoft; if ((string)k[i][4] == "warn" || (string)k[i][4] == "crit") UI.BadgeColors((string)k[i][4], out v, out h); Rectangle q = new Rectangle(r.X + UI.S(14), r.Y + (kh - UI.S(38)) / 2, UI.S(38), UI.S(38)); Mal.Flaeche(g, q, h, 8); Mal.Symbol(g, (string)k[i][0], 12.5f, v, q);
            int x = q.Right + UI.S(12), b2 = r.Right - UI.S(12) - x, h1 = Mal.Zeilenhoehe(g, Mal.F(9f, false)), h2 = Mal.Zeilenhoehe(g, Mal.F(14f, true)), ty = r.Y + (kh - 2 * h1 - h2) / 2;
            Mal.Zeile(g, (string)k[i][1], Mal.F(9f, false), UI.Muted, new Rectangle(x, ty, b2, h1), -1); Mal.Zeile(g, (string)k[i][2], Mal.F(14f, true), UI.Text, new Rectangle(x - 1, ty + h1, b2, h2), -1); Mal.Zeile(g, (string)k[i][3], Mal.F(9f, false), UI.Muted, new Rectangle(x, ty + h1 + h2, b2, h1), -1);
            l.Treffer(r, "Kennzahl " + (string)k[i][1], (string)k[i][5], (Action)k[i][6]);
        }
        return ((k.Count + sp - 1) / sp) * (kh + gap);
    }

    void MaleZuTun(Leinwand l, Graphics g, Rectangle r, int zeilen)
    {
        Rectangle i = Mal.KarteMitTitel(g, r, "Was zu tun ist", "");
        if (erg.Infos.Count > 0) Diagramm.Verweis(l, g, erg.Infos.Count == 1 ? "Zum Befund" : "Alle " + erg.Infos.Count + " Befunde", i.Right, r.Y + UI.S(16), "Alle Befunde", "Öffnet die Ansicht Befunde.", delegate { ergReiter.Waehle(ANS_BEFUNDE); });
        int y = i.Y;
        if (erg.Wichtig == 0)
        {
            string t = erg.NK < 0 ? "Die Befunde dieser Prüfung sind nicht gespeichert." : erg.NK + erg.NW > 0 ? "Die Texte der Befunde sind bei dieser Prüfung nicht gespeichert." : erg.NI > 0 ? "Keine kritischen Befunde und keine Warnungen. " + (erg.NI == 1 ? "1 Hinweis steht" : erg.NI + " Hinweise stehen") + " unter Befunde." : "Keine kritischen Befunde, keine Warnungen und keine Hinweise.";
            bool gut = erg.NK == 0 && erg.NW == 0; Rectangle q = new Rectangle(i.X, y, UI.S(36), UI.S(36)); Mal.Marke(g, gut ? UI.IcoCheck : UI.IcoInfo, gut ? "ok" : "skip", q);
            Mal.Absatz(g, t, Mal.F(9.5f, false), UI.Text, q.Right + UI.S(12), y + UI.S(8), i.Right - q.Right - UI.S(12), 3); return;
        }
        int gezeigt = 0;
        for (int n = 0; n < erg.Infos.Count && gezeigt < zeilen; n++)
        {
            BefundInfo b = erg.Infos[n]; if (!b.Wichtig || b.Kopf != null) continue;
            Rectangle z = new Rectangle(i.X, y, i.Width, UI.S(60)); Mal.Flaeche(g, z, Mal.Kachel, 8);
            Rectangle q = new Rectangle(z.X + UI.S(12), z.Y + UI.S(12), UI.S(36), UI.S(36)); Mal.Marke(g, b.Symbol, b.StufeFarbe, q);
            int x = q.Right + UI.S(12), tw = z.Right - UI.S(34) - x, h1 = Mal.Zeilenhoehe(g, Mal.F(9.5f, true)), h2 = Mal.Zeilenhoehe(g, Mal.F(9f, false)), ty = z.Y + (z.Height - h1 - h2) / 2;
            Mal.Zeile(g, b.Titel, Mal.F(9.5f, true), UI.Text, new Rectangle(x, ty, tw, h1), -1);
            Mal.Zeile(g, (b.Folgen.Count > 0 ? FolgenText(b.Folgen.Count) + ". " : "") + (b.Schritte.Length > 0 ? b.Schritte[0] : b.Bereich), Mal.F(9f, false), UI.Muted, new Rectangle(x, ty + h1, tw, h2), -1);
            Mal.Symbol(g, "\uE76C", 8f, UI.Accent, new Rectangle(z.Right - UI.S(28), z.Y, UI.S(16), z.Height));
            int ziel = n; l.Treffer(z, "Befund " + n, b.StufeWort + ", " + b.Bereich + ": " + b.Text, delegate { ergBefund = ziel; ergReiter.Waehle(ANS_BEFUNDE); });
            y += UI.S(70); gezeigt++;
        }
    }
}
