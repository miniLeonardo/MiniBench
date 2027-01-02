// Ergebnisseite, Ansicht Befunde (Teilklasse DiagGui)
public partial class DiagGui
{
    // Ereignisprüfungen des Berichts zu den Spuren des Zeitstrahls; leer = kein Eintrag im Zeitstrahl
    internal static string EreignisSpur(string pruefung)
    {
        string p = pruefung ?? "";
        if (p.IndexOf("Controllerfehler", StringComparison.OrdinalIgnoreCase) >= 0 || p.StartsWith("Datenträger", StringComparison.OrdinalIgnoreCase) || p.IndexOf("Dateisystem", StringComparison.OrdinalIgnoreCase) >= 0) return "Datenträger";
        if (p.StartsWith("Windows-Update", StringComparison.OrdinalIgnoreCase)) return "Updates";
        if (p.StartsWith("Dienst", StringComparison.OrdinalIgnoreCase)) return "Dienste";
        if (p.IndexOf("WHEA", StringComparison.OrdinalIgnoreCase) >= 0) return "Hardware";
        if (p.IndexOf("Treiberfehler", StringComparison.OrdinalIgnoreCase) >= 0 || p.IndexOf("Anzeigetreiber", StringComparison.OrdinalIgnoreCase) >= 0) return "Grafik";
        if (p.IndexOf("Application", StringComparison.OrdinalIgnoreCase) >= 0 || p.StartsWith("Programm", StringComparison.OrdinalIgnoreCase)) return "Programme";
        if (p.StartsWith("Unerwartet", StringComparison.OrdinalIgnoreCase) || p.IndexOf("Bluescreen", StringComparison.OrdinalIgnoreCase) >= 0) return "Stabilität";
        return "";
    }
    static bool SpurPasst(string spur, BefundInfo b)
    {
        switch (spur)
        {
            case "Datenträger": return b.Bereich == "Datenträger" || b.Bereich == "Dateisystem";
            case "Hardware": return b.Text.IndexOf("WHEA", StringComparison.OrdinalIgnoreCase) >= 0;
            case "Stabilität": return b.Bereich == "Stabilität" || b.Bereich == "Absturz";
            case "Programme": return b.Text.IndexOf("Programm", StringComparison.OrdinalIgnoreCase) >= 0;
            default: return b.Bereich == spur;
        }
    }

    int MaleBefunde(Leinwand l, Graphics g, int w)
    {
        int gap = UI.S(14), y = 0;
        if (erg.Infos.Count == 0)
        {
            Rectangle k = new Rectangle(0, 0, w, UI.S(110)); Rectangle i = Mal.KarteMitTitel(g, k, "Befunde", "");
            Diagramm.Leer(g, i, erg.NK < 0 ? "Zu dieser Prüfung sind keine Befunde gespeichert: Sie enthält keine Diagnose, oder der Berichtsordner fehlt." : erg.NK + erg.NW + erg.NI > 0 ? String.Format("Gemeldet wurden {0} kritische Befunde, {1} Warnungen und {2} Hinweise. Die Texte sind nicht gespeichert, weil der Berichtsordner dieser Prüfung fehlt.", erg.NK, erg.NW, erg.NI) : "Keine kritischen Befunde, keine Warnungen und keine Hinweise.");
            return k.Bottom;
        }
        y += MaleZeitstrahl(l, g, w, gap);

        ergBefund = Math.Max(0, Math.Min(erg.Infos.Count - 1, ergBefund));
        // Filter nach Stufe; zeigt ein Verweis auf einen Befund außerhalb des Filters, gilt der Filter nicht mehr
        if (ergFilter.Length > 0 && erg.Infos[ergBefund].Stufe != ergFilter) ergFilter = "";
        string[][] stufen = new string[][] { new string[] { "", "Alle" }, new string[] { "KRITISCH", "Kritisch" }, new string[] { "WARNUNG", "Warnungen" }, new string[] { "INFO", "Hinweise" } }; int arten = 0, fx = 0, fh = 0;
        for (int s = 1; s < 4; s++) if (ZahlStufe(stufen[s][0]) > 0) arten++;
        if (arten > 1) for (int s = 0; s < 4; s++)
        {
            int zahl = s == 0 ? erg.Infos.Count : ZahlStufe(stufen[s][0]); if (zahl == 0) continue; string st = stufen[s][0];
            Rectangle fr = Diagramm.Wahl(l, g, stufen[s][1] + "  " + zahl, ergFilter == st, fx, y, "Filter " + stufen[s][1], s == 0 ? "Zeigt alle Befunde." : "Zeigt nur diese Stufe.", delegate { ergFilter = st; if (st.Length > 0 && erg.Infos[ergBefund].Stufe != st) ergBefund = ErsterBefund(st); OrdneErgebnis(true); }); fx = fr.Right + UI.S(8); fh = fr.Height;
        }
        if (fh > 0) y += fh + UI.S(10);
        // Gebündelte Befunde (ab v4.25) stehen unter ihrem Kopf. Führt ein Verweis auf einen davon, klappt das Bündel auf.
        BefundInfo gewaehlt = erg.Infos[ergBefund]; if (gewaehlt.Kopf != null && ImFilter(gewaehlt.Kopf)) ergBuendelAuf = true;
        List<int> liste = new List<int>();
        for (int n = 0; n < erg.Infos.Count; n++)
        {
            BefundInfo b = erg.Infos[n]; if (!ImFilter(b) || (b.Kopf != null && ImFilter(b.Kopf))) continue; liste.Add(n);
            if (ergBuendelAuf) foreach (BefundInfo f in b.Folgen) if (ImFilter(f)) liste.Add(erg.Infos.IndexOf(f));
        }
        int lw = Math.Max(UI.S(300), (w - gap) * 42 / 100), zh = UI.S(58), zf = UI.S(36), rand = UI.S(9), hoeheL = 2 * rand - UI.S(4); foreach (int n in liste) hoeheL += (UnterKopf(erg.Infos[n]) ? zf : zh) + UI.S(4);
        int hoeheR = MaleBefund(l, g, new Rectangle(lw + gap, y, w - lw - gap, 0), erg.Infos[ergBefund], false);
        int h = Math.Max(hoeheL, hoeheR);
        Rectangle links = new Rectangle(0, y, lw, h), rechts = new Rectangle(lw + gap, y, w - lw - gap, h);
        Mal.Karte(g, links); Mal.Karte(g, rechts);
        int zy = y + rand;
        foreach (int n in liste)
        {
            BefundInfo b = erg.Infos[n]; bool an = n == ergBefund;
            if (UnterKopf(b)) { MaleFolge(l, g, new Rectangle(rand + UI.S(26), zy, lw - 2 * rand - UI.S(26), zf), b, n, an); zy += zf + UI.S(4); continue; }
            Rectangle z = new Rectangle(rand, zy, lw - 2 * rand, zh); int folgen = 0; foreach (BefundInfo f in b.Folgen) if (ImFilter(f)) folgen++;
            if (an) { Mal.Flaeche(g, z, UI.AccentSoft, 8); Mal.Rand(g, z, UI.Accent, 8, UI.SF(1.2f)); }
            Rectangle q = new Rectangle(z.X + UI.S(10), z.Y + (zh - UI.S(34)) / 2, UI.S(34), UI.S(34)); Mal.Marke(g, b.Symbol, b.StufeFarbe, q);
            Color v, hg; UI.BadgeColors(b.StufeFarbe, out v, out hg);
            int kb = folgen > 0 ? Mal.Breite(g, "+" + folgen, Mal.F(9f, true)) + UI.S(40) : 0;
            int x = q.Right + UI.S(12), tw = z.Right - UI.S(10) - kb - x, h1 = Mal.Zeilenhoehe(g, Mal.F(9f, false)), h2 = Mal.Zeilenhoehe(g, Mal.F(9.5f, true)), ty = z.Y + (zh - h1 - h2) / 2;
            Mal.Zeile(g, b.StufeWort + ", " + b.Bereich, Mal.F(9f, false), v, new Rectangle(x, ty, tw, h1), -1);
            Mal.Zeile(g, b.Titel, Mal.F(9.5f, true), UI.Text, new Rectangle(x, ty + h1, tw, h2), -1);
            int ziel = n; l.Treffer(z, "Befund " + n, b.Text, delegate { ergBefund = ziel; OrdneErgebnis(true); });
            if (folgen > 0)
            {
                Rectangle kz = new Rectangle(z.Right - kb, z.Y + UI.S(12), kb - UI.S(8), zh - UI.S(24)); Mal.Flaeche(g, kz, an ? UI.Mix(UI.AccentSoft, UI.Accent, 0.16) : Mal.Kachel, 20);
                Mal.Zeile(g, "+" + folgen, Mal.F(9f, true), an ? UI.Accent : UI.Text, new Rectangle(kz.X, kz.Y, kz.Width - UI.S(18), kz.Height), 0); Mal.Symbol(g, ergBuendelAuf ? "\uE70E" : "\uE70D", 7.5f, an ? UI.Accent : UI.Muted, new Rectangle(kz.Right - UI.S(24), kz.Y, UI.S(16), kz.Height));
                l.Treffer(kz, "Bündel", ergBuendelAuf ? "Klappt die zugehörigen Befunde zu." : FolgenText(folgen) + ". Klappt sie darunter auf.", delegate { ergBuendelAuf = !ergBuendelAuf; if (!ergBuendelAuf && erg.Infos[ergBefund].Kopf != null) ergBefund = ziel; OrdneErgebnis(true); }).Radius = 20;
            }
            zy += zh + UI.S(4);
        }
        MaleBefund(l, g, rechts, erg.Infos[ergBefund], true);
        return y + h;
    }

    bool ImFilter(BefundInfo b) { return ergFilter.Length == 0 || b.Stufe == ergFilter; }
    bool UnterKopf(BefundInfo b) { return b.Kopf != null && ImFilter(b.Kopf); }
    static string FolgenText(int n) { return n == 1 ? "1 weiterer Befund passt dazu" : n + " weitere Befunde passen dazu"; }
    // Kurzer Name eines gebündelten Befunds: bei einem Rückstand der Messwert, sonst die Überschrift
    static string FolgeName(BefundInfo b) { string n; double p; return BefundHilfe.Rueckstand(b.Text, out n, out p) ? n.Replace(" (Prozessorgrafik)", ", Prozessorgrafik") : b.Titel; }

    // Zeile eines gebündelten Befunds in der Liste: Name und Rückstand, links verbunden mit dem Kopf
    void MaleFolge(Leinwand l, Graphics g, Rectangle z, BefundInfo b, int n, bool an)
    {
        Color v, hg; UI.BadgeColors(b.StufeFarbe, out v, out hg); using (Pen p = new Pen(UI.Line, UI.SF(1.5f))) g.DrawLine(p, z.X - UI.S(4), z.Y - UI.S(4), z.X - UI.S(4), z.Bottom);
        if (an) { Mal.Flaeche(g, z, UI.AccentSoft, 7); Mal.Rand(g, z, UI.Accent, 7, UI.SF(1.2f)); }
        Mal.Symbol(g, b.Symbol, 9.5f, v, new Rectangle(z.X + UI.S(8), z.Y, UI.S(20), z.Height)); string name; double pct; int wb = 0;
        if (BefundHilfe.Rueckstand(b.Text, out name, out pct)) { string t = "\u2212" + Mal.Zahl(pct, 0) + " %"; wb = Mal.Breite(g, t, Mal.F(9.5f, true)) + UI.S(10); Mal.Zeile(g, t, Mal.F(9.5f, true), v, new Rectangle(z.Right - wb - UI.S(8), z.Y, wb, z.Height), 1); }
        int x = z.X + UI.S(36); Mal.Zeile(g, FolgeName(b), Mal.F(9.5f, false), UI.Text, new Rectangle(x, z.Y, z.Right - UI.S(12) - wb - x, z.Height), -1);
        l.Treffer(z, "Befund " + n, b.StufeWort + ", " + b.Bereich + ": " + b.Text, delegate { ergBefund = n; OrdneErgebnis(true); }).Radius = 7;
    }

    // Alle Befunde eines Bündels mit Balken: was gemessen wurde gegenüber dem Median früherer Läufe
    int MaleFolgen(Leinwand l, Graphics g, BefundInfo b, int x, int y, int w)
    {
        int y0 = y, zh = UI.S(34), wn = w * 46 / 100, wp = UI.S(56); y += Mal.Absatz(g, FolgenText(b.Folgen.Count), Mal.F(10f, true), UI.Text, x, y, w, 1) + UI.S(2);
        y += Mal.Absatz(g, "Nach der Reinigung den Benchmark wiederholen. Was dann noch zurückliegt, hat eine andere Ursache.", Mal.F(9f, false), UI.Muted, x, y, w, 0) + UI.S(6);
        foreach (BefundInfo f in b.Folgen)
        {
            using (Pen p = new Pen(UI.Line)) g.DrawLine(p, x, y, x + w, y); string name; double pct; int ziel = erg.Infos.IndexOf(f);
            if (BefundHilfe.Rueckstand(f.Text, out name, out pct))
            {
                Mal.Zeile(g, FolgeName(f), Mal.F(9.5f, false), UI.Text, new Rectangle(x, y, wn - UI.S(10), zh), -1);
                Mal.Balken(g, new Rectangle(x + wn, y + (zh - UI.S(8)) / 2, w - wn - wp, UI.S(8)), 1 - pct / 100, Mal.Komponente(name.StartsWith("GPU", StringComparison.Ordinal) ? "GPU" : "CPU"), double.NaN);
                Mal.Zeile(g, "\u2212" + Mal.Zahl(pct, 0) + " %", Mal.F(9.5f, true), UI.Text, new Rectangle(x + w - wp, y, wp, zh), 1);
            }
            else Mal.Zeile(g, FolgeName(f), Mal.F(9.5f, false), UI.Text, new Rectangle(x, y, w, zh), -1);
            l.Treffer(new Rectangle(x - UI.S(6), y, w + UI.S(12), zh), "Folge " + ziel, f.Text + " Zeigt diesen Befund.", delegate { ergBefund = ziel; OrdneErgebnis(true); }); y += zh;
        }
        return y - y0;
    }

    int ZahlStufe(string stufe) { int n = 0; foreach (BefundInfo b in erg.Infos) if (b.Stufe == stufe) n++; return n; }

    // Ereignisse aus den Windows-Protokollen je Spur über den Prüfzeitraum
    int MaleZeitstrahl(Leinwand l, Graphics g, int w, int gap)
    {
        List<BerichtEreignis> alle = erg.Bericht.Ereignisse; DateTime ende = DatumVon(erg.Datum);
        if (alle.Count == 0 || ende == DateTime.MinValue) return 0;
        int tage = Math.Max(1, erg.Bericht.EreignisTage); DateTime von = ende.Date.AddDays(-tage + 1); ende = ende.Date.AddDays(1);
        List<string> spuren = new List<string>(); foreach (string s in new string[] { "Stabilität", "Hardware", "Datenträger", "Grafik", "Dienste", "Programme", "Updates" }) foreach (BerichtEreignis e in alle) if (e.Zeit >= von && e.Zeit < ende && EreignisSpur(e.Pruefung) == s) { spuren.Add(s); break; }
        if (spuren.Count == 0) return 0;
        int zh = UI.S(34), h = UI.S(54) + UI.S(18) + spuren.Count * zh + UI.S(36); Rectangle k = new Rectangle(0, 0, w, h);
        Rectangle i = Mal.KarteMitTitel(g, k, "Zeitliche Einordnung", "letzte " + tage + " Tage, aus den Windows-Protokollen");
        int nw = UI.S(120), x0 = i.X + nw, bw = i.Width - nw - UI.S(12), y0 = i.Y + UI.S(18); double ganz = (ende - von).TotalDays; Font f = Mal.F(9f, false); int fh = Mal.Zeilenhoehe(g, f);
        Func<DateTime, int> X = delegate(DateTime t) { return x0 + (int)Math.Round((t - von).TotalDays / ganz * bw); };
        for (int s = 0; s < spuren.Count; s++)
        {
            int y = y0 + s * zh + zh / 2; Mal.Zeile(g, spuren[s], Mal.F(9.5f, false), UI.Text, new Rectangle(i.X, y - fh, nw - UI.S(10), 2 * fh), -1);
            using (Pen n = new Pen(Mal.Spur, UI.SF(2f))) g.DrawLine(n, x0, y, x0 + bw, y);
            string stufe = "info"; int ziel = -1; for (int b = 0; b < erg.Infos.Count; b++) if (SpurPasst(spuren[s], erg.Infos[b])) { stufe = erg.Infos[b].StufeFarbe; ziel = b; break; }
            Color c, hg; UI.BadgeColors(stufe, out c, out hg);
            // Dicht beieinander liegende Ereignisse als ein Punkt mit Zähler im Hinweis
            for (int e = 0; e < alle.Count; e++)
            {
                if (alle[e].Zeit < von || alle[e].Zeit >= ende || EreignisSpur(alle[e].Pruefung) != spuren[s]) continue;
                int x = X(alle[e].Zeit), n = 1; string text = alle[e].Zeit.ToString("dd.MM.yyyy HH:mm", CultureInfo.InvariantCulture) + ", " + alle[e].Pruefung + (alle[e].Meldung.Length > 0 ? ": " + alle[e].Meldung : "");
                while (e + 1 < alle.Count) { int m = e + 1; while (m < alle.Count && EreignisSpur(alle[m].Pruefung) != spuren[s]) m++; if (m >= alle.Count || alle[m].Zeit >= ende || X(alle[m].Zeit) - x > UI.S(9)) break; e = m; n++; }
                if (n > 1) text = n + " Ereignisse bis " + alle[e].Zeit.ToString("dd.MM.yyyy HH:mm", CultureInfo.InvariantCulture) + ", das erste: " + text;
                Mal.Punkt(g, x, y, UI.SF(n > 4 ? 7 : 6), c, UI.Panel);
                int zi = ziel; Leinwand.Feld fe = l.Treffer(new Rectangle(x - UI.S(9), y - UI.S(9), UI.S(18), UI.S(18)), "", text, zi >= 0 ? (Action)delegate { ergBefund = zi; OrdneErgebnis(true); } : null); fe.Radius = 20;
            }
        }
        int unten = y0 + spuren.Count * zh;
        // Marke des vorigen Laufs, falls er im Zeitraum liegt
        DateTime vor = erg.Vor != null ? DatumVon(erg.Vor.Datum) : DateTime.MinValue;
        if (vor >= von && vor < ende)
        {
            int x = X(vor); using (Pen n = new Pen(UI.Accent, UI.SF(1.2f))) { n.DashPattern = new float[] { 3f, 3f }; g.DrawLine(n, x, i.Y + UI.S(2), x, unten); }
            string t = "vorige Prüfung " + vor.ToString("dd.MM.", CultureInfo.InvariantCulture); int tw = Mal.Breite(g, t, f); Mal.Text(g, t, f, UI.Accent, x + UI.S(6) + tw > i.Right ? x - UI.S(6) - tw : x + UI.S(6), i.Y);
        }
        int teile = Math.Min(tage, bw >= UI.S(600) ? 4 : 2);
        for (int n = 0; n <= teile; n++) { DateTime t = von.AddDays(Math.Round((ganz - 1) * n / teile)); Mal.Zeile(g, t.ToString("dd.MM.", CultureInfo.InvariantCulture), f, UI.Muted, new Rectangle(X(t) - UI.S(30) + (n == 0 ? UI.S(14) : 0), unten + UI.S(4), UI.S(60), fh), 0); }
        return h + gap;
    }

    // Rechte Karte: ein Befund mit Zahlen und nächsten Schritten. Liefert die nötige Höhe; malen = false misst nur.
    int MaleBefund(Leinwand l, Graphics g, Rectangle r, BefundInfo b, bool malen)
    {
        // Zum Messen auf eine leere Leinwand und außerhalb des Bilds zeichnen, damit keine doppelten Trefferflächen entstehen
        Leinwand z = l; Graphics gg = g; Bitmap bm = null;
        if (!malen) { z = new Leinwand(); bm = new Bitmap(1, 1, System.Drawing.Imaging.PixelFormat.Format32bppRgb); gg = Graphics.FromImage(bm); }
        try
        {
            int p = UI.S(22), x = r.X + p, w = r.Width - 2 * p, y = r.Y + UI.S(20);
            Rectangle pi = Mal.Pille(gg, b.StufeWort, b.StufeFarbe, x, y);
            if (erg.VorBefunde != null)
            {
                bool alt = erg.VorBefunde.ContainsKey(BefundHilfe.Schluessel(b.Bereich, b.Text)); string t = alt ? "schon bei der Prüfung vom " + DatumKurz(erg.VorDiagnose.Datum) : "neu seit der Prüfung vom " + DatumKurz(erg.VorDiagnose.Datum);
                Mal.Zeile(gg, t, Mal.F(9f, false), UI.Muted, new Rectangle(pi.Right + UI.S(10), pi.Y, x + w - pi.Right - UI.S(10), pi.Height), -1);
            }
            y = pi.Bottom + UI.S(10);
            y += Mal.Absatz(gg, b.Titel, Mal.F(13f, true), UI.Text, x, y, w, 0) + UI.S(4);
            if (b.Rest.Length > 0) y += Mal.Absatz(gg, b.Rest, Mal.F(9.5f, false), UI.Muted, x, y, w, 0) + UI.S(4);
            y += UI.S(8);
            int f = MaleBefundDaten(z, gg, b, x, y, w); if (f > 0) y += f + UI.S(14);
            if (b.Schritte.Length > 0)
            {
                y += Mal.Absatz(gg, "Was tun", Mal.F(10f, true), UI.Text, x, y, w, 1) + UI.S(6);
                for (int n = 0; n < b.Schritte.Length; n++)
                {
                    if (b.Schritte.Length > 1) Mal.Zeile(gg, (n + 1) + ".", Mal.F(9.5f, false), UI.Text, new Rectangle(x, y, UI.S(18), Mal.Zeilenhoehe(gg, Mal.F(9.5f, false))), 1);
                    int ein = b.Schritte.Length > 1 ? UI.S(24) : 0; y += Mal.Absatz(gg, b.Schritte[n], Mal.F(9.5f, false), UI.Text, x + ein, y, w - ein, 0) + UI.S(6);
                }
                y += UI.S(8);
            }
            else if (!b.Wichtig) y += Mal.Absatz(gg, "Nur zur Information, kein Handlungsbedarf.", Mal.F(9.5f, false), UI.Text, x, y, w, 0) + UI.S(12);
            int kx = x, kh = 0; bool eigen = !ErgFremd;
            if (b.Seite >= 0 && eigen) { int s = b.Seite; Rectangle k = Diagramm.Knopf(z, gg, b.SeiteText, kx, y, true, "Seite", "Wechselt auf die Seite, die bei diesem Befund weiterhilft. Dort startet nichts von selbst.", delegate { ShowPage(s); }); kx = k.Right + UI.S(8); kh = k.Height; }
            int a = AbschnittIndex(b.Abschnitt);
            if (a >= 0)
            {
                string t = "In den Details zeigen"; if (kx > x && kx + Mal.Breite(gg, t, Mal.F(9.75f, false)) + UI.S(30) > x + w) { kx = x; y += kh + UI.S(8); }
                Rectangle k = Diagramm.Knopf(z, gg, t, kx, y, false, "Details", "Öffnet den Abschnitt des Berichts, aus dem dieser Befund stammt.", delegate { ZeigeDetail(a); }); kx = k.Right + UI.S(8); kh = k.Height;
            }
            string url = BefundVerweis(b.Text);
            if (url.Length > 0)
            {
                string t = "Herstellerseite öffnen"; if (kx > x && kx + Mal.Breite(gg, t, Mal.F(9.75f, false)) + UI.S(30) > x + w) { kx = x; y += kh + UI.S(8); }
                Rectangle k = Diagramm.Knopf(z, gg, t, kx, y, false, "Verweis", "Öffnet " + url + " im Browser.", delegate { try { Process.Start(url); } catch (Exception ex) { UI.Hinweis("Die Seite lässt sich nicht öffnen: " + ex.Message, "Herstellerseite", this); } }); kh = k.Height;
            }
            y += kh;
            if (b.Folgen.Count > 0) y += UI.S(20) + MaleFolgen(z, gg, b, x, y + UI.S(20), w);
            else if (b.Kopf != null)
            {
                BefundInfo k = b.Kopf; y += UI.S(16); string t = "Passt zu: " + k.Titel; int th = Mal.Zeilenhoehe(gg, Mal.F(9.5f, false)), tb = Math.Min(w, Mal.Breite(gg, t, Mal.F(9.5f, false)) + UI.S(2));
                Mal.Zeile(gg, t, Mal.F(9.5f, false), UI.Accent, new Rectangle(x, y, tb, th), -1); z.Treffer(new Rectangle(x, y, tb, th), "Kopf", "Zeigt den Befund, zu dem dieser gehört.", delegate { ergBefund = erg.Infos.IndexOf(k); OrdneErgebnis(true); }); y += th;
            }
            return y + UI.S(20) - r.Y;
        }
        finally { if (!malen) { gg.Dispose(); bm.Dispose(); z.Dispose(); } }
    }

    // Webadresse in einem Befund (Treiber- und BIOS-Seiten der Hersteller); nur http und https, nie ein anderes Ziel
    internal static string BefundVerweis(string text)
    {
        System.Text.RegularExpressions.Match m = Finde(text, @"https?://[^\s""'<>]+"); if (!m.Success) return ""; Uri u;
        return Uri.TryCreate(m.Value.TrimEnd('.', ',', ')', ';'), UriKind.Absolute, out u) && (u.Scheme == Uri.UriSchemeHttp || u.Scheme == Uri.UriSchemeHttps) ? u.AbsoluteUri : "";
    }

    // Index eines Abschnitts im Bericht nach dem Anfang seiner Überschrift, -1 = nicht vorhanden
    int AbschnittIndex(string anfang)
    {
        if (String.IsNullOrEmpty(anfang)) return -1;
        List<BerichtAbschnitt> l = erg.Bericht.Abschnitte; for (int i = 0; i < l.Count; i++) if (l[i].Titel.StartsWith(anfang, StringComparison.OrdinalIgnoreCase)) return i;
        return -1;
    }

    static System.Text.RegularExpressions.Match Finde(string s, string muster) { return System.Text.RegularExpressions.Regex.Match(s ?? "", muster, System.Text.RegularExpressions.RegexOptions.IgnoreCase); }

    // Zahlen zum Befund: Balken, wenn zwei Werte gegeneinanderstehen, Kacheln mit Angaben des Laufwerks, Liste der Ereignisse
    int MaleBefundDaten(Leinwand l, Graphics g, BefundInfo b, int x, int y, int w)
    {
        System.Text.RegularExpressions.Match m;
        // Speichertakt
        m = Finde(b.Text, @"f.r DDR\d-(\d{4,5}) ausgelegt, laufen aber nur mit (\d{4,5}) MT/s");
        if (m.Success)
        {
            double soll = double.Parse(m.Groups[1].Value, CultureInfo.InvariantCulture), ist = double.Parse(m.Groups[2].Value, CultureInfo.InvariantCulture);
            int h = MaleZweiWerte(g, x, y, w, m.Groups[2].Value + " MT/s eingestellt", m.Groups[1].Value + " MT/s möglich, " + Mal.Zahl((soll - ist) / ist * 100, 0) + " % mehr", ist / soll, Mal.Komponente("RAM"));
            List<string[]> k = new List<string[]>(); if (erg.Eintrag != null && erg.Eintrag.Ram.Length > 0) k.Add(new string[] { "Speicher", erg.Eintrag.Ram });
            k.Add(new string[] { "Module", RamModule().ToString(Mal.De) }); double p = ErgPct("RAM"); if (!double.IsNaN(p)) k.Add(new string[] { "Leistung", Mal.Zahl(p, 0) + " % der Referenz" });
            return h + UI.S(10) + Diagramm.Kacheln(l, g, k, x, y + h + UI.S(10), w, UI.S(140));
        }
        // Messwert gegen frühere Läufe
        m = Finde(b.Text, @"\(([\d.,]+) (\S+) statt Median ([\d.,]+)");
        if (m.Success)
        {
            double ist = LaufBericht.ZahlDe(m.Groups[1].Value), soll = LaufBericht.ZahlDe(m.Groups[3].Value);
            if (ist > 0 && soll > ist) return MaleZweiWerte(g, x, y, w, m.Groups[1].Value + " " + m.Groups[2].Value + " in dieser Prüfung", Mal.Zahl(soll, 0) + " " + m.Groups[2].Value + " im Median früherer Prüfungen", ist / soll, b.Komponente.Length > 0 ? Mal.Komponente(b.Komponente) : UI.Accent);
        }
        // Freier Platz: Volume aus dem Bericht
        m = Finde(b.Text, @"Laufwerk ([A-Z]): nur ([\d.,]+) % frei \(([^)]+)\)");
        if (m.Success)
        {
            double frei = LaufBericht.ZahlDe(m.Groups[2].Value), gesamt = double.NaN; BerichtAbschnitt a = erg.Bericht.Abschnitt("Datenträger und Volumes"); BerichtBlock t = a != null ? a.Tabelle("LW") : null; string gross = "";
            if (t != null) for (int i = 0; i < t.Zeilen.Count; i++) if (t.Zelle(i, "LW").Trim(':', ' ') == m.Groups[1].Value) { gross = t.Zelle(i, "Größe"); gesamt = LaufBericht.ErsteZahl(gross); }
            return MaleZweiWerte(g, x, y, w, Mal.Zahl(100 - frei, 1) + " % belegt", m.Groups[3].Value + " frei" + (gross.Length > 0 ? " von " + gross : ""), 1 - frei / 100, frei < 5 ? UI.Crit : UI.Warn);
        }
        // Laufwerk: Zeile der SMART-Tabelle
        m = Finde(b.Text, @"\[(/dev/\w+)\]");
        BerichtAbschnitt sm = erg.Bericht.Abschnitt("SMART"); BerichtBlock st = sm != null ? sm.Tabelle("Laufwerk") : null;
        if (m.Success && st != null)
            for (int i = 0; i < st.Zeilen.Count; i++)
                if (st.Zelle(i, "Laufwerk").IndexOf(m.Groups[1].Value + "]", StringComparison.Ordinal) >= 0) return Diagramm.Kacheln(l, g, SmartKacheln(st, i), x, y, w, UI.S(130));
        // Ereignisse der Prüfung, aus der der Befund stammt
        List<BerichtEreignis> er = new List<BerichtEreignis>(); string kopf = b.Text.Split(':')[0];
        foreach (BerichtEreignis e in erg.Bericht.Ereignisse) if (e.Pruefung.Length > 8 && (b.Text.StartsWith(e.Pruefung, StringComparison.OrdinalIgnoreCase) || e.Pruefung == kopf)) er.Add(e);
        if (er.Count > 0)
        {
            int n = Math.Min(4, er.Count), zh = UI.S(42), h = UI.S(12) + n * zh; Mal.Flaeche(g, new Rectangle(x, y, w, h), Mal.Kachel, 8);
            for (int i = 0; i < n; i++)
            {
                BerichtEreignis e = er[er.Count - 1 - i]; Rectangle z = new Rectangle(x + UI.S(14), y + UI.S(6) + i * zh, w - UI.S(28), zh); int h1 = Mal.Zeilenhoehe(g, Mal.F(9f, true)), ty = z.Y + (zh - 2 * h1) / 2;
                Mal.Zeile(g, e.Zeit.ToString("dd.MM.yyyy HH:mm:ss", CultureInfo.InvariantCulture) + (e.Id.Length > 0 ? ", Ereignis " + e.Id : ""), Mal.F(9f, true), UI.Text, new Rectangle(z.X, ty, z.Width, h1), -1);
                Mal.Zeile(g, e.Meldung.Length > 0 ? e.Meldung : e.Quelle, Mal.F(9f, false), UI.Muted, new Rectangle(z.X, ty + h1, z.Width, h1), -1);
                if (e.Meldung.Length > 0) l.Treffer(z, "", e.Meldung, null);
            }
            return h;
        }
        return 0;
    }

    int MaleZweiWerte(Graphics g, int x, int y, int w, string ist, string soll, double anteil, Color c)
    {
        int p = UI.S(16), h1 = Mal.Zeilenhoehe(g, Mal.F(12f, true)), h2 = Mal.Zeilenhoehe(g, Mal.F(10f, false)), bh = UI.S(26), h = 2 * p + h1 + h2 + bh + UI.S(16);
        Mal.Flaeche(g, new Rectangle(x, y, w, h), Mal.Grund, 8);
        Mal.Zeile(g, ist, Mal.F(12f, true), UI.Text, new Rectangle(x + p, y + p, w - 2 * p, h1), -1);
        Rectangle b = new Rectangle(x + p, y + p + h1 + UI.S(8), w - 2 * p, bh);
        using (GraphicsPath gp = UI.Round(b, UI.SF(5))) using (Pen n = new Pen(c, UI.SF(1.5f))) { n.DashPattern = new float[] { 3f, 2f }; g.DrawPath(n, gp); }
        Mal.Flaeche(g, new Rectangle(b.X, b.Y, Math.Max(UI.S(8), (int)(b.Width * Math.Max(0, Math.Min(1, anteil)))), bh), c, 5);
        Mal.Zeile(g, soll, Mal.F(10f, false), UI.Muted, new Rectangle(x + p, b.Bottom + UI.S(8), w - 2 * p, h2), 1);
        return h;
    }

    // Angaben zu einem Laufwerk aus der SMART-Tabelle; leere Zellen fallen weg
    static List<string[]> SmartKacheln(BerichtBlock t, int z)
    {
        List<string[]> r = new List<string[]>();
        foreach (string[] s in new string[][] { new string[] { "SMART", "SMART-Zustand", "" }, new string[] { "Restleben %", "Restleben", " %" }, new string[] { "Temp °C", "Temperatur", " °C" }, new string[] { "Betriebsstd.", "Betriebsstunden", "" }, new string[] { "Einschaltz.", "Einschaltzyklen", "" }, new string[] { "Geschrieben", "Geschrieben", "" }, new string[] { "Firmware", "Firmware", "" } })
        {
            string v = t.Zelle(z, s[0]); if (v.Length == 0 || v == "n/v" || (v == "0" && s[0] == "Temp °C")) continue;   // 0 °C melden USB-Sticks ohne Sensor
            long n; if (v.Length > 3 && s[0] != "Firmware" && long.TryParse(v, NumberStyles.None, CultureInfo.InvariantCulture, out n)) v = n.ToString("N0", Mal.De);
            r.Add(new string[] { s[1], v + s[2] });
        }
        return r;
    }
}
