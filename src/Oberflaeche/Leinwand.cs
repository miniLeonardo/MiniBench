// Selbst gezeichnete Flächen für Ergebnis und Vergleich (ab v4.19, Idee 55).
//
// Leinwand ist ein Steuerelement, dessen Inhalt eine Zeichenroutine für eine gegebene Breite malt; sie liefert die nötige
// Höhe. Beim Malen meldet sie Trefferflächen an (Klick, Hinweis, Tastatur) und Kurven (Zeiger mit Werten). Das fertige
// Bild liegt im Speicher, beim Überfahren wird nur die Hervorhebung darüber gezeichnet.
// Mal sammelt die Bausteine: Schrift, Karten, Balken, Bögen, Kurven und die Farben der Komponenten.

public static class Mal
{
    // Nur für die Sichtprüfung anderer Skalierungen (tests\Aufnahmen.ps1): Punktschrift skaliert Windows sonst selbst
    public static float SchriftFaktor = 1f;
    static readonly Dictionary<string, Font> schriften = new Dictionary<string, Font>();
    public static readonly CultureInfo De = CultureInfo.GetCultureInfo("de-DE");

    public static Font F(float pt, bool fett)
    {
        string k = pt.ToString(CultureInfo.InvariantCulture) + (fett ? "b" : "n") + SchriftFaktor.ToString(CultureInfo.InvariantCulture); Font f;
        if (!schriften.TryGetValue(k, out f)) { f = new Font(fett ? "Segoe UI Semibold" : "Segoe UI", pt * SchriftFaktor); schriften[k] = f; }
        return f;
    }
    static Font Sym(float pt)
    {
        string k = "s" + pt.ToString(CultureInfo.InvariantCulture) + SchriftFaktor.ToString(CultureInfo.InvariantCulture); Font f;
        if (!schriften.TryGetValue(k, out f)) { f = UI.SymbolFont(pt * SchriftFaktor); schriften[k] = f; }
        return f;
    }

    // ---------------------------------------------------- Farben
    // Je Komponente eine feste Farbe, für beide Farbschemata auf Kontrast (3:1) und Unterscheidbarkeit bei Farbfehlsichtigkeit
    // geprüft, in dieser Reihenfolge. Fünf und sechs braucht nur der Vergleich mehrerer Geräte.
    static readonly Color[] dunkel = new Color[] { Color.FromArgb(74, 140, 240), Color.FromArgb(217, 112, 56), Color.FromArgb(154, 123, 240), Color.FromArgb(31, 168, 143), Color.FromArgb(184, 134, 11), Color.FromArgb(209, 86, 143) };
    static readonly Color[] hell = new Color[] { Color.FromArgb(47, 111, 219), Color.FromArgb(194, 86, 26), Color.FromArgb(124, 92, 224), Color.FromArgb(10, 138, 114), Color.FromArgb(148, 98, 0), Color.FromArgb(194, 58, 120) };
    public const int ReihenMax = 6;
    public static Color Reihe(int i) { return (UI.IsDark ? dunkel : hell)[((i % ReihenMax) + ReihenMax) % ReihenMax]; }
    public static Color Komponente(string g) { return g == "CPU" ? Reihe(0) : g == "GPU" ? Reihe(1) : g == "RAM" ? Reihe(2) : g == "Laufwerke" ? Reihe(3) : UI.Accent; }
    public static string KomponenteSymbol(string g) { return g == "CPU" ? SymCpu : g == "GPU" ? SymGpu : g == "RAM" ? SymRam : g == "Laufwerke" ? UI.IcoDisk : UI.IcoDiag; }
    public static Color Kachel { get { return UI.Mix(UI.Panel, UI.Text, UI.IsDark ? 0.055 : 0.035); } }
    public static Color Spur { get { return UI.Mix(UI.Panel, UI.Text, UI.IsDark ? 0.14 : 0.10); } }
    public static Color Grund { get { return UI.Mix(UI.Panel, UI.IsDark ? Color.Black : UI.Text, UI.IsDark ? 0.18 : 0.02); } }

    // ---------------------------------------------------- Schrift
    const TextFormatFlags Eine = TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine;
    const TextFormatFlags Mehrere = TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix | TextFormatFlags.WordBreak | TextFormatFlags.TextBoxControl;

    // Gemalte Texte mitschreiben (Selbsttest); null = aus
    public static List<string> Mitschrift;
    static void Merke(string s) { if (Mitschrift != null) Mitschrift.Add(s); }

    public static int Breite(Graphics g, string s, Font f) { return String.IsNullOrEmpty(s) ? 0 : TextRenderer.MeasureText(g, s, f, new Size(int.MaxValue, int.MaxValue), Eine).Width; }
    public static int Zeilenhoehe(Graphics g, Font f) { return TextRenderer.MeasureText(g, "Äg", f, new Size(int.MaxValue, int.MaxValue), Eine).Height; }
    public static int Text(Graphics g, string s, Font f, Color c, int x, int y)
    {
        if (String.IsNullOrEmpty(s)) return 0;
        Merke(s); TextRenderer.DrawText(g, s, f, new Point(x, y), c, Eine); return Breite(g, s, f);
    }
    // Eine Zeile in einem Rechteck, senkrecht mittig, gekürzt mit "…". lage: -1 links, 0 mittig, 1 rechts
    public static void Zeile(Graphics g, string s, Font f, Color c, Rectangle r, int lage)
    {
        if (String.IsNullOrEmpty(s) || r.Width < 4) return;
        Merke(s); TextRenderer.DrawText(g, s, f, r, c, Eine | TextFormatFlags.EndEllipsis | TextFormatFlags.VerticalCenter | (lage < 0 ? TextFormatFlags.Left : lage > 0 ? TextFormatFlags.Right : TextFormatFlags.HorizontalCenter));
    }
    public static int AbsatzHoehe(Graphics g, string s, Font f, int breite, int maxZeilen)
    {
        if (String.IsNullOrEmpty(s)) return 0;
        int h = TextRenderer.MeasureText(g, s, f, new Size(Math.Max(20, breite), int.MaxValue), Mehrere).Height;
        return maxZeilen > 0 ? Math.Min(h, Zeilenhoehe(g, f) * maxZeilen) : h;
    }
    // Umgebrochener Text; liefert die Höhe
    public static int Absatz(Graphics g, string s, Font f, Color c, int x, int y, int breite, int maxZeilen)
    {
        int h = AbsatzHoehe(g, s, f, breite, maxZeilen);
        Merke(s); if (h > 0) TextRenderer.DrawText(g, s, f, new Rectangle(x, y, Math.Max(20, breite), h), c, Mehrere | TextFormatFlags.EndEllipsis);
        return h;
    }
    // Für Prozessor, Grafikkarte und Speichermodul hat die Symbolschrift nichts Passendes (Notebook, Farbpalette, Monitor):
    // diese drei zeichnet BauteilSymbol
    public const string SymCpu = "#CPU", SymGpu = "#GPU", SymRam = "#RAM";
    static void BauteilSymbol(Graphics g, string art, float pt, Color c, Rectangle r)
    {
        float d = UI.SF(pt * 1.6f), x = r.X + (r.Width - d) / 2f, y = r.Y + (r.Height - d) / 2f; SmoothingMode alt = g.SmoothingMode; g.SmoothingMode = SmoothingMode.AntiAlias;
        using (Pen p = new Pen(c, Math.Max(1f, d * 0.075f)))
        {
            Action<double, double, double, double> linie = delegate(double a, double b, double e, double f) { g.DrawLine(p, x + (float)(a * d), y + (float)(b * d), x + (float)(e * d), y + (float)(f * d)); };
            Action<double, double, double, double> kasten = delegate(double a, double b, double w, double h) { using (GraphicsPath q = UI.Round(new RectangleF(x + (float)(a * d), y + (float)(b * d), (float)(w * d), (float)(h * d)), d * 0.08f)) g.DrawPath(p, q); };
            if (art == SymCpu) { kasten(0.2, 0.2, 0.6, 0.6); kasten(0.37, 0.37, 0.26, 0.26); foreach (double q in new double[] { 0.36, 0.64 }) { linie(q, 0.05, q, 0.2); linie(q, 0.8, q, 0.95); linie(0.05, q, 0.2, q); linie(0.8, q, 0.95, q); } }
            else if (art == SymRam) { kasten(0.03, 0.27, 0.94, 0.4); foreach (double q in new double[] { 0.24, 0.5, 0.76 }) linie(q, 0.38, q, 0.56); foreach (double q in new double[] { 0.16, 0.33, 0.5, 0.67, 0.84 }) linie(q, 0.67, q, 0.8); }
            else { linie(0.05, 0.16, 0.05, 0.9); kasten(0.05, 0.25, 0.9, 0.46); g.DrawEllipse(p, x + 0.36f * d, y + 0.32f * d, 0.32f * d, 0.32f * d); linie(0.2, 0.71, 0.2, 0.82); linie(0.2, 0.82, 0.55, 0.82); linie(0.55, 0.71, 0.55, 0.82); }
        }
        g.SmoothingMode = alt;
    }

    public static void Symbol(Graphics g, string glyph, float pt, Color c, Rectangle r)
    {
        if (glyph.StartsWith("#", StringComparison.Ordinal)) { BauteilSymbol(g, glyph, pt, c, r); return; }
        TextRenderer.DrawText(g, glyph, Sym(pt), r, c, Eine | TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
    }

    // ---------------------------------------------------- Flächen
    public static void Flaeche(Graphics g, Rectangle r, Color c, int radius)
    {
        if (r.Width <= 0 || r.Height <= 0) return;
        using (SolidBrush b = new SolidBrush(c))
            if (radius <= 0) g.FillRectangle(b, r); else using (GraphicsPath p = UI.Round(r, UI.SF(radius))) g.FillPath(b, p);
    }
    public static void Rand(Graphics g, Rectangle r, Color c, int radius, float dicke)
    {
        if (r.Width <= 2 || r.Height <= 2) return;
        using (GraphicsPath p = UI.Round(new RectangleF(r.X + dicke / 2f, r.Y + dicke / 2f, r.Width - dicke, r.Height - dicke), UI.SF(radius))) using (Pen n = new Pen(c, dicke)) g.DrawPath(n, p);
    }
    public static void Karte(Graphics g, Rectangle r) { Flaeche(g, r, UI.Panel, 10); Rand(g, r, UI.Line, 10, 1f); }

    // Karte mit Titel links und Zusatz rechts; liefert den Innenbereich unter dem Titel
    public static Rectangle KarteMitTitel(Graphics g, Rectangle r, string titel, string rechts)
    {
        Karte(g, r);
        int p = UI.S(18), h = Zeilenhoehe(g, F(11f, true)); Rectangle z = new Rectangle(r.X + p, r.Y + UI.S(14), r.Width - 2 * p, h);
        int rb = String.IsNullOrEmpty(rechts) ? 0 : Math.Min(Breite(g, rechts, F(9f, false)) + UI.S(2), z.Width * 2 / 3);
        Zeile(g, titel, F(11f, true), UI.Text, new Rectangle(z.X, z.Y, z.Width - rb - UI.S(10), h), -1);
        if (rb > 0) Zeile(g, rechts, F(9f, false), UI.Muted, new Rectangle(z.Right - rb, z.Y, rb, h), 1);
        int oben = z.Bottom + UI.S(12);
        return new Rectangle(z.X, oben, z.Width, Math.Max(0, r.Bottom - UI.S(16) - oben));
    }

    public static Size PilleMass(Graphics g, string s) { return new Size(Breite(g, s, F(9f, true)) + UI.S(18), Zeilenhoehe(g, F(9f, true)) + UI.S(6)); }
    public static Rectangle Pille(Graphics g, string s, string stufe, int x, int y)
    {
        Color v, h; UI.BadgeColors(stufe, out v, out h); Size m = PilleMass(g, s); Rectangle r = new Rectangle(x, y, m.Width, m.Height);
        Flaeche(g, r, h, 20); Zeile(g, s, F(9f, true), v, r, 0); return r;
    }

    // Symbol in einem getönten Quadrat (Stufe eines Befunds)
    public static void Marke(Graphics g, string glyph, string stufe, Rectangle r)
    {
        Color v, h; UI.BadgeColors(stufe, out v, out h); Flaeche(g, r, h, 7); Symbol(g, glyph, 11f, v, r);
    }

    // Waagerechter Balken. anteil 0 bis 1 der Spur, marke (Anteil der Spur) als Strich, NaN = ohne
    public static void Balken(Graphics g, Rectangle r, double anteil, Color c, double marke)
    {
        Flaeche(g, r, Spur, 20);
        double a = Double.IsNaN(anteil) ? 0 : Math.Max(0, Math.Min(1, anteil));
        int w = (int)Math.Round(r.Width * a); if (w > 0) Flaeche(g, new Rectangle(r.X, r.Y, Math.Max(w, Math.Min(r.Height, r.Width)), r.Height), c, 20);
        if (!Double.IsNaN(marke) && marke > 0 && marke <= 1)
        {
            int mx = r.X + (int)Math.Round(r.Width * marke), ue = UI.S(3), d = Math.Max(2, UI.S(2));
            using (SolidBrush b = new SolidBrush(UI.Panel)) g.FillRectangle(b, mx - d, r.Y - ue, 2 * d + 1, r.Height + 2 * ue);
            using (SolidBrush b = new SolidBrush(UI.Text)) g.FillRectangle(b, mx - d / 2, r.Y - ue, d, r.Height + 2 * ue);
        }
    }

    // Offener Bogen (270 Grad) wie ein Tacho: anteil 0 bis 1, marke als Strich
    public static void Bogen(Graphics g, RectangleF r, float dicke, double anteil, Color c, double marke)
    {
        RectangleF b = new RectangleF(r.X + dicke / 2f, r.Y + dicke / 2f, r.Width - dicke, r.Height - dicke);
        using (Pen p = new Pen(Spur, dicke)) { p.StartCap = LineCap.Round; p.EndCap = LineCap.Round; g.DrawArc(p, b, 135f, 270f); }
        double a = Double.IsNaN(anteil) ? 0 : Math.Max(0, Math.Min(1, anteil));
        if (a > 0.004) using (Pen p = new Pen(c, dicke)) { p.StartCap = LineCap.Round; p.EndCap = LineCap.Round; g.DrawArc(p, b, 135f, (float)(270 * a)); }
        if (!Double.IsNaN(marke) && marke > 0 && marke <= 1)
        {
            double w = (135 + 270 * marke) * Math.PI / 180, cx = r.X + r.Width / 2f, cy = r.Y + r.Height / 2f, ra = r.Width / 2f + UI.SF(3), ri = r.Width / 2f - dicke - UI.SF(3);
            PointF p1 = new PointF((float)(cx + Math.Cos(w) * ri), (float)(cy + Math.Sin(w) * ri)), p2 = new PointF((float)(cx + Math.Cos(w) * ra), (float)(cy + Math.Sin(w) * ra));
            using (Pen p = new Pen(UI.Panel, UI.SF(6))) g.DrawLine(p, p1, p2);
            using (Pen p = new Pen(UI.Text, UI.SF(2.5f))) g.DrawLine(p, p1, p2);
        }
    }

    public static void Punkt(Graphics g, float x, float y, float radius, Color c, Color ring)
    {
        if (ring.A > 0) using (SolidBrush b = new SolidBrush(ring)) g.FillEllipse(b, x - radius - UI.SF(2), y - radius - UI.SF(2), 2 * radius + UI.SF(4), 2 * radius + UI.SF(4));
        using (SolidBrush b = new SolidBrush(c)) g.FillEllipse(b, x - radius, y - radius, 2 * radius, 2 * radius);
    }

    // ---------------------------------------------------- Zahlen
    public static string Zahl(double v, int stellen) { return Double.IsNaN(v) ? "" : v.ToString("N" + stellen, De); }
    public static string Wert(double v, string einheit)
    {
        if (Double.IsNaN(v)) return "";
        int st = einheit == "Punkte" || einheit == "IOPS" || einheit == "MB/s" || einheit == "MHz" || einheit == "°C" || einheit == "ns" ? 0 : Math.Abs(v) >= 1000 ? 0 : 1;
        if (einheit == "Bilder/s") einheit = "FPS";
        return v.ToString("N" + st, De) + (einheit.Length > 0 ? " " + einheit : "");
    }
    public static string Abstand(double neu, double alt)
    {
        if (!(alt > 0) || !(neu > 0)) return "";
        double d = (neu - alt) / alt * 100; string z = Math.Abs(d) < 0.05 ? "0,0" : Math.Abs(d).ToString("N1", De);
        return (z == "0,0" ? "" : d > 0 ? "+" : "\u2212") + z + " %";
    }
    public static string Dauer(int sek) { return sek >= 3600 ? String.Format("{0}:{1:00}:{2:00}", sek / 3600, sek / 60 % 60, sek % 60) : String.Format("{0}:{1:00}", sek / 60, sek % 60); }

    // Runde Schrittweite für Achsen (1, 2, 2,5, 5 mal Zehnerpotenz)
    public static double Schritt(double roh)
    {
        if (!(roh > 0)) return 1;
        double m = Math.Pow(10, Math.Floor(Math.Log10(roh)));
        foreach (double f in new double[] { 1, 2, 2.5, 5, 10 }) if (f * m >= roh * 0.999) return f * m;
        return 10 * m;
    }
}

public class KurvenReihe
{
    public string Name = "", Einheit = "";
    public Color Farbe;
    public List<double> Y = new List<double>();
    public KurvenReihe(string name, string einheit, Color farbe, List<double> y) { Name = name; Einheit = einheit; Farbe = farbe; Y = y; }
    public double Max { get { double m = double.NaN; foreach (double v in Y) if (!double.IsNaN(v) && (double.IsNaN(m) || v > m)) m = v; return m; } }
}

// Abschnitt einer Messung in der Zeitachse: was in dieser Zeit lief. Gruppe leer = Abkühlung nach der Last
public class KurvenAbschnitt
{
    public string Name = "", Gruppe = "", Tipp = ""; public double Von, Bis;
    public KurvenAbschnitt(string name, string gruppe, double von, double bis) { Name = name; Gruppe = gruppe; Von = von; Bis = bis; }
}

public class Leinwand : Control
{
    public class Feld
    {
        public Rectangle R; public string Tipp = "", Name = ""; public Action Klick; public int Radius = 8;
    }
    public class KurvenFeld
    {
        public Rectangle Plot; public double T0, T1, Y0, Y1; public List<double> T; public List<KurvenReihe> Reihen; public Func<int, string> Kopf;
    }

    // Zeichenroutine: bekommt die Fläche, Graphics und Breite, liefert die Höhe
    public Func<Leinwand, Graphics, int, int> Zeichner;
    public ToolTip Tipp;
    public List<Feld> Felder = new List<Feld>();
    public List<KurvenFeld> Kurven = new List<KurvenFeld>();
    public double Anteil = 1;                   // Fortschritt der Einblendung (Bogen und Balken laufen auf ihren Wert)
    public int Aufbauten;
    public string FehlerText = "";              // letzte Ausnahme der Zeichenroutine (Selbsttest)

    // Gemalt wird in einen Puffer mit echtem GDI-Gerätekontext, nicht in ein Bitmap: Auf einem Bitmap glättet GDI die Schrift
    // gegen Schwarz statt gegen den Grund, dunkle Schrift auf farbiger Fläche wird dadurch fett und fransig.
    BufferedGraphicsContext pufferQuelle = new BufferedGraphicsContext(); BufferedGraphics puffer; Size pufferMass; bool veraltet = true, baut;
    Feld ueber; int fokus = -1; double zeigerT = double.NaN; string tippText = null;

    public Leinwand()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.Selectable | ControlStyles.Opaque, true);
        TabStop = true; AccessibleRole = AccessibleRole.Client;
    }

    public Feld Treffer(Rectangle r, string name, string tipp, Action klick)
    {
        Feld f = new Feld(); f.R = r; f.Name = name ?? ""; f.Tipp = tipp ?? ""; f.Klick = klick; Felder.Add(f); return f;
    }

    // Inhalt hat sich geändert: neu messen und zeichnen
    public void Neu() { veraltet = true; Baue(); Invalidate(); }

    // Nur neu malen, gleiche Höhe (Einblendung)
    public void NurMalen()
    {
        if (veraltet || puffer == null || baut || IsDisposed) { if (!IsDisposed) Neu(); return; }
        Male(puffer.Graphics);
        ueber = null; Invalidate(); Update();
    }

    void Baue()
    {
        if (baut || Zeichner == null || Width < 40) return;
        baut = true;
        try
        {
            int h;
            using (Bitmap b = new Bitmap(1, 1, System.Drawing.Imaging.PixelFormat.Format32bppRgb)) using (Graphics g = Graphics.FromImage(b)) h = Male(g);
            h = Math.Max(UI.S(60), Math.Min(h, 24000));
            if (Height != h) Height = h;
            Size m = new Size(Width, h);
            if (puffer == null || pufferMass != m)
            {
                if (puffer != null) puffer.Dispose(); pufferQuelle.MaximumBuffer = new Size(m.Width + 1, m.Height + 1); pufferMass = m;
                using (Graphics g = Graphics.FromHwnd(IntPtr.Zero)) puffer = pufferQuelle.Allocate(g, new Rectangle(Point.Empty, m));
            }
            Male(puffer.Graphics);
            veraltet = false; Aufbauten++;
            if (fokus >= Felder.Count) fokus = -1;
            ueber = null;
        }
        finally { baut = false; }
    }

    int Male(Graphics g)
    {
        Felder.Clear(); Kurven.Clear();
        g.SmoothingMode = SmoothingMode.AntiAlias; g.Clear(BackColor);
        try { return Zeichner(this, g, Width); }
        catch (Exception ex)
        {
            FehlerText = ex.GetType().Name + ": " + ex.Message + "\r\n" + ex.StackTrace;
            System.Diagnostics.Debug.WriteLine("Leinwand: " + FehlerText);
            Mal.Zeile(g, "Diese Ansicht konnte nicht aufgebaut werden (" + ex.Message + "). Der HTML-Bericht ist über Exportieren erreichbar.", Mal.F(9.5f, false), UI.Text, new Rectangle(UI.S(16), UI.S(16), Width - UI.S(32), UI.S(24)), -1);
            return Math.Max(Height, UI.S(80));
        }
    }

    // Baut den Inhalt auf, falls er veraltet ist (Felder, Höhe)
    public void Stelle() { if (veraltet || puffer == null) Baue(); }

    // Bild der ganzen Fläche ohne Fenster (Selbsttest, Aufnahmen); der Aufrufer gibt es frei
    public Bitmap Bild()
    {
        Stelle(); if (puffer == null) return null;
        Bitmap b = new Bitmap(pufferMass.Width, pufferMass.Height, System.Drawing.Imaging.PixelFormat.Format32bppRgb); using (Graphics g = Graphics.FromImage(b)) puffer.Render(g); return b;
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        if (veraltet || puffer == null || pufferMass.Width != Width) Baue();
        Graphics g = e.Graphics;
        if (puffer == null) { g.Clear(BackColor); return; }
        puffer.Render(g);
        if (Height > pufferMass.Height) using (SolidBrush b = new SolidBrush(BackColor)) g.FillRectangle(b, 0, pufferMass.Height, Width, Height - pufferMass.Height);
        g.SmoothingMode = SmoothingMode.AntiAlias;
        if (ueber != null && ueber.Klick != null) Mal.Rand(g, ueber.R, UI.Mix(UI.Panel, UI.Accent, 0.75), ueber.Radius, UI.SF(1.5f));
        if (Focused && fokus >= 0 && fokus < Felder.Count) Mal.Rand(g, Rectangle.Inflate(Felder[fokus].R, UI.S(2), UI.S(2)), UI.Accent, Felder[fokus].Radius, UI.SF(2f));
        if (!double.IsNaN(zeigerT)) foreach (KurvenFeld k in Kurven) MaleZeiger(g, k);
    }

    public static int Naechster(List<double> t, double wert)
    {
        if (t == null || t.Count == 0) return -1;
        int a = 0, b = t.Count - 1;
        while (b - a > 1) { int m = (a + b) / 2; if (t[m] <= wert) a = m; else b = m; }
        return Math.Abs(t[a] - wert) <= Math.Abs(t[b] - wert) ? a : b;
    }

    void MaleZeiger(Graphics g, KurvenFeld k)
    {
        if (zeigerT < k.T0 || zeigerT > k.T1) return;
        int i = Naechster(k.T, zeigerT); if (i < 0) return;
        float x = (float)(k.Plot.X + (k.T[i] - k.T0) / Math.Max(0.001, k.T1 - k.T0) * k.Plot.Width);
        using (Pen p = new Pen(UI.Muted, 1f)) g.DrawLine(p, x, k.Plot.Top, x, k.Plot.Bottom);
        List<string> z = new List<string>(); List<Color> f = new List<Color>();
        foreach (KurvenReihe r in k.Reihen)
        {
            if (i >= r.Y.Count || double.IsNaN(r.Y[i])) continue;
            float y = (float)(k.Plot.Bottom - (r.Y[i] - k.Y0) / Math.Max(0.001, k.Y1 - k.Y0) * k.Plot.Height);
            Mal.Punkt(g, x, y, UI.SF(4), r.Farbe, UI.Panel);
            z.Add(r.Name + "  " + Mal.Wert(r.Y[i], r.Einheit)); f.Add(r.Farbe);
        }
        string kopf = k.Kopf != null ? k.Kopf(i) : Mal.Dauer((int)Math.Round(k.T[i]));
        Font fs = Mal.F(9f, false), fb = Mal.F(9f, true); int zh = Mal.Zeilenhoehe(g, fs), w = Mal.Breite(g, kopf, fb);
        foreach (string s in z) w = Math.Max(w, Mal.Breite(g, s, fs) + UI.S(14));
        Rectangle b = new Rectangle((int)x + UI.S(10), k.Plot.Top + UI.S(6), w + UI.S(16), (z.Count + 1) * zh + UI.S(12));
        if (b.Right > k.Plot.Right) b.X = (int)x - UI.S(10) - b.Width;
        if (b.X < 0) b.X = 0;
        Mal.Flaeche(g, b, UI.Mix(UI.Panel, UI.Text, 0.08), 6); Mal.Rand(g, b, UI.Line, 6, 1f);
        Mal.Text(g, kopf, fb, UI.Text, b.X + UI.S(8), b.Y + UI.S(6));
        for (int n = 0; n < z.Count; n++)
        {
            int zy = b.Y + UI.S(6) + (n + 1) * zh;
            Mal.Flaeche(g, new Rectangle(b.X + UI.S(8), zy + zh / 2 - UI.S(4), UI.S(8), UI.S(8)), f[n], 2);
            Mal.Text(g, z[n], fs, UI.Text, b.X + UI.S(22), zy);
        }
    }

    // ---------------------------------------------------- Maus und Tastatur
    Feld FeldBei(Point p) { for (int i = Felder.Count - 1; i >= 0; i--) if (Felder[i].R.Contains(p)) return Felder[i]; return null; }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        Feld f = FeldBei(e.Location);
        if (!Object.ReferenceEquals(f, ueber))
        {
            Rand(ueber); ueber = f; Rand(ueber);
            Cursor = f != null && f.Klick != null ? Cursors.Hand : Cursors.Default;
        }
        string t = f != null ? f.Tipp : "";
        if (Tipp != null && t != tippText) { tippText = t; Tipp.SetToolTip(this, t.Length > 0 ? DiagGui.WrapTip(t) : ""); }
        double z = double.NaN;
        foreach (KurvenFeld k in Kurven)
            if (k.Plot.Contains(e.Location)) { z = k.T0 + (e.X - k.Plot.X) / (double)Math.Max(1, k.Plot.Width) * (k.T1 - k.T0); int i = Naechster(k.T, z); if (i >= 0) z = k.T[i]; break; }
        SetzeZeiger(z);
    }
    void Rand(Feld f) { if (f != null) Invalidate(Rectangle.Inflate(f.R, UI.S(4), UI.S(4))); }

    // Zeiger auf einen Zeitpunkt; er gilt für alle Kurven der Fläche gemeinsam
    public void SetzeZeiger(double t)
    {
        if (t.Equals(zeigerT)) return;
        zeigerT = t;
        foreach (KurvenFeld k in Kurven) Invalidate(Rectangle.Inflate(k.Plot, UI.S(220), UI.S(12)));
    }
    protected override void OnMouseLeave(EventArgs e) { base.OnMouseLeave(e); Rand(ueber); ueber = null; SetzeZeiger(double.NaN); }

    protected override void OnMouseClick(MouseEventArgs e)
    {
        base.OnMouseClick(e);
        if (e.Button != MouseButtons.Left) return;
        Feld f = FeldBei(e.Location); if (f != null && f.Klick != null) f.Klick();
    }
    // Klick auf ein benanntes Feld (Selbsttest); falsch, wenn es das Feld nicht gibt
    public bool Klicke(string name)
    {
        Stelle();
        foreach (Feld f in Felder) if (f.Name == name && f.Klick != null) { f.Klick(); return true; }
        return false;
    }
    // Obere Kante eines benannten Felds, -1 = nicht vorhanden
    public int LageVon(string name) { Stelle(); foreach (Feld f in Felder) if (f.Name == name) return f.R.Y; return -1; }
    public bool HatFeld(string name) { Stelle(); foreach (Feld f in Felder) if (f.Name == name) return true; return false; }

    protected override void OnMouseDown(MouseEventArgs e) { base.OnMouseDown(e); fokus = -1; if (CanFocus) Focus(); }
    protected override void OnGotFocus(EventArgs e) { base.OnGotFocus(e); Invalidate(); }
    protected override void OnLostFocus(EventArgs e) { base.OnLostFocus(e); Invalidate(); }

    protected override bool ProcessDialogKey(Keys k)
    {
        if ((k & Keys.KeyCode) == Keys.Tab && (k & (Keys.Control | Keys.Alt)) == 0)
        {
            int d = (k & Keys.Shift) != 0 ? -1 : 1, i = fokus < 0 && d < 0 ? Felder.Count : fokus;
            for (i += d; i >= 0 && i < Felder.Count; i += d) if (Felder[i].Klick != null) { SetzeFokus(i); return true; }
            fokus = -1; Invalidate();
        }
        return base.ProcessDialogKey(k);
    }
    void SetzeFokus(int i)
    {
        fokus = i; Invalidate();
        AccessibleDescription = Felder[i].Name; try { AccessibilityNotifyClients(AccessibleEvents.DescriptionChange, -1); } catch { }
        ScrollableControl s = null; for (Control p = Parent; p != null; p = p.Parent) { ScrollableControl q = p as ScrollableControl; if (q != null && q.AutoScroll) { s = q; break; } }
        if (s == null || !IsHandleCreated || !s.IsHandleCreated) return;
        Rectangle r = s.RectangleToClient(RectangleToScreen(Felder[i].R)); int rand = UI.S(24), y = -s.AutoScrollPosition.Y;
        if (r.Top < rand) y += r.Top - rand; else if (r.Bottom > s.ClientSize.Height - rand) y += r.Bottom - s.ClientSize.Height + rand; else return;
        s.AutoScrollPosition = new Point(0, Math.Max(0, y));
    }
    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        if ((e.KeyCode == Keys.Enter || e.KeyCode == Keys.Space) && fokus >= 0 && fokus < Felder.Count && Felder[fokus].Klick != null) { e.Handled = true; Felder[fokus].Klick(); }
    }

    protected override void Dispose(bool disposing) { if (disposing) { if (puffer != null) { puffer.Dispose(); puffer = null; } pufferQuelle.Dispose(); } base.Dispose(disposing); }
}

// Reiter der Ergebnisseite: Symbol, Text und Zähler, der gewählte Reiter trägt die Akzentfläche
public class ReiterLeiste : Control
{
    public class Reiter { public string Text = "", Symbol = "", Zahl = "", Tipp = ""; public string Stufe = "warn"; }
    public List<Reiter> Alle = new List<Reiter>();
    public event EventHandler Gewaehlt;
    public ToolTip Tipp;
    int wahl, ueber = -1; string tippText;
    public int Wahl { get { return wahl; } }

    public ReiterLeiste()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.Selectable, true);
        TabStop = true; AccessibleRole = AccessibleRole.PageTabList; Height = UI.S(46);
    }
    // Setzt den Reiter ohne Ereignis
    public void Setze(int i) { if (i < 0 || i >= Alle.Count) return; wahl = i; AccessibleName = "Reiter " + Alle[i].Text; Invalidate(); }
    public void Waehle(int i) { if (i < 0 || i >= Alle.Count || i == wahl) return; Setze(i); if (Gewaehlt != null) Gewaehlt(this, EventArgs.Empty); }

    // Im schmalen Fenster entfallen die Symbole, damit alle Reiter in eine Zeile passen
    List<Rectangle> Lage(Graphics g, out bool symbole)
    {
        symbole = true; List<Rectangle> r = new List<Rectangle>();
        for (int versuch = 0; versuch < 2; versuch++)
        {
            r.Clear(); symbole = versuch == 0; int x = UI.S(5), pad = versuch == 0 ? UI.S(14) : UI.S(8);
            foreach (Reiter t in Alle)
            {
                int w = 2 * pad + Mal.Breite(g, t.Text, Mal.F(10f, true)) + (symbole ? UI.S(24) : 0) + (t.Zahl.Length > 0 ? UI.S(8) + ZahlBreite(g, t.Zahl) : 0);
                r.Add(new Rectangle(x, UI.S(5), w, Height - UI.S(10))); x += w + UI.S(4);
            }
            if (x <= Width) break;
        }
        return r;
    }
    static int ZahlBreite(Graphics g, string z) { return Math.Max(UI.S(20), Mal.Breite(g, z, Mal.F(8.75f, true)) + UI.S(10)); }

    protected override void OnPaint(PaintEventArgs e)
    {
        Graphics g = e.Graphics; g.SmoothingMode = SmoothingMode.AntiAlias; g.Clear(BackColor);
        Mal.Karte(g, new Rectangle(0, 0, Width, Height));
        bool symbole; List<Rectangle> l = Lage(g, out symbole);
        for (int i = 0; i < Alle.Count; i++)
        {
            Reiter t = Alle[i]; Rectangle r = l[i]; bool an = i == wahl; Color c = an ? UI.OnAccent : UI.Text;
            if (an) Mal.Flaeche(g, r, UI.Accent, 7); else if (i == ueber) Mal.Flaeche(g, r, Mal.Kachel, 7);
            if (Focused && an) Mal.Rand(g, Rectangle.Inflate(r, -UI.S(2), -UI.S(2)), UI.OnAccent, 5, 1f);
            int tw = Mal.Breite(g, t.Text, Mal.F(10f, true)), zw = t.Zahl.Length > 0 ? ZahlBreite(g, t.Zahl) : 0;
            int x = r.X + (r.Width - tw - (symbole ? UI.S(24) : 0) - (zw > 0 ? zw + UI.S(8) : 0)) / 2;
            if (symbole) { Mal.Symbol(g, t.Symbol, 10.5f, c, new Rectangle(x, r.Y, UI.S(16), r.Height)); x += UI.S(24); }
            Mal.Zeile(g, t.Text, Mal.F(10f, true), c, new Rectangle(x, r.Y, tw + UI.S(2), r.Height), -1);
            if (zw > 0)
            {
                Color v, h; UI.BadgeColors(t.Stufe, out v, out h); if (an) { v = UI.Accent; h = UI.OnAccent; }
                Rectangle z = new Rectangle(x + tw + UI.S(8), r.Y + (r.Height - UI.S(20)) / 2, zw, UI.S(20)); Mal.Flaeche(g, z, h, 20); Mal.Zeile(g, t.Zahl, Mal.F(8.75f, true), v, z, 0);
            }
        }
    }
    int Bei(Point p) { using (Graphics g = CreateGraphics()) { bool s; List<Rectangle> l = Lage(g, out s); for (int i = 0; i < l.Count; i++) if (l[i].Contains(p)) return i; } return -1; }
    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e); int i = Bei(e.Location); if (i == ueber) return;
        ueber = i; Cursor = i >= 0 ? Cursors.Hand : Cursors.Default; Invalidate();
        string t = i >= 0 ? Alle[i].Tipp : ""; if (Tipp != null && t != tippText) { tippText = t; Tipp.SetToolTip(this, t.Length > 0 ? DiagGui.WrapTip(t) : ""); }
    }
    protected override void OnMouseLeave(EventArgs e) { base.OnMouseLeave(e); ueber = -1; Invalidate(); }
    protected override void OnMouseDown(MouseEventArgs e) { base.OnMouseDown(e); if (CanFocus) Focus(); if (e.Button == MouseButtons.Left) Waehle(Bei(e.Location)); }
    protected override bool IsInputKey(Keys k) { return k == Keys.Left || k == Keys.Right || base.IsInputKey(k); }
    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        if (e.KeyCode == Keys.Right) { Waehle((wahl + 1) % Alle.Count); e.Handled = true; }
        else if (e.KeyCode == Keys.Left) { Waehle((wahl + Alle.Count - 1) % Alle.Count); e.Handled = true; }
    }
    protected override void OnGotFocus(EventArgs e) { base.OnGotFocus(e); Invalidate(); }
    protected override void OnLostFocus(EventArgs e) { base.OnLostFocus(e); Invalidate(); }
}

// Inhaltsbereich des Fensters. Bekommt eine Leinwand den Fokus (Klick), darf der Bereich nicht an ihren Anfang springen:
// Sie ist meist höher als das Fenster, und Windows Forms rollt sonst jedes Element beim Fokus in den Blick.
public class InhaltPanel : Panel
{
    // Die Seiten passen ihre Breite im Resize-Ereignis an. Die Bildlaufleisten sind dann schon mit der alten Breite berechnet:
    // Nach dem Verkleinern blieb sonst eine waagerechte Leiste stehen, obwohl alles passt.
    protected override void OnResize(EventArgs e) { base.OnResize(e); if (IsHandleCreated && HorizontalScroll.Visible) PerformLayout(); }

    protected override Point ScrollToControl(Control c) { return c is Leinwand || (c != null && c.Parent is Leinwand) ? DisplayRectangle.Location : base.ScrollToControl(c); }
}
