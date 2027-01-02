// Dialog "Lauf weitergeben" (Teilklasse DiagGui): Laufdatei, Bericht oder Paket des gezeigten Laufs speichern (ab v4.19).
// Ab v4.24 schreibt ein Lauf nur noch seine Laufdatei. Bericht als HTML und als Text entstehen hier auf Knopfdruck daraus.
public partial class DiagGui
{
    internal class WeitergabeArt { public string Titel = "", Kurz = "", Symbol = "", Datei = "", Filter = "", Privat = "", Vorschlag = ""; public Func<string> Erzeuge; public bool Da { get { return Datei.Length > 0 || Erzeuge != null; } } }

    // Was sich von diesem Lauf weitergeben lässt; ohne Datei und ohne Erzeuge nicht vorhanden
    internal List<WeitergabeArt> Weitergaben()
    {
        List<WeitergabeArt> r = new List<WeitergabeArt>(); if (erg == null) return r; string txt = erg.Ordner.Length > 0 ? System.IO.Path.Combine(erg.Ordner, "Diagnosebericht.txt") : "", stamm = System.Text.RegularExpressions.Regex.Replace(erg.Name, @"[^\w\-]+", "_").Trim('_') + "_" + DatumVon(erg.Datum).ToString("yyyyMMdd_HHmm", CultureInfo.InvariantCulture);
        string offen = "Enthält Namen von PC und Benutzer sowie Seriennummern."; WeitergabeArt a;
        a = new WeitergabeArt(); a.Titel = "Bericht (HTML)"; a.Kurz = "Zur Weitergabe und zum Drucken"; a.Symbol = UI.IcoDokument; a.Datei = File.Exists(erg.Html) ? erg.Html : ""; if (a.Datei.Length == 0 && erg.Bericht.HatText) { LaufBericht b = erg.Bericht; string n = erg.Name; a.Erzeuge = delegate { return BerichtHtml.Erzeuge(b, n); }; } a.Filter = "HTML-Datei (*.html)|*.html"; a.Privat = offen; a.Vorschlag = "Bericht_" + stamm + ".html"; r.Add(a);
        a = new WeitergabeArt(); a.Titel = "Bericht (Text)"; a.Kurz = "Für Ticket oder E-Mail"; a.Symbol = "\uE8E4"; a.Datei = File.Exists(txt) ? txt : ""; if (a.Datei.Length == 0 && erg.Bericht.HatText) { LaufBericht b = erg.Bericht; a.Erzeuge = delegate { return b.Rohtext.Replace("\r\n", "\n").Replace("\n", "\r\n"); }; } a.Filter = "Textdatei (*.txt)|*.txt"; a.Privat = offen; a.Vorschlag = "Bericht_" + stamm + ".txt"; r.Add(a);
        a = new WeitergabeArt(); a.Titel = "Ergebnisdatei"; a.Kurz = "Vollständig, für KI-Auswertung"; a.Symbol = UI.IcoSearch; a.Datei = File.Exists(erg.Ki) ? erg.Ki : ""; a.Filter = "Textdatei (*.txt)|*.txt"; a.Privat = "Eine Datei mit Bericht, Rohdaten und Auftrag für ein KI-Modell. Namen, Adressen und Seriennummern sind durch Platzhalter ersetzt, sofern die Anonymisierung bei der Prüfung eingeschaltet war."; a.Vorschlag = erg.Ki.Length > 0 && System.IO.Path.GetFileName(erg.Ki).StartsWith("Lauf_", StringComparison.OrdinalIgnoreCase) ? System.IO.Path.GetFileName(erg.Ki) : "KI-Analyse_" + stamm + ".txt"; r.Add(a);
        a = new WeitergabeArt(); a.Titel = "Minibench-Paket"; a.Kurz = "Import in eine andere Installation"; a.Symbol = "\uE7B8"; a.Datei = erg.Eintrag != null && File.Exists(erg.Eintrag.Path) ? erg.Eintrag.Path : Directory.Exists(erg.Ordner) ? erg.Ordner : ""; a.Filter = "Minibench-Paket (*.minibench)|*.minibench|ZIP-Archiv (*.zip)|*.zip"; a.Privat = "Datenbankeintrag und Berichtsordner. " + offen; a.Vorschlag = stamm + ".minibench"; r.Add(a);
        return r;
    }

    void ZeigeWeitergeben() { if (erg == null) return; using (Form f = BaueWeitergeben()) f.ShowDialog(this); }

    internal Form BaueWeitergeben()
    {
        List<WeitergabeArt> arten = Weitergaben(); int wahl = 0; for (int i = arten.Count - 1; i >= 0; i--) if (arten[i].Da) wahl = i;
        Form f = new Form(); f.Text = "Prüfung exportieren"; f.FormBorderStyle = FormBorderStyle.FixedDialog; f.MaximizeBox = false; f.MinimizeBox = false; f.ShowInTaskbar = false; f.StartPosition = FormStartPosition.CenterParent; f.Font = new Font("Segoe UI", UI.SchriftText); f.ClientSize = new Size(UI.S(800), UI.S(448));
        Leinwand l = new Leinwand(); l.Name = "Weitergeben"; l.BackColor = UI.Bg; l.Tipp = tip; l.AccessibleName = "Exportformat"; l.Bounds = new Rectangle(0, 0, f.ClientSize.Width, UI.S(384));
        Panel rand = new Panel(); rand.Bounds = new Rectangle(0, l.Bottom, UI.S(270), f.ClientSize.Height - l.Bottom);     // linke Spalte neben den Knöpfen
        Tip(l, "Exportformat wählen.");
        Button zu = UI.Secondary("Abbrechen"), auf = UI.Secondary("Im Browser öffnen"), sp = UI.Primary("Speichern unter ..."); zu.DialogResult = DialogResult.Cancel; f.CancelButton = zu;
        Tip(zu, "Schließt den Dialog, ohne etwas zu speichern."); Tip(sp, "Speichert das gewählte Format an einem frei wählbaren Ort. Die Ergebnisdatei bleibt im Berichtsordner."); Tip(auf, "Öffnet die Datei ohne Kopie.");
        Action knoepfe = delegate
        {
            WeitergabeArt a = arten[wahl]; auf.Text = wahl == 0 ? "Im Browser öffnen" : wahl == 3 ? "Ordner öffnen" : "Öffnen"; auf.Enabled = a.Da && (wahl != 3 || Directory.Exists(erg.Ordner)); sp.Enabled = a.Da; int x = f.ClientSize.Width - UI.S(24), y = UI.S(396);
            int bh = Math.Max(UI.S(36), sp.PreferredSize.Height); foreach (Button b in new Button[] { sp, auf, zu }) { Size s = b.PreferredSize; b.SetBounds(x - s.Width, y, s.Width, bh); x -= s.Width + UI.S(8); }
        };
        l.Zeichner = delegate(Leinwand z, Graphics g, int w)
        {
            int vw = UI.S(270), h = UI.S(384); Mal.Flaeche(g, new Rectangle(0, 0, vw, h), Mal.Grund, 0); MaleVorschau(g, new Rectangle(UI.S(36), UI.S(30), vw - UI.S(72), UI.S(270)), wahl); Mal.Zeile(g, "Schema: " + arten[wahl].Titel, Mal.F(9f, false), UI.Muted, new Rectangle(0, UI.S(312), vw, UI.S(20)), 0);
            int x = vw + UI.S(26), b = w - x - UI.S(26), y = UI.S(22); y += Mal.Absatz(g, "Prüfung exportieren", Mal.F(14f, true), UI.Text, x, y, b, 1); Mal.Zeile(g, erg.Name + ", " + DatumKurz(erg.Datum), Mal.F(9.5f, false), UI.Muted, new Rectangle(x, y, b, UI.S(22)), -1); y += UI.S(34); int gap = UI.S(12), kw = (b - gap) / 2, kh = UI.S(104);
            for (int i = 0; i < arten.Count; i++)
            {
                WeitergabeArt a = arten[i]; Rectangle r = new Rectangle(x + (i % 2) * (kw + gap), y + (i / 2) * (kh + gap), kw, kh); bool an = i == wahl; Mal.Flaeche(g, r, an ? UI.AccentSoft : UI.Panel, 10); Mal.Rand(g, r, an ? UI.Accent : UI.Line, 10, an ? UI.SF(2f) : 1f); Color c = a.Da ? UI.Accent : UI.Muted;
                Mal.Symbol(g, a.Symbol, 15f, c, new Rectangle(r.X + UI.S(14), r.Y + UI.S(12), UI.S(26), UI.S(26))); Rectangle k = new Rectangle(r.Right - UI.S(30), r.Y + UI.S(14), UI.S(16), UI.S(16)); using (Pen p = new Pen(an ? UI.Accent : UI.Muted, UI.SF(1.5f))) g.DrawEllipse(p, k); if (an) Mal.Flaeche(g, Rectangle.Inflate(k, -UI.S(4), -UI.S(4)), UI.Accent, 20);
                Mal.Zeile(g, a.Titel, Mal.F(10f, true), a.Da ? UI.Text : UI.Muted, new Rectangle(r.X + UI.S(16), r.Y + UI.S(46), kw - UI.S(28), UI.S(22)), -1); Mal.Zeile(g, a.Da ? a.Kurz : "für diese Prüfung nicht vorhanden", Mal.F(9f, false), UI.Muted, new Rectangle(r.X + UI.S(16), r.Y + UI.S(68), kw - UI.S(28), UI.S(20)), -1);
                int ziel = i; Leinwand.Feld t = z.Treffer(r, "Art " + i, a.Titel + ". " + a.Privat, a.Da ? (Action)delegate { wahl = ziel; z.Neu(); knoepfe(); } : null); t.Radius = 10;
            }
            y += 2 * kh + gap + UI.S(14); Mal.Absatz(g, arten[wahl].Privat, Mal.F(9f, false), UI.Text, x, y, b, 3); return h;
        };
        auf.Click += delegate { WeitergabeArt a = arten[wahl]; if (!a.Da) return; string ziel = wahl == 3 ? erg.Ordner : a.Datei.Length > 0 ? a.Datei : SchreibeAnsicht(wahl == 0 ? "Bericht.html" : "Bericht.txt", a.Erzeuge()); if (ziel.Length > 0) OpenShell(ziel); };
        sp.Click += delegate { if (SpeichereWeitergabe(arten[wahl], wahl == 3, f)) f.DialogResult = DialogResult.OK; };
        foreach (Button b in new Button[] { zu, auf, sp }) { b.AutoSize = false; b.Margin = new Padding(0); f.Controls.Add(b); }
        f.Controls.Add(l); f.Controls.Add(rand); UI.ThemeDialog(f); l.BackColor = UI.Bg; rand.BackColor = Mal.Grund; l.Neu(); knoepfe(); return f;
    }

    bool SpeichereWeitergabe(WeitergabeArt a, bool paket, Form f)
    {
        using (SaveFileDialog d = new SaveFileDialog())
        {
            d.Title = a.Titel + " speichern"; d.Filter = a.Filter; d.FileName = a.Vorschlag; d.OverwritePrompt = true; if (d.ShowDialog(f) != DialogResult.OK) return false;
            if (paket)
            {
                f.Cursor = Cursors.WaitCursor; List<string> zeilen; string res = ""; try { res = RunHelper("-ExportLauf " + Q(a.Datei) + " -ExportZiel " + Q(d.FileName), out zeilen); } finally { f.Cursor = Cursors.Default; }
                UI.Hinweis(zeilen.Count > 0 ? String.Join("\r\n", zeilen.ToArray()) : res.StartsWith("1") ? "Paket gespeichert." : "Das Paket konnte nicht gespeichert werden.", "Prüfung exportieren", f); return res.StartsWith("1");
            }
            if (a.Datei.Length == 0) { try { File.WriteAllText(d.FileName, a.Erzeuge(), new UTF8Encoding(true)); return true; } catch (Exception ex) { UI.Hinweis("Speichern nicht möglich: " + ex.Message, "Prüfung exportieren", f); return false; } }
            // Speichern über das Original im Berichtsordner würde es nur mit sich selbst überschreiben
            if (String.Equals(System.IO.Path.GetFullPath(d.FileName), System.IO.Path.GetFullPath(a.Datei), StringComparison.OrdinalIgnoreCase)) return true;
            try { File.Copy(a.Datei, d.FileName, true); return true; }
            catch (Exception ex) { UI.Hinweis("Speichern nicht möglich: " + ex.Message, "Prüfung exportieren", f); return false; }
        }
    }

    // Erzeugte Fassung zum Ansehen ablegen: immer dieselbe Datei im Datenordner (Cache), damit sich nichts ansammelt
    string SchreibeAnsicht(string name, string inhalt)
    {
        try { string o = System.IO.Path.Combine(System.IO.Path.Combine(dataDir, "Cache"), "Ansicht"); Directory.CreateDirectory(o); string f = System.IO.Path.Combine(o, name); File.WriteAllText(f, inhalt, new UTF8Encoding(true)); return f; }
        catch (Exception ex) { UI.Hinweis("Die Ansicht konnte nicht erstellt werden: " + ex.Message, "Prüfung exportieren", this); return ""; }
    }

    // Schematische Vorschau der Datei (kein Inhalt des Laufs)
    static void MaleVorschau(Graphics g, Rectangle r, int art)
    {
        Color papier = Color.FromArgb(248, 249, 251), dunkel = Color.FromArgb(30, 34, 46), grau = Color.FromArgb(198, 204, 212); Mal.Flaeche(g, r, papier, 5); if (!UI.IsDark) Mal.Rand(g, r, UI.Line, 5, 1f); int m = r.Width / 12, x = r.X + m, w = r.Width - 2 * m, y = r.Y + m; Func<double, int> B = delegate(double f) { return (int)(w * f); };
        if (art == 3)
        {
            Rectangle k = new Rectangle(r.X + r.Width / 4, r.Y + r.Height / 4, r.Width / 2, r.Height * 2 / 5); Mal.Flaeche(g, k, Color.FromArgb(214, 178, 122), 4); Mal.Flaeche(g, new Rectangle(k.X, k.Y, k.Width, k.Height / 4), Color.FromArgb(190, 150, 92), 4); Mal.Flaeche(g, new Rectangle(k.X + k.Width / 2 - k.Width / 14, k.Y, k.Width / 7, k.Height / 2), Color.FromArgb(240, 226, 196), 2);
            Mal.Zeile(g, "Ergebnisdatei und", Mal.F(8f, false), dunkel, new Rectangle(r.X, k.Bottom + UI.S(14), r.Width, UI.S(16)), 0); Mal.Zeile(g, "Datenbankeintrag", Mal.F(8f, false), dunkel, new Rectangle(r.X, k.Bottom + UI.S(30), r.Width, UI.S(16)), 0); return;
        }
        double[] zl = new double[] { 1, 0.82, 0.93, 0.66, 1, 0.76, 0.9, 0.58, 0.97, 0.7, 0.88, 0.8, 0.95, 0.62 }; int zh = UI.S(5), za = UI.S(14);
        if (art == 0)
        {
            Mal.Flaeche(g, new Rectangle(x, y, B(0.5), UI.S(8)), dunkel, 1); Mal.Flaeche(g, new Rectangle(x + B(0.73), y - UI.S(2), B(0.27), UI.S(14)), Color.FromArgb(248, 210, 140), 20); y += UI.S(15); Mal.Flaeche(g, new Rectangle(x, y, B(0.62), UI.S(4)), Color.FromArgb(168, 176, 188), 1); y += UI.S(16);
            Color[] c = new Color[] { Color.FromArgb(47, 111, 219), Color.FromArgb(194, 86, 26), Color.FromArgb(124, 92, 224), Color.FromArgb(10, 138, 114) }; for (int i = 0; i < 4; i++) { Rectangle k = new Rectangle(x + i * B(0.255), y, B(0.235), UI.S(34)); Mal.Flaeche(g, k, Color.FromArgb(228, 232, 238), 3); Mal.Flaeche(g, new Rectangle(k.X + UI.S(5), k.Y + UI.S(7), k.Width / 2, UI.S(6)), c[i], 1); Mal.Flaeche(g, new Rectangle(k.X + UI.S(5), k.Y + UI.S(22), k.Width * 2 / 3, UI.S(3)), grau, 1); } y += UI.S(48);
            Rectangle d = new Rectangle(x, y, w, UI.S(46)); Diagramm.Linie(g, d, new List<double>(new double[] { 0, 1, 2, 4, 6, 8, 10 }), new List<double>(new double[] { 0, 6, 8, 8.6, 8.2, 8.9, 8.7 }), 0, 10, 0, 10, c[0], UI.SF(1.6f), 70); y += UI.S(60);
        }
        else { Mal.Flaeche(g, new Rectangle(x, y, w, UI.S(3)), dunkel, 0); Mal.Flaeche(g, new Rectangle(x, y + UI.S(9), B(art == 2 ? 0.45 : 0.68), zh), dunkel, 1); Mal.Flaeche(g, new Rectangle(x, y + UI.S(20), w, UI.S(3)), dunkel, 0); y += UI.S(36); }
        for (int i = 0; y + zh < r.Bottom - m; i++, y += za) Mal.Flaeche(g, new Rectangle(x, y, B(zl[i % zl.Length]), zh), art == 2 && i % 6 == 0 ? Color.FromArgb(47, 111, 219) : grau, 1);
    }
}
