using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Formula1App.Services
{
    public interface INavigationService
    {
        void OpenLogin();
        void OpenRegister();
        void OpenAdmin();
        void OpenUser();
        void Shutdown();
        bool OpenRaceEdit();
        bool OpenRaceEdit(int raceId);
        bool OpenTeamEdit();
        bool OpenTeamEdit(int teamId);
        bool OpenDriverEdit();
        bool OpenDriverEdit(int driverId);
        bool OpenRaceResultsEdit(int raceId, string raceName);

        void OpenRaceResults(int raceId, string raceName);
        void OpenDriverDetails(int driverId, string driverName);
    }
}
