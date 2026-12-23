using System.ComponentModel;

namespace BetterAudio.DataModel.WindowsAudio
{
    public interface IAudioDeviceSessionChannel : INotifyPropertyChanged
    {
        float Level { get; set; }
    }
}