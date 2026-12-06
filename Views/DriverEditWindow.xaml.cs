using Formula1App.Data;
using Formula1App.Models;
using System.Linq;
using System.Windows;

namespace Formula1App.Views
{
    public partial class DriverEditWindow : Window
    {
        private readonly int? _driverId;

        public DriverEditWindow()
        {
            InitializeComponent();
            _driverId = null;
            TitleText.Text = "Добавление пилота";
            LoadTeams();
        }

        public DriverEditWindow(int driverId)
        {
            InitializeComponent();
            _driverId = driverId;
            TitleText.Text = "Редактирование пилота";
            LoadTeams();
            LoadDriver(driverId);
        }

        private void LoadTeams()
        {
            using var db = new AppDbContext();
            TeamCombo.ItemsSource = db.Teams.OrderBy(t => t.Name).ToList();
        }

        private void LoadDriver(int driverId)
        {
            using var db = new AppDbContext();
            var driver = db.Drivers.FirstOrDefault(d => d.Id == driverId);
            if (driver == null) return;

            FirstNameBox.Text = driver.FirstName;
            LastNameBox.Text = driver.LastName;
            NumberBox.Text = driver.Number.ToString();
            TeamCombo.SelectedValue = driver.TeamId;
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(FirstNameBox.Text) ||
                string.IsNullOrWhiteSpace(LastNameBox.Text) ||
                string.IsNullOrWhiteSpace(NumberBox.Text) ||
                TeamCombo.SelectedValue == null)
            {
                MessageBox.Show("Заполните все поля", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!int.TryParse(NumberBox.Text.Trim(), out int number))
            {
                MessageBox.Show("Номер должен быть числом", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            int teamId = (int)TeamCombo.SelectedValue;

            using var db = new AppDbContext();

            if (_driverId == null)
            {
                db.Drivers.Add(new Driver
                {
                    FirstName = FirstNameBox.Text.Trim(),
                    LastName = LastNameBox.Text.Trim(),
                    Number = number,
                    TeamId = teamId
                });
            }
            else
            {
                var driver = db.Drivers.FirstOrDefault(d => d.Id == _driverId);
                if (driver != null)
                {
                    driver.FirstName = FirstNameBox.Text.Trim();
                    driver.LastName = LastNameBox.Text.Trim();
                    driver.Number = number;
                    driver.TeamId = teamId;
                }
            }

            db.SaveChanges();
            DialogResult = true;
            Close();
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}