// HTML-Bericht eines Laufs auf Knopfdruck (ab v4.24, Seite Ergebnisse, Weitergeben): eine Datei ohne Verweise nach außen,
// aufgebaut aus dem, was LaufBericht gelesen hat. Bis v4.23 schrieb jeder Lauf einen HTML-Bericht von rund einem Megabyte.
// Alle Werte aus dem Lauf laufen durch H(...), auch die in Attributen und im SVG (Vorgabe 12).
public static class BerichtHtml
{
    static readonly CultureInfo Inv = CultureInfo.InvariantCulture;
    static string H(string s) { return System.Net.WebUtility.HtmlEncode(s ?? ""); }

    const string Stil = @"
:root{--bg:#f4f6f9;--karte:#fff;--text:#1b2230;--leise:#5b6577;--linie:#dde2ea;--akzent:#2f6fdb;--krit:#b3261e;--warn:#8a5300;--info:#2f5f9e;--k1:#2f6fdb;--k2:#c2561a;--k3:#0a8a72}
@media(prefers-color-scheme:dark){:root{--bg:#12161e;--karte:#1b212c;--text:#e6eaf2;--leise:#9aa5b8;--linie:#313a49;--akzent:#7fb0ff;--krit:#ff9a92;--warn:#f0b860;--info:#9cc3ff;--k1:#7fb0ff;--k2:#f29a63;--k3:#58cdb4}}
*{box-sizing:border-box}body{margin:0;background:var(--bg);color:var(--text);font:15px/1.5 'Segoe UI',system-ui,sans-serif}main{max-width:1080px;margin:0 auto;padding:28px 20px 60px}
h1{font-size:26px;margin:0}h2{font-size:18px;margin:0 0 12px}h3{font-size:14px;margin:18px 0 6px}.leise{color:var(--leise)}section,details{background:var(--karte);border:1px solid var(--linie);border-radius:10px;padding:18px 20px;margin-top:16px}
summary{cursor:pointer;font-weight:600}details[open]>summary{margin-bottom:8px}.zahlen{display:flex;flex-wrap:wrap;gap:12px;margin-top:16px}.zahl{background:var(--karte);border:1px solid var(--linie);border-radius:10px;padding:12px 18px;min-width:130px}.zahl b{display:block;font-size:22px}
.befund{border-top:1px solid var(--linie);padding:10px 0}.befund:first-of-type{border-top:0}.stufe{font-weight:600}.KRITISCH{color:var(--krit)}.WARNUNG{color:var(--warn)}.INFO{color:var(--info)}
.breit{overflow-x:auto}table{border-collapse:collapse;width:100%;font-size:13.5px}th,td{text-align:left;padding:5px 12px 5px 0;border-bottom:1px solid var(--linie);vertical-align:top}th{color:var(--leise);font-weight:600}td.z,th.z{text-align:right;font-variant-numeric:tabular-nums;white-space:nowrap}
dl{display:grid;grid-template-columns:minmax(140px,240px) 1fr;gap:4px 18px;margin:0}dt{color:var(--leise)}dd{margin:0;overflow-wrap:anywhere}p.text{margin:6px 0;white-space:pre-wrap;overflow-wrap:anywhere}svg{width:100%;height:auto;display:block}.legende span{margin-right:18px}.legende i{display:inline-block;width:14px;height:3px;vertical-align:middle;margin-right:6px}
@media(max-width:640px){dl{grid-template-columns:1fr}dd{margin-bottom:6px}}@media print{body{background:#fff}section,details{break-inside:avoid-page;border:0;padding:0}}";

    public static string Erzeuge(LaufBericht b, string name)
    {
        StringBuilder s = new StringBuilder();
        s.Append("<!DOCTYPE html>\n<html lang=\"de\"><head><meta charset=\"utf-8\"><meta name=\"viewport\" content=\"width=device-width,initial-scale=1\"><title>").Append(H("Leos Minibench: " + name + ", " + b.Start)).Append("</title><style>").Append(Stil).Append("</style></head><body><main>");
        s.Append("<h1>").Append(H(name)).Append("</h1><div class=\"leise\">").Append(H("Prüfung vom " + b.Start + (b.Ende.Length > 0 ? " bis " + b.Ende + " Uhr" : "") + (b.Module.Length > 0 ? ", " + b.Module : "") + (b.Version.Length > 0 ? ", Leos Minibench " + b.Version : ""))).Append("</div>");
        s.Append("<div class=\"zahlen\">");
        if (b.NK >= 0) { Zahl(s, b.NK.ToString(Inv), "kritisch"); Zahl(s, b.NW.ToString(Inv), b.NW == 1 ? "Warnung" : "Warnungen"); Zahl(s, b.NI.ToString(Inv), b.NI == 1 ? "Hinweis" : "Hinweise"); }
        foreach (string g in new string[] { "CPU", "GPU", "RAM", "Laufwerke" }) { double p; if (b.Gruppen.TryGetValue(g, out p)) Zahl(s, Mal.Zahl(p, 0) + " %", (g == "CPU" ? "Prozessor" : g == "GPU" ? "Grafik" : g == "RAM" ? "Arbeitsspeicher" : g) + " zur Referenz"); }
        s.Append("</div>");
        Befunde(s, b); Leistung(s, b); Kurven(s, b.VerlaufLasttest, "Lasttest"); Kurven(s, b.VerlaufBenchmark, "Benchmark");
        if (b.Steckbrief.Count > 0) { s.Append("<section><h2>Gerät und Messung</h2>"); Felder(s, b.Steckbrief); s.Append("</section>"); }
        if (b.Tests.Count > 0) { s.Append("<details><summary>Einzeltests (").Append(b.Tests.Count).Append(")</summary>"); Tabelle(s, new string[] { "Test", "Ergebnis", "Details" }, b.Tests); s.Append("</details>"); }
        foreach (BerichtAbschnitt a in b.Abschnitte) Abschnitt(s, a);
        // beim Drucken alle Abschnitte aufklappen
        s.Append("<script>addEventListener('beforeprint',function(){document.querySelectorAll('details').forEach(function(d){d.open=true})})</script></main></body></html>");
        return s.ToString();
    }

    static void Zahl(StringBuilder s, string wert, string text) { s.Append("<div class=\"zahl\"><b>").Append(H(wert)).Append("</b><span class=\"leise\">").Append(H(text)).Append("</span></div>"); }

    static void Befunde(StringBuilder s, LaufBericht b)
    {
        s.Append("<section><h2>Befunde</h2>"); if (b.Befunde.Count == 0) s.Append("<p>Keine Auffälligkeiten gefunden.</p>");
        foreach (string stufe in new string[] { "KRITISCH", "WARNUNG", "INFO" })
        {
            // Haben mehrere Befunde hintereinander denselben Rat, steht er einmal unter dem letzten
            List<string[]> alle = b.Befunde.FindAll(delegate(string[] x) { return x[0] == stufe; });
            for (int n = 0; n < alle.Count; n++)
            {
                string[] f = alle[n]; BefundInfo i = BefundHilfe.Erklaere(f[0], f[1], f[2]); string rat = String.Join("\n", i.Schritte), folge = "";
                if (n + 1 < alle.Count) folge = String.Join("\n", BefundHilfe.Erklaere(alle[n + 1][0], alle[n + 1][1], alle[n + 1][2]).Schritte);
                s.Append("<div class=\"befund\"><span class=\"stufe ").Append(stufe).Append("\">").Append(H(i.StufeWort)).Append("</span> <b>").Append(H(f[1])).Append("</b><p class=\"text\">").Append(H(f[2])).Append("</p>");
                if (rat.Length > 0 && rat != folge) s.Append("<p class=\"text leise\">").Append(H(rat)).Append("</p>");
                s.Append("</div>");
            }
        }
        s.Append("</section>");
    }

    static void Leistung(StringBuilder s, LaufBericht b)
    {
        if (b.Messwerte.Count == 0) return;
        s.Append("<section><h2>Messwerte</h2>"); if (b.RefName.Length > 0) s.Append("<p class=\"leise\">").Append(H("100 % = " + b.RefName)).Append("</p>");
        s.Append("<div class=\"breit\"><table><tr><th>Bereich</th><th>Messung</th><th class=\"z\">Wert</th><th class=\"z\">Referenz</th><th>Hinweis</th></tr>");
        foreach (BerichtMesswert m in b.Messwerte)
            s.Append("<tr><td>").Append(H(m.Gruppe)).Append("</td><td>").Append(H(m.Messung)).Append("</td><td class=\"z\">").Append(H(Mal.Zahl(m.Wert, m.Wert < 100 ? 1 : 0) + " " + m.Einheit)).Append("</td><td class=\"z\">").Append(double.IsNaN(m.ReferenzLauf) ? "" : H(Mal.Zahl(m.ReferenzLauf, 0) + " %")).Append("</td><td>").Append(H(m.Hinweis)).Append("</td></tr>");
        s.Append("</table></div></section>");
    }

    // Temperatur, Leistung und Takt über die Zeit; Reihen ohne Messwert entfallen
    static void Kurven(StringBuilder s, BerichtVerlauf v, string titel)
    {
        if (v.Anzahl < 3) return; bool auf = false;
        foreach (string[][] g in new string[][][] {
            new string[][] { new string[] { "Temperatur in °C" }, new string[] { "CpuTemp", "Prozessor" }, new string[] { "GpuTemp", "Grafikkarte" }, new string[] { "IGpuTemp", "Prozessorgrafik" } },
            new string[][] { new string[] { "Leistung in Watt" }, new string[] { "CpuW", "Prozessor" }, new string[] { "GpuW", "Grafikkarte" }, new string[] { "IGpuW", "Prozessorgrafik" } },
            new string[][] { new string[] { "Takt in MHz" }, new string[] { "MHz", "Prozessor" }, new string[] { "GpuMHz", "Grafikkarte" }, new string[] { "IGpuMHz", "Prozessorgrafik" } } })
        {
            double max = double.NaN; for (int i = 1; i < g.Length; i++) { double m = v.Max(g[i][0]); if (!double.IsNaN(m) && (double.IsNaN(max) || m > max)) max = m; } if (double.IsNaN(max) || max <= 0) continue;
            if (!auf) { s.Append("<section><h2>").Append(H("Verlauf: " + titel)).Append("</h2>"); auf = true; }
            double stufe = Math.Pow(10, Math.Floor(Math.Log10(max))), oben = Math.Ceiling(max * 1.02 / (stufe / 2)) * stufe / 2, t0 = v.T[0], dt = Math.Max(1, v.T[v.Anzahl - 1] - t0); const int B = 1000, HO = 200, L = 52;
            s.Append("<h3>").Append(H(g[0][0])).Append("</h3><svg viewBox=\"0 0 ").Append(B).Append(' ').Append(HO + 26).Append("\" role=\"img\" aria-label=\"").Append(H(g[0][0] + ", " + titel)).Append("\">");
            for (int i = 0; i <= 2; i++) { int y = 6 + (HO - 6) * i / 2; s.Append("<line x1=\"").Append(L).Append("\" x2=\"").Append(B).Append("\" y1=\"").Append(y).Append("\" y2=\"").Append(y).Append("\" stroke=\"var(--linie)\"/><text x=\"").Append(L - 8).Append("\" y=\"").Append(y + 4).Append("\" text-anchor=\"end\" font-size=\"13\" fill=\"var(--leise)\">").Append(H(Mal.Zahl(oben * (2 - i) / 2, oben < 10 ? 1 : 0))).Append("</text>"); }
            s.Append("<text x=\"").Append(L).Append("\" y=\"").Append(HO + 20).Append("\" font-size=\"13\" fill=\"var(--leise)\">0 s</text><text x=\"").Append(B).Append("\" y=\"").Append(HO + 20).Append("\" text-anchor=\"end\" font-size=\"13\" fill=\"var(--leise)\">").Append(H(Mal.Zahl(dt, 0) + " s")).Append("</text>");
            StringBuilder leg = new StringBuilder();
            for (int i = 1; i < g.Length; i++)
            {
                if (!v.Hat(g[i][0])) continue; List<double> r = v.Reihe(g[i][0]); StringBuilder p = new StringBuilder(); bool neu = true;
                for (int k = 0; k < r.Count; k++) { if (double.IsNaN(r[k])) { neu = true; continue; } p.Append(neu ? 'M' : 'L').Append((L + (v.T[k] - t0) / dt * (B - L)).ToString("0.#", Inv)).Append(' ').Append((HO - r[k] / oben * (HO - 6)).ToString("0.#", Inv)); neu = false; }
                s.Append("<path d=\"").Append(p).Append("\" fill=\"none\" stroke=\"var(--k").Append(i).Append(")\" stroke-width=\"2.2\" stroke-linejoin=\"round\"/>"); leg.Append("<span><i style=\"background:var(--k").Append(i).Append(")\"></i>").Append(H(g[i][1] + ", höchstens " + Mal.Zahl(v.Max(g[i][0]), 0))).Append("</span>");
            }
            s.Append("</svg><div class=\"legende leise\">").Append(leg).Append("</div>");
        }
        if (auf) s.Append("</section>");
    }

    static void Abschnitt(StringBuilder s, BerichtAbschnitt a)
    {
        if (a.Bloecke.Count == 0) return;
        s.Append("<details><summary>").Append(H(a.Titel)).Append("</summary>");
        foreach (BerichtBlock b in a.Bloecke)
        {
            if (b.Titel.Length > 0) s.Append("<h3>").Append(H(b.Titel)).Append("</h3>");
            if (b.IstTabelle) Tabelle(s, b.Kopf, b.Zeilen); else if (b.Zeilen.Count > 0) Felder(s, b.Zeilen);
            if (b.Text.Count > 0) s.Append("<p class=\"text\">").Append(H(String.Join("\n", b.Text.ToArray()))).Append("</p>");
        }
        s.Append("</details>");
    }
    static void Felder(StringBuilder s, List<string[]> z) { s.Append("<dl>"); foreach (string[] f in z) s.Append("<dt>").Append(H(f[0])).Append("</dt><dd>").Append(H(f.Length > 1 ? f[1] : "")).Append("</dd>"); s.Append("</dl>"); }
    static void Tabelle(StringBuilder s, string[] kopf, List<string[]> z)
    {
        s.Append("<div class=\"breit\"><table><tr>"); foreach (string k in kopf) s.Append("<th>").Append(H(k)).Append("</th>"); s.Append("</tr>");
        foreach (string[] f in z) { s.Append("<tr>"); foreach (string c in f) s.Append("<td>").Append(H(c)).Append("</td>"); s.Append("</tr>"); }
        s.Append("</table></div>");
    }
}
