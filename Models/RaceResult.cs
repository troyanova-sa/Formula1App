using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Formula1App.Models
{
    public class RaceResult
    {
        public int Id { get; set; }
        public int RaceId { get; set; }
        public int DriverId { get; set; }
        public int Points { get; set; }          // Очки, которые получил пилот
        public int Position { get; set; }        // Место, там 1 2 3 

        // Связи
        public Race Race { get; set; } = null!;
        public Driver Driver { get; set; } = null!;
    }
}
