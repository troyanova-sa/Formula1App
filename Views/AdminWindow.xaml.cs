using System.Windows;
using Formula1App.Services;
using Formula1App.ViewModels;

namespace Formula1App.Views
{
    public partial class AdminWindow : Window
    {
        public AdminWindow()
        {
            InitializeComponent();
            var dialogs = new DialogService();
            var nav = new NavigationService();
            DataContext = new AdminViewModel(dialogs, nav);
        }
    }
}