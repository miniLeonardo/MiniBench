// Ergebnisseite, Ansicht Details (Teilklasse DiagGui): alle Abschnitte des Berichts, lesbar aufbereitet, dazu der Rohtext
public partial class DiagGui
{
    const int DetailZeilen = 40;            // Tabellen länger als das kürzt die Ansicht; der Rohtext zeigt alles

    // Abschnitte des Berichts (Index wie erg.Bericht.Abschnitte), dahinter die Seiten, die mehrere Quellen zusammenfassen:
    // Steckbrief und Systemstart (ab v4.21), Zeitbedarf (ab v4.20) und Einzeltests. DetailFolge nennt die Reihenfolge der Liste.
    List<string> DetailZusatz()
    {
        List<string> r = new List<string>(); LaufBericht b = erg.Bericht; if (b.Steckbrief.Count > 0) r.Add("Steckbrief"); if (b.Systemstart.Da || b.Systemstart.Status.Length > 0) r.Add("Systemstart");
        if (b.Zeiten.Count > 0) r.Add("Zeitbedarf"); if (b.Tests.Count > 0) r.Add("Einzeltests"); return r;
    }
    internal int DetailAnzahl { get { return erg.Bericht.Abschnitte.Count + DetailZusatz().Count; } }
    string DetailTitel(int i) { int n = erg.Bericht.Abschnitte.Count; return i < n ? erg.Bericht.Abschnitte[i].Titel : DetailZusatz()[i - n]; }
    internal int DetailIndex(string zusatz) { int i = DetailZusatz().IndexOf(zusatz); return i < 0 ? -1 : erg.Bericht.Abschnitte.Count + i; }
    // Gruppen der Liste (ab v4.25). Zugeordnet wird nach dem Anfang der Überschrift; was keiner Gruppe zugeordnet ist, steht am Ende unter Weiteres.
    internal static readonly string[] detailGruppen = new string[] { "Überblick", "Hardware", "Windows", "Messungen und Tests", "Protokolle", "Wartung und Abschluss", "Weiteres" };
    internal static int DetailGruppe(string titel)
    {
        string[][] m = new string[][] {
            new string[] { "Steckbrief", "Systemstart", "Zeitbedarf", "Einzeltests", "Systemübersicht" },
            new string[] { "Prozessor", "Arbeitsspeicher", "Grafik", "Datenträger", "SMART", "Akku", "Sensoren" },
            new string[] { "System und", "Sicherheit", "Netzwerk", "Geräte", "Updates", "Autostart", "Installierte", "Energie" },
            new string[] { "Benchmark", "Lasttest", "Test:", "Windows-Speicher" },
            new string[] { "Ereignis", "Absturz" },
            new string[] { "Reparatur", "Wartung", "Optimierung", "Rückstand" } };
        for (int i = 0; i < m.Length; i++) foreach (string s in m[i]) if (titel.StartsWith(s, StringComparison.OrdinalIgnoreCase)) return i;
        return m.Length;
    }
    // Befunde, die aus diesem Abschnitt stammen
    List<BefundInfo> DetailBefunde(int i) { List<BefundInfo> r = new List<BefundInfo>(); if (i < erg.Bericht.Abschnitte.Count) foreach (BefundInfo b in erg.Infos) if (b.Wichtig && AbschnittIndex(b.Abschnitt) == i) r.Add(b); return r; }

    // Reihenfolge der Liste: Gruppe für Gruppe, darin wie im Bericht
    List<int> DetailFolge()
    {
        List<int> alle = DetailReihe(), r = new List<int>(); for (int g = 0; g < detailGruppen.Length; g++) foreach (int i in alle) if (DetailGruppe(DetailTitel(i)) == g) r.Add(i); return r;
    }
    List<int> DetailReihe()
    {
        List<int> vorn = new List<int>(), hinten = new List<int>(); int n = erg.Bericht.Abschnitte.Count; List<string> z = DetailZusatz(); for (int i = 0; i < z.Count; i++) (z[i] == "Steckbrief" || z[i] == "Systemstart" ? vorn : hinten).Add(n + i);
        for (int i = 0; i < n; i++) vorn.Add(i); vorn.AddRange(hinten); return vorn;
    }
    void ZeigeDetail(int index) { if (index < 0) return; ergAbschnitt = index; ergRohtext = false; ergReiter.Waehle(ANS_DETAILS); }

    static string DetailSymbol(string titel)
    {
        string[][] m = new string[][] {
            new string[] { "Benchmark", UI.IcoSpeed }, new string[] { "Lasttest", UI.IcoFlame }, new string[] { "Test", UI.IcoCheck }, new string[] { "Einzeltests", UI.IcoCheck }, new string[] { "Zeitbedarf", UI.IcoRefresh }, new string[] { "Steckbrief", UI.IcoInfo }, new string[] { "Systemstart", UI.IcoSpeed }, new string[] { "Sicherheit", UI.IcoShield }, new string[] { "Prozessor", Mal.SymCpu },
            new string[] { "Arbeitsspeicher", Mal.SymRam }, new string[] { "Windows-Speicher", Mal.SymRam }, new string[] { "Grafik", Mal.SymGpu }, new string[] { "Datenträger", UI.IcoDisk }, new string[] { "SMART", UI.IcoDisk }, new string[] { "Sensoren", UI.IcoSens },
            new string[] { "Netzwerk", UI.IcoWlan }, new string[] { "Geräte", UI.IcoGear }, new string[] { "Updates", UI.IcoRefresh }, new string[] { "Autostart", UI.IcoApp }, new string[] { "Installierte", UI.IcoApp }, new string[] { "Energie", UI.IcoBlitz }, new string[] { "Akku", UI.IcoBlitz },
            new string[] { "Ereignis", UI.IcoBell }, new string[] { "Absturz", UI.IcoWarnung }, new string[] { "Reparatur", UI.IcoWartung }, new string[] { "Wartung", UI.IcoWartung }, new string[] { "Optimierung", UI.IcoOpt }, new string[] { "Rückstand", UI.IcoTrash } };
        foreach (string[] x in m) if (titel.StartsWith(x[0], StringComparison.OrdinalIgnoreCase)) return x[1];
        return UI.IcoDokument;
    }

    // Zeitbedarf je Modul aus den Zeiten der Abschnitte
    internal static List<KeyValuePair<string, int>> ModulZeiten(LaufBericht b)
    {
        string[] n = new string[] { "Diagnose", "Benchmark", "Lasttest", "Wartung", "Optimierung", "Abschluss" }; int[] s = new int[n.Length]; int summe = 0;
        foreach (KeyValuePair<string, int> z in b.Zeiten)
        {
            string t = z.Key; int i = t.StartsWith("Benchmark", StringComparison.Ordinal) ? 1 : t.StartsWith("Lasttest", StringComparison.Ordinal) ? 2 : t.StartsWith("Reparatur", StringComparison.Ordinal) || t.StartsWith("Wartung", StringComparison.Ordinal) ? 3 : t.StartsWith("Optimierung", StringComparison.Ordinal) ? 4 : t.StartsWith("Rückstand", StringComparison.Ordinal) ? 5 : 0;
            s[i] += z.Value; summe += z.Value;
        }
        TimeSpan d; if (TimeSpan.TryParse(b.Dauer, CultureInfo.InvariantCulture, out d) && d.TotalSeconds > summe) s[5] += (int)d.TotalSeconds - summe;
        List<KeyValuePair<string, int>> r = new List<KeyValuePair<string, int>>(); for (int i = 0; i < n.Length; i++) if (s[i] > 0) r.Add(new KeyValuePair<string, int>(n[i], s[i]));
        return r;
    }
    static Color ModulFarbe(string m) { return m == "Diagnose" ? UI.Accent : m == "Benchmark" ? Mal.Reihe(0) : m == "Lasttest" ? Mal.Reihe(1) : m == "Wartung" ? Mal.Reihe(3) : m == "Optimierung" ? Mal.Reihe(2) : UI.Mix(UI.Panel, UI.Text, 0.55); }

    int MaleDetails(Leinwand l, Graphics g, int w)
    {
        int gap = UI.S(14), y = 0; LaufBericht b = erg.Bericht;
        if (DetailAnzahl == 0) { Rectangle k = new Rectangle(0, 0, w, UI.S(120)); Diagramm.Leer(g, Mal.KarteMitTitel(g, k, "Details", ""), erg.Ordner.Length == 0 ? "Der Berichtsordner dieser Prüfung ist auf diesem Datenträger nicht vorhanden. Gezeigt werden kann nur, was in der Datenbank steht (Übersicht, Messwerte, Verlauf)." : "Im Berichtsordner liegen weder Textbericht noch KI-Datei. Der HTML-Bericht ist über Exportieren erreichbar."); return k.Bottom; }
        List<KeyValuePair<string, int>> mz = ModulZeiten(b); if (b.Zeiten.Count > 0 && mz.Count > 0) y += MaleAblauf(l, g, w, mz) + gap;

        List<int> folge = DetailFolge(); int n = folge.Count; if (ergAbschnitt < 0) ergAbschnitt = folge[0]; ergAbschnitt = Math.Min(n - 1, ergAbschnitt); int a = ergAbschnitt; string titel = DetailTitel(a);
        int lw = Math.Max(UI.S(230), Math.Min(UI.S(310), w * 26 / 100)), rand = UI.S(8), zh = UI.S(32), hk = UI.S(30), hl = 2 * rand + n * zh, x0 = lw + gap, rw = w - x0, p = UI.S(20);
        for (int pos = 0; pos < n; pos++) if (pos == 0 || DetailGruppe(DetailTitel(folge[pos])) != DetailGruppe(DetailTitel(folge[pos - 1]))) hl += hk + (pos > 0 ? UI.S(6) : 0);
        // rechte Seite zuerst messen: beide Karten bekommen dieselbe Höhe
        int kopf = UI.S(58) + (b.Anonym ? UI.S(24) : 0), inhalt; string roh = a < b.Abschnitte.Count ? b.Abschnitte[a].Rohtext : "";
        if (ergRohtext && roh.Length == 0) ergRohtext = false;
        if (ergRohtext) inhalt = Math.Max(UI.S(360), Math.Min(UI.S(640), hl - kopf - p));
        else using (Leinwand z = new Leinwand()) using (Bitmap bm = new Bitmap(1, 1, System.Drawing.Imaging.PixelFormat.Format32bppRgb)) using (Graphics gm = Graphics.FromImage(bm)) inhalt = MaleAbschnitt(z, gm, a, x0 + p, 0, rw - 2 * p);
        int h = Math.Max(hl, kopf + inhalt + p); Rectangle links = new Rectangle(0, y, lw, h), rechts = new Rectangle(x0, y, rw, h); Mal.Karte(g, links); Mal.Karte(g, rechts);
        for (int pos = 0, zy = y + rand, vorige = -1; pos < n; pos++, zy += zh)
        {
            int i = folge[pos], gr = DetailGruppe(DetailTitel(i));
            if (gr != vorige)
            {
                if (vorige >= 0) { zy += UI.S(6); using (Pen st = new Pen(UI.Line)) g.DrawLine(st, rand + UI.S(10), zy, lw - rand - UI.S(10), zy); }
                Mal.Zeile(g, detailGruppen[gr], Mal.F(9f, true), UI.Muted, new Rectangle(rand + UI.S(10), zy, lw - 2 * rand - UI.S(20), hk), -1); zy += hk; vorige = gr;
            }
            List<BefundInfo> bf = DetailBefunde(i); string stufe = ""; foreach (BefundInfo q in bf) if (stufe != "crit") stufe = q.StufeFarbe;
            Rectangle z = new Rectangle(rand, zy, lw - 2 * rand, zh - UI.S(2)); bool an = i == a; string t = DetailTitel(i); if (an) Mal.Flaeche(g, z, UI.AccentSoft, 7);
            Mal.Symbol(g, DetailSymbol(t), 10f, an ? UI.Accent : UI.Muted, new Rectangle(z.X + UI.S(10), z.Y, UI.S(18), z.Height)); Mal.Zeile(g, t, Mal.F(9.5f, an), an ? UI.Accent : UI.Text, new Rectangle(z.X + UI.S(38), z.Y, z.Width - UI.S(bf.Count > 0 ? 62 : 44), z.Height), -1);
            if (bf.Count > 0) { Color v, hg; UI.BadgeColors(stufe, out v, out hg); Mal.Punkt(g, z.Right - UI.S(14), z.Y + z.Height / 2f, UI.SF(3.5f), v, Color.Empty); }
            int ziel = i; l.Treffer(z, "Abschnitt " + i, t + (bf.Count == 0 ? "" : bf.Count == 1 ? ". Dazu gibt es einen Befund: " + bf[0].Titel : ". Dazu gibt es " + bf.Count + " Befunde"), delegate { ergAbschnitt = ziel; OrdneErgebnis(true); });
        }
        int ty = y + UI.S(16), kb = 0;
        if (roh.Length > 0) { string t = ergRohtext ? "Aufbereitet anzeigen" : "Rohtext anzeigen"; kb = Mal.Breite(g, t, Mal.F(9.75f, false)) + UI.S(30); Diagramm.Knopf(l, g, t, rechts.Right - p - kb, y + UI.S(12), false, "Rohtext", ergRohtext ? "Zeigt den Abschnitt wieder als Tabellen und Kacheln." : "Zeigt den Abschnitt als Text, wie er im Bericht steht, zum Markieren und Kopieren.", delegate { ergRohtext = !ergRohtext; OrdneErgebnis(true); }); }
        Mal.Zeile(g, titel, Mal.F(12f, true), UI.Text, new Rectangle(x0 + p, ty, rw - 2 * p - kb - UI.S(10), UI.S(26)), -1);
        if (b.Anonym) Mal.Zeile(g, "Namen und Seriennummern stehen als Platzhalter, weil die Zuordnung zu dieser Prüfung fehlt.", Mal.F(9f, false), UI.Muted, new Rectangle(x0 + p, y + UI.S(50), rw - 2 * p, UI.S(20)), -1);
        if (ergRohtext)
        {
            ergRohPlatz = new Rectangle(x0 + p + UI.S(8), y + kopf + UI.S(8), rw - 2 * p - UI.S(16), h - kopf - p - UI.S(16)); Mal.Flaeche(g, new Rectangle(x0 + p, y + kopf, rw - 2 * p, h - kopf - p), Mal.Grund, 6);
            string t = roh.Replace("\r\n", "\n").Replace("\n", "\r\n"); if (txtErgRoh.Text != t) { txtErgRoh.Text = t; txtErgRoh.Select(0, 0); }
            if (txtErgRoh.IsHandleCreated) try { SetWindowTheme(txtErgRoh.Handle, UI.IsDark ? "DarkMode_Explorer" : "Explorer", null); } catch { }
        }
        else MaleAbschnitt(l, g, a, x0 + p, y + kopf, rw - 2 * p);
        return y + h;
    }

    int MaleAblauf(Leinwand l, Graphics g, int w, List<KeyValuePair<string, int>> mz)
    {
        LaufBericht b = erg.Bericht; int summe = 0; foreach (KeyValuePair<string, int> m in mz) summe += m.Value; Rectangle k = new Rectangle(0, 0, w, UI.S(124));
        Rectangle i = Mal.KarteMitTitel(g, k, "So lief die Messung", b.Start.Length > 10 ? b.Start.Substring(11) + " bis " + b.Ende + " Uhr, " + erg.Dauer : erg.Dauer);
        // Kleine Anteile bleiben sichtbar (Mindestbreite), der Rest teilt sich maßstäblich auf
        int ab = UI.S(3), min = UI.S(16), platz = i.Width - (mz.Count - 1) * ab, frei = platz, rest = 0; int[] br = new int[mz.Count]; for (int n = 0; n < mz.Count; n++) if ((double)mz[n].Value / summe * platz < min) { br[n] = min; frei -= min; } else rest += mz[n].Value;
        for (int n = 0; n < mz.Count; n++) if (br[n] == 0) br[n] = (int)((double)mz[n].Value / Math.Max(1, rest) * frei);
        int x = i.X, bh = UI.S(26); Font f = Mal.F(9f, false); StringBuilder kurz = new StringBuilder();
        // Beschriftung nach Breite des Feldes: Reicht der Platz nicht, entfällt sie beim schmalsten Feld
        string[] text = new string[mz.Count]; int[] tx = new int[mz.Count]; List<int> folge = new List<int>(); List<Rectangle> belegt = new List<Rectangle>(); bool[] steht = new bool[mz.Count];
        for (int n = 0, fx = i.X; n < mz.Count; n++) { text[n] = mz[n].Key + " " + Mal.Dauer(mz[n].Value); tx[n] = Math.Min(fx, i.Right - Mal.Breite(g, text[n], f)); fx += br[n] + ab; folge.Add(n); }
        folge.Sort(delegate(int a, int c) { return br[a] != br[c] ? br[c].CompareTo(br[a]) : a.CompareTo(c); });
        foreach (int n in folge) { Rectangle t = new Rectangle(tx[n], 0, Mal.Breite(g, text[n], f) + UI.S(8), 10); steht[n] = true; foreach (Rectangle q in belegt) if (q.IntersectsWith(t)) steht[n] = false; if (steht[n]) belegt.Add(t); }
        for (int n = 0; n < mz.Count; n++)
        {
            Rectangle r = new Rectangle(x, i.Y, n == mz.Count - 1 ? i.Right - x : br[n], bh); Mal.Flaeche(g, r, ModulFarbe(mz[n].Key), 5); string t = text[n];
            if (steht[n]) Mal.Text(g, t, f, UI.Text, tx[n], r.Bottom + UI.S(6)); else kurz.Append(kurz.Length > 0 ? ", " : "").Append(t);
            l.Treffer(r, "", t + " von insgesamt " + Mal.Dauer(summe) + (mz[n].Key == "Abschluss" ? " (Rückstandskontrolle, Bericht und Ablage)" : ""), null); x += br[n] + ab;
        }
        if (kurz.Length > 0) Mal.Zeile(g, "Schmale Felder: " + kurz, f, UI.Muted, new Rectangle(i.X, i.Y + bh + UI.S(6) + Mal.Zeilenhoehe(g, f), i.Width, Mal.Zeilenhoehe(g, f)), -1);
        return k.Height;
    }

    // Malt einen Abschnitt ab (x, y) und liefert die Höhe
    int MaleAbschnitt(Leinwand l, Graphics g, int index, int x, int y, int w)
    {
        int y0 = y; LaufBericht b = erg.Bericht;
        if (index >= b.Abschnitte.Count)
            switch (DetailTitel(index))
            {
                case "Steckbrief": return MaleSteckbrief(l, g, x, y, w);
                case "Systemstart": return MaleSystemstart(l, g, x, y, w);
                case "Zeitbedarf": return MaleZeitbedarf(l, g, x, y, w);
                default: return MaleTests(l, g, x, y, w);
            }
        BerichtAbschnitt a = b.Abschnitte[index];
        if (a.Titel.StartsWith("SMART", StringComparison.OrdinalIgnoreCase)) y += MaleSmart(l, g, a, x, y, w);
        else if (a.Titel.StartsWith("Datenträger und Volumes", StringComparison.OrdinalIgnoreCase)) y += MaleVolumes(l, g, a, x, y, w);
        if (a.Bloecke.Count == 0) return y - y0 + Diagramm.Leer(g, new Rectangle(x, y, w, UI.S(60)), "Dieser Abschnitt enthält keine Angaben.");
        foreach (BerichtBlock k in a.Bloecke)
        {
            if (k.Titel == "System-Startzeit" && b.Systemstart.Da) continue;       // eigene Seite Systemstart; der Wortlaut steht unter „Rohtext anzeigen“
            if (k.Titel.Length > 0) y += Mal.Absatz(g, k.Titel, Mal.F(10f, true), UI.Text, x, y, w, 1) + UI.S(8);
            if (k.IstTabelle) y += MaleTabelle(l, g, k, x, y, w);
            else if (k.Zeilen.Count > 0) y += MaleFelder(l, g, k, x, y, w);
            foreach (string t in k.Text) y += Mal.Absatz(g, t, Mal.F(9.5f, false), UI.Text, x, y, w, 0) + UI.S(4);
            y += UI.S(14);
        }
        return y - y0;
    }

    static readonly string[] startPhasen = new string[] { "BIOS", "Windows bis zum Desktop", "Autostart und Dienste" };
    static double[] StartZeiten(BerichtStart s) { return new double[] { s.Bios, s.Kernel, s.Desktop }; }

    // Phasen des Systemstarts als ein Balken mit Legende; liefert die Höhe. Übersicht und Details zeigen denselben Balken.
    static int MaleStartBalken(Leinwand l, Graphics g, BerichtStart s, int x, int y, int w)
    {
        double[] t = StartZeiten(s); double summe = 0, lauf = 0; foreach (double v in t) if (v > 0) summe += v; if (summe <= 0) return 0;
        Font f = Mal.F(9f, false); int fh = Mal.Zeilenhoehe(g, f), bx = x, bh = UI.S(22), lx = x, ly = y + bh + UI.S(8);
        for (int i = 0; i < 3; i++)
        {
            if (!(t[i] > 0)) continue; lauf += t[i]; int bis = x + (int)Math.Round(lauf / summe * w); Rectangle r = new Rectangle(bx, y, Math.Max(UI.S(3), bis - bx - UI.S(2)), bh); Mal.Flaeche(g, r, Mal.Reihe(i), 3); bx = bis;
            string p = Mal.Zahl(t[i] / summe * 100, 0) + " %", text = startPhasen[i] + " " + Mal.Zahl(t[i], 1) + " s (" + p + ")"; int tw = Mal.Breite(g, text, f); l.Treffer(r, "", startPhasen[i] + ": " + Mal.Zahl(t[i], 1) + " s, " + p + " der Startzeit", null);
            if (lx > x && lx + UI.S(16) + tw > x + w) { lx = x; ly += fh + UI.S(4); }
            Mal.Flaeche(g, new Rectangle(lx, ly + (fh - UI.S(10)) / 2, UI.S(10), UI.S(10)), Mal.Reihe(i), 2); Mal.Text(g, text, f, UI.Text, lx + UI.S(16), ly); lx += UI.S(16) + tw + UI.S(18);
        }
        return ly + fh - y;
    }
    // Eine BIOS-Zeit von Minuten entsteht, wenn beim Start das BIOS-Menü offen war; Windows zählt die Wartezeit mit
    static string StartHinweis(BerichtStart s) { return s.Bios >= 90 ? "Die BIOS-Zeit von " + Mal.Zahl(s.Bios, 0) + " s ist ungewöhnlich lang. Meist war beim letzten Start das BIOS-Menü oder die Bootauswahl offen; Windows zählt diese Zeit mit." : ""; }

    // Systemstart: Balken, Zeitpunkte, Bedeutung der Phasen und die Programme, die ihn verzögern (ab v4.20, vollständig ab v4.21)
    int MaleSystemstart(Leinwand l, Graphics g, int x, int y, int w)
    {
        BerichtStart s = erg.Bericht.Systemstart; int y0 = y; Font f = Mal.F(9.5f, false);
        if (!s.Da) return Diagramm.Leer(g, new Rectangle(x, y, w, UI.S(60)), "Windows hat für diesen PC keine Startzeit aufgezeichnet. " + s.Status);
        List<string[]> k = new List<string[]>(); k.Add(new string[] { "Alles geladen nach", Mal.Zahl(s.Gesamt, 1) + " s" }); if (s.BisDesktop > 0) k.Add(new string[] { "Desktop sichtbar nach", Mal.Zahl(s.BisDesktop, 1) + " s" }); if (s.Windows > 0) k.Add(new string[] { "Davon Windows", Mal.Zahl(s.Windows, 1) + " s" });
        y += Diagramm.Kacheln(l, g, k, x, y, w, UI.S(150)) + UI.S(16); int hb = MaleStartBalken(l, g, s, x, y, w); if (hb > 0) y += hb + UI.S(16);
        string hin = StartHinweis(s); if (hin.Length > 0) y += Mal.Absatz(g, hin, f, UI.Warn, x, y, w, 0) + UI.S(12);
        string[] was = new string[] { "Selbsttest der Hardware und Suche nach dem Startlaufwerk, bevor Windows beginnt. Kürzer mit Fast Boot im BIOS und ohne unnötige USB-Geräte.", "Windows-Kern und Treiber, bis Anmeldung oder Desktop zu sehen sind. Hier zählt vor allem das Laufwerk.", "Autostart-Programme und Dienste, bis der PC zur Ruhe kommt. Kürzer mit weniger Autostart-Programmen." }; double[] t = StartZeiten(s); int nb = Math.Min(UI.S(190), w * 30 / 100);
        for (int i = 0; i < 3; i++) if (t[i] > 0) { int h = Mal.AbsatzHoehe(g, was[i], f, w - nb, 0); Mal.Absatz(g, startPhasen[i], Mal.F(9.5f, true), UI.Text, x, y, nb - UI.S(10), 0); Mal.Absatz(g, was[i], f, UI.Muted, x + nb, y, w - nb, 0); y += Math.Max(h, Mal.AbsatzHoehe(g, startPhasen[i], Mal.F(9.5f, true), nb - UI.S(10), 0)) + UI.S(8); }
        y += UI.S(10);
        if (s.Bremsen.Count == 0) return y - y0 + Mal.Absatz(g, "Windows meldet kein Programm, das den Start um mehr als eine Sekunde verzögert.", f, UI.Text, x, y, w, 0);
        y += Mal.Absatz(g, "Programme mit langem Start", Mal.F(10f, true), UI.Text, x, y, w, 1) + UI.S(6); List<KeyValuePair<string, double>> z = new List<KeyValuePair<string, double>>();
        foreach (KeyValuePair<string, double> b in s.Bremsen) { int n; z.Add(new KeyValuePair<string, double>(b.Key + (s.Starts.TryGetValue(b.Key, out n) ? ", längster von " + n + " Starts" : ""), b.Value)); }
        y += MaleZeitBalken(l, g, x, y, w, z, UI.Accent, delegate(double v) { return Mal.Zahl(v, 1) + " s"; });
        y += UI.S(8); y += Mal.Absatz(g, "Diese Programme laden gleichzeitig, ihre Zeiten addieren sich nicht zur Startzeit.", Mal.F(9f, false), UI.Muted, x, y, w, 0);
        return y - y0;
    }

    // Steckbrief: die wichtigsten Angaben zu Gerät und Lauf auf einer Seite (ab v4.21, vorher nur im HTML-Bericht)
    static readonly string[][] steckGruppen = new string[][] {
        new string[] { "Gerät", "Computer", "System", "Mainboard", "BIOS/UEFI", "Prozessor", "Arbeitsspeicher", "Grafik", "Datenträger", "Akku" },
        new string[] { "Windows", "Betriebssystem", "Windows installiert", "Aktivierung", "Sicherheit", "Laufzeit", "Systemstart", "Zuverlässigkeit" },
        new string[] { "Messung", "Erstellt", "Module", "Risikostufe", "Ergebnis", "Stromverbrauch (Peak)", "Ablauf", "Prüfungen", "Prüfpunkte", "Standby", "Standby-Sperre" } };
    int MaleSteckbrief(Leinwand l, Graphics g, int x, int y, int w)
    {
        int y0 = y; List<string[]> alle = new List<string[]>();
        // Ohne Zuordnung nennt die Datei den PC nur als Platzhalter
        foreach (string[] s in erg.Bericht.Steckbrief) alle.Add(new string[] { s[0], s[1] == "<PC>" ? erg.Name : s[1] });
        List<BerichtBlock> bl = new List<BerichtBlock>(); foreach (string[] n in steckGruppen) { BerichtBlock b = new BerichtBlock(); b.Titel = n[0]; for (int i = 1; i < n.Length; i++) for (int q = 0; q < alle.Count; q++) if (alle[q][0] == n[i]) { NimmAngabe(b, alle[q]); alle.RemoveAt(q); break; } bl.Add(b); }
        foreach (string[] s in alle) NimmAngabe(bl[2], s);        // Angaben künftiger Versionen gehen nicht verloren
        foreach (BerichtBlock b in bl) { if (b.Zeilen.Count == 0) continue; y += Mal.Absatz(g, b.Titel, Mal.F(10f, true), UI.Text, x, y, w, 1) + UI.S(8); y += MaleFelder(l, g, b, x, y, w, false) + UI.S(16); }
        return y - y0;
    }
    static void NimmAngabe(BerichtBlock b, string[] s)
    {
        if (s[1].StartsWith("To Be Filled", StringComparison.OrdinalIgnoreCase)) return;      // Platzhalter des Mainboardherstellers
        string[] t = s[0] == "Datenträger" ? s[1].Split(new string[] { "; " }, StringSplitOptions.RemoveEmptyEntries) : new string[] { s[1] };
        for (int i = 0; i < t.Length; i++) b.Zeilen.Add(new string[] { t.Length > 1 ? s[0] + " " + (i + 1) : s[0], t[i].Replace(", Healthy)", ")") });
    }

    // Zeilen mit Name, Balken und Wert; der längste Balken füllt die Breite
    static int MaleZeitBalken(Leinwand l, Graphics g, int x, int y, int w, List<KeyValuePair<string, double>> z, Color c, Func<double, string> text)
    {
        double max = 0; foreach (KeyValuePair<string, double> k in z) max = Math.Max(max, k.Value); int zh = UI.S(26), wn = Math.Min(UI.S(300), w * 42 / 100), wv = UI.S(76); Font f = Mal.F(9.5f, false);
        for (int i = 0; i < z.Count; i++)
        {
            int zy = y + i * zh; Mal.Zeile(g, z[i].Key, f, UI.Text, new Rectangle(x, zy, wn - UI.S(10), zh), -1); if (max > 0 && z[i].Value > 0) Mal.Balken(g, new Rectangle(x + wn, zy + (zh - UI.S(8)) / 2, w - wn - wv, UI.S(8)), z[i].Value / max, c, double.NaN);
            Mal.Zeile(g, text(z[i].Value), f, UI.Text, new Rectangle(x + w - wv, zy, wv, zh), 1); l.Treffer(new Rectangle(x, zy, w, zh), "", z[i].Key + ": " + text(z[i].Value), null);
        }
        return z.Count * zh;
    }

    // Dauer jedes Abschnitts in der Reihenfolge des Laufs
    int MaleZeitbedarf(Leinwand l, Graphics g, int x, int y, int w)
    {
        List<KeyValuePair<string, double>> z = new List<KeyValuePair<string, double>>(); int kurz = 0; foreach (KeyValuePair<string, int> k in erg.Bericht.Zeiten) if (k.Value > 0) z.Add(new KeyValuePair<string, double>(k.Key, k.Value)); else kurz++;
        int h = MaleZeitBalken(l, g, x, y, w, z, UI.Accent, delegate(double v) { return Mal.Dauer((int)v); }); if (kurz > 0) h += UI.S(8) + Mal.Absatz(g, (kurz == 1 ? "1 weiterer Abschnitt dauerte" : kurz + " weitere Abschnitte dauerten") + " weniger als eine Sekunde.", Mal.F(9f, false), UI.Muted, x, y + h + UI.S(8), w, 0); return h;
    }

    // Wahrheitswerte stehen im Textbericht englisch, wie Windows sie liefert
    static string JaNein(string s) { return s == "True" ? "ja" : s == "False" ? "nein" : s; }

    // Name und Wert: kurze Angaben als Kacheln, sobald eine lang ist, als Zeilen
    int MaleFelder(Leinwand l, Graphics g, BerichtBlock k, int x, int y, int w) { return MaleFelder(l, g, k, x, y, w, true); }
    int MaleFelder(Leinwand l, Graphics g, BerichtBlock k, int x, int y, int w, bool kacheln)
    {
        int y0 = y, mind = UI.S(190), lang = 0; Font fw = Mal.F(10f, true); List<string[]> kurz = new List<string[]>(), weit = new List<string[]>();
        foreach (string[] z in k.Zeilen) { if (z[1].Length == 0) continue; int bw = Math.Max(Mal.Breite(g, z[1], fw), Mal.Breite(g, z[0], Mal.F(9f, false))); if (z[1].Length <= 34 && bw < UI.S(230)) { kurz.Add(new string[] { z[0], JaNein(z[1]) }); lang = Math.Max(lang, bw); } else weit.Add(z); }
        if (kurz.Count < 3 || !kacheln) { kurz.Clear(); weit.Clear(); foreach (string[] z in k.Zeilen) weit.Add(z); }
        else y += Diagramm.Kacheln(l, g, kurz, x, y, w, Math.Max(mind, lang + UI.S(26))) + (weit.Count > 0 ? UI.S(12) : 0);
        int nb = 0; foreach (string[] z in weit) nb = Math.Max(nb, Mal.Breite(g, z[0], Mal.F(9.5f, false))); nb = Math.Min(nb + UI.S(18), w * 38 / 100);
        foreach (string[] z in weit)
        {
            string v = z[1].Length > 0 ? JaNein(z[1]) : "keine Angabe"; int hn = Mal.AbsatzHoehe(g, z[0], Mal.F(9.5f, false), nb - UI.S(10), 0), hv = Mal.AbsatzHoehe(g, v, Mal.F(9.5f, false), w - nb, 0);
            Mal.Absatz(g, z[0], Mal.F(9.5f, false), UI.Muted, x, y, nb - UI.S(10), 0); Mal.Absatz(g, v, Mal.F(9.5f, false), z[1].Length > 0 ? UI.Text : UI.Muted, x + nb, y, w - nb, 0); y += Math.Max(hn, hv) + UI.S(6);
        }
        return y - y0;
    }

    // Spalten, die der Textbericht mit den englischen Namen der Windows-Abfragen führt
    static readonly string[][] spaltenNamen = new string[][] {
        new string[] { "DeviceId", "Nr." }, new string[] { "Number", "Nr." }, new string[] { "FriendlyName", "Laufwerk" }, new string[] { "SerialNumber", "Seriennummer" }, new string[] { "MediaType", "Art" }, new string[] { "BusType", "Anschluss" }, new string[] { "FirmwareVersion", "Firmware" },
        new string[] { "HealthStatus", "Zustand" }, new string[] { "OperationalStatus", "Betrieb" }, new string[] { "PartitionStyle", "Schema" }, new string[] { "IsBoot", "Startlaufwerk" }, new string[] { "IsSystem", "System" }, new string[] { "IsOffline", "Offline" }, new string[] { "IsReadOnly", "Nur lesen" }, new string[] { "NumberOfPartitions", "Partitionen" },
        new string[] { "DisplayName", "Name" }, new string[] { "DisplayVersion", "Version" }, new string[] { "Publisher", "Hersteller" }, new string[] { "DriverVersion", "Treiber" }, new string[] { "Status", "Status" } };
    static string SpaltenName(string s) { foreach (string[] x in spaltenNamen) if (x[0] == s) return x[1]; return s; }
    static string ZellText(string s) { return s == "Healthy" ? "in Ordnung" : s == "Warning" ? "Warnung" : s == "Unhealthy" ? "fehlerhaft" : s == "Fixed" ? "fest" : s == "Removable" ? "wechselbar" : JaNein(s); }

    // Tabelle mit Spaltenbreiten nach Inhalt; passt sie nicht, geben die breitesten Spalten Platz ab. Der volle Text steht im Hinweis.
    int MaleTabelle(Leinwand l, Graphics g, BerichtBlock k, int x, int y, int w)
    {
        int y0 = y, n = k.Kopf.Length, zh = UI.S(28), ab = UI.S(14); Font f = Mal.F(9f, false), fk = Mal.F(9f, true); int zeilen = Math.Min(DetailZeilen, k.Zeilen.Count);
        List<int> sp = new List<int>(); int[] b = new int[n]; bool[] zahl = new bool[n];
        for (int c = 0; c < n; c++)
        {
            bool voll = false, z = true; b[c] = Mal.Breite(g, SpaltenName(k.Kopf[c]), fk) + 2;
            for (int i = 0; i < zeilen; i++) { string v = ZellText(k.Zeilen[i][c]); if (v.Length == 0) continue; voll = true; b[c] = Math.Max(b[c], Mal.Breite(g, v, f) + 2); if (z && double.IsNaN(LaufBericht.ZahlDe(v.Replace("%", "").Trim()))) z = false; }
            zahl[c] = z && voll; if (voll) sp.Add(c);      // Spalten ganz ohne Werte entfallen
        }
        if (sp.Count == 0) return 0;
        for (int runde = 0; runde < 400; runde++)
        {
            int summe = (sp.Count - 1) * ab, breit = sp[0]; foreach (int c in sp) { summe += b[c]; if (b[c] > b[breit]) breit = c; }
            if (summe <= w || b[breit] <= UI.S(40)) break; b[breit] -= Math.Max(1, Math.Min(summe - w, UI.S(12)));
        }
        int px = x; foreach (int c in sp) { Mal.Zeile(g, SpaltenName(k.Kopf[c]), fk, UI.Muted, new Rectangle(px, y, b[c], zh), zahl[c] ? 1 : -1); px += b[c] + ab; } y += zh;
        for (int i = 0; i < zeilen; i++)
        {
            using (Pen p = new Pen(UI.Line)) g.DrawLine(p, x, y, x + w, y); px = x; StringBuilder tipp = new StringBuilder(); bool gekuerzt = false;
            foreach (int c in sp)
            {
                string v = ZellText(k.Zeilen[i][c]); Mal.Zeile(g, v, f, UI.Text, new Rectangle(px, y, b[c], zh), zahl[c] ? 1 : -1); px += b[c] + ab; if (v.Length == 0) continue;
                if (Mal.Breite(g, v, f) > b[c]) gekuerzt = true; tipp.Append(tipp.Length > 0 ? "\r\n" : "").Append(SpaltenName(k.Kopf[c])).Append(": ").Append(v);
            }
            if (gekuerzt) l.Treffer(new Rectangle(x, y, w, zh), "", tipp.ToString(), null); y += zh;
        }
        if (k.Zeilen.Count > zeilen) y += UI.S(6) + Mal.Absatz(g, String.Format("{0} von {1} Zeilen. Der Rohtext zeigt alle.", zeilen, k.Zeilen.Count), f, UI.Muted, x, y + UI.S(6), w, 1);
        return y - y0;
    }

    int MaleTests(Leinwand l, Graphics g, int x, int y, int w)
    {
        int y0 = y, zh = UI.S(34); List<string[]> t = erg.Bericht.Tests; int ok = 0; foreach (string[] z in t) if (z[1] == "OK" || z[1].StartsWith("Bestanden", StringComparison.OrdinalIgnoreCase)) ok++;
        y += Mal.Absatz(g, String.Format("{0} Prüfpunkte, davon {1} ohne Beanstandung.", t.Count, ok), Mal.F(9.5f, false), UI.Muted, x, y, w, 0) + UI.S(8); int wn = w * 34 / 100, wp = UI.S(130);
        foreach (string[] z in t)
        {
            using (Pen p = new Pen(UI.Line)) g.DrawLine(p, x, y, x + w, y); string s = z[1].ToUpperInvariant(), st = s == "OK" || s.StartsWith("BESTANDEN", StringComparison.Ordinal) ? "ok" : s.StartsWith("FEHL", StringComparison.Ordinal) || s.StartsWith("KRIT", StringComparison.Ordinal) ? "crit" : s.StartsWith("WARN", StringComparison.Ordinal) || s.StartsWith("AUFF", StringComparison.Ordinal) ? "warn" : "skip";
            Mal.Zeile(g, z[0], Mal.F(9.5f, false), UI.Text, new Rectangle(x, y, wn - UI.S(10), zh), -1); Size m = Mal.PilleMass(g, z[1]); Mal.Pille(g, z[1], st, x + wn, y + (zh - m.Height) / 2); int xd = x + wn + Math.Max(wp, m.Width + UI.S(10));
            Mal.Zeile(g, z[2], Mal.F(9f, false), UI.Muted, new Rectangle(xd, y, x + w - xd, zh), -1); l.Treffer(new Rectangle(x, y, w, zh), "", z[0] + ": " + z[1] + (z[2].Length > 0 ? ". " + z[2] : ""), null); y += zh;
        }
        return y - y0;
    }

    // Laufwerke mit Restleben als Bogen, dazu Temperatur und Zähler
    int MaleSmart(Leinwand l, Graphics g, BerichtAbschnitt a, int x, int y, int w)
    {
        BerichtBlock t = a.Tabelle("Restleben %"); if (t == null) return 0; int gap = UI.S(12), sp = w >= UI.S(640) ? 2 : 1, kw = (w - (sp - 1) * gap) / sp, kh = UI.S(128); Color c = Mal.Komponente("Laufwerke");
        for (int i = 0; i < t.Zeilen.Count; i++)
        {
            Rectangle r = new Rectangle(x + (i % sp) * (kw + gap), y + (i / sp) * (kh + gap), kw, kh); Mal.Flaeche(g, r, Mal.Kachel, 8); double rl = LaufBericht.ErsteZahl(t.Zelle(i, "Restleben %")); int d = UI.S(92); RectangleF b = new RectangleF(r.X + UI.S(14), r.Y + (kh - d) / 2f + UI.S(4), d, d);
            Mal.Bogen(g, b, d * 0.1f, double.IsNaN(rl) ? 0 : rl / 100, rl <= 10 ? UI.Crit : rl <= 30 ? UI.Warn : c, double.NaN); Mal.Zeile(g, double.IsNaN(rl) ? "n/v" : Mal.Zahl(rl, 0) + " %", Mal.F(13f, true), UI.Text, new Rectangle((int)b.X, (int)b.Y + UI.S(26), d, UI.S(26)), 0); Mal.Zeile(g, "Restleben", Mal.F(8.5f, false), UI.Muted, new Rectangle((int)b.X, (int)b.Y + UI.S(52), d, UI.S(16)), 0);
            int tx = (int)b.Right + UI.S(16), tw = r.Right - UI.S(12) - tx, h1 = Mal.Zeilenhoehe(g, Mal.F(9.5f, true)), h2 = Mal.Zeilenhoehe(g, Mal.F(9f, false)) + UI.S(2), ty = r.Y + (kh - h1 - 4 * h2 - UI.S(2)) / 2; string name = t.Zelle(i, "Laufwerk"); int kl = name.IndexOf(" [", StringComparison.Ordinal); if (kl > 0) name = name.Substring(0, kl);
            Mal.Zeile(g, name, Mal.F(9.5f, true), UI.Text, new Rectangle(tx, ty, tw, h1), -1); ty += h1 + UI.S(2);
            string sm = t.Zelle(i, "SMART"); Color sf = sm == "OK" ? UI.Ok : sm.Length > 0 ? UI.Crit : UI.Muted; Mal.Zeile(g, (sm == "OK" ? "SMART in Ordnung" : sm.Length > 0 ? "SMART: " + sm : "SMART nicht lesbar") + (t.Zelle(i, "Größe").Length > 0 ? ", " + t.Zelle(i, "Größe") : ""), Mal.F(9f, false), sf, new Rectangle(tx, ty, tw, h2), -1); ty += h2;
            foreach (string[] z in SmartKacheln(t, i)) if (z[0] == "Temperatur" || z[0] == "Betriebsstunden" || z[0] == "Geschrieben") { Mal.Zeile(g, z[0], Mal.F(9f, false), UI.Muted, new Rectangle(tx, ty, tw, h2), -1); Mal.Zeile(g, z[1], Mal.F(9f, true), UI.Text, new Rectangle(tx, ty, tw, h2), 1); ty += h2; }
            string auf = t.Zelle(i, "Auffällig"); l.Treffer(r, "", name + (auf.Length > 0 ? ". Auffällig: " + auf : ". Keine auffälligen Werte."), null);
        }
        return ((t.Zeilen.Count + sp - 1) / sp) * (kh + gap) + UI.S(6);
    }

    // Belegung der Volumes als Balken
    int MaleVolumes(Leinwand l, Graphics g, BerichtAbschnitt a, int x, int y, int w)
    {
        BerichtBlock t = a.Tabelle("Frei %"); if (t == null) return 0; int y0 = y, zh = UI.S(34), wn = Math.Min(UI.S(200), w / 4), wt = UI.S(190); Color c = Mal.Komponente("Laufwerke");
        y += Mal.Absatz(g, "Belegung", Mal.F(10f, true), UI.Text, x, y, w, 1) + UI.S(6);
        for (int i = 0; i < t.Zeilen.Count; i++)
        {
            double frei = LaufBericht.ErsteZahl(t.Zelle(i, "Frei %")); if (double.IsNaN(frei)) continue; string lw = t.Zelle(i, "LW").Trim(':', ' '), name = (lw.Length > 0 ? lw + ":  " : "") + t.Zelle(i, "Bezeichnung");
            Mal.Zeile(g, name, Mal.F(9.5f, false), UI.Text, new Rectangle(x, y, wn - UI.S(10), zh), -1); Mal.Balken(g, new Rectangle(x + wn, y + (zh - UI.S(10)) / 2, w - wn - wt, UI.S(10)), 1 - frei / 100, frei < 5 ? UI.Crit : frei < 12 ? UI.Warn : c, double.NaN);
            Mal.Zeile(g, t.Zelle(i, "Frei") + " von " + t.Zelle(i, "Größe") + " frei", Mal.F(9f, false), UI.Text, new Rectangle(x + w - wt + UI.S(10), y, wt - UI.S(10), zh), 1); l.Treffer(new Rectangle(x, y, w, zh), "", name + ": " + Mal.Zahl(100 - frei, 1) + " % belegt, " + t.Zelle(i, "Dateisystem"), null); y += zh;
        }
        return y - y0 + UI.S(14);
    }
}
