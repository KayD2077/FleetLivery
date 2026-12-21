using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.MountAndBlade;

namespace FleetLivery
{
    // Sail colours come from Helpers.ShipHelper: TryGetSailColors (map, battle) and
    // GetSailColorsForParty (port). Both are postfixed to return the player's colours for their clan.
    internal static partial class Paint
    {
        private static void SailPostfix(object shipOrigin, ref ValueTuple<uint, uint> sailColors, object captain, ref bool __result)
        {
            try
            {
                if (Config.Sail1 == null && Config.Sail2 == null)
                    return;
                if (Campaign.Current == null || Clan.PlayerClan == null)
                    return;
                bool mine;
                if (captain is Agent cap && cap.Character is CharacterObject co && co.IsHero)
                    mine = co.HeroObject?.Clan == Clan.PlayerClan;
                else
                    mine = shipOrigin is Ship ship && IsMine(ship);
                if (!mine)
                    return;
                if (Config.Sail1.HasValue) sailColors.Item1 = Config.Sail1.Value;
                if (Config.Sail2.HasValue) sailColors.Item2 = Config.Sail2.Value;
                __result = true;
            }
            catch
            {
            }
        }

        private static void PartySailPostfix(PartyBase party, ref ValueTuple<uint, uint> __result)
        {
            try
            {
                if (!IsMineParty(party))
                    return;
                if (Config.Sail1.HasValue) __result.Item1 = Config.Sail1.Value;
                if (Config.Sail2.HasValue) __result.Item2 = Config.Sail2.Value;
            }
            catch
            {
            }
        }
    }
}
