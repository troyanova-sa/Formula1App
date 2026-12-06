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

        public ICommand OpenResultsCommand { get; }
        public ICommand LogoutCommand { get; }

        public UserViewModel()
        {
            OpenResultsCommand = new RelayCommand(OpenResults);
            LogoutCommand = new RelayCommand(Logout);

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
}