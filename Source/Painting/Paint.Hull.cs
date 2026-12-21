using System.Collections.Generic;
using HarmonyLib;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.Engine;
using TaleWorlds.MountAndBlade;

namespace FleetLivery
{
    // The main hull mesh has no "auto_factor_color" tag, so besides the tagged meshes the wood
    // meshes are also painted by material name (see IsHullWood). The colour multiplies the texture.
    internal static partial class Paint
    {
        private static void EntityPostfix(Ship ship, GameEntity __result)
        {
            try
            {
                if (__result != null && IsMine(ship))
                    PaintHull(__result.WeakEntity, false);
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
                    PaintHull(shipEntity, true);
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
                    PaintHull(__result.GameEntity, false);
            }
            catch
            {
            }
        }

        private static void AssignerPostfix(ColorAssigner __instance)
        {
            try
            {
                if (_mine.Count == 0 || Config.Hull == null)
                    return;
                WeakGameEntity e = __instance.GameEntity;
                if (_mine.Contains(e.Root.Pointer))
                    e.SetColorToAllMeshesWithTagRecursive(Config.Hull.Value, "auto_factor_color");
            }
            catch
            {
            }
        }

        // restore = the entity may already be painted (map reuses it, live port refresh): with "original" put the prefab colours back
        public static void PaintHull(WeakGameEntity root, bool restore)
        {
            if (!root.IsValid)
                return;
            var all = new List<WeakGameEntity> { root };
            root.GetChildrenRecursive(ref all);
            if (Config.Hull == null)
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
            _mine.Add(root.Pointer);
            root.SetColorToAllMeshesWithTagRecursive(Config.Hull.Value, "auto_factor_color");
            SetWood(all, Config.Hull.Value);
        }

        // Left out: ropes (plank_stake*), deck floor (plank_b/d/end), metal, decals, shields, windows, figureheads.
        private static bool IsHullWood(string mat)
        {
            if (string.IsNullOrEmpty(mat))
                return false;
            return mat.Contains("ship_wood") || mat.Contains("dromon_wood") || mat.StartsWith("ship_plank")
                || mat.Contains("oar_wood") || mat.Contains("roof_wood");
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
                        if (m != null && IsHullWood(m.GetMaterial()?.Name))
                            m.Color = color;
                    }
                }
            }
        }
    }
}
