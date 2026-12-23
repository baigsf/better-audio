namespace BetterAudio.Extensibility
{
    public enum AddonEventKind
    {
        InitializeAddon,
        AddonsInitialized,
        AppShuttingDown,
    }

    public interface IBetterAudioAddonEvents
    {
        void OnAddonEvent(AddonEventKind evt);
    }
}