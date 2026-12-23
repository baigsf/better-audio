using BetterAudio.UI.ViewModels;

namespace BetterAudio.Extensibility
{
    public interface IBetterAudioAddonSettingsPage
    {
        SettingsCategoryViewModel GetSettingsCategory();
    }
}
