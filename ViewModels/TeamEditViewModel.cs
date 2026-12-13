using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Formula1App.Data;
using Formula1App.Models;
using Formula1App.Services;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace Formula1App.ViewModels
{
    public class TeamEditViewModel : INotifyPropertyChanged
    {
        private readonly IDialogService _dialogs;
        private readonly int? _teamId;
        private readonly Action _closeOk;
        private readonly Action _closeCancel;

        private string _name = "";
        private string _title = "Добавление команды";

        public string Title
        {
            get => _title;
            set { _title = value; OnPropertyChanged(); }
        }

        public string Name
        {
            get => _name;
            set { _name = value; OnPropertyChanged(); }
        }

        public ICommand SaveCommand { get; }
        public ICommand CancelCommand { get; }

        public TeamEditViewModel(IDialogService dialogs, int? teamId, Action closeOk, Action closeCancel)
        {
            _dialogs = dialogs;
            _teamId = teamId;
            _closeOk = closeOk;
            _closeCancel = closeCancel;

            SaveCommand = new RelayCommand(_ => Save());
            CancelCommand = new RelayCommand(_ => _closeCancel());

            if (_teamId != null)
            {
                Title = "Редактирование команды";
                LoadTeam(_teamId.Value);
            }
        }

        private void LoadTeam(int teamId)
        {
            using var db = new AppDbContext();
            var team = db.Teams.FirstOrDefault(t => t.Id == teamId);
            if (team != null)
                Name = team.Name;
        }

        private void Save()
        {
            if (string.IsNullOrWhiteSpace(Name))
            {
                _dialogs.ShowError("Введите название команды");
                return;
            }

            using var db = new AppDbContext();

            if (_teamId == null)
            {
                db.Teams.Add(new Team { Name = Name.Trim() });
            }
            else
            {
                var team = db.Teams.FirstOrDefault(t => t.Id == _teamId);
                if (team != null)
                    team.Name = Name.Trim();
            }

            db.SaveChanges();
            _closeOk();
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
