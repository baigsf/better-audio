using BetterAudio.Extensions;
using BetterAudio.UI.Helpers;
using BetterAudio.UI.ViewModels;
using BetterAudio.Actions.DataModel.Serialization;
using System;
using System.Collections.ObjectModel;
using System.Linq;

namespace BetterAudio.Actions.ViewModel
{
    public class ActionsCategoryViewModel : SettingsCategoryViewModel
    {
        public ActionsCategoryViewModel()
            : base(Properties.Resources.MyActionsText, "\xE950", Properties.Resources.AddonDescriptionText, BetterAudioActionsAddon.Current.Manifest.Id, new ObservableCollection<SettingsPageViewModel>())
        {
            // Get a 'fresh' copy so that we can edit the objects and still go back later.
            var actions = BetterAudioActionsAddon.Current.Actions;
            BetterAudioActionsAddon.Current.Actions = BetterAudioActionsAddon.Current.Actions;

            Pages.AddRange(actions.Select(a => new BetterAudioActionViewModel(this, a)));
            Pages.Add(new ImportExportPageViewModel(this));

            Toolbar = new ToolbarItemViewModel[] { new ToolbarItemViewModel{
                Command = new RelayCommand(() =>
                {
                    var vm = new BetterAudioActionViewModel(this, new BetterAudioAction { DisplayName = Properties.Resources.NewActionText });
                    vm.IsWorkSaved = false;
                    vm.IsPersisted = false;

                    vm.PropertyChanged += (_, e) =>
                    {
                        if (e.PropertyName == nameof(vm.IsSelected) &&
                            vm.IsSelected && !Pages.Contains(vm))
                        {
                            Pages.Insert(0, vm);
                        }
                    };

                    Selected = vm;
                }),
                DisplayName = Properties.Resources.NewActionText,
                Glyph = "\xE948",
                GlyphFontSize = 15,
            } };

            if (Pages.Count == 2)
            {
                Toolbar[0].Command.Execute(null);
            }
        }

        internal void ReloadSavedPages()
        {
            foreach (var item in Pages.Where(p => p is BetterAudioActionViewModel).ToList())
            {
                Pages.Remove(item);
            }

            Pages.InsertRange(0, new System.Collections.ObjectModel.ObservableCollection<SettingsPageViewModel>(BetterAudioActionsAddon.Current.Actions.Select(a => new BetterAudioActionViewModel(this, a))));
            Selected = Pages[0];
        }

        public void Delete(BetterAudioActionViewModel betterAudioActionViewModel, bool promptOverride = false)
        {
            Action doRemove = () =>
            {
                var actions = BetterAudioActionsAddon.Current.Actions.ToList();
                if (actions.Any(a => a.Id == betterAudioActionViewModel.Id))
                {
                    actions.Remove(item => item.Id == betterAudioActionViewModel.Id);
                }
                BetterAudioActionsAddon.Current.Actions = actions.ToArray();

                if (Pages.Any(a => a == betterAudioActionViewModel))
                {
                    Pages.Remove(betterAudioActionViewModel);
                }
            };

            if (betterAudioActionViewModel.IsPersisted && !promptOverride)
            {
                _parent.ShowDialog(Properties.Resources.DeleteActionDialogTitle, Properties.Resources.DeleteActionDialogText,
                    Properties.Resources.DeleteActionDialogYesText, Properties.Resources.DeleteActionDialogNoText, doRemove, () => { });
            }
            else
            {
                doRemove();
            }
        }

        public void Save(BetterAudioActionViewModel betterAudioActionViewModel)
        {
            var actions = BetterAudioActionsAddon.Current.Actions.ToList();
            if (actions.Any(a => a.Id == betterAudioActionViewModel.Id))
            {
                actions.Remove(item => item.Id == betterAudioActionViewModel.Id);
            }
            actions.Insert(0, betterAudioActionViewModel.GetAction());
            BetterAudioActionsAddon.Current.Actions = actions.ToArray();
            betterAudioActionViewModel.IsWorkSaved = true;

            if (Pages.Any(a => a == betterAudioActionViewModel))
            {
                Pages.Remove(betterAudioActionViewModel);
            }
            Pages.Insert(0, betterAudioActionViewModel);
            Selected = Pages[0];
        }

        public void CompleteNavigation(NavigationCookie cookie)
        {
            _parent.CompleteNavigation(cookie);
        }
    }
}
