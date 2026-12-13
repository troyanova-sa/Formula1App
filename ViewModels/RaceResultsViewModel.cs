using Formula1App.Data;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using Formula1App.Models;

namespace Formula1App.ViewModels
{
    public class RaceResultsViewModel
    {
        public string Title { get; }
        public ObservableCollection<RaceResultRow> Rows { get; } = new();
        public ICommand CloseCommand { get; }

        public RaceResultsViewModel(int raceId, string raceName, Action close)
        {
            Title = $"Результаты: {raceName}";
            CloseCommand = new RelayCommand(_ => close());
            Load(raceId);
        }

        private void Load(int raceId)
        {
            using var db = new AppDbContext();

            var results = db.RaceResults
                .Where(rr => rr.RaceId == raceId)
                .OrderBy(rr => rr.Position)
                .ToList();

            foreach (var rr in results)
            {
                var driver = db.Drivers.FirstOrDefault(d => d.Id == rr.DriverId);
                var team = driver != null
                    ? db.Teams.FirstOrDefault(t => t.Id == driver.TeamId)
                    : null;

                Rows.Add(new RaceResultRow
                {
                    Position = rr.Position,
                    DriverName = driver != null ? $"{driver.FirstName} {driver.LastName}" : "—",
                    TeamName = team?.Name ?? "—",
                    Points = rr.Points
                });
            }
        }
    }

    public class RaceResultRow
    {
        public int Position { get; set; }
        public string DriverName { get; set; } = "";
        public string TeamName { get; set; } = "";
        public int Points { get; set; }
    }
}