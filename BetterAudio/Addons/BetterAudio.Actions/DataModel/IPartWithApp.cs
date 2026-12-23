using BetterAudio.Actions.DataModel.Serialization;

namespace BetterAudio.Actions.DataModel
{
    interface IPartWithApp
    {
        AppRef App { get; set; }
    }
}
