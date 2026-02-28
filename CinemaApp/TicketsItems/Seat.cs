using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CinemaApp.TicketsItems
{
    public struct Seat
    {
        public char row { get; set; }
        public int chair { get; set; }
        public Seat(char row, int chair)
        {
            this.row = row;
            this.chair = chair;
        }

        public override string ToString()
        {
            return $"{row}-{chair}";
        }
    }
}
