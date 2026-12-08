using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;

namespace ChemicalSandbox
{
    // Keeps the history in a text file so it is still there next time the app opens.
    // Each mix starts with a line like:  ### 2026-12-07 14:30|-1|colourless|HCl + NaOH
    // followed by the report text.
    public static class HistoryFile
    {
        static string FolderPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "ChemicalSandbox");
        static string FilePath = Path.Combine(FolderPath, "history.txt");
        const string DateFormat = "yyyy-MM-dd HH:mm";

        public static void Add(MixResult result)
        {
            Directory.CreateDirectory(FolderPath);
            string header = "### " + result.Time.ToString(DateFormat, CultureInfo.InvariantCulture)
                          + "|" + result.Color.ToArgb()
                          + "|" + result.ColorName
                          + "|" + result.Title;
            File.AppendAllText(FilePath, header + Environment.NewLine + result.Report + Environment.NewLine);
        }

        // Returns the saved mixes, oldest first.
        public static List<MixResult> Load()
        {
            List<MixResult> results = new List<MixResult>();
            if (!File.Exists(FilePath))
                return results;

            MixResult current = null;
            foreach (string line in File.ReadAllLines(FilePath))
            {
                if (line.StartsWith("### "))
                {
                    string[] parts = line.Substring(4).Split(new[] { '|' }, 4);
                    if (parts.Length < 4)
                        continue;
                    current = new MixResult
                    {
                        Time = DateTime.ParseExact(parts[0], DateFormat, CultureInfo.InvariantCulture),
                        Color = Color.FromArgb(int.Parse(parts[1])),
                        ColorName = parts[2],
                        Title = parts[3],
                        Report = ""
                    };
                    results.Add(current);
                }
                else if (current != null)
                {
                    current.Report += line + Environment.NewLine;
                }
            }
            return results;
        }

        public static void Clear()
        {
            if (File.Exists(FilePath))
                File.Delete(FilePath);
        }
    }
}
