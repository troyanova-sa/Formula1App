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
    public class RegisterViewModel : INotifyPropertyChanged
    {

        private readonly IDialogService _dialogs;
        private readonly INavigationService _nav;


        private string _login = "";
        private string _password = "";
        private string _confirmPassword = "";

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

        public string ConfirmPassword
        {
            get => _confirmPassword;
            set
            {
                _confirmPassword = value;
                OnPropertyChanged();
            }
        }

        public ICommand RegisterCommand { get; }
        public ICommand LoginCommand { get; }
        public ICommand ExitCommand { get; }

        public RegisterViewModel(IDialogService dialogs, INavigationService nav)
        {
            _dialogs = dialogs;
            _nav = nav;

            RegisterCommand = new RelayCommand(ExecuteRegister);
            LoginCommand = new RelayCommand(ExecuteLogin);
            ExitCommand = new RelayCommand(ExecuteExit);
        }

        private void ExecuteRegister(object? parameter)
        {
            if (string.IsNullOrWhiteSpace(Login) || string.IsNullOrWhiteSpace(Password))
            {
                _dialogs.ShowError("Заполните все поля");
                return;
            }

            if (Password != ConfirmPassword)
            {
                _dialogs.ShowError("Пароли не совпадают");
                return;
            }

            if (Password.Length < 4)
            {
                _dialogs.ShowError("Пароль должен быть не короче 4 символов");
                return;
            }

            using (var db = new AppDbContext())
            {
                if (db.Users.Any(u => u.Login == Login))
                {
                    _dialogs.ShowError("Такой логин уже существует");
                    return;
                }

                var userRole = db.Roles.FirstOrDefault(r => r.Name == "User");
                if (userRole == null)
                {
                    _dialogs.ShowError("Ошибка системы: роль User не найдена");
                    return;
                }

                db.Users.Add(new User
                {
                    Login = Login,
                    Password = Password,
                    RoleId = userRole.Id
                });
                db.SaveChanges();
            }
            _dialogs.ShowInfo("Регистрация прошла успешно. Теперь вы можете войти.");
            _nav.OpenLogin();
        }

        private void ExecuteLogin(object? parameter)
        {
            _nav.OpenLogin();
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