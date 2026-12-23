using BetterAudio.UI.ViewModels;
using BetterAudio.Actions.DataModel.Serialization;

namespace BetterAudio.Actions.ViewModel
{
    class EveryAppViewModel : SettingsAppItemViewModel
    {
        public EveryAppViewModel()
        {
            DisplayName = Properties.Resources.EveryAppText;
            Id = AppRef.EveryAppId;
        }
    }
}
