// Ergebnisseite: Referenz wählen und festlegen (Teilklasse DiagGui, ab v4.21)
public partial class DiagGui
{
    // Eine Wahl für das ganze Programm: Ergebnisseite, Datenbank und Kasten auf der Seite Benchmark rechnen damit, und die
    // nächste Messung vergleicht mit derselben Referenz. REF_LAUF zeigt jeden Lauf mit der Referenz, mit der er gemessen
    // wurde (gespeicherte Prozentwerte, wie im HTML-Bericht). Sonst Kennwort der Referenzart oder Pfad eines Laufs.
    internal const string REF_LAUF = "", REF_GESPEICHERT = "*gespeichert", REF_MEDIAN = "*median", REF_NOTEBOOK = "*median:notebook", REF_DESKTOP = "*median:desktop";
    static readonly string[][] refMediane = new string[][] { new string[] { REF_MEDIAN, "Referenz_Median.json", "Median aller Systeme" }, new string[] { REF_NOTEBOOK, "Referenz_Notebook.json", "Median der Notebooks" }, new string[] { REF_DESKTOP, "Referenz_Desktop.json", "Median der Desktop-PCs" } };
    internal string refWahl = REF_LAUF;
    internal Button btnErgRef;
    // gelesene Referenzdateien, gültig bis sich die Datei ändert
    Dictionary<string, KeyValuePair<DateTime, Referenz>> refGelesen = new Dictionary<string, KeyValuePair<DateTime, Referenz>>(StringComparer.OrdinalIgnoreCase);

    void LadeReferenzwahl() { refWahl = Convert.ToString(LiesEinstellung(SettingsFile, "Referenz"), CultureInfo.InvariantCulture) ?? REF_LAUF; }

    Referenz LadeReferenz(string datei)
    {
        if (dataDir.Length == 0) return null; string f = System.IO.Path.Combine(dataDir, datei);
        try
        {
            if (!File.Exists(f)) return null; DateTime t = File.GetLastWriteTimeUtc(f); KeyValuePair<DateTime, Referenz> k;
            if (!refGelesen.TryGetValue(f, out k) || k.Key != t) refGelesen[f] = k = new KeyValuePair<DateTime, Referenz>(t, Referenz.Lade(f));
            return k.Value;
        }
        catch { return null; }
    }

    // Die eigene Referenz (Referenz.json); ein Median, den Versionen bis v4.05 dort ablegten, zählt nicht
    internal Referenz EigeneReferenz() { Referenz r = LadeReferenz("Referenz.json"); return r == null || r.IstMedian ? null : r; }

    // Gespeicherte Referenz in der Reihenfolge von Get-SavedReference: eigene, Median der Geräteklasse, der andere, alte Ablage
    Referenz GespeicherteReferenz(bool notebook)
    {
        Referenz r = EigeneReferenz(); if (r != null) return r;
        foreach (string f in new string[] { notebook ? "Referenz_Notebook.json" : "Referenz_Desktop.json", notebook ? "Referenz_Desktop.json" : "Referenz_Notebook.json", "PC-Diagnose-Referenz.json" }) { r = LadeReferenz(f); if (r != null) return r; }
        return null;
    }

    static bool IstNotebook(DbEntry e) { System.Collections.ICollection a = e != null ? e.Feld("Akku") as System.Collections.ICollection : null; return a != null && a.Count > 0; }

    // Gewählte Referenz für diesen Lauf; null = es gilt die Referenz des Laufs, auch wenn die gewählte nicht mehr da ist
    internal Referenz ReferenzFuer(DbEntry e)
    {
        if (refWahl.Length == 0 || e == null) return null;
        if (refWahl == REF_GESPEICHERT) return GespeicherteReferenz(IstNotebook(e));
        foreach (string[] m in refMediane) if (m[0] == refWahl) return LadeReferenz(m[1]);
        foreach (DbEntry x in db) if (String.Equals(x.Path, refWahl, StringComparison.OrdinalIgnoreCase)) return Referenz.Aus(x);
        return null;
    }

    // Prozent je Gruppe für einen Datenbankeintrag gegen die gewählte Referenz, ohne sie wie mit dem Lauf gespeichert
    internal Dictionary<string, double> GruppenGegen(DbEntry e, out string name)
    {
        Referenz r = ReferenzFuer(e); if (r != null) { Dictionary<string, double> g = r.Gruppen(e); if (g.Count > 0) { name = r.Name; return g; } }
        name = e.RefName; return e.GruppenPct;
    }

    // Rechnet das gezeigte Ergebnis auf die gewählte Referenz um; die Werte des Laufs bleiben für den Weg zurück erhalten
    void WendeReferenzAn(ErgebnisDaten d)
    {
        if (d.PctLauf == null) { d.PctLauf = new Dictionary<string, double>(d.Pct); d.RefLauf = d.RefName; }
        Referenz r = ReferenzFuer(d.Eintrag); Dictionary<string, double> g = r != null ? r.Gruppen(d.Eintrag) : null; if (g != null && g.Count == 0) r = null;      // Lauf ohne Benchmark
        d.Ref = r; d.Pct = new Dictionary<string, double>(r != null ? g : d.PctLauf); d.HatVergleich = d.Pct.Count > 0; d.RefName = r != null ? r.Name : d.RefLauf;
        foreach (BerichtMesswert m in d.Bericht.Messwerte) m.Referenz = r != null ? r.Prozent(MessKey(d.Eintrag, m), m.Wert) : m.ReferenzLauf;
    }

    // Schlüssel eines Messwerts im Datenbankeintrag und in der Referenz; leer, wenn er nicht verglichen wird (zweite
    // Grafikeinheit, andere Auflösung im Rendertest: Dann trägt der Eintrag den Wert nicht)
    internal static string MessKey(DbEntry e, BerichtMesswert m)
    {
        if (e == null) return ""; string k = "";
        if (m.Gruppe == "Laufwerke")
        {
            string kl; if (!e.LaufwerkKlassen().TryGetValue(m.Laufwerk, out kl)) return ""; kl = Referenz.LaufwerkKlasse(kl); if (kl.Length == 0) return "";
            foreach (string[] a in diskArten) if (a[0] == m.Art) k = "DISK|" + kl + "|" + a[1];
        }
        else { string n = m.Messung.Replace(" (Grafikkarte)", ""); foreach (string[] s in messSchluessel) if (s[0] == m.Gruppe && s[1] == n) k = s[2]; }
        return k.Length > 0 && e.Get(k) > 0 ? k : "";
    }

    // Neue Wahl: gilt sofort für alle gezeigten Läufe und als Vorgabe für die nächste Messung
    internal void SetzeReferenz(string wahl)
    {
        refWahl = wahl ?? REF_LAUF; SchreibeEinstellung(SettingsFile, "Referenz", refWahl);
        if (cmbRef != null && refWahl.Length > 0) { int i = RefIndex(refWahl); if (i >= 0 && i < cmbRef.Items.Count && cmbRef.SelectedIndex != i) cmbRef.SelectedIndex = i; }
        ZeigeReferenzNeu();
    }

    // Stelle einer Wahl in der Liste der Seite Benchmark; -1 = kein Eintrag (Referenz des Laufs, Lauf nicht mehr vorhanden)
    int RefIndex(string wahl)
    {
        if (wahl == REF_GESPEICHERT) return 0; for (int i = 0; i < refMediane.Length; i++) if (refMediane[i][0] == wahl) return i + 1;
        int k = refItems.FindIndex(delegate(DbEntry x) { return String.Equals(x.Path, wahl, StringComparison.OrdinalIgnoreCase); }); return k >= 0 ? k + 4 : -1;
    }
    string RefWahlAusListe() { int i = cmbRef.SelectedIndex; return i <= 0 ? REF_GESPEICHERT : i <= 3 ? refMediane[i - 1][0] : i - 4 < refItems.Count ? refItems[i - 4].Path : REF_GESPEICHERT; }

    void ZeigeReferenzNeu()
    {
        ergVeraltet = erg != null; if (curPage == ergebnisPage && erg != null) FuelleErgebnis();
        FuelleLetztesErgebnis(); UpdateRefState(); OrdneDbDetail();
    }

    void SetzeReferenzKnopf(bool eng)
    {
        string n = erg != null && erg.HatVergleich ? erg.RefName : ""; int k = n.IndexOf(" (", StringComparison.Ordinal); if (k > 0) n = n.Substring(0, k); if (n.Length > 26) n = n.Substring(0, 25).TrimEnd() + "\u2026";
        string t = eng || n.Length == 0 ? (n.Length == 0 && !eng ? "Referenz wählen" : "Referenz") : "Referenz: " + n; SetText(btnErgRef, t + "  \u25BE");
        Tip(btnErgRef, (erg != null && erg.HatVergleich && erg.RefName.Length > 0 ? "100 % = " + erg.RefName + ". " : "") + "Wählt, womit alle Prozentwerte verglichen werden, oder legt diese Prüfung als eigene Referenz fest. Gilt sofort und auch für die nächste Messung.");
    }

    internal ContextMenu ReferenzMenue()
    {
        ContextMenu m = new ContextMenu(); if (erg == null) return m; DbEntry hier = erg.Eintrag;
        Action<Menu.MenuItemCollection, string, string, bool> wahl = delegate(Menu.MenuItemCollection ziel, string text, string w, bool da) { MenuItem i = new MenuItem(text, delegate { SetzeReferenz(w); }); i.RadioCheck = true; i.Checked = refWahl == w; i.Enabled = da; ziel.Add(i); };
        bool lauf = erg.PctLauf != null && erg.PctLauf.Count > 0;
        wahl(m.MenuItems, lauf ? "Referenz der Messung: " + (erg.RefLauf.Length > 0 ? erg.RefLauf : "Name nicht gespeichert") : "Referenz der Messung: diese Prüfung wurde ohne Vergleich gemessen", REF_LAUF, true);
        Referenz g = GespeicherteReferenz(IstNotebook(hier)), eigen = EigeneReferenz();
        wahl(m.MenuItems, eigen != null ? "Eigene Referenz: " + eigen.Name : g != null ? "Automatisch nach Gerät: " + g.Name : "Eigene Referenz: noch keine festgelegt", REF_GESPEICHERT, g != null);
        foreach (string[] x in refMediane) { Referenz r = LadeReferenz(x[1]); wahl(m.MenuItems, r != null ? r.Name + (r.Datum.Length >= 10 ? ", Stand " + DatumKurz(r.Datum) : "") : x[2] + ": noch nicht berechnet", x[0], r != null); }
        MenuItem andere = new MenuItem("Anderes Gerät"), frueher = new MenuItem("Andere Prüfung dieses Geräts"); string key = hier != null ? hier.GeraetKey : "";
        foreach (DbEntry e in NeuesteJeGeraet()) if (e.HasBench && e.GeraetKey != key && andere.MenuItems.Count < 40) wahl(andere.MenuItems, e.DisplayName + ", " + DbEntry.CleanCpuName(e.Cpu), e.Path, true);
        for (int i = erg.Laeufe.Count - 1; i >= 0 && frueher.MenuItems.Count < 25; i--) { DbEntry e = erg.Laeufe[i]; if (e.HasBench && (hier == null || e.Path != hier.Path)) wahl(frueher.MenuItems, DatumKurz(e.Datum) + (e.OverallScore > 0 ? "   " + e.OverallScore.ToString("N0", Mal.De) + " Punkte" : ""), e.Path, true); }
        foreach (MenuItem u in new MenuItem[] { andere, frueher }) { u.Enabled = u.MenuItems.Count > 0; foreach (MenuItem i in u.MenuItems) if (i.Checked) { u.Checked = true; u.RadioCheck = true; } m.MenuItems.Add(u); }
        m.MenuItems.Add("-");
        MenuItem f = new MenuItem("Diese Prüfung als eigene Referenz festlegen ...", delegate { LegeReferenzFest(hier); }); f.Enabled = hier != null && hier.HasBench; m.MenuItems.Add(f);
        MenuItem a = new MenuItem("Eigene Referenz aufheben ...", delegate { HebeReferenzAuf(); }); a.Enabled = eigen != null; m.MenuItems.Add(a);
        m.MenuItems.Add(new MenuItem("Mediane neu berechnen ...", delegate { AktualisiereMedian(); }));
        return m;
    }
    void ZeigeReferenzMenue() { if (erg != null && !running) ReferenzMenue().Show(btnErgRef, new Point(0, btnErgRef.Height + UI.S(2))); }

    void LegeReferenzFest(DbEntry e)
    {
        if (e == null || !e.HasBench) { UI.Hinweis("Diese Prüfung enthält keine Benchmarkwerte.", "Referenz festlegen", this); return; }
        Referenz alt = EigeneReferenz();
        if (!UI.Ask(String.Format("{0} vom {1} als eigene Referenz (100 %) festlegen?\r\n\r\nAlle Prozentwerte beziehen sich danach auf diese Prüfung, auch bei der nächsten Messung.{2}", e.DisplayName, DatumKurz(e.Datum), alt != null ? "\r\nDie bisherige Referenz " + alt.Name + " kommt ins Archiv des Datenordners." : ""), "Referenz festlegen", this)) return;
        string f = SpeichereReferenz(e); if (f.Length > 0) UI.Hinweis("Die Referenz konnte nicht gespeichert werden: " + f, "Referenz festlegen", this);
    }
    void HebeReferenzAuf()
    {
        Referenz alt = EigeneReferenz(); if (alt == null) return;
        if (!UI.Ask("Eigene Referenz " + alt.Name + " aufheben?\r\n\r\nDie Datei kommt ins Archiv des Datenordners. Danach gilt der Median der Geräteklasse." + (NasEingerichtet() ? "\r\nLiegt sie auch auf dem Netzlaufwerk, holt der nächste Abgleich sie zurück." : ""), "Referenz aufheben", this)) return;
        string f = EntferneReferenz(); if (f.Length > 0) UI.Hinweis("Die Referenz konnte nicht verschoben werden: " + f, "Referenz aufheben", this);
    }
    bool NasEingerichtet() { return dataDir.Length > 0 && File.Exists(System.IO.Path.Combine(dataDir, "Netzwerk.json")); }

    // Speichert den Lauf als Referenz.json und wählt sie; leer = gelungen, sonst der Fehler
    internal string SpeichereReferenz(DbEntry e)
    {
        try
        {
            if (dataDir.Length == 0 || !Directory.Exists(dataDir)) return "Der Datenordner ist nicht verfügbar.";
            string text = File.ReadAllText(e.Path, Encoding.UTF8); ArchiviereReferenz(false); SchreibeDateiSicher(System.IO.Path.Combine(dataDir, "Referenz.json"), text, new UTF8Encoding(false));
        }
        catch (Exception ex) { return ex.Message; }
        refGelesen.Clear(); SetzeReferenz(REF_GESPEICHERT); return "";
    }
    internal string EntferneReferenz() { try { ArchiviereReferenz(true); } catch (Exception ex) { return ex.Message; } refGelesen.Clear(); ZeigeReferenzNeu(); return ""; }

    // Vorgabe 14: Die bisherige Referenz bleibt im Archiv
    void ArchiviereReferenz(bool weg)
    {
        string f = System.IO.Path.Combine(dataDir, "Referenz.json"); if (!File.Exists(f)) return;
        string o = System.IO.Path.Combine(System.IO.Path.Combine(dataDir, "Archiv"), "Referenz"), z = System.IO.Path.Combine(o, "Referenz_" + DateTime.Now.ToString("yyyyMMdd_HHmmss", CultureInfo.InvariantCulture)); Directory.CreateDirectory(o);
        string ziel = z + ".json"; for (int n = 2; File.Exists(ziel); n++) ziel = z + "_" + n + ".json";
        if (weg) File.Move(f, ziel); else File.Copy(f, ziel);
    }

    // Mediane aus der Datenbank neu berechnen (Seite Benchmark und Menü der Ergebnisseite)
    void AktualisiereMedian()
    {
        if (running) return;
        // ab v4.06: Ergebnis aus @@RESULT und den Zeilen des Arbeitsprozesses. Bis v4.05 suchte die Oberfläche eine eigene
        // Statuszeile, die nie gesendet wurde, und meldete immer "Aktualisierung fehlgeschlagen", auch wenn die
        // Dateien geschrieben waren.
        List<string> lines; string res = RunHelperPumped("-MedianAktualisieren", out lines, 180);
        MessageBox.Show(this, MedianErgebnisText(res, lines), "Median-Referenz", MessageBoxButtons.OK, res.Length > 0 && !res.StartsWith("Keine") ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
        refGelesen.Clear(); FillRefLists(); ZeigeReferenzNeu();
    }
}
