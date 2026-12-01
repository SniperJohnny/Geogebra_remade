using System;
using System.Drawing;
using System.IO;

namespace Function_Shower_inside_of_diagramm
{
    /// <summary>
    /// Symbol, Logo und Versionsnummer der App. Die Bilder sind in die EXE
    /// eingebettet, damit sie ohne zusätzliche Dateien verfügbar sind.
    /// </summary>
    internal static class Branding
    {
        public const string AppName = "Funktionen zeichnen";

        /// <summary>Fenster- und Taskleistensymbol; null, wenn das Bild fehlt.</summary>
        public static Icon? LoadIcon()
        {
            try
            {
                using Stream? stream = typeof(Branding).Assembly.GetManifestResourceStream("AppIcon.ico");
                if (stream == null)
                    return null;

                return new Icon(stream);
            }
            catch
            {
                return null;
            }
        }

        /// <summary>Logo für den Info-Dialog; null, wenn das Bild fehlt.</summary>
        public static Image? LoadLogo()
        {
            try
            {
                using Stream? stream = typeof(Branding).Assembly.GetManifestResourceStream("AppLogo.png");
                if (stream == null)
                    return null;

                // Image.FromStream braucht einen offenen Stream – daher in ein eigenes Bitmap kopieren.
                using var image = Image.FromStream(stream);
                return new Bitmap(image);
            }
            catch
            {
                return null;
            }
        }

        public static string VersionText
        {
            get
            {
                Version? version = typeof(Branding).Assembly.GetName().Version;
                if (version == null)
                    return "1.0.0";

                return version.Build >= 0 ? version.ToString(3) : version.ToString(2);
            }
        }
    }
}
