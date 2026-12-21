using System;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.Core.ViewModelCollection.Information;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace FleetLivery
{
    // Data behind GUI/Prefabs/FleetLiveryPanel.xml. Every change goes straight into the livery being edited
    // (Config for the whole fleet, ShipLiveries for one ship) and LiveryPanel previews it on the ships;
    // Apply saves, Cancel restores the snapshot.
    public class LiveryVM : ViewModel
    {
        private enum Tab { Hull, Sail1, Sail2, Pattern }

        internal static readonly (string name, string hex)[] Palette =
        {
            ("Pure black", "000000"),
            ("Grained black", "1A1A1A"),
            ("Charcoal", "303030"),
            ("Iron grey", "5A5A5A"),
            ("Bone white", "E8E0D0"),
            ("Blood red", "6A0A0A"),
            ("Crimson", "A01020"),
            ("Wine", "4A0A1A"),
            ("Navy blue", "0A1A40"),
            ("Royal blue", "1A3A8A"),
            ("Dark green", "0A3A1A"),
            ("Gold", "C8A040"),
            ("Dark brown", "3A2410"),
            ("Royal purple", "3A1050"),
        };

        // shown in the preview while a channel uses the game's own colour
        private const uint DefaultLook = 0xFF8A6A48;

        private readonly Action _changed;
        private Tab _tab = Tab.Hull;
        private bool _sync;

        // null = editing the whole fleet, otherwise the ship being edited
        private Ship _ship;
        // the clan ship picked in the port list (null if none or not the player's)
        private Ship _selected;
        // "This ship" is the default; the whole fleet is only painted after clicking "Whole fleet"
        private bool _fleetChosen;

        private bool _isHullTab, _isSail1Tab, _isSail2Tab, _isPatternTab, _isColorTab, _isDefault;
        private bool _isFleetScope = true, _isShipScope, _canPickShip, _hasOwnLivery;
        private string _scopeText;
        private float _red, _green, _blue;
        private string _redText, _greenText, _blueText, _previewColor, _hexText, _tabHint, _summary, _patternNote, _sail1Color, _sail2Color;
        private MBBindingList<SwatchVM> _presets;
        private MBBindingList<PatternItemVM> _patterns;

        public LiveryVM(Action changed, Ship selected)
        {
            _changed = changed;
            _selected = selected;
            _ship = selected;
            Presets = new MBBindingList<SwatchVM>();
            foreach (var (name, hex) in Palette)
                Presets.Add(new SwatchVM(name, Config.ParseColor(hex).Value, PickPreset));
            Patterns = new MBBindingList<PatternItemVM>();
            Patterns.Add(new PatternItemVM("Random", 0, PickPattern));
            for (int i = 1; i <= 7; i++)
                Patterns.Add(new PatternItemVM("Design " + i, i, PickPattern));
            SetTab(Tab.Hull);
        }

        // ---------- the livery being edited ----------
        // A ship without its own livery shows the fleet's; its first change makes it its own.
        private Livery L => _ship == null ? Livery.Fleet : ShipLiveries.For(_ship);

        private void Store(Livery l)
        {
            if (_ship == null)
                l.ToFleet();
            else
                ShipLiveries.Set(_ship, l);
        }

        // ---------- channel helpers ----------
        private uint? Current
        {
            get
            {
                Livery l = L;
                switch (_tab)
                {
                    case Tab.Hull: return l.Hull;
                    case Tab.Sail1: return l.Sail1;
                    case Tab.Sail2: return l.Sail2;
                    default: return null;
                }
            }
            set
            {
                Livery l = L;
                switch (_tab)
                {
                    case Tab.Hull: l.Hull = value; break;
                    case Tab.Sail1: l.Sail1 = value; break;
                    case Tab.Sail2: l.Sail2 = value; break;
                    default: return;
                }
                Store(l);
            }
        }

        // Called by LiveryPanel when another ship is picked in the port list
        internal void SetSelected(Ship ship)
        {
            if (ship == _selected)
                return;
            _selected = ship;
            if (!_fleetChosen)
                _ship = ship; // keep editing "this ship", now the new one (the fleet only while none is picked)
            RefreshAll(true);
        }

        private static string NameOf(Ship ship)
        {
            string n = ship?.Name?.ToString();
            return string.IsNullOrEmpty(n) ? "this ship" : n;
        }

        private static string Css(uint c) => "#" + (c & 0xFFFFFF).ToString("X6") + "FF";

        private void SetTab(Tab t)
        {
            _tab = t;
            IsHullTab = t == Tab.Hull;
            IsSail1Tab = t == Tab.Sail1;
            IsSail2Tab = t == Tab.Sail2;
            IsPatternTab = t == Tab.Pattern;
            IsColorTab = t != Tab.Pattern;
            switch (t)
            {
                case Tab.Hull: TabHint = "The colour tints the wood: dark shades keep the grain visible."; break;
                case Tab.Sail1: TabHint = "Background colour of the sails."; break;
                case Tab.Sail2: TabHint = "Colour of the stripes and designs on the sails."; break;
            }
            RefreshAll(true);
        }

        // Pull everything from Config into the bindings. hex = also rewrite the code box.
        private void RefreshAll(bool hex)
        {
            _sync = true;
            Livery l = L;
            IsShipScope = _ship != null;
            IsFleetScope = _ship == null;
            CanPickShip = _selected != null;
            HasOwnLivery = ShipLiveries.Has(_ship);
            if (_ship == null)
                ScopeText = _selected == null
                    ? "Whole fleet. Select one of your ships to paint it alone."
                    : "Every ship, except those with their own livery.";
            else
                ScopeText = NameOf(_ship) + (HasOwnLivery ? ": own livery." : ": follows the fleet until you change it.");
            uint? c = Current;
            uint shown = c ?? DefaultLook;
            IsDefault = _tab != Tab.Pattern && c == null;
            Red = (shown >> 16) & 0xFF;
            Green = (shown >> 8) & 0xFF;
            Blue = shown & 0xFF;
            PreviewColor = Css(shown);
            if (hex)
                HexText = c == null ? "" : Config.ToText(c);
            foreach (SwatchVM s in Presets)
                s.IsSelected = c.HasValue && (s.Value & 0xFFFFFF) == (c.Value & 0xFFFFFF);
            foreach (PatternItemVM p in Patterns)
                p.IsSelected = p.Index == l.Pattern;
            Sail1Color = Css(l.Sail1 ?? 0xFFE8E0D0);
            Sail2Color = Css(l.Sail2 ?? 0xFF6A0A0A);
            PatternNote = l.Sail1.HasValue && l.Sail1 == l.Sail2
                ? "Both sail colours are the same, so the design will not show. Change \"Sail pattern\" to see it."
                : _ship != null
                    ? "Design for this ship only. \"Random\" rolls a new one for it."
                    : "Every ship of your clan gets the same design. \"Random\" gives each ship its own.";
            Summary = (_ship != null ? "This ship:  " : "")
                + "Hull " + Show(l.Hull) + "   ·   Sail " + Show(l.Sail1) + " / " + Show(l.Sail2)
                + "   ·   " + (l.Pattern == 0 ? "Random designs" : "Design " + l.Pattern);
            _sync = false;
        }

        private static string Show(uint? c) => c.HasValue ? "#" + Config.ToText(c) : "default";

        private void SetColor(uint? c, bool hex)
        {
            Current = c;
            RefreshAll(hex);
            _changed?.Invoke();
        }

        private void FromSliders()
        {
            if (_sync || _tab == Tab.Pattern)
                return;
            uint c = 0xFF000000 | ((uint)Math.Round(_red) << 16) | ((uint)Math.Round(_green) << 8) | (uint)Math.Round(_blue);
            SetColor(c, true);
        }

        private void PickPreset(SwatchVM s) => SetColor(s.Value, true);

        private void PickPattern(PatternItemVM p)
        {
            Livery l = L;
            l.Pattern = p.Index;
            Store(l);
            if (p.Index == 0)
            {
                if (_ship != null)
                    Paint.Randomize(_ship);
                else
                    Paint.Randomize();
            }
            RefreshAll(false);
            _changed?.Invoke();
        }

        // ---------- commands ----------
        public void ExecuteHullTab() => SetTab(Tab.Hull);
        public void ExecuteSail1Tab() => SetTab(Tab.Sail1);
        public void ExecuteSail2Tab() => SetTab(Tab.Sail2);
        public void ExecutePatternTab() => SetTab(Tab.Pattern);
        public void ExecuteGameDefault() => SetColor(null, true);

        public void ExecuteFleetScope()
        {
            _fleetChosen = true;
            _ship = null;
            RefreshAll(true);
        }

        public void ExecuteShipScope()
        {
            if (_selected == null)
                return;
            _fleetChosen = false;
            _ship = _selected;
            RefreshAll(true);
        }

        // every ship gets its own random colours and design
        public void ExecuteRandomFleet()
        {
            ShipLiveries.RandomizeFleet();
            RefreshAll(true);
            _changed?.Invoke();
        }

        // the ship drops its own livery and wears the fleet's again
        public void ExecuteFollowFleet()
        {
            if (_ship == null || !ShipLiveries.Has(_ship))
                return;
            ShipLiveries.Remove(_ship);
            RefreshAll(true);
            _changed?.Invoke();
        }
        public void ExecuteApply() => LiveryPanel.Close(true);
        public void ExecuteCancel() => LiveryPanel.Close(false);

        // The small "Support it on Ko-fi" line under the buttons. Optional, and only on click.
        internal const string SupportUrl = "https://ko-fi.com/kayd40";

        public void ExecuteSupport()
        {
            try
            {
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(SupportUrl) { UseShellExecute = true });
                InformationManager.DisplayMessage(new InformationMessage("Fleet Livery: opened " + SupportUrl + " in your browser. Thank you!", Color.FromUint(0xFFC8A040)));
            }
            catch (Exception e)
            {
                Debug.Print("[FleetLivery] Could not open the support page: " + e.Message);
                InformationManager.DisplayMessage(new InformationMessage("Fleet Livery: support page is " + SupportUrl, Color.FromUint(0xFFC8A040)));
            }
        }

        public void ExecuteReset()
        {
            // back to the game's own look (for the fleet, or for this ship only)
            Store(new Livery());
            RefreshAll(true);
            _changed?.Invoke();
        }

        // ---------- bindings ----------
        [DataSourceProperty] public bool IsHullTab { get => _isHullTab; set { if (value != _isHullTab) { _isHullTab = value; OnPropertyChangedWithValue(value, nameof(IsHullTab)); } } }
        [DataSourceProperty] public bool IsSail1Tab { get => _isSail1Tab; set { if (value != _isSail1Tab) { _isSail1Tab = value; OnPropertyChangedWithValue(value, nameof(IsSail1Tab)); } } }
        [DataSourceProperty] public bool IsSail2Tab { get => _isSail2Tab; set { if (value != _isSail2Tab) { _isSail2Tab = value; OnPropertyChangedWithValue(value, nameof(IsSail2Tab)); } } }
        [DataSourceProperty] public bool IsPatternTab { get => _isPatternTab; set { if (value != _isPatternTab) { _isPatternTab = value; OnPropertyChangedWithValue(value, nameof(IsPatternTab)); } } }
        [DataSourceProperty] public bool IsColorTab { get => _isColorTab; set { if (value != _isColorTab) { _isColorTab = value; OnPropertyChangedWithValue(value, nameof(IsColorTab)); } } }
        [DataSourceProperty] public bool IsFleetScope { get => _isFleetScope; set { if (value != _isFleetScope) { _isFleetScope = value; OnPropertyChangedWithValue(value, nameof(IsFleetScope)); } } }
        [DataSourceProperty] public bool IsShipScope { get => _isShipScope; set { if (value != _isShipScope) { _isShipScope = value; OnPropertyChangedWithValue(value, nameof(IsShipScope)); } } }
        [DataSourceProperty] public bool CanPickShip { get => _canPickShip; set { if (value != _canPickShip) { _canPickShip = value; OnPropertyChangedWithValue(value, nameof(CanPickShip)); } } }
        [DataSourceProperty] public bool HasOwnLivery { get => _hasOwnLivery; set { if (value != _hasOwnLivery) { _hasOwnLivery = value; OnPropertyChangedWithValue(value, nameof(HasOwnLivery)); } } }
        [DataSourceProperty] public string ScopeText { get => _scopeText; set { if (value != _scopeText) { _scopeText = value; OnPropertyChangedWithValue(value, nameof(ScopeText)); } } }
        [DataSourceProperty] public bool IsDefault { get => _isDefault; set { if (value != _isDefault) { _isDefault = value; OnPropertyChangedWithValue(value, nameof(IsDefault)); } } }

        [DataSourceProperty]
        public float Red
        {
            get => _red;
            set { value = (float)Math.Round(value); if (value != _red) { _red = value; RedText = ((int)value).ToString(); OnPropertyChangedWithValue(value, nameof(Red)); FromSliders(); } }
        }

        [DataSourceProperty]
        public float Green
        {
            get => _green;
            set { value = (float)Math.Round(value); if (value != _green) { _green = value; GreenText = ((int)value).ToString(); OnPropertyChangedWithValue(value, nameof(Green)); FromSliders(); } }
        }

        [DataSourceProperty]
        public float Blue
        {
            get => _blue;
            set { value = (float)Math.Round(value); if (value != _blue) { _blue = value; BlueText = ((int)value).ToString(); OnPropertyChangedWithValue(value, nameof(Blue)); FromSliders(); } }
        }

        [DataSourceProperty] public string RedText { get => _redText; set { if (value != _redText) { _redText = value; OnPropertyChangedWithValue(value, nameof(RedText)); } } }
        [DataSourceProperty] public string GreenText { get => _greenText; set { if (value != _greenText) { _greenText = value; OnPropertyChangedWithValue(value, nameof(GreenText)); } } }
        [DataSourceProperty] public string BlueText { get => _blueText; set { if (value != _blueText) { _blueText = value; OnPropertyChangedWithValue(value, nameof(BlueText)); } } }
        [DataSourceProperty] public string PreviewColor { get => _previewColor; set { if (value != _previewColor) { _previewColor = value; OnPropertyChangedWithValue(value, nameof(PreviewColor)); } } }
        [DataSourceProperty] public string Sail1Color { get => _sail1Color; set { if (value != _sail1Color) { _sail1Color = value; OnPropertyChangedWithValue(value, nameof(Sail1Color)); } } }
        [DataSourceProperty] public string Sail2Color { get => _sail2Color; set { if (value != _sail2Color) { _sail2Color = value; OnPropertyChangedWithValue(value, nameof(Sail2Color)); } } }
        [DataSourceProperty] public string TabHint { get => _tabHint; set { if (value != _tabHint) { _tabHint = value; OnPropertyChangedWithValue(value, nameof(TabHint)); } } }
        [DataSourceProperty] public string Summary { get => _summary; set { if (value != _summary) { _summary = value; OnPropertyChangedWithValue(value, nameof(Summary)); } } }
        [DataSourceProperty] public string PatternNote { get => _patternNote; set { if (value != _patternNote) { _patternNote = value; OnPropertyChangedWithValue(value, nameof(PatternNote)); } } }

        // Typed colour code: applied as soon as it is 6 valid hex digits
        [DataSourceProperty]
        public string HexText
        {
            get => _hexText;
            set
            {
                if (value == _hexText)
                    return;
                _hexText = value;
                OnPropertyChangedWithValue(value, nameof(HexText));
                if (_sync || _tab == Tab.Pattern)
                    return;
                string v = (value ?? "").Trim().TrimStart('#');
                if (v.Length == 6)
                {
                    uint? c = Config.ParseColor(v);
                    if (c.HasValue && c != Current)
                        SetColor(c, false);
                }
            }
        }

        [DataSourceProperty] public MBBindingList<SwatchVM> Presets { get => _presets; set { if (value != _presets) { _presets = value; OnPropertyChangedWithValue(value, nameof(Presets)); } } }
        [DataSourceProperty] public MBBindingList<PatternItemVM> Patterns { get => _patterns; set { if (value != _patterns) { _patterns = value; OnPropertyChangedWithValue(value, nameof(Patterns)); } } }
    }

    public class SwatchVM : ViewModel
    {
        private readonly Action<SwatchVM> _pick;
        private bool _isSelected;
        public readonly uint Value;

        public SwatchVM(string name, uint value, Action<SwatchVM> pick)
        {
            Value = value;
            _pick = pick;
            Color = "#" + (value & 0xFFFFFF).ToString("X6") + "FF";
            Hint = new HintViewModel(new TextObject(name + "  #" + (value & 0xFFFFFF).ToString("X6")));
        }

        public void ExecuteSelect() => _pick?.Invoke(this);

        [DataSourceProperty] public string Color { get; }
        [DataSourceProperty] public HintViewModel Hint { get; }
        [DataSourceProperty] public bool IsSelected { get => _isSelected; set { if (value != _isSelected) { _isSelected = value; OnPropertyChangedWithValue(value, nameof(IsSelected)); } } }
    }

    public class PatternItemVM : ViewModel
    {
        private readonly Action<PatternItemVM> _pick;
        private bool _isSelected;
        public readonly int Index;

        public PatternItemVM(string name, int index, Action<PatternItemVM> pick)
        {
            Name = name;
            Index = index;
            _pick = pick;
        }

        public void ExecuteSelect() => _pick?.Invoke(this);

        [DataSourceProperty] public string Name { get; }
        [DataSourceProperty] public bool IsSelected { get => _isSelected; set { if (value != _isSelected) { _isSelected = value; OnPropertyChangedWithValue(value, nameof(IsSelected)); } } }
    }
}
