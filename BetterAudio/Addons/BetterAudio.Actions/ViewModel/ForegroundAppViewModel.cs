using BetterAudio.UI.ViewModels;
using BetterAudio.Actions.DataModel.Serialization;

namespace BetterAudio.Actions.ViewModel
{
    class ForegroundAppViewModel : SettingsAppItemViewModel
    {
        public ForegroundAppViewModel()
        {
            Id = AppRef.ForegroundAppId;
            DisplayName = Properties.Resources.ForegroundAppText;
        }
    }
}
