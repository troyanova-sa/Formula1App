using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Formula1App.Data;
using Formula1App.Models;
using Formula1App.Services;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace Formula1App.ViewModels
{
    public class RaceResultsEditViewModel : INotifyPropertyChanged
    {
        private readonly IDialogService _dialogs;
        private readonly int _raceId;
        private readonly Action _closeOk;
        private readonly Action _closeCancel;

        public string Title { get; }
        public ObservableCollection<ResultRow> Rows { get; } = new();

        public ICommand SaveCommand { get; }
        public ICommand CancelCommand { get; }

        public RaceResultsEditViewModel(IDialogService dialogs,int raceId,string raceName,Action closeOk,Action closeCancel)
        {
            _dialogs = dialogs;
            _raceId = raceId;
            Title = $"Результаты: {raceName}";
            _closeOk = closeOk;
            _closeCancel = closeCancel;

            SaveCommand = new RelayCommand(_ => Save());
            CancelCommand = new RelayCommand(_ => _closeCancel());

            LoadData();
        }

        private void LoadData()
        {
            Rows.Clear();

            using var db = new AppDbContext();

            var drivers = db.Drivers.OrderBy(d => d.LastName).ToList();
            var teams = db.Teams.ToList();
            var existing = db.RaceResults.Where(rr => rr.RaceId == _raceId).ToList();

            foreach (var driver in drivers)
            {
                var team = teams.FirstOrDefault(t => t.Id == driver.TeamId);
                var result = existing.FirstOrDefault(r => r.DriverId == driver.Id);

                Rows.Add(new ResultRow
                {
                    DriverId = driver.Id,
                    DriverName = $"{driver.FirstName} {driver.LastName}",
                    TeamName = team?.Name ?? "—",
                    Position = result?.Position ?? 0,
                    Points = result?.Points ?? 0
                });
            }

            SortRows();
        }

        private void SortRows()
        {
            var sorted = Rows
                .OrderBy(r => r.Position == 0 ? int.MaxValue : r.Position)
                .ThenByDescending(r => r.Points)
                .ThenBy(r => r.DriverName)
                .ToList();

            Rows.Clear();
            foreach (var row in sorted)
                Rows.Add(row);
        }

        private void Save()
        {
            using var db = new AppDbContext();

            var old = db.RaceResults.Where(rr => rr.RaceId == _raceId).ToList();
            db.RaceResults.RemoveRange(old);

            foreach (var row in Rows)
            {
                if (row.Position <= 0) continue;

                db.RaceResults.Add(new RaceResult
                {
                    RaceId = _raceId,
                    DriverId = row.DriverId,
                    Position = row.Position,
                    Points = row.Points
                });
            }

            var race = db.Races.FirstOrDefault(r => r.Id == _raceId);
            if (race != null)
                race.IsCompleted = true;

            db.SaveChanges();
            _dialogs.ShowInfo("Результаты сохранены");
            _closeOk();
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    public class ResultRow : INotifyPropertyChanged
    {
        private int _position;
        private int _points;

        public int DriverId { get; set; }
        public string DriverName { get; set; } = "";
        public string TeamName { get; set; } = "";

        public int Position
        {
            get => _position;
            set { _position = value; OnPropertyChanged(); }
        }

        public int Points
        {
            get => _points;
            set { _points = value; OnPropertyChanged(); }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
