using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using Formula1App.Data;
using Formula1App.Models;
using Formula1App.Services;

namespace Formula1App.ViewModels
{
    public class RaceEditViewModel : INotifyPropertyChanged
    {
        private readonly IDialogService _dialogs;
        private readonly int? _raceId;
        private readonly Action _closeOk;
        private readonly Action _closeCancel;

        private string _title = "Добавление этапа";
        private string _name = "";
        private string _country = "";
        private string _city = "";
        private string _dateText = "";
        private bool _isCompleted;

        public string Title
        {
            get => _title;
            set { _title = value; OnPropertyChanged(); }
        }

        public string Name
        {
            get => _name;
            set { _name = value; OnPropertyChanged(); }
        }

        public string Country
        {
            get => _country;
            set { _country = value; OnPropertyChanged(); }
        }

        public string City
        {
            get => _city;
            set { _city = value; OnPropertyChanged(); }
        }

        public string DateText
        {
            get => _dateText;
            set { _dateText = value; OnPropertyChanged(); }
        }

        public bool IsCompleted
        {
            get => _isCompleted;
            set { _isCompleted = value; OnPropertyChanged(); }
        }

        public ICommand SaveCommand { get; }
        public ICommand CancelCommand { get; }

        public RaceEditViewModel(IDialogService dialogs, int? raceId, Action closeOk, Action closeCancel)
        {
            _dialogs = dialogs;
            _raceId = raceId;
            _closeOk = closeOk;
            _closeCancel = closeCancel;

            SaveCommand = new RelayCommand(_ => Save());
            CancelCommand = new RelayCommand(_ => _closeCancel());

            if (_raceId != null)
            {
                Title = "Редактирование этапа";
                LoadRace(_raceId.Value);
            }
        }

        private void LoadRace(int raceId)
        {
            using var db = new AppDbContext();
            var race = db.Races.FirstOrDefault(r => r.Id == raceId);
            if (race == null) return;

            Name = race.Name;
            Country = race.Country;
            City = race.City;
            DateText = race.RaceDate.ToString("dd.MM.yyyy");
            IsCompleted = race.IsCompleted;
        }

        private void Save()
        {
            if (string.IsNullOrWhiteSpace(Name) ||
                string.IsNullOrWhiteSpace(Country) ||
                string.IsNullOrWhiteSpace(City) ||
                string.IsNullOrWhiteSpace(DateText))
            {
                _dialogs.ShowError("Заполните все поля");
                return;
            }

            if (!DateTime.TryParseExact(DateText.Trim(), "dd.MM.yyyy",
                CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime raceDate))
            {
                _dialogs.ShowError("Неверный формат даты. Используйте дд.мм.гггг");
                return;
            }

            using var db = new AppDbContext();

            if (_raceId == null)
            {
                db.Races.Add(new Race
                {
                    Name = Name.Trim(),
                    Country = Country.Trim(),
                    City = City.Trim(),
                    RaceDate = raceDate,
                    IsCompleted = IsCompleted
                });
            }
            else
            {
                var race = db.Races.FirstOrDefault(r => r.Id == _raceId);
                if (race != null)
                {
                    race.Name = Name.Trim();
                    race.Country = Country.Trim();
                    race.City = City.Trim();
                    race.RaceDate = raceDate;
                    race.IsCompleted = IsCompleted;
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
