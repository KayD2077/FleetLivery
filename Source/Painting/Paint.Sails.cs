using System;
using System.Collections;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Engine;
using TaleWorlds.MountAndBlade;
using TaleWorlds.ScreenSystem;

namespace FleetLivery
{
    // Sail colours come from Helpers.ShipHelper: TryGetSailColors (map, battle, one ship at a time) and
    // GetSailColorsForParty (port, one colour pair for the whole roster). Both are postfixed; in the port
    // the per-ship colours are then put in by PortSailPrefix, just before the ship is redrawn.
    internal static partial class Paint
    {
        // the game's own colours of the last party asked for (what "game default" means for a ship)
        private static ValueTuple<uint, uint> _partyOriginal;

        private static void SailPostfix(object shipOrigin, ref ValueTuple<uint, uint> sailColors, object captain, ref bool __result)
        {
            try
            {
                if (Campaign.Current == null || Clan.PlayerClan == null)
                    return;
                Livery l;
                if (shipOrigin is Ship ship && IsMine(ship))
                    l = ShipLiveries.For(ship);
                else if (captain is Agent cap && cap.Character is CharacterObject co && co.IsHero && co.HeroObject?.Clan == Clan.PlayerClan)
                    l = Livery.Fleet;
                else
                    return;
                if (l.Sail1 == null && l.Sail2 == null)
                    return;
                if (l.Sail1.HasValue) sailColors.Item1 = l.Sail1.Value;
                if (l.Sail2.HasValue) sailColors.Item2 = l.Sail2.Value;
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
                _partyOriginal = __result;
                if (Config.Sail1.HasValue) __result.Item1 = Config.Sail1.Value;
                if (Config.Sail2.HasValue) __result.Item2 = Config.Sail2.Value;
            }
            catch
            {
            }
        }

        // NavalDLCViewHelpers.ShipVisualHelper.RefreshShipVisuals(GameEntity, ..., sailColor1, sailColor2, ...),
        // called by the port for each ship with its party's colours.
        private static void PortSailPrefix(GameEntity shipEntity, ref uint sailColor1, ref uint sailColor2)
        {
            try
            {
                if (ShipLiveries.Count == 0 || shipEntity == null)
                    return;
                Ship ship = PortShipOf(shipEntity);
                if (ship == null || !ShipLiveries.Has(ship) || !IsMine(ship))
                    return;
                Livery l = ShipLiveries.For(ship);
                sailColor1 = l.Sail1 ?? _partyOriginal.Item1;
                sailColor2 = l.Sail2 ?? _partyOriginal.Item2;
            }
            catch
            {
            }
        }

        // ---------- port ship lookup ----------
        private static IDictionary PortShips(ScreenBase port) =>
            AccessTools.Field(port.GetType(), "_shipVisualInfos")?.GetValue(port) as IDictionary;

        private static GameEntity VisualOf(object info) =>
            info == null ? null : AccessTools.Field(info.GetType(), "VisualEntity")?.GetValue(info) as GameEntity;

        private static Ship PortShipOf(GameEntity entity)
        {
            if (!InPort(out ScreenBase port))
                return null;
            IDictionary infos = PortShips(port);
            if (infos == null)
                return null;
            foreach (DictionaryEntry de in infos)
                if (VisualOf(de.Value) == entity)
                    return de.Key as Ship;
            return null;
        }

        // The ship picked in the port's ship list, if it belongs to the player's clan
        public static Ship SelectedShip()
        {
            if (!InPort(out ScreenBase port))
                return null;
            try
            {
                object current = AccessTools.Field(port.GetType(), "_currentShipVisualInfo")?.GetValue(port);
                GameEntity entity = VisualOf(current);
                if (entity == null)
                    return null;
                Ship ship = PortShipOf(entity);
                return IsMine(ship) ? ship : null;
            }
            catch
            {
                return null;
            }
        }
    }
}
