using Formula1App.Data;
using Formula1App.Models;
using Formula1App.Views;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;

namespace Formula1App.ViewModels
{
    public class AdminViewModel : INotifyPropertyChanged
    {
        public ObservableCollection<RaceItem> Races { get; set; } = new();

        private RaceItem? _selectedRace;
        public RaceItem? SelectedRace
        {
            get => _selectedRace;
            set
            {
                _selectedRace = value;
                OnPropertyChanged();
            }
        }

        public ObservableCollection<DriverItem> Drivers { get; set; } = new();

        private DriverItem? _selectedDriver;
        public DriverItem? SelectedDriver
        {
            get => _selectedDriver;
            set
            {
                _selectedDriver = value;
                OnPropertyChanged();
            }
        }

        public bool IsDriversVisible => CurrentSection == "Drivers";

        public ObservableCollection<Team> Teams { get; set; } = new();

        private Team? _selectedTeam;
        public Team? SelectedTeam
        {
            get => _selectedTeam;
            set
            {
                _selectedTeam = value;
                OnPropertyChanged();
            }
        }

        private string _currentSection = "Races";
        public string CurrentSection
        {
            get => _currentSection;
            set
            {
                _currentSection = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(IsRacesVisible));
                OnPropertyChanged(nameof(IsTeamsVisible));
                OnPropertyChanged(nameof(IsDriversVisible));
            }
        }

        public bool IsRacesVisible => CurrentSection == "Races";
        public bool IsTeamsVisible => CurrentSection == "Teams";

        public ICommand ShowRacesCommand { get; }
        public ICommand ShowTeamsCommand { get; }

        public ICommand AddRaceCommand { get; }
        public ICommand EditRaceCommand { get; }
        public ICommand DeleteRaceCommand { get; }

        public ICommand AddTeamCommand { get; }
        public ICommand EditTeamCommand { get; }
        public ICommand DeleteTeamCommand { get; }

        public ICommand ShowDriversCommand { get; }
        public ICommand AddDriverCommand { get; }
        public ICommand EditDriverCommand { get; }
        public ICommand DeleteDriverCommand { get; }

        public ICommand LogoutCommand { get; }

        public AdminViewModel()
        {
            ShowRacesCommand = new RelayCommand(_ => CurrentSection = "Races");
            ShowTeamsCommand = new RelayCommand(_ => CurrentSection = "Teams");
            ShowDriversCommand = new RelayCommand(_ => CurrentSection = "Drivers");

            AddRaceCommand = new RelayCommand(AddRace);
            EditRaceCommand = new RelayCommand(EditRace, _ => SelectedRace != null);
            DeleteRaceCommand = new RelayCommand(DeleteRace, _ => SelectedRace != null);

            AddTeamCommand = new RelayCommand(AddTeam);
            EditTeamCommand = new RelayCommand(EditTeam, _ => SelectedTeam != null);
            DeleteTeamCommand = new RelayCommand(DeleteTeam, _ => SelectedTeam != null);

            AddDriverCommand = new RelayCommand(AddDriver);
            EditDriverCommand = new RelayCommand(EditDriver, _ => SelectedDriver != null);
            DeleteDriverCommand = new RelayCommand(DeleteDriver, _ => SelectedDriver != null);

            LogoutCommand = new RelayCommand(Logout);

            LoadRaces();
            LoadTeams();
            LoadDrivers();
        }

        private void LoadRaces()
        {
            Races.Clear();
            using var db = new AppDbContext();
            foreach (var race in db.Races.OrderBy(r => r.RaceDate).ToList())
            {
                Races.Add(new RaceItem
                {
                    Id = race.Id,
                    Name = race.Name,
                    Country = race.Country,
                    City = race.City,
                    RaceDate = race.RaceDate.ToString("dd.MM.yyyy"),
                    Winner = race.IsCompleted ? "Проведён" : "Предстоит"
                });
            }
        }

        private void AddRace(object? parameter)
        {
            var window = new RaceEditWindow();
            if (window.ShowDialog() == true) LoadRaces();
        }

        private void EditRace(object? parameter)
        {
            if (SelectedRace == null) return;
            var window = new RaceEditWindow(SelectedRace.Id);
            if (window.ShowDialog() == true) LoadRaces();
        }

        private void DeleteRace(object? parameter)
        {
            if (SelectedRace == null) return;

            if (MessageBox.Show($"Удалить этап \"{SelectedRace.Name}\"?", "Подтверждение",
                MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes) return;

            using var db = new AppDbContext();
            var results = db.RaceResults.Where(rr => rr.RaceId == SelectedRace.Id).ToList();
            db.RaceResults.RemoveRange(results);

            var race = db.Races.FirstOrDefault(r => r.Id == SelectedRace.Id);
            if (race != null)
            {
                db.Races.Remove(race);
                db.SaveChanges();
            }
            LoadRaces();
        }

        private void LoadTeams()
        {
            Teams.Clear();
            using var db = new AppDbContext();
            foreach (var team in db.Teams.OrderBy(t => t.Name).ToList())
            {
                Teams.Add(team);
            }
        }

        private void AddTeam(object? parameter)
        {
            var window = new TeamEditWindow();
            if (window.ShowDialog() == true) LoadTeams();
        }

        private void EditTeam(object? parameter)
        {
            if (SelectedTeam == null) return;
            var window = new TeamEditWindow(SelectedTeam.Id);
            if (window.ShowDialog() == true) LoadTeams();
        }

        private void DeleteTeam(object? parameter)
        {
            if (SelectedTeam == null) return;

            using var db = new AppDbContext();

            bool hasDrivers = db.Drivers.Any(d => d.TeamId == SelectedTeam.Id);
            if (hasDrivers)
            {
                MessageBox.Show("Нельзя удалить команду, у которой есть пилоты.\nСначала удалите или переведите пилотов.",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (MessageBox.Show($"Удалить команду \"{SelectedTeam.Name}\"?", "Подтверждение",
                MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes) return;

            var team = db.Teams.FirstOrDefault(t => t.Id == SelectedTeam.Id);
            if (team != null)
            {
                db.Teams.Remove(team);
                db.SaveChanges();
            }
            LoadTeams();
        }

        private void LoadDrivers()
        {
            Drivers.Clear();
            using var db = new AppDbContext();

            var drivers = db.Drivers.OrderBy(d => d.LastName).ToList();
            var teams = db.Teams.ToList();

            foreach (var d in drivers)
            {
                var team = teams.FirstOrDefault(t => t.Id == d.TeamId);
                Drivers.Add(new DriverItem
                {
                    Id = d.Id,
                    FirstName = d.FirstName,
                    LastName = d.LastName,
                    Number = d.Number,
                    TeamId = d.TeamId,
                    TeamName = team?.Name ?? "—"
                });
            }
            MessageBox.Show($"Пилотов загружено: {Drivers.Count}");

        }

        private void AddDriver(object? parameter)
        {
            var window = new DriverEditWindow();
            if (window.ShowDialog() == true) LoadDrivers();
        }

        private void EditDriver(object? parameter)
        {
            if (SelectedDriver == null) return;
            var window = new DriverEditWindow(SelectedDriver.Id);
            if (window.ShowDialog() == true) LoadDrivers();
        }

        private void DeleteDriver(object? parameter)
        {
            if (SelectedDriver == null) return;

            using var db = new AppDbContext();

            bool hasResults = db.RaceResults.Any(rr => rr.DriverId == SelectedDriver.Id);
            if (hasResults)
            {
                MessageBox.Show("Нельзя удалить пилота, у которого есть результаты гонок.",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (MessageBox.Show($"Удалить пилота {SelectedDriver.FirstName} {SelectedDriver.LastName}?",
                "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
                return;

            var driver = db.Drivers.FirstOrDefault(d => d.Id == SelectedDriver.Id);
            if (driver != null)
            {
                db.Drivers.Remove(driver);
                db.SaveChanges();
            }
            LoadDrivers();
        }
        private void Logout(object? parameter)
        {
            new LoginWindow().Show();
            Application.Current.Windows.OfType<AdminWindow>().FirstOrDefault()?.Close();
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    } 

    public class DriverItem
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = "";
        public string LastName { get; set; } = "";
        public int Number { get; set; }
        public int TeamId { get; set; }
        public string TeamName { get; set; } = "";
    }
}