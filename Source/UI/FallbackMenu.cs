using System;
using System.Collections.Generic;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace FleetLivery
{
    // Plain popup menu built from the game's own selection inquiries.
    // Only used if the livery board (LiveryPanel) fails to open.
    internal static class FallbackMenu
    {
        public static bool Open;

        private static readonly (string name, string hex)[] Colors =
        {
            ("Game default", null),
            ("Pure black", "000000"),
            ("Grained black", "1A1A1A"),
            ("Charcoal", "303030"),
            ("Iron grey", "5A5A5A"),
            ("Bone white", "E8E0D0"),
            ("Blood red", "6A0A0A"),
            ("Crimson", "A01020"),
            ("Wine", "4A0A1A"),
            ("Navy blue", "0A1A40"),
            ("Royal blue", "1A3A8A"),
            ("Dark green", "0A3A1A"),
            ("Gold", "C8A040"),
            ("Dark brown", "3A2410"),
            ("Royal purple", "3A1050"),
        };

        private static string Describe(uint? c)
        {
            if (c == null)
                return "game default";
            string hex = Config.ToText(c);
            foreach (var (name, h) in Colors)
                if (h == hex)
                    return name + " (" + hex + ")";
            return hex;
        }

        private static void Show(string title, string text, List<InquiryElement> options, Action<string> picked)
        {
            Open = true;
            MBInformationManager.ShowMultiSelectionInquiry(new MultiSelectionInquiryData(title, text, options, true, 1, 1,
                "Select", "Close",
                list =>
                {
                    Open = false;
                    if (list != null && list.Count > 0)
                        picked(list[0].Identifier as string);
                },
                _ => Open = false), true);
        }

        public static void ShowMain()
        {
            string text = "Hull: " + Describe(Config.Hull)
                + "\nSail (main colour): " + Describe(Config.Sail1)
                + "\nSail (pattern colour): " + Describe(Config.Sail2)
                + "\nPattern: " + (Config.Pattern == 0 ? "each ship its own" : Config.Pattern.ToString())
                + "\n\nApplies to every ship of your clan.";
            var options = new List<InquiryElement>
            {
                new InquiryElement("hull", "Hull colour", null, true, "The colour multiplies the wood: dark shades keep the grain visible."),
                new InquiryElement("sail1", "Sail main colour", null, true, "Background of the sail."),
                new InquiryElement("sail2", "Sail pattern colour", null, true, "Stripes and designs. Same as the main colour = plain sail."),
                new InquiryElement("pattern", "Sail pattern", null, true, "Sail design (1 to 7)."),
            };
            Show("Fleet Livery", text, options, id =>
            {
                switch (id)
                {
                    case "hull": ShowColors("Hull colour", c => Config.Hull = c); break;
                    case "sail1": ShowColors("Sail main colour", c => Config.Sail1 = c); break;
                    case "sail2": ShowColors("Sail pattern colour", c => Config.Sail2 = c); break;
                    case "pattern": ShowPatterns(); break;
                }
            });
        }

        private static void ShowColors(string title, Action<uint?> set)
        {
            var options = new List<InquiryElement>();
            foreach (var (name, hex) in Colors)
                options.Add(new InquiryElement(hex ?? "original", name, null, true, hex == null ? "The game's normal colour." : "#" + hex));
            options.Add(new InquiryElement("custom", "Custom (type a code)...", null, true, "Hexadecimal RRGGBB, e.g. 2A0A3A"));
            Show(title, "Pick a colour.", options, id =>
            {
                if (id == "custom")
                {
                    AskHex(title, set);
                    return;
                }
                set(Config.ParseColor(id));
                Apply();
            });
        }

        private static void AskHex(string title, Action<uint?> set)
        {
            Open = true;
            InformationManager.ShowTextInquiry(new TextInquiryData(title, "Type the colour in hexadecimal (RRGGBB), e.g. 1A1A1A", true, true,
                "Apply", "Back",
                s =>
                {
                    Open = false;
                    uint? c = Config.ParseColor(s);
                    if (c == null)
                    {
                        InformationManager.DisplayMessage(new InformationMessage("Fleet Livery: invalid code (use 6 digits, e.g. 1A1A1A)."));
                        ShowMain();
                        return;
                    }
                    set(c);
                    Apply();
                },
                () => { Open = false; ShowMain(); }), true);
        }

        private static void ShowPatterns()
        {
            var options = new List<InquiryElement>
            {
                new InquiryElement("0", "Random", null, true, "Each ship gets a different pattern, rolled now."),
            };
            for (int i = 1; i <= 7; i++)
                options.Add(new InquiryElement(i.ToString(), "Pattern " + i, null, true, "Every ship with pattern " + i + "."));
            string note = Config.Sail1 != null && Config.Sail1 == Config.Sail2
                ? "Note: both sail colours are the same, so the pattern will not show."
                : "Pick the sail design.";
            Show("Sail pattern", note, options, id =>
            {
                if (!int.TryParse(id, out int p))
                    return;
                Config.Pattern = p;
                if (p == 0)
                    Paint.Randomize();
                Apply();
            });
        }

        private static void Apply()
        {
            Config.Save();
            int n = Paint.EnforcePattern();
            Paint.DirtyAll();
            Paint.RefreshPort();
            Debug.Print("[FleetLivery] Applied: hull " + Config.ToText(Config.Hull) + ", sails " + Config.ToText(Config.Sail1)
                + "/" + Config.ToText(Config.Sail2) + ", pattern " + Config.Pattern + " (" + n + " ship(s) got the new pattern).");
            ShowMain();
        }
    }
}
