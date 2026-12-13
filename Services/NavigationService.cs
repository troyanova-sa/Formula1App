using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Formula1App.Views;
using System.Windows;

namespace Formula1App.Services
{
    public class NavigationService : INavigationService
    {
        public void OpenLogin()
        {
            var window = new LoginWindow();
            window.Show();
            CloseRegister();
            CloseAdmin();
            CloseUser();
        }

        public void OpenRegister()
        {
            var window = new RegisterWindow();
            window.Show();
            CloseLogin();
        }

        public void OpenAdmin()
        {
            var window = new AdminWindow();
            window.Show();
            CloseLogin();
        }

        public void OpenUser()
        {
            var window = new UserWindow();
            window.Show();
            CloseLogin();
        }

        public void Shutdown()
        {
            Application.Current.Shutdown();
        }

        private void CloseLogin()
        {
            Application.Current.Windows
                .OfType<LoginWindow>()
                .FirstOrDefault()
                ?.Close();
        }

        private void CloseRegister()
        {
            Application.Current.Windows
                .OfType<RegisterWindow>()
                .FirstOrDefault()
                ?.Close();
        }
        public bool OpenRaceEdit()
        {
            return new RaceEditWindow().ShowDialog() == true;
        }

        public bool OpenRaceEdit(int raceId)
        {
            return new RaceEditWindow(raceId).ShowDialog() == true;
        }

        public bool OpenTeamEdit()
        {
            return new TeamEditWindow().ShowDialog() == true;
        }

        public bool OpenTeamEdit(int teamId)
        {
            return new TeamEditWindow(teamId).ShowDialog() == true;
        }

        public bool OpenDriverEdit()
        {
            return new DriverEditWindow().ShowDialog() == true;
        }

        public bool OpenDriverEdit(int driverId)
        {
            return new DriverEditWindow(driverId).ShowDialog() == true;
        }

        public bool OpenRaceResultsEdit(int raceId, string raceName)
        {
            return new RaceResultsEditWindow(raceId, raceName).ShowDialog() == true;
        }

        public void OpenRaceResults(int raceId, string raceName)
        {
            new RaceResultsWindow(raceId, raceName).ShowDialog();
        }

        public void OpenDriverDetails(int driverId, string driverName)
        {
            new DriverDetailsWindow(driverId, driverName).ShowDialog();
        }

        private void CloseAdmin()
        {
            Application.Current.Windows.OfType<AdminWindow>().FirstOrDefault()?.Close();
        }

        private void CloseUser()
        {
            Application.Current.Windows.OfType<UserWindow>().FirstOrDefault()?.Close();
        }
    }
}
