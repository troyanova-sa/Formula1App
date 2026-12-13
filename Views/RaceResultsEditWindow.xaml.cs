using Formula1App.Services;
using Formula1App.ViewModels;
using System.Windows;

namespace Formula1App.Views
{
    public partial class RaceResultsEditWindow : Window
    {
        public RaceResultsEditWindow(int raceId, string raceName)
        {
            InitializeComponent();

            var dialogs = new DialogService();
            DataContext = new RaceResultsEditViewModel(
                dialogs,
                raceId,
                raceName,
                closeOk: () => { DialogResult = true; Close(); },
                closeCancel: () => { DialogResult = false; Close(); }
            );
        }
    }
}