using System.Linq;
using System.Windows;
using Formula1App.Data;
using Formula1App.Models;
using Formula1App.Services;
using Formula1App.ViewModels;

namespace Formula1App.Views
{
    public partial class DriverEditWindow : Window
    {
        public DriverEditWindow()
        {
            InitializeComponent();
            Init(null);
        }

        public DriverEditWindow(int driverId)
        {
            InitializeComponent();
            Init(driverId);
        }

        private void Init(int? driverId)
        {
            var dialogs = new DialogService();
            DataContext = new DriverEditViewModel(
                dialogs,
                driverId,
                closeOk: () => { DialogResult = true; Close(); },
                closeCancel: () => { DialogResult = false; Close(); }
            );
        }
    }
}