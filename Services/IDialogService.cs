using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Formula1App.Services
{
    public interface IDialogService
    {
        void ShowError(string message);
        void ShowInfo(string message);
        bool Confirm(string message);
    }
}
