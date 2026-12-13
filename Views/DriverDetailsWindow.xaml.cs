using Formula1App.ViewModels;
using System.Windows;

namespace Formula1App.Views
{
    public partial class DriverDetailsWindow : Window
    {
        public DriverDetailsWindow(int driverId, string driverName)
        {
            InitializeComponent();
            DataContext = new DriverDetailsViewModel(
                driverId,
                driverName,
                close: () => Close()
            );
        }
    }
}