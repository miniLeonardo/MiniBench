// Datenmodelle der grafischen Oberfläche

// Ein System aus der Vergleichsdatenbank (eine JSON-Datei je Lauf)
public class DbEntry
{
    public string Path = "", Name = "", Computer = "", Datum = "", Cpu = "", Gpu = "", Ram = "", Disk = "", Befunde = "", Module = "", Quelle = "", Ordner = "";
    public string GeraetId = "", GeraetKey = "";
    public bool IsReference = false;
    public int Kerne = 0, Threads = 0;
    public Dictionary<string, double> Werte = new Dictionary<string, double>();
    // ab v4.08: Vergleich mit der Referenz, wie ihn der Lauf berechnet hat (Prozent je Gruppe, Name der Referenz), und die
    // Befunde des Laufs als Text. Fehlen die Felder (Läufe vor 4.08, Importe), bleiben die Sammlungen leer.
    public Dictionary<string, double> GruppenPct = new Dictionary<string, double>();
    public string RefName = "";
    public bool HatVergleich = false;
    public List<string> BefundListe = new List<string>();
    public int NK = -1, NW = -1, NI = -1;
    public bool HasBench { get { return Werte.Count > 0; } }
    public double Get(string k) { double v; return Werte.TryGetValue(k, out v) ? v : 0; }
    public string DisplayName { get { return !String.IsNullOrEmpty(Name) ? KurzName(Name, Computer) : Computer; } }

    // ab v4.15 (Deck-Karte 239): Ein Lauf ohne eigenen Namen speichert "PC (CPU, RAM, Grafik)", ohne Hardwareangaben
    // "PC ()". Die Hardware steht in der Datenbank schon in der Zeile darunter und im Detailbereich; angezeigt wird deshalb
    // nur der PC-Name. Eigene Namen bleiben, auch mit Klammern ("TORRENT (alt)"): gekürzt wird nur, wenn die Klammer leer
    // ist oder eine Speichergröße nennt, wie sie der Lauf selbst einsetzt.
    public static string KurzName(string name, string computer)
    {
        if (String.IsNullOrEmpty(name) || String.IsNullOrEmpty(computer)) return name ?? "";
        if (!name.StartsWith(computer + " (", StringComparison.OrdinalIgnoreCase) || !name.EndsWith(")")) return name;
        string innen = name.Substring(computer.Length + 2, name.Length - computer.Length - 3).Trim();
        return innen.Length == 0 || innen.IndexOf(" GB", StringComparison.Ordinal) >= 0 ? name.Substring(0, computer.Length) : name;
    }

    public static string CleanCpuName(string name)
    {
        if (String.IsNullOrEmpty(name)) return "";
        string s = System.Text.RegularExpressions.Regex.Replace(name, @"\s+", " ").Trim();
        s = System.Text.RegularExpressions.Regex.Replace(s, @"\((R|TM|tm)\)", "");
        s = System.Text.RegularExpressions.Regex.Replace(s, @"\s*@\s*[\d.]+\s*[GM]Hz.*$", "");
        s = System.Text.RegularExpressions.Regex.Replace(s, @"\s*-\s*Qualcomm\s+Oryon\s+CPU.*$", "");
        s = System.Text.RegularExpressions.Regex.Replace(s, @"\s*Qualcomm\s+Oryon\s+CPU.*$", "");
        s = System.Text.RegularExpressions.Regex.Replace(s, @"\s*(-?\s*\d+-Core)?\s*(Processor|Prozessor).*$", "");
        s = System.Text.RegularExpressions.Regex.Replace(s, @"\s*\d+-Core.*$", "");
        s = System.Text.RegularExpressions.Regex.Replace(s, @"\s*\b(Dual|Triple|Quad|Six|Eight|Ten|Twelve|Sixteen|Twenty|Twenty-Four|Thirty-Two|Sixty-Four)-Core\b.*$", "");
        s = System.Text.RegularExpressions.Regex.Replace(s, @"\s+(w/|with)\s+Radeon.*$", "");
        s = System.Text.RegularExpressions.Regex.Replace(s, @"^\d+(st|nd|rd|th)\s+Gen\s+", "");
        s = System.Text.RegularExpressions.Regex.Replace(s, @"\s+CPU$", "");
        s = System.Text.RegularExpressions.Regex.Replace(s, @"\b(Intel|AMD)\b\s*", "");
        s = System.Text.RegularExpressions.Regex.Replace(s, @"\s+-\s+", " ").Trim();
        s = System.Text.RegularExpressions.Regex.Replace(s, @"\s+", " ").Trim();
        return s;
    }

    public string CpuDisplay
    {
        get
        {
            string c = CleanCpuName(Cpu);
            if (c.Length == 0) return "";
            if (Kerne > 0 && Threads > 0) return c + " (" + Kerne + " Kerne, " + Threads + " Threads)";
            return c;
        }
    }

    public string Label { get { return DisplayName + "  ·  " + Datum + (CpuDisplay.Length > 0 ? "  ·  " + CpuDisplay : ""); } }

    public double OverallScore
    {
        get
        {
            double cpu = Get("CPU|MT");
            double ram = Get("RAM|Lesen");
            double gpu = Get("GPU|REND");
            if (gpu <= 0) gpu = Get("GPU|VMB") * 1.5;
            if (cpu <= 0 && ram <= 0 && gpu <= 0) return 0;
            double wSum = 0; double logSum = 0;
            if (cpu > 0) { logSum += 2.0 * Math.Log(cpu); wSum += 2.0; }
            if (gpu > 0) { logSum += 2.0 * Math.Log(gpu * 100.0); wSum += 2.0; }
            if (ram > 0) { logSum += 1.0 * Math.Log(ram * 500.0); wSum += 1.0; }
            return wSum > 0 ? Math.Round(Math.Exp(logSum / wSum), 0) : 0;
        }
    }

    // ab v4.19: ganzer Eintrag, damit die Ergebnisseite auch Felder zeigen kann, die nur wenige Läufe tragen (Sensoren,
    // Laufwerke, BIOS). Pfad mit Punkten: "Sensoren.Last.CpuTempMax". Fehlt ein Feld, ist das Ergebnis null, leer oder NaN.
    public Dictionary<string, object> Roh;
    public object Feld(string pfad)
    {
        object o = Roh;
        foreach (string k in pfad.Split('.')) { Dictionary<string, object> d = o as Dictionary<string, object>; if (d == null || !d.TryGetValue(k, out o)) return null; }
        return o;
    }
    // ab v4.24: Klartext zu den Platzhaltern der Laufdatei; leer bei älteren Läufen
    public Dictionary<string, string> Platzhalter
    {
        get
        {
            Dictionary<string, string> r = new Dictionary<string, string>(); Dictionary<string, object> d = Feld("Platzhalter") as Dictionary<string, object>;
            if (d != null) foreach (KeyValuePair<string, object> k in d) if (k.Value != null) r[k.Key] = Convert.ToString(k.Value, CultureInfo.InvariantCulture);
            return r;
        }
    }
    public string FeldText(string pfad) { object o = Feld(pfad); return o == null || o is System.Collections.ICollection ? "" : Convert.ToString(o, CultureInfo.InvariantCulture).Trim(); }
    public double FeldZahl(string pfad) { double v; return double.TryParse(FeldText(pfad), NumberStyles.Float, CultureInfo.InvariantCulture, out v) ? v : double.NaN; }
    // Messwerte je Laufwerk: Name -> SR, SW, R1, R8, W1
    public Dictionary<string, Dictionary<string, double>> LaufwerkWerte()
    {
        Dictionary<string, Dictionary<string, double>> r = new Dictionary<string, Dictionary<string, double>>();
        System.Collections.IEnumerable l = Feld("Laufwerke") as System.Collections.IEnumerable; if (l == null || l is string) return r;
        foreach (object o in l)
        {
            Dictionary<string, object> d = o as Dictionary<string, object>; string n = S(d, "Laufwerk"); if (n.Length == 0) continue;
            Dictionary<string, double> w = new Dictionary<string, double>();
            foreach (string k in new string[] { "SR", "SW", "R1", "R8", "W1" }) { double v; if (double.TryParse(S(d, k), NumberStyles.Float, CultureInfo.InvariantCulture, out v) && v > 0) w[k] = v; }
            r[n] = w;
        }
        return r;
    }
    // Klasse je Laufwerk, wie sie der Benchmark einordnet ("NVMe PCIe 4.0 x4"); gleiche Namen wie LaufwerkWerte
    public Dictionary<string, string> LaufwerkKlassen()
    {
        Dictionary<string, string> r = new Dictionary<string, string>(); System.Collections.IEnumerable l = Feld("Laufwerke") as System.Collections.IEnumerable; if (l == null || l is string) return r;
        foreach (object o in l) { Dictionary<string, object> d = o as Dictionary<string, object>; string n = S(d, "Laufwerk"); if (n.Length > 0) r[n] = S(d, "Klasse"); }
        return r;
    }

    static string S(Dictionary<string, object> d, string k)
    {
        object o; if (d == null || !d.TryGetValue(k, out o) || o == null) return "";
        return Convert.ToString(o, CultureInfo.InvariantCulture);
    }

    static int I(Dictionary<string, object> d, string k)
    {
        object o; if (d == null || !d.TryGetValue(k, out o) || o == null) return 0;
        int v; if (int.TryParse(Convert.ToString(o, CultureInfo.InvariantCulture), out v)) return v;
        return 0;
    }

    public static List<DbEntry> Load(string dir)
    {
        List<DbEntry> list = new List<DbEntry>();
        if (String.IsNullOrEmpty(dir) || !Directory.Exists(dir)) return list;
        System.Web.Script.Serialization.JavaScriptSerializer js = new System.Web.Script.Serialization.JavaScriptSerializer();
        js.MaxJsonLength = int.MaxValue;
        foreach (string f in Directory.GetFiles(dir, "*.json"))
        {
            try
            {
                Dictionary<string, object> d = js.DeserializeObject(File.ReadAllText(f, Encoding.UTF8)) as Dictionary<string, object>;
                if (d == null) continue;
                DbEntry e = new DbEntry(); e.Path = f; e.Roh = d;
                e.Name = S(d, "Name"); e.Computer = S(d, "Computer"); e.Datum = S(d, "Datum"); e.Module = S(d, "Module"); e.Quelle = S(d, "Quelle"); e.Ordner = S(d, "Ordner");
                object hw; if (d.TryGetValue("Hardware", out hw))
                {
                    Dictionary<string, object> h = hw as Dictionary<string, object>;
                    e.Cpu = S(h, "CPU"); e.Kerne = I(h, "Kerne"); e.Threads = I(h, "Threads"); e.Gpu = S(h, "GPU"); e.Ram = S(h, "RAM"); e.Disk = S(h, "Datentraeger");
                }
                object w; if (d.TryGetValue("Werte", out w))
                {
                    Dictionary<string, object> wd = w as Dictionary<string, object>;
                    if (wd != null) foreach (KeyValuePair<string, object> kv in wd) { try { e.Werte[kv.Key] = Convert.ToDouble(kv.Value, CultureInfo.InvariantCulture); } catch { } }
                }
                object b; if (d.TryGetValue("Befunde", out b))
                {
                    Dictionary<string, object> bd = b as Dictionary<string, object>;
                    if (bd != null)
                    {
                        e.Befunde = String.Format("{0} / {1} / {2}", S(bd, "Kritisch"), S(bd, "Warnungen"), S(bd, "Hinweise"));
                        int zk, zw, zi;
                        if (int.TryParse(S(bd, "Kritisch"), out zk) && int.TryParse(S(bd, "Warnungen"), out zw) && int.TryParse(S(bd, "Hinweise"), out zi)) { e.NK = zk; e.NW = zw; e.NI = zi; }
                        object lo; if (bd.TryGetValue("Liste", out lo) && lo is System.Collections.IEnumerable && !(lo is string)) foreach (object x in (System.Collections.IEnumerable)lo) if (x != null) e.BefundListe.Add(Convert.ToString(x));
                    }
                }
                object vObj; if (d.TryGetValue("Vergleich", out vObj))
                {
                    Dictionary<string, object> vd = vObj as Dictionary<string, object>;
                    if (vd != null)
                    {
                        e.HatVergleich = true; e.RefName = S(vd, "Referenz");
                        object go; Dictionary<string, object> gg = vd.TryGetValue("Gruppen", out go) ? go as Dictionary<string, object> : null;
                        if (gg != null) foreach (KeyValuePair<string, object> kv in gg) { try { double pv = Convert.ToDouble(kv.Value, CultureInfo.InvariantCulture); if (pv > 0) e.GruppenPct[kv.Key] = pv; } catch { } }
                    }
                }
                object gObj; if (d.TryGetValue("Geraet", out gObj))
                {
                    Dictionary<string, object> gd = gObj as Dictionary<string, object>;
                    if (gd != null) e.GeraetId = S(gd, "Id");
                }
                string q = e.Quelle ?? "";
                string fmt = S(d, "Format");
                string fName = System.IO.Path.GetFileName(f);
                if (q.IndexOf("Referenz", StringComparison.OrdinalIgnoreCase) >= 0 ||
                    fmt.IndexOf("Referenz", StringComparison.OrdinalIgnoreCase) >= 0 ||
                    fName.IndexOf("Referenz", StringComparison.OrdinalIgnoreCase) >= 0 ||
                    fName.StartsWith("Desktop_", StringComparison.OrdinalIgnoreCase) ||
                    fName.StartsWith("Notebook_", StringComparison.OrdinalIgnoreCase) ||
                    fName.StartsWith("Workstation_", StringComparison.OrdinalIgnoreCase) ||
                    fName.StartsWith("MiniPC_", StringComparison.OrdinalIgnoreCase))
                {
                    e.IsReference = true;
                }
                if (e.Computer.Length == 0) e.Computer = System.IO.Path.GetFileNameWithoutExtension(f);
                list.Add(e);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("DbEntry.Load Fehler in " + f + ": " + ex.Message);
            }
        }
        Dictionary<string, List<string>> byName = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);
        foreach (DbEntry e in list)
        {
            if (!e.IsReference && !String.IsNullOrEmpty(e.GeraetId))
            {
                string n = (e.Computer ?? "").ToUpperInvariant();
                if (!byName.ContainsKey(n)) byName[n] = new List<string>();
                if (!byName[n].Contains(e.GeraetId)) byName[n].Add(e.GeraetId);
            }
        }
        foreach (DbEntry e in list)
        {
            if (e.IsReference)
            {
                e.GeraetKey = "REF";
            }
            else if (!String.IsNullOrEmpty(e.GeraetId))
            {
                e.GeraetKey = e.GeraetId;
            }
            else
            {
                string n = (e.Computer ?? "").ToUpperInvariant();
                if (byName.ContainsKey(n) && byName[n].Count == 1)
                {
                    e.GeraetKey = byName[n][0];
                }
                else
                {
                    e.GeraetKey = "PC:" + n;
                }
            }
        }
        list.Sort(delegate(DbEntry a, DbEntry c) { int r = String.Compare(a.DisplayName, c.DisplayName, StringComparison.OrdinalIgnoreCase); return r != 0 ? r : String.Compare(c.Datum, a.Datum, StringComparison.Ordinal); });
        return list;
    }
}

// Eintrag des Änderungsprotokolls (Minibench-Daten\Änderungen\<PC>\<Lauf>.json)
public class ChangeEntry
{
    public string FilePath = "", Computer = "", GeraetId = "", Zeit = "", Modul = "", Titel = "", Risiko = "", Art = "", Ziel = "", Vorher = "", Nachher = "", Status = "", Ergebnis = "", Gegenbefehl = "";
    // ab v4.10: Schritt des Moduls (bündelt die Einträge einer Maßnahme) und Beginn des Laufs aus dem Kopf der Datei
    public string Schritt = "", Lauf = "";
    public string Schluessel { get { return FilePath + "*" + Id; } }
    public int Id;
    public bool Undoable { get { return IstOffen(Status) && IstDiesesGeraet(Computer, GeraetId); } }

    // ab v4.11 (wie Test-ChangeLogDiesesGeraet und Test-ChangeOffen im Skript): Ein Protokoll gehört zu diesem Gerät, wenn
    // beide Gerätekennungen bekannt und gleich sind; nur wenn eine fehlt, entscheidet der Computername. So bleibt ein
    // Protokoll nach dem Umbenennen des PCs zurücknehmbar. "fehlgeschlagen" (bis v4.10) gilt wie "aktiv" als offen.
    public static string EigeneGeraetId = "";
    public static bool IstDiesesGeraet(string computer, string geraetId)
    {
        if (!String.IsNullOrEmpty(geraetId) && !String.IsNullOrEmpty(EigeneGeraetId)) return String.Equals(geraetId, EigeneGeraetId, StringComparison.Ordinal);
        return String.Equals(computer, Environment.MachineName, StringComparison.OrdinalIgnoreCase);
    }
    public static bool IstOffen(string status) { return status == "aktiv" || status == "fehlgeschlagen"; }

    static string S(Dictionary<string, object> d, string k)
    {
        object o; if (d == null || !d.TryGetValue(k, out o) || o == null) return "";
        return Convert.ToString(o, CultureInfo.InvariantCulture);
    }

    public static List<ChangeEntry> Load(string root) { return Load(root, null); }

    // dateien (ab v4.10): je gültiger Protokolldatei Pfad, Computer und Beginn des Laufs, auch wenn sie keine Einträge hat
    public static List<ChangeEntry> Load(string root, List<string[]> dateien)
    {
        List<ChangeEntry> list = new List<ChangeEntry>();
        if (String.IsNullOrEmpty(root) || !Directory.Exists(root)) return list;
        System.Web.Script.Serialization.JavaScriptSerializer js = new System.Web.Script.Serialization.JavaScriptSerializer();
        js.MaxJsonLength = int.MaxValue;
        foreach (string f in Directory.GetFiles(root, "*.json", SearchOption.AllDirectories))
        {
            try
            {
                Dictionary<string, object> d = js.DeserializeObject(File.ReadAllText(f, Encoding.UTF8)) as Dictionary<string, object>;
                if (d == null || S(d, "Format") != "Minibench-Aenderungen/1") continue;
                if (dateien != null) dateien.Add(new string[] { f, S(d, "Computer"), S(d, "Lauf"), S(d, "GeraetId") });
                object eo; if (!d.TryGetValue("Eintraege", out eo)) continue;
                System.Collections.IEnumerable arr = eo as System.Collections.IEnumerable;
                if (arr == null || eo is string) continue;
                foreach (object x in arr)
                {
                    Dictionary<string, object> e = x as Dictionary<string, object>;
                    if (e == null) continue;
                    ChangeEntry c = new ChangeEntry(); c.FilePath = f; c.Computer = S(d, "Computer"); c.GeraetId = S(d, "GeraetId");
                    int id; int.TryParse(S(e, "Id"), out id); c.Id = id;
                    c.Zeit = S(e, "Zeit"); c.Modul = S(e, "Modul"); c.Schritt = S(e, "Schritt"); c.Lauf = S(d, "Lauf"); c.Titel = S(e, "Titel"); c.Risiko = S(e, "Risiko"); c.Art = S(e, "Art"); c.Ziel = S(e, "Ziel");
                    c.Vorher = S(e, "Vorher"); c.Nachher = S(e, "Nachher"); c.Status = S(e, "Status"); c.Ergebnis = S(e, "Ergebnis"); c.Gegenbefehl = S(e, "Gegenbefehl");
                    list.Add(c);
                }
            }
            catch { }
        }
        list.Sort(delegate(ChangeEntry a, ChangeEntry b) { int r = String.Compare(b.Zeit, a.Zeit, StringComparison.Ordinal); return r != 0 ? r : b.Id.CompareTo(a.Id); });
        return list;
    }
}

// ab v4.10: Einträge einer Maßnahme (gleicher Schritt und Titel) innerhalb eines Laufs
public class ChangeMassnahme
{
    public string Key = "", Titel = "", Risiko = "";
    public List<ChangeEntry> Eintraege = new List<ChangeEntry>();

    // "3 Registry-Werte", bei einem Eintrag dessen Ziel
    public string Umfang
    {
        get
        {
            if (Eintraege.Count == 1) return Eintraege[0].Ziel;
            string art = Eintraege[0].Art; foreach (ChangeEntry c in Eintraege) if (c.Art != art) { art = ""; break; }
            string n = art == "Registry" ? "Registry-Werte" : art == "Dienststart" ? "Dienste" : (art == "Aufgabe" || art == "AufgabeNeu") ? "Aufgaben" : art == "App" ? "Apps" : art == "Softwarepaket" ? "Softwarepakete" : art == "Datei" ? "Dateien" : "Einträge";
            return Eintraege.Count + " " + n;
        }
    }
    // gemeinsamer Status oder "2 von 5 aktiv"
    public string StatusText
    {
        get
        {
            string s = Eintraege[0].Status; int aktiv = 0; bool gleich = true;
            foreach (ChangeEntry c in Eintraege) { if (c.Status != s) gleich = false; if (c.Status == "aktiv") aktiv++; }
            return gleich ? s : aktiv + " von " + Eintraege.Count + " aktiv";
        }
    }
    public bool Gemischt { get { foreach (ChangeEntry c in Eintraege) if (c.Status != Eintraege[0].Status) return true; return false; } }
    public static string StatusStufe(string status) { string s = (status ?? "").ToLowerInvariant(); return s.EndsWith("aktiv") ? "ok" : s.Contains("fehl") ? "crit" : "skip"; }
}

// ab v4.10: ein Lauf des Änderungsprotokolls (eine Datei) mit seinen Maßnahmen
public class ChangeLauf
{
    public string FilePath = "", Computer = "", Zeit = "", GeraetId = "";
    public List<ChangeEntry> Eintraege = new List<ChangeEntry>();
    public List<ChangeMassnahme> Massnahmen = new List<ChangeMassnahme>();
    public bool DieserPc { get { return ChangeEntry.IstDiesesGeraet(Computer, GeraetId); } }
    public int Aktiv { get { int n = 0; foreach (ChangeEntry c in Eintraege) if (ChangeEntry.IstOffen(c.Status)) n++; return n; } }
    public string Module
    {
        get { List<string> m = new List<string>(); foreach (ChangeEntry c in Eintraege) if (c.Modul.Length > 0 && !m.Contains(c.Modul)) m.Add(c.Modul); return String.Join(", ", m.ToArray()); }
    }
    // "121 aktiv · 13 nur Hinweis" in der Reihenfolge aktiv, dann nach Häufigkeit
    public string StatusText
    {
        get
        {
            Dictionary<string, int> z = new Dictionary<string, int>(); List<string> k = new List<string>();
            foreach (ChangeEntry c in Eintraege) { if (!z.ContainsKey(c.Status)) { z[c.Status] = 0; k.Add(c.Status); } z[c.Status]++; }
            k.Sort(delegate(string a, string b) { if (a == "aktiv") return b == "aktiv" ? 0 : -1; if (b == "aktiv") return 1; return z[b].CompareTo(z[a]); });
            List<string> t = new List<string>(); foreach (string s in k) t.Add(z[s] + " " + s);
            return String.Join("  \u00B7  ", t.ToArray());
        }
    }
    public DateTime ZeitWert
    {
        get { DateTime t; return DateTime.TryParseExact(Zeit, new string[] { "yyyy-MM-dd HH:mm:ss", "yyyy-MM-dd HH:mm" }, CultureInfo.InvariantCulture, DateTimeStyles.None, out t) ? t : DateTime.MinValue; }
    }

    // Läufe aus den Einträgen (neueste zuerst), Maßnahmen in der Reihenfolge des Laufs. dateien nennt auch Protokolle ohne
    // Einträge (Pfad, Computer, Beginn): Sie erscheinen nicht in der Liste, zählen aber beim Aufräumen.
    public static List<ChangeLauf> Gruppiere(List<ChangeEntry> eintraege, List<string[]> dateien)
    {
        Dictionary<string, ChangeLauf> nach = new Dictionary<string, ChangeLauf>(StringComparer.OrdinalIgnoreCase);
        List<ChangeLauf> l = new List<ChangeLauf>();
        if (dateien != null)
            foreach (string[] d in dateien)
            {
                if (d == null || d.Length < 3 || nach.ContainsKey(d[0])) continue;
                ChangeLauf n = new ChangeLauf(); n.FilePath = d[0]; n.Computer = d[1]; n.Zeit = d[2]; if (d.Length > 3) n.GeraetId = d[3] ?? ""; nach[d[0]] = n; l.Add(n);
            }
        foreach (ChangeEntry c in eintraege)
        {
            ChangeLauf n;
            if (!nach.TryGetValue(c.FilePath, out n)) { n = new ChangeLauf(); n.FilePath = c.FilePath; n.Computer = c.Computer; n.GeraetId = c.GeraetId; n.Zeit = c.Lauf; nach[c.FilePath] = n; l.Add(n); }
            n.Eintraege.Add(c);
        }
        foreach (ChangeLauf n in l)
        {
            n.Eintraege.Sort(delegate(ChangeEntry a, ChangeEntry b) { return a.Id.CompareTo(b.Id); });
            if (n.Zeit.Length == 0 && n.Eintraege.Count > 0) n.Zeit = n.Eintraege[0].Zeit;
            Dictionary<string, ChangeMassnahme> mk = new Dictionary<string, ChangeMassnahme>();
            foreach (ChangeEntry c in n.Eintraege)
            {
                string k = c.Schritt + "\n" + c.Titel; ChangeMassnahme m;
                if (!mk.TryGetValue(k, out m)) { m = new ChangeMassnahme(); m.Key = k; m.Titel = c.Titel; m.Risiko = c.Risiko; mk[k] = m; n.Massnahmen.Add(m); }
                m.Eintraege.Add(c);
            }
        }
        l.Sort(delegate(ChangeLauf a, ChangeLauf b) { int r = String.Compare(b.Zeit, a.Zeit, StringComparison.Ordinal); return r != 0 ? r : String.Compare(a.FilePath, b.FilePath, StringComparison.OrdinalIgnoreCase); });
        return l;
    }

    // Aufräumen (wie Move-ChangeArchiv im Skript): erledigt = kein aktiver Eintrag und älter als tage (0 = jedes Alter);
    // andere = alle Protokolle anderer PCs. Aktive Änderungen dieses PCs bleiben immer.
    public static List<ChangeLauf> Aufzuraeumen(List<ChangeLauf> laeufe, bool erledigt, int tage, bool andere, DateTime jetzt)
    {
        List<ChangeLauf> r = new List<ChangeLauf>();
        foreach (ChangeLauf n in laeufe)
        {
            bool weg = false;
            if (andere && !n.DieserPc) weg = true;
            if (erledigt && n.Aktiv == 0 && (tage <= 0 || (n.ZeitWert != DateTime.MinValue && (jetzt - n.ZeitWert).TotalDays > tage))) weg = true;
            if (weg) r.Add(n);
        }
        return r;
    }
}

// Kurzfassung der Modulverträge aus dem Skript (Get-ContractGuiLines)
public class ContractStep
{
    public string Module = "", Key = "", Typ = "", Risiko = "", Neustart = "", Rueckgaengig = "", Text = "", Gruppe = "";
    public int Minuten; public bool Vorauswahl, Ueblich;
    public static string RiskLabel(string r)
    {
        switch (r) { case "Aendern": return "Ändern"; case "Zerstoerend": return "Zerstörend"; default: return r; }
    }
}

// Katalogeintrag der Optimierung (Get-OptGuiLines)
public class OptItem
{
    public string Id = "", Kat = "", Risiko = "", Neustart = "", Vorlagen = "", Bedingung = "", Titel = "", Tip = "", Zustand = "", ZustandText = "";
    public bool Verwaltet; public int Minuten; public CheckBox Box; public ToggleSwitch Toggle; public SettingRow Row;
    public Badge StateBadge;   // ab v3.64: Zustand auf diesem PC als Etikett neben dem Eintrag
    public Badge VerwaltetBadge;   // ab v4.01: Etikett "verwaltet", die Zeile selbst entsteht erst beim Öffnen der Kategorie
    // ab v4.05: Zustand "aktiv" (Hintergrundprüfung oder Ergebnis eines Laufs). Der Schalter steht dann auf An und ist
    // gesperrt; Box hält weiter die Auswahl aus Vorlage oder Hand (wird gespeichert), ausgeführt wird der Eintrag nicht.
    public bool Gesperrt;
}

// Netzlaufwerk als Spiegel der Nutzerdaten (ab v3.54). Die Oberfläche arbeitet immer im Datenordner auf dem Stick;
// Netzwerk.json dort nennt nur den NAS-Pfad (und optional den Benutzer). Abgeglichen wird über den Hilfsmodus -Abgleich
// (Kern\Ablage.ps1). Verbindungen mit Kennwort laufen über WNetAddConnection2 (nicht dauerhaft, Kennwort nicht in einer
// Befehlszeile) und werden beim Schließen des Programms wieder getrennt.
public static class NasAblage
{
    [System.Runtime.InteropServices.StructLayout(System.Runtime.InteropServices.LayoutKind.Sequential, CharSet = System.Runtime.InteropServices.CharSet.Unicode)]
    class NETRESOURCE
    {
        public int dwScope = 0, dwType = 1, dwDisplayType = 0, dwUsage = 0;
        public string lpLocalName = null, lpRemoteName = null, lpComment = null, lpProvider = null;
    }
    [System.Runtime.InteropServices.DllImport("mpr.dll", CharSet = System.Runtime.InteropServices.CharSet.Unicode)]
    static extern int WNetAddConnection2(NETRESOURCE res, string password, string user, int flags);
    [System.Runtime.InteropServices.DllImport("mpr.dll", CharSet = System.Runtime.InteropServices.CharSet.Unicode)]
    static extern int WNetCancelConnection2(string name, int flags, bool force);

    static readonly List<string> verbunden = new List<string>();

    // leer, wenn gültig; sonst der Grund (gleiche Regeln wie Test-NasPfad in Kern\Ablage.ps1)
    public static string PfadFehler(string pfad)
    {
        string p = (pfad ?? "").Trim();
        if (p.Length == 0) return "kein Pfad angegeben";
        if (System.Text.RegularExpressions.Regex.IsMatch(p, @"^\\\\[^\\/:*?""<>|]+\\[^\\/:*?""<>|]+(\\.*)?$")) return "";
        if (System.Text.RegularExpressions.Regex.IsMatch(p, @"^\\[^\\]")) return p + " beginnt mit nur einem \\ und zeigte damit auf den Stick; gemeint ist \\" + p;
        if (System.Text.RegularExpressions.Regex.IsMatch(p, @"^[A-Za-z]:\\"))
        {
            try { if (new DriveInfo(p.Substring(0, 3)).DriveType == DriveType.Network) return ""; } catch { }
            return p + " ist kein Netzlaufwerk (lokales Laufwerk)";
        }
        return p + " ist kein UNC-Pfad (\\\\server\\freigabe\\Ordner)";
    }

    // \\server\freigabe aus einem UNC-Pfad (für die Verbindung), sonst leer
    public static string Freigabe(string pfad)
    {
        System.Text.RegularExpressions.Match m = System.Text.RegularExpressions.Regex.Match(pfad ?? "", @"^(\\\\[^\\]+\\[^\\]+)");
        return m.Success ? m.Groups[1].Value : "";
    }

    // ohne abschließendes \, außer beim Stamm eines Laufwerks (Z:\); wie Format-NasPfad in Kern\Ablage.ps1
    public static string Vereinheitlichen(string pfad)
    {
        string p = (pfad ?? "").Trim().TrimEnd('\\');
        if (p.Length == 2 && p[1] == ':') p += "\\";
        return p;
    }

    public static string KonfigDatei(string dataDir) { return String.IsNullOrEmpty(dataDir) ? "" : Path.Combine(dataDir, "Netzwerk.json"); }

    public static bool LeseKonfig(string dataDir, out string pfad, out string benutzer)
    {
        pfad = ""; benutzer = "";
        string f = KonfigDatei(dataDir);
        if (f.Length == 0 || !File.Exists(f)) return false;
        try
        {
            Dictionary<string, object> d = new System.Web.Script.Serialization.JavaScriptSerializer().DeserializeObject(File.ReadAllText(f, Encoding.UTF8)) as Dictionary<string, object>;
            if (d == null) return false;
            object o;
            if (d.TryGetValue("NasPfad", out o) && o != null) pfad = Convert.ToString(o);
            else if (d.TryGetValue("NetzwerkPfad", out o) && o != null) pfad = Convert.ToString(o);
            if (d.TryGetValue("Benutzer", out o) && o != null) benutzer = Convert.ToString(o);
        }
        catch { return false; }
        pfad = Vereinheitlichen(pfad);
        return pfad.Length > 0;
    }

    public static void SchreibeKonfig(string dataDir, string pfad, string benutzer)
    {
        Dictionary<string, object> d = new Dictionary<string, object>();
        d["NasPfad"] = Vereinheitlichen(pfad);
        if (!String.IsNullOrEmpty(benutzer)) d["Benutzer"] = benutzer.Trim();
        Directory.CreateDirectory(dataDir);
        DiagGui.SchreibeDateiSicher(KonfigDatei(dataDir), new System.Web.Script.Serialization.JavaScriptSerializer().Serialize(d), new UTF8Encoding(true));
    }

    public static void LoescheKonfig(string dataDir)
    {
        string f = KonfigDatei(dataDir);
        if (f.Length > 0 && File.Exists(f)) File.Delete(f);
    }

    // Zeitpunkt des letzten Abgleichs aus Minibench-Daten\Abgleich\Stand.json ("yyyy-MM-dd HH:mm:ss"), sonst leer
    public static string LetzterAbgleich(string dataDir)
    {
        try
        {
            string f = Path.Combine(Path.Combine(dataDir, "Abgleich"), "Stand.json");
            if (!File.Exists(f)) return "";
            string t = File.ReadAllText(f, Encoding.UTF8);
            System.Text.RegularExpressions.Match m = System.Text.RegularExpressions.Regex.Match(t, @"""Zeit""\s*:\s*""(\d{4})-(\d{2})-(\d{2}) (\d{2}):(\d{2})");
            return m.Success ? m.Groups[3].Value + "." + m.Groups[2].Value + "." + m.Groups[1].Value + " " + m.Groups[4].Value + ":" + m.Groups[5].Value : "";
        }
        catch { return ""; }
    }

    // Zeile für die Seite Vergleichsdatenbank
    public static string AblageText(string dataDir)
    {
        string t = "Datenordner: " + (String.IsNullOrEmpty(dataDir) ? "(nicht verfügbar)" : dataDir);
        string p, b;
        if (!String.IsNullOrEmpty(dataDir) && LeseKonfig(dataDir, out p, out b))
        {
            string z = LetzterAbgleich(dataDir);
            t += "   ·   Netzlaufwerk: " + p + (z.Length > 0 ? " (zuletzt abgeglichen " + z + ")" : " (noch nicht abgeglichen)");
        }
        return t;
    }

    // Ergebnis des Hilfsmodus -Abgleich: ok|zumNas|aufStick|gelöscht|Konflikte|Fehler|erreichbar -> kurzer Text
    public static string ErgebnisText(string res, out bool ok, out bool erreichbar)
    {
        ok = false; erreichbar = false;
        string[] x = (res ?? "").Split('|');
        if (x.Length < 7) return "Keine Rückmeldung vom Abgleich.";
        ok = x[0] == "1"; erreichbar = x[6] == "1";
        if (!erreichbar) return "Netzlaufwerk oder Ordner nicht erreichbar, nichts abgeglichen.";
        if (Angehalten(res)) return "Abgleich angehalten, nichts geändert.";
        return x[1] + " zum Netzlaufwerk, " + x[2] + " auf den Stick, " + x[3] + " gelöscht, " + x[4] + " Konflikte, " + x[5] + " Fehler";
    }

    // Schutz vor Massenlöschung hat angehalten (8. Feld des Ergebnisses)
    public static bool Angehalten(string res)
    {
        string[] x = (res ?? "").Split('|');
        return x.Length >= 8 && x[7] == "1";
    }

    // Ordner über dem NAS-Ordner: die Freigabe (\\server\freigabe) oder der Stamm des Netzlaufwerks
    static string Oberhalb(string pfad)
    {
        string f = Freigabe(pfad);
        if (f.Length > 0) return f;
        try { return Path.GetPathRoot(pfad) ?? ""; } catch { return ""; }
    }

    // Prüfung mit Zeitlimit in einem eigenen Thread (ein nicht erreichbarer Server blockiert sonst bis zu einer Minute);
    // die Oberfläche verarbeitet währenddessen Nachrichten, ist aber gesperrt (keine zweite Aktion)
    static bool MitFrist(Func<bool> pruefung, int timeoutMs)
    {
        bool ok = false;
        System.Threading.Thread t = new System.Threading.Thread(delegate() { try { ok = pruefung(); } catch { ok = false; } });
        t.IsBackground = true; t.Start();
        DateTime bis = DateTime.Now.AddMilliseconds(timeoutMs);
        while (t.IsAlive && DateTime.Now < bis) { Application.DoEvents(); t.Join(30); }
        return !t.IsAlive && ok;
    }

    // Ist der Server erreichbar (Freigabe vorhanden)? Ob der Ordner selbst fehlen darf, entscheidet der Abgleich.
    public static bool Erreichbar(string pfad, int timeoutMs)
    {
        if (PfadFehler(pfad).Length > 0) return false;
        string ober = Oberhalb(pfad);
        return MitFrist(delegate() { return Directory.Exists(pfad) || (ober.Length > 0 && Directory.Exists(ober)); }, timeoutMs);
    }

    // Beim Einrichten: Ordner vorhanden oder auf der erreichbaren Freigabe angelegt?
    public static bool OrdnerBereit(string pfad, int timeoutMs)
    {
        if (PfadFehler(pfad).Length > 0) return false;
        return MitFrist(delegate() {
            if (Directory.Exists(pfad)) return true;
            string eltern = Path.GetDirectoryName(pfad);
            if (String.IsNullOrEmpty(eltern) || !Directory.Exists(eltern)) return false;
            Directory.CreateDirectory(pfad);
            return true;
        }, timeoutMs);
    }

    // Verbindung mit Benutzer und Kennwort (nicht dauerhaft). Rückgabe: leer bei Erfolg, sonst der Fehler.
    public static string Verbinden(string pfad, string benutzer, string kennwort)
    {
        string share = Freigabe(pfad);
        if (share.Length == 0) return "Verbinden geht nur mit einem UNC-Pfad (\\\\server\\freigabe).";
        NETRESOURCE r = new NETRESOURCE(); r.lpRemoteName = share;
        int rc = WNetAddConnection2(r, String.IsNullOrEmpty(kennwort) ? null : kennwort, String.IsNullOrEmpty(benutzer) ? null : benutzer, 0);
        if (rc == 0) { lock (verbunden) if (!verbunden.Contains(share)) verbunden.Add(share); return ""; }
        if (rc == 1219) return "Zur Freigabe besteht schon eine Verbindung mit anderen Anmeldedaten (Fehler 1219).";
        if (rc == 86 || rc == 1326) return "Benutzername oder Kennwort falsch (Fehler " + rc + ").";
        return "Verbindung fehlgeschlagen (Fehler " + rc + ": " + new System.ComponentModel.Win32Exception(rc).Message + ").";
    }

    // beim Schließen: nur die selbst hergestellten Verbindungen trennen
    public static void AlleTrennen()
    {
        lock (verbunden)
        {
            foreach (string s in verbunden) { try { WNetCancelConnection2(s, 0, false); } catch { } }
            verbunden.Clear();
        }
    }
}

// ab v3.64: Zusammenfassung vor dem Start, nur wenn Eingriffe, Neustarts oder ein abgewählter Wiederherstellungspunkt
// im Spiel sind (ersetzt die getrennten Rückfragen von Wartung und Optimierung)
public class StartPunkt
{
    public string Modul = "", Titel = "", Risiko = "", Neustart = "";
    public StartPunkt(string modul, string titel, string risiko, string neustart) { Modul = modul ?? ""; Titel = titel ?? ""; Risiko = risiko ?? ""; Neustart = neustart ?? ""; }
    public bool IstEingriff { get { return Risiko == "Eingriff" || Risiko == "Zerstoerend"; } }
    public bool BrauchtNeustart { get { return Neustart == "immer" || Neustart == "moeglich"; } }
}

public static class StartUebersicht
{
    public static bool Noetig(List<StartPunkt> punkte, bool ohneWiederherstellung)
    {
        if (ohneWiederherstellung) return true;
        if (punkte == null) return false;
        foreach (StartPunkt p in punkte) if (p.IstEingriff || p.BrauchtNeustart) return true;
        return false;
    }

    // Text des Dialogs; wp: je Modul mit Wiederherstellungspunkt-Haken "Modul|1" oder "Modul|0"
    public static string Text(List<string> module, string dauer, List<StartPunkt> punkte, List<string> wp, List<string> zusatz)
    {
        StringBuilder t = new StringBuilder();
        t.AppendLine("Ablauf: " + String.Join("  →  ", (module ?? new List<string>()).ToArray()) + (String.IsNullOrEmpty(dauer) ? "" : ", " + dauer));
        List<StartPunkt> ein = (punkte ?? new List<StartPunkt>()).FindAll(delegate(StartPunkt p) { return p.IstEingriff; });
        List<StartPunkt> neu = (punkte ?? new List<StartPunkt>()).FindAll(delegate(StartPunkt p) { return p.BrauchtNeustart; });
        if (ein.Count > 0)
        {
            t.AppendLine().AppendLine(ein.Count + (ein.Count == 1 ? " Eingriff" : " Eingriffe") + " ohne automatisches Rückgängig:");
            for (int i = 0; i < ein.Count && i < 12; i++) t.AppendLine("·  " + ein[i].Titel + " (" + ein[i].Modul + ")");
            if (ein.Count > 12) t.AppendLine("·  und " + (ein.Count - 12) + " weitere");
        }
        if (neu.Count > 0)
        {
            t.AppendLine().AppendLine("Neustart nötig oder möglich:");
            for (int i = 0; i < neu.Count && i < 8; i++) t.AppendLine("·  " + neu[i].Titel + (neu[i].Neustart == "moeglich" ? " (kann nötig sein)" : ""));
            if (neu.Count > 8) t.AppendLine("·  und " + (neu.Count - 8) + " weitere");
        }
        if (wp != null && wp.Count > 0)
        {
            t.AppendLine();
            foreach (string w in wp)
            {
                string[] x = w.Split('|');
                if (x.Length < 2) continue;
                t.AppendLine(x[0] + ": " + (x[1] == "1" ? "Vorher wird ein Wiederherstellungspunkt angelegt." : "Es wird KEIN Wiederherstellungspunkt angelegt."));
            }
        }
        if (zusatz != null) foreach (string z in zusatz) if (!String.IsNullOrEmpty(z)) t.AppendLine().AppendLine(z);
        return t.ToString().TrimEnd();
    }
}

