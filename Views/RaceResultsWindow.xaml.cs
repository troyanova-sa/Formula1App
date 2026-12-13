using Formula1App.ViewModels;
using System.Windows;

namespace Formula1App.Views
{
    public partial class RaceResultsWindow : Window
    {
        public RaceResultsWindow(int raceId, string raceName)
        {
            InitializeComponent();
            DataContext = new RaceResultsViewModel(
                raceId,
                raceName,
                close: () => Close()
            );
        }
    }
}