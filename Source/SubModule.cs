using System;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TaleWorlds.ScreenSystem;

namespace FleetLivery
{
    public class SubModule : MBSubModuleBase
    {
        private static Harmony _harmony;
        private ScreenBase _lastPort;
        private bool _hintShown;
        private object _lastCampaign;
        private DateTime _next;

        protected override void OnSubModuleLoad()
        {
            base.OnSubModuleLoad();
            Config.Load();
            try
            {
                _harmony = new Harmony("fleetlivery");
                Paint.Patch(_harmony);
                EnableButton();
                Debug.Print("[FleetLivery] Loaded: hull " + Config.ToText(Config.Hull) + ", sails " + Config.ToText(Config.Sail1)
                    + "/" + Config.ToText(Config.Sail2) + ", pattern " + Config.Pattern + ".");
            }
            catch (Exception e)
            {
                Debug.Print("[FleetLivery] Failed to apply: " + e);
            }
        }

        // per-ship liveries are kept in the save, through a campaign behaviour
        protected override void OnGameStart(Game game, IGameStarter gameStarterObject)
        {
            base.OnGameStart(game, gameStarterObject);
            try
            {
                if (gameStarterObject is CampaignGameStarter starter)
                    starter.AddBehavior(new ShipLiveryBehavior());
            }
            catch (Exception e)
            {
                Debug.Print("[FleetLivery] Ship liveries unavailable: " + e.Message);
            }
        }

        // separate method: if UIExtenderEx is missing only the button is lost, the P key still works
        private static void EnableButton()
        {
            try
            {
                var ui = Bannerlord.UIExtenderEx.UIExtender.Create("FleetLivery");
                ui.Register(typeof(SubModule).Assembly);
                ui.Enable();
            }
            catch (Exception e)
            {
                Debug.Print("[FleetLivery] Port button unavailable: " + e.Message);
            }
        }

        protected override void OnApplicationTick(float dt)
        {
            base.OnApplicationTick(dt);
            try
            {
                if (Campaign.Current == null)
                    return;
                LiveryPanel.Tick();

                if (Paint.InPort(out ScreenBase port))
                {
                    if (port != _lastPort)
                    {
                        _lastPort = port;
                        if (!_hintShown) // once per game session, not on every port visit
                        {
                            _hintShown = true;
                            InformationManager.DisplayMessage(new InformationMessage("Fleet Livery: use the Paint Fleet button (or press P) to paint your fleet.", Color.FromUint(0xFFC8A040)));
                        }
                    }
                    // not while typing in a text box (renaming a ship, for example)
                    bool typing = ScreenManager.FocusedLayer != null && ScreenManager.FocusedLayer.IsFocusedOnInput();
                    if (!typing && !LiveryPanel.IsOpen && !FallbackMenu.Open && !InformationManager.IsAnyInquiryActive() && Input.IsKeyPressed(InputKey.P))
                        LiveryPanel.Open();
                    return;
                }
                _lastPort = null;

                // on the map: redraw the fleet once after loading, and every 3 s keep the fixed pattern
                if (Mission.Current != null || MobileParty.MainParty == null || DateTime.UtcNow < _next)
                    return;
                _next = DateTime.UtcNow.AddSeconds(3);
                if (_lastCampaign != Campaign.Current)
                {
                    _lastCampaign = Campaign.Current;
                    Paint.DirtyAll();
                }
                Paint.EnforcePattern();
            }
            catch (Exception e)
            {
                Debug.Print("[FleetLivery] Tick: " + e.Message);
                _next = DateTime.UtcNow.AddSeconds(60);
            }
        }
    }
}
