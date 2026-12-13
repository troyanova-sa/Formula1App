using System.Windows;
using Formula1App.ViewModels;
using Formula1App.Services;

namespace Formula1App.Views
{
    public partial class UserWindow : Window
    {
        public UserWindow()
        {
            InitializeComponent();
            var dialogs = new DialogService();
            var nav = new NavigationService();
            DataContext = new UserViewModel(dialogs, nav);
        }
    }
}