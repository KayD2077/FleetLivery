using System;
using System.Collections.Generic;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Library;

namespace FleetLivery
{
    // One complete set of choices: hull, both sail colours and the sail design.
    // null colour = the game's own colour, Pattern 0 = leave the ship's design as it is.
    internal struct Livery
    {
        public uint? Hull, Sail1, Sail2;
        public int Pattern;

        // the fleet livery lives in Config (livery.txt)
        public static Livery Fleet => new Livery { Hull = Config.Hull, Sail1 = Config.Sail1, Sail2 = Config.Sail2, Pattern = Config.Pattern };

        public void ToFleet()
        {
            Config.Hull = Hull; Config.Sail1 = Sail1; Config.Sail2 = Sail2; Config.Pattern = Pattern;
        }

        // A random livery from the board's palette: hull, two different sail colours and a design
        public static Livery Rolled(Random rng)
        {
            var pal = LiveryVM.Palette;
            uint C(int i) => Config.ParseColor(pal[i].hex).Value;
            int s1 = rng.Next(pal.Length), s2 = rng.Next(pal.Length - 1);
            if (s2 >= s1)
                s2++;
            return new Livery { Hull = C(rng.Next(pal.Length)), Sail1 = C(s1), Sail2 = C(s2), Pattern = rng.Next(1, 8) };
        }

        public bool Same(Livery o) => Hull == o.Hull && Sail1 == o.Sail1 && Sail2 == o.Sail2 && Pattern == o.Pattern;

        public string Save() => Config.ToText(Hull) + "," + Config.ToText(Sail1) + "," + Config.ToText(Sail2) + "," + Pattern;

        public static bool TryLoad(string s, out Livery l)
        {
            l = default;
            string[] p = (s ?? "").Split(',');
            if (p.Length != 4 || !int.TryParse(p[3], out int pat))
                return false;
            l = new Livery { Hull = Config.ParseColor(p[0]), Sail1 = Config.ParseColor(p[1]), Sail2 = Config.ParseColor(p[2]), Pattern = Math.Max(0, Math.Min(7, pat)) };
            return true;
        }
    }

    // Ships with a livery of their own. Every other ship of the clan wears the fleet livery.
    // Kept in the save file (ShipLiveryBehavior), so each save remembers its own ships.
    internal static class ShipLiveries
    {
        private static readonly Dictionary<Ship, Livery> _own = new Dictionary<Ship, Livery>();

        public static int Count => _own.Count;

        public static bool Has(Ship ship) => ship != null && _own.ContainsKey(ship);

        public static Livery For(Ship ship) => ship != null && _own.TryGetValue(ship, out Livery l) ? l : Livery.Fleet;

        public static void Set(Ship ship, Livery l)
        {
            if (ship != null)
                _own[ship] = l;
        }

        public static void Remove(Ship ship)
        {
            if (ship != null)
                _own.Remove(ship);
        }

        public static void Clear() => _own.Clear();

        // "Random colours": every ship of the clan gets a livery of its own
        public static int RandomizeFleet()
        {
            var rng = new Random();
            int n = 0;
            foreach (MobileParty party in Paint.MyParties())
                foreach (Ship ship in party.Ships)
                {
                    _own[ship] = Livery.Rolled(rng);
                    n++;
                }
            return n;
        }

        public static Dictionary<Ship, Livery> Snapshot() => new Dictionary<Ship, Livery>(_own);

        public static void Restore(Dictionary<Ship, Livery> d)
        {
            if (d == null)
                return;
            _own.Clear();
            foreach (var kv in d)
                _own[kv.Key] = kv.Value;
        }

        // Only game types go into the save (a list of ships and a list of strings),
        // so the save still loads fine if the mod is removed.
        public static void Sync(IDataStore store)
        {
            List<Ship> ships = null;
            List<string> liveries = null;
            if (store.IsSaving)
            {
                ships = new List<Ship>();
                liveries = new List<string>();
                foreach (var kv in _own)
                {
                    if (!Paint.IsMine(kv.Key)) // sold, lost or sunk: forget it
                        continue;
                    ships.Add(kv.Key);
                    liveries.Add(kv.Value.Save());
                }
            }
            store.SyncData("FleetLivery_Ships", ref ships);
            store.SyncData("FleetLivery_Liveries", ref liveries);
            if (store.IsLoading)
            {
                _own.Clear();
                if (ships == null || liveries == null)
                    return;
                for (int i = 0; i < ships.Count && i < liveries.Count; i++)
                    if (ships[i] != null && Livery.TryLoad(liveries[i], out Livery l))
                        _own[ships[i]] = l;
                Debug.Print("[FleetLivery] " + _own.Count + " ship(s) with their own livery.");
            }
        }
    }

    internal class ShipLiveryBehavior : CampaignBehaviorBase
    {
        public ShipLiveryBehavior()
        {
            ShipLiveries.Clear(); // new campaign or a different save
        }

        public override void RegisterEvents()
        {
        }

        public override void SyncData(IDataStore dataStore)
        {
            try
            {
                ShipLiveries.Sync(dataStore);
            }
            catch (Exception e)
            {
                Debug.Print("[FleetLivery] Ship liveries not synced: " + e.Message);
            }
        }
    }
}
