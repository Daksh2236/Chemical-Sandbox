using System.Globalization;
using System.Resources;
using System.Threading;

namespace ChemicalSandbox
{
    // Internationalization: gives every text in the language the user picked.
    // The texts are in three resource files with the same keys:
    //   Strings.resx (English), Strings.fr.resx (French), Strings.es.resx (Spanish).
    public static class Lang
    {
        static ResourceManager resources = new ResourceManager("ChemicalSandbox.Strings", typeof(Lang).Assembly);

        // The languages in the Language list, and their culture codes.
        public static string[] Names = { "English", "Français", "Español" };
        public static string[] Cultures = { "en-CA", "fr-CA", "es-ES" };

        // Returns the text for a key in the current language.
        // If a French or Spanish text is missing, .NET falls back to the English one.
        public static string Get(string key)
        {
            string text = resources.GetString(key);
            if (text == null)
                return key;   // shows the key, so a missing text is easy to spot
            return text;
        }

        public static void SetLanguage(int index)
        {
            CultureInfo culture = new CultureInfo(Cultures[index]);
            Thread.CurrentThread.CurrentUICulture = culture;   // which Strings file is used
            Thread.CurrentThread.CurrentCulture = culture;     // how numbers are written: 0.05 or 0,05
        }

        // The language to start with: the Windows language if it's French or Spanish, otherwise English.
        public static int DefaultIndex()
        {
            string windowsLanguage = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;
            if (windowsLanguage == "fr") return 1;
            if (windowsLanguage == "es") return 2;
            return 0;
        }
    }
}
