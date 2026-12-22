using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.Engine.GauntletUI;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.ScreenSystem;

namespace FleetLivery
{
    // The wooden livery board shown over the port screen. Changes are previewed live on the ships;
    // Apply saves livery.txt, Cancel / Esc puts everything back as it was when the board opened.
    internal static class LiveryPanel
    {
        private static GauntletLayer _layer;
        private static GauntletMovieIdentifier _movie;
        private static LiveryVM _vm;
        private static ScreenBase _screen;

        // snapshot taken when the board opens
        private static uint? _hull, _sail1, _sail2;
        private static int _pattern;
        private static Dictionary<Ship, int> _seeds;
        private static Dictionary<Ship, Livery> _own;
        private static bool _touched;
        private static DateTime _nextShipCheck;

        private static bool _pending;

        // GauntletPortScreen._isControllingCamera (the port camera turns while it is true)
        private static FieldInfo _cameraFlag;
        private static bool _dragging;
        private static DateTime _lastChange;

        public static bool IsOpen => _layer != null;

        public static void Open()
        {
            if (IsOpen || !Paint.InPort(out ScreenBase port))
                return;
            try
            {
                _hull = Config.Hull; _sail1 = Config.Sail1; _sail2 = Config.Sail2; _pattern = Config.Pattern;
                _seeds = Paint.SnapshotSeeds();
                _own = ShipLiveries.Snapshot();
                _touched = false;

                _vm = new LiveryVM(OnChanged, Paint.SelectedShip());
                _layer = new GauntletLayer("FleetLivery", 400);
                _movie = _layer.LoadMovie("FleetLiveryPanel", _vm);
                _layer.InputRestrictions.SetInputRestrictions(true, InputUsageMask.All);
                _screen = port;
                _screen.AddLayer(_layer);
                _layer.IsFocusLayer = true;
                ScreenManager.TrySetFocus(_layer);
            }
            catch (Exception e)
            {
                Debug.Print("[FleetLivery] Board failed to open, using the simple menu: " + e);
                Cleanup();
                FallbackMenu.ShowMain();
            }
        }

        private static void OnChanged()
        {
            _pending = true;
            _touched = true;
            _lastChange = DateTime.UtcNow;
        }

        // Called every frame from SubModule while in the port
        public static void Tick()
        {
            if (!IsOpen)
                return;
            if (ScreenManager.TopScreen != _screen)
            {
                Close(false); // the port closed under us: keep the saved livery
                return;
            }
            if (TickCameraDrag())
                return;
            if (_layer.Input.IsKeyReleased(InputKey.Escape) && !InformationManager.IsAnyInquiryActive())
            {
                Close(false);
                return;
            }
            // follow the ship picked in the port list
            if (DateTime.UtcNow >= _nextShipCheck)
            {
                _nextShipCheck = DateTime.UtcNow.AddSeconds(0.3);
                _vm?.SetSelected(Paint.SelectedShip());
            }
            // preview once the slider has been still for a moment (rebuilding the ships is not free)
            if (_pending && (DateTime.UtcNow - _lastChange).TotalSeconds > 0.25)
            {
                _pending = false;
                Preview();
            }
        }

        // Keeps the board usable while the port camera is turned with the right mouse button.
        // true while the button is held (the board then leaves input alone).
        private static bool TickCameraDrag()
        {
            bool held = Input.IsKeyDown(InputKey.RightMouseButton);
            if (held)
            {
                // A drag that starts outside the board turns the camera: like the port's own UI, the board
                // stops asking for a visible cursor meanwhile, or the cursor fights the camera lock and shakes.
                if (!_dragging && Input.IsKeyPressed(InputKey.RightMouseButton) && !_layer.IsHitThisFrame)
                {
                    _dragging = true;
                    _layer.InputRestrictions.ResetInputRestrictions();
                }
            }
            else
            {
                if (_dragging)
                {
                    _dragging = false;
                    _layer.InputRestrictions.SetInputRestrictions(true, InputUsageMask.All);
                }
                // The port only stops turning (and frees the cursor) when its scene layer sees the button
                // come up, which it cannot see without the focus. Stop it ourselves once the button is up.
                if (_cameraFlag == null)
                    _cameraFlag = AccessTools.Field(_screen.GetType(), "_isControllingCamera");
                if (_cameraFlag != null && _cameraFlag.FieldType == typeof(bool) && (bool)_cameraFlag.GetValue(_screen))
                    _cameraFlag.SetValue(_screen, false);
                // the port screen moves the focus between its own layers: always take it back
                if (ScreenManager.FocusedLayer != _layer)
                {
                    _layer.IsFocusLayer = true;
                    ScreenManager.TrySetFocus(_layer);
                }
            }
            return held;
        }

        private static void Preview()
        {
            Paint.EnforcePattern();
            Paint.DirtyAll();
            Paint.RefreshPort();
        }

        public static void Close(bool apply)
        {
            if (!IsOpen)
                return;
            bool changed = _touched || Config.Hull != _hull || Config.Sail1 != _sail1 || Config.Sail2 != _sail2 || Config.Pattern != _pattern;
            if (apply)
            {
                Config.Save();
                Preview();
                InformationManager.DisplayMessage(new InformationMessage(ShipLiveries.Count > 0
                    ? "Fleet Livery: livery applied. Ships with their own livery are kept in your save file, so save the game to keep them."
                    : "Fleet Livery: livery applied to your fleet.", Color.FromUint(0xFFC8A040)));
                Debug.Print("[FleetLivery] Applied: hull " + Config.ToText(Config.Hull) + ", sails " + Config.ToText(Config.Sail1)
                    + "/" + Config.ToText(Config.Sail2) + ", pattern " + Config.Pattern + ".");
            }
            else if (changed)
            {
                Config.Hull = _hull; Config.Sail1 = _sail1; Config.Sail2 = _sail2; Config.Pattern = _pattern;
                ShipLiveries.Restore(_own);
                Paint.RestoreSeeds(_seeds);
                Preview();
            }
            Cleanup();
        }

        private static void Cleanup()
        {
            _pending = false;
            _dragging = false;
            try
            {
                if (_layer != null)
                {
                    if (_movie != null)
                        _layer.ReleaseMovie(_movie);
                    _layer.InputRestrictions.ResetInputRestrictions();
                    ScreenManager.TryLoseFocus(_layer);
                    _screen?.RemoveLayer(_layer);
                }
                _vm?.OnFinalize();
            }
            catch (Exception e)
            {
                Debug.Print("[FleetLivery] Board close: " + e.Message);
            }
            _layer = null; _movie = null; _vm = null; _screen = null; _seeds = null; _own = null;
        }
    }
}
