using System;
using BetterAudio.UI.ViewModels;
using System.Collections.Generic;

namespace BetterAudio.Extensibility
{
    public interface IBetterAudioAddonAppContent
    {
        object GetContentForApp(string deviceId, string appId, Action requestClose);
        IEnumerable<ContextMenuItem> GetContextMenuItemsForApp(string deviceId, string appId);
    }
}
