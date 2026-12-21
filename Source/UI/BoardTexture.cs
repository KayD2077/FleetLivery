using System.IO;
using TaleWorlds.GauntletUI;
using TaleWorlds.ModuleManager;
using TaleWorlds.TwoDimension;
using EngineTexture = TaleWorlds.Engine.Texture;
using UITexture = TaleWorlds.TwoDimension.Texture;

namespace FleetLivery
{
    // Supplies GUI/Textures/fleetlivery_board.png (the photographic wooden board) to the panel.
    // Gauntlet finds texture providers by class name, so the prefab uses
    //     <TextureWidget TextureProviderName="FleetLiveryBoardTexture" />
    // The name is prefixed with the mod name so it can't clash with another mod's provider.
    // The PNG is baked by Source/Tools/make_board.py.
    public sealed class FleetLiveryBoardTexture : TextureProvider
    {
        private const string FileName = "fleetlivery_board.png";
        private static UITexture _cached;

        protected override UITexture OnGetTextureForRender(TwoDimensionContext context, string name)
        {
            if (_cached != null)
                return _cached;

            string folder = Path.Combine(ModuleHelper.GetModuleFullPath("FleetLivery"), "GUI", "Textures");
            EngineTexture texture = EngineTexture.LoadTextureFromPath(FileName, folder);
            if (texture == null || !texture.IsValid)
                return null;   // no board picture: the panel still works, just without the wood

            _cached = new UITexture(new TaleWorlds.Engine.GauntletUI.EngineTexture(texture));
            return _cached;
        }
    }
}
