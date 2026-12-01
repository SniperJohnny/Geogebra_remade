using System;
using System.IO;

namespace Function_Shower_inside_of_diagramm
{
    /// <summary>
    /// Merkt sich im Benutzerprofil, ob das Willkommens-Tutorial schon gezeigt wurde.
    /// Alle Dateizugriffe sind abgesichert: Geht etwas schief, erscheint das Tutorial eben erneut.
    /// </summary>
    internal static class AppSettings
    {
        private static string SettingsFolder => Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "Funktionsplotter");

        private static string WelcomeFile => Path.Combine(SettingsFolder, "welcome_shown.txt");

        public static bool ShouldShowWelcome()
        {
            try
            {
                return !File.Exists(WelcomeFile);
            }
            catch
            {
                return true;
            }
        }

        public static void MarkWelcomeShown()
        {
            try
            {
                Directory.CreateDirectory(SettingsFolder);
                File.WriteAllText(WelcomeFile, DateTime.Now.ToString("s"));
            }
            catch
            {
                // Nicht schlimm: dann kommt der Hinweis beim nächsten Start noch einmal.
            }
        }
    }
}
