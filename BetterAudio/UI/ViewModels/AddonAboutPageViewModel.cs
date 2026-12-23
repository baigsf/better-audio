using BetterAudio.Extensibility;
using BetterAudio.Interop.Helpers;
using BetterAudio.UI.Helpers;
using System.Windows.Input;

namespace BetterAudio.UI.ViewModels
{
    internal class AddonAboutPageViewModel : SettingsPageViewModel
    {
        public ICommand OpenHelpLink { get; }
        public string DisplayName => _addon.DisplayName;
        public string PublisherName => _addon.Manifest.PublisherName;
        public string Version => _addon.Manifest.Version;

        private readonly BetterAudioAddon _addon;

        public AddonAboutPageViewModel(BetterAudioAddon addon) : base(DefaultManagementGroupName)
        {
            Glyph = "\xE946";
            _addon = addon;

            Title = Properties.Resources.AboutThisAddonText.Replace("{Name}", DisplayName);
            OpenHelpLink = new RelayCommand(() => ProcessHelper.StartNoThrow(_addon.Manifest.HelpLink));
        }
    }
}
