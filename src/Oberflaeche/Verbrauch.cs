// Geschätzter Stromverbrauch eines Laufs für Ergebnis und Vergleich (ab v4.20).
//
// Gemessen werden nur Prozessor und Grafikkarte; Mainboard, Arbeitsspeicher, Laufwerke, Lüfter und der Verlust im Netzteil
// sind Zuschläge. Das Modell steht in Kern\Berichtshilfen.ps1 (Get-EstimatedSystemPower, Get-PsuEfficiency); hier steht es
// noch einmal, weil sich Netzteil und Laufzeiten in der Oberfläche ändern lassen und Läufe vor v3.63 keine Schätzung tragen.
// Sensoren.Tests.ps1 vergleicht beide Fassungen. Eine Stufe ohne eigenen Messwert bleibt leer (Vorgabe 11): Bis v4.10
// speicherte der Lauf im Leerlauf eine angenommene Leistung der Grafikkarte, solche Werte erscheinen nicht.

public class VerbrauchStufe
{
    public bool Da;                                             // Verbrauch liegt vor
    public string Grund = "";                                   // warum er fehlt
    public double DC, AC, Eta = double.NaN, Last = double.NaN;  // intern, an der Steckdose, Wirkungsgrad und Auslastung des Netzteils in Prozent
    public double Cpu, Gpu, Ram, Board, Disk, Fan, Vrm;
    public double Rest { get { return Board + Fan + Vrm; } }
}

public class Verbrauch
{
    public bool Notebook, Gespeichert, Eingegeben, OhneGrafik;  // OhneGrafik: Grafikkarte vorhanden, ihre Leistung aber nicht lesbar
    public int Watt; public string Klasse = "80 PLUS Bronze";   // Netzteil, mit dem der Lauf gerechnet hat
    public VerbrauchStufe Leer = new VerbrauchStufe(), Voll = new VerbrauchStufe();
    public double EffCpu = double.NaN, EffGpu = double.NaN, EffSystem = double.NaN;
    public bool Da { get { return Leer.Da || Voll.Da; } }

    public static readonly string[] Klassen = new string[] { "Unbekannt", "80 PLUS White", "80 PLUS Bronze", "80 PLUS Silver", "80 PLUS Gold", "80 PLUS Platinum", "80 PLUS Titanium" };
    // Wirkungsgrad bei 5, 10, 20, 50 und 100 % Auslastung
    static readonly double[][] kurven = new double[][] {
        new double[] { 78, 82, 86, 88, 85 }, new double[] { 76, 80, 84, 86, 83 }, new double[] { 79, 83, 86.5, 88.5, 85.5 }, new double[] { 81, 85, 88.5, 90.5, 88 },
        new double[] { 83.5, 87.5, 90.5, 92.5, 90 }, new double[] { 85.5, 89.5, 92.5, 94, 91.5 }, new double[] { 88, 91.5, 94.5, 96, 93.5 } };
    static readonly double[] stellen = new double[] { 5, 10, 20, 50, 100 };

    // Klasse in der Schreibweise der Liste ("Gold" -> "80 PLUS Gold"); unbekannte Angaben gelten als Bronze wie im Bericht
    public static int KlasseIndex(string k)
    {
        for (int i = 0; i < Klassen.Length; i++) if (!String.IsNullOrEmpty(k) && (Klassen[i].Equals(k.Trim(), StringComparison.OrdinalIgnoreCase) || Klassen[i].EndsWith(" " + k.Trim(), StringComparison.OrdinalIgnoreCase))) return i;
        return 2;
    }

    // Wirkungsgrad in Prozent; ohne Nennleistung (watt = 0) ein fester Punkt der Kurve: 10 % Auslastung im Leerlauf, sonst 50 %
    public static double Wirkungsgrad(double dc, int watt, string klasse, bool leerlauf, out double last)
    {
        double[] p = kurven[KlasseIndex(klasse)]; last = double.NaN;
        if (watt <= 0) return p[leerlauf ? 1 : 3];
        double x = dc / watt * 100; last = Math.Round(x, 1);
        if (x < 5) return Math.Round(Math.Max(70, 70 + x * (p[0] - 70) / 5), 1);
        for (int i = 0; i < 4; i++) if (x <= stellen[i + 1]) return Math.Round(p[i] + (x - stellen[i]) * (p[i + 1] - p[i]) / (stellen[i + 1] - stellen[i]), 1);
        return Math.Round(Math.Max(p[4] - 2, p[4] - (x - 100) * 0.1), 1);
    }

    // Dieselbe Stufe mit einem anderen Netzteil; Notebooks rechnen fest mit 90 %
    public VerbrauchStufe Mit(VerbrauchStufe s, int watt, string klasse)
    {
        if (!s.Da || Notebook) return s;
        VerbrauchStufe n = (VerbrauchStufe)Kopie(s); n.Eta = Wirkungsgrad(s.DC, watt, klasse, Object.ReferenceEquals(s, Leer), out n.Last); n.AC = Math.Round(s.DC / (n.Eta / 100)); return n;
    }
    static VerbrauchStufe Kopie(VerbrauchStufe s) { VerbrauchStufe n = new VerbrauchStufe(); n.Da = s.Da; n.Grund = s.Grund; n.DC = s.DC; n.AC = s.AC; n.Eta = s.Eta; n.Last = s.Last; n.Cpu = s.Cpu; n.Gpu = s.Gpu; n.Ram = s.Ram; n.Board = s.Board; n.Disk = s.Disk; n.Fan = s.Fan; n.Vrm = s.Vrm; return n; }

    // Kilowattstunden im Jahr aus Stunden je Tag
    public static double KwhImJahr(double wattLeer, double stundenLeer, double wattVoll, double stundenVoll) { return (wattLeer * stundenLeer + wattVoll * stundenVoll) * 365 / 1000; }

    // Erster Messwert größer 0 unter mehreren Feldern, sonst NaN
    static double Erster(DbEntry e, params string[] felder) { foreach (string f in felder) { double v = e.FeldZahl(f); if (v > 0) return v; } return double.NaN; }
    static double Null(double v) { return double.IsNaN(v) ? 0 : v; }

    // Eigenständige Grafikkarte: Name ohne "Graphics" am Ende (so heißen die Prozessorgrafiken von AMD und Intel)
    public static bool IstGrafikkarte(string gpu)
    {
        string s = (gpu ?? "").Trim(); if (s.Length == 0 || System.Text.RegularExpressions.Regex.IsMatch(s, @"(?i)Graphics(\s*\d*)?$|\b\d{3}M\b|Basic Display|Adreno|Hyper-V|VMware|VirtualBox")) return false;
        return System.Text.RegularExpressions.Regex.IsMatch(s, @"(?i)NVIDIA|GeForce|Quadro|Tesla|\bRTX\b|\bGTX\b|Radeon|FirePro|\bArc\b");
    }

    public static Verbrauch Aus(DbEntry e)
    {
        Verbrauch v = new Verbrauch(); if (e == null) return v;
        double cpuLeer = Erster(e, "Sensoren.Leerlauf.CpuW"), gpuLeer = Erster(e, "Sensoren.Leerlauf.GpuW"), cpuVoll = Erster(e, "Sensoren.Last.CpuWMax", "Sensoren.Benchmark.CpuWMax"), gpuVoll = Erster(e, "Sensoren.Last.GpuWMax", "Sensoren.Benchmark.GpuWMax");
        string gpu = e.FeldText("Hardware.GPUGemessen"); if (gpu.Length == 0) gpu = e.Gpu; bool karte = IstGrafikkarte(gpu) || IstGrafikkarte(e.Gpu);
        v.Gespeichert = e.Feld("Sensoren.Verbrauch") != null;
        System.Collections.ICollection akku = e.Feld("Akku") as System.Collections.ICollection;
        v.Notebook = v.Gespeichert ? e.FeldText("Sensoren.Verbrauch.IsNotebook") == "True" : akku != null && akku.Count > 0;
        v.Eingegeben = e.FeldText("Sensoren.Verbrauch.PsuEingegeben") == "True"; double w = e.FeldZahl("Sensoren.Verbrauch.PsuWattage"); if (w > 0 && v.Eingegeben) v.Watt = (int)w;
        string k = e.FeldText("Sensoren.Verbrauch.PsuRating"); if (k.Length > 0) v.Klasse = Klassen[KlasseIndex(k)];
        v.OhneGrafik = karte && double.IsNaN(gpuVoll);
        if (v.Gespeichert) { Lies(e, "Leerlauf", v.Leer); Lies(e, "Volllast", v.Voll); }
        else { int riegel = Riegel(e.Ram); if (cpuLeer > 0) v.Schaetze(e, v.Leer, cpuLeer, Null(gpuLeer), gpu, riegel, true); if (cpuVoll > 0) v.Schaetze(e, v.Voll, cpuVoll, Null(gpuVoll), gpu, riegel, false); }
        // Nur mit eigenen Messwerten: Leerlauf braucht Prozessor und, falls vorhanden, Grafikkarte
        if (double.IsNaN(cpuLeer)) Fehlt(v.Leer, "Die Leistung des Prozessors im Leerlauf wurde nicht gemessen."); else if (karte && double.IsNaN(gpuLeer)) Fehlt(v.Leer, "Die Leistung der Grafikkarte im Leerlauf wurde nicht gemessen.");
        if (double.IsNaN(cpuVoll)) Fehlt(v.Voll, "Die Leistung des Prozessors unter Last wurde nicht gemessen."); else if (!v.Voll.Da) Fehlt(v.Voll, "Zu dieser Prüfung ist kein Verbrauch unter Last gespeichert.");
        if (!v.Leer.Da && v.Leer.Grund.Length == 0) Fehlt(v.Leer, "Zu dieser Prüfung ist kein Verbrauch im Leerlauf gespeichert.");
        double mt = e.Get("CPU|MT"), fps = e.Get("GPU|REND"), s;
        if (mt > 0 && cpuVoll > 0) { s = e.FeldZahl("Sensoren.Verbrauch.Effizienz.CpuMT_PerWatt"); v.EffCpu = s > 0 ? s : Math.Round(mt / cpuVoll, 1); }
        // Bis v3.6x stand hier ein Wert in Punkten je Watt (über 10); er passt nicht zu Bildern je Watt
        if (fps > 0 && gpuVoll > 0) { s = e.FeldZahl("Sensoren.Verbrauch.Effizienz.Gpu_PerWatt"); v.EffGpu = s > 0 && s <= 10 ? s : Math.Round(fps / gpuVoll, 2); }
        if (e.OverallScore > 0 && cpuVoll > 0) { s = e.FeldZahl("Sensoren.Verbrauch.Effizienz.System_PerWatt"); if (s > 0) v.EffSystem = s; }
        return v;
    }
    static void Fehlt(VerbrauchStufe s, string grund) { s.Da = false; s.Grund = grund; }
    static int Riegel(string ram) { System.Text.RegularExpressions.Match m = System.Text.RegularExpressions.Regex.Match(ram ?? "", @"(\d+)x"); return m.Success ? Math.Max(1, int.Parse(m.Groups[1].Value, CultureInfo.InvariantCulture)) : 2; }

    static void Lies(DbEntry e, string stufe, VerbrauchStufe s)
    {
        string p = "Sensoren.Verbrauch." + stufe + "."; double dc = e.FeldZahl(p + "P_DC"), ac = e.FeldZahl(p + "P_AC"); if (!(dc > 0) || !(ac > 0)) return;
        s.Da = true; s.DC = dc; s.AC = ac; s.Eta = e.FeldZahl(p + "WirkungsgradProzent"); s.Last = e.FeldZahl(p + "LoadPercent");
        s.Cpu = Null(e.FeldZahl(p + "CpuW")); s.Gpu = Null(e.FeldZahl(p + "GpuW")); s.Ram = Null(e.FeldZahl(p + "RamW")); s.Board = Null(e.FeldZahl(p + "BoardW")); s.Disk = Null(e.FeldZahl(p + "DiskW")); s.Fan = Null(e.FeldZahl(p + "FanW")); s.Vrm = Null(e.FeldZahl(p + "VrmW"));
    }

    // Läufe ohne gespeicherte Schätzung: dieselben Zuschläge wie Get-EstimatedSystemPower
    void Schaetze(DbEntry e, VerbrauchStufe s, double cpu, double gpu, string gpuName, int riegel, bool leer)
    {
        if (System.Text.RegularExpressions.Regex.IsMatch(gpuName ?? "", "(?i)AMD|Radeon") && IstGrafikkarte(gpuName) && gpu > 0) gpu = gpu < 30 ? gpu + 4 : Math.Round(gpu * 1.15, 1);
        s.Cpu = Math.Round(cpu, 1); s.Gpu = Math.Round(gpu, 1); s.Vrm = Math.Round(cpu * (leer ? 0.05 : 0.10), 1);
        if (Notebook) { s.Board = leer ? 7 : 9; s.Ram = leer ? 2.5 : 4.5; }
        else
        {
            int nvme = 0, sata = 0, hdd = 0; System.Collections.IEnumerable l = e.Feld("Laufwerke") as System.Collections.IEnumerable;
            if (l != null && !(l is string)) foreach (object o in l) { Dictionary<string, object> d = o as Dictionary<string, object>; object n; string t = ""; if (d != null) foreach (string f in new string[] { "Klasse", "Laufwerk" }) if (d.TryGetValue(f, out n)) t += " " + n; if (System.Text.RegularExpressions.Regex.IsMatch(t, "(?i)NVMe")) nvme++; else if (System.Text.RegularExpressions.Regex.IsMatch(t, @"(?i)HDD|Festplatte|ST\d{3,}|WD\d{3,}")) hdd++; else sata++; }
            if (nvme + sata + hdd == 0) nvme = 1;
            s.Board = leer ? 10 : 14; s.Ram = riegel * (leer ? 1.5 : 4); s.Disk = Math.Round(nvme * (leer ? 1.8 : 5.5) + sata * (leer ? 0.8 : 2.5) + hdd * (leer ? 4.5 : 7.5), 1); s.Fan = 3 * (leer ? 0.6 : 1.5);
        }
        s.DC = Math.Round(s.Cpu + s.Gpu + s.Vrm + s.Board + s.Ram + s.Disk + s.Fan, 1); s.Da = true;
        if (Notebook) { s.Eta = 90; s.AC = Math.Round(s.DC / 0.9, 1); } else { s.Eta = Wirkungsgrad(s.DC, Watt, Klasse, leer, out s.Last); s.AC = Math.Round(s.DC / (s.Eta / 100)); }
    }
}
