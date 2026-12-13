using Formula1App.Data;
using Formula1App.Models;
using Formula1App.Services;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace Formula1App.ViewModels
{
    public class DriverEditViewModel : INotifyPropertyChanged
    {
        private readonly IDialogService _dialogs;
        private readonly int? _driverId;
        private readonly Action _closeOk;
        private readonly Action _closeCancel;

        private string _title = "Добавление пилота";
        private string _firstName = "";
        private string _lastName = "";
        private string _numberText = "";
        private int? _selectedTeamId;

        public string Title
        {
            get => _title;
            set { _title = value; OnPropertyChanged(); }
        }

        public string FirstName
        {
            get => _firstName;
            set { _firstName = value; OnPropertyChanged(); }
        }

        public string LastName
        {
            get => _lastName;
            set { _lastName = value; OnPropertyChanged(); }
        }

        public string NumberText
        {
            get => _numberText;
            set { _numberText = value; OnPropertyChanged(); }
        }

        public int? SelectedTeamId
        {
            get => _selectedTeamId;
            set { _selectedTeamId = value; OnPropertyChanged(); }
        }

        public ObservableCollection<Team> Teams { get; } = new();

        public ICommand SaveCommand { get; }
        public ICommand CancelCommand { get; }

        public DriverEditViewModel(IDialogService dialogs, int? driverId, Action closeOk, Action closeCancel)
        {
            _dialogs = dialogs;
            _driverId = driverId;
            _closeOk = closeOk;
            _closeCancel = closeCancel;

            SaveCommand = new RelayCommand(_ => Save());
            CancelCommand = new RelayCommand(_ => _closeCancel());

            LoadTeams();

            if (_driverId != null)
            {
                Title = "Редактирование пилота";
                LoadDriver(_driverId.Value);
            }
        }

        private void LoadTeams()
        {
            Teams.Clear();
            using var db = new AppDbContext();
            foreach (var t in db.Teams.OrderBy(t => t.Name).ToList())
                Teams.Add(t);
        }

        private void LoadDriver(int driverId)
        {
            using var db = new AppDbContext();
            var driver = db.Drivers.FirstOrDefault(d => d.Id == driverId);
            if (driver == null) return;

            FirstName = driver.FirstName;
            LastName = driver.LastName;
            NumberText = driver.Number.ToString();
            SelectedTeamId = driver.TeamId;
        }

        private void Save()
        {
            if (string.IsNullOrWhiteSpace(FirstName) ||
                string.IsNullOrWhiteSpace(LastName) ||
                string.IsNullOrWhiteSpace(NumberText) ||
                SelectedTeamId == null)
            {
                _dialogs.ShowError("Заполните все поля");
                return;
            }

            if (!int.TryParse(NumberText.Trim(), out int number))
            {
                _dialogs.ShowError("Номер должен быть числом");
                return;
            }

            using var db = new AppDbContext();

            if (_driverId == null)
            {
                db.Drivers.Add(new Driver
                {
                    FirstName = FirstName.Trim(),
                    LastName = LastName.Trim(),
                    Number = number,
                    TeamId = SelectedTeamId.Value
                });
            }
            else
            {
                var driver = db.Drivers.FirstOrDefault(d => d.Id == _driverId);
                if (driver != null)
                {
                    driver.FirstName = FirstName.Trim();
                    driver.LastName = LastName.Trim();
                    driver.Number = number;
                    driver.TeamId = SelectedTeamId.Value;
                }
            }

            db.SaveChanges();
            _closeOk();
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}