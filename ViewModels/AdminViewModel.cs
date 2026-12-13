using Formula1App.Data;
using Formula1App.Models;
using Formula1App.Views;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using Formula1App.Services;

namespace Formula1App.ViewModels
{
    public class AdminViewModel : INotifyPropertyChanged
    {
        private readonly IDialogService _dialogs;
        private readonly INavigationService _nav;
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

        public ICommand RaceResultsCommand { get; }

        public AdminViewModel(IDialogService dialogs, INavigationService nav)
        {
            _dialogs = dialogs;
            _nav = nav;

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

            RaceResultsCommand = new RelayCommand(OpenRaceResults, _ => SelectedRace != null);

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
            if (_nav.OpenRaceEdit())
                LoadRaces();
        }

        private void EditRace(object? parameter)
        {
            if (SelectedRace == null) return;
            if (_nav.OpenRaceEdit(SelectedRace.Id))
                LoadRaces();
        }

        private void DeleteRace(object? parameter)
        {
            if (SelectedRace == null) return;

            if (!_dialogs.Confirm($"Удалить этап \"{SelectedRace.Name}\"?"))
                return;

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
            if (_nav.OpenTeamEdit())
                LoadTeams();
        }

        private void EditTeam(object? parameter)
        {
            if (SelectedTeam == null) return;
            if (_nav.OpenTeamEdit(SelectedTeam.Id))
                LoadTeams();
        }

        private void DeleteTeam(object? parameter)
        {
            if (SelectedTeam == null) return;

            using var db = new AppDbContext();

            bool hasDrivers = db.Drivers.Any(d => d.TeamId == SelectedTeam.Id);
            if (hasDrivers)
            {
                _dialogs.ShowError("Нельзя удалить команду, у которой есть пилоты.\nСначала удалите или переведите пилотов.");
                return;
            }

            if (!_dialogs.Confirm($"Удалить команду \"{SelectedTeam.Name}\"?"))
                return;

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
        }

        private void AddDriver(object? parameter)
        {
            if (_nav.OpenDriverEdit())
                LoadDrivers();
        }

        private void EditDriver(object? parameter)
        {
            if (SelectedDriver == null) return;
            if (_nav.OpenDriverEdit(SelectedDriver.Id))
                LoadDrivers();
        }

        private void DeleteDriver(object? parameter)
        {
            if (SelectedDriver == null) return;

            using var db = new AppDbContext();

            bool hasResults = db.RaceResults.Any(rr => rr.DriverId == SelectedDriver.Id);
            if (hasResults)
            {
                _dialogs.ShowError("Нельзя удалить пилота, у которого есть результаты гонок.");
                return;
            }

            if (!_dialogs.Confirm($"Удалить пилота {SelectedDriver.FirstName} {SelectedDriver.LastName}?"))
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
            _nav.OpenLogin();
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        private void OpenRaceResults(object? parameter)
        {
            if (SelectedRace == null) return;
            if (_nav.OpenRaceResultsEdit(SelectedRace.Id, SelectedRace.Name))
                LoadRaces();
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