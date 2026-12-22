using System;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.Core.ViewModelCollection.Information;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace FleetLivery
{
    // Data behind GUI/Prefabs/FleetLiveryPanel.xml. One screen: the ship picked in the port (arrows change it),
    // three colour rows, the sail design, and a picker (palette or custom). Every change goes straight into
    // that ship's livery (or the fleet's when no ship of yours is picked) and LiveryPanel previews it;
    // Apply saves, Cancel restores the snapshot.
    public class LiveryVM : ViewModel
    {
        private enum Part { Hull, Sail1, Sail2 }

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

        // shown while a part uses the game's own colour
        internal const uint DefaultLook = 0xFF8A6A48;

        private readonly Action _changed;
        private Part _part = Part.Hull;
        private bool _sync;

        // the ship being painted: the clan ship picked in the port, or null = the fleet livery
        private Ship _ship;

        private bool _isHullTab, _isSail1Tab, _isSail2Tab, _isPaletteMode = true, _isCustomMode, _hasShip;
        private string _shipName, _statusText;
        private string _hullColor, _sail1Color, _sail2Color, _hullText, _sail1Text, _sail2Text;
        private float _red, _green, _blue;
        private string _redText, _greenText, _blueText, _previewColor, _hexText;
        private MBBindingList<SwatchVM> _presets;
        private MBBindingList<PatternItemVM> _patterns;

        public LiveryVM(Action changed, Ship selected)
        {
            _changed = changed;
            _ship = selected;
            Presets = new MBBindingList<SwatchVM>();
            Presets.Add(new SwatchVM("Game default", null, PickPreset));
            foreach (var (name, hex) in Palette)
                Presets.Add(new SwatchVM(name, Config.ParseColor(hex).Value, PickPreset));
            Patterns = new MBBindingList<PatternItemVM>();
            for (int i = 1; i <= 7; i++)
                Patterns.Add(new PatternItemVM(i.ToString(), i, PickPattern));
            SetPart(Part.Hull);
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

        private uint? Current
        {
            get
            {
                Livery l = L;
                return _part == Part.Hull ? l.Hull : _part == Part.Sail1 ? l.Sail1 : l.Sail2;
            }
            set
            {
                Livery l = L;
                if (_part == Part.Hull) l.Hull = value;
                else if (_part == Part.Sail1) l.Sail1 = value;
                else l.Sail2 = value;
                Store(l);
            }
        }

        // Called by LiveryPanel when another ship is picked in the port list
        internal void SetSelected(Ship ship)
        {
            if (ship == _ship)
                return;
            _ship = ship;
            RefreshAll(true);
        }

        private static string Css(uint c) => "#" + (c & 0xFFFFFF).ToString("X6") + "FF";
        private static string Shown(uint? c) => Css(c ?? DefaultLook);
        private static string Label(uint? c) => c.HasValue ? "#" + Config.ToText(c) : "Default";

        private void SetPart(Part p)
        {
            _part = p;
            IsHullTab = p == Part.Hull;
            IsSail1Tab = p == Part.Sail1;
            IsSail2Tab = p == Part.Sail2;
            RefreshAll(true);
        }

        // Pull everything into the bindings. hex = also rewrite the code box.
        private void RefreshAll(bool hex)
        {
            _sync = true;
            Livery l = L;
            HasShip = _ship != null;
            string n = _ship?.Name?.ToString();
            ShipName = _ship == null ? "Whole fleet" : string.IsNullOrEmpty(n) ? "Your ship" : n;
            if (l.Sail1.HasValue && l.Sail1 == l.Sail2)
                StatusText = "Same colour on Sail and Sail detail: no design.";
            else if (_ship == null)
                StatusText = "Pick a ship of yours to paint it alone.";
            else
                StatusText = ShipLiveries.Has(_ship) ? "Own livery." : "Wears the fleet livery until changed.";

            HullColor = Shown(l.Hull); Sail1Color = Shown(l.Sail1); Sail2Color = Shown(l.Sail2);
            HullText = Label(l.Hull); Sail1Text = Label(l.Sail1); Sail2Text = Label(l.Sail2);

            uint? c = Current;
            uint shown = c ?? DefaultLook;
            Red = (shown >> 16) & 0xFF;
            Green = (shown >> 8) & 0xFF;
            Blue = shown & 0xFF;
            PreviewColor = Css(shown);
            if (hex)
                HexText = c == null ? "" : Config.ToText(c);
            foreach (SwatchVM s in Presets)
                s.IsSelected = s.Value.HasValue ? c.HasValue && (s.Value.Value & 0xFFFFFF) == (c.Value & 0xFFFFFF) : !c.HasValue;
            foreach (PatternItemVM p in Patterns)
                p.IsSelected = p.Index == l.Pattern;
            _sync = false;
        }

        private void Changed(bool hex)
        {
            RefreshAll(hex);
            _changed?.Invoke();
        }

        private void SetColor(uint? c, bool hex)
        {
            Current = c;
            Changed(hex);
        }

        private void FromSliders()
        {
            if (_sync)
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
            Changed(false);
        }

        // ---------- commands ----------
        public void ExecuteHullTab() => SetPart(Part.Hull);
        public void ExecuteSail1Tab() => SetPart(Part.Sail1);
        public void ExecuteSail2Tab() => SetPart(Part.Sail2);

        public void ExecutePaletteMode() { IsPaletteMode = true; IsCustomMode = false; }
        public void ExecuteCustomMode() { IsPaletteMode = false; IsCustomMode = true; }

        // the arrows: change the ship in the port itself, so the camera shows it
        public void ExecutePrevShip() => Step(false);
        public void ExecuteNextShip() => Step(true);

        private void Step(bool next)
        {
            Paint.StepPortShip(next);
            SetSelected(Paint.SelectedShip());
        }

        // random colours and design for the ship on the board
        public void ExecuteRandomShip()
        {
            Store(Livery.Rolled(new Random()));
            Changed(true);
        }

        // every ship gets its own random colours and design
        public void ExecuteRandomFleet()
        {
            ShipLiveries.RandomizeFleet();
            Changed(true);
            InformationManager.DisplayMessage(new InformationMessage("Fleet Livery: random colours for every ship. Apply to keep them.", Color.FromUint(0xFFC8A040)));
        }

        // the look on the board becomes the fleet livery and every ship wears it (new ships too)
        public void ExecuteCopyToAll()
        {
            Livery l = L;
            ShipLiveries.Clear();
            l.ToFleet();
            Changed(true);
            InformationManager.DisplayMessage(new InformationMessage("Fleet Livery: every ship now wears this look. Apply to keep it.", Color.FromUint(0xFFC8A040)));
        }

        public void ExecuteApply() => LiveryPanel.Close(true);
        public void ExecuteCancel() => LiveryPanel.Close(false);

        // The small Ko-fi link in the top corner of the window. Optional: it asks first, so a stray click
        // never throws you out of the game into a browser.
        internal const string SupportUrl = "https://ko-fi.com/kayd40";

        public void ExecuteSupport()
        {
            if (InformationManager.IsAnyInquiryActive())
                return;
            InformationManager.ShowInquiry(new InquiryData("Support Fleet Livery",
                "Open the Fleet Livery Ko-fi page in your browser?", true, true, "Open", "Cancel", OpenSupportPage, null), true);
        }

        private static void OpenSupportPage()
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

        // ---------- bindings ----------
        private void Set<T>(ref T field, T value, string name)
        {
            if (Equals(field, value))
                return;
            field = value;
            OnPropertyChanged(name);
        }

        [DataSourceProperty] public bool IsHullTab { get => _isHullTab; set => Set(ref _isHullTab, value, nameof(IsHullTab)); }
        [DataSourceProperty] public bool IsSail1Tab { get => _isSail1Tab; set => Set(ref _isSail1Tab, value, nameof(IsSail1Tab)); }
        [DataSourceProperty] public bool IsSail2Tab { get => _isSail2Tab; set => Set(ref _isSail2Tab, value, nameof(IsSail2Tab)); }
        [DataSourceProperty] public bool IsPaletteMode { get => _isPaletteMode; set => Set(ref _isPaletteMode, value, nameof(IsPaletteMode)); }
        [DataSourceProperty] public bool IsCustomMode { get => _isCustomMode; set => Set(ref _isCustomMode, value, nameof(IsCustomMode)); }
        [DataSourceProperty] public bool HasShip { get => _hasShip; set => Set(ref _hasShip, value, nameof(HasShip)); }
        [DataSourceProperty] public string ShipName { get => _shipName; set => Set(ref _shipName, value, nameof(ShipName)); }
        [DataSourceProperty] public string StatusText { get => _statusText; set => Set(ref _statusText, value, nameof(StatusText)); }
        [DataSourceProperty] public string HullColor { get => _hullColor; set => Set(ref _hullColor, value, nameof(HullColor)); }
        [DataSourceProperty] public string Sail1Color { get => _sail1Color; set => Set(ref _sail1Color, value, nameof(Sail1Color)); }
        [DataSourceProperty] public string Sail2Color { get => _sail2Color; set => Set(ref _sail2Color, value, nameof(Sail2Color)); }
        [DataSourceProperty] public string HullText { get => _hullText; set => Set(ref _hullText, value, nameof(HullText)); }
        [DataSourceProperty] public string Sail1Text { get => _sail1Text; set => Set(ref _sail1Text, value, nameof(Sail1Text)); }
        [DataSourceProperty] public string Sail2Text { get => _sail2Text; set => Set(ref _sail2Text, value, nameof(Sail2Text)); }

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

        [DataSourceProperty] public string RedText { get => _redText; set => Set(ref _redText, value, nameof(RedText)); }
        [DataSourceProperty] public string GreenText { get => _greenText; set => Set(ref _greenText, value, nameof(GreenText)); }
        [DataSourceProperty] public string BlueText { get => _blueText; set => Set(ref _blueText, value, nameof(BlueText)); }
        [DataSourceProperty] public string PreviewColor { get => _previewColor; set => Set(ref _previewColor, value, nameof(PreviewColor)); }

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
                if (_sync)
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

        [DataSourceProperty] public MBBindingList<SwatchVM> Presets { get => _presets; set => Set(ref _presets, value, nameof(Presets)); }
        [DataSourceProperty] public MBBindingList<PatternItemVM> Patterns { get => _patterns; set => Set(ref _patterns, value, nameof(Patterns)); }
    }

    public class SwatchVM : ViewModel
    {
        private readonly Action<SwatchVM> _pick;
        private bool _isSelected;
        public readonly uint? Value; // null = the game's own colour

        public SwatchVM(string name, uint? value, Action<SwatchVM> pick)
        {
            Value = value;
            _pick = pick;
            uint shown = value ?? LiveryVM.DefaultLook;
            Color = "#" + (shown & 0xFFFFFF).ToString("X6") + "FF";
            IsDefault = !value.HasValue;
            Hint = new HintViewModel(new TextObject(value.HasValue ? name + "  #" + (value.Value & 0xFFFFFF).ToString("X6") : name));
        }

        public void ExecuteSelect() => _pick?.Invoke(this);

        [DataSourceProperty] public string Color { get; }
        [DataSourceProperty] public bool IsDefault { get; }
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
