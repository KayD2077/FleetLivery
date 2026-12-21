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

def tab(text, sel, cmd, w=134, h=42, extra=''):
    return f'''
<ButtonWidget DoNotPassEventsToChildren="true" UpdateChildrenStates="true" WidthSizePolicy="Fixed" HeightSizePolicy="Fixed" SuggestedWidth="{w}" SuggestedHeight="{h}" MarginLeft="3" MarginRight="3" Brush="FleetLivery.Tab" IsSelected="@{sel}" Command.Click="{cmd}"{extra}>
  <Children>
    <TextWidget WidthSizePolicy="StretchToParent" HeightSizePolicy="StretchToParent" Brush="FleetLivery.ButtonText" Text="{text}" />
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
                <!-- what is being painted: the whole fleet or the ship picked in the port list -->
                <ListPanel WidthSizePolicy="CoverChildren" HeightSizePolicy="CoverChildren" HorizontalAlignment="Center">
                  <Children>
{tab("This ship", "IsShipScope", "ExecuteShipScope", 132, 34, ' IsEnabled="@CanPickShip"')}
{tab("Whole fleet", "IsFleetScope", "ExecuteFleetScope", 132, 34)}
{tab("Follow fleet", "IsFleetScope", "ExecuteFollowFleet", 132, 34, ' IsVisible="@HasOwnLivery"')}
{tab("Random colours", "IsShipScope", "ExecuteRandomFleet", 132, 34, ' IsVisible="@IsFleetScope"')}
                  </Children>
                </ListPanel>
                <TextWidget WidthSizePolicy="StretchToParent" HeightSizePolicy="Fixed" SuggestedHeight="24" MarginTop="2" Brush="FleetLivery.Subtitle" Text="@ScopeText" />
                <Widget WidthSizePolicy="StretchToParent" HeightSizePolicy="Fixed" SuggestedHeight="23" Sprite="StdAssets\\Popup\\divider" />

                <!-- tabs -->
                <ListPanel WidthSizePolicy="CoverChildren" HeightSizePolicy="CoverChildren" HorizontalAlignment="Center" MarginTop="4">
                  <Children>
{tab("Hull", "IsHullTab", "ExecuteHullTab", 88)}
{tab("Sail", "IsSail1Tab", "ExecuteSail1Tab", 88)}
{tab("Sail pattern", "IsSail2Tab", "ExecuteSail2Tab", 140)}
{tab("Design", "IsPatternTab", "ExecutePatternTab", 108)}
                  </Children>
                </ListPanel>

                <!-- ===== colour page ===== -->
                <ListPanel WidthSizePolicy="StretchToParent" HeightSizePolicy="CoverChildren" MarginTop="10" StackLayout.LayoutMethod="VerticalTopToBottom" IsVisible="@IsColorTab">
                  <Children>
                    <TextWidget WidthSizePolicy="StretchToParent" HeightSizePolicy="Fixed" SuggestedHeight="22" Brush="FleetLivery.Note" Text="@TabHint" />

                    <ListPanel WidthSizePolicy="CoverChildren" HeightSizePolicy="CoverChildren" HorizontalAlignment="Center" MarginTop="8">
                      <Children>
                        <!-- big preview -->
                        <Widget WidthSizePolicy="Fixed" HeightSizePolicy="Fixed" SuggestedWidth="190" SuggestedHeight="92" VerticalAlignment="Center">
                          <Children>
                            <BrushWidget WidthSizePolicy="StretchToParent" HeightSizePolicy="StretchToParent" MarginLeft="4" MarginRight="4" MarginTop="4" MarginBottom="4" Brush="FleetLivery.Swatch" Brush.Color="@PreviewColor" />
                            <TextWidget WidthSizePolicy="StretchToParent" HeightSizePolicy="StretchToParent" Brush="FleetLivery.Value" Text="Game default" IsVisible="@IsDefault" />
                            <Widget WidthSizePolicy="StretchToParent" HeightSizePolicy="StretchToParent" Sprite="WhiteFrame_9" Color="#C8A050FF" />
                          </Children>
                        </Widget>
                        <!-- hex code + game default -->
                        <ListPanel WidthSizePolicy="CoverChildren" HeightSizePolicy="CoverChildren" MarginLeft="20" VerticalAlignment="Center" StackLayout.LayoutMethod="VerticalTopToBottom">
                          <Children>
                            <TextWidget WidthSizePolicy="Fixed" HeightSizePolicy="Fixed" SuggestedWidth="190" SuggestedHeight="22" Brush="FleetLivery.Label" Text="Hex colour" />
                            <Widget WidthSizePolicy="Fixed" HeightSizePolicy="Fixed" SuggestedWidth="190" SuggestedHeight="40" Sprite="General\\CharacterCreation\\name_input_area">
                              <Children>
                                <EditableTextWidget WidthSizePolicy="StretchToParent" HeightSizePolicy="StretchToParent" MarginLeft="10" MarginRight="10" Brush="FleetLivery.Input" Text="@HexText" />
                              </Children>
                            </Widget>
                            <ButtonWidget DoNotPassEventsToChildren="true" UpdateChildrenStates="true" WidthSizePolicy="Fixed" HeightSizePolicy="Fixed" SuggestedWidth="190" SuggestedHeight="34" MarginTop="4" Brush="FleetLivery.Tab" IsSelected="@IsDefault" Command.Click="ExecuteGameDefault">
                              <Children>
                                <TextWidget WidthSizePolicy="StretchToParent" HeightSizePolicy="StretchToParent" Brush="FleetLivery.ButtonText" Text="Game default" />
                              </Children>
                            </ButtonWidget>
                          </Children>
                        </ListPanel>
                      </Children>
                    </ListPanel>

                    <!-- RGB -->
{slider("R", "Red", "RedText", "#E05A4AFF")}
{slider("G", "Green", "GreenText", "#6CC860FF")}
{slider("B", "Blue", "BlueText", "#5A8AE8FF")}

                    <TextWidget WidthSizePolicy="StretchToParent" HeightSizePolicy="Fixed" SuggestedHeight="22" MarginTop="2" Brush="FleetLivery.Heading" Text="Palette" />
                    <NavigatableGridWidget DataSource="{{Presets}}" WidthSizePolicy="CoverChildren" HeightSizePolicy="CoverChildren" HorizontalAlignment="Center" ColumnCount="7" DefaultCellWidth="64" DefaultCellHeight="44" LayoutImp="GridLayout">
                      <ItemTemplate>
                        <ButtonWidget DoNotPassEventsToChildren="true" UpdateChildrenStates="true" WidthSizePolicy="Fixed" HeightSizePolicy="Fixed" SuggestedWidth="58" SuggestedHeight="38" HorizontalAlignment="Center" VerticalAlignment="Center" Brush="FleetLivery.SwatchFrame" IsSelected="@IsSelected" Command.Click="ExecuteSelect">
                          <Children>
                            <BrushWidget WidthSizePolicy="StretchToParent" HeightSizePolicy="StretchToParent" MarginLeft="4" MarginRight="4" MarginTop="4" MarginBottom="4" Brush="FleetLivery.Swatch" Brush.Color="@Color" />
                            <HintWidget DataSource="{{Hint}}" WidthSizePolicy="StretchToParent" HeightSizePolicy="StretchToParent" Command.HoverBegin="ExecuteBeginHint" Command.HoverEnd="ExecuteEndHint" IsEnabled="false" />
                          </Children>
                        </ButtonWidget>
                      </ItemTemplate>
                    </NavigatableGridWidget>
                  </Children>
                </ListPanel>

                <!-- ===== design (pattern) page ===== -->
                <ListPanel WidthSizePolicy="StretchToParent" HeightSizePolicy="CoverChildren" MarginTop="14" StackLayout.LayoutMethod="VerticalTopToBottom" IsVisible="@IsPatternTab">
                  <Children>
                    <TextWidget WidthSizePolicy="StretchToParent" HeightSizePolicy="Fixed" SuggestedHeight="30" Brush="FleetLivery.Heading" Brush.TextHorizontalAlignment="Center" Text="Sail design" />
                    <TextWidget WidthSizePolicy="StretchToParent" HeightSizePolicy="CoverChildren" MarginTop="4" MarginBottom="12" Brush="FleetLivery.Note" Text="@PatternNote" />

                    <!-- the two sail colours, side by side -->
                    <ListPanel WidthSizePolicy="CoverChildren" HeightSizePolicy="CoverChildren" HorizontalAlignment="Center" MarginBottom="16">
                      <Children>
                        <ListPanel WidthSizePolicy="CoverChildren" HeightSizePolicy="CoverChildren" StackLayout.LayoutMethod="VerticalTopToBottom" MarginRight="20">
                          <Children>
                            <TextWidget WidthSizePolicy="Fixed" HeightSizePolicy="Fixed" SuggestedWidth="140" SuggestedHeight="24" Brush="FleetLivery.Value" Text="Sail" />
                            <Widget WidthSizePolicy="Fixed" HeightSizePolicy="Fixed" SuggestedWidth="140" SuggestedHeight="56">
                              <Children>
                                <BrushWidget WidthSizePolicy="StretchToParent" HeightSizePolicy="StretchToParent" MarginLeft="3" MarginRight="3" MarginTop="3" MarginBottom="3" Brush="FleetLivery.Swatch" Brush.Color="@Sail1Color" />
                                <Widget WidthSizePolicy="StretchToParent" HeightSizePolicy="StretchToParent" Sprite="WhiteFrame_9" Color="#C8A050FF" />
                              </Children>
                            </Widget>
                          </Children>
                        </ListPanel>
                        <ListPanel WidthSizePolicy="CoverChildren" HeightSizePolicy="CoverChildren" StackLayout.LayoutMethod="VerticalTopToBottom" MarginLeft="20">
                          <Children>
                            <TextWidget WidthSizePolicy="Fixed" HeightSizePolicy="Fixed" SuggestedWidth="140" SuggestedHeight="24" Brush="FleetLivery.Value" Text="Pattern" />
                            <Widget WidthSizePolicy="Fixed" HeightSizePolicy="Fixed" SuggestedWidth="140" SuggestedHeight="56">
                              <Children>
                                <BrushWidget WidthSizePolicy="StretchToParent" HeightSizePolicy="StretchToParent" MarginLeft="3" MarginRight="3" MarginTop="3" MarginBottom="3" Brush="FleetLivery.Swatch" Brush.Color="@Sail2Color" />
                                <Widget WidthSizePolicy="StretchToParent" HeightSizePolicy="StretchToParent" Sprite="WhiteFrame_9" Color="#C8A050FF" />
                              </Children>
                            </Widget>
                          </Children>
                        </ListPanel>
                      </Children>
                    </ListPanel>

                    <NavigatableGridWidget DataSource="{{Patterns}}" WidthSizePolicy="CoverChildren" HeightSizePolicy="CoverChildren" HorizontalAlignment="Center" ColumnCount="4" DefaultCellWidth="112" DefaultCellHeight="58" LayoutImp="GridLayout">
                      <ItemTemplate>
                        <ButtonWidget DoNotPassEventsToChildren="true" UpdateChildrenStates="true" WidthSizePolicy="Fixed" HeightSizePolicy="Fixed" SuggestedWidth="106" SuggestedHeight="48" HorizontalAlignment="Center" VerticalAlignment="Center" Brush="FleetLivery.Tab" IsSelected="@IsSelected" Command.Click="ExecuteSelect">
                          <Children>
                            <TextWidget WidthSizePolicy="StretchToParent" HeightSizePolicy="StretchToParent" Brush="FleetLivery.ButtonText" Text="@Name" />
                          </Children>
                        </ButtonWidget>
                      </ItemTemplate>
                    </NavigatableGridWidget>
                    <TextWidget WidthSizePolicy="StretchToParent" HeightSizePolicy="CoverChildren" MarginTop="14" Brush="FleetLivery.Note" Text="Changes show on your ships behind this board as you pick them." />
                  </Children>
                </ListPanel>

              </Children>
            </ListPanel>

            <!-- bottom: summary + buttons -->
            <ListPanel WidthSizePolicy="StretchToParent" HeightSizePolicy="CoverChildren" VerticalAlignment="Bottom" MarginBottom="10" StackLayout.LayoutMethod="VerticalTopToBottom">
              <Children>
                <Widget WidthSizePolicy="StretchToParent" HeightSizePolicy="Fixed" SuggestedHeight="23" MarginLeft="30" MarginRight="30" Sprite="StdAssets\\Popup\\divider" />
                <TextWidget WidthSizePolicy="StretchToParent" HeightSizePolicy="Fixed" SuggestedHeight="26" Brush="FleetLivery.Note" Text="@Summary" />
                <ListPanel WidthSizePolicy="CoverChildren" HeightSizePolicy="CoverChildren" HorizontalAlignment="Center" MarginTop="6">
                  <Children>
{bigbutton("Reset", "Popup.Cancel.Button.NineGrid", "ExecuteReset")}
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
