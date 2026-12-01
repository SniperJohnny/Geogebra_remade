using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Globalization;
using System.Windows.Forms;

namespace Function_Shower_inside_of_diagramm
{
    public partial class Form1 : Form
    {
        // --- Ansicht (wie bei GeoGebra): Mittelpunkt der Zeichenfläche in Weltkoordinaten ---
        private const double StartPixelsPerUnit = 50.0;
        private const double MinPixelsPerUnit = 1e-4;
        private const double MaxPixelsPerUnit = 1e7;
        private const double TargetGridPixels = 80.0; // gewünschter Pixelabstand der Hauptgitterlinien
        private const int MaxExpressionLength = MathExpression.MaxInputLength;

        private static readonly CultureInfo NumberFormat = CultureInfo.GetCultureInfo("de-DE");

        private double _centerX;
        private double _centerY;
        private double _pixelsPerUnit = StartPixelsPerUnit;

        private Func<double, double>? _function;
        private string _functionText = string.Empty;

        private bool _panning;
        private Point _panLast;

        private readonly System.Windows.Forms.Timer _plotTimer = new System.Windows.Forms.Timer { Interval = 350 };
        private bool _updatingExamples;
        private bool _welcomeShown;

        /// <summary>Beispiele, die im Auswahlfeld stehen. Der Term wird mit echten Zeichen eingefügt.</summary>
        private static readonly (string Label, string Expression)[] Examples =
        {
            ("√x  –  Wurzel",       "√(x)"),
            ("∛x  –  Kubikwurzel",  "∛(x)"),
            ("∜x  –  4. Wurzel",    "∜(x)"),
            ("x²  –  Parabel",      "x²"),
            ("x³",                  "x³"),
            ("x⁴",                  "x⁴"),
            ("∛(x²)  –  x^(2/3)",   "∛(x²)"),
            ("1/x  –  Hyperbel",    "1/x"),
            ("1/x²",                "1/x²"),
            ("sin(x)",              "sin(x)"),
            ("cos(x)",              "cos(x)"),
            ("tan(x)",              "tan(x)"),
            ("e^x  –  Wachstum",    "e^x"),
            ("ln(x)",               "ln(x)"),
            ("log(x)",              "log(x)"),
        };

        private static readonly (string Label, string Insert)[] KeyboardKeys =
        {
            ("7", "7"), ("8", "8"), ("9", "9"), ("÷", "/"),
            ("4", "4"), ("5", "5"), ("6", "6"), ("×", "*"),
            ("1", "1"), ("2", "2"), ("3", "3"), ("−", "-"),
            ("0", "0"), (".", "."), ("x", "x"), ("+", "+"),
            ("√(", "√("), ("∛(", "∛("), ("(", "("), (")", ")"),
            ("x²", "x²"), ("x³", "x³"), ("π", "π"), ("e", "e"),
            ("|", "|"), ("^", "^"), (",", ","), ("⌫", "\b"),
        };

        public Form1()
        {
            InitializeComponent();
            Icon = Branding.LoadIcon();

            BuildExamples();
            BuildKeyboard();

            _plotTimer.Tick += PlotTimer_Tick;
            txtFunction.TextChanged += txtFunction_TextChanged;
            txtFunction.KeyDown += txtFunction_KeyDown;
            cmbExamples.SelectedIndexChanged += cmbExamples_SelectedIndexChanged;
            Shown += Form1_Shown;

            UpdateZoomLabel();
            PlotCurrentFunction();

            txtFunction.SelectionStart = txtFunction.Text.Length;
            txtFunction.Focus();
        }

        // ------------------------------------------------------------------
        // Aufbau der Bedienelemente
        // ------------------------------------------------------------------

        private void BuildExamples()
        {
            cmbExamples.Items.Clear();
            foreach ((string label, _) in Examples)
                cmbExamples.Items.Add(label);

            cmbExamples.SelectedIndex = -1;
        }

        private void BuildKeyboard()
        {
            foreach ((string label, string insert) in KeyboardKeys)
            {
                Button button = new Button
                {
                    Text = label,
                    Size = new Size(68, 26),
                    Margin = new Padding(2),
                    UseVisualStyleBackColor = true,
                };

                string insertText = insert;
                button.Click += (_, _) => InsertIntoFunction(insertText);
                flowKeyboard.Controls.Add(button);
            }
        }

        // ------------------------------------------------------------------
        // Funktion eingeben und zeichnen
        // ------------------------------------------------------------------

        private void txtFunction_TextChanged(object? sender, EventArgs e)
        {
            if (!_updatingExamples &&
                cmbExamples.SelectedIndex >= 0 &&
                txtFunction.Text != Examples[cmbExamples.SelectedIndex].Expression)
            {
                _updatingExamples = true;
                cmbExamples.SelectedIndex = -1;
                _updatingExamples = false;
            }

            // Kurz warten, damit beim Tippen nicht bei jedem Zeichen neu gerechnet wird.
            _plotTimer.Stop();
            _plotTimer.Start();
        }

        private void PlotTimer_Tick(object? sender, EventArgs e)
        {
            _plotTimer.Stop();
            PlotCurrentFunction();
        }

        private void cmbExamples_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (_updatingExamples || cmbExamples.SelectedIndex < 0)
                return;

            txtFunction.Text = Examples[cmbExamples.SelectedIndex].Expression;
            txtFunction.SelectionStart = txtFunction.Text.Length;
            txtFunction.Focus();

            _plotTimer.Stop();
            PlotCurrentFunction();
        }

        /// <summary>Prüft die Eingabe und zeichnet sie. Bei einem Fehler bleibt die alte Kurve stehen.</summary>
        private void PlotCurrentFunction()
        {
            string expression = txtFunction.Text.Trim();

            if (expression.Length == 0)
            {
                _function = null;
                _functionText = string.Empty;
                lblError.Text = string.Empty;
                pictureBox1.Invalidate();
                return;
            }

            try
            {
                _function = MathExpression.Parse(expression);
                _functionText = expression;
                lblError.Text = string.Empty;
            }
            catch (FormatException ex)
            {
                lblError.Text = ex.Message;
            }
            catch (Exception)
            {
                // Sicherheitsnetz: keine Eingabe darf die App beenden.
                lblError.Text = "Dieser Term kann nicht gezeichnet werden. Bitte die Schreibweise prüfen.";
            }

            pictureBox1.Invalidate();
        }

        private void txtFunction_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                _plotTimer.Stop();
                PlotCurrentFunction();
            }
        }

        // ------------------------------------------------------------------
        // Tutorial (erster Start) und Spickzettel
        // ------------------------------------------------------------------

        private void Form1_Shown(object? sender, EventArgs e)
        {
            if (_welcomeShown)
                return;

            _welcomeShown = true;

            if (AppSettings.ShouldShowWelcome())
                ShowHelp(tutorialFirst: true, firstRun: true);
        }

        private void btnTutorial_Click(object? sender, EventArgs e)
        {
            ShowHelp(tutorialFirst: true, firstRun: false);
        }

        private void btnCheatSheet_Click(object? sender, EventArgs e)
        {
            ShowHelp(tutorialFirst: false, firstRun: false);
        }

        private void btnAbout_Click(object? sender, EventArgs e)
        {
            _plotTimer.Stop();

            using var form = new AboutForm();
            form.ShowDialog(this);

            if (form.SetupToRun == null)
            {
                txtFunction.SelectionStart = txtFunction.Text.Length;
                txtFunction.Focus();
                return;
            }

            try
            {
                Process.Start(new ProcessStartInfo(form.SetupToRun) { UseShellExecute = true });
            }
            catch (Exception)
            {
                MessageBox.Show(
                    this,
                    "Das Setup konnte nicht gestartet werden. Bitte die Setup-Datei im Explorer doppelklicken.",
                    "Update",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            // Programm beenden, damit das Setup die Dateien ersetzen darf.
            Close();
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.F1)
            {
                ShowHelp(tutorialFirst: false, firstRun: false);
                return true;
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void ShowHelp(bool tutorialFirst, bool firstRun)
        {
            _plotTimer.Stop();

            using var form = new HelpForm(tutorialFirst, firstRun);
            form.ShowDialog(this);

            if (firstRun && form.SuppressWelcome)
                AppSettings.MarkWelcomeShown();

            txtFunction.SelectionStart = txtFunction.Text.Length;
            txtFunction.Focus();
        }

        private void InsertIntoFunction(string insert)
        {
            if (insert == "\b")
            {
                BackspaceFunction();
                return;
            }

            int start = txtFunction.SelectionStart;
            string text = txtFunction.Text;
            int selected = txtFunction.SelectionLength;

            if (text.Length - selected + insert.Length > MaxExpressionLength)
                return; // Feld voll – nichts kaputt machen

            if (selected > 0)
                text = text.Remove(start, selected);

            txtFunction.Text = text.Insert(start, insert);

            int caret = start + insert.Length;
            if (insert.EndsWith("("))
                caret--; // Cursor in die Klammer setzen

            txtFunction.SelectionStart = Math.Clamp(caret, 0, txtFunction.Text.Length);
            txtFunction.SelectionLength = 0;
            txtFunction.Focus();
        }

        private void BackspaceFunction()
        {
            int start = txtFunction.SelectionStart;
            string text = txtFunction.Text;

            if (txtFunction.SelectionLength > 0)
            {
                txtFunction.Text = text.Remove(start, txtFunction.SelectionLength);
            }
            else if (start > 0)
            {
                txtFunction.Text = text.Remove(start - 1, 1);
                start--;
            }

            txtFunction.SelectionStart = Math.Clamp(start, 0, txtFunction.Text.Length);
            txtFunction.SelectionLength = 0;
            txtFunction.Focus();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _plotTimer.Stop();
            _plotTimer.Dispose();
            base.OnFormClosed(e);
        }

        // ------------------------------------------------------------------
        // Zoom und Verschieben
        // ------------------------------------------------------------------

        private void btnZoomIn_Click(object? sender, EventArgs e)
        {
            ZoomAt(pictureBox1.Width / 2, pictureBox1.Height / 2, 1.5);
        }

        private void btnZoomOut_Click(object? sender, EventArgs e)
        {
            ZoomAt(pictureBox1.Width / 2, pictureBox1.Height / 2, 1.0 / 1.5);
        }

        private void btnReset_Click(object? sender, EventArgs e)
        {
            _centerX = 0;
            _centerY = 0;
            _pixelsPerUnit = StartPixelsPerUnit;
            UpdateZoomLabel();
            pictureBox1.Invalidate();
        }

        private void pictureBox1_MouseWheel(object? sender, MouseEventArgs e)
        {
            double factor = Math.Pow(1.2, e.Delta / 120.0);
            ZoomAt(e.X, e.Y, factor);
        }

        private void ZoomAt(int pixelX, int pixelY, double factor)
        {
            if (!IsFinite(factor) || factor <= 0)
                return;

            double worldX = ScreenToWorldX(pixelX);
            double worldY = ScreenToWorldY(pixelY);

            _pixelsPerUnit = Math.Clamp(_pixelsPerUnit * factor, MinPixelsPerUnit, MaxPixelsPerUnit);

            double newWorldX = ScreenToWorldX(pixelX);
            double newWorldY = ScreenToWorldY(pixelY);
            _centerX += worldX - newWorldX;
            _centerY += worldY - newWorldY;

            UpdateZoomLabel();
            pictureBox1.Invalidate();
        }

        private void pictureBox1_MouseDown(object? sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left)
                return;

            _panning = true;
            _panLast = e.Location;
            pictureBox1.Cursor = Cursors.SizeAll;
        }

        private void pictureBox1_MouseMove(object? sender, MouseEventArgs e)
        {
            if (!_panning)
                return;

            int dx = e.X - _panLast.X;
            int dy = e.Y - _panLast.Y;
            _panLast = e.Location;

            _centerX -= dx / _pixelsPerUnit;
            _centerY += dy / _pixelsPerUnit;

            UpdateZoomLabel();
            pictureBox1.Invalidate();
        }

        private void pictureBox1_MouseUp(object? sender, MouseEventArgs e)
        {
            _panning = false;
            pictureBox1.Cursor = Cursors.Cross;
        }

        // ------------------------------------------------------------------
        // Koordinatenumrechnung
        // ------------------------------------------------------------------

        private double WorldToScreenX(double x) => pictureBox1.Width / 2.0 + (x - _centerX) * _pixelsPerUnit;

        private double WorldToScreenY(double y) => pictureBox1.Height / 2.0 - (y - _centerY) * _pixelsPerUnit;

        private double ScreenToWorldX(double px) => _centerX + (px - pictureBox1.Width / 2.0) / _pixelsPerUnit;

        private double ScreenToWorldY(double py) => _centerY - (py - pictureBox1.Height / 2.0) / _pixelsPerUnit;

        /// <summary>Nächstgelegene "schöne" Schrittweite (1, 2, 5 · 10^n).</summary>
        private static double NiceStep(double rawStep)
        {
            if (rawStep <= 0 || double.IsNaN(rawStep) || double.IsInfinity(rawStep))
                return 1.0;

            double exponent = Math.Floor(Math.Log10(rawStep));
            double fraction = rawStep / Math.Pow(10, exponent);
            double nice = fraction <= 1 ? 1 : fraction <= 2 ? 2 : fraction <= 5 ? 5 : 10;
            return nice * Math.Pow(10, exponent);
        }

        private double MajorStep() => NiceStep(TargetGridPixels / _pixelsPerUnit);

        private void UpdateZoomLabel()
        {
            if (!IsFinite(_pixelsPerUnit) || _pixelsPerUnit <= 0)
                return;

            double step = MajorStep();
            lblZoom.Text = $"Gitterschritt: {FormatTick(step, step)}   ·   1 Einheit = {_pixelsPerUnit.ToString("0.###", NumberFormat)} px";
        }

        private static string FormatTick(double value, double step)
        {
            if (!IsFinite(value) || !IsFinite(step) || step <= 0)
                return string.Empty;

            if (Math.Abs(value) < step * 1e-6)
                return "0";

            double absolute = Math.Abs(value);
            if (absolute >= 1e6 || absolute < 1e-4)
                return value.ToString("0.##E+0", NumberFormat);

            if (Math.Abs(value - Math.Round(value)) < step * 1e-6)
                return Math.Round(value).ToString("0", NumberFormat);

            double decimalsRaw = Math.Ceiling(-Math.Log10(step));
            if (!IsFinite(decimalsRaw))
                return value.ToString(NumberFormat);

            int decimals = Math.Clamp((int)decimalsRaw, 0, 10);
            return value.ToString("F" + decimals, NumberFormat);
        }

        // ------------------------------------------------------------------
        // Zeichnen
        // ------------------------------------------------------------------

        private void pictureBox1_Paint(object? sender, PaintEventArgs e)
        {
            try
            {
                Graphics g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                g.CompositingQuality = CompositingQuality.HighQuality;
                g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

                g.Clear(Color.White);

                DrawGrid(g);
                DrawFunction(g);
                DrawHud(g);
            }
            catch (Exception)
            {
                // Zeichenfehler dürfen die App nie beenden.
            }
        }

        private void DrawGrid(Graphics g)
        {
            int width = pictureBox1.Width;
            int height = pictureBox1.Height;
            if (width <= 0 || height <= 0)
                return;

            double major = MajorStep();
            double minor = major / 5.0;

            if (!IsFinite(major) || major <= 0)
                return;

            double minX = ScreenToWorldX(0);
            double maxX = ScreenToWorldX(width);
            double minY = ScreenToWorldY(height);
            double maxY = ScreenToWorldY(0);

            using (var minorPen = new Pen(Color.FromArgb(233, 233, 233)))
            using (var majorPen = new Pen(Color.FromArgb(204, 204, 204)))
            {
                if (minor * _pixelsPerUnit >= 6)
                {
                    DrawVerticalLines(g, minorPen, minX, maxX, minor, width, height);
                    DrawHorizontalLines(g, minorPen, minY, maxY, minor, width, height);
                }

                DrawVerticalLines(g, majorPen, minX, maxX, major, width, height);
                DrawHorizontalLines(g, majorPen, minY, maxY, major, width, height);
            }

            DrawAxes(g, major, width, height);
        }

        private void DrawVerticalLines(Graphics g, Pen pen, double minX, double maxX, double step, int width, int height)
        {
            if (step <= 0 || !IsFinite(minX) || !IsFinite(maxX) || !IsFinite(step))
                return;
            if (step * _pixelsPerUnit < 1 || (maxX - minX) / step > 4000)
                return;

            double start = Math.Ceiling(minX / step) * step;
            for (double x = start; x <= maxX; x += step)
            {
                float px = (float)WorldToScreenX(x);
                if (!float.IsFinite(px))
                    return;
                g.DrawLine(pen, px, 0, px, height);
            }
        }

        private void DrawHorizontalLines(Graphics g, Pen pen, double minY, double maxY, double step, int width, int height)
        {
            if (step <= 0 || !IsFinite(minY) || !IsFinite(maxY) || !IsFinite(step))
                return;
            if (step * _pixelsPerUnit < 1 || (maxY - minY) / step > 4000)
                return;

            double start = Math.Ceiling(minY / step) * step;
            for (double y = start; y <= maxY; y += step)
            {
                float py = (float)WorldToScreenY(y);
                if (!float.IsFinite(py))
                    return;
                g.DrawLine(pen, 0, py, width, py);
            }
        }

        private void DrawAxes(Graphics g, double major, int width, int height)
        {
            float axisX = (float)WorldToScreenX(0);
            float axisY = (float)WorldToScreenY(0);

            if (!float.IsFinite(axisX) || !float.IsFinite(axisY))
                return;

            bool xAxisVisible = axisY >= 0 && axisY <= height;
            bool yAxisVisible = axisX >= 0 && axisX <= width;

            using var axisPen = new Pen(Color.FromArgb(70, 70, 70), 1.7f);
            using var tickPen = new Pen(Color.FromArgb(70, 70, 70), 1.2f);
            using var font = new Font("Segoe UI", 8.5f);
            using var brush = new SolidBrush(Color.FromArgb(80, 80, 80));
            using var axisNameBrush = new SolidBrush(Color.FromArgb(50, 50, 50));

            if (xAxisVisible)
                g.DrawLine(axisPen, 0, axisY, width, axisY);
            if (yAxisVisible)
                g.DrawLine(axisPen, axisX, 0, axisX, height);

            // Beschriftungszeile an den Rand kleben, wenn die Achse außerhalb liegt
            float xLabelY = xAxisVisible ? axisY + 5 : (axisY < 0 ? 2 : height - 18);
            float yLabelX = yAxisVisible ? axisX + 6 : (axisX < 0 ? 2 : width - 60);

            double minX = ScreenToWorldX(0);
            double maxX = ScreenToWorldX(width);
            double minY = ScreenToWorldY(height);
            double maxY = ScreenToWorldY(0);

            if (major > 0 && IsFinite(minX) && IsFinite(maxX) && (maxX - minX) / major < 4000)
            {
                double startX = Math.Ceiling(minX / major) * major;
                for (double value = startX; value <= maxX; value += major)
                {
                    if (Math.Abs(value) < major * 1e-6)
                        continue;

                    float px = (float)WorldToScreenX(value);
                    if (!float.IsFinite(px))
                        break;

                    if (xAxisVisible)
                        g.DrawLine(tickPen, px, axisY - 4, px, axisY + 4);

                    string label = FormatTick(value, major);
                    SizeF size = g.MeasureString(label, font);
                    float x = px - size.Width / 2;
                    if (x < 0 || x + size.Width > width)
                        continue;
                    g.DrawString(label, font, brush, x, xLabelY);
                }
            }

            if (major > 0 && IsFinite(minY) && IsFinite(maxY) && (maxY - minY) / major < 4000)
            {
                double startY = Math.Ceiling(minY / major) * major;
                for (double value = startY; value <= maxY; value += major)
                {
                    if (Math.Abs(value) < major * 1e-6)
                        continue;

                    float py = (float)WorldToScreenY(value);
                    if (!float.IsFinite(py))
                        break;

                    if (yAxisVisible)
                        g.DrawLine(tickPen, axisX - 4, py, axisX + 4, py);

                    string label = FormatTick(value, major);
                    SizeF size = g.MeasureString(label, font);
                    if (yLabelX + size.Width > width)
                        g.DrawString(label, font, brush, yLabelX - size.Width - 8, py - size.Height / 2);
                    else
                        g.DrawString(label, font, brush, yLabelX, py - size.Height / 2);
                }
            }

            // Ursprung "0"
            if (xAxisVisible && yAxisVisible)
                g.DrawString("0", font, brush, axisX - 13, axisY + 4);

            // Achsenbezeichnungen
            float axisNameY = Math.Clamp(axisY - 18, 2, height - 18);
            g.DrawString("x", font, axisNameBrush, width - 16, axisNameY);
            float axisNameX = Math.Clamp(axisX + 8, 2, width - 16);
            g.DrawString("y", font, axisNameBrush, axisNameX, 4);
        }

        private void DrawFunction(Graphics g)
        {
            Func<double, double>? function = _function;
            if (function == null)
                return;

            int width = pictureBox1.Width;
            int height = pictureBox1.Height;
            if (width <= 0 || height <= 0)
                return;

            const double sampleStep = 0.5;         // Abtastung in halben Pixeln
            double allowedRange = height;          // Punkte bis eine Bildhöhe außerhalb zeichnen
            double maxJump = height * 3.0;         // Sprung = Definitionslücke/Asymptote

            using var pen = new Pen(Color.FromArgb(21, 101, 192), 2.2f)
            {
                LineJoin = LineJoin.Round,
                StartCap = LineCap.Round,
                EndCap = LineCap.Round,
                MiterLimit = 1f,
            };

            var segment = new List<PointF>(2048);

            void Flush()
            {
                if (segment.Count >= 2)
                    g.DrawLines(pen, segment.ToArray());
                segment.Clear();
            }

            for (double pixelX = 0; pixelX <= width; pixelX += sampleStep)
            {
                double mathX = ScreenToWorldX(pixelX);
                double mathY;

                try
                {
                    mathY = function(mathX);
                }
                catch
                {
                    mathY = double.NaN;
                }

                if (double.IsNaN(mathY) || double.IsInfinity(mathY))
                {
                    Flush();
                    continue;
                }

                double pixelY = WorldToScreenY(mathY);
                if (!IsFinite(pixelY) || pixelY < -allowedRange || pixelY > height + allowedRange)
                {
                    Flush();
                    continue;
                }

                var point = new PointF((float)pixelX, (float)pixelY);
                if (segment.Count > 0 && Math.Abs(point.Y - segment[segment.Count - 1].Y) > maxJump)
                    Flush();

                segment.Add(point);
                if (segment.Count > 6000)
                    Flush();
            }

            Flush();
        }

        private void DrawHud(Graphics g)
        {
            int height = pictureBox1.Height;

            using var font = new Font("Segoe UI", 10.5f, FontStyle.Bold);
            using var hintFont = new Font("Segoe UI", 8.5f);
            using var smallFont = new Font("Segoe UI", 8.5f, FontStyle.Italic);

            string text;
            if (_function == null)
            {
                text = "Noch keine Funktion – bitte rechts eingeben";
            }
            else
            {
                string display = MathExpression.ToDisplay(_functionText);
                if (display.Length > 60)
                    display = display.Substring(0, 57) + "…";
                text = "f(x) = " + display;
            }

            SizeF size = g.MeasureString(text, font);
            var box = new RectangleF(10, 10, size.Width + 16, size.Height + 8);

            using (var background = new SolidBrush(Color.FromArgb(230, 255, 255, 255)))
                g.FillRectangle(background, box);
            using (var border = new Pen(Color.FromArgb(200, 210, 220)))
                g.DrawRectangle(border, box.X, box.Y, box.Width, box.Height);

            using (var textBrush = new SolidBrush(Color.FromArgb(21, 101, 192)))
                g.DrawString(text, font, textBrush, box.X + 8, box.Y + 4);

            if (_function == null)
            {
                using var emptyBrush = new SolidBrush(Color.FromArgb(150, 150, 150));
                g.DrawString("Tipp: √(x), x², 1/x oder sin(x) eingeben", smallFont, emptyBrush, 14, box.Bottom + 6);
            }

            using (var hintBrush = new SolidBrush(Color.FromArgb(140, 140, 140)))
                g.DrawString("Mausrad = zoomen   ·   Ziehen = verschieben   ·   Gitter passt sich an", hintFont, hintBrush, 12, height - 22);
        }

        private static bool IsFinite(double value) => !double.IsNaN(value) && !double.IsInfinity(value);
    }
}
