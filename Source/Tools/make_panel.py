# Builds GUI/Prefabs/FleetLiveryPanel.xml, the Paint Fleet window (a small wooden board left of the port's ship info).
# The wood itself is a photo, GUI/Textures/fleetlivery_board.png, baked by make_board.py at twice this size.
# Change the layout here, then run:
#     python make_panel.py
import os

W, H = 372, 702            # board size; make_board.py bakes the wood at 744x1404
LEFT, TOP = 130, 273       # position on a 1920x1080 UI (the game's frame sticks out ~12 px around it)
PAD = 20                   # inner margin left/right
IN = W - 2 * PAD           # usable width: 332
HALF = IN // 2 - 4         # two buttons side by side fill the row


# sel = the bool that lights the button up, or None for a plain button
def tab(text, sel, cmd, w, h, extra=''):
    sel_attr = f' IsSelected="@{sel}"' if sel else ''
    return f'''
<ButtonWidget DoNotPassEventsToChildren="true" UpdateChildrenStates="true" WidthSizePolicy="Fixed" HeightSizePolicy="Fixed" SuggestedWidth="{w}" SuggestedHeight="{h}" MarginLeft="2" MarginRight="2" Brush="FleetLivery.Tab"{sel_attr} Command.Click="{cmd}"{extra}>
  <Children>
    <TextWidget WidthSizePolicy="StretchToParent" HeightSizePolicy="StretchToParent" Brush="FleetLivery.ButtonText" Text="{text}" />
  </Children>
</ButtonWidget>'''


# One colour row (Hull / Sail / Sail detail): the whole row is a button that picks what the palette paints
def partrow(label, sel, cmd, color, text):
    return f'''
<ButtonWidget DoNotPassEventsToChildren="true" UpdateChildrenStates="true" WidthSizePolicy="StretchToParent" HeightSizePolicy="Fixed" SuggestedHeight="38" MarginTop="3" Brush="FleetLivery.Tab" IsSelected="@{sel}" Command.Click="{cmd}">
  <Children>
    <TextWidget WidthSizePolicy="Fixed" HeightSizePolicy="StretchToParent" SuggestedWidth="110" MarginLeft="12" Brush="FleetLivery.Label" Text="{label}" />
    <Widget WidthSizePolicy="Fixed" HeightSizePolicy="Fixed" SuggestedWidth="104" SuggestedHeight="28" HorizontalAlignment="Right" VerticalAlignment="Center" MarginRight="90">
      <Children>
        <BrushWidget WidthSizePolicy="StretchToParent" HeightSizePolicy="StretchToParent" MarginLeft="3" MarginRight="3" MarginTop="3" MarginBottom="3" Brush="FleetLivery.Swatch" Brush.Color="@{color}" />
        <Widget WidthSizePolicy="StretchToParent" HeightSizePolicy="StretchToParent" Sprite="WhiteFrame_9" Color="#C8A050FF" />
      </Children>
    </Widget>
    <TextWidget WidthSizePolicy="Fixed" HeightSizePolicy="StretchToParent" SuggestedWidth="82" HorizontalAlignment="Right" MarginRight="6" Brush="FleetLivery.Value" Text="@{text}" />
  </Children>
</ButtonWidget>'''


def slider(label, prop, text, tint):
    return f'''
<ListPanel WidthSizePolicy="CoverChildren" HeightSizePolicy="CoverChildren" HorizontalAlignment="Center">
  <Children>
    <TextWidget WidthSizePolicy="Fixed" HeightSizePolicy="Fixed" SuggestedWidth="24" SuggestedHeight="36" VerticalAlignment="Center" Brush="FleetLivery.Heading" Brush.FontColor="{tint}" Text="{label}" />
    <Widget WidthSizePolicy="Fixed" HeightSizePolicy="Fixed" SuggestedWidth="250" SuggestedHeight="36" VerticalAlignment="Center">
      <Children>
        <SliderWidget Id="Slider" WidthSizePolicy="Fixed" HeightSizePolicy="Fixed" SuggestedWidth="212" SuggestedHeight="36" HorizontalAlignment="Center" VerticalAlignment="Center" Filler="Filler" Handle="SliderHandle" MinValueFloat="0" MaxValueFloat="255" ValueFloat="@{prop}" IsDiscrete="true" UpdateValueOnScroll="false">
          <Children>
            <Widget WidthSizePolicy="Fixed" HeightSizePolicy="Fixed" SuggestedWidth="228" SuggestedHeight="32" HorizontalAlignment="Center" VerticalAlignment="Center" Sprite="SPGeneral\\SPOptions\\standart_slider_canvas" IsEnabled="false" />
            <Widget Id="Filler" WidthSizePolicy="Fixed" HeightSizePolicy="Fixed" SuggestedWidth="216" SuggestedHeight="29" VerticalAlignment="Center" Sprite="SPGeneral\\SPOptions\\standart_slider_fill" Color="{tint}" ClipContents="true">
              <Children>
                <Widget WidthSizePolicy="Fixed" HeightSizePolicy="Fixed" SuggestedWidth="216" SuggestedHeight="29" HorizontalAlignment="Left" VerticalAlignment="Center" Sprite="SPGeneral\\SPOptions\\standart_slider_fill" Color="{tint}" />
              </Children>
            </Widget>
            <Widget WidthSizePolicy="Fixed" HeightSizePolicy="Fixed" SuggestedWidth="250" SuggestedHeight="52" HorizontalAlignment="Center" VerticalAlignment="Center" Sprite="SPGeneral\\SPOptions\\standart_slider_frame" IsEnabled="false" />
            <ImageWidget Id="SliderHandle" WidthSizePolicy="Fixed" HeightSizePolicy="Fixed" SuggestedWidth="13" SuggestedHeight="34" HorizontalAlignment="Left" VerticalAlignment="Center" Brush="SPOptions.Slider.Handle" DoNotAcceptEvents="true" />
          </Children>
        </SliderWidget>
      </Children>
    </Widget>
    <TextWidget WidthSizePolicy="Fixed" HeightSizePolicy="Fixed" SuggestedWidth="46" SuggestedHeight="36" VerticalAlignment="Center" Brush="FleetLivery.Value" Text="@{text}" />
  </Children>
</ListPanel>'''


def bigbutton(text, brush, cmd, w):
    return f'''
<ButtonWidget DoNotPassEventsToChildren="true" WidthSizePolicy="Fixed" HeightSizePolicy="Fixed" SuggestedWidth="{w}" SuggestedHeight="44" MarginLeft="2" MarginRight="2" Brush="{brush}" Command.Click="{cmd}">
  <Children>
    <TextWidget WidthSizePolicy="StretchToParent" HeightSizePolicy="StretchToParent" Brush="Popup.Button.Text" Text="{text}" />
  </Children>
</ButtonWidget>'''


def divider(extra=''):
    return f'<Widget WidthSizePolicy="StretchToParent" HeightSizePolicy="Fixed" SuggestedHeight="16" Sprite="StdAssets\\\\Popup\\\\divider"{extra} />'


xml = f'''<Prefab>
  <!-- Fleet Livery: the Paint Fleet window, a wooden deck board made from a photo of deck planks and the game's own sprites. Built by Source/Tools/make_panel.py: edit the script rather than this file. -->
  <Window>
    <!-- DoNotAcceptEvents: the empty screen around the board lets the mouse through, so the port camera still turns and zooms -->
    <Widget WidthSizePolicy="StretchToParent" HeightSizePolicy="StretchToParent" DoNotAcceptEvents="true">
      <Children>

        <Widget Id="Board" WidthSizePolicy="Fixed" HeightSizePolicy="Fixed" SuggestedWidth="{W}" SuggestedHeight="{H}" HorizontalAlignment="Left" VerticalAlignment="Top" MarginLeft="{LEFT}" MarginTop="{TOP}">
          <Children>

            <!-- drop shadow -->
            <Widget WidthSizePolicy="StretchToParent" HeightSizePolicy="StretchToParent" PositionXOffset="8" PositionYOffset="10" Sprite="BlankWhiteSquare_9" Color="#000000FF" AlphaFactor="0.45" />

            <!-- the board: a photo of real deck planks with forged nails (CC0, see make_board.py) -->
            <TextureWidget WidthSizePolicy="StretchToParent" HeightSizePolicy="StretchToParent" TextureProviderName="FleetLiveryBoardTexture" />

            <!-- the game's popup frame -->
            <Widget WidthSizePolicy="StretchToParent" HeightSizePolicy="StretchToParent" Sprite="frame_9" ExtendLeft="18" ExtendTop="18" ExtendRight="18" ExtendBottom="18" IsEnabled="false" />

            <ListPanel WidthSizePolicy="StretchToParent" HeightSizePolicy="StretchToParent" MarginLeft="{PAD}" MarginRight="{PAD}" MarginTop="14" StackLayout.LayoutMethod="VerticalTopToBottom">
              <Children>

                <!-- title with anchors -->
                <ListPanel WidthSizePolicy="CoverChildren" HeightSizePolicy="CoverChildren" HorizontalAlignment="Center">
                  <Children>
                    <Widget WidthSizePolicy="Fixed" HeightSizePolicy="Fixed" SuggestedWidth="32" SuggestedHeight="32" VerticalAlignment="Center" Sprite="Map\\anchor" Color="#E8C878FF" />
                    <TextWidget WidthSizePolicy="CoverChildren" HeightSizePolicy="Fixed" SuggestedHeight="44" MarginLeft="10" MarginRight="10" VerticalAlignment="Center" Brush="FleetLivery.Title" Text="Fleet Livery" />
                    <Widget WidthSizePolicy="Fixed" HeightSizePolicy="Fixed" SuggestedWidth="32" SuggestedHeight="32" VerticalAlignment="Center" Sprite="Map\\anchor" Color="#E8C878FF" />
                  </Children>
                </ListPanel>

                <!-- the ship on the board: the arrows change the ship in the port itself (its Q / E) -->
                <ListPanel WidthSizePolicy="StretchToParent" HeightSizePolicy="CoverChildren" MarginTop="4">
                  <Children>
{tab("&lt;", None, "ExecutePrevShip", 36, 34)}
                    <TextWidget WidthSizePolicy="StretchToParent" HeightSizePolicy="Fixed" SuggestedHeight="34" Brush="FleetLivery.Heading" Brush.TextHorizontalAlignment="Center" Text="@ShipName" />
{tab("&gt;", None, "ExecuteNextShip", 36, 34)}
{tab("Random", None, "ExecuteRandomShip", 86, 34)}
                  </Children>
                </ListPanel>
                <TextWidget WidthSizePolicy="StretchToParent" HeightSizePolicy="Fixed" SuggestedHeight="22" MarginTop="2" Brush="FleetLivery.Subtitle" Text="@StatusText" />
                {divider()}

                <!-- the three colours: click a row, then pick its colour below -->
{partrow("Hull", "IsHullTab", "ExecuteHullTab", "HullColor", "HullText")}
{partrow("Sail", "IsSail1Tab", "ExecuteSail1Tab", "Sail1Color", "Sail1Text")}
{partrow("Sail detail", "IsSail2Tab", "ExecuteSail2Tab", "Sail2Color", "Sail2Text")}

                <!-- sail design -->
                <ListPanel WidthSizePolicy="StretchToParent" HeightSizePolicy="CoverChildren" MarginTop="4">
                  <Children>
                    <TextWidget WidthSizePolicy="Fixed" HeightSizePolicy="Fixed" SuggestedWidth="72" SuggestedHeight="38" MarginLeft="8" Brush="FleetLivery.Label" Text="Design" />
                    <NavigatableGridWidget DataSource="{{Patterns}}" WidthSizePolicy="CoverChildren" HeightSizePolicy="CoverChildren" VerticalAlignment="Center" ColumnCount="7" DefaultCellWidth="36" DefaultCellHeight="38" LayoutImp="GridLayout">
                      <ItemTemplate>
                        <ButtonWidget DoNotPassEventsToChildren="true" UpdateChildrenStates="true" WidthSizePolicy="Fixed" HeightSizePolicy="Fixed" SuggestedWidth="34" SuggestedHeight="34" HorizontalAlignment="Center" VerticalAlignment="Center" Brush="FleetLivery.Tab" IsSelected="@IsSelected" Command.Click="ExecuteSelect">
                          <Children>
                            <TextWidget WidthSizePolicy="StretchToParent" HeightSizePolicy="StretchToParent" Brush="FleetLivery.ButtonText" Text="@Name" />
                          </Children>
                        </ButtonWidget>
                      </ItemTemplate>
                    </NavigatableGridWidget>
                  </Children>
                </ListPanel>
                {divider(' MarginTop="2"')}

                <!-- colour picker for the row picked above: palette or custom -->
                <ListPanel WidthSizePolicy="CoverChildren" HeightSizePolicy="CoverChildren" HorizontalAlignment="Center">
                  <Children>
{tab("Palette", "IsPaletteMode", "ExecutePaletteMode", HALF, 30)}
{tab("Custom colour", "IsCustomMode", "ExecuteCustomMode", HALF, 30)}
                  </Children>
                </ListPanel>

                <!-- the IsVisible sits on a wrapper: on the grid itself it would be looked up in {{Presets}}, not in the board's VM -->
                <Widget WidthSizePolicy="StretchToParent" HeightSizePolicy="CoverChildren" MarginTop="6" IsVisible="@IsPaletteMode">
                  <Children>
                    <NavigatableGridWidget DataSource="{{Presets}}" WidthSizePolicy="CoverChildren" HeightSizePolicy="CoverChildren" HorizontalAlignment="Center" ColumnCount="8" DefaultCellWidth="41" DefaultCellHeight="38" LayoutImp="GridLayout">
                      <ItemTemplate>
                        <ButtonWidget DoNotPassEventsToChildren="true" UpdateChildrenStates="true" WidthSizePolicy="Fixed" HeightSizePolicy="Fixed" SuggestedWidth="38" SuggestedHeight="34" HorizontalAlignment="Center" VerticalAlignment="Center" Brush="FleetLivery.SwatchFrame" IsSelected="@IsSelected" Command.Click="ExecuteSelect">
                          <Children>
                            <BrushWidget WidthSizePolicy="StretchToParent" HeightSizePolicy="StretchToParent" MarginLeft="4" MarginRight="4" MarginTop="4" MarginBottom="4" Brush="FleetLivery.Swatch" Brush.Color="@Color" />
                            <TextWidget WidthSizePolicy="StretchToParent" HeightSizePolicy="StretchToParent" Brush="FleetLivery.Note" Text="Off" IsVisible="@IsDefault" />
                            <HintWidget DataSource="{{Hint}}" WidthSizePolicy="StretchToParent" HeightSizePolicy="StretchToParent" Command.HoverBegin="ExecuteBeginHint" Command.HoverEnd="ExecuteEndHint" IsEnabled="false" />
                          </Children>
                        </ButtonWidget>
                      </ItemTemplate>
                    </NavigatableGridWidget>
                  </Children>
                </Widget>

                <ListPanel WidthSizePolicy="StretchToParent" HeightSizePolicy="CoverChildren" MarginTop="6" StackLayout.LayoutMethod="VerticalTopToBottom" IsVisible="@IsCustomMode">
                  <Children>
                    <ListPanel WidthSizePolicy="CoverChildren" HeightSizePolicy="CoverChildren" HorizontalAlignment="Center">
                      <Children>
                        <Widget WidthSizePolicy="Fixed" HeightSizePolicy="Fixed" SuggestedWidth="80" SuggestedHeight="34" VerticalAlignment="Center">
                          <Children>
                            <BrushWidget WidthSizePolicy="StretchToParent" HeightSizePolicy="StretchToParent" MarginLeft="3" MarginRight="3" MarginTop="3" MarginBottom="3" Brush="FleetLivery.Swatch" Brush.Color="@PreviewColor" />
                            <Widget WidthSizePolicy="StretchToParent" HeightSizePolicy="StretchToParent" Sprite="WhiteFrame_9" Color="#C8A050FF" />
                          </Children>
                        </Widget>
                        <TextWidget WidthSizePolicy="Fixed" HeightSizePolicy="Fixed" SuggestedWidth="50" SuggestedHeight="34" MarginLeft="10" VerticalAlignment="Center" Brush="FleetLivery.Label" Text="Hex" />
                        <Widget WidthSizePolicy="Fixed" HeightSizePolicy="Fixed" SuggestedWidth="150" SuggestedHeight="36" VerticalAlignment="Center" Sprite="General\\CharacterCreation\\name_input_area">
                          <Children>
                            <EditableTextWidget WidthSizePolicy="StretchToParent" HeightSizePolicy="StretchToParent" MarginLeft="10" MarginRight="10" Brush="FleetLivery.Input" Text="@HexText" />
                          </Children>
                        </Widget>
                      </Children>
                    </ListPanel>
{slider("R", "Red", "RedText", "#E05A4AFF")}
{slider("G", "Green", "GreenText", "#6CC860FF")}
{slider("B", "Blue", "BlueText", "#5A8AE8FF")}
                  </Children>
                </ListPanel>

              </Children>
            </ListPanel>

            <!-- bottom: whole-fleet shortcuts, then cancel / apply, every row filled edge to edge -->
            <ListPanel WidthSizePolicy="StretchToParent" HeightSizePolicy="CoverChildren" VerticalAlignment="Bottom" MarginLeft="{PAD}" MarginRight="{PAD}" MarginBottom="12" StackLayout.LayoutMethod="VerticalTopToBottom">
              <Children>
                {divider()}
                <ListPanel WidthSizePolicy="CoverChildren" HeightSizePolicy="CoverChildren" HorizontalAlignment="Center">
                  <Children>
{tab("Copy to all ships", None, "ExecuteCopyToAll", HALF, 32)}
{tab("Random for all", None, "ExecuteRandomFleet", HALF, 32)}
                  </Children>
                </ListPanel>
                <ListPanel WidthSizePolicy="CoverChildren" HeightSizePolicy="CoverChildren" HorizontalAlignment="Center" MarginTop="4">
                  <Children>
{bigbutton("Cancel", "Popup.Cancel.Button.NineGrid", "ExecuteCancel", HALF)}
{bigbutton("Apply", "Popup.Done.Button.NineGrid", "ExecuteApply", HALF)}
                  </Children>
                </ListPanel>
              </Children>
            </ListPanel>

            <!-- optional support link: in the top corner, away from every other button; asks before opening the browser.
                 Last child, so it sits on top of the content lists and gets the clicks. -->
            <ButtonWidget DoNotPassEventsToChildren="true" UpdateChildrenStates="true" WidthSizePolicy="Fixed" HeightSizePolicy="Fixed" SuggestedWidth="76" SuggestedHeight="26" HorizontalAlignment="Right" VerticalAlignment="Top" MarginTop="4" MarginRight="6" Brush="FleetLivery.Tab" Command.Click="ExecuteSupport">
              <Children>
                <TextWidget WidthSizePolicy="StretchToParent" HeightSizePolicy="StretchToParent" Brush="FleetLivery.ButtonText" Brush.FontSize="15" Text="Support" />
              </Children>
            </ButtonWidget>

          </Children>
        </Widget>

      </Children>
    </Widget>
  </Window>
</Prefab>
'''
out = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..', 'GUI', 'Prefabs', 'FleetLiveryPanel.xml')
open(out, 'w', encoding='utf-8', newline='\n').write(xml)
print('Written', os.path.normpath(out))
