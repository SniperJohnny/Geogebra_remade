using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace Function_Shower_inside_of_diagramm
{
    /// <summary>
    /// Info-Fenster: zeigt Version und Installationsordner und startet ein Update.
    /// Ein Update ist die neuere Setup-Datei – sie installiert über die vorhandene
    /// Installation und lässt Einstellungen und Lernstand unangetastet.
    /// </summary>
    internal sealed class AboutForm : Form
    {
        /// <summary>Pfad zur gewählten Setup-Datei, wenn ein Update gestartet werden soll.</summary>
        public string? SetupToRun { get; private set; }

        private readonly Label _lblInfo;

        public AboutForm()
        {
            SuspendLayout();

            Text = "Info & Updates";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(560, 360);
            Font = new Font("Segoe UI", 9F);
            BackColor = Color.White;
            Icon = Branding.LoadIcon();

            var logo = new PictureBox
            {
                Location = new Point(28, 24),
                Size = new Size(96, 96),
                SizeMode = PictureBoxSizeMode.Zoom,
                Image = Branding.LoadLogo(),
                BackColor = Color.Transparent,
            };

            var name = new Label
            {
                AutoSize = true,
                Location = new Point(140, 36),
                Font = new Font("Segoe UI", 15F, FontStyle.Bold),
                Text = Branding.AppName,
            };

            var version = new Label
            {
                AutoSize = true,
                Location = new Point(142, 70),
                ForeColor = Color.DimGray,
                Font = new Font("Segoe UI", 9.5F),
                Text = "Version " + Branding.VersionText,
            };

            _lblInfo = new Label
            {
                AutoSize = true,
                MaximumSize = new Size(504, 0),
                Location = new Point(28, 138),
                Text = "Ein Funktionsplotter für Wurzeln, Potenzen, Winkelfunktionen und mehr."
                       + Environment.NewLine + Environment.NewLine
                       + "Installiert in:" + Environment.NewLine
                       + Application.StartupPath,
            };

            var update = new Button
            {
                Text = "Update installieren …",
                Location = new Point(28, 264),
                Size = new Size(250, 36),
                Font = new Font("Segoe UI", 9.75F, FontStyle.Bold),
                UseVisualStyleBackColor = true,
            };
            update.Click += Update_Click;

            var close = new Button
            {
                Text = "Schließen",
                Location = new Point(388, 264),
                Size = new Size(144, 36),
                DialogResult = DialogResult.OK,
                UseVisualStyleBackColor = true,
            };

            var hint = new Label
            {
                AutoSize = false,
                Location = new Point(28, 306),
                Size = new Size(504, 42),
                Font = new Font("Segoe UI", 8.25F),
                ForeColor = Color.DimGray,
                Text = "Updates kommen als neue Setup-Datei. Wähle sie aus – die vorhandene "
                       + "Installation wird aktualisiert, deine Einstellungen bleiben erhalten.",
            };

            Controls.AddRange(new Control[] { logo, name, version, _lblInfo, update, close, hint });
            AcceptButton = close;
            CancelButton = close;

            ResumeLayout(false);

            Activated += (_, _) => _lblInfo.MaximumSize = new Size(Math.Max(200, ClientSize.Width - 56), 0);
        }

        private void Update_Click(object? sender, EventArgs e)
        {
            using var dialog = new OpenFileDialog
            {
                Title = "Setup-Datei für das Update auswählen",
                Filter = "Setup von Funktionen zeichnen|*.exe|Alle Dateien|*.*",
                CheckFileExists = true,
                InitialDirectory = Application.StartupPath,
            };

            if (dialog.ShowDialog(this) != DialogResult.OK)
                return;

            DialogResult confirm = MessageBox.Show(
                this,
                "Das Programm wird beendet und das Setup gestartet." + Environment.NewLine
                + Environment.NewLine
                + "Das Setup erkennt die vorhandene Installation und aktualisiert sie."
                + Environment.NewLine + Environment.NewLine
                + "Fortfahren?",
                "Update installieren",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes)
                return;

            SetupToRun = dialog.FileName;
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
