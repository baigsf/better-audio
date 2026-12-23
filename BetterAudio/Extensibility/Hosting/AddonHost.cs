using System.Collections.Generic;
using System.ComponentModel.Composition;

namespace BetterAudio.Extensibility.Hosting
{
    public class AddonHost
    {
        [ImportMany(typeof(BetterAudioAddon))]
        public List<BetterAudioAddon> Addons { get; set; }

        // Optional cast to any of the below:
        public List<IBetterAudioAddonEvents> Events { get; set; }
        public List<IBetterAudioAddonNotificationAreaContextMenu> TrayContextMenuItems { get; set; }
        public List<IBetterAudioAddonAppContent> AppContentItems { get; set; }
        public List<IBetterAudioAddonDeviceContent> DeviceContentItems { get; set; }
        public List<IBetterAudioAddonSettingsPage> SettingsItems { get; set; }
    }
}
