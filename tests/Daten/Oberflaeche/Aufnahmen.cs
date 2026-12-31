// Aufnahmen aller Seiten der Oberfläche als PNG (ab v4.19, Aufruf über tests\Aufnahmen.ps1). Baut die echte Oberfläche mit
// einem Datenordner auf, außerhalb des Bildschirms und ohne sie zu aktivieren; es laufen weder Skript noch Updateprüfung.
// Aufruf: Aufnahmen.exe <Datenordner> <Zielordner> <Breite> <Höhe> hell|dunkel <Maßstab in Prozent> <Liste> [<Version> [vorab]]
// Liste: "alle" oder Einträge mit ";" getrennt: Seite0 bis Seite12 | <Eintrag der Datenbank>:<Ansicht 0 bis 6>[:<Zusatz>] |
// Vergleich:<Eintrag>,<Eintrag>[:<Ansicht 0 bis 4>] | Geraete:<Eintrag>[:REF] | Referenz:<Nummer>[:<Ansicht>] | Weitergeben:<Eintrag> | pruefe:<Teil>/<Teile> (alle Läufe in allen Ansichten ohne Bilder). Zusatz: CPU, GPU, RAM, Laufwerke, b<n> Befund, a<n> Abschnitt, bench.
public static class Aufnahmen
{
    class Kamera : DiagGui
    {
        public Kamera(string d, string version) : base("", "", "", d, version, new string[0], new string[0], "") { }
        protected override bool ShowWithoutActivation { get { return true; } }
    }

    static void Bild(Control c, string datei) { using (Bitmap b = new Bitmap(c.Width, c.Height)) { c.DrawToBitmap(b, new Rectangle(0, 0, c.Width, c.Height)); b.Save(datei, System.Drawing.Imaging.ImageFormat.Png); } }
    // Wie Windows das Fenster zusammensetzt: DrawToBitmap malt überlappende Elemente in falscher Reihenfolge
    [DllImport("user32.dll")] static extern bool PrintWindow(IntPtr h, IntPtr dc, int art);
    static void Fenster(Form f, string datei) { Application.DoEvents(); using (Bitmap b = new Bitmap(f.Width, f.Height)) { using (Graphics g = Graphics.FromImage(b)) { IntPtr dc = g.GetHdc(); try { PrintWindow(f.Handle, dc, 2); } finally { g.ReleaseHdc(dc); } } b.Save(datei, System.Drawing.Imaging.ImageFormat.Png); } }
    static void Ganz(Leinwand l, string datei) { using (Bitmap b = l.Bild()) b.Save(datei, System.Drawing.Imaging.ImageFormat.Png); }
    static DbEntry Suche(DiagGui g, string name) { if (name == "letzter") { DbEntry r = null; foreach (DbEntry e in g.db) if (!e.IsReference && e.HasBench && (r == null || String.CompareOrdinal(e.Datum, r.Datum) > 0)) r = e; if (r != null) return r; } foreach (DbEntry e in g.db) if (Path.GetFileNameWithoutExtension(e.Path).IndexOf(name, StringComparison.OrdinalIgnoreCase) >= 0) return e; throw new Exception("Eintrag nicht gefunden: " + name); }

    // Öffnet jeden Lauf in jeder Ansicht, mit jeder Komponente, jedem Befund und jedem Abschnitt; meldet Ausnahmen
    static int Pruefe(DiagGui g, int teil, int teile)
    {
        int n = 0, fehler = 0, lang = 0; string langName = "";
        for (int i = teil - 1; i < g.db.Count; i += teile)
        {
            DbEntry e = g.db[i]; if (e.IsReference) continue; Stopwatch w = Stopwatch.StartNew();
            Action<string> melde = delegate(string was) { n++; if (g.ergFlaeche.FehlerText.Length == 0) return; fehler++; Console.WriteLine("FEHLER " + Path.GetFileName(e.Path) + " " + was + ": " + g.ergFlaeche.FehlerText); g.ergFlaeche.FehlerText = ""; };
            g.ZeigeLauf(e, 0); melde("Übersicht"); if (w.ElapsedMilliseconds > lang) { lang = (int)w.ElapsedMilliseconds; langName = Path.GetFileName(e.Path); }
            g.ZeigeLauf(e, 1); for (int b = 0; b < g.erg.Befunde.Count; b++) { g.ergBefund = b; g.OrdneErgebnis(true); melde("Befund " + b); }
            g.ZeigeLauf(e, 2); foreach (string k in new string[] { "CPU", "GPU", "RAM", "Laufwerke" }) { g.ergKomponente = k; g.OrdneErgebnis(true); melde("Messwerte " + k); }
            g.ZeigeLauf(e, 3); foreach (bool l in new bool[] { true, false }) { g.ergSensorLast = l; g.OrdneErgebnis(true); melde("Sensoren"); }
            g.ZeigeLauf(e, 4); melde("Energie"); g.ZeigeLauf(e, 5); melde("Verlauf");
            g.ZeigeLauf(e, 6); for (int a = 0; a < g.DetailAnzahl; a++) { g.ergAbschnitt = a; g.OrdneErgebnis(true); melde("Abschnitt " + a); }
            // Vergleich mit den nächsten Läufen der Datenbank, jede Ansicht
            if (!e.HasBench) continue; List<DbEntry> v = new List<DbEntry>(); for (int q = 0; q < g.db.Count && v.Count < 2 + i % 5; q++) { DbEntry x = g.db[(i + q) % g.db.Count]; if (x.HasBench) v.Add(x); } g.ZeigeVergleich(v);
            for (int a = 0; a < 5; a++) { g.vglReiter.Setze(a); foreach (bool b in new bool[] { true, false }) { g.vglSensorLast = b; g.vglNurAbweichung = b; g.vglMitHinweisen = b; g.vglFlaeche.Neu(); g.ergFlaeche.FehlerText = g.vglFlaeche.FehlerText; g.vglFlaeche.FehlerText = ""; melde("Vergleich " + a); } }
        }
        Console.WriteLine(n + " Ansichten geprüft, " + fehler + " Fehler, längster Aufbau " + lang + " ms (" + langName + ")"); return fehler;
    }

    [STAThread]
    public static int Main(string[] a)
    {
        string daten = a[0], ziel = a[1]; int fehler = 0; Application.EnableVisualStyles(); Application.SetCompatibleTextRenderingDefault(false); Bewegung.Aktiv = false; DiagGui.Vorab = a.Length > 8 && a[8] == "vorab";
        using (Kamera g = new Kamera(daten, a.Length > 7 ? a[7] : "0.0"))
        {
            g.StartPosition = FormStartPosition.Manual; g.Location = new Point(-9000, 0); g.ShowInTaskbar = false; g.Size = new Size(int.Parse(a[2]), int.Parse(a[3])); g.WendeFarbschemaAn(a[4] == "dunkel", false); g.Show(); g.ReloadDb();
            // Anderer Maßstab: gilt nur für die selbst gezeichneten Flächen (Bilder "_ganz"), Windows rechnet hier weiter mit 96 dpi
            float m = int.Parse(a[5]) / 100f; if (m != 1f) { UI.DpiScale = m; Mal.SchriftFaktor = m; }
            List<string> liste = new List<string>(a[6].Split(new char[] { ';' }, StringSplitOptions.RemoveEmptyEntries));
            if (a[6] == "alle") { liste.Clear(); for (int i = 0; i < g.pages.Count; i++) if (i != g.ergebnisPage && i != g.vergleichPage) liste.Add("Seite" + i); }
            // "letzter:<Ansicht>" ist der neueste Lauf mit Benchmark, "Vergleich:letzte" der neueste Lauf der letzten Geräte
            foreach (string s in liste)
            {
                Stopwatch w = Stopwatch.StartNew();
                try
                {
                    string[] t = s.Split(':'); string datei = Path.Combine(ziel, s.Replace(':', '_').Replace(',', '+') + "_" + a[4] + ".png");
                    if (t[0] == "pruefe") { string[] p = t[1].Split('/'); fehler += Pruefe(g, int.Parse(p[0]), int.Parse(p[1])); continue; }
                    if (t[0].StartsWith("Seite", StringComparison.Ordinal)) { g.ShowPage(int.Parse(t[0].Substring(5))); Bild(g, datei); }
                    // Geraete:<Eintrag> öffnet die Geräteliste zu diesem Lauf, auch im schmalen Fenster; Referenz:<n> zeigt die n-te Referenz
                    else if (t[0] == "Geraete") { g.ZeigeLauf(Suche(g, t[1]), 0); g.OeffneGeraete(t.Length > 2 ? "REF" : ""); Fenster(g, datei); }
                    else if (t[0] == "Referenz") { List<DbEntry> l = g.db.FindAll(delegate(DbEntry e) { return e.IsReference; }); g.ZeigeLauf(l[int.Parse(t[1])], t.Length > 2 ? int.Parse(t[2]) : 0); Bild(g, datei); }
                    else if (t[0] == "Vergleich") { List<DbEntry> l = new List<DbEntry>(); if (t[1] == "letzte") l.Add(Suche(g, "letzter")); else foreach (string n in t[1].Split(',')) l.Add(Suche(g, n)); g.ZeigeVergleich(l); if (t.Length > 2) g.vglReiter.Waehle(int.Parse(t[2])); Bild(g, datei); if (g.vglFlaeche.FehlerText.Length > 0) { fehler++; Console.WriteLine("FEHLER im Vergleich: " + g.vglFlaeche.FehlerText); } Ganz(g.vglFlaeche, datei.Replace(".png", "_ganz.png")); }
                    else if (t[0] == "Weitergeben") { g.ZeigeLauf(Suche(g, t[1]), 0); using (Form f = g.BaueWeitergeben()) { f.StartPosition = FormStartPosition.Manual; f.Location = new Point(-9000, 0); f.CreateControl(); f.Show(); Bild(f, datei); f.Hide(); } }
                    else
                    {
                        g.ZeigeLauf(Suche(g, t[0]), int.Parse(t[1])); string z = t.Length > 2 ? t[2] : "";
                        if (z == "bench") g.ergSensorLast = false; else if (z == "median") g.SetzeReferenz(DiagGui.REF_MEDIAN); else if (z.StartsWith("mess", StringComparison.Ordinal)) g.ergMess = z.Substring(4).Replace('/', '|'); else if (z.Length > 1 && z[0] == 'b' && Char.IsDigit(z[1])) g.ergBefund = int.Parse(z.Substring(1)); else if (z.Length > 1 && z[0] == 'a' && Char.IsDigit(z[1])) g.ergAbschnitt = int.Parse(z.Substring(1)); else if (z == "roh") g.ergRohtext = true; else if (z.Length > 0) g.ergKomponente = z;
                        if (z.Length > 0) g.OrdneErgebnis(true);
                        Bild(g, datei); Ganz(g.ergFlaeche, datei.Replace(".png", "_ganz.png")); if (g.ergFlaeche.FehlerText.Length > 0) { fehler++; Console.WriteLine("FEHLER in der Ansicht: " + g.ergFlaeche.FehlerText); }
                    }
                    Console.WriteLine(s + "  " + w.ElapsedMilliseconds + " ms");
                }
                catch (Exception ex) { fehler++; Console.WriteLine("FEHLER " + s + ": " + ex); }
            }
        }
        return fehler;
    }
}
