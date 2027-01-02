// Liest das Ergebnis eines Laufs für die Ergebnisseite. Ab v4.24 steht alles in einer Datei, Lauf_<Datum>_<Uhrzeit>.txt
// (Aufbau in Kern\Laufdatei.ps1): Überblick, Befunde, Zeiten, Einzeltests, Bericht und die Messreihen als Rohdaten.
//
// Läufe bis v4.23 bleiben lesbar (ab v4.19, Idee 55): Kopf, Befunde, Zeiten und Abschnitte aus Diagnosebericht.txt, Messwerte,
// Sensorverlauf und Bildzeiten aus Anhang.zip, die Einzeltests aus der KI-Datei. Der Bericht hat seit Version 2 denselben
// Aufbau, deshalb gehen alte und neue Läufe denselben Weg (Selbsttests Lauf.Textbericht und Lauf.Laufdatei).
// Fehlt eine Datei oder passt eine Zeile nicht, bleibt die Liste leer; die Seite sagt dann, was fehlt. Nichts wird geschätzt.

// Tabelle, Schlüsselzeilen oder freier Text eines Abschnitts
public class BerichtBlock
{
    public string Titel = "";                                   // Unterüberschrift ("--- Volumes ---")
    public string[] Kopf;                                       // Tabelle: Spaltennamen, sonst null
    public List<string[]> Zeilen = new List<string[]>();        // Tabelle: Zellen; Schlüsselzeilen: Name, Wert
    public List<string> Text = new List<string>();              // freier Text
    public bool IstTabelle { get { return Kopf != null; } }
    public int Spalte(string name)
    {
        if (Kopf == null) return -1;
        for (int i = 0; i < Kopf.Length; i++) if (Kopf[i].Equals(name, StringComparison.OrdinalIgnoreCase)) return i;
        return -1;
    }
    public string Zelle(int zeile, string spalte)
    {
        int s = Spalte(spalte);
        return s >= 0 && zeile >= 0 && zeile < Zeilen.Count && s < Zeilen[zeile].Length ? Zeilen[zeile][s] : "";
    }
}

public class BerichtAbschnitt
{
    public string Titel = "", Rohtext = "";
    public List<BerichtBlock> Bloecke = new List<BerichtBlock>();
    // Wert der ersten Schlüsselzeile mit diesem Namen, sonst leer
    public string Wert(string name)
    {
        foreach (BerichtBlock b in Bloecke)
            if (!b.IstTabelle) foreach (string[] z in b.Zeilen) if (z[0].Equals(name, StringComparison.OrdinalIgnoreCase)) return z[1];
        return "";
    }
    public BerichtBlock Tabelle(string spalte)
    {
        foreach (BerichtBlock b in Bloecke) if (b.Spalte(spalte) >= 0) return b;
        return null;
    }
}

public class BerichtEreignis
{
    public DateTime Zeit;
    public string Pruefung = "", Quelle = "", Id = "", Meldung = "";
}

public class BerichtMesswert
{
    public string Gruppe = "", Messung = "", Einheit = "", Status = "", Vergleich = "", Hinweis = "", Laufwerk = "", Art = "";
    public double Wert, Referenz = double.NaN;                  // Referenz in Prozent (100 = gleichauf, mehr ist besser)
    public double ReferenzLauf = double.NaN;                    // derselbe Wert gegen die Referenz des Laufs (ab v4.21 ist die Referenz wählbar)
    public double Index = double.NaN;                           // Prozent des typischen Werts dieser Hardwareklasse
}

// Dauer des Systemstarts laut Windows (Ereignis 100), Sekunden; NaN = nicht angegeben
public class BerichtStart
{
    public double Gesamt = double.NaN, Bios = double.NaN, Kernel = double.NaN, Desktop = double.NaN;
    public List<KeyValuePair<string, double>> Bremsen = new List<KeyValuePair<string, double>>();   // Programme mit langem Start, längste zuerst
    public double Windows = double.NaN;                                                             // Kern, Desktop und Autostart zusammen
    public Dictionary<string, int> Starts = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);   // gemessene Starts je Programm, nur bei mehreren
    public string Status = "";                                                                      // Grund, wenn Windows keine Startzeit nennt
    // Desktop sichtbar: BIOS und Windows-Kern sind durch, Autostart und Dienste laden noch
    public double BisDesktop { get { return Kernel > 0 ? Kernel + (Bios > 0 ? Bios : 0) : double.NaN; } }
    public bool Da { get { return Gesamt > 0; } }
}

public class BerichtAkku
{
    public string Name = ""; public double Design = double.NaN;                                     // Wattstunden
    public List<string[]> Angaben = new List<string[]>();                                           // Name, Wert
    public double Voll = double.NaN;                                                                // aktuelle volle Ladung, Wattstunden
    // Manche Akkus melden Windows eine volle Ladung, die weit über ihrem eigenen Verlauf liegt; der Verschleiß stimmt dann nicht
    public bool Widerspruch { get { return Voll > 0 && Verlauf.Count > 1 && Verlauf[Verlauf.Count - 1].Value < Voll * 0.8; } }
    public List<KeyValuePair<DateTime, double>> Verlauf = new List<KeyValuePair<DateTime, double>>();   // volle Ladung in Wattstunden
}

// Verlauf aus dem Anhang: Zeit in Sekunden und je Spalte ein Wert (NaN = nicht gemessen)
public class BerichtVerlauf
{
    public List<double> T = new List<double>();
    public List<string> Teil = new List<string>();
    public Dictionary<string, List<double>> Spalten = new Dictionary<string, List<double>>();
    public int Anzahl { get { return T.Count; } }
    public bool Hat(string s) { List<double> l; if (!Spalten.TryGetValue(s, out l)) return false; foreach (double v in l) if (!double.IsNaN(v)) return true; return false; }
    public List<double> Reihe(string s) { List<double> l; return Spalten.TryGetValue(s, out l) ? l : new List<double>(); }
    public double Max(string s) { double m = double.NaN; foreach (double v in Reihe(s)) if (!double.IsNaN(v) && (double.IsNaN(m) || v > m)) m = v; return m; }
}

public class LaufBericht
{
    public string Ordner = "", Rohtext = "";
    public bool HatText, HatAnhang;
    public bool Anonym;                                         // statt Namen und Seriennummern stehen Platzhalter im Text
    public string Datei = "";                                   // Laufdatei (ab v4.24), sonst leer
    string[] laufZeilen;                                        // ihr Inhalt, Platzhalter aufgelöst
    readonly Dictionary<string, string> rohdaten = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
    // Kopf
    public string Start = "", Ende = "", Dauer = "", Module = "", Energie = "", Version = "", Zuverlaessigkeit = "";
    public int NK = -1, NW = -1, NI = -1;
    public List<string[]> Befunde = new List<string[]>();       // Stufe, Bereich, Text
    public List<KeyValuePair<string, int>> Zeiten = new List<KeyValuePair<string, int>>();   // Abschnitt, Sekunden
    public List<BerichtAbschnitt> Abschnitte = new List<BerichtAbschnitt>();
    public List<BerichtEreignis> Ereignisse = new List<BerichtEreignis>();
    public int EreignisTage;                                    // Zeitraum der Ereignisprüfung, 0 = nicht geprüft
    public string RefName = "";
    public Dictionary<string, double> Gruppen = new Dictionary<string, double>();            // CPU, RAM, GPU, Laufwerke in Prozent

    static readonly CultureInfo Inv = CultureInfo.InvariantCulture;
    static readonly CultureInfo De = CultureInfo.GetCultureInfo("de-DE");

    static System.Text.RegularExpressions.Match Rx(string s, string p) { return System.Text.RegularExpressions.Regex.Match(s ?? "", p); }

    // Zahl in deutscher Schreibweise ("1.250,5"), sonst NaN
    public static double ZahlDe(string s)
    {
        double v; s = (s ?? "").Trim();
        return s.Length > 0 && double.TryParse(s, NumberStyles.Float | NumberStyles.AllowThousands, De, out v) ? v : double.NaN;
    }
    static double ZahlInv(string s)
    {
        double v; s = (s ?? "").Trim();
        return s.Length > 0 && double.TryParse(s, NumberStyles.Float, Inv, out v) ? v : double.NaN;
    }
    // Erste Zahl eines Textes ("98 %", "953,9 GB", "OK 45 °C"), sonst NaN
    public static double ErsteZahl(string s)
    {
        System.Text.RegularExpressions.Match m = Rx(s, @"-?\d[\d.]*(,\d+)?");
        return m.Success ? ZahlDe(m.Value) : double.NaN;
    }

    // Neueste Laufdatei eines Ordners, leer = keine
    public static string Laufdatei(string ordner)
    {
        try
        {
            if (String.IsNullOrEmpty(ordner) || !Directory.Exists(ordner)) return "";
            string[] f = Directory.GetFiles(ordner, "Lauf_*.txt"); Array.Sort(f, StringComparer.OrdinalIgnoreCase); return f.Length > 0 ? f[f.Length - 1] : "";
        }
        catch { return ""; }
    }
    public static bool HatBericht(string ordner) { return Laufdatei(ordner).Length > 0 || (!String.IsNullOrEmpty(ordner) && File.Exists(System.IO.Path.Combine(ordner, "Diagnosebericht.txt"))); }

    public static LaufBericht Lade(string ordner) { return Lade(ordner, null); }
    // namen: Zuordnung Platzhalter -> Klartext aus dem Datenbankeintrag (Feld Platzhalter), null = nicht vorhanden
    public static LaufBericht Lade(string ordner, Dictionary<string, string> namen)
    {
        LaufBericht b = new LaufBericht(); b.Ordner = ordner ?? "";
        if (b.Ordner.Length == 0 || !Directory.Exists(b.Ordner)) return b;
        b.Datei = Laufdatei(b.Ordner);
        try { if (b.Datei.Length > 0 && b.LiesLaufdatei(namen)) return b; }
        catch (Exception ex) { System.Diagnostics.Debug.WriteLine("LaufBericht: " + ex.Message); }
        b.HatAnhang = File.Exists(System.IO.Path.Combine(b.Ordner, "Anhang.zip")) || File.Exists(System.IO.Path.Combine(b.Ordner, "Benchmark.csv")) || Directory.Exists(System.IO.Path.Combine(b.Ordner, "Anhang"));
        string txt = System.IO.Path.Combine(b.Ordner, "Diagnosebericht.txt");
        try
        {
            if (File.Exists(txt)) b.LiesText(File.ReadAllText(txt, Encoding.UTF8));
            else foreach (string ki in b.KiDateien()) { string t = TextAusKi(File.ReadAllLines(ki, Encoding.UTF8)); if (t.Length > 0) { b.Anonym = true; b.LiesText(t); break; } }
        }
        catch (Exception ex) { System.Diagnostics.Debug.WriteLine("LaufBericht: " + ex.Message); }
        return b;
    }

    bool LiesLaufdatei(Dictionary<string, string> namen)
    {
        string t = File.ReadAllText(Datei, Encoding.UTF8); bool ersetzt = Rx(t.Substring(0, Math.Min(t.Length, 1500)), "Namen und Seriennummern: durch Platzhalter").Success;
        if (ersetzt && namen != null && namen.Count > 0) t = Klartext(t, namen); else Anonym = ersetzt;
        string[] z = t.Replace("\r\n", "\n").Split('\n'); string bericht = TextAusKi(z); if (bericht.Length == 0) { Anonym = false; return false; }
        laufZeilen = z; bool roh = false; string name = ""; StringBuilder inhalt = new StringBuilder();
        for (int i = 0; i < z.Length; i++)
        {
            bool titel = z[i].StartsWith("#  ", StringComparison.Ordinal) && i > 0 && z[i - 1].StartsWith("####", StringComparison.Ordinal);
            System.Text.RegularExpressions.Match m = roh && !titel ? Rx(z[i], @"^--- DATEI: (.+?)(?: \[gekürzt[^\]]*\])? -+$") : System.Text.RegularExpressions.Match.Empty;
            if (titel || m.Success) { if (name.Length > 0) rohdaten[name] = inhalt.ToString(); name = ""; inhalt.Length = 0; }
            if (titel) roh = z[i].StartsWith("#  ROHDATEN", StringComparison.Ordinal); else if (m.Success) name = m.Groups[1].Value.Trim(); else if (name.Length > 0 && !(z[i].StartsWith("####", StringComparison.Ordinal) && z[i].Trim('#').Length == 0)) inhalt.Append(z[i]).Append('\n');
        }
        if (name.Length > 0) rohdaten[name] = inhalt.ToString();
        HatAnhang = rohdaten.Count > 0; LiesText(bericht); return true;
    }

    // Platzhalter wie <PC> oder <SERIENNR-2> durch den Klartext ersetzen; unbekannte bleiben stehen
    public static string Klartext(string text, Dictionary<string, string> namen)
    {
        return System.Text.RegularExpressions.Regex.Replace(text ?? "", @"<[A-ZÄÖÜ][A-ZÄÖÜ-]*(?:-\d+)?>", delegate(System.Text.RegularExpressions.Match m) { string v; return namen.TryGetValue(m.Value, out v) ? v : m.Value; });
    }

    // KI-Dateien eines Laufs bis v4.23, die vollständige zuerst (die Kurzfassung enthält den Bericht nicht)
    string[] KiDateien() { try { return Directory.Exists(Ordner) ? Directory.GetFiles(Ordner, "KI-Analyse_*.txt") : new string[0]; } catch { return new string[0]; } }

    // Zeilen der Laufdatei, bei älteren Läufen die der KI-Dateien
    IEnumerable<string[]> KiZeilen()
    {
        if (laufZeilen != null) { yield return laufZeilen; yield break; }
        foreach (string f in KiDateien()) { string[] z; try { z = File.ReadAllLines(f, Encoding.UTF8); } catch { continue; } yield return z; }
    }

    // Bericht aus der Laufdatei. Auch für ältere Läufe ohne Textbericht (Importe aus Sicherungen): Die KI-Datei enthält ihn vollständig, mit Platzhaltern
    // statt Namen und Seriennummern: Überblick und Befunde als Kopf, danach alle Abschnitte.
    public static string TextAusKi(string[] z)
    {
        StringBuilder kopf = new StringBuilder(), bericht = new StringBuilder(); int teil = 0;
        for (int i = 0; i < z.Length; i++)
        {
            if (z[i].StartsWith("#  ", StringComparison.Ordinal))
            {
                string t = z[i].Trim('#', ' ');
                System.Text.RegularExpressions.Match v = Rx(t, @"^LEOS MINIBENCH ([\d.]+)"); if (v.Success) kopf.Append("LEOS MINIBENCH: DIAGNOSEBERICHT   <PC>   v").Append(v.Groups[1].Value).Append('\n');
                teil = t.StartsWith("ÜBERBLICK", StringComparison.Ordinal) || t.StartsWith("BEFUNDE", StringComparison.Ordinal) || t.StartsWith("ZEITBEDARF", StringComparison.Ordinal) ? 1 : t.StartsWith("VOLLSTÄNDIGER BERICHT", StringComparison.Ordinal) ? 2 : 0;
                continue;
            }
            if (z[i].StartsWith("####", StringComparison.Ordinal)) continue;
            if (teil == 1) kopf.Append(z[i]).Append('\n'); else if (teil == 2) bericht.Append(z[i]).Append('\n');
        }
        return bericht.Length > 0 ? kopf.ToString() + "\n" + bericht.ToString() : "";
    }

    // ------------------------------------------------------------ Textbericht
    public void LiesText(string text)
    {
        Rohtext = text ?? ""; HatText = Rohtext.Length > 0;
        string[] z = Rohtext.Replace("\r\n", "\n").Split('\n');
        int ersterAbschnitt = z.Length;
        for (int i = 1; i < z.Length - 1; i++) if (IstDoppelstrich(z[i - 1]) && IstDoppelstrich(z[i + 1])) { ersterAbschnitt = i - 1; break; }
        LiesKopf(z, ersterAbschnitt);

        int p = ersterAbschnitt;
        while (p < z.Length - 2)
        {
            if (!(IstDoppelstrich(z[p]) && IstDoppelstrich(z[p + 2]))) { p++; continue; }
            int ende = p + 3;
            while (ende < z.Length && !(IstDoppelstrich(z[ende]) && ende + 2 < z.Length && IstDoppelstrich(z[ende + 2]))) ende++;
            BerichtAbschnitt a = new BerichtAbschnitt(); a.Titel = SchoenerTitel(z[p + 1].Trim());
            string[] teil = new string[ende - p - 3]; Array.Copy(z, p + 3, teil, 0, teil.Length);
            a.Rohtext = String.Join("\r\n", teil).Trim('\r', '\n');
            if (a.Titel.Length > 0) { a.Bloecke = LiesBloecke(teil); Abschnitte.Add(a); }
            p = ende;
        }
        LiesEreignisse();
        LiesReferenz();
    }

    static bool IstDoppelstrich(string s) { return s.Length >= 60 && s.Trim('=', ' ').Length == 0 && s[0] == '='; }

    void LiesKopf(string[] z, int bis)
    {
        bool zeiten = false;
        for (int i = 0; i < bis; i++)
        {
            string s = z[i];
            System.Text.RegularExpressions.Match m;
            if (zeiten)
            {
                m = Rx(s, @"^\s+(.+?)\s+(\d\d):(\d\d):(\d\d)\s*$");
                if (m.Success) { Zeiten.Add(new KeyValuePair<string, int>(m.Groups[1].Value, int.Parse(m.Groups[2].Value, Inv) * 3600 + int.Parse(m.Groups[3].Value, Inv) * 60 + int.Parse(m.Groups[4].Value, Inv))); continue; }
                if (s.Trim().Length > 0) zeiten = false;
            }
            if (s.StartsWith("  Zeitbedarf der Abschnitte", StringComparison.Ordinal)) { zeiten = true; continue; }
            m = Rx(s, @"DIAGNOSEBERICHT\s+.*\sv([\d.]+)"); if (m.Success) { Version = m.Groups[1].Value; continue; }
            m = Rx(s, @"^\s*Erstellt\s*:\s*(\d\d\.\d\d\.\d{4} \d\d:\d\d) bis (?:\d\d\.\d\d\.\d{4} )?(\d\d:\d\d) Uhr(?:\s*\(Dauer ([\d:.]+)\))?");
            if (m.Success) { Start = m.Groups[1].Value; Ende = m.Groups[2].Value; Dauer = m.Groups[3].Value; continue; }
            m = Rx(s, @"^\s*(Module?|Modus)\s*:\s*(.+)$"); if (m.Success && Module.Length == 0) { Module = m.Groups[2].Value.Trim(); continue; }
            m = Rx(s, @"^\s*(?:Energie|Stromverbrauch)(?: \([^)]*\))?\s*:\s*(.+)$"); if (m.Success) { Energie = m.Groups[1].Value.Trim(); continue; }
            m = Rx(s, @"(?i)^\s*ZUVERL.SSIGKEIT\s*:\s*([^;]+)"); if (m.Success) { Zuverlaessigkeit = m.Groups[1].Value.Trim(); continue; }
            m = Rx(s, @"(?i)ERGEBNIS\s*:\s*(\d+) kritisch, (\d+) Warnung(?:en)?, (\d+) Hinweis");
            if (m.Success) { NK = int.Parse(m.Groups[1].Value, Inv); NW = int.Parse(m.Groups[2].Value, Inv); NI = int.Parse(m.Groups[3].Value, Inv); continue; }
            m = Rx(s, @"^\[(KRITISCH|WARNUNG|INFO)\]\s+([^:]+):\s+(.+?)\s*$");
            if (m.Success) { Befunde.Add(new string[] { m.Groups[1].Value, m.Groups[2].Value, m.Groups[3].Value }); continue; }
            // Bereich und Text trennen mindestens zwei Leerzeichen; ein Bereich mit 14 und mehr Zeichen hat nur eines
            m = Rx(s, @"^\s*\[(KRITISCH|WARNUNG|INFO)\s*\]\s+(\S+)\s+(.+?)\s*$");
            if (m.Success) Befunde.Add(new string[] { m.Groups[1].Value, m.Groups[2].Value, m.Groups[3].Value });
        }
    }

    // Überschriften stehen im Bericht in Großbuchstaben. Der Zeitbedarf nennt dieselben Abschnitte in normaler Schreibweise.
    string SchoenerTitel(string gross)
    {
        foreach (KeyValuePair<string, int> k in Zeiten) if (k.Key.ToUpper(De) == gross) return k.Key;
        if (gross.Length == 0) return "";
        string[] w = gross.ToLower(De).Split(' ');
        for (int i = 0; i < w.Length; i++) if (w[i].Length > 0 && (i == 0 || (w[i] != "und" && w[i] != "des" && w[i] != "der"))) w[i] = Char.ToUpper(w[i][0], De) + w[i].Substring(1);
        string t = String.Join(" ", w); foreach (string[] e in new string[][] { new string[] { "Tpm", "TPM" }, new string[] { "Bitlocker", "BitLocker" }, new string[] { "Smart-daten", "SMART-Daten" }, new string[] { "(m", "(M" }, new string[] { "Ki-", "KI-" }, new string[] { "Cpu", "CPU" }, new string[] { "Ram ", "RAM " }, new string[] { "Winsat", "WinSAT" } }) t = t.Replace(e[0], e[1]);
        return t;
    }

    static List<BerichtBlock> LiesBloecke(string[] z)
    {
        List<BerichtBlock> r = new List<BerichtBlock>();
        string titel = ""; BerichtBlock kv = null;
        for (int i = 0; i < z.Length; i++)
        {
            string s = z[i].TrimEnd();
            if (s.Length == 0) { kv = null; continue; }
            System.Text.RegularExpressions.Match m = Rx(s, @"^--- (.+?) -{3,}$");
            if (m.Success) { titel = m.Groups[1].Value.Trim(); kv = null; continue; }
            if (i + 1 < z.Length && IstTabellenstrich(z[i + 1]))
            {
                int n; BerichtBlock t = LiesTabelle(z, i, out n);
                if (t != null) { t.Titel = titel; r.Add(t); titel = ""; kv = null; i += n - 1; continue; }
            }
            m = Rx(s, @"^\s{0,6}([^\s:][^:]{0,38}?)\s*:\s+(.+)$");
            bool feld = m.Success;
            if (!feld) { System.Text.RegularExpressions.Match l = Rx(s, @"^\s{0,2}([^\s:][^:]{0,38}?)\s*:$"); if (l.Success && s.IndexOf(" :", StringComparison.Ordinal) > 0) { if (kv != null) kv.Zeilen.Add(new string[] { l.Groups[1].Value, "" }); continue; } }
            if (feld)
            {
                if (kv == null || kv.Text.Count > 0) { kv = new BerichtBlock(); kv.Titel = titel; titel = ""; r.Add(kv); }
                kv.Zeilen.Add(new string[] { m.Groups[1].Value.Trim(), m.Groups[2].Value.Trim() });
                continue;
            }
            // Fortsetzung eines Werts: weit eingerückt unter einer Schlüsselzeile
            if (kv != null && kv.Zeilen.Count > 0 && kv.Text.Count == 0 && s.Length > 16 && s.Substring(0, 16).Trim().Length == 0) { string[] l = kv.Zeilen[kv.Zeilen.Count - 1]; l[1] = l[1] + "; " + s.Trim(); continue; }
            if (kv == null || kv.Zeilen.Count > 0) { kv = new BerichtBlock(); kv.Titel = titel; titel = ""; r.Add(kv); }
            kv.Text.Add(s.Trim());
        }
        return r;
    }

    static bool IstTabellenstrich(string s)
    {
        s = s.TrimEnd(); if (s.Length < 2 || s.IndexOf("--", StringComparison.Ordinal) < 0) return false;
        foreach (char c in s) if (c != '-' && c != ' ') return false;
        return s.IndexOf(' ') > 0 || s.Length < 60;
    }

    // Tabelle von Format-Table: Die Striche nennen Lage und Breite der Spaltennamen, nicht die der Werte. Die Grenze zweier
    // Spalten ist die letzte Stelle davor, an der alle Zeilen ein Leerzeichen haben (Werte wie "953,9 GB" enthalten selbst eines).
    static BerichtBlock LiesTabelle(string[] z, int kopf, out int laenge)
    {
        laenge = 0;
        List<int> von = new List<int>(), bis = new List<int>();
        string strich = z[kopf + 1].TrimEnd();
        for (int i = 0; i < strich.Length; i++)
            if (strich[i] == '-' && (i == 0 || strich[i - 1] == ' ')) { int e = i; while (e < strich.Length && strich[e] == '-') e++; von.Add(i); bis.Add(e); i = e; }
        if (von.Count == 0) return null;
        List<string> daten = new List<string>();
        int k = kopf + 2;
        for (; k < z.Length; k++)
        {
            string s = z[k].TrimEnd();
            if (s.Length == 0 || s.StartsWith("--- ", StringComparison.Ordinal)) break;
            // Anmerkungen unter einer Tabelle sind mit zwei Leerzeichen eingerückt; Werte einer linksbündigen Spalte beginnen ganz links
            if (daten.Count > 0 && s.StartsWith("  ", StringComparison.Ordinal) && s.Length > 2 && s[2] != ' ' && von[0] == 0 && daten[0][0] != ' ') break;
            daten.Add(s);
        }
        int[] schnitt = new int[von.Count + 1]; schnitt[0] = 0; schnitt[von.Count] = int.MaxValue;
        for (int c = 0; c + 1 < von.Count; c++)
        {
            int best = von[c + 1] - 1;
            for (int x = von[c + 1] - 1; x >= bis[c]; x--)
            {
                bool frei = true;
                foreach (string s in daten) if (x < s.Length && s[x] != ' ') { frei = false; break; }
                if (frei) { best = x; break; }
            }
            schnitt[c + 1] = best;
        }
        BerichtBlock t = new BerichtBlock();
        t.Kopf = Teile(z[kopf], schnitt);
        foreach (string s in daten)
        {
            string[] f = Teile(s, schnitt);
            // umgebrochene Zeile (Format-Table -Wrap): erste Zelle leer, höchstens zwei Zellen gefüllt
            int voll = 0; foreach (string x in f) if (x.Length > 0) voll++;
            if (f[0].Length == 0 && f.Length > 2 && voll <= 2 && t.Zeilen.Count > 0)
            {
                string[] v = t.Zeilen[t.Zeilen.Count - 1];
                for (int c = 0; c < f.Length; c++) if (f[c].Length > 0) v[c] = (v[c] + " " + f[c]).Trim();
                continue;
            }
            t.Zeilen.Add(f);
        }
        laenge = k - kopf;
        return t;
    }
    static string[] Teile(string s, int[] schnitt)
    {
        string[] r = new string[schnitt.Length - 1];
        for (int i = 0; i < r.Length; i++)
        {
            int a = Math.Min(schnitt[i], s.Length), b = Math.Min(schnitt[i + 1], s.Length);
            r[i] = b > a ? s.Substring(a, b - a).Trim() : "";
        }
        return r;
    }

    public BerichtAbschnitt Abschnitt(string anfang)
    {
        foreach (BerichtAbschnitt a in Abschnitte) if (a.Titel.StartsWith(anfang, StringComparison.OrdinalIgnoreCase)) return a;
        return null;
    }

    void LiesEreignisse()
    {
        BerichtAbschnitt a = Abschnitt("Ereignisprotokolle"); if (a == null) return;
        System.Text.RegularExpressions.Match m = Rx(a.Titel, @"(\d+) Tag"); EreignisTage = m.Success ? int.Parse(m.Groups[1].Value, Inv) : 14;
        foreach (BerichtBlock b in a.Bloecke)
        {
            int zeit = b.Spalte("TimeCreated"); if (zeit < 0) continue;
            for (int i = 0; i < b.Zeilen.Count; i++)
            {
                DateTime t; if (!DateTime.TryParseExact(b.Zeilen[i][zeit], new string[] { "dd.MM.yyyy HH:mm:ss", "dd.MM.yyyy HH:mm" }, Inv, DateTimeStyles.None, out t)) continue;
                BerichtEreignis e = new BerichtEreignis(); e.Zeit = t; e.Pruefung = b.Titel; e.Id = b.Zelle(i, "Id"); e.Quelle = b.Zelle(i, "ProviderName"); e.Meldung = b.Zelle(i, "Meldung");
                Ereignisse.Add(e);
            }
        }
        Ereignisse.Sort(delegate(BerichtEreignis x, BerichtEreignis y) { return x.Zeit.CompareTo(y.Zeit); });
    }

    // "Im Vergleich zur Referenz <Name>: CPU 100 %, RAM 99 %, ..." steht auch in Läufen, deren Datenbankeintrag noch kein
    // Feld Vergleich hat (vor v4.08)
    void LiesReferenz()
    {
        System.Text.RegularExpressions.Match m = Rx(Rohtext, @"Im Vergleich zur Referenz (.+?): ((?:(?:CPU|RAM|GPU|Laufwerke) \d+ %(?:, )?)+)");
        if (!m.Success) return;
        RefName = m.Groups[1].Value.Trim();
        foreach (System.Text.RegularExpressions.Match g in System.Text.RegularExpressions.Regex.Matches(m.Groups[2].Value, @"(CPU|RAM|GPU|Laufwerke) (\d+) %")) Gruppen[g.Groups[1].Value] = ZahlInv(g.Groups[2].Value);
    }

    static string Anfang(string datei, int zeichen)
    {
        char[] puffer = new char[zeichen]; int n;
        using (StreamReader r = new StreamReader(datei, Encoding.UTF8)) n = r.ReadBlock(puffer, 0, puffer.Length);
        return new string(puffer, 0, n).Replace("\r", "");
    }

    // Nur die Angaben, die der Verlauf je Lauf braucht: Windows-Build, BIOS und Grafiktreiber. Liest höchstens den Anfang der Datei.
    public static string[] Kurzdaten(string ordner)
    {
        string build = "", bios = "", treiber = "";
        try
        {
            string f = System.IO.Path.Combine(ordner ?? "", "Diagnosebericht.txt"), t = "", lauf = Laufdatei(ordner);
            if (lauf.Length > 0) t = TextAusKi(Anfang(lauf, 120000).Split('\n'));
            else if (File.Exists(f))
            {
                t = Anfang(f, 40000);
            }
            else if (Directory.Exists(ordner)) foreach (string ki in Directory.GetFiles(ordner, "KI-Analyse_*.txt")) { t = TextAusKi(File.ReadAllLines(ki, Encoding.UTF8)).Replace("\r", ""); if (t.Length > 0) break; }
            if (t.Length == 0) return new string[] { "", "", "" };
            System.Text.RegularExpressions.Match m = Rx(t, @"(?m)^Build\s*:\s*(\d+)"); if (!m.Success) m = Rx(t, @"Build (\d+)"); build = m.Success ? m.Groups[1].Value : "";
            m = Rx(t, @"(?m)^BIOS/UEFI\s*:\s*(.+?) vom "); if (m.Success) { string[] w = m.Groups[1].Value.Trim().Split(' '); bios = w[w.Length - 1]; }
            m = Rx(t, @"Art\s*: dedizierte[^\n]*\n[^\n]*\nTreiber\s*: (\S+)"); if (m.Success) treiber = m.Groups[1].Value;
        }
        catch { }
        return new string[] { build, bios, treiber };
    }

    // ------------------------------------------------------------ Anhang
    string AnhangText(string name)
    {
        string inhalt; if (laufZeilen != null) return rohdaten.TryGetValue(name, out inhalt) ? inhalt : "";
        try
        {
            foreach (string p in new string[] { System.IO.Path.Combine(Ordner, name), System.IO.Path.Combine(System.IO.Path.Combine(Ordner, "Anhang"), name) }) if (File.Exists(p)) return File.ReadAllText(p, Encoding.UTF8);
            string zip = System.IO.Path.Combine(Ordner, "Anhang.zip"); if (!File.Exists(zip)) return "";
            using (FileStream fs = new FileStream(zip, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
            using (System.IO.Compression.ZipArchive a = new System.IO.Compression.ZipArchive(fs, System.IO.Compression.ZipArchiveMode.Read))
                foreach (System.IO.Compression.ZipArchiveEntry e in a.Entries)
                    if (e.Name.Equals(name, StringComparison.OrdinalIgnoreCase)) using (StreamReader r = new StreamReader(e.Open(), Encoding.UTF8)) return r.ReadToEnd();
        }
        catch (Exception ex) { System.Diagnostics.Debug.WriteLine("LaufBericht Anhang: " + ex.Message); }
        return "";
    }

    List<string> AnhangNamen(string anfang)
    {
        List<string> r = new List<string>();
        if (laufZeilen != null) { foreach (string k in rohdaten.Keys) if (k.StartsWith(anfang, StringComparison.OrdinalIgnoreCase)) r.Add(k); return r; }
        try
        {
            string zip = System.IO.Path.Combine(Ordner, "Anhang.zip"), od = System.IO.Path.Combine(Ordner, "Anhang");
            if (Directory.Exists(od)) foreach (string f in Directory.GetFiles(od, anfang + "*")) r.Add(System.IO.Path.GetFileName(f));
            if (r.Count == 0 && File.Exists(zip))
                using (FileStream fs = new FileStream(zip, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                using (System.IO.Compression.ZipArchive a = new System.IO.Compression.ZipArchive(fs, System.IO.Compression.ZipArchiveMode.Read))
                    foreach (System.IO.Compression.ZipArchiveEntry e in a.Entries) if (e.Name.StartsWith(anfang, StringComparison.OrdinalIgnoreCase)) r.Add(e.Name);
        }
        catch { }
        return r;
    }

    // Zeilen einer CSV-Datei mit Semikolon; Felder in Anführungszeichen dürfen Semikolon und doppelte Anführungszeichen enthalten
    public static List<string[]> Csv(string text)
    {
        List<string[]> r = new List<string[]>(); List<string> f = new List<string>(); StringBuilder b = new StringBuilder(); bool zitat = false;
        for (int i = 0; i < text.Length; i++)
        {
            char c = text[i];
            if (zitat) { if (c == '"') { if (i + 1 < text.Length && text[i + 1] == '"') { b.Append('"'); i++; } else zitat = false; } else b.Append(c); }
            else if (c == '"') zitat = true;
            else if (c == ';') { f.Add(b.ToString()); b.Length = 0; }
            else if (c == '\n') { f.Add(b.ToString()); b.Length = 0; if (f.Count > 1 || f[0].Length > 0) r.Add(f.ToArray()); f.Clear(); }
            else if (c != '\r' && c != '\uFEFF') b.Append(c);
        }
        if (b.Length > 0 || f.Count > 0) { f.Add(b.ToString()); r.Add(f.ToArray()); }
        return r;
    }

    List<BerichtMesswert> messwerte;
    public List<BerichtMesswert> Messwerte
    {
        get
        {
            if (messwerte != null) return messwerte;
            messwerte = new List<BerichtMesswert>();
            List<string[]> c = Csv(AnhangText("Benchmark.csv")); if (c.Count < 2) return messwerte;
            string[] k = c[0];
            int iG = Array.IndexOf(k, "Gruppe"), iM = Array.IndexOf(k, "Messung"), iW = Array.IndexOf(k, "Wert"), iE = Array.IndexOf(k, "Einheit"), iS = Array.IndexOf(k, "Status"), iR = Array.IndexOf(k, "Referenz"), iV = Array.IndexOf(k, "Vergleich"), iH = Array.IndexOf(k, "Hinweis"), iI = Array.IndexOf(k, "Index");
            if (iG < 0 || iM < 0 || iW < 0) return messwerte;
            for (int i = 1; i < c.Count; i++)
            {
                string[] z = c[i]; if (z.Length < k.Length) continue;
                double w = ZahlInv(z[iW]); if (double.IsNaN(w)) continue;
                BerichtMesswert b = new BerichtMesswert(); b.Gruppe = z[iG]; b.Messung = z[iM]; b.Wert = w; b.Einheit = iE >= 0 ? z[iE] : "";
                b.Status = iS >= 0 ? z[iS] : ""; b.Vergleich = iV >= 0 ? z[iV] : ""; b.Hinweis = iH >= 0 ? z[iH] : "";
                // Der Anteil der Mikroruckler ist keine Leistung; bis v4.20 stand dort trotzdem ein Prozentwert (Get-RefPct)
                if (iR >= 0 && !b.Messung.StartsWith("Mikroruckler", StringComparison.Ordinal)) b.Referenz = ZahlDe(z[iR].Replace("%", ""));
                b.ReferenzLauf = b.Referenz; if (iI >= 0) b.Index = ZahlDe(z[iI]);
                System.Text.RegularExpressions.Match m = Rx(b.Messung, @"^(.+?) (seq\. lesen|seq\. schreiben|4K zufällig QD1|4K zufällig 8 Threads|4K zufällig schreiben QD1)$");
                if (b.Gruppe == "Laufwerke" && m.Success) { b.Laufwerk = m.Groups[1].Value; b.Art = m.Groups[2].Value; }
                messwerte.Add(b);
            }
            return messwerte;
        }
    }
    public BerichtMesswert Messwert(string gruppe, string messung)
    {
        foreach (BerichtMesswert b in Messwerte) if (b.Gruppe == gruppe && b.Messung == messung) return b;
        return null;
    }

    BerichtVerlauf vBench, vLast;
    public BerichtVerlauf VerlaufBenchmark { get { if (vBench == null) vBench = LiesVerlauf(AnhangText("Benchmark-Sensoren.csv")); return vBench; } }
    public BerichtVerlauf VerlaufLasttest { get { if (vLast == null) vLast = LiesVerlauf(AnhangText("Lasttest-Verlauf.csv")); return vLast; } }

    internal static BerichtVerlauf LiesVerlauf(string text)
    {
        BerichtVerlauf v = new BerichtVerlauf();
        List<string[]> c = Csv(text); if (c.Count < 2) return v;
        string[] k = c[0]; int iT = Array.IndexOf(k, "T"), iTeil = Array.IndexOf(k, "Teil"); if (iT < 0) return v;
        for (int s = 0; s < k.Length; s++) if (s != iT && s != iTeil) v.Spalten[k[s]] = new List<double>();
        double letzte = double.MinValue, versatz = 0;
        for (int i = 1; i < c.Count; i++)
        {
            string[] z = c[i]; if (z.Length < k.Length) continue;
            double t = ZahlDe(z[iT]); if (double.IsNaN(t)) continue;
            // jeder Abschnitt des Benchmarks zählt seine Sekunden ab 0: hinter dem vorigen Abschnitt weiterführen
            if (t + versatz < letzte) versatz = letzte + 2 - t;
            t += versatz; letzte = t;
            v.T.Add(t); v.Teil.Add(iTeil >= 0 ? z[iTeil] : "");
            for (int s = 0; s < k.Length; s++) if (s != iT && s != iTeil) v.Spalten[k[s]].Add(ZahlDe(z[s]));
        }
        // Ohne Treiberzugriff meldet der Leistungssensor des Prozessors 0 W: nicht gemessen (Bericht und Dashboard werten es ebenso)
        List<double> cw; if (v.Spalten.TryGetValue("CpuW", out cw)) for (int i = 0; i < cw.Count; i++) if (cw[i] <= 0) cw[i] = double.NaN;
        return v;
    }

    // Bildzeiten des Rendertests in ms, die längste Reihe zuerst (Grafikkarte vor Prozessorgrafik entscheidet der Aufrufer über den Namen)
    List<KeyValuePair<string, List<double>>> bildzeiten;
    public List<KeyValuePair<string, List<double>>> Bildzeiten
    {
        get
        {
            if (bildzeiten != null) return bildzeiten;
            bildzeiten = new List<KeyValuePair<string, List<double>>>();
            foreach (string n in AnhangNamen("Rendertest_"))
            {
                if (!n.EndsWith(".csv", StringComparison.OrdinalIgnoreCase)) continue;
                List<double> l = new List<double>(); List<string[]> c = Csv(AnhangText(n));
                for (int i = 1; i < c.Count; i++) if (c[i].Length >= 3) { double v = ZahlInv(c[i][2]); if (!double.IsNaN(v)) l.Add(v); }
                if (l.Count > 10) bildzeiten.Add(new KeyValuePair<string, List<double>>(System.IO.Path.GetFileNameWithoutExtension(n).Substring("Rendertest_".Length).Replace('_', ' '), l));
            }
            return bildzeiten;
        }
    }

    BerichtStart systemstart;
    public BerichtStart Systemstart
    {
        get
        {
            if (systemstart != null) return systemstart;
            systemstart = new BerichtStart(); BerichtAbschnitt a = Abschnitt("System"); if (a == null) return systemstart;
            System.Text.RegularExpressions.Match m = Rx(a.Rohtext, @"Gesamte Startzeit\s*:\s*([\d.,]+) s[^\r\n]*");
            if (!m.Success) { foreach (BerichtBlock k in a.Bloecke) if (k.Titel == "System-Startzeit") foreach (string s in k.Text) systemstart.Status = (systemstart.Status + " " + s.Trim()).Trim(); return systemstart; }
            systemstart.Gesamt = ZahlDe(m.Groups[1].Value); string z = m.Value;
            systemstart.Bios = ZahlDe(Rx(z, @"BIOS: ([\d.,]+) s").Groups[1].Value); systemstart.Kernel = ZahlDe(Rx(z, @"Kernel: ([\d.,]+) s").Groups[1].Value); systemstart.Desktop = ZahlDe(Rx(z, @"Desktop: ([\d.,]+) s").Groups[1].Value); systemstart.Windows = ZahlDe(Rx(z, @"Windows: ([\d.,]+) s").Groups[1].Value);
            m = Rx(a.Rohtext, @"Autostart-Verz.gerer[^\r\n]*((?:\r?\n {3,}\S[^\r\n]*: [\d.,]+ s[^\r\n]*)+)");
            if (m.Success) foreach (System.Text.RegularExpressions.Match q in System.Text.RegularExpressions.Regex.Matches(m.Groups[1].Value, @"(?m)^ {3,}(\S[^\r\n]*?)""?: ([\d.,]+) s(?: \(l.ngster von (\d+) Starts\))?")) { double v = ZahlDe(q.Groups[2].Value); if (!(v > 0)) continue; string name = q.Groups[1].Value.Trim(); if (q.Groups[3].Success) systemstart.Starts[name] = int.Parse(q.Groups[3].Value, Inv); int schon = systemstart.Bremsen.FindIndex(delegate(KeyValuePair<string, double> x) { return String.Equals(x.Key, name, StringComparison.OrdinalIgnoreCase); });
                // Dasselbe Programm kann in zwei Schreibweisen vorkommen; es zählt der längste Start
                if (schon < 0) systemstart.Bremsen.Add(new KeyValuePair<string, double>(name, v)); else if (v > systemstart.Bremsen[schon].Value) systemstart.Bremsen[schon] = new KeyValuePair<string, double>(name, v); }
            systemstart.Bremsen.Sort(delegate(KeyValuePair<string, double> x, KeyValuePair<string, double> y) { return y.Value.CompareTo(x.Value); });
            return systemstart;
        }
    }

    // Steckbrief des Geräts (ab v4.21): der Überblick aus der KI-Datei, ohne sie die Kopfzeilen des Textberichts. Name, Wert
    List<string[]> steckbrief;
    public List<string[]> Steckbrief
    {
        get
        {
            if (steckbrief != null) return steckbrief; steckbrief = new List<string[]>();
            try
            {
                foreach (string[] f in KiZeilen())
                {
                    bool drin = false;
                    foreach (string z in f)
                    {
                        if (z.StartsWith("#  ", StringComparison.Ordinal)) { if (drin) break; drin = z.Trim('#', ' ').StartsWith("ÜBERBLICK", StringComparison.Ordinal); continue; }
                        if (drin && !z.StartsWith("###", StringComparison.Ordinal)) Zeile(steckbrief, z);
                    }
                    if (steckbrief.Count > 0) break;
                }
            }
            catch { }
            // Angaben zum Lauf stehen nur im Kopf des Textberichts
            string[] k = Rohtext.Replace("\r\n", "\n").Split('\n'); string[] nur = new string[] { "Erstellt", "Module", "Risikostufe", "Standby", "Ablauf", "Prüfungen", "Prüfpunkte" };
            for (int i = 0; i < k.Length && i < 40 && !IstDoppelstrich(k[i]) && k[i].IndexOf("ERGEBNIS:", StringComparison.Ordinal) < 0; i++)
            {
                List<string[]> x = new List<string[]>(); Zeile(x, k[i]); if (x.Count == 0 || Array.IndexOf(nur, x[0][0]) < 0) continue;
                bool schon = false; foreach (string[] s in steckbrief) schon |= s[0] == x[0][0] || (x[0][0] == "Standby" && s[0] == "Standby-Sperre"); if (!schon) steckbrief.Add(x[0]);
            }
            return steckbrief;
        }
    }
    static void Zeile(List<string[]> ziel, string z) { System.Text.RegularExpressions.Match m = Rx(z, @"^\s*([^\s:\[][^:]{1,40}?)\s*:\s+(\S.*?)\s*$"); if (m.Success) ziel.Add(new string[] { m.Groups[1].Value, m.Groups[2].Value }); }
    public string Angabe(string name) { foreach (string[] s in Steckbrief) if (s[0] == name) return s[1]; return ""; }

    // Was den Zuverlässigkeitsindex gedrückt hat; steht nur in der KI-Datei hinter dem Semikolon
    public string ZuverlaessigkeitGruende { get { string s = Angabe("Zuverlässigkeit"); int i = s.IndexOf(';'); return i >= 0 ? s.Substring(i + 1).Trim() : ""; } }

    List<BerichtAkku> akkus;
    public List<BerichtAkku> Akkus
    {
        get
        {
            if (akkus != null) return akkus;
            akkus = new List<BerichtAkku>(); BerichtAbschnitt a = Abschnitt("Akku"); if (a == null) return akkus;
            foreach (System.Text.RegularExpressions.Match m in System.Text.RegularExpressions.Regex.Matches(a.Rohtext, @"(?m)^Akku\s*:\s*(.+?)\s*$((?:\r?\n[^\r\n:]+:[^\r\n]*)*)"))
            {
                BerichtAkku b = new BerichtAkku(); b.Name = m.Groups[1].Value; string t = m.Groups[2].Value; b.Design = ErsteZahl(Rx(t, @"Designkapazit.t\s*:\s*([\d.]+) mWh").Groups[1].Value) / 1000;
                double voll = ErsteZahl(Rx(t, @"Volle Ladekapazit.t\s*:\s*([\d.]+) mWh").Groups[1].Value) / 1000; b.Voll = voll > 0 ? voll : double.NaN; string v = Rx(t, @"Verschlei.\s*:\s*([\d.,]+ %)").Groups[1].Value, z = Rx(t, @"Ladezyklen\s*:\s*([^\r\n]+)").Groups[1].Value.Trim(), l = Rx(t, @"Laufzeit \(volle Ladung\)\s*:\s*([^\r\n]+)").Groups[1].Value.Trim();
                if (voll > 0) b.Angaben.Add(new string[] { "Volle Ladung", voll.ToString("N1", De) + " Wh" }); if (b.Design > 0) b.Angaben.Add(new string[] { "Ab Werk", b.Design.ToString("N1", De) + " Wh" }); if (v.Length > 0) b.Angaben.Add(new string[] { "Verschleiß", v }); if (z.Length > 0) b.Angaben.Add(new string[] { "Ladezyklen", z }); if (l.Length > 0) b.Angaben.Add(new string[] { "Laufzeit", l });
                foreach (BerichtBlock k in a.Bloecke)
                {
                    if (!k.IstTabelle || !k.Titel.StartsWith("Kapazit", StringComparison.Ordinal) || !k.Titel.EndsWith(b.Name, StringComparison.Ordinal)) continue;
                    for (int i = 0; i < k.Zeilen.Count; i++) { DateTime d; string[] zr = k.Zelle(i, "Zeitraum").Split(' '); double w = ZahlDe(k.Zelle(i, "Volle Ladung mWh")); if (w > 0 && DateTime.TryParseExact(zr[zr.Length - 1], "yyyy-MM-dd", Inv, DateTimeStyles.None, out d)) b.Verlauf.Add(new KeyValuePair<DateTime, double>(d, w / 1000)); }
                }
                if (b.Angaben.Count > 0) akkus.Add(b);
            }
            return akkus;
        }
    }

    // Höchster Verschleiß eines Laufwerks laut Zuverlässigkeitszähler: Name und Prozent, null = nicht lesbar. Nennt SMART
    // für dasselbe Laufwerk eine Restlebensdauer, gilt sie (wie Resolve-DatentraegerVerschleiss): Manche Laufwerke melden
    // Windows 100 % Verschleiß, obwohl SMART 100 % Rest nennt. SmartGiltFuer trägt dann den Namen des Laufwerks.
    public string SmartGiltFuer = "";
    double SmartVerschleiss(string laufwerk)
    {
        BerichtAbschnitt a = Abschnitt("SMART-Daten"); BerichtBlock b = a == null ? null : a.Tabelle("Restleben %"); if (b == null || laufwerk.Length < 4) return double.NaN; int n = 0; double r = double.NaN;
        for (int i = 0; i < b.Zeilen.Count; i++) if (b.Zelle(i, "Laufwerk").StartsWith(laufwerk, StringComparison.OrdinalIgnoreCase)) { n++; r = ZahlDe(b.Zelle(i, "Restleben %")); }
        return n == 1 && r >= 0 && r <= 100 ? 100 - r : double.NaN;
    }
    public KeyValuePair<string, double>? HoechsterVerschleiss()
    {
        KeyValuePair<string, double>? r = null; BerichtAbschnitt a = Abschnitt("Datenträger und Volumes"); if (a == null) return r;
        foreach (BerichtBlock k in a.Bloecke)
        {
            if (k.Spalte("Verschleiß %") < 0 || k.Spalte("Laufwerk") < 0) continue;
            for (int i = 0; i < k.Zeilen.Count; i++) { double v = ZahlDe(k.Zelle(i, "Verschleiß %")), sm = SmartVerschleiss(k.Zelle(i, "Laufwerk")); if (!double.IsNaN(sm)) { if (v - sm > 20) SmartGiltFuer = k.Zelle(i, "Laufwerk"); v = sm; } if (!double.IsNaN(v) && (r == null || v > r.Value.Value)) r = new KeyValuePair<string, double>(k.Zelle(i, "Laufwerk"), v); }
        }
        return r;
    }

    // Einzeltests: stehen im HTML-Bericht und zeilenweise in der KI-Datei ("Test | Ergebnis | Details")
    List<string[]> tests;
    public List<string[]> Tests
    {
        get
        {
            if (tests != null) return tests;
            tests = new List<string[]>();
            try
            {
                foreach (string[] f in KiZeilen())
                {
                    bool drin = false;
                    foreach (string z in f)
                    {
                        if (!drin) { if (z.Trim('#', ' ') == "TESTERGEBNISSE") drin = true; continue; }
                        string[] t = z.Split(new string[] { " | " }, 3, StringSplitOptions.None);
                        if (t.Length == 3) tests.Add(new string[] { t[0].Trim(), t[1].Trim(), t[2].Trim() });
                        else if (z.Trim().Length > 0 && z.Trim('=', '-', '#', ' ').Length > 0) break;
                    }
                    if (tests.Count > 0) break;
                }
            }
            catch { }
            return tests;
        }
    }
}
