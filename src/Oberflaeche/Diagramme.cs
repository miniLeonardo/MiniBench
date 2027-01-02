// Diagramme für Ergebnis und Vergleich (ab v4.19): Zeitkurven mit gemeinsamem Zeiger, kleine Verläufe, Knöpfe und Verweise
// auf einer Leinwand und das Schaubild des Mainboards. Farben und Schrift kommen aus Mal.
public static class Diagramm
{
    // ---------------------------------------------------- Bedienelemente auf der Leinwand
    public static Rectangle Knopf(Leinwand l, Graphics g, string text, int x, int y, bool haupt, string name, string tipp, Action klick)
    {
        Font f = Mal.F(9.75f, haupt); Rectangle r = new Rectangle(x, y, Mal.Breite(g, text, f) + UI.S(30), Mal.Zeilenhoehe(g, f) + UI.S(16));
        if (haupt) Mal.Flaeche(g, r, UI.Accent, 7); else { Mal.Flaeche(g, r, Mal.Kachel, 7); Mal.Rand(g, r, UI.Line, 7, 1f); }
        Mal.Zeile(g, text, f, haupt ? UI.OnAccent : UI.Text, r, 0);
        l.Treffer(r, name, tipp, klick); return r;
    }
    // Umschalter mit zwei oder mehr Möglichkeiten; liefert die rechte Kante
    public static Rectangle Wahl(Leinwand l, Graphics g, string text, bool an, int x, int y, string name, string tipp, Action klick)
    {
        Font f = Mal.F(9.5f, true); Rectangle r = new Rectangle(x, y, Mal.Breite(g, text, f) + UI.S(26), Mal.Zeilenhoehe(g, f) + UI.S(14));
        Mal.Flaeche(g, r, an ? UI.Accent : UI.Panel, 7); if (!an) Mal.Rand(g, r, UI.Line, 7, 1f);
        Mal.Zeile(g, text, f, an ? UI.OnAccent : UI.Text, r, 0); l.Treffer(r, name, tipp, klick); return r;
    }
    // Verweis, rechtsbündig an der Stelle rechts
    public static Rectangle Verweis(Leinwand l, Graphics g, string text, int rechts, int y, string name, string tipp, Action klick)
    {
        Font f = Mal.F(9f, false); int w = Mal.Breite(g, text, f), h = Mal.Zeilenhoehe(g, f); Rectangle r = new Rectangle(rechts - w, y, w, h);
        Mal.Text(g, text, f, UI.Accent, r.X, r.Y); Leinwand.Feld t = l.Treffer(Rectangle.Inflate(r, UI.S(6), UI.S(4)), name, tipp, klick); t.Radius = 5; return r;
    }

    // Kachel mit Beschriftung und Wert
    public static void Kachel(Graphics g, Rectangle r, string name, string wert) { Kachel(g, r, name, wert, Mal.Kachel); }
    public static void Kachel(Graphics g, Rectangle r, string name, string wert, Color grund)
    {
        Mal.Flaeche(g, r, grund, 7); int p = UI.S(12), h1 = Mal.Zeilenhoehe(g, Mal.F(9f, false)), h2 = Mal.Zeilenhoehe(g, Mal.F(10f, true)), y = r.Y + (r.Height - h1 - h2 - UI.S(2)) / 2;
        Mal.Zeile(g, name, Mal.F(9f, false), UI.Muted, new Rectangle(r.X + p, y, r.Width - 2 * p, h1), -1);
        Mal.Zeile(g, wert, Mal.F(10f, true), UI.Text, new Rectangle(r.X + p, y + h1 + UI.S(2), r.Width - 2 * p, h2), -1);
    }
    // Kacheln in Spalten; liefert die Höhe. mind: gewünschte Mindestbreite einer Kachel
    public static int Kacheln(Leinwand l, Graphics g, List<string[]> paare, int x, int y, int w, int mind) { return Kacheln(l, g, paare, x, y, w, mind, Mal.Kachel); }
    public static int Kacheln(Leinwand l, Graphics g, List<string[]> paare, int x, int y, int w, int mind, Color grund)
    {
        if (paare.Count == 0) return 0;
        int gap = UI.S(10), sp = Math.Max(1, Math.Min(paare.Count, (w + gap) / (mind + gap))), kw = (w - (sp - 1) * gap) / sp, kh = UI.S(58), z = (paare.Count + sp - 1) / sp;
        for (int i = 0; i < paare.Count; i++)
        {
            Rectangle r = new Rectangle(x + (i % sp) * (kw + gap), y + (i / sp) * (kh + gap), kw, kh); Kachel(g, r, paare[i][0], paare[i][1], grund);
            if (Mal.Breite(g, paare[i][1], Mal.F(10f, true)) > kw - UI.S(24)) l.Treffer(r, "", paare[i][1], null);
        }
        return z * kh + (z - 1) * gap;
    }

    // Leere Fläche mit einem Satz, was fehlt
    public static int Leer(Graphics g, Rectangle r, string text)
    {
        int p = UI.S(12); return Mal.Absatz(g, text, Mal.F(9.5f, false), UI.Muted, r.X, r.Y, Math.Min(r.Width, UI.S(720)), 0) + p;
    }

    // ---------------------------------------------------- Kurven
    public static void Bereich(List<KurvenReihe> reihen, double grenze, bool abNull, int teile, out double y0, out double y1, out double schritt)
    {
        double a = double.MaxValue, b = double.MinValue;
        foreach (KurvenReihe r in reihen) foreach (double v in r.Y) if (!double.IsNaN(v)) { if (v < a) a = v; if (v > b) b = v; }
        if (a > b) { a = 0; b = 1; }
        if (abNull) a = Math.Min(0, a);
        if (!double.IsNaN(grenze)) b = Math.Max(b, grenze + (grenze - a) * 0.03);
        if (b - a < 1e-6) { b += 1; if (!abNull) a -= 1; }
        // kleinster runder Schritt, mit dem höchstens teile + 1 Felder entstehen
        schritt = Mal.Schritt((b - a) / (teile + 1)); while (Math.Ceiling(b / schritt - 1e-9) - Math.Floor(a / schritt + 1e-9) > teile + 1) schritt = Mal.Schritt(schritt * 1.01);
        y0 = Math.Floor(a / schritt + 1e-9) * schritt; y1 = Math.Ceiling(b / schritt - 1e-9) * schritt;
        if (y1 - y0 < schritt * 1.5) y1 = y0 + 2 * schritt;
    }

    // Legende rechtsbündig; reicht der Platz nicht, entfallen erst die Höchstwerte
    public static void Legende(Graphics g, List<KurvenReihe> reihen, int links, int rechts, int y)
    {
        Font f = Mal.F(9f, false); int h = Mal.Zeilenhoehe(g, f); string[] t = new string[reihen.Count];
        for (int versuch = 0; versuch < 2; versuch++)
        {
            int summe = 0;
            for (int i = 0; i < t.Length; i++) { double m = reihen[i].Max; t[i] = reihen[i].Name + (versuch == 0 && !double.IsNaN(m) ? " max. " + Mal.Wert(m, reihen[i].Einheit) : ""); summe += Mal.Breite(g, t[i], f) + UI.S(32); }
            if (summe <= rechts - links || versuch == 1) { int x = rechts - summe + UI.S(14); for (int i = 0; i < t.Length; i++) { Mal.Flaeche(g, new Rectangle(x, y + h / 2 - 1, UI.S(12), Math.Max(2, UI.S(3))), reihen[i].Farbe, 2); x += UI.S(18); x += Mal.Text(g, t[i], f, UI.Muted, x, y) + UI.S(14); } return; }
        }
    }

    public static void Linie(Graphics g, Rectangle p, List<double> t, List<double> y, double t0, double t1, double y0, double y1, Color c, float dicke, int fuellung)
    {
        List<PointF> l = new List<PointF>(); int letzter = -10;
        for (int i = 0; i <= t.Count; i++)
        {
            bool da = i < t.Count && i < y.Count && !double.IsNaN(y[i]);
            // Einzelne fehlende Messpunkte überbrücken, längere Lücken bleiben offen
            if (l.Count > 0 && (i == t.Count || (da && i - letzter > 4))) { Zug(g, p, l, c, dicke, fuellung); l.Clear(); }
            if (!da) continue;
            l.Add(new PointF((float)(p.X + (t[i] - t0) / Math.Max(1e-6, t1 - t0) * p.Width), (float)(p.Bottom - (y[i] - y0) / Math.Max(1e-6, y1 - y0) * p.Height))); letzter = i;
        }
    }
    static void Zug(Graphics g, Rectangle p, List<PointF> l, Color c, float dicke, int fuellung)
    {
        if (l.Count == 1) { Mal.Punkt(g, l[0].X, l[0].Y, dicke, c, Color.Empty); return; }
        PointF[] a = l.ToArray();
        if (fuellung > 0 && p.Height > 2)
            using (GraphicsPath gp = new GraphicsPath())
            {
                gp.AddLines(a); gp.AddLine(a[a.Length - 1].X, p.Bottom, a[0].X, p.Bottom); gp.CloseFigure();
                using (LinearGradientBrush b = new LinearGradientBrush(new Rectangle(p.X, p.Y - 1, Math.Max(1, p.Width), p.Height + 2), Color.FromArgb(fuellung, c), Color.FromArgb(fuellung / 8, c), LinearGradientMode.Vertical)) g.FillPath(b, gp);
            }
        using (Pen n = new Pen(c, dicke)) { n.LineJoin = LineJoin.Round; n.StartCap = LineCap.Round; n.EndCap = LineCap.Round; g.DrawLines(n, a); }
    }

    static string Achse(double v, double schritt, string einheit) { return Mal.Zahl(v, schritt >= 1 && Math.Abs(schritt - Math.Round(schritt)) < 1e-9 ? 0 : 1) + (einheit.Length > 0 ? " " + (einheit == "Bilder/s" ? "FPS" : einheit) : ""); }

    // Zeitkurven in r (mit Achsen). grenze: gestrichelte Linie mit Text darunter, NaN = ohne
    public static void Kurve(Leinwand l, Graphics g, Rectangle r, List<double> t, List<KurvenReihe> reihen, double grenze, string grenzText, bool abNull, bool achse, Func<int, string> kopf) { Kurve(l, g, r, t, reihen, grenze, grenzText, abNull, achse, kopf, null, false); }

    // Abschnitte, die gleichzeitig liefen, stehen in eigenen Zeilen untereinander; die Abkühlung zählt nicht mit
    static int Zeilen(List<KurvenAbschnitt> a, int[] zeile)
    {
        List<double> ende = new List<double>();
        for (int i = 0; i < a.Count; i++)
        {
            if (a[i].Gruppe.Length == 0) continue; int z = 0; while (z < ende.Count && ende[z] > a[i].Von + 1e-6) z++;
            if (z == ende.Count) ende.Add(0); ende[z] = a[i].Bis; zeile[i] = z;
        }
        return Math.Max(1, ende.Count);
    }
    public static int AbschnittHoehe(List<KurvenAbschnitt> a) { return a == null || a.Count == 0 ? 0 : Zeilen(a, new int[a.Count]) * UI.S(23) + UI.S(3); }

    // abschnitte: Zeiträume, die hinter der Kurve getönt sind; namen = darüber beschriftete Streifen (Höhe aus AbschnittHoehe)
    public static void Kurve(Leinwand l, Graphics g, Rectangle r, List<double> t, List<KurvenReihe> reihen, double grenze, string grenzText, bool abNull, bool achse, Func<int, string> kopf, List<KurvenAbschnitt> abschnitte, bool namen)
    {
        if (t.Count == 0 || reihen.Count == 0) return;
        int oben = r.Y; if (abschnitte != null && abschnitte.Count > 0) { if (namen) { int ah = AbschnittHoehe(abschnitte); r.Y += ah; r.Height -= ah; } } else abschnitte = null;
        Font f = Mal.F(9f, false); int zh = Mal.Zeilenhoehe(g, f); string einheit = reihen[0].Einheit;
        double y0, y1, st; Bereich(reihen, grenze, abNull, r.Height > UI.S(180) ? 4 : 2, out y0, out y1, out st);
        int links = 0;
        if (achse) { for (double v = y0; v <= y1 + st / 100; v += st) links = Math.Max(links, Mal.Breite(g, Achse(v, st, einheit), f)); links += UI.S(10); }
        Rectangle p = new Rectangle(r.X + links, r.Y, r.Width - links, r.Height - zh - UI.S(6));
        Mal.Flaeche(g, p, Mal.Grund, 6);
        if (achse) p = new Rectangle(p.X, p.Y + zh / 2, p.Width, p.Height - zh);
        Region alt = g.Clip; double t0 = t[0], t1 = t[t.Count - 1]; if (t1 <= t0) t1 = t0 + 1;
        if (abschnitte != null) MaleAbschnitte(l, g, p, r.Y, r.Height - zh - UI.S(6), oben, t0, t1, abschnitte, namen);
        using (Pen n = new Pen(UI.Mix(Mal.Grund, UI.Text, 0.10), 1f))
            for (double v = y0; v <= y1 + st / 100; v += st)
            {
                int y = (int)Math.Round(p.Bottom - (v - y0) / (y1 - y0) * p.Height);
                if (achse) { g.DrawLine(n, p.X, y, p.Right, y); Mal.Zeile(g, Achse(v, st, einheit), f, UI.Muted, new Rectangle(r.X, y - zh / 2, links - UI.S(10), zh), 1); }
            }
        g.SetClip(new Rectangle(p.X, r.Y, p.Width, r.Height));
        for (int i = reihen.Count - 1; i >= 0; i--) Linie(g, p, t, reihen[i].Y, t0, t1, y0, y1, reihen[i].Farbe, UI.SF(2f), reihen.Count > 2 ? 0 : i == 0 ? 90 : 45);
        if (!double.IsNaN(grenze)) using (Pen n = new Pen(UI.Warn, UI.SF(1.5f))) { n.DashPattern = new float[] { 5f, 4f }; float y = (float)(p.Bottom - (grenze - y0) / (y1 - y0) * p.Height); g.DrawLine(n, p.X, y, p.Right, y); }
        g.Clip = alt;
        int ty = r.Bottom - zh;
        string a = Mal.Dauer((int)Math.Round(t0)), b = Mal.Dauer((int)Math.Round(t1)); Mal.Text(g, a, f, UI.Muted, p.X, ty); Mal.Zeile(g, b, f, UI.Muted, new Rectangle(p.Right - UI.S(80), ty, UI.S(80), zh), 1);
        if (!double.IsNaN(grenze) && !String.IsNullOrEmpty(grenzText)) Mal.Zeile(g, grenzText, f, UI.Warn, new Rectangle(p.X + UI.S(50), ty, p.Width - UI.S(100), zh), 0);
        Leinwand.KurvenFeld k = new Leinwand.KurvenFeld(); k.Plot = p; k.T0 = t0; k.T1 = t1; k.Y0 = y0; k.Y1 = y1; k.T = t; k.Reihen = reihen; k.Kopf = kopf; l.Kurven.Add(k);
    }

    static void MaleAbschnitte(Leinwand l, Graphics g, Rectangle p, int flaecheOben, int flaecheHoehe, int oben, double t0, double t1, List<KurvenAbschnitt> a, bool namen)
    {
        int[] zeile = new int[a.Count]; int zeilen = Zeilen(a, zeile), sh = UI.S(20), ab = UI.S(23); Font f = Mal.F(9f, false);
        Func<double, int> X = delegate(double v) { return p.X + (int)Math.Round(Math.Max(0, Math.Min(1, (v - t0) / (t1 - t0))) * p.Width); };
        for (int i = 0; i < a.Count; i++)
        {
            bool kalt = a[i].Gruppe.Length == 0; Color c = kalt ? UI.Muted : Mal.Komponente(a[i].Gruppe); int x0 = X(a[i].Von), x1 = X(a[i].Bis); if (x1 - x0 < 2) continue;
            // Liefen mehrere Teile gleichzeitig, bleibt der Grund neutral: Übereinanderliegende Töne ließen sich nicht zuordnen
            if (kalt || zeilen == 1) using (SolidBrush b = new SolidBrush(Color.FromArgb(UI.IsDark ? 30 : 22, c))) g.FillRectangle(b, x0, flaecheOben, x1 - x0, flaecheHoehe);
            if (x0 > p.X + 1) using (Pen n = new Pen(UI.Mix(Mal.Grund, UI.Text, 0.30), 1f)) { n.DashPattern = new float[] { 3f, 3f }; g.DrawLine(n, x0, flaecheOben, x0, flaecheOben + flaecheHoehe); }
            if (!namen) continue;
            Rectangle s = new Rectangle(x0 + (x0 > p.X ? 1 : 0), oben + (kalt ? 0 : zeile[i] * ab), x1 - x0 - (x0 > p.X ? 1 : 0), kalt ? (zeilen - 1) * ab + sh : sh); Mal.Flaeche(g, s, UI.Mix(UI.Panel, c, kalt ? 0.16 : 0.30), 4);
            int sb = kalt ? 0 : UI.S(20), tb = Mal.Breite(g, a[i].Name, f);
            if (tb + sb + UI.S(14) <= s.Width) { if (!kalt) Mal.Symbol(g, Mal.KomponenteSymbol(a[i].Gruppe), 8.5f, UI.Text, new Rectangle(s.X + UI.S(5), s.Y, UI.S(16), s.Height)); Mal.Zeile(g, a[i].Name, f, UI.Text, new Rectangle(s.X + sb + UI.S(6), s.Y, s.Width - sb - UI.S(8), s.Height), -1); }
            else if (!kalt && s.Width >= UI.S(18)) Mal.Symbol(g, Mal.KomponenteSymbol(a[i].Gruppe), 8.5f, UI.Text, s);
            l.Treffer(s, "", a[i].Tipp.Length > 0 ? a[i].Tipp : a[i].Name, null).Radius = 4;
        }
    }

    // Kleiner Verlauf ohne Achsen; bezug = gestrichelte Linie (z. B. 100 %), NaN = ohne
    public static void Mini(Graphics g, Rectangle r, List<double> x, List<double> y, Color c, double bezug, int marke = -1)
    {
        double a = double.MaxValue, b = double.MinValue; foreach (double v in y) if (!double.IsNaN(v)) { a = Math.Min(a, v); b = Math.Max(b, v); }
        if (a > b) return;
        if (!double.IsNaN(bezug)) { a = Math.Min(a, bezug); b = Math.Max(b, bezug); }
        double rand = Math.Max((b - a) * 0.25, Math.Max(1e-6, b * 0.03)); a = Math.Max(0, a - rand); b += rand;
        int m = UI.S(6); Rectangle p = new Rectangle(r.X + m, r.Y + m, r.Width - 2 * m, r.Height - m); double x0 = x[0], x1 = x[x.Count - 1];
        if (!double.IsNaN(bezug)) using (Pen n = new Pen(UI.Muted, 1f)) { n.DashPattern = new float[] { 3f, 3f }; float yb = (float)(p.Bottom - (bezug - a) / (b - a) * p.Height); g.DrawLine(n, r.X, yb, r.Right, yb); }
        int letzter = -1; for (int i = 0; i < y.Count; i++) if (!double.IsNaN(y[i])) letzter = i;
        if (marke >= 0 && marke < y.Count && !double.IsNaN(y[marke])) letzter = marke;      // Punkt auf einem bestimmten Wert statt auf dem letzten
        if (x1 <= x0) { Mal.Punkt(g, p.Right, (float)(p.Bottom - (y[letzter] - a) / (b - a) * p.Height), UI.SF(4), c, UI.Panel); return; }
        List<double> xs = new List<double>(), ys = new List<double>(); for (int i = 0; i < y.Count; i++) if (!double.IsNaN(y[i])) { xs.Add(x[i]); ys.Add(y[i]); }
        Linie(g, p, xs, ys, x0, x1, a, b, c, UI.SF(2f), 60);
        Mal.Punkt(g, (float)(p.X + (x[letzter] - x0) / (x1 - x0) * p.Width), (float)(p.Bottom - (y[letzter] - a) / (b - a) * p.Height), UI.SF(4), c, UI.Panel);
    }

    // ---------------------------------------------------- Schaubild des PCs
    // Zeichnet das Mainboard und liefert die Lage der Bauteile (CPU, RAM, Laufwerke, GPU). grau: Bauteile ohne Messwert
    public static Dictionary<string, Rectangle> Mainboard(Graphics g, Rectangle r, Dictionary<string, bool> aktiv, int riegel)
    {
        Dictionary<string, Rectangle> lage = new Dictionary<string, Rectangle>(); float e = Math.Min(r.Width / 292f, r.Height / 256f);
        float x0 = r.X + (r.Width - 292 * e) / 2f, y0 = r.Y + (r.Height - 256 * e) / 2f; Color matt = UI.Mix(UI.Panel, UI.Text, 0.13), spur = UI.Mix(UI.Panel, UI.Text, 0.17);
        Func<float, float, float, float, Rectangle> R = delegate(float x, float y, float w, float h) { return new Rectangle((int)Math.Round(x0 + x * e), (int)Math.Round(y0 + y * e), Math.Max(1, (int)Math.Round(w * e)), Math.Max(1, (int)Math.Round(h * e))); };
        Rectangle brett = R(0, 0, 292, 256); Mal.Flaeche(g, brett, Mal.Grund, 10); Mal.Rand(g, brett, spur, 10, UI.SF(1.5f));
        foreach (float[] k in new float[][] { new float[] { 10, 10 }, new float[] { 274, 10 }, new float[] { 10, 238 }, new float[] { 274, 238 } }) Mal.Flaeche(g, R(k[0], k[1], 8, 8), matt, 20);
        // Anschlüsse und Leiterbahnen
        Mal.Flaeche(g, R(62, 12, 56, 8), matt, 2); Mal.Flaeche(g, R(14, 44, 9, 66), matt, 2); Mal.Flaeche(g, R(14, 118, 9, 24), matt, 2);
        using (Pen n = new Pen(spur, Math.Max(1f, e)))
        {
            for (int i = 0; i < 3; i++) { g.DrawLine(n, x0 + 138 * e, y0 + (70 + i * 11) * e, x0 + 194 * e, y0 + (70 + i * 11) * e); g.DrawLine(n, x0 + (82 + i * 11) * e, y0 + 124 * e, x0 + (82 + i * 11) * e, y0 + 150 * e); }
            g.DrawLines(n, new PointF[] { new PointF(x0 + 30 * e, y0 + 17 * e), new PointF(x0 + 54 * e, y0 + 17 * e), new PointF(x0 + 54 * e, y0 + 34 * e) });
            g.DrawLines(n, new PointF[] { new PointF(x0 + 42 * e, y0 + 184 * e), new PointF(x0 + 26 * e, y0 + 184 * e), new PointF(x0 + 26 * e, y0 + 232 * e) });
            g.DrawLine(n, x0 + 257 * e, y0 + 156 * e, x0 + 257 * e, y0 + 180 * e);
        }
        Color cC = aktiv["CPU"] ? Mal.Komponente("CPU") : UI.Muted, cG = aktiv["GPU"] ? Mal.Komponente("GPU") : UI.Muted, cR = aktiv["RAM"] ? Mal.Komponente("RAM") : UI.Muted, cD = aktiv["Laufwerke"] ? Mal.Komponente("Laufwerke") : UI.Muted;
        // Prozessor
        Rectangle s = R(50, 35, 89, 89); Mal.Flaeche(g, s, UI.Mix(UI.Panel, cC, 0.15), 6); Mal.Rand(g, s, cC, 6, UI.SF(2f));
        Rectangle kern = R(67, 52, 55, 55); Mal.Flaeche(g, kern, cC, 4); Mal.Zeile(g, "CPU", Mal.F(10f, true), AufFarbe(cC), kern, 0); lage["CPU"] = s;
        // Arbeitsspeicher: vier Steckplätze, belegte gefüllt (bei zwei Modulen der zweite und vierte wie im Handbuch üblich)
        riegel = Math.Max(1, Math.Min(4, riegel));
        for (int i = 0; i < 4; i++)
        {
            bool belegt = riegel >= 4 || (riegel == 3 && i > 0) || (riegel == 2 && (i == 1 || i == 3)) || (riegel == 1 && i == 1); Rectangle b = R(194 + i * 20, 27, 15, 114);
            if (!belegt) { Mal.Rand(g, b, spur, 3, 1f); continue; }
            Mal.Flaeche(g, b, cR, 3); for (int c = 0; c < 4; c++) Mal.Flaeche(g, R(198 + i * 20, 36 + c * 26, 7, 17), Mal.Grund, 1);
        }
        lage["RAM"] = R(194, 27, 75, 114);
        // Laufwerk
        Rectangle d = R(52, 148, 108, 20); Mal.Flaeche(g, d, cD, 3); for (int c = 0; c < 3; c++) Mal.Flaeche(g, R(61 + c * 28, 152, 21, 12), Mal.Grund, 1); lage["Laufwerke"] = d;
        // Grafikkarte
        Rectangle k2 = R(40, 180, 226, 55); Mal.Flaeche(g, k2, UI.Mix(UI.Panel, cG, 0.15), 6); Mal.Rand(g, k2, cG, 6, UI.SF(2f)); lage["GPU"] = k2;
        for (int c = 0; c < 3; c++)
        {
            float mx = x0 + (76 + c * 50) * e, my = y0 + 207.5f * e, ra = 21 * e; using (Pen n = new Pen(cG, Math.Max(1f, 2 * e)))
            {
                g.DrawEllipse(n, mx - ra, my - ra, 2 * ra, 2 * ra); n.StartCap = LineCap.Round; n.EndCap = LineCap.Round;
                for (int a = 0; a < 7; a++) { double w = a * 2 * Math.PI / 7; g.DrawBezier(n, mx, my, (float)(mx + Math.Cos(w) * ra * 0.4), (float)(my + Math.Sin(w) * ra * 0.4), (float)(mx + Math.Cos(w + 0.25) * ra * 0.7), (float)(my + Math.Sin(w + 0.25) * ra * 0.7), (float)(mx + Math.Cos(w + 0.65) * ra * 0.86), (float)(my + Math.Sin(w + 0.65) * ra * 0.86)); }
            }
            Mal.Punkt(g, mx, my, 4 * e, cG, Color.Empty);
        }
        Mal.Zeile(g, "GPU", Mal.F(10f, true), UI.Text, R(202, 180, 60, 55), 0);
        return lage;
    }
    // Schrift auf einer Farbfläche: schwarz oder weiß, was besser lesbar ist
    public static Color AufFarbe(Color c) { return (c.R * 299 + c.G * 587 + c.B * 114) / 1000 > 125 ? Color.FromArgb(16, 18, 22) : Color.White; }

    // Rundes Warnzeichen an der Ecke eines Bauteils
    public static Rectangle Warnzeichen(Graphics g, int x, int y, string stufe)
    {
        Color c = stufe == "KRITISCH" ? UI.Crit : UI.Warn; int d = UI.S(20); Rectangle r = new Rectangle(x - d / 2, y - d / 2, d, d);
        Mal.Flaeche(g, Rectangle.Inflate(r, UI.S(2), UI.S(2)), UI.Panel, 20); Mal.Flaeche(g, r, c, 20); Mal.Zeile(g, "!", Mal.F(10.5f, true), AufFarbe(c), r, 0); return r;
    }
}
