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
    public class UserViewModel : INotifyPropertyChanged
    {
        public ObservableCollection<RaceItem> Races { get; set; } = new();

        public ObservableCollection<DriverStandingItem> DriverStandings { get; set; } = new();

        public ObservableCollection<TeamStandingItem> TeamStandings { get; set; } = new();


        public ICommand OpenResultsCommand { get; }
        public ICommand LogoutCommand { get; }

        public ICommand ShowRacesCommand { get; }
        public ICommand ShowDriversCommand { get; }

        public ICommand OpenDriverDetailsCommand { get; }

        public ICommand ShowTeamsCommand { get; }

        public UserViewModel()
        {
            OpenResultsCommand = new RelayCommand(OpenResults);
            LogoutCommand = new RelayCommand(Logout);

            ShowRacesCommand = new RelayCommand(_ => CurrentSection = "Races");
            ShowDriversCommand = new RelayCommand(_ =>
            {
                CurrentSection = "Drivers";
                LoadDriverStandings();
            });

            OpenDriverDetailsCommand = new RelayCommand(OpenDriverDetails);

            ShowTeamsCommand = new RelayCommand(_ =>
            {
                CurrentSection = "Teams";
                LoadTeamStandings();
            });

            LoadRaces();
        }

        private void LoadRaces()
        {
            Races.Clear();

            using (var db = new AppDbContext())
            {
                var races = db.Races
                    .OrderBy(r => r.RaceDate)
                    .ToList();

                foreach (var race in races)
                {
                    var winnerResult = db.RaceResults
                        .FirstOrDefault(rr => rr.RaceId == race.Id && rr.Position == 1);

                    string winnerName = "-";

                    if (winnerResult != null)
                    {
                        var driver = db.Drivers.FirstOrDefault(d => d.Id == winnerResult.DriverId);
                        if (driver != null)
                        {
                            winnerName = $"{driver.FirstName} {driver.LastName}";
                        }
                    }

                    Races.Add(new RaceItem
                    {
                        Id = race.Id,
                        Name = race.Name,
                        Country = race.Country,
                        City = race.City,
                        RaceDate = race.RaceDate.ToString("dd.MM.yyyy"),
                        Winner = winnerName
                    });
                }
            }
        }

        private void OpenResults(object? parameter)
        {
            if (parameter is RaceItem race)
            {
                var resultsWindow = new RaceResultsWindow(race.Id, race.Name);
                resultsWindow.ShowDialog();
            }
        }

        private void Logout(object? parameter)
        {
            var loginWindow = new LoginWindow();
            loginWindow.Show();

            Application.Current.Windows.OfType<UserWindow>().FirstOrDefault()?.Close();
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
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
                OnPropertyChanged(nameof(IsDriversVisible));
                OnPropertyChanged(nameof(IsTeamsVisible));
            }
        }

        public bool IsRacesVisible => CurrentSection == "Races";
        public bool IsDriversVisible => CurrentSection == "Drivers";

        public bool IsTeamsVisible => CurrentSection == "Teams";

        private void LoadDriverStandings()
        {
            DriverStandings.Clear();

            using var db = new AppDbContext();

            var drivers = db.Drivers.OrderBy(d => d.LastName).ToList();
            var teams = db.Teams.ToList();
            var results = db.RaceResults.ToList();

            foreach (var driver in drivers)
            {
                var team = teams.FirstOrDefault(t => t.Id == driver.TeamId);
                int totalPoints = results
                    .Where(r => r.DriverId == driver.Id)
                    .Sum(r => r.Points);

                DriverStandings.Add(new DriverStandingItem
                {
                    Id = driver.Id,
                    Number = driver.Number,
                    FullName = $"{driver.FirstName} {driver.LastName}",
                    TeamName = team?.Name ?? "—",
                    TotalPoints = totalPoints
                });
            }

            var sorted = DriverStandings.OrderByDescending(d => d.TotalPoints).ToList();
            DriverStandings.Clear();
            foreach (var item in sorted)
                DriverStandings.Add(item);
        }

        private void OpenDriverDetails(object? parameter)
        {
            if (parameter is DriverStandingItem driver)
            {
                var window = new DriverDetailsWindow(driver.Id, driver.FullName);
                window.ShowDialog();
            }
        }

        private void LoadTeamStandings()
        {
            TeamStandings.Clear();

            using var db = new AppDbContext();

            var teams = db.Teams.OrderBy(t => t.Name).ToList();
            var drivers = db.Drivers.ToList();
            var results = db.RaceResults.ToList();

            foreach (var team in teams)
            {
                var teamDriverIds = drivers
                    .Where(d => d.TeamId == team.Id)
                    .Select(d => d.Id)
                    .ToList();

                int totalPoints = results
                    .Where(r => teamDriverIds.Contains(r.DriverId))
                    .Sum(r => r.Points);

                TeamStandings.Add(new TeamStandingItem
                {
                    Id = team.Id,
                    Name = team.Name,
                    TotalPoints = totalPoints
                });
            }

            var sorted = TeamStandings.OrderByDescending(t => t.TotalPoints).ToList();
            TeamStandings.Clear();
            foreach (var item in sorted)
                TeamStandings.Add(item);
    }

    }

    public class TeamStandingItem
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public int TotalPoints { get; set; }
    }

    public class RaceItem
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string Country { get; set; } = "";
        public string City { get; set; } = "";
        public string RaceDate { get; set; } = "";
        public string Winner { get; set; } = "";
    }
    public class DriverStandingItem
    {
        public int Id { get; set; }
        public int Number { get; set; }
        public string FullName { get; set; } = "";
        public string TeamName { get; set; } = "";
        public int TotalPoints { get; set; }
    }
}