using System;
using System.Collections;
using System.Collections.Generic;
using HarmonyLib;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade.Objects;
using TaleWorlds.ScreenSystem;

namespace FleetLivery
{
    // The port screen keeps its own ship entities. To preview a change they are rebuilt through the
    // screen's private RefreshShipVisuals, then repainted.
    internal static partial class Paint
    {
        public static bool InPort(out ScreenBase port)
        {
            port = ScreenManager.TopScreen;
            return port != null && port.GetType().Name == "GauntletPortScreen";
        }

        // Picks the next/previous ship in the port list, the same as the port's own Q / E keys
        // (PortVM.ExecuteSelectNextShip / ExecuteSelectPreviousShip). The port camera follows.
        public static void StepPortShip(bool next)
        {
            if (!InPort(out ScreenBase port))
                return;
            try
            {
                object vm = AccessTools.Field(port.GetType(), "_dataSource")?.GetValue(port);
                if (vm != null)
                    AccessTools.Method(vm.GetType(), next ? "ExecuteSelectNextShip" : "ExecuteSelectPreviousShip")?.Invoke(vm, null);
            }
            catch (Exception e)
            {
                Debug.Print("[FleetLivery] Could not change the port ship: " + e.Message);
            }
        }

        public static void RefreshPort()
        {
            if (!InPort(out ScreenBase port))
                return;
            try
            {
                Type t = port.GetType();
                var infos = AccessTools.Field(t, "_shipVisualInfos")?.GetValue(port) as IDictionary;
                var roots = new List<(WeakGameEntity root, Ship ship)>();
                if (infos != null)
                {
                    foreach (DictionaryEntry de in infos)
                    {
                        if (!(de.Key is Ship ship) || !IsMine(ship) || de.Value == null)
                            continue;
                        GameEntity ge = AccessTools.Field(de.Value.GetType(), "VisualEntity")?.GetValue(de.Value) as GameEntity;
                        if (ge == null)
                            continue;
                        ShipVisual sv = ge.GetFirstScriptOfType<ShipVisual>();
                        if (sv != null && SeedProp != null)
                            SeedProp.SetValue(sv, ship.RandomValue);
                        roots.Add((ge.WeakEntity, ship));
                    }
                }
                AccessTools.Method(t, "RefreshShipVisuals", Type.EmptyTypes)?.Invoke(port, null);
                foreach (var r in roots)
                    PaintHull(r.root, true, ShipLiveries.For(r.ship).Hull);
            }
            catch (Exception e)
            {
                Debug.Print("[FleetLivery] Port: " + e);
            }
        }
    }
}
