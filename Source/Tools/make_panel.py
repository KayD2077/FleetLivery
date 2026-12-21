# Builds GUI/Prefabs/FleetLiveryPanel.xml, the wooden livery board.
# The wood itself is a photo, GUI/Textures/fleetlivery_board.png, baked by make_board.py.
# Change the layout here, then run:
#     python make_panel.py
import os
W, H = 515, 740

def slider(label, prop, text, tint):
    return f'''
<ListPanel WidthSizePolicy="CoverChildren" HeightSizePolicy="CoverChildren" HorizontalAlignment="Center" MarginTop="2">
  <Children>
    <TextWidget WidthSizePolicy="Fixed" HeightSizePolicy="Fixed" SuggestedWidth="30" SuggestedHeight="40" VerticalAlignment="Center" Brush="FleetLivery.Heading" Brush.FontColor="{tint}" Text="{label}" />
    <Widget WidthSizePolicy="Fixed" HeightSizePolicy="Fixed" SuggestedWidth="340" SuggestedHeight="40" VerticalAlignment="Center">
      <Children>
        <SliderWidget Id="Slider" WidthSizePolicy="Fixed" HeightSizePolicy="Fixed" SuggestedWidth="287" SuggestedHeight="40" HorizontalAlignment="Center" VerticalAlignment="Center" Filler="Filler" Handle="SliderHandle" MinValueFloat="0" MaxValueFloat="255" ValueFloat="@{prop}" IsDiscrete="true" UpdateValueOnScroll="false">
          <Children>
            <Widget WidthSizePolicy="Fixed" HeightSizePolicy="Fixed" SuggestedWidth="308" SuggestedHeight="36" HorizontalAlignment="Center" VerticalAlignment="Center" Sprite="SPGeneral\\SPOptions\\standart_slider_canvas" IsEnabled="false" />
            <Widget Id="Filler" WidthSizePolicy="Fixed" HeightSizePolicy="Fixed" SuggestedWidth="293" SuggestedHeight="33" VerticalAlignment="Center" Sprite="SPGeneral\\SPOptions\\standart_slider_fill" Color="{tint}" ClipContents="true">
              <Children>
                <Widget WidthSizePolicy="Fixed" HeightSizePolicy="Fixed" SuggestedWidth="293" SuggestedHeight="33" HorizontalAlignment="Left" VerticalAlignment="Center" Sprite="SPGeneral\\SPOptions\\standart_slider_fill" Color="{tint}" />
              </Children>
            </Widget>
            <Widget WidthSizePolicy="Fixed" HeightSizePolicy="Fixed" SuggestedWidth="340" SuggestedHeight="60" HorizontalAlignment="Center" VerticalAlignment="Center" Sprite="SPGeneral\\SPOptions\\standart_slider_frame" IsEnabled="false" />
            <ImageWidget Id="SliderHandle" WidthSizePolicy="Fixed" HeightSizePolicy="Fixed" SuggestedWidth="14" SuggestedHeight="38" HorizontalAlignment="Left" VerticalAlignment="Center" Brush="SPOptions.Slider.Handle" DoNotAcceptEvents="true" />
          </Children>
        </SliderWidget>
      </Children>
    </Widget>
    <TextWidget WidthSizePolicy="Fixed" HeightSizePolicy="Fixed" SuggestedWidth="52" SuggestedHeight="40" VerticalAlignment="Center" Brush="FleetLivery.Value" Text="@{text}" />
  </Children>
</ListPanel>'''

# sel = the bool that lights the button up, or None for a plain button
def tab(text, sel, cmd, w=134, h=42, extra=''):
    sel_attr = f' IsSelected="@{sel}"' if sel else ''
    return f'''
<ButtonWidget DoNotPassEventsToChildren="true" UpdateChildrenStates="true" WidthSizePolicy="Fixed" HeightSizePolicy="Fixed" SuggestedWidth="{w}" SuggestedHeight="{h}" MarginLeft="3" MarginRight="3" Brush="FleetLivery.Tab"{sel_attr} Command.Click="{cmd}"{extra}>
  <Children>
    <TextWidget WidthSizePolicy="StretchToParent" HeightSizePolicy="StretchToParent" Brush="FleetLivery.ButtonText" Text="{text}" />
  </Children>
</ButtonWidget>'''

# One colour row (Hull / Sail / Sail detail): the whole row is a button that picks what the palette paints
def partrow(label, sel, cmd, color, text):
    return f'''
<ButtonWidget DoNotPassEventsToChildren="true" UpdateChildrenStates="true" WidthSizePolicy="StretchToParent" HeightSizePolicy="Fixed" SuggestedHeight="44" MarginTop="3" Brush="FleetLivery.Tab" IsSelected="@{sel}" Command.Click="{cmd}">
  <Children>
    <TextWidget WidthSizePolicy="Fixed" HeightSizePolicy="StretchToParent" SuggestedWidth="160" MarginLeft="12" Brush="FleetLivery.Label" Text="{label}" />
    <Widget WidthSizePolicy="Fixed" HeightSizePolicy="Fixed" SuggestedWidth="150" SuggestedHeight="32" HorizontalAlignment="Right" VerticalAlignment="Center" MarginRight="120">
      <Children>
        <BrushWidget WidthSizePolicy="StretchToParent" HeightSizePolicy="StretchToParent" MarginLeft="3" MarginRight="3" MarginTop="3" MarginBottom="3" Brush="FleetLivery.Swatch" Brush.Color="@{color}" />
        <Widget WidthSizePolicy="StretchToParent" HeightSizePolicy="StretchToParent" Sprite="WhiteFrame_9" Color="#C8A050FF" />
      </Children>
    </Widget>
    <TextWidget WidthSizePolicy="Fixed" HeightSizePolicy="StretchToParent" SuggestedWidth="110" HorizontalAlignment="Right" MarginRight="8" Brush="FleetLivery.Value" Text="@{text}" />
  </Children>
</ButtonWidget>'''

def bigbutton(text, brush, cmd):
    return f'''
<ButtonWidget DoNotPassEventsToChildren="true" WidthSizePolicy="Fixed" HeightSizePolicy="Fixed" SuggestedWidth="136" SuggestedHeight="50" MarginLeft="5" MarginRight="5" Brush="{brush}" Command.Click="{cmd}">
  <Children>
    <TextWidget WidthSizePolicy="StretchToParent" HeightSizePolicy="StretchToParent" Brush="Popup.Button.Text" Text="{text}" />
  </Children>
</ButtonWidget>'''

xml = f'''<Prefab>
  <!-- Fleet Livery panel: a wooden deck board made from a photo of deck planks and the game's own sprites. Built by Source/Tools/make_panel.py: edit the script rather than this file. -->
  <Window>
    <!-- DoNotAcceptEvents: the empty screen around the board lets the mouse through, so the port camera still turns and zooms -->
    <Widget WidthSizePolicy="StretchToParent" HeightSizePolicy="StretchToParent" DoNotAcceptEvents="true">
      <Children>

        <Widget Id="Board" WidthSizePolicy="Fixed" HeightSizePolicy="Fixed" SuggestedWidth="{W}" SuggestedHeight="{H}" HorizontalAlignment="Left" VerticalAlignment="Top" MarginLeft="110" MarginTop="256">
          <Children>

            <!-- drop shadow -->
            <Widget WidthSizePolicy="StretchToParent" HeightSizePolicy="StretchToParent" PositionXOffset="10" PositionYOffset="12" Sprite="BlankWhiteSquare_9" Color="#000000FF" AlphaFactor="0.45" />

            <!-- the board: a photo of real deck planks with forged nails (CC0, see make_board.py) -->
            <TextureWidget WidthSizePolicy="StretchToParent" HeightSizePolicy="StretchToParent" TextureProviderName="FleetLiveryBoardTexture" />

            <!-- darken the middle a little so the text reads well -->
            <Widget WidthSizePolicy="StretchToParent" HeightSizePolicy="StretchToParent" MarginLeft="22" MarginRight="22" MarginTop="140" MarginBottom="110" Sprite="BlankWhiteSquare_9" Color="#120A04FF" AlphaFactor="0.18" />

            <!-- the game's popup frame -->
            <Widget WidthSizePolicy="StretchToParent" HeightSizePolicy="StretchToParent" Sprite="frame_9" ExtendLeft="18" ExtendTop="18" ExtendRight="18" ExtendBottom="18" IsEnabled="false" />

            <ListPanel WidthSizePolicy="StretchToParent" HeightSizePolicy="StretchToParent" MarginLeft="28" MarginRight="28" MarginTop="18" StackLayout.LayoutMethod="VerticalTopToBottom">
              <Children>

                <!-- title with anchors -->
                <ListPanel WidthSizePolicy="CoverChildren" HeightSizePolicy="CoverChildren" HorizontalAlignment="Center">
                  <Children>
                    <Widget WidthSizePolicy="Fixed" HeightSizePolicy="Fixed" SuggestedWidth="40" SuggestedHeight="40" VerticalAlignment="Center" Sprite="Map\\anchor" Color="#E8C878FF" />
                    <TextWidget WidthSizePolicy="CoverChildren" HeightSizePolicy="Fixed" SuggestedHeight="48" MarginLeft="14" MarginRight="14" VerticalAlignment="Center" Brush="FleetLivery.Title" Text="Fleet Livery" />
                    <Widget WidthSizePolicy="Fixed" HeightSizePolicy="Fixed" SuggestedWidth="40" SuggestedHeight="40" VerticalAlignment="Center" Sprite="Map\\anchor" Color="#E8C878FF" />
                  </Children>
                </ListPanel>
                <!-- the ship on the board: the arrows change the ship in the port itself (its Q / E) -->
                <ListPanel WidthSizePolicy="StretchToParent" HeightSizePolicy="CoverChildren" MarginTop="2">
                  <Children>
{tab("&lt;", None, "ExecutePrevShip", 44, 40)}
                    <TextWidget WidthSizePolicy="StretchToParent" HeightSizePolicy="Fixed" SuggestedHeight="40" Brush="FleetLivery.Heading" Brush.TextHorizontalAlignment="Center" Text="@ShipName" />
{tab("&gt;", None, "ExecuteNextShip", 44, 40)}
{tab("Random", None, "ExecuteRandomShip", 96, 40)}
                  </Children>
                </ListPanel>
                <TextWidget WidthSizePolicy="StretchToParent" HeightSizePolicy="Fixed" SuggestedHeight="24" MarginTop="2" Brush="FleetLivery.Subtitle" Text="@StatusText" />
                <Widget WidthSizePolicy="StretchToParent" HeightSizePolicy="Fixed" SuggestedHeight="23" Sprite="StdAssets\\Popup\\divider" />

                <!-- the three colours: click a row, then pick its colour below -->
{partrow("Hull", "IsHullTab", "ExecuteHullTab", "HullColor", "HullText")}
{partrow("Sail", "IsSail1Tab", "ExecuteSail1Tab", "Sail1Color", "Sail1Text")}
{partrow("Sail detail", "IsSail2Tab", "ExecuteSail2Tab", "Sail2Color", "Sail2Text")}

                <!-- sail design -->
                <ListPanel WidthSizePolicy="StretchToParent" HeightSizePolicy="CoverChildren" MarginTop="4">
                  <Children>
                    <TextWidget WidthSizePolicy="Fixed" HeightSizePolicy="Fixed" SuggestedWidth="120" SuggestedHeight="44" MarginLeft="12" Brush="FleetLivery.Label" Text="Design" />
                    <NavigatableGridWidget DataSource="{{Patterns}}" WidthSizePolicy="CoverChildren" HeightSizePolicy="CoverChildren" VerticalAlignment="Center" ColumnCount="7" DefaultCellWidth="46" DefaultCellHeight="44" LayoutImp="GridLayout">
                      <ItemTemplate>
                        <ButtonWidget DoNotPassEventsToChildren="true" UpdateChildrenStates="true" WidthSizePolicy="Fixed" HeightSizePolicy="Fixed" SuggestedWidth="42" SuggestedHeight="38" HorizontalAlignment="Center" VerticalAlignment="Center" Brush="FleetLivery.Tab" IsSelected="@IsSelected" Command.Click="ExecuteSelect">
                          <Children>
                            <TextWidget WidthSizePolicy="StretchToParent" HeightSizePolicy="StretchToParent" Brush="FleetLivery.ButtonText" Text="@Name" />
                          </Children>
                        </ButtonWidget>
                      </ItemTemplate>
                    </NavigatableGridWidget>
                  </Children>
                </ListPanel>
                <Widget WidthSizePolicy="StretchToParent" HeightSizePolicy="Fixed" SuggestedHeight="23" Sprite="StdAssets\\Popup\\divider" />

                <!-- colour picker for the row picked above: palette or custom -->
                <ListPanel WidthSizePolicy="CoverChildren" HeightSizePolicy="CoverChildren" HorizontalAlignment="Center">
                  <Children>
{tab("Palette", "IsPaletteMode", "ExecutePaletteMode", 140, 32)}
{tab("Custom colour", "IsCustomMode", "ExecuteCustomMode", 160, 32)}
                  </Children>
                </ListPanel>

                <!-- the IsVisible sits on a wrapper: on the grid itself it would be looked up in {{Presets}}, not in the board's VM -->
                <Widget WidthSizePolicy="StretchToParent" HeightSizePolicy="CoverChildren" MarginTop="6" IsVisible="@IsPaletteMode">
                  <Children>
                <NavigatableGridWidget DataSource="{{Presets}}" WidthSizePolicy="CoverChildren" HeightSizePolicy="CoverChildren" HorizontalAlignment="Center" ColumnCount="8" DefaultCellWidth="56" DefaultCellHeight="46" LayoutImp="GridLayout">
                  <ItemTemplate>
                    <ButtonWidget DoNotPassEventsToChildren="true" UpdateChildrenStates="true" WidthSizePolicy="Fixed" HeightSizePolicy="Fixed" SuggestedWidth="52" SuggestedHeight="40" HorizontalAlignment="Center" VerticalAlignment="Center" Brush="FleetLivery.SwatchFrame" IsSelected="@IsSelected" Command.Click="ExecuteSelect">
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
                        <Widget WidthSizePolicy="Fixed" HeightSizePolicy="Fixed" SuggestedWidth="90" SuggestedHeight="40" VerticalAlignment="Center">
                          <Children>
                            <BrushWidget WidthSizePolicy="StretchToParent" HeightSizePolicy="StretchToParent" MarginLeft="3" MarginRight="3" MarginTop="3" MarginBottom="3" Brush="FleetLivery.Swatch" Brush.Color="@PreviewColor" />
                            <Widget WidthSizePolicy="StretchToParent" HeightSizePolicy="StretchToParent" Sprite="WhiteFrame_9" Color="#C8A050FF" />
                          </Children>
                        </Widget>
                        <TextWidget WidthSizePolicy="Fixed" HeightSizePolicy="Fixed" SuggestedWidth="60" SuggestedHeight="40" MarginLeft="14" VerticalAlignment="Center" Brush="FleetLivery.Label" Text="Hex" />
                        <Widget WidthSizePolicy="Fixed" HeightSizePolicy="Fixed" SuggestedWidth="170" SuggestedHeight="40" VerticalAlignment="Center" Sprite="General\\CharacterCreation\\name_input_area">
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

            <!-- bottom: whole-fleet shortcuts, then cancel / apply -->
            <ListPanel WidthSizePolicy="StretchToParent" HeightSizePolicy="CoverChildren" VerticalAlignment="Bottom" MarginBottom="10" StackLayout.LayoutMethod="VerticalTopToBottom">
              <Children>
                <Widget WidthSizePolicy="StretchToParent" HeightSizePolicy="Fixed" SuggestedHeight="23" MarginLeft="30" MarginRight="30" Sprite="StdAssets\\Popup\\divider" />
                <ListPanel WidthSizePolicy="CoverChildren" HeightSizePolicy="CoverChildren" HorizontalAlignment="Center">
                  <Children>
{tab("Copy to all ships", None, "ExecuteCopyToAll", 210, 34)}
{tab("Random for all ships", None, "ExecuteRandomFleet", 210, 34)}
                  </Children>
                </ListPanel>
                <ListPanel WidthSizePolicy="CoverChildren" HeightSizePolicy="CoverChildren" HorizontalAlignment="Center" MarginTop="6">
                  <Children>
{bigbutton("Cancel", "Popup.Cancel.Button.NineGrid", "ExecuteCancel")}
{bigbutton("Apply", "Popup.Done.Button.NineGrid", "ExecuteApply")}
                  </Children>
                </ListPanel>
                <!-- optional support link: only opens the browser when clicked -->
                <ButtonWidget DoNotPassEventsToChildren="true" UpdateChildrenStates="true" WidthSizePolicy="Fixed" HeightSizePolicy="Fixed" SuggestedWidth="320" SuggestedHeight="34" HorizontalAlignment="Center" MarginTop="6" Brush="FleetLivery.Tab" Command.Click="ExecuteSupport">
                  <Children>
                    <TextWidget WidthSizePolicy="StretchToParent" HeightSizePolicy="StretchToParent" Brush="FleetLivery.ButtonText" Text="Support Fleet Livery on Ko-fi" />
                  </Children>
                </ButtonWidget>
              </Children>
            </ListPanel>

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
