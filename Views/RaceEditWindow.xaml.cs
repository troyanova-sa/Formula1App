using Formula1App.Data;
using Formula1App.Models;
using System;
using System.Globalization;
using System.Linq;
using System.Windows;

namespace Formula1App.Views
{
    public partial class RaceEditWindow : Window
    {
        private readonly int? _raceId;

        public RaceEditWindow()
        {
            InitializeComponent();
            _raceId = null;
            TitleText.Text = "Добавление этапа";
        }

        public RaceEditWindow(int raceId)
        {
            InitializeComponent();
            _raceId = raceId;
            TitleText.Text = "Редактирование этапа";
            LoadRace(raceId);
        }

        private void LoadRace(int raceId)
        {
            using (var db = new AppDbContext())
            {
                var race = db.Races.FirstOrDefault(r => r.Id == raceId);
                if (race == null) return;

                NameBox.Text = race.Name;
                CountryBox.Text = race.Country;
                CityBox.Text = race.City;
                DateBox.Text = race.RaceDate.ToString("dd.MM.yyyy");
                IsCompletedCheck.IsChecked = race.IsCompleted;
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(NameBox.Text) ||
                string.IsNullOrWhiteSpace(CountryBox.Text) ||
                string.IsNullOrWhiteSpace(CityBox.Text) ||
                string.IsNullOrWhiteSpace(DateBox.Text))
            {
                MessageBox.Show("Заполните все поля", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!DateTime.TryParseExact(DateBox.Text.Trim(), "dd.MM.yyyy",
                CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime raceDate))
            {
                MessageBox.Show("Неверный формат даты. Используйте дд.мм.гггг", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            using (var db = new AppDbContext())
            {
                if (_raceId == null)
                {
                    db.Races.Add(new Race
                    {
                        Name = NameBox.Text.Trim(),
                        Country = CountryBox.Text.Trim(),
                        City = CityBox.Text.Trim(),
                        RaceDate = raceDate,
                        IsCompleted = IsCompletedCheck.IsChecked == true
                    });
                }
                else
                {
                    var race = db.Races.FirstOrDefault(r => r.Id == _raceId);
                    if (race != null)
                    {
                        race.Name = NameBox.Text.Trim();
                        race.Country = CountryBox.Text.Trim();
                        race.City = CityBox.Text.Trim();
                        race.RaceDate = raceDate;
                        race.IsCompleted = IsCompletedCheck.IsChecked == true;
                    }
                }

                db.SaveChanges();
            }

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