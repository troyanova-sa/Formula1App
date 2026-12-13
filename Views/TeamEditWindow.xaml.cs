using Formula1App.Services;
using Formula1App.ViewModels;
using System.Windows;

namespace Formula1App.Views
{
    public partial class TeamEditWindow : Window
    {
        public TeamEditWindow()
        {
            InitializeComponent();
            Init(null);
        }

        public TeamEditWindow(int teamId)
        {
            InitializeComponent();
            Init(teamId);
        }

        private void Init(int? teamId)
        {
            var dialogs = new DialogService();
            DataContext = new TeamEditViewModel(
                dialogs,
                teamId,
                closeOk: () => { DialogResult = true; Close(); },
                closeCancel: () => { DialogResult = false; Close(); }
            );
        }
    }
}