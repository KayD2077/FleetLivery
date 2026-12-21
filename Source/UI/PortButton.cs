using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs2;
using Bannerlord.UIExtenderEx.ViewModels;
using NavalDLC.ViewModelCollection.Port;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace FleetLivery
{
    // Adds a "Paint Fleet" button under the port's action buttons (Repair, Send to Clan, Moor Ship...),
    // using the port's own button template and brush so it looks like the rest.
    [PrefabExtension("PortScreen", "descendant::NavigatableListPanel[@Id='ActionButtons']/Children")]
    public class PortButtonPrefab : PrefabExtensionInsertPatch
    {
        public override InsertType Type => InsertType.Child;
        public override int Index => 100; // after the native buttons

        [PrefabExtensionText]
        public string Button =>
            "<PortActionButton Parameter.DataSource=\"{FleetLiveryAction}\" Parameter.Brush=\"Port.SendToClan.Button\" MarginBottom=\"3\" HorizontalAlignment=\"Center\" />";
    }

    [ViewModelMixin]
    public class PortButtonMixin : BaseViewModelMixin<PortVM>
    {
        private PortActionVM _action;

        public PortButtonMixin(PortVM vm) : base(vm)
        {
            _action = new PortActionVM(OnClick)
            {
                IsVisible = true,
                IsEnabled = true,
                Name = "Paint Fleet",
                AdditionalInfo = string.Empty
            };
            _action.Tooltip.HintText = new TextObject("Change hull colour, sail colours and sail pattern of your fleet.");
        }

        [DataSourceProperty]
        public PortActionVM FleetLiveryAction
        {
            get => _action;
            set
            {
                if (value == _action) return;
                _action = value;
                OnPropertyChangedWithValue(value, nameof(FleetLiveryAction));
            }
        }

        private static void OnClick()
        {
            if (!LiveryPanel.IsOpen && !FallbackMenu.Open && !InformationManager.IsAnyInquiryActive())
                LiveryPanel.Open();
        }
    }
}
