using Formula1App.Data;
using Formula1App.Models;
using Formula1App.Views;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using Formula1App.Services;

namespace Formula1App.ViewModels
{
    public class LoginViewModel : INotifyPropertyChanged
    {
        private readonly IDialogService _dialogs;
        private readonly INavigationService _nav;

        private string _login = "";
        private string _password = "";

        public string Login
        {
            get => _login;
            set
            {
                _login = value;
                OnPropertyChanged();
            }
        }

        public string Password
        {
            get => _password;
            set
            {
                _password = value;
                OnPropertyChanged();
            }
        }

        public ICommand LoginCommand { get; }
        public ICommand RegisterCommand { get; }
        public ICommand ExitCommand { get; }

        public LoginViewModel(IDialogService dialogs, INavigationService nav)
        {
            _dialogs = dialogs;
            _nav = nav;
            LoginCommand = new RelayCommand(ExecuteLogin);
            RegisterCommand = new RelayCommand(ExecuteRegister);
            ExitCommand = new RelayCommand(ExecuteExit);
        }

        private void ExecuteLogin(object? parameter)
        {
            if (string.IsNullOrWhiteSpace(Login) || string.IsNullOrWhiteSpace(Password))
            {
                _dialogs.ShowError("Введите логин и пароль");
                return;
            }

            using (var db = new AppDbContext())
            {
                var user = db.Users
                    .FirstOrDefault(u => u.Login == Login && u.Password == Password);

                if (user == null)
                {
                    _dialogs.ShowError("Неверный логин или пароль");
                    return;
                }

                db.Entry(user).Reference(u => u.Role).Load();

                if (user.Role.Name == "Admin")
                {
                    _nav.OpenAdmin();
                }
                else
                {
                    _nav.OpenUser();
                }
            }
        }

        private void ExecuteRegister(object? parameter)
        {
            _nav.OpenRegister();
        }

        private void ExecuteExit(object? parameter)
        {
            _nav.Shutdown();
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}