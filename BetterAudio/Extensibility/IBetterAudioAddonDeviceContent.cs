using System;
using BetterAudio.UI.ViewModels;
using System.Collections.Generic;

namespace BetterAudio.Extensibility
{
    public interface IBetterAudioAddonDeviceContent
    {
        object GetContentForDevice(string deviceId, Action requestClose);
        IEnumerable<ContextMenuItem> GetContextMenuItemsForDevice(string deviceId);
    }
}
