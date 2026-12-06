using Formula1App.Data;
using Formula1App.Models;
using System.Linq;
using System.Windows;

namespace Formula1App.Views
{
    public partial class TeamEditWindow : Window
    {
        private readonly int? _teamId;

        public TeamEditWindow()
        {
            InitializeComponent();
            _teamId = null;
            TitleText.Text = "Добавление команды";
        }

        public TeamEditWindow(int teamId)
        {
            InitializeComponent();
            _teamId = teamId;
            TitleText.Text = "Редактирование команды";
            LoadTeam(teamId);
        }

        private void LoadTeam(int teamId)
        {
            using var db = new AppDbContext();
            var team = db.Teams.FirstOrDefault(t => t.Id == teamId);
            if (team != null)
                NameBox.Text = team.Name;
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(NameBox.Text))
            {
                MessageBox.Show("Введите название команды", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            using var db = new AppDbContext();

            if (_teamId == null)
            {
                db.Teams.Add(new Team { Name = NameBox.Text.Trim() });
            }
            else
            {
                var team = db.Teams.FirstOrDefault(t => t.Id == _teamId);
                if (team != null)
                    team.Name = NameBox.Text.Trim();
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