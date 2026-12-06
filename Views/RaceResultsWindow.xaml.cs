using Formula1App.Data;
using System.Linq;
using System.Windows;

namespace Formula1App.Views
{
    public partial class RaceResultsWindow : Window
    {
        public RaceResultsWindow(int raceId, string raceName)
        {
            InitializeComponent();

            TitleText.Text = $"Результаты: {raceName}";
            LoadResults(raceId);
        }

        private void LoadResults(int raceId)
        {
            using (var db = new AppDbContext())
            {
                var results = db.RaceResults
                    .Where(rr => rr.RaceId == raceId)
                    .OrderBy(rr => rr.Position)
                    .ToList()
                    .Select(rr =>
                    {
                        var driver = db.Drivers.FirstOrDefault(d => d.Id == rr.DriverId);
                        var team = driver != null
                            ? db.Teams.FirstOrDefault(t => t.Id == driver.TeamId)
                            : null;

                        return new
                        {
                            Position = rr.Position,
                            DriverName = driver != null ? $"{driver.FirstName} {driver.LastName}" : "Неизвестно",
                            TeamName = team?.Name ?? "Неизвестно",
                            Points = rr.Points
                        };
                    })
                    .ToList();

                ResultsGrid.ItemsSource = results;
            }
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}