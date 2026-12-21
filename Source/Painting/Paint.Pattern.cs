using System;
using System.Collections.Generic;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;

namespace FleetLivery
{
    // SailVisual picks the design with new Random(ship.RandomValue).Next(7).
    // Setting RandomValue (private setter) to a matching seed gives every ship the chosen design.
    internal static partial class Paint
    {
        private static readonly Dictionary<int, int> _seeds = new Dictionary<int, int>();

        // First seed whose new Random(seed).Next(7) gives the wanted index (same maths as SailVisual)
        public static int SeedFor(int pattern)
        {
            if (_seeds.TryGetValue(pattern, out int s0))
                return s0;
            int idx = pattern - 1;
            for (int s = 1000; s < 1000000; s++)
                if (new Random(s).Next(7) == idx)
                {
                    _seeds[pattern] = s;
                    return s;
                }
            return 1000;
        }

        private static bool SetSeed(Ship ship, int seed)
        {
            if (RandomValueProp == null || ship.RandomValue == seed)
                return false;
            RandomValueProp.SetValue(ship, seed);
            ship.UpdateVersionNo();
            return true;
        }

        // Fixed pattern: every ship the same. Called on the map every 3 s and after each menu choice.
        public static int EnforcePattern()
        {
            if (Config.Pattern <= 0)
                return 0;
            int seed = SeedFor(Config.Pattern), n = 0;
            foreach (MobileParty party in MyParties())
            {
                bool dirty = false;
                foreach (Ship ship in party.Ships)
                    if (SetSeed(ship, seed)) { dirty = true; n++; }
                if (dirty)
                    party.SetNavalVisualAsDirty();
            }
            return n;
        }

        // "Random": each ship gets a rolled pattern once
        public static void Randomize()
        {
            var rng = new Random();
            foreach (MobileParty party in MyParties())
            {
                foreach (Ship ship in party.Ships)
                    SetSeed(ship, rng.Next(1000, 1000000));
                party.SetNavalVisualAsDirty();
            }
        }

        // Snapshot of every ship's pattern seed, so Cancel in the panel can put things back exactly
        public static Dictionary<Ship, int> SnapshotSeeds()
        {
            var d = new Dictionary<Ship, int>();
            foreach (MobileParty party in MyParties())
                foreach (Ship ship in party.Ships)
                    d[ship] = ship.RandomValue;
            return d;
        }

        public static void RestoreSeeds(Dictionary<Ship, int> seeds)
        {
            if (seeds == null)
                return;
            foreach (var kv in seeds)
                SetSeed(kv.Key, kv.Value);
            DirtyAll();
        }

        public static void DirtyAll()
        {
            foreach (MobileParty party in MyParties())
                if (party.Ships.Count > 0)
                    party.SetNavalVisualAsDirty();
        }
    }
}
