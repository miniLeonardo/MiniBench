// Ergebnisseite, Ansicht Energie (Teilklasse DiagGui, ab v4.20): geschätzter Verbrauch, Netzteil, Stromkosten, Effizienz, Akku
public partial class DiagGui
{
    // Bis v4.19 gab es Verbrauch und Stromkosten nur im HTML-Bericht. Netzteil und Laufzeiten stehen in Einstellungen.json;
    // das Netzteil gilt nur für diesen PC, bei einem Lauf eines anderen Geräts bleibt die Eingabe ohne Speichern.
    internal TextBox txtWatt, txtStdLeer, txtStdVoll, txtPreis; internal DarkComboBox cmbKlasse;
    Dictionary<Control, Rectangle> ergPlaetze = new Dictionary<Control, Rectangle>();   // Eingaben, die die gezeigte Ansicht braucht
    internal bool engEigen; int engWatt; string engKlasse = "80 PLUS Bronze", engPfad = null; bool engSetzt; Verbrauch engWerte = new Verbrauch();
    double stdLeer = 4, stdVoll = 2, preisCent = 35; bool psuKlasseGewaehlt;

    TextBox EnergieFeld(string name, Action geaendert)
    {
        TextBox t = new TextBox(); t.BorderStyle = BorderStyle.None; t.Font = new Font("Segoe UI", 10.5f); t.TextAlign = HorizontalAlignment.Right; t.MaxLength = 6; t.Visible = false; t.AccessibleName = name;
        t.TextChanged += delegate { if (engSetzt) return; geaendert(); if (curPage == ergebnisPage) OrdneErgebnis(true); }; ergFlaeche.Controls.Add(t); return t;
    }

    void BaueEnergieFelder()
    {
        txtWatt = EnergieFeld("Nennleistung des Netzteils in Watt", delegate
        {
            double v = LaufBericht.ZahlDe(txtWatt.Text); bool leer = txtWatt.Text.Trim().Length == 0; if (!leer && !(v >= 100 && v <= 3000)) return;
            engWatt = leer ? 0 : (int)v; engEigen = true; if (ErgFremd) return; psuWattage = engWatt; psuEingegeben = engWatt > 0; SchreibeEinstellung(SettingsFile, "PsuWattage", engWatt);
        });
        cmbKlasse = new DarkComboBox(); cmbKlasse.Visible = false; cmbKlasse.AccessibleName = "Effizienzklasse des Netzteils"; foreach (string k in Verbrauch.Klassen) cmbKlasse.Items.Add(k == "Unbekannt" ? "Klasse unbekannt" : k);
        cmbKlasse.SelectedIndexChanged += delegate { if (engSetzt || cmbKlasse.SelectedIndex < 0) return; engKlasse = Verbrauch.Klassen[cmbKlasse.SelectedIndex]; engEigen = true; if (!ErgFremd) { psuRating = engKlasse; psuKlasseGewaehlt = true; SchreibeEinstellung(SettingsFile, "PsuRating", engKlasse); } if (curPage == ergebnisPage) OrdneErgebnis(true); };
        Tip(cmbKlasse, "80-PLUS-Klasse laut Aufkleber auf dem Netzteil. Sie bestimmt, wie viel Leistung im Netzteil als Wärme verloren geht."); ergFlaeche.Controls.Add(cmbKlasse);
        txtStdLeer = EnergieFeld("Stunden je Tag im Leerlauf", delegate { LiesZahl(txtStdLeer, 24, "StromStundenLeerlauf", ref stdLeer); });
        txtStdVoll = EnergieFeld("Stunden je Tag unter Last", delegate { LiesZahl(txtStdVoll, 24, "StromStundenVolllast", ref stdVoll); });
        txtPreis = EnergieFeld("Strompreis in Cent je Kilowattstunde", delegate { LiesZahl(txtPreis, 500, "StrompreisCent", ref preisCent); });
        Tip(txtWatt, "Nennleistung laut Aufkleber auf dem Netzteil, 100 bis 3000 W. Leer lassen, wenn sie unbekannt ist. Mit der Angabe warnt der nächste Lasttest auch vor einem knappen Netzteil.");
        Tip(txtStdLeer, "Stunden je Tag mit leichter Nutzung (Surfen, Büro, Leerlauf), 0 bis 24.");
        Tip(txtStdVoll, "Stunden je Tag unter voller Last (Spielen, Rendern), 0 bis 24.");
        Tip(txtPreis, "Strompreis laut Abrechnung in Cent je Kilowattstunde.");
        Dictionary<string, object> d = LiesEinstellungen(SettingsFile); psuKlasseGewaehlt = d.ContainsKey("PsuRating");
        stdLeer = Gemerkt(d, "StromStundenLeerlauf", 24, stdLeer); stdVoll = Gemerkt(d, "StromStundenVolllast", 24, stdVoll); preisCent = Gemerkt(d, "StrompreisCent", 500, preisCent);
        engSetzt = true; txtStdLeer.Text = stdLeer.ToString("0.##", Mal.De); txtStdVoll.Text = stdVoll.ToString("0.##", Mal.De); txtPreis.Text = preisCent.ToString("0.##", Mal.De); engSetzt = false;
    }
    static double Gemerkt(Dictionary<string, object> d, string k, double max, double sonst) { object o; double v; return d.TryGetValue(k, out o) && o != null && double.TryParse(Convert.ToString(o, CultureInfo.InvariantCulture), NumberStyles.Float, CultureInfo.InvariantCulture, out v) && v >= 0 && v <= max ? v : sonst; }
    // Ungültige Eingaben lassen den letzten Wert stehen; das Feld bekommt dann einen Rand in der Warnfarbe
    void LiesZahl(TextBox t, double max, string schluessel, ref double wert) { double v = LaufBericht.ZahlDe(t.Text); if (!(v >= 0 && v <= max)) return; wert = v; SchreibeEinstellung(SettingsFile, schluessel, v); }
    static bool Gueltig(TextBox t, double min, double max, bool leerErlaubt) { if (t.Text.Trim().Length == 0) return leerErlaubt; double v = LaufBericht.ZahlDe(t.Text); return v >= min && v <= max; }

    // Beim ersten Anzeigen eines Laufs: Verbrauch rechnen, Netzteil dieses PCs oder das des Laufs vorgeben
    Verbrauch EnergieWerte()
    {
        string pfad = erg.Eintrag != null ? erg.Eintrag.Path : ""; if (engPfad == pfad) return engWerte;
        engPfad = pfad; engWerte = Verbrauch.Aus(erg.Eintrag); bool eigen = !ErgFremd && (psuEingegeben || psuKlasseGewaehlt);
        engEigen = eigen; engWatt = eigen ? (psuEingegeben ? psuWattage : 0) : engWerte.Watt; engKlasse = Verbrauch.Klassen[Verbrauch.KlasseIndex(eigen ? psuRating : engWerte.Klasse)];
        engSetzt = true; txtWatt.Text = engWatt > 0 ? engWatt.ToString(CultureInfo.InvariantCulture) : ""; cmbKlasse.SelectedIndex = Verbrauch.KlasseIndex(engKlasse); engSetzt = false; return engWerte;
    }
    // Stufe mit dem gewählten Netzteil; ohne eigene Angabe bleibt der Wert, der im Bericht dieses Laufs steht
    internal VerbrauchStufe EnergieStufe(bool leer) { Verbrauch v = EnergieWerte(); VerbrauchStufe s = leer ? v.Leer : v.Voll; return engEigen ? v.Mit(s, engWatt, engKlasse) : s; }

    static Color EnergieFarbe(int i) { return i < 4 ? Mal.Reihe(i) : UI.Mix(UI.Panel, UI.Text, i == 4 ? 0.55 : 0.28); }

    int MaleEnergie(Leinwand l, Graphics g, int w)
    {
        int gap = UI.S(14), y = 0; Verbrauch v = EnergieWerte(); VerbrauchStufe leer = EnergieStufe(true), voll = EnergieStufe(false); List<BerichtAkku> akku = erg.Bericht.Akkus;
        if (!v.Da)
        {
            Rectangle k = new Rectangle(0, 0, w, UI.S(120)); Diagramm.Leer(g, Mal.KarteMitTitel(g, k, "Stromverbrauch", ""), "Für eine Schätzung fehlen Messwerte: " + v.Voll.Grund + " Die Leistung des Prozessors liest das Modul Benchmark oder Lasttest über LibreHardwareMonitor mit dem Treiber PawnIO.");
            y = k.Bottom + gap;
        }
        else
        {
            y += MaleVerbrauch(l, g, y, w, v, leer, voll) + gap;
            // Netzteil und Stromkosten nebeneinander; Notebooks haben kein wählbares Netzteil
            bool schmal = w < UI.S(900); int nw = v.Notebook ? 0 : schmal ? w : (w - gap) * 38 / 100, kh = UI.S(leer.Da && voll.Da ? schmal ? 232 : 236 : 110);
            if (nw > 0) { MaleNetzteil(l, g, new Rectangle(0, y, nw, schmal ? UI.S(170) : Math.Max(kh, UI.S(200))), v, voll); if (schmal) y += UI.S(170) + gap; }
            int kx = nw > 0 && !schmal ? nw + gap : 0; if (nw > 0 && !schmal) kh = Math.Max(kh, UI.S(200)); MaleStromkosten(l, g, new Rectangle(kx, y, w - kx, kh), leer, voll); y += kh + gap;
            y += MaleEffizienz(l, g, y, w, gap, v);
        }
        foreach (BerichtAkku a in akku) y += MaleAkku(l, g, new Rectangle(0, y, w, 0), a) + gap;
        return y - gap;
    }

    int MaleVerbrauch(Leinwand l, Graphics g, int y, int w, Verbrauch v, VerbrauchStufe leer, VerbrauchStufe voll)
    {
        Font f = Mal.F(9f, false); int fh = Mal.Zeilenhoehe(g, f), zh = UI.S(74); Rectangle k = new Rectangle(0, y, w, UI.S(48) + 2 * zh + UI.S(4) + fh + UI.S(18));
        Rectangle i = Mal.KarteMitTitel(g, k, "Verbrauch an der Steckdose", w > UI.S(760) ? "geschätzt aus der gemessenen Leistung von Prozessor und Grafik" : "geschätzt"); double max = Math.Max(leer.Da ? leer.AC : 0, voll.Da ? voll.AC : 0); int nb = UI.S(190), bx = i.X + nb, bw = i.Width - nb;
        string[] namen = new string[] { "Prozessor", "Grafik", v.Notebook ? "Arbeitsspeicher und SSD" : "Arbeitsspeicher", "Laufwerke", v.Notebook ? "Display, Mainboard, Wandler" : "Mainboard, Lüfter, Wandler", "Verlust im Netzteil" }; bool[] benutzt = new bool[6];
        for (int n = 0; n < 2; n++)
        {
            VerbrauchStufe s = n == 0 ? leer : voll; int zy = i.Y + n * zh, h1 = Mal.Zeilenhoehe(g, Mal.F(9.5f, false)), h2 = Mal.Zeilenhoehe(g, Mal.F(18f, true)); string stufe = n == 0 ? "Im Leerlauf" : "Unter voller Last";
            Mal.Zeile(g, stufe, Mal.F(9.5f, false), UI.Muted, new Rectangle(i.X, zy, nb, h1), -1);
            if (!s.Da) { Mal.Zeile(g, "nicht gemessen", Mal.F(11f, true), UI.Muted, new Rectangle(i.X, zy + h1, nb, h2), -1); Mal.Absatz(g, s.Grund, f, UI.Muted, bx, zy + h1 + UI.S(4), bw, 2); continue; }
            Mal.Zeile(g, "~" + Mal.Zahl(s.AC, 0) + " W", Mal.F(18f, true), UI.Text, new Rectangle(i.X - 1, zy + h1, nb, h2), -1);
            double[] t = new double[] { s.Cpu, s.Gpu, s.Ram, s.Disk, s.Rest, Math.Max(0, s.AC - s.DC) }; double summe = 0; foreach (double q in t) summe += q; int bh = UI.S(24), by = zy + h1 - UI.S(4), x = bx, ganz = (int)Math.Round(s.AC / max * bw * l.Anteil), ab = UI.S(2); double lauf = 0;
            for (int q = 0; q < 6; q++)
            {
                if (t[q] <= 0) continue; benutzt[q] = true; lauf += t[q]; int bis = bx + (int)Math.Round(lauf / summe * ganz); Rectangle r = new Rectangle(x, by, Math.Max(UI.S(2), bis - x - ab), bh); Mal.Flaeche(g, r, EnergieFarbe(q), 3);
                string zt = Mal.Zahl(t[q], 0) + " W"; if (Mal.Breite(g, zt, f) + UI.S(8) < r.Width) Mal.Zeile(g, zt, f, Diagramm.AufFarbe(EnergieFarbe(q)), r, 0);
                l.Treffer(r, "", stufe + ": " + namen[q] + " " + Mal.Zahl(t[q], 1) + " W" + (q == 0 || q == 1 ? ", gemessen" + (q == 1 && !v.Notebook && GpuKurz(erg.Eintrag.Gpu).IndexOf("Radeon", StringComparison.OrdinalIgnoreCase) >= 0 ? " (bei Radeon mit Zuschlag für die ganze Karte)" : "") : ", Zuschlag nach Erfahrungswerten") + ".", null); x = bis;
            }
            string u = "intern " + Mal.Zahl(s.DC, 0) + " W" + (double.IsNaN(s.Eta) ? "" : ", Wirkungsgrad des Netzteils " + Mal.Zahl(s.Eta, 1) + " %") + (engEigen && engWatt > 0 && !v.Notebook && !double.IsNaN(s.Last) ? ", " + Mal.Zahl(s.Last, 0) + " % ausgelastet" : "") + (n == 1 && v.OhneGrafik ? ". Ohne Grafikkarte: Ihre Leistung war nicht lesbar" : "");
            Mal.Zeile(g, u, f, UI.Muted, new Rectangle(bx, by + bh + UI.S(4), bw, fh), -1);
        }
        int lx = i.X, ly = i.Y + 2 * zh + UI.S(8);
        for (int q = 0; q < 6; q++) if (benutzt[q]) { Mal.Flaeche(g, new Rectangle(lx, ly + (fh - UI.S(10)) / 2, UI.S(10), UI.S(10)), EnergieFarbe(q), 2); lx += UI.S(16) + Mal.Text(g, namen[q], f, UI.Muted, lx + UI.S(16), ly) + UI.S(16); }
        return k.Height;
    }

    // Beschriftung, Rahmen und Platz einer Eingabe; das Steuerelement selbst setzt OrdneErgebnis
    void MaleEingabe(Graphics g, Control c, string name, string einheit, int x, int y, int w, bool gueltig)
    {
        Font f = Mal.F(9f, false); int fh = Mal.Zeilenhoehe(g, f), h = UI.S(34); Mal.Zeile(g, name, f, UI.Muted, new Rectangle(x, y, w, fh), -1); Rectangle r = new Rectangle(x, y + fh + UI.S(5), w, h);
        if (c is DarkComboBox) { ergPlaetze[c] = new Rectangle(r.X, r.Y + (h - c.Height) / 2, r.Width, c.Height); return; }
        Mal.Flaeche(g, r, Mal.Grund, 6); Mal.Rand(g, r, gueltig ? UI.Line : UI.Warn, 6, gueltig ? 1f : UI.SF(1.5f)); int ew = Mal.Breite(g, einheit, f) + UI.S(10);
        Mal.Zeile(g, einheit, f, UI.Muted, new Rectangle(r.Right - ew, r.Y, ew - UI.S(4), h), -1); int th = Math.Max(c.Height, UI.S(18)); ergPlaetze[c] = new Rectangle(r.X + UI.S(8), r.Y + (h - th) / 2, r.Width - ew - UI.S(12), th);
    }

    void MaleNetzteil(Leinwand l, Graphics g, Rectangle r, Verbrauch v, VerbrauchStufe voll)
    {
        Rectangle i = Mal.KarteMitTitel(g, r, "Netzteil", ""); int ab = UI.S(12), bw = (i.Width - ab) * 42 / 100;
        MaleEingabe(g, txtWatt, "Nennleistung", "W", i.X, i.Y, bw, Gueltig(txtWatt, 100, 3000, true)); MaleEingabe(g, cmbKlasse, "Effizienzklasse", "", i.X + bw + ab, i.Y, i.Width - bw - ab, true);
        int y = i.Y + UI.S(70); bool knapp = engEigen && engWatt > 0 && voll.Da && voll.Last > 85; string t;
        if (knapp) t = "Unter voller Last ist das Netzteil zu " + Mal.Zahl(voll.Last, 0) + " % ausgelastet. Für Lastspitzen bleibt wenig Reserve.";
        else if (engEigen && engWatt > 0 && voll.Da) t = "Unter voller Last ist das Netzteil zu " + Mal.Zahl(voll.Last, 0) + " % ausgelastet, das reicht mit Reserve für Lastspitzen.";
        else if (engEigen) t = "Ohne Nennleistung rechnet die Schätzung mit dem typischen Wirkungsgrad der Klasse.";
        else t = v.Eingegeben ? "Gerechnet mit dem Netzteil, das bei dieser Prüfung eingetragen war." : "Gerechnet wie im Bericht mit angenommenen 650 W und 80 PLUS Bronze. Mit den Angaben vom Aufkleber wird die Schätzung genauer.";
        if (engEigen && engWatt > 0 && voll.Da) { Mal.Balken(g, new Rectangle(i.X, y + UI.S(4), i.Width, UI.S(8)), Math.Min(1, voll.Last / 100), knapp ? UI.Warn : UI.Accent, 0.85); y += UI.S(24); }
        Mal.Absatz(g, t, Mal.F(9f, false), knapp ? UI.Warn : UI.Muted, i.X, y, i.Width, 4);
        if (ErgFremd) Mal.Zeile(g, "Anderes Gerät: Die Angaben gelten nur für diese Anzeige.", Mal.F(9f, false), UI.Muted, new Rectangle(i.X, i.Bottom - UI.S(18), i.Width, UI.S(18)), -1);
    }

    void MaleStromkosten(Leinwand l, Graphics g, Rectangle r, VerbrauchStufe leer, VerbrauchStufe voll)
    {
        Rectangle i = Mal.KarteMitTitel(g, r, "Stromkosten im Jahr", "bei täglicher Nutzung"); int ab = UI.S(12), bw = (i.Width - 2 * ab) / 3;
        if (!leer.Da || !voll.Da) { Mal.Absatz(g, "Die Kostenberechnung erfordert den Verbrauch im Leerlauf und unter Last. " + (leer.Da ? voll.Grund : leer.Grund), Mal.F(9.5f, false), UI.Muted, i.X, i.Y, i.Width, 3); return; }
        MaleEingabe(g, txtStdLeer, "Leerlauf, Büro", "h je Tag", i.X, i.Y, bw, Gueltig(txtStdLeer, 0, 24, false)); MaleEingabe(g, txtStdVoll, "Volle Last", "h je Tag", i.X + bw + ab, i.Y, bw, Gueltig(txtStdVoll, 0, 24, false)); MaleEingabe(g, txtPreis, "Strompreis", "ct je kWh", i.X + 2 * (bw + ab), i.Y, bw, Gueltig(txtPreis, 0, 500, false));
        int y = i.Y + UI.S(76); Font f = Mal.F(9f, false); int fh = Mal.Zeilenhoehe(g, f);
        if (stdLeer + stdVoll > 24) { Mal.Absatz(g, "Die Angaben ergeben zusammen mehr als 24 Stunden je Tag.", Mal.F(9.5f, false), UI.Warn, i.X, y, i.Width, 2); return; }
        double kL = Verbrauch.KwhImJahr(leer.AC, stdLeer, 0, 0), kV = Verbrauch.KwhImJahr(0, 0, voll.AC, stdVoll), kwh = kL + kV, euro = kwh * preisCent / 100; Font fg = Mal.F(20f, true); int h = Mal.Zeilenhoehe(g, fg);
        string te = Mal.Zahl(euro, 2) + " €"; Mal.Text(g, te, fg, UI.Text, i.X - 1, y); int tx = i.X + Mal.Breite(g, te, fg) + UI.S(14); Mal.Zeile(g, Mal.Zahl(kwh, 0) + " kWh im Jahr, " + Mal.Zahl(euro / 12, 2) + " € im Monat", Mal.F(9.5f, false), UI.Muted, new Rectangle(tx, y + UI.S(2), i.Right - tx, h), -1); y += h + UI.S(8);
        if (kwh <= 0) return; int bl = (int)Math.Round(kL / kwh * (i.Width - UI.S(2))), bh = UI.S(12); Color cL = UI.Mix(UI.Panel, UI.Accent, 0.45);
        if (kL > 0) Mal.Flaeche(g, new Rectangle(i.X, y, Math.Max(UI.S(3), bl), bh), cL, 3); if (kV > 0) Mal.Flaeche(g, new Rectangle(i.X + bl + UI.S(2), y, Math.Max(UI.S(3), i.Width - bl - UI.S(2)), bh), UI.Accent, 3); y += bh + UI.S(6);
        string a = "Leerlauf " + Mal.Zahl(kL * preisCent / 100, 2) + " €", b = "volle Last " + Mal.Zahl(kV * preisCent / 100, 2) + " €"; Mal.Zeile(g, a, f, UI.Muted, new Rectangle(i.X, y, i.Width, fh), -1); Mal.Zeile(g, b, f, UI.Muted, new Rectangle(i.X, y, i.Width, fh), 1);
    }

    // Neuester Lauf je Gerät mit diesem Effizienzwert, absteigend; der gezeigte Lauf steht für sein Gerät
    int EffizienzRang(Func<Verbrauch, double> f, double eigen, out int von)
    {
        von = 1; int platz = 1; string ich = erg.Eintrag != null ? erg.Eintrag.GeraetKey : "";
        foreach (DbEntry e in NeuesteJeGeraet()) { if (e.GeraetKey == ich) continue; double v = f(Verbrauch.Aus(e)); if (double.IsNaN(v)) continue; von++; if (v > eigen) platz++; }
        return platz;
    }

    int MaleEffizienz(Leinwand l, Graphics g, int y, int w, int gap, Verbrauch v)
    {
        double[] z = new double[] { v.EffCpu, v.EffGpu, v.EffSystem }; if (double.IsNaN(z[0]) && double.IsNaN(z[1]) && double.IsNaN(z[2])) return 0;
        string[] n = new string[] { "Prozessor", "Grafik", "Ganzes System" }, ein = new string[] { "Punkte je Watt", "Bilder/s je Watt", "Punkte je 100 W" }, tipp = new string[] { "Punkte mit allen Kernen geteilt durch die höchste gemessene Leistung des Prozessors.", "Bilder je Sekunde im Rendertest geteilt durch die höchste gemessene Leistung der Grafik.", "Leistung des ganzen PCs je 100 W an der Steckdose, modelliert aus Benchmark und Verbrauchsschätzung." };
        Func<Verbrauch, double>[] f = new Func<Verbrauch, double>[] { delegate(Verbrauch q) { return q.EffCpu; }, delegate(Verbrauch q) { return q.EffGpu; }, delegate(Verbrauch q) { return q.EffSystem; } }; int kw = (w - 2 * gap) / 3, kh = UI.S(104);
        for (int i = 0; i < 3; i++)
        {
            Rectangle r = new Rectangle(i * (kw + gap), y, i == 2 ? w - 2 * (kw + gap) : kw, kh); Mal.Karte(g, r); int x = r.X + UI.S(16), b = r.Width - UI.S(32), h1 = Mal.Zeilenhoehe(g, Mal.F(9.5f, false)), h2 = Mal.Zeilenhoehe(g, Mal.F(16f, true)), ty = r.Y + (kh - 2 * h1 - h2) / 2; bool da = !double.IsNaN(z[i]);
            Mal.Zeile(g, "Effizienz: " + n[i], Mal.F(9.5f, false), UI.Muted, new Rectangle(x, ty, b, h1), -1); ty += h1;
            if (da) { string t = Mal.Zahl(z[i], i == 1 ? 2 : 1); Mal.Text(g, t, Mal.F(16f, true), UI.Text, x - 1, ty); int tx = x + Mal.Breite(g, t, Mal.F(16f, true)) + UI.S(8); Mal.Zeile(g, ein[i], Mal.F(9f, false), UI.Muted, new Rectangle(tx, ty + UI.S(3), r.Right - UI.S(12) - tx, h2), -1); } else Mal.Zeile(g, "nicht gemessen", Mal.F(11f, true), UI.Muted, new Rectangle(x, ty, b, h2), -1); ty += h2;
            if (da) { int von, platz = EffizienzRang(f[i], z[i], out von); Mal.Zeile(g, von > 1 ? "Platz " + platz + " von " + von + " Geräten" : "einziges Gerät mit diesem Wert", Mal.F(9f, false), UI.Muted, new Rectangle(x, ty, b, h1), -1); } l.Treffer(r, "", tipp[i], null);
        }
        return kh + gap;
    }

    // Zustand und Kapazitätsverlauf eines Akkus, wie ihn Windows selbst aufzeichnet (powercfg /batteryreport)
    int MaleAkku(Leinwand l, Graphics g, Rectangle r, BerichtAkku a)
    {
        bool kurve = a.Verlauf.Count >= 2; int kach = UI.S(58), hin = a.Widerspruch ? UI.S(24) : 0; r.Height = UI.S(54) + kach + hin + (kurve ? UI.S(250) : 0) + UI.S(16); Rectangle i = Mal.KarteMitTitel(g, r, "Akku", kurve ? "Kapazität laut Windows seit " + a.Verlauf[0].Key.ToString("MM.yyyy", CultureInfo.InvariantCulture) : "");
        List<string[]> k = new List<string[]>(); foreach (string[] z in a.Angaben) k.Add(z); Diagramm.Kacheln(l, g, k, i.X, i.Y, i.Width, Math.Min(UI.S(150), (i.Width - (k.Count - 1) * UI.S(10)) / Math.Max(1, k.Count))); if (!kurve) return r.Height;
        if (hin > 0) { Mal.Zeile(g, "Der Akku meldet jetzt " + Mal.Zahl(a.Voll, 1) + " Wh, im eigenen Verlauf zuletzt aber " + Mal.Zahl(a.Verlauf[a.Verlauf.Count - 1].Value, 1) + " Wh. Der angegebene Verschleiß ist deshalb nicht verlässlich.", Mal.F(9.5f, false), UI.Warn, new Rectangle(i.X, i.Y + kach + UI.S(6), i.Width, hin), -1); kach += hin; }
        Font f = Mal.F(9f, false); int fh = Mal.Zeilenhoehe(g, f), links = UI.S(56); Rectangle p = new Rectangle(i.X + links, i.Y + kach + UI.S(24), i.Width - links, UI.S(250) - UI.S(24) - fh - UI.S(10)); double max = 0; foreach (KeyValuePair<DateTime, double> q in a.Verlauf) max = Math.Max(max, q.Value); if (a.Design > 0) max = Math.Max(max, a.Design); double st = Mal.Schritt(max * 1.05 / 4), oben = Math.Ceiling(max * 1.02 / st) * st;
        Mal.Flaeche(g, new Rectangle(p.X, p.Y - UI.S(6), p.Width, p.Height + UI.S(6)), Mal.Grund, 6); using (Pen n = new Pen(UI.Mix(Mal.Grund, UI.Text, 0.10), 1f)) for (double v = 0; v <= oben + st / 100; v += st) { int gy = (int)(p.Bottom - v / oben * p.Height); g.DrawLine(n, p.X, gy, p.Right, gy); Mal.Zeile(g, Mal.Zahl(v, 0) + " Wh", f, UI.Muted, new Rectangle(i.X, gy - fh / 2, links - UI.S(8), fh), 1); }
        DateTime t0 = a.Verlauf[0].Key, t1 = a.Verlauf[a.Verlauf.Count - 1].Key; double tage = Math.Max(1, (t1 - t0).TotalDays); int m = UI.S(10); Rectangle pi = new Rectangle(p.X + m, p.Y, p.Width - 2 * m, p.Height); List<double> xs = new List<double>(), ys = new List<double>(); foreach (KeyValuePair<DateTime, double> q in a.Verlauf) { xs.Add((q.Key - t0).TotalDays); ys.Add(q.Value); }
        if (a.Design > 0) { using (Pen n = new Pen(UI.Muted, UI.SF(1.2f))) { n.DashPattern = new float[] { 5f, 4f }; float yd = (float)(p.Bottom - a.Design / oben * p.Height); g.DrawLine(n, p.X, yd, p.Right, yd); } }
        Diagramm.Linie(g, pi, xs, ys, 0, tage, 0, oben, UI.Accent, UI.SF(2f), 60);
        for (int q = 0; q < xs.Count; q++) { float px = (float)(pi.X + xs[q] / tage * pi.Width), py = (float)(pi.Bottom - ys[q] / oben * pi.Height); Mal.Punkt(g, px, py, UI.SF(4f), UI.Accent, Mal.Grund); l.Treffer(new Rectangle((int)px - UI.S(9), (int)py - UI.S(9), UI.S(18), UI.S(18)), "", a.Verlauf[q].Key.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture) + ": " + Mal.Zahl(ys[q], 1) + " Wh volle Ladung", null).Radius = 20; }
        Mal.Text(g, t0.ToString("MM.yyyy", CultureInfo.InvariantCulture), f, UI.Muted, p.X, p.Bottom + UI.S(5)); Mal.Zeile(g, t1.ToString("MM.yyyy", CultureInfo.InvariantCulture), f, UI.Muted, new Rectangle(p.Right - UI.S(80), p.Bottom + UI.S(5), UI.S(80), fh), 1); if (a.Design > 0) Mal.Zeile(g, "gestrichelt: Kapazität ab Werk, " + Mal.Zahl(a.Design, 1) + " Wh", f, UI.Muted, new Rectangle(p.X + UI.S(80), p.Bottom + UI.S(5), p.Width - UI.S(160), fh), 0);
        return r.Height;
    }
}
