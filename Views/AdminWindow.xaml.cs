using Formula1App.ViewModels;
using System.Windows;

namespace Formula1App.Views
{
    public partial class AdminWindow : Window
    {
        public AdminWindow()
        {
            InitializeComponent();
            DataContext = new AdminViewModel();
        }
    }
}