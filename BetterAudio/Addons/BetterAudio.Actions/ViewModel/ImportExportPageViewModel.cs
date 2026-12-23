using BetterAudio.UI.Helpers;
using BetterAudio.UI.ViewModels;
using System;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Windows.Input;

namespace BetterAudio.Actions.ViewModel
{
    public class ImportExportPageViewModel : SettingsPageViewModel
    {
        public ICommand Import { get; }
        public ICommand Export { get; }

        ActionsCategoryViewModel _parent;

        public ImportExportPageViewModel(ActionsCategoryViewModel parent) : base(DefaultManagementGroupName)
        {
            _parent = parent;
            Title = Properties.Resources.ImportAndExportTitle;
            Glyph = "\xE148";

            Import = new RelayCommand(OnImport);
            Export = new RelayCommand(OnExport);
        }

        void OnImport()
        {
            var dlg = new Microsoft.Win32.OpenFileDialog();
            dlg.FileName = ".eta-xml";
            dlg.DefaultExt = ".eta-xml";
            dlg.Filter = $"{Properties.Resources.EtaXmlFileText}|*.eta-xml";

            if (dlg.ShowDialog() == true)
            {
                try
                {
                    BetterAudioActionsAddon.Current.Import(dlg.FileName);
                    _parent.ReloadSavedPages();
                }
                catch (Exception ex)
                {
                    Trace.WriteLine(ex);
                }
            }
        }

        void OnExport()
        {
            var dlg = new Microsoft.Win32.SaveFileDialog();
            dlg.FileName = ".eta-xml";
            dlg.DefaultExt = ".eta-xml";
            dlg.Filter = $"{Properties.Resources.EtaXmlFileText}|*.eta-xml";

            if (dlg.ShowDialog() == true)
            {
                try
                {
                    File.WriteAllText(dlg.FileName, BetterAudioActionsAddon.Current.Export(), Encoding.Unicode);
                }
                catch (Exception ex)
                {
                    Trace.WriteLine(ex);
                }
            }
        }
    }
}
