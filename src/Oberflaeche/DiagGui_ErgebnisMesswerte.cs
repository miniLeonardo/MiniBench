// Ergebnisseite, Ansicht Messwerte (Teilklasse DiagGui)
public partial class DiagGui
{
    // Messung im Bericht -> Schlüssel im Datenbankeintrag. Gleiche Reihenfolge wie die Anzeige, wenn Benchmark.csv fehlt.
    static readonly string[][] messSchluessel = new string[][] {
        new string[] { "CPU", "Einzelkern", "CPU|ST", "Punkte" }, new string[] { "CPU", "Mehrkern", "CPU|MT", "Punkte" }, new string[] { "CPU", "AES-256 verschlüsseln", "CPU|AES", "MB/s" },
        new string[] { "CPU", "SHA-256 Prüfsumme", "CPU|SHA", "MB/s" }, new string[] { "CPU", "Kompression (Deflate)", "CPU|DEFL", "MB/s" },
        new string[] { "RAM", "Lesen", "RAM|Lesen", "GB/s" }, new string[] { "RAM", "Schreiben", "RAM|Schreiben", "GB/s" }, new string[] { "RAM", "Kopieren", "RAM|Kopieren", "GB/s" }, new string[] { "RAM", "Latenz", "RAM|Latenz", "ns" },
        new string[] { "GPU", "Grafikspeicher-Durchsatz", "GPU|VMB", "GB/s" }, new string[] { "GPU", "Desktop-Komposition", "GPU|DWM", "Bilder/s" }, new string[] { "GPU", "Rendertest", "GPU|REND", "Bilder/s" },
        new string[] { "GPU", "Rendertest 1-%-Low", "GPU|REND1", "Bilder/s" }, new string[] { "GPU", "Rendertest 0,1-%-Low", "GPU|REND01", "Bilder/s" }, new string[] { "GPU", "Rendertest Punktzahl", "GPU|RPKT", "Punkte" } };
    static readonly string[][] diskArten = new string[][] {
        new string[] { "seq. lesen", "SR", "MB/s", "Lesen am Stück" }, new string[] { "seq. schreiben", "SW", "MB/s", "Schreiben am Stück" }, new string[] { "4K zufällig QD1", "R1", "IOPS", "4K-Zufallszugriff lesen" },
        new string[] { "4K zufällig 8 Threads", "R8", "IOPS", "4K-Zufallszugriff, 8 Threads" }, new string[] { "4K zufällig schreiben QD1", "W1", "IOPS", "4K-Zufallszugriff schreiben" } };

    // Messwerte einer Komponente: aus Benchmark.csv, ohne Anhang aus dem Datenbankeintrag (dann ohne Prozent der Referenz)
    internal List<BerichtMesswert> WerteFuer(string gruppe)
    {
        List<BerichtMesswert> r = new List<BerichtMesswert>();
        foreach (BerichtMesswert m in erg.Bericht.Messwerte) if (m.Gruppe == gruppe) r.Add(m);
        DbEntry e = erg.Eintrag; if (r.Count > 0 || e == null) return r;
        if (gruppe == "Laufwerke")
        {
            foreach (KeyValuePair<string, Dictionary<string, double>> kv in e.LaufwerkWerte())
                foreach (string[] a in diskArten) { double v; if (kv.Value.TryGetValue(a[1], out v)) { BerichtMesswert m = new BerichtMesswert(); m.Gruppe = gruppe; m.Laufwerk = kv.Key; m.Art = a[0]; m.Messung = kv.Key + " " + a[0]; m.Einheit = a[2]; m.Wert = v; SetzeProzent(m); r.Add(m); } }
        }
        else foreach (string[] s in messSchluessel) if (s[0] == gruppe && e.Get(s[2]) > 0) { BerichtMesswert m = new BerichtMesswert(); m.Gruppe = gruppe; m.Messung = s[1]; m.Einheit = s[3]; m.Wert = e.Get(s[2]); SetzeProzent(m); r.Add(m); }
        return r;
    }
    void SetzeProzent(BerichtMesswert m) { if (erg.Ref != null) m.Referenz = erg.Ref.Prozent(MessKey(erg.Eintrag, m), m.Wert); }

    // Messwert, den „Unter allen Geräten“ und „In den letzten Läufen“ zeigen: der angeklickte (ab v4.21, der HTML-Bericht nannte
    // den Platz je Messwert), sonst der Hauptwert der Komponente (Key leer)
    internal class MessWahl { public string Key = "", Name = "", Einheit = ""; public bool Weniger; }
    internal MessWahl MessWahlFuer(string gruppe)
    {
        MessWahl w = new MessWahl(); w.Name = gruppe == "CPU" ? "Mehrkern" : gruppe == "GPU" ? "Rendertest" : "Lesen"; w.Einheit = RangEinheit(gruppe);
        string[] t = ergMess.Split('|'); if (t.Length < 2 || t[0] != (gruppe == "Laufwerke" ? "DISK" : gruppe)) return w;
        w.Key = ergMess; w.Weniger = t[1] == "Latenz"; foreach (string[] s in messSchluessel) if (s[2] == ergMess) { w.Name = s[1]; w.Einheit = s[3]; }
        if (t.Length == 3) foreach (string[] a in diskArten) if (a[1] == t[2]) { w.Name = a[3] + ", " + KlassenName(t[1]); w.Einheit = a[2]; }
        return w;
    }
    static string KlassenName(string k) { return k == "HDD" ? "Festplatten" : k == "SATA-SSD" ? "SATA-SSDs" : k.StartsWith("NVMe", StringComparison.Ordinal) ? "NVMe PCIe " + k.Substring(4) + ".0" : k; }
    static string HauptKey(string gruppe) { return gruppe == "CPU" ? "CPU|MT" : gruppe == "RAM" ? "RAM|Lesen" : gruppe == "GPU" ? "GPU|REND" : ""; }
    static double MessVon(DbEntry e, string gruppe, MessWahl w) { if (w.Key.Length == 0) return HauptwertVon(e, gruppe); double v = e.Get(w.Key); return v > 0 ? v : double.NaN; }
    static int MessStellen(MessWahl w, double v) { return (w.Einheit == "GB/s" || w.Einheit == "Bilder/s" || w.Einheit == "ns") && v < 1000 ? 1 : 0; }

    // Letzter Lauf davor, der diese Komponente gemessen hat (ein kurzer Benchmark kann einzelne Teile auslassen)
    DbEntry VorFuer(string gruppe)
    {
        DbEntry r = null; if (erg.Eintrag == null) return null;
        foreach (DbEntry e in erg.Laeufe) { if (e.Path == erg.Eintrag.Path) break; if (!double.IsNaN(HauptwertVon(e, gruppe)) && (gruppe != "Laufwerke" || e.LaufwerkWerte().Count > 0)) r = e; }
        return r;
    }

    // Derselbe Messwert in diesem Lauf, NaN = dort nicht gemessen
    static double VorWert(DbEntry e, BerichtMesswert m)
    {
        if (e == null) return double.NaN;
        if (m.Gruppe == "Laufwerke")
        {
            Dictionary<string, double> w; double v; if (!e.LaufwerkWerte().TryGetValue(m.Laufwerk, out w)) return double.NaN;
            foreach (string[] a in diskArten) if (a[0] == m.Art && w.TryGetValue(a[1], out v)) return v;
            return double.NaN;
        }
        string n = m.Messung.Replace(" (Grafikkarte)", "");
        foreach (string[] s in messSchluessel) if (s[0] == m.Gruppe && s[1] == n) { double v = e.Get(s[2]); return v > 0 ? v : double.NaN; }
        return double.NaN;
    }

    // Neuester gemessener Lauf je Gerät (ohne Referenzen), der beste zuerst; das gezeigte Gerät mit dem gezeigten Lauf
    internal List<KeyValuePair<DbEntry, double>> Rangliste(string gruppe) { return Rangliste(gruppe, new MessWahl()); }
    internal List<KeyValuePair<DbEntry, double>> Rangliste(string gruppe, MessWahl w)
    {
        Dictionary<string, DbEntry> neu = new Dictionary<string, DbEntry>(); string eigen = erg.Eintrag != null ? erg.Eintrag.GeraetKey : "";
        foreach (DbEntry e in db)
        {
            if (e.IsReference || String.IsNullOrEmpty(e.GeraetKey) || double.IsNaN(MessVon(e, gruppe, w))) continue;
            if (e.GeraetKey == eigen && e.Path != erg.Eintrag.Path) continue;
            DbEntry a; if (!neu.TryGetValue(e.GeraetKey, out a) || String.Compare(e.Datum, a.Datum, StringComparison.Ordinal) > 0) neu[e.GeraetKey] = e;
        }
        List<KeyValuePair<DbEntry, double>> r = new List<KeyValuePair<DbEntry, double>>(); foreach (DbEntry e in neu.Values) r.Add(new KeyValuePair<DbEntry, double>(e, MessVon(e, gruppe, w)));
        r.Sort(delegate(KeyValuePair<DbEntry, double> a, KeyValuePair<DbEntry, double> b) { return w.Weniger ? a.Value.CompareTo(b.Value) : b.Value.CompareTo(a.Value); });
        return r;
    }
    int Platz(List<KeyValuePair<DbEntry, double>> l) { for (int i = 0; i < l.Count; i++) if (erg.Eintrag != null && l[i].Key.Path == erg.Eintrag.Path) return i + 1; return 0; }

    int MaleMesswerte(Leinwand l, Graphics g, int w)
    {
        int gap = UI.S(14), y = 0;
        Dictionary<string, List<BerichtMesswert>> werte = new Dictionary<string, List<BerichtMesswert>>(); bool etwas = false;
        foreach (string s in resGruppen) { werte[s] = WerteFuer(s); etwas |= werte[s].Count > 0; }
        if (!etwas)
        {
            Rectangle k = new Rectangle(0, 0, w, UI.S(110)); Diagramm.Leer(g, Mal.KarteMitTitel(g, k, "Messwerte", ""), "Dieser Lauf enthält keinen Benchmark. Messwerte entstehen, wenn das Modul Benchmark im Ablauf ist."); return k.Bottom;
        }
        if (!werte.ContainsKey(ergKomponente) || werte[ergKomponente].Count == 0) foreach (string s in resGruppen) if (werte[s].Count > 0) { ergKomponente = s; break; }

        // Auswahl der Komponente: vier Karten mit Bogen
        int kw = (w - 3 * gap) / 4, kh = UI.S(108); bool eng = kw < UI.S(225);
        for (int n = 0; n < 4; n++)
        {
            string s = resGruppen[n]; Hauptwert h = HauptwertFuer(s); bool da = werte[s].Count > 0, an = s == ergKomponente; Color c = Mal.Komponente(s);
            Rectangle r = new Rectangle(n * (kw + gap), y, n == 3 ? w - 3 * (kw + gap) : kw, kh); Mal.Flaeche(g, r, an ? Mal.Kachel : UI.Panel, 10); Mal.Rand(g, r, an ? c : UI.Line, 10, an ? UI.SF(2f) : 1f);
            int d = eng ? UI.S(62) : UI.S(78); RectangleF b = new RectangleF(r.X + UI.S(14), r.Y + (kh - d) / 2f + UI.S(3), d, d);
            Mal.Bogen(g, b, d * 0.11f, double.IsNaN(h.Pct) ? 0 : h.Pct / 150, da ? c : UI.Muted, double.IsNaN(h.Pct) ? double.NaN : 100.0 / 150);
            Mal.Zeile(g, double.IsNaN(h.Pct) ? (da ? "?" : "") : Mal.Zahl(h.Pct, 0), Mal.F(eng ? 11f : 13f, true), UI.Text, Rectangle.Round(b), 0);
            List<KeyValuePair<DbEntry, double>> rang = Rangliste(s); int platz = Platz(rang);
            int x = (int)b.Right + UI.S(14), tw = r.Right - UI.S(10) - x, h1 = Mal.Zeilenhoehe(g, Mal.F(10f, true)), h2 = Mal.Zeilenhoehe(g, Mal.F(9f, false)), ty = r.Y + (kh - h1 - 2 * h2 - UI.S(4)) / 2;
            Mal.Zeile(g, GruppenNameFuer(g, s, Mal.F(10f, true), tw), Mal.F(10f, true), UI.Text, new Rectangle(x, ty, tw, h1), -1);
            Mal.Zeile(g, h.Geraet, Mal.F(9f, false), UI.Muted, new Rectangle(x, ty + h1 + UI.S(2), tw, h2), -1);
            Mal.Zeile(g, !da ? "nicht gemessen" : platz > 0 ? String.Format("Platz {0} von {1}", platz, rang.Count) : "", Mal.F(9f, false), UI.Muted, new Rectangle(x, ty + h1 + h2 + UI.S(4), tw, h2), -1);
            Leinwand.Feld f = l.Treffer(r, "Komponente " + s, h.Geraet + (double.IsNaN(h.Pct) ? (da ? ". Ohne Vergleich mit der Referenz." : ". In diesem Lauf nicht gemessen.") : ". " + Mal.Zahl(h.Pct, 0) + " % der Referenz, der Strich steht bei 100 %."), da ? (Action)delegate { ergKomponente = s; ergMess = ""; OrdneErgebnis(true); } : null); f.Radius = 10;
        }
        y += kh + gap;

        // Links Tabelle und Bildzeiten, rechts Rang und letzte Läufe; im schmalen Fenster untereinander
        string grp = ergKomponente; Color farbe = Mal.Komponente(grp); Hauptwert hw = HauptwertFuer(grp); int lw = (w - gap) * 60 / 100, rw = w - gap - lw, yl = y, yr = y;
        if (w < UI.S(900))
        {
            y += MaleWertTabelle(l, g, new Rectangle(0, y, w, 0), grp, werte[grp], hw) + gap; int hb = (w - gap) / 2;
            int hr = MaleRang(l, g, new Rectangle(0, y, hb, UI.S(200)), grp, hw, farbe); MaleSaeulen(l, g, new Rectangle(w - hb, y, hb, UI.S(200)), grp, hw, farbe); y += hr + gap;
            if (grp == "GPU") foreach (KeyValuePair<string, List<double>> b in erg.Bericht.Bildzeiten) y += MaleBildzeiten(l, g, new Rectangle(0, y, w, UI.S(180)), b, erg.Bericht.Bildzeiten.Count > 1, farbe) + gap;
            if (grp == "Laufwerke") y += MaleLaufwerkTabelle(l, g, y, w, werte[grp], gap);
            return y - gap;
        }
        yl += MaleWertTabelle(l, g, new Rectangle(0, yl, lw, 0), grp, werte[grp], hw) + gap;
        if (grp == "GPU") foreach (KeyValuePair<string, List<double>> b in erg.Bericht.Bildzeiten) yl += MaleBildzeiten(l, g, new Rectangle(0, yl, lw, UI.S(200)), b, erg.Bericht.Bildzeiten.Count > 1, farbe) + gap;
        yr += MaleRang(l, g, new Rectangle(lw + gap, yr, rw, UI.S(168)), grp, hw, farbe) + gap;
        yr += MaleSaeulen(l, g, new Rectangle(lw + gap, yr, rw, UI.S(200)), grp, hw, farbe) + gap;
        y = Math.Max(yl, yr); if (grp == "Laufwerke") y += MaleLaufwerkTabelle(l, g, y, w, werte[grp], gap);
        return y - gap;
    }

    // Alle Laufwerke nebeneinander (ab v4.21, bis dahin nur im HTML-Bericht); ein Klick zeigt die Messwerte des Laufwerks
    int MaleLaufwerkTabelle(Leinwand l, Graphics g, int y, int w, List<BerichtMesswert> werte, int gap)
    {
        List<string> lws = new List<string>(); foreach (BerichtMesswert m in werte) if (m.Laufwerk.Length > 0 && !lws.Contains(m.Laufwerk)) lws.Add(m.Laufwerk); if (lws.Count < 2) return 0;
        Dictionary<string, string> kl = erg.Eintrag != null ? erg.Eintrag.LaufwerkKlassen() : new Dictionary<string, string>(); bool mitKlasse = false; foreach (string s in lws) mitKlasse |= kl.ContainsKey(s) && kl[s].Length > 0;
        string[] kopf = new string[] { "Lesen", "Schreiben", "4K lesen", "4K, 8 Threads", "4K schreiben" }; int zh = UI.S(46), hk = UI.S(26); Rectangle k = new Rectangle(0, y, w, UI.S(48) + hk + lws.Count * zh + UI.S(10)), i = Mal.KarteMitTitel(g, k, "Alle Laufwerke", "Prozent gegen Laufwerke derselben Klasse");
        int ws = Math.Min(UI.S(132), i.Width * 14 / 100), wk = mitKlasse ? Math.Min(UI.S(150), i.Width * 15 / 100) : 0, wn = i.Width - 5 * ws - wk, zy = i.Y - UI.S(4); Font fk = Mal.F(9f, true), f = Mal.F(9.5f, false), fz = Mal.F(8.75f, false); int h1 = Mal.Zeilenhoehe(g, f), h2 = Mal.Zeilenhoehe(g, fz);
        Mal.Zeile(g, "Laufwerk", fk, UI.Muted, new Rectangle(i.X, zy, wn, hk), -1); if (mitKlasse) Mal.Zeile(g, "Klasse", fk, UI.Muted, new Rectangle(i.X + wn, zy, wk, hk), -1);
        for (int s = 0; s < 5; s++) Mal.Zeile(g, kopf[s], fk, UI.Muted, new Rectangle(i.X + wn + wk + s * ws, zy, ws, hk), 1); zy += hk;
        foreach (string lw in lws)
        {
            string name = lw; Rectangle z = new Rectangle(i.X - UI.S(8), zy + 1, i.Width + UI.S(16), zh - 1); if (lw == ergLaufwerk) Mal.Flaeche(g, z, Mal.Kachel, 6); using (Pen p = new Pen(UI.Line)) g.DrawLine(p, i.X, zy, i.Right, zy);
            Mal.Zeile(g, lw, Mal.F(9.5f, true), UI.Text, new Rectangle(i.X, zy, wn - UI.S(10), zh), -1); string kt; if (mitKlasse && kl.TryGetValue(lw, out kt)) Mal.Zeile(g, kt, f, UI.Muted, new Rectangle(i.X + wn, zy, wk - UI.S(6), zh), -1);
            for (int s = 0; s < 5; s++)
            {
                BerichtMesswert m = null; foreach (BerichtMesswert q in werte) if (q.Laufwerk == lw && q.Art == diskArten[s][0]) m = q; Rectangle c = new Rectangle(i.X + wn + wk + s * ws, zy, ws, zh); bool pct = m != null && !double.IsNaN(m.Referenz); int ty = zy + (zh - h1 - h2) / 2;
                Mal.Zeile(g, m == null ? "n/v" : MesswertText(m), f, m == null ? UI.Muted : m.Status == "Warnung" ? UI.Warn : UI.Text, pct ? new Rectangle(c.X, ty, c.Width, h1) : c, 1); if (pct) Mal.Zeile(g, Mal.Zahl(m.Referenz, 0) + " %", fz, UI.Muted, new Rectangle(c.X, ty + h1, c.Width, h2), 1);
            }
            l.Treffer(z, "Laufwerkszeile " + lw, lw + ": zeigt die Messwerte dieses Laufwerks oben.", delegate { ergLaufwerk = name; ergMess = ""; OrdneErgebnis(true); }); zy += zh;
        }
        return k.Height + gap;
    }

    // PCIe-Anbindung steht als Zahl im Bericht: 304 = PCIe 3.0 x4, 116 = PCIe 1.1 x16
    internal static string MesswertText(BerichtMesswert m)
    {
        if (m.Messung.StartsWith("Anbindung", StringComparison.Ordinal) && m.Wert >= 100) { int v = (int)m.Wert; return "PCIe " + v / 100 + ".0 x" + v % 100; }
        if (m.Wert == 0 && m.Messung.IndexOf("Low", StringComparison.Ordinal) >= 0) return "n/v";      // zu wenige Bilder für den Wert
        if (m.Einheit == "x") return Mal.Zahl(m.Wert, 1) + "-fach";
        return Mal.Wert(m.Wert, m.Einheit);
    }

    int MaleWertTabelle(Leinwand l, Graphics g, Rectangle r, string gruppe, List<BerichtMesswert> werte, Hauptwert hw)
    {
        List<string> lws = new List<string>(); foreach (BerichtMesswert m in werte) if (m.Laufwerk.Length > 0 && !lws.Contains(m.Laufwerk)) lws.Add(m.Laufwerk);
        if (lws.Count > 0 && !lws.Contains(ergLaufwerk)) { ergLaufwerk = lws[0]; foreach (string s in lws) if (s == hw.Geraet) ergLaufwerk = s; }
        List<BerichtMesswert> z = new List<BerichtMesswert>(); foreach (BerichtMesswert m in werte) if (m.Laufwerk.Length == 0 || m.Laufwerk == ergLaufwerk) z.Add(m);
        bool zusatz = false; foreach (BerichtMesswert m in z) zusatz |= m.Hinweis.Length > 0 || m.Vergleich.Length > 0; int zh = UI.S(zusatz ? 48 : 38), p = UI.S(18), wahl = 0;
        // Höhe der Laufwerksauswahl vorab bestimmen (Zeilen mit Umbruch)
        Font fw = Mal.F(9.5f, true); List<Rectangle> kn = new List<Rectangle>();
        if (lws.Count > 1) { int x = r.X + p, y0 = 0, h = Mal.Zeilenhoehe(g, fw) + UI.S(14); foreach (string s in lws) { int kb = Mal.Breite(g, s, fw) + UI.S(26); if (x + kb > r.Right - p && x > r.X + p) { x = r.X + p; y0 += h + UI.S(6); } kn.Add(new Rectangle(x, y0, kb, h)); x += kb + UI.S(6); } wahl = y0 + h + UI.S(12); }
        r.Height = UI.S(48) + wahl + UI.S(28) + z.Count * zh + UI.S(12);
        Rectangle i = Mal.KarteMitTitel(g, r, GruppenName(gruppe), lws.Count > 1 ? lws.Count + " Laufwerke gemessen" : hw.Geraet); int y = i.Y - UI.S(2);
        for (int n = 0; n < kn.Count; n++) { string s = lws[n]; Diagramm.Wahl(l, g, s, s == ergLaufwerk, kn[n].X, y + kn[n].Y, "Laufwerk " + n, "Zeigt die Messwerte dieses Laufwerks.", delegate { ergLaufwerk = s; ergMess = ""; OrdneErgebnis(true); }); }
        y += wahl;
        DbEntry davor = VorFuer(gruppe); bool ref1 = false, vor = false; foreach (BerichtMesswert m in z) { ref1 |= !double.IsNaN(m.Referenz); vor |= !double.IsNaN(VorWert(davor, m)); }
        bool typ = false; foreach (BerichtMesswert m in z) typ |= !double.IsNaN(m.Index);
        int wVor = vor ? UI.S(84) : 0, wTyp = typ && i.Width >= UI.S(560) ? UI.S(66) : 0, wRef = ref1 ? Math.Min(UI.S(220), i.Width * (wTyp > 0 ? 30 : 36) / 100) : 0, wWert = UI.S(108), wName = i.Width - wVor - wRef - wWert - wTyp; int xW = i.X + wName, xR = xW + wWert + UI.S(16), xV = i.Right - wVor, xT = xV - wTyp; string gezeigt = ergMess.Length > 0 ? ergMess : HauptKey(gruppe);
        Font fk = Mal.F(9f, true); int hk = UI.S(26);
        Mal.Zeile(g, "Messgröße", fk, UI.Muted, new Rectangle(i.X, y, wName, hk), -1); Mal.Zeile(g, "Wert", fk, UI.Muted, new Rectangle(xW, y, wWert, hk), 1);
        if (ref1) { Mal.Zeile(g, "Gegen Referenz  \u25BE", fk, UI.Muted, new Rectangle(xR, y, wRef, hk), -1); l.Treffer(new Rectangle(xR - UI.S(4), y, wRef - UI.S(12), hk), "Referenz wählen", "100 % = " + (erg.RefName.Length > 0 ? erg.RefName : "Referenz des Laufs") + ". Wählt eine andere Referenz.", delegate { ZeigeReferenzMenue(); }); }
        if (wTyp > 0) { Mal.Zeile(g, "Typisch", fk, UI.Muted, new Rectangle(xT, y, wTyp, hk), 1); l.Treffer(new Rectangle(xT, y, wTyp, hk), "", "100 % = typischer Wert für diese Hardwareklasse, unabhängig von der Referenz.", null); }
        if (vor) Mal.Zeile(g, "Seit " + TagKurz(DatumVon(davor.Datum), DatumVon(erg.Datum)), fk, UI.Muted, new Rectangle(xV, y, wVor, hk), 1);
        y += hk;
        foreach (BerichtMesswert m in z)
        {
            string key = MessKey(erg.Eintrag, m); bool an = key.Length > 0 && key == gezeigt; if (an) Mal.Flaeche(g, new Rectangle(i.X - UI.S(8), y + 1, i.Width + UI.S(16), zh - 1), Mal.Kachel, 6);
            using (Pen n = new Pen(UI.Line)) g.DrawLine(n, i.X, y, i.Right, y);
            string name = m.Messung; foreach (string[] a in diskArten) if (m.Art == a[0]) name = a[3];
            if (name.StartsWith("Anbindung ", StringComparison.Ordinal) || name.StartsWith("Grafikspeicher ", StringComparison.Ordinal)) name = name.Substring(0, name.IndexOf(' ')) + ", " + GpuKurz(name.Substring(name.IndexOf(' ') + 1));
            if (name == "Latenz") name = "Latenz, weniger ist besser";
            // schmales Fenster: kürzerer Name statt "Rendertest 1-%-L…"; der volle steht im Hinweis beim Überfahren
            if (Mal.Breite(g, name, Mal.F(9.5f, false)) > wName) name = name.StartsWith("Rendertest ", StringComparison.Ordinal) ? name.Substring(11) : name.Replace("Grafikspeicher-Durchsatz", "Grafikspeicher").Replace("Desktop-Komposition", "Desktop").Replace("Mikroruckler-Anteil", "Mikroruckler").Replace("Mikroruckler (relativ)", "Ruckler, relativ").Replace("Latenz, weniger ist besser", "Latenz").Replace("4K-Zufallszugriff", "4K").Replace(" verschlüsseln", "");
            // Zweite Zeile: Abstand zu früheren Läufen auf diesem PC und die Erläuterung, wie im HTML-Bericht (ab v4.20)
            if (m.Hinweis.Length + m.Vergleich.Length > 0)
            {
                int h1 = Mal.Zeilenhoehe(g, Mal.F(9.5f, false)), h2 = Mal.Zeilenhoehe(g, Mal.F(8.75f, false)), ty = y + (zh - h1 - h2) / 2, vx = i.X; Mal.Zeile(g, name, Mal.F(9.5f, false), UI.Text, new Rectangle(i.X, ty, wName, h1), -1);
                // Neben dem Abstand steht die Erläuterung nur, wenn sie ganz hineinpasst; vollständig steht sie im Hinweis beim Überfahren
                string vg = m.Vergleich.StartsWith("-", StringComparison.Ordinal) ? "\u2212" + m.Vergleich.Substring(1) : m.Vergleich, hi = m.Hinweis; Font fz = Mal.F(8.75f, false); if (vg.Length > 0 && hi.Length > 0 && Mal.Breite(g, vg + ", " + hi, fz) > wName) hi = "";
                if (vg.Length > 0) vx += Mal.Text(g, vg + (hi.Length > 0 ? ", " : ""), fz, m.Status == "Warnung" ? UI.Warn : UI.Muted, vx, ty + h1); Mal.Zeile(g, hi, Mal.F(8.75f, false), UI.Muted, new Rectangle(vx, ty + h1, Math.Max(0, i.X + wName - vx), h2), -1);
            }
            else Mal.Zeile(g, name, Mal.F(9.5f, false), UI.Text, new Rectangle(i.X, y, wName, zh), -1);
            Mal.Zeile(g, MesswertText(m), Mal.F(9.5f, true), m.Status == "Warnung" ? UI.Warn : UI.Text, new Rectangle(xW, y, wWert, zh), 1);
            if (!double.IsNaN(m.Referenz))
            {
                double max = Math.Max(125, m.Referenz * 1.04); int pw = UI.S(48); Mal.Balken(g, new Rectangle(xR, y + (zh - UI.S(9)) / 2, wRef - UI.S(16) - pw, UI.S(9)), m.Referenz / max, Mal.Komponente(gruppe), 100 / max);
                Mal.Zeile(g, Mal.Zahl(m.Referenz, 0) + " %", Mal.F(9.5f, false), UI.Text, new Rectangle(xR + wRef - UI.S(16) - pw, y, pw, zh), 1);
            }
            if (wTyp > 0 && !double.IsNaN(m.Index)) Mal.Zeile(g, Mal.Zahl(m.Index, 0) + " %", Mal.F(9.5f, false), UI.Text, new Rectangle(xT, y, wTyp, zh), 1);
            double alt = VorWert(davor, m); if (!double.IsNaN(alt)) Mal.Zeile(g, Mal.Abstand(m.Wert, alt), Mal.F(9.5f, false), UI.Text, new Rectangle(xV, y, wVor, zh), 1);
            string tipp = m.Messung + ": " + MesswertText(m) + (m.Vergleich.Length > 0 ? ", " + m.Vergleich : "") + (m.Hinweis.Length > 0 ? ". " + Char.ToUpper(m.Hinweis[0], Mal.De) + m.Hinweis.Substring(1) : "") + (!double.IsNaN(alt) ? ". Lauf vom " + DatumKurz(davor.Datum) + ": " + Mal.Wert(alt, m.Einheit) : "");
            if (!double.IsNaN(m.Index)) tipp += ". " + Mal.Zahl(m.Index, 0) + " % des typischen Werts dieser Hardwareklasse";
            if (key.Length > 0) tipp += an ? ". Rechts stehen Rang und letzte Läufe dieses Werts." : ". Ein Klick zeigt Rang und letzte Läufe dieses Werts.";
            l.Treffer(new Rectangle(i.X - UI.S(8), y, i.Width + UI.S(16), zh), key.Length > 0 ? "Messwert " + key : "", tipp, key.Length == 0 || an ? null : (Action)delegate { ergMess = key; OrdneErgebnis(true); }); y += zh;
        }
        return r.Height;
    }

    int MaleBildzeiten(Leinwand l, Graphics g, Rectangle r, KeyValuePair<string, List<double>> b, bool mehrere, Color c)
    {
        List<double> t = b.Value; List<double> s = new List<double>(t); s.Sort(); double median = s[s.Count / 2], summe = 0; int ruckler = 0; foreach (double v in t) { summe += v; if (v > 2 * median) ruckler++; }
        double mittel = summe / t.Count; string n = "Bildzeiten im Rendertest" + (mehrere ? ", " + GpuKurz(b.Key) : "");
        Rectangle i = Mal.KarteMitTitel(g, r, n, "Mittel " + Mal.Zahl(mittel, 1) + " ms, " + (ruckler == 0 ? "keine Mikroruckler" : ruckler == 1 ? "1 Mikroruckler" : Mal.Zahl(ruckler, 0) + " Mikroruckler"));
        Mal.Flaeche(g, i, Mal.Grund, 6);
        // Je Säule das langsamste Bild ihres Abschnitts, damit kein Ruckler verschwindet. Ausreißer werden oben gekappt.
        int sb = Math.Max(3, UI.S(4)), anz = Math.Max(1, Math.Min(t.Count, (i.Width - UI.S(4)) / sb)); double oben = Math.Max(median * 2.6, s[(int)(s.Count * 0.999)] * 1.05); oben = Math.Min(oben, median * 6); Color matt = UI.Mix(Mal.Grund, c, 0.55);
        SmoothingMode alt = g.SmoothingMode; g.SmoothingMode = SmoothingMode.None; float breite = (i.Width - UI.S(4)) / (float)anz;
        for (int k = 0; k < anz; k++)
        {
            int a = (int)((long)k * t.Count / anz), e = Math.Max(a + 1, (int)((long)(k + 1) * t.Count / anz)); double m = 0; for (int q = a; q < e; q++) m = Math.Max(m, t[q]);
            int h = (int)(Math.Min(1, m / oben) * (i.Height - UI.S(4))); using (SolidBrush sbr = new SolidBrush(m > 2 * median ? c : matt)) g.FillRectangle(sbr, i.X + UI.S(2) + k * breite, i.Bottom - h, Math.Max(1, breite - 1), h);
        }
        g.SmoothingMode = alt;
        l.Treffer(i, "", String.Format(Mal.De, "{0:N0} Bilder, Median {1:N1} ms, längste Bildzeit {2:N1} ms. Kräftig gefärbt sind Mikroruckler: Bilder, die länger als das Doppelte des Medians brauchten.", t.Count, median, s[s.Count - 1]), null);
        return r.Height;
    }

    // Lage unter allen Geräten der Datenbank: ein Punkt je Gerät mit seinem neuesten Lauf
    int MaleRang(Leinwand l, Graphics g, Rectangle r, string gruppe, Hauptwert hw, Color c)
    {
        MessWahl mw = MessWahlFuer(gruppe); List<KeyValuePair<DbEntry, double>> rang = Rangliste(gruppe, mw); int platz = Platz(rang);
        Rectangle i = Mal.KarteMitTitel(g, r, "Unter allen Geräten", (mw.Key.Length > 0 ? mw.Name + (mw.Weniger ? ", weniger ist besser" : "") + ", " : "") + (platz > 0 ? String.Format("Platz {0} von {1}", platz, rang.Count) : ""));
        if (platz == 0 || rang.Count < 2) { Diagramm.Leer(g, i, rang.Count < 2 ? "Für einen Vergleich braucht es mindestens zwei Geräte mit Benchmark in der Datenbank." : "Für diese Komponente fehlt der Hauptwert."); return r.Height; }
        double eigen = rang[platz - 1].Value, refw = RefWert(gruppe, mw);
        double max = Math.Max(rang[0].Value, rang[rang.Count - 1].Value); if (!double.IsNaN(refw)) max = Math.Max(max, refw); max *= 1.04; int m = UI.S(10), x0 = i.X + m, bw = i.Width - 2 * m, y = i.Y + UI.S(56); Font f = Mal.F(9f, false);
        Func<double, int> X = delegate(double v) { return x0 + (int)Math.Round(v / max * bw); };
        using (Pen n = new Pen(Mal.Spur, UI.SF(2f))) g.DrawLine(n, x0, y, x0 + bw, y);
        foreach (KeyValuePair<DbEntry, double> k in rang)
        {
            if (k.Key.Path == erg.Eintrag.Path) continue;
            DbEntry e = k.Key; int x = X(k.Value); Mal.Punkt(g, x, y, UI.SF(4.5f), UI.Mix(UI.Panel, UI.Text, 0.38), UI.Panel);
            Leinwand.Feld fe = l.Treffer(new Rectangle(x - UI.S(6), y - UI.S(8), UI.S(12), UI.S(16)), "", e.DisplayName + ": " + Mal.Wert(k.Value, mw.Einheit) + ". " + (gruppe == "CPU" ? DbEntry.CleanCpuName(e.Cpu) : gruppe == "GPU" ? GpuKurz(e.Gpu) : gruppe == "RAM" ? e.Ram : "") + " Öffnet diesen Lauf.", delegate { ZeigeLauf(e, ANS_MESSWERTE); }); fe.Radius = 6;
        }
        if (!double.IsNaN(refw)) { int x = X(refw); using (Pen n = new Pen(UI.Text, UI.SF(2f))) g.DrawLine(n, x, y - UI.S(14), x, y + UI.S(14)); int tw = Mal.Breite(g, "Referenz", f); Mal.Text(g, "Referenz", f, UI.Muted, Math.Max(x0 + UI.S(20), Math.Min(i.Right - tw, x - tw / 2)), y + UI.S(18)); }
        Mal.Text(g, "0", f, UI.Muted, x0, y + UI.S(18));
        int ex = X(eigen); using (Pen n = new Pen(c, UI.SF(2f))) g.DrawLine(n, ex, y - UI.S(26), ex, y); Mal.Punkt(g, ex, y, UI.SF(7), c, UI.Panel);
        string te = (ErgFremd ? erg.Name : "dieser PC") + ", " + Mal.Wert(eigen, mw.Einheit); int ew = Mal.Breite(g, te, Mal.F(9f, true)); Mal.Text(g, te, Mal.F(9f, true), UI.Text, Math.Max(i.X, Math.Min(i.Right - ew, ex - ew / 2)), y - UI.S(44));
        return r.Height;
    }
    // Wert der Referenz zum gezeigten Messwert: aus der gewählten Referenz, sonst aus dem Prozentwert des Laufs zurückgerechnet
    double RefWert(string gruppe, MessWahl w)
    {
        string key = w.Key.Length > 0 ? w.Key : HauptKey(gruppe); double v; if (erg.Ref != null && key.Length > 0) return erg.Ref.Werte.TryGetValue(key, out v) && v > 0 ? v : double.NaN;
        double best = double.NaN, r = double.NaN;
        foreach (BerichtMesswert m in WerteFuer(gruppe)) if (m.Referenz > 0 && (key.Length > 0 ? MessKey(erg.Eintrag, m) == key : m.Art == "seq. lesen") && !(m.Wert <= best)) { best = m.Wert; r = w.Weniger ? m.Wert * m.Referenz / 100 : m.Wert / m.Referenz * 100; }
        return r;
    }
    static string RangEinheit(string gruppe) { return gruppe == "CPU" ? "Punkte" : gruppe == "RAM" ? "GB/s" : gruppe == "GPU" ? "Bilder/s" : "MB/s"; }

    int MaleSaeulen(Leinwand l, Graphics g, Rectangle r, string gruppe, Hauptwert hw, Color c)
    {
        MessWahl mw = MessWahlFuer(gruppe); List<DbEntry> e = new List<DbEntry>(); foreach (DbEntry x in erg.Laeufe) { if (!double.IsNaN(MessVon(x, gruppe, mw))) e.Add(x); if (erg.Eintrag != null && x.Path == erg.Eintrag.Path) break; }
        int max = r.Width >= UI.S(400) ? 6 : 4; if (e.Count > max) e.RemoveRange(0, e.Count - max);
        Rectangle i = Mal.KarteMitTitel(g, r, e.Count > 1 ? "In den letzten " + e.Count + " Läufen" : "Letzte Läufe", mw.Name + ", " + mw.Einheit);
        if (e.Count < 2) { Diagramm.Leer(g, i, "Es gibt noch keinen früheren Lauf dieses Geräts mit diesem Messwert."); return r.Height; }
        double hoch = 0; foreach (DbEntry x in e) hoch = Math.Max(hoch, MessVon(x, gruppe, mw));
        int fh = Mal.Zeilenhoehe(g, Mal.F(9f, false)), unten = i.Bottom - fh - UI.S(4), platz = unten - i.Y - fh - UI.S(4), feld = i.Width / e.Count, sb = Math.Min(UI.S(48), feld - UI.S(10));
        for (int n = 0; n < e.Count; n++)
        {
            DbEntry x = e[n]; double v = MessVon(x, gruppe, mw); int h = Math.Max(UI.S(3), (int)(platz * v / hoch)), sx = i.X + n * feld + (feld - sb) / 2; bool an = n == e.Count - 1; Rectangle s = new Rectangle(sx, unten - h, sb, h);
            Mal.Flaeche(g, s, an ? c : UI.Mix(UI.Panel, c, 0.45), 4); Mal.Zeile(g, Mal.Zahl(v, MessStellen(mw, v)), Mal.F(9f, true), UI.Text, new Rectangle(i.X + n * feld, s.Y - fh - UI.S(2), feld, fh), 0);
            Mal.Zeile(g, TagInReihe(e, n), Mal.F(9f, false), UI.Muted, new Rectangle(i.X + n * feld, unten + UI.S(4), feld, fh), 0);
            l.Treffer(new Rectangle(i.X + n * feld, i.Y, feld, i.Height), an ? "" : "Säule " + n, "Lauf vom " + DatumKurz(x.Datum) + ": " + Mal.Wert(v, mw.Einheit) + (an ? "." : ". Öffnet diesen Lauf."), an ? null : (Action)delegate { ZeigeLauf(x, ANS_MESSWERTE); });
        }
        using (Pen n = new Pen(Mal.Spur, UI.SF(1.5f))) g.DrawLine(n, i.X, unten, i.Right, unten);
        return r.Height;
    }
}
