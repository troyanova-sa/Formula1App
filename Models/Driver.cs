using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Formula1App.Models
{
    public class Driver
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public int Number { get; set; }          // гоночный номер
        public int TeamId { get; set; }
        public Team Team { get; set; } = null!;
    }
}
