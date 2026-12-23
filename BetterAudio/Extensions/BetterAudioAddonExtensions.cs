using BetterAudio.Actions;
using BetterAudio.Extensibility;

namespace BetterAudio.Extensions
{
    public static class BetterAudioAddonExtensions
    {
        public static bool IsInternal(this BetterAudioAddon addon)
        {
            return addon is BetterAudioActionsAddon;
        }
    }
}
