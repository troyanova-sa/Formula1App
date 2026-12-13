using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Formula1App.Models
{
    public class Race
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;        // Гран-при чаго то там, название
        public string Country { get; set; } = null!;    
        public string City { get; set; } = null!;       
        public DateTime RaceDate { get; set; }        
        public bool IsCompleted { get; set; }            // Прошла ли гонка
    }
}
