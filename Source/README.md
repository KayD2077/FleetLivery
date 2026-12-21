# Fleet Livery – source

Colours of the player clan's ships (hull, sails, sail design), chosen from a board in the port screen.

## Layout

```
FleetLivery/
  SubModule.xml                  module manifest
  bin/Win64_Shipping_Client/     built DLL
  GUI/Brushes/FleetLivery.xml    fonts, text colours, tab and swatch styles
  GUI/Prefabs/FleetLiveryPanel.xml   the livery board (built by Tools/make_panel.py)
  GUI/Textures/fleetlivery_board.png the board's wood, a photo (built by Tools/make_board.py)
  Source/
    SubModule.cs                 start-up: Harmony, UIExtenderEx, per-frame tick
    Core/Config.cs               the player's choices + livery.txt load/save
    Core/Livery.cs               one livery (hull, sails, design); per-ship liveries kept in the save
    Painting/Paint*.cs           everything that changes how ships look (one partial class)
    UI/LiveryPanel.cs            opens/closes the board over the port screen, live preview
    UI/LiveryVM.cs               view model bound by the board
    UI/PortButton.cs             "Paint Fleet" button added to the port screen
    UI/FallbackMenu.cs           popup menu used only if the board fails to open
    UI/BoardTexture.cs           hands fleetlivery_board.png to the board
    Tools/make_panel.py          writes GUI/Prefabs/FleetLiveryPanel.xml
    Tools/make_board.py          bakes GUI/Textures/fleetlivery_board.png (planks + forged nails)
```

## How the painting works

| What | Where | How |
|---|---|---|
| Sail colours | `Paint.Sails.cs` | postfix on `Helpers.ShipHelper.TryGetSailColors` and `GetSailColorsForParty` |
| Hull colour | `Paint.Hull.cs` | postfixes on the ship entity builders (map, port, battle); colours meshes tagged `auto_factor_color` plus the wood materials listed in `IsHullWood` |
| Sail design | `Paint.Pattern.cs` | the game picks `new Random(ship.RandomValue).Next(7)`; the mod sets `RandomValue` to a seed that gives the chosen design |
| Port preview | `Paint.Port.cs` | rebuilds the port screen's ship entities and repaints them |
| Per-ship livery | `Livery.cs` | `ShipLiveries` maps a ship to its own livery, saved as a list of ships + a list of strings (game types only); ships without one wear the fleet livery from `livery.txt` |
| Ship arrows | `Paint.Port.cs` | `StepPortShip` calls the port's own `ExecuteSelectNextShip` / `ExecuteSelectPreviousShip` |

Every patch is a postfix, checks that the ship belongs to the player's clan, and does nothing on error.
If a target method is not found in a future game version, that patch is skipped and logged as `[FleetLivery] ... not found.`

## Common changes

- **Add a palette colour:** `Palette` at the top of `UI/LiveryVM.cs` (name + RRGGBB).
- **Paint more (or fewer) hull parts:** `IsHullWood` in `Painting/Paint.Hull.cs` (material names).
- **Change texts or colours of the board:** `GUI/Brushes/FleetLivery.xml`.
- **Change the board layout:** `Tools/make_panel.py`, then run `python make_panel.py`.
- **Default livery for new installs:** top of `Core/Config.cs` (`null` = the game's own colour).

## Building

Requires the .NET SDK. The project expects to sit in `Modules/FleetLivery/Source` inside the game folder
(`GameDir` in `FleetLivery.csproj`; change it if yours is elsewhere).

```
dotnet build FleetLivery.csproj -c Release
```

The DLL goes to `../bin/Win64_Shipping_Client/`. Close the game first, it locks the DLL.

## Dependencies

Native, SandBoxCore, SandBox, NavalDLC (War Sails), Bannerlord.Harmony, Bannerlord.UIExtenderEx.

## Credits

The board is made from CC0 photos from [Poly Haven](https://polyhaven.com): "Wood Floor Deck" by Dimitrios Savva (planks) and "Rusty Metal 03" (nail heads).
