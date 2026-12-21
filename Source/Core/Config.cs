using System;
using System.Globalization;
using System.IO;
using TaleWorlds.Library;

namespace FleetLivery
{
    // Player choices, stored in Documents\Mount and Blade II Bannerlord\Configs\FleetLivery\livery.txt
    //   hull / sail1 / sail2 = RRGGBB or "original"     pattern = 0 (leave as is) or 1..7
    internal static class Config
    {
        // defaults = the game's own look, so installing the mod changes nothing until the player picks colours
        public static uint? Hull = null;
        public static uint? Sail1 = null;
        public static uint? Sail2 = null;
        public static int Pattern = 0;

        public static string Dir => System.IO.Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "Mount and Blade II Bannerlord", "Configs", "FleetLivery");
        public static string File => System.IO.Path.Combine(Dir, "livery.txt");

        public static void Load()
        {
            try
            {
                if (!System.IO.File.Exists(File))
                {
                    Save();
                    return;
                }
                foreach (string raw in System.IO.File.ReadAllLines(File))
                {
                    string line = raw.Trim();
                    if (line.Length == 0 || line.StartsWith("#"))
                        continue;
                    int eq = line.IndexOf('=');
                    if (eq < 0)
                        continue;
                    string k = line.Substring(0, eq).Trim().ToLowerInvariant();
                    string v = line.Substring(eq + 1).Trim();
                    switch (k)
                    {
                        case "hull": Hull = ParseColor(v); break;
                        case "sail1": Sail1 = ParseColor(v); break;
                        case "sail2": Sail2 = ParseColor(v); break;
                        case "pattern":
                            if (int.TryParse(v, out int p))
                                Pattern = Math.Max(0, Math.Min(7, p));
                            break;
                    }
                }
            }
            catch (Exception e)
            {
                Debug.Print("[FleetLivery] Could not read livery.txt: " + e.Message);
            }
        }

        public static void Save()
        {
            try
            {
                Directory.CreateDirectory(Dir);
                System.IO.File.WriteAllLines(File, new[]
                {
                    "# Fleet Livery: colours of your clan's fleet. Change them in any port with the Paint Fleet button or the P key (or edit here with the game closed).",
                    "# Colours are hexadecimal RRGGBB, or 'original' for the game's normal colour.",
                    "# The hull colour multiplies the wood texture: 000000 = flat black, 1A1A1A to 303030 = black with visible grain.",
                    "# pattern = 1 to 7 (one of the sail designs), 0 = leave as is. The pattern only shows if sail1 and sail2 differ.",
                    "hull = " + ToText(Hull),
                    "sail1 = " + ToText(Sail1),
                    "sail2 = " + ToText(Sail2),
                    "pattern = " + Pattern,
                });
            }
            catch (Exception e)
            {
                Debug.Print("[FleetLivery] Could not write livery.txt: " + e.Message);
            }
        }

        public static uint? ParseColor(string v)
        {
            v = (v ?? "").Trim().TrimStart('#');
            if (v.Length == 0 || v.Equals("original", StringComparison.OrdinalIgnoreCase))
                return null;
            if (v.Length == 6 && uint.TryParse(v, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out uint rgb))
                return 0xFF000000 | rgb;
            return null;
        }

        public static string ToText(uint? c) => c.HasValue ? (c.Value & 0xFFFFFF).ToString("X6") : "original";
    }
}
