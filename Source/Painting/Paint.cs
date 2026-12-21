using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Party.PartyComponents;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade.Objects;

namespace FleetLivery
{
    // Entry point of the painting code. The class is split by topic:
    //   Paint.cs          - Harmony patch registration, "is this ship mine?"
    //   Paint.Sails.cs    - sail colours
    //   Paint.Hull.cs     - hull colour
    //   Paint.Pattern.cs  - sail design (pattern seed)
    //   Paint.Port.cs     - live refresh of the ships shown in the port screen
    internal static partial class Paint
    {
        private static readonly HashSet<UIntPtr> _mine = new HashSet<UIntPtr>();
        private static readonly PropertyInfo RandomValueProp = typeof(Ship).GetProperty(nameof(Ship.RandomValue));
        private static readonly PropertyInfo SeedProp = typeof(ShipVisual).GetProperty(nameof(ShipVisual.Seed));

        public static void Patch(Harmony h)
        {
            void Try(string target, string postfix)
            {
                try
                {
                    MethodBase m = AccessTools.Method(target);
                    if (m == null)
                    {
                        Debug.Print("[FleetLivery] " + target + " not found.");
                        return;
                    }
                    h.Patch(m, postfix: new HarmonyMethod(typeof(Paint), postfix));
                }
                catch (Exception e)
                {
                    Debug.Print("[FleetLivery] " + target + ": " + e.Message);
                }
            }
            Try("Helpers.ShipHelper:TryGetSailColors", nameof(SailPostfix));
            Try("Helpers.ShipHelper:GetSailColorsForParty", nameof(PartySailPostfix));
            Try("NavalDLC.View.NavalDLCViewHelpers+ShipVisualHelper:GetShipEntity", nameof(EntityPostfix));
            Try("NavalDLC.View.NavalDLCViewHelpers+ShipVisualHelper:GetShipEntityForCampaign", nameof(EntityPostfix));
            Try("NavalDLC.MissionShipFactory:CreateMissionShip", nameof(MissionPostfix));
            Try("TaleWorlds.MountAndBlade.ColorAssigner:OnInit", nameof(AssignerPostfix));
            try
            {
                Type helper = AccessTools.TypeByName("NavalDLC.View.NavalDLCViewHelpers+ShipVisualHelper");
                MethodInfo refresh = null;
                if (helper != null)
                    foreach (MethodInfo mi in helper.GetMethods(BindingFlags.Public | BindingFlags.Static))
                        if (mi.Name == "RefreshShipVisuals" && mi.GetParameters().Length == 3 && mi.GetParameters()[1].ParameterType == typeof(Ship))
                            refresh = mi;
                if (refresh != null)
                    h.Patch(refresh, postfix: new HarmonyMethod(typeof(Paint), nameof(RefreshPostfix)));
                else
                    Debug.Print("[FleetLivery] RefreshShipVisuals not found.");
            }
            catch (Exception e)
            {
                Debug.Print("[FleetLivery] RefreshShipVisuals: " + e.Message);
            }
        }

        // ---------- ownership ----------
        public static bool IsMineParty(PartyBase p) =>
            p != null && Campaign.Current != null && Clan.PlayerClan != null
            && (p == PartyBase.MainParty || p.Owner?.Clan == Clan.PlayerClan || p.LeaderHero?.Clan == Clan.PlayerClan);

        public static bool IsMine(Ship ship) => ship != null && IsMineParty(ship.Owner);

        public static IEnumerable<MobileParty> MyParties()
        {
            if (MobileParty.MainParty != null)
                yield return MobileParty.MainParty;
            Clan clan = Clan.PlayerClan;
            if (clan?.WarPartyComponents == null)
                yield break;
            foreach (WarPartyComponent w in clan.WarPartyComponents)
            {
                MobileParty p = w?.MobileParty;
                if (p != null && p != MobileParty.MainParty && p.IsActive)
                    yield return p;
            }
        }
    }
}
