using System.Collections.Generic;
using HarmonyLib;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.Engine;
using TaleWorlds.MountAndBlade;

namespace FleetLivery
{
    // The main hull mesh has no "auto_factor_color" tag, so besides the tagged meshes the wood
    // meshes are also painted by shader and material name (see IsHullWood). The colour multiplies the texture.
    internal static partial class Paint
    {
        private static void EntityPostfix(Ship ship, GameEntity __result)
        {
            try
            {
                if (__result != null && IsMine(ship))
                    PaintHull(__result.WeakEntity, false, ShipLiveries.For(ship).Hull);
            }
            catch
            {
            }
        }

        private static void RefreshPostfix(WeakGameEntity shipEntity, Ship ship)
        {
            try
            {
                if (shipEntity.IsValid && IsMine(ship))
                    PaintHull(shipEntity, true, ShipLiveries.For(ship).Hull);
            }
            catch
            {
            }
        }

        private static void MissionPostfix(object shipAssignment, MissionObject __result)
        {
            try
            {
                if (__result == null || shipAssignment == null)
                    return;
                Ship ship = Traverse.Create(shipAssignment).Property("ShipOrigin").GetValue() as Ship;
                if (IsMine(ship))
                    PaintHull(__result.GameEntity, false, ShipLiveries.For(ship).Hull);
            }
            catch
            {
            }
        }

        private static void AssignerPostfix(ColorAssigner __instance)
        {
            try
            {
                if (_mine.Count == 0)
                    return;
                WeakGameEntity e = __instance.GameEntity;
                if (_mine.TryGetValue(e.Root.Pointer, out uint hull))
                    e.SetColorToAllMeshesWithTagRecursive(hull, "auto_factor_color");
            }
            catch
            {
            }
        }

        // restore = the entity may already be painted (map reuses it, live port refresh): with "original" put the prefab colours back
        public static void PaintHull(WeakGameEntity root, bool restore, uint? hull)
        {
            if (!root.IsValid)
                return;
            var all = new List<WeakGameEntity> { root };
            root.GetChildrenRecursive(ref all);
            if (hull == null)
            {
                _mine.Remove(root.Pointer);
                if (!restore)
                    return;
                foreach (WeakGameEntity e in all)
                    e.GetFirstScriptOfType<ColorAssigner>()?.SetColor(e);
                SetWood(all, 0xFFFFFFFF);
                return;
            }
            if (_mine.Count > 400)
                _mine.Clear();
            _mine[root.Pointer] = hull.Value;
            root.SetColorToAllMeshesWithTagRecursive(hull.Value, "auto_factor_color");
            SetWood(all, hull.Value);
        }

        // Hull wood is found two ways:
        // 1) The material uses the "ship_hull" shader. War Sails made it for hull wood, and it covers
        //    the hull and deck of most ships (galley/meditlight/round_ship wood, ship_plank_a/b, cog_floor,
        //    catship_ground_planks, drakkar_floor_*, ship_*_deck_a, sturgian_heavy_floor...). Ship mods
        //    that use it get painted too. Decals, metal, rust, ornaments and ropes on it are skipped.
        // 2) By name, for hull wood on the plain pbr shaders: cog/trade_cog/catship _outside_planks,
        //    drakkar/sturgian _side_planks, cog_plank, ship_knarr_plank_a, oars, roofs.
        // Every shader here multiplies the albedo by the mesh factor colour (Shaders/Sources/standart.rsh),
        // so they all tint the same way. Left out: lanterns/props atlas (lights_*), shields, sails, iron.
        private static readonly Dictionary<string, bool> _woodCache = new Dictionary<string, bool>();

        private static bool IsHullWood(Material mat)
        {
            string name = mat?.Name;
            if (string.IsNullOrEmpty(name))
                return false;
            if (_woodCache.TryGetValue(name, out bool wood))
                return wood;
            wood = IsHullWoodName(name);
            if (!wood && !IsHullExtra(name))
            {
                try
                {
                    wood = mat.GetShader()?.Name == "ship_hull";
                }
                catch
                {
                }
            }
            _woodCache[name] = wood;
            return wood;
        }

        private static bool IsHullWoodName(string mat)
        {
            return mat.Contains("ship_wood") || mat.Contains("dromon_wood") || mat.StartsWith("ship_plank")
                || mat.Contains("oar_wood") || mat.Contains("roof_wood")
                || mat.Contains("outside_planks") || mat.Contains("side_planks") || mat.Contains("cog_plank")
                || (mat.StartsWith("ship_") && mat.Contains("_plank_")) || mat.StartsWith("plank_ship")
                || mat.Contains("ground_planks") || mat.Contains("floor_planks") || mat.Contains("floor_fine")
                || mat == "cog_floor" || mat == "sturgian_heavy_floor"
                || (mat.StartsWith("ship_") && mat.EndsWith("_deck_a"));
        }

        // Parts that sit on the ship_hull shader but are not plain wood
        private static bool IsHullExtra(string mat)
        {
            return mat.Contains("decal") || mat.Contains("metal") || mat.Contains("rust") || mat.Contains("iron")
                || mat.Contains("ornament") || mat.Contains("stake") || mat.Contains("prototype");
        }

        private static void SetWood(List<WeakGameEntity> all, uint color)
        {
            foreach (WeakGameEntity e in all)
            {
                for (int i = 0; i < e.MultiMeshComponentCount; i++)
                {
                    MetaMesh mm = e.GetMetaMesh(i);
                    if (mm == null)
                        continue;
                    for (int j = 0; j < mm.MeshCount; j++)
                    {
                        Mesh m = mm.GetMeshAtIndex(j);
                        if (m != null && IsHullWood(m.GetMaterial()))
                            m.Color = color;
                    }
                }
            }
        }
    }
}
