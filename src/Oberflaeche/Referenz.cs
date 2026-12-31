// Vergleich eines Laufs mit einer Referenz (ab v4.21): Prozent je Messwert, je Gruppe und insgesamt.
//
// Bis v4.20 stand die Rechnung nur im Arbeitsprozess (Kern\Referenz_Vergleich.ps1), die Oberfläche zeigte die mit dem Lauf
// gespeicherten Zahlen, und eine andere Referenz galt erst ab dem nächsten Lauf. Hier rechnet die Oberfläche genauso:
// Get-RefPct, Get-GeoMean und Get-BenchGroup. Änderungen immer an beiden Stellen; Auswertung.Tests.ps1
// vergleicht beide Fassungen.
public class Referenz
{
    public string Name = "", Datum = "", Computer = "", Pfad = "";
    public Dictionary<string, double> Werte = new Dictionary<string, double>();
    public bool IstMedian { get { return Computer == "Median"; } }

    // Referenzdatei oder Datenbankeintrag; null, wenn die Datei fehlt, unlesbar ist oder keine Werte enthält
    public static Referenz Lade(string pfad)
    {
        try
        {
            if (String.IsNullOrEmpty(pfad) || !File.Exists(pfad)) return null;
            Dictionary<string, object> d = new System.Web.Script.Serialization.JavaScriptSerializer().DeserializeObject(File.ReadAllText(pfad, Encoding.UTF8)) as Dictionary<string, object>; if (d == null) return null;
            Referenz r = new Referenz(); r.Pfad = pfad; r.Name = T(d, "Name"); r.Datum = T(d, "Datum"); r.Computer = T(d, "Computer"); if (r.Name.Length == 0) r.Name = r.Computer;
            object o; Dictionary<string, object> w = d.TryGetValue("Werte", out o) ? o as Dictionary<string, object> : null; if (w == null) return null;
            foreach (KeyValuePair<string, object> kv in w) { double v; if (double.TryParse(Convert.ToString(kv.Value, CultureInfo.InvariantCulture), NumberStyles.Float, CultureInfo.InvariantCulture, out v)) r.Werte[kv.Key] = v; }
            return r.Werte.Count > 0 ? r : null;
        }
        catch { return null; }
    }
    static string T(Dictionary<string, object> d, string k) { object o; return d.TryGetValue(k, out o) && o != null ? Convert.ToString(o, CultureInfo.InvariantCulture).Trim() : ""; }

    public static Referenz Aus(DbEntry e)
    {
        if (e == null || !e.HasBench) return null;
        Referenz r = new Referenz(); r.Name = e.DisplayName; r.Datum = e.Datum; r.Computer = e.Computer; r.Pfad = e.Path; r.Werte = e.Werte; return r;
    }

    static bool WenigerIstBesser(string k) { return k.EndsWith("|Latenz", StringComparison.Ordinal); }

    // Prozent eines Messwerts, 100 = gleichauf, mehr ist besser; NaN ohne Referenzwert. Der Anteil der Mikroruckler zählt
    // nicht: Er ist keine Leistung, und nahe null hätte jedes Verhältnis beliebig viel Gewicht.
    public double Prozent(string schluessel, double wert)
    {
        double r; if (String.IsNullOrEmpty(schluessel) || schluessel.IndexOf("|STUTTER", StringComparison.Ordinal) >= 0 || !Werte.TryGetValue(schluessel, out r) || !(r > 0) || !(wert > 0)) return double.NaN;
        return Math.Round(WenigerIstBesser(schluessel) ? r / wert * 100.0 : wert / r * 100.0);
    }

    // Gewichtetes geometrisches Mittel, gerundet; Werte bis 0 zählen nicht mit
    public static double Mittel(List<double> p, List<double> g)
    {
        double s = 0, w = 0; for (int i = 0; i < p.Count; i++) if (p[i] > 0) { double x = g != null && g[i] > 0 ? g[i] : 1; s += x * Math.Log(p[i]); w += x; }
        return w > 0 ? Math.Round(Math.Exp(s / w)) : double.NaN;
    }

    // Vergleichsklasse eines Laufwerks aus dem Text der Datenbank ("NVMe PCIe 4.0 x4" -> NVMe4); leer = ohne Vergleich
    public static string LaufwerkKlasse(string klasse)
    {
        string k = klasse ?? ""; if (k == "Festplatte") return "HDD"; if (k == "SATA-SSD") return k;
        System.Text.RegularExpressions.Match m = System.Text.RegularExpressions.Regex.Match(k, @"^NVMe PCIe (\d)\.0(?: x(\d+))?");
        return m.Success && int.Parse(m.Groups[1].Value) >= 3 && (!m.Groups[2].Success || int.Parse(m.Groups[2].Value) >= 4) ? "NVMe" + m.Groups[1].Value : "";
    }

    // Prozent je Laufwerk: geometrisches Mittel seiner fünf Messungen gegen Laufwerke derselben Klasse
    public double Laufwerk(string klasse, Dictionary<string, double> w)
    {
        string k = LaufwerkKlasse(klasse); if (k.Length == 0) return double.NaN;
        List<double> p = new List<double>(); foreach (KeyValuePair<string, double> x in w) p.Add(Prozent("DISK|" + k + "|" + x.Key, x.Value)); return Mittel(p, null);
    }

    // Prozent je Gruppe wie im Bericht: Im Grafikwert zählt der Rendertest dreifach gegenüber den Werten aus WinSAT
    public Dictionary<string, double> Gruppen(DbEntry e)
    {
        Dictionary<string, double> r = new Dictionary<string, double>(); if (e == null) return r;
        foreach (string g in new string[] { "CPU", "RAM", "GPU" })
        {
            List<double> p = new List<double>(), w = new List<double>();
            foreach (KeyValuePair<string, double> x in e.Werte) if (x.Key.StartsWith(g + "|", StringComparison.Ordinal)) { p.Add(Prozent(x.Key, x.Value)); w.Add(x.Key.IndexOf("REND", StringComparison.Ordinal) >= 0 || x.Key.EndsWith("RPKT", StringComparison.Ordinal) ? 3 : 1); }
            double m = Mittel(p, w); if (m > 0) r[g] = m;
        }
        List<double> d = new List<double>(); Dictionary<string, string> kl = e.LaufwerkKlassen();
        foreach (KeyValuePair<string, Dictionary<string, double>> x in e.LaufwerkWerte()) d.Add(Laufwerk(kl[x.Key], x.Value));
        // Einträge ohne Liste der Laufwerke tragen nur die Mittelwerte je Klasse
        if (d.Count == 0)
        {
            Dictionary<string, List<double>> je = new Dictionary<string, List<double>>();
            foreach (KeyValuePair<string, double> x in e.Werte) { string[] t = x.Key.Split('|'); if (t.Length != 3 || t[0] != "DISK") continue; if (!je.ContainsKey(t[1])) je[t[1]] = new List<double>(); je[t[1]].Add(Prozent(x.Key, x.Value)); }
            foreach (List<double> l in je.Values) d.Add(Mittel(l, null));
        }
        double md = Mittel(d, null); if (md > 0) r["Laufwerke"] = md;
        return r;
    }
}
