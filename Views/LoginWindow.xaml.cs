using Formula1App.Services;
using Formula1App.ViewModels;
using System.Windows;
using System.Windows.Controls;

namespace Formula1App.Views
{
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();

            var dialogs = new DialogService();
            var nav = new NavigationService();
            DataContext = new LoginViewModel(dialogs, nav);
        }

        private void PasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
        {
            if (DataContext is LoginViewModel vm)
            {
                vm.Password = ((PasswordBox)sender).Password;
            }
        }
    }
}