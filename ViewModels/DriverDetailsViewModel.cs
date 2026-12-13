using Formula1App.Data;
using Formula1App.Models;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;

namespace Formula1App.ViewModels
{
    public class DriverDetailsViewModel
    {
        public string Title { get; }
        public ObservableCollection<DriverResultRow> Rows { get; } = new();
        public ICommand CloseCommand { get; }

        public DriverDetailsViewModel(int driverId, string driverName, Action close)
        {
            Title = driverName;
            CloseCommand = new RelayCommand(_ => close());
            Load(driverId);
        }

        private void Load(int driverId)
        {
            using var db = new AppDbContext();

            var results = db.RaceResults
                .Where(rr => rr.DriverId == driverId)
                .ToList();

            var races = db.Races.ToList();

            foreach (var rr in results.OrderBy(r =>
            {
                var race = races.FirstOrDefault(x => x.Id == r.RaceId);
                return race?.RaceDate ?? default;
            }))
            {
                var race = races.FirstOrDefault(r => r.Id == rr.RaceId);
                Rows.Add(new DriverResultRow
                {
                    RaceName = race?.Name ?? "—",
                    RaceDate = race?.RaceDate.ToString("dd.MM.yyyy") ?? "—",
                    Position = rr.Position,
                    Points = rr.Points
                });
            }
        }
    }

    public class DriverResultRow
    {
        public string RaceName { get; set; } = "";
        public string RaceDate { get; set; } = "";
        public int Position { get; set; }
        public int Points { get; set; }
    }
}