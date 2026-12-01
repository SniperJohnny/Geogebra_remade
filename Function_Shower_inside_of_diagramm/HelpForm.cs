using System;
using System.Drawing;
using System.Windows.Forms;

namespace Function_Shower_inside_of_diagramm
{
    /// <summary>
    /// Fenster mit zwei Reitern: „Erste Schritte“ (Tutorial, auch beim ersten Start)
    /// und „Spickzettel“ (Nachschlagen, wie man was eingibt).
    /// </summary>
    internal sealed class HelpForm : Form
    {
        private static readonly Color Accent = Color.FromArgb(21, 101, 192);
        private static readonly Color Body = Color.FromArgb(55, 55, 55);
        private static readonly Color Muted = Color.FromArgb(110, 110, 110);

        private static readonly (string What, string How, string Example)[] CheatRows =
        {
            ("Wurzel (2. Wurzel)",       "√(x)   oder  sqrt(x)",          "√(9) = 3"),
            ("Kubikwurzel",              "∛(x)   oder  cbrt(x)",          "∛(8) = 2"),
            ("4. Wurzel",                "∜(x)",                          "∜(16) = 2"),
            ("Wurzel mit Index",         "³√(x)   oder  ⁴√(x)",           "³√(−27) = −3"),
            ("Potenz",                   "x²   x³   x⁵",                   "x² ist x·x"),
            ("Beliebige Hochzahl",       "x^(2/3)   x^(−1)",               "x^(1/2) = √x"),
            ("Malnehmen",                "2x   2·x   2*x   3(x+1)",        "Malzeichen darf weg"),
            ("Teilen",                   "1/x   6÷2",                      "÷ und / sind gleich"),
            ("Minus",                    "x − 3",                          "− und - sind gleich"),
            ("Klammern",                 "(x + 1)²",                       "Klammer zuerst, dann ^"),
            ("Betrag",                   "|x|   oder  abs(x)",             "|−4| = 4"),
            ("Kreiszahl π",              "π   oder  pi",                   "sin(π/2) = 1"),
            ("Eulersche Zahl e",         "e^x   oder  exp(x)",             "e ≈ 2,718"),
            ("Dezimalzahlen",            "2,5   oder  2.5",                "0,5x²"),
            ("Sinus, Kosinus, Tangens",  "sin(x)  cos(x)  tan(x)",         "sin(2x)"),
            ("Logarithmen",              "ln(x)   log(x)",                 "ln natürlich, log Zehner"),
            ("Runden",                   "round(x)  floor(x)  ceil(x)",    "round(2,6) = 3"),
            ("Deutsche Namen",           "wurzel(x)  betrag(x)",           "auch viertewurzel(x)"),
            ("Grenzen",                  "höchstens 200 Zeichen",           "und 50 Klammern tief"),
        };

        private readonly CheckBox _chkDontShow;

        /// <summary>True, wenn der Hinweis beim Start nicht mehr kommen soll.</summary>
        public bool SuppressWelcome => _chkDontShow.Checked;

        public HelpForm(bool showTutorialFirst, bool firstRun)
        {
            Text = firstRun ? "Willkommen – kurz erklärt" : "Hilfe – erste Schritte und Spickzettel";
            ClientSize = new Size(780, 600);
            MinimumSize = new Size(640, 440);
            StartPosition = FormStartPosition.CenterParent;
            MinimizeBox = false;
            ShowInTaskbar = false;
            AutoScaleMode = AutoScaleMode.Dpi;
            Font = new Font("Segoe UI", 9.75f);

            var tabs = new TabControl
            {
                Dock = DockStyle.Fill,
                Padding = new Point(16, 6),
            };

            var tutorialPage = new TabPage("Erste Schritte");
            tutorialPage.Controls.Add(BuildTutorial(firstRun));

            var cheatPage = new TabPage("Spickzettel");
            cheatPage.Controls.Add(BuildCheatSheet());

            tabs.TabPages.Add(tutorialPage);
            tabs.TabPages.Add(cheatPage);
            tabs.SelectedIndex = showTutorialFirst ? 0 : 1;

            var footer = new FlowLayoutPanel
            {
                Dock = DockStyle.Bottom,
                FlowDirection = FlowDirection.RightToLeft,
                Height = 56,
                Padding = new Padding(14, 12, 14, 12),
                WrapContents = false,
            };

            var close = new Button
            {
                Text = firstRun ? "Los geht's" : "Schließen",
                Size = new Size(116, 30),
                DialogResult = DialogResult.OK,
                Margin = new Padding(8, 0, 0, 0),
            };

            _chkDontShow = new CheckBox
            {
                Text = "Beim Start nicht mehr zeigen",
                AutoSize = true,
                Checked = true,
                Visible = firstRun,
                Margin = new Padding(0, 6, 12, 0),
            };

            footer.Controls.Add(close);
            footer.Controls.Add(_chkDontShow);

            Controls.Add(tabs);
            Controls.Add(footer);

            AcceptButton = close;
            CancelButton = close;
        }

        // ------------------------------------------------------------------
        // Reiter „Erste Schritte“
        // ------------------------------------------------------------------

        private static Control BuildTutorial(bool firstRun)
        {
            var flow = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                Padding = new Padding(20, 16, 20, 16),
                BackColor = Color.White,
            };

            flow.Controls.Add(new Label
            {
                Text = firstRun ? "Willkommen beim Funktionsplotter!" : "So bedienst du den Plotter",
                AutoSize = true,
                Font = new Font("Segoe UI", 15f, FontStyle.Bold),
                ForeColor = Accent,
                Margin = new Padding(0, 0, 0, 8),
            });

            flow.Controls.Add(Paragraph(
                "Rechts gibst du einen Term ein – links erscheint sofort die Kurve. " +
                "Hier steht in vier kurzen Schritten, wie alles funktioniert.",
                11f));

            AddStep(flow, "1 · Funktion eingeben",
                "Tippe den Term ins Feld oben rechts, zum Beispiel  √(x)  oder  x². Die Kurve wird automatisch gezeichnet, " +
                "Enter zeichnet sofort neu. Stimmt etwas nicht, steht direkt unter dem Feld ein Hinweis – " +
                "die letzte gültige Kurve bleibt dabei stehen.");

            AddStep(flow, "2 · Symbole einfügen",
                "Unter „Sonderzeichen“ liegen Knöpfe für √, ∛, x², x³, π, | und Klammern. " +
                "Sie fügen das Zeichen genau dort ein, wo der Cursor im Feld steht. Du kannst die Zeichen natürlich auch selbst tippen.");

            AddStep(flow, "3 · Zoomen und verschieben",
                "Mausrad zoomt um den Mauszeiger, Ziehen mit der linken Maustaste verschiebt das Bild. " +
                "Unten rechts gibt es +, − und „Zurücksetzen“. Die Beschriftung am Gitter passt sich automatisch an.");

            AddStep(flow, "4 · Beispiele und Spickzettel",
                "Im Feld „Beispiele zum Ausprobieren“ liegen fertige Funktionen. " +
                "Der Spickzettel (Knopf unten rechts oder F1) zeigt jederzeit alle Schreibweisen. " +
                "Dieses Tutorial erreichst du über den Knopf „Erste Schritte“.");

            flow.Controls.Add(Paragraph(
                "Merke: 2x, 3(x+1) und 2,5 sind erlaubt – Malzeichen weglassen und Komma schreiben ist völlig in Ordnung.",
                9.5f, italic: true));

            return flow;
        }

        private static void AddStep(FlowLayoutPanel flow, string heading, string text)
        {
            flow.Controls.Add(new Label
            {
                Text = heading,
                AutoSize = true,
                Font = new Font("Segoe UI", 11.5f, FontStyle.Bold),
                ForeColor = Accent,
                Margin = new Padding(0, 14, 0, 4),
            });

            flow.Controls.Add(Paragraph(text, 10f));
        }

        private static Label Paragraph(string text, float size, bool italic = false)
        {
            return new Label
            {
                Text = text,
                AutoSize = true,
                MaximumSize = new Size(660, 0),
                Font = new Font("Segoe UI", size, italic ? FontStyle.Italic : FontStyle.Regular),
                ForeColor = italic ? Muted : Body,
                Margin = new Padding(0, 0, 0, 4),
            };
        }

        // ------------------------------------------------------------------
        // Reiter „Spickzettel“
        // ------------------------------------------------------------------

        private static Control BuildCheatSheet()
        {
            var container = new Panel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                BackColor = Color.White,
                Padding = new Padding(16, 12, 16, 12),
            };

            var table = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                ColumnCount = 3,
            };

            table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30f));
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38f));
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32f));

            AddRow(table, "Das willst du …", "So schreibst du es", "Beispiel", header: true);
            foreach ((string what, string how, string example) in CheatRows)
                AddRow(table, what, how, example, header: false);

            container.Controls.Add(table);
            return container;
        }

        private static void AddRow(TableLayoutPanel table, string what, string how, string example, bool header)
        {
            int row = table.RowCount;
            table.RowCount = row + 1;
            table.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            var textFont = new Font("Segoe UI", 9.5f, header ? FontStyle.Bold : FontStyle.Regular);
            var howFont = new Font("Segoe UI", 10f, FontStyle.Bold);

            table.Controls.Add(Cell(what, textFont, header ? Accent : Body), 0, row);
            table.Controls.Add(Cell(how, howFont, header ? Accent : Color.FromArgb(20, 20, 20)), 1, row);
            table.Controls.Add(Cell(example, textFont, header ? Accent : Muted), 2, row);
        }

        private static Label Cell(string text, Font font, Color color)
        {
            return new Label
            {
                Text = text,
                AutoSize = true,
                Font = font,
                ForeColor = color,
                Margin = new Padding(0, 6, 10, 6),
            };
        }
    }
}
