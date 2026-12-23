using BetterAudio.DataModel.Audio;
using BetterAudio.Interop.MMDeviceAPI;

namespace BetterAudio.DataModel.WindowsAudio
{
    public interface IAudioDeviceManagerWindowsAudio
    {
        void SetDefaultDevice(IAudioDevice device, ERole role);
        IAudioDevice GetDefaultDevice(ERole role);
        void SetDefaultEndPoint(string id, int pid);
        string GetDefaultEndPoint(int processId);
        void MoveHiddenAppsToDevice(string appId, string deviceId);
        void UnhideSessionsForProcessId(string deviceId, int processId);
    }
}
