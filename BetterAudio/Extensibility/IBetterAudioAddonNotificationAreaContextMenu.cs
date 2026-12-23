using BetterAudio.UI.ViewModels;
using System.Collections.Generic;

namespace BetterAudio.Extensibility
{
    public interface IBetterAudioAddonNotificationAreaContextMenu
    {
        IEnumerable<ContextMenuItem> NotificationAreaContextMenuItems { get; }
    }
}