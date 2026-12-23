using BetterAudio.UI.ViewModels;
using System.ComponentModel;

namespace BetterAudio.Actions.ViewModel
{
    public class BetterAudioActionPageHeaderViewModel : SettingsPageHeaderViewModel
    {
        BetterAudioActionViewModel _parent;

        public ToolbarItemViewModel[] Toolbar => _parent.Toolbar;
        public string DisplayName { get => _parent.DisplayName; set => _parent.DisplayName = value; }
        public bool IsEditClicked { get => _parent.IsEditClicked; set => _parent.IsEditClicked = value; }
        public bool IsWorkSaved => _parent.IsWorkSaved;
        public BetterAudioActionPageHeaderViewModel(BetterAudioActionViewModel parent) : base(parent)
        {
            _parent = parent;
            ((INotifyPropertyChanged)_parent).PropertyChanged += BetterAudioActionPageHeaderViewModel_PropertyChanged;
        }

        private void BetterAudioActionPageHeaderViewModel_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            RaisePropertyChanged(e.PropertyName);
        }
    }
}