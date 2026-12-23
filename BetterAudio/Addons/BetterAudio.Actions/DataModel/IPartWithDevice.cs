using BetterAudio.Actions.DataModel.Serialization;

namespace BetterAudio.Actions.DataModel
{
    public interface IPartWithDevice
    {
        Device Device { get; set; }
    }
}
