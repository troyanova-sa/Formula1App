using Formula1App.Services;
using Formula1App.ViewModels;
using System.Windows;

namespace Formula1App.Views
{
    public partial class RaceEditWindow : Window
    {
        public RaceEditWindow()
        {
            InitializeComponent();
            Init(null);
        }

        public RaceEditWindow(int raceId)
        {
            InitializeComponent();
            Init(raceId);
        }

        private void Init(int? raceId)
        {
            var dialogs = new DialogService();
            DataContext = new RaceEditViewModel(
                dialogs,
                raceId,
                closeOk: () => { DialogResult = true; Close(); },
                closeCancel: () => { DialogResult = false; Close(); }
            );
        }
    }
}