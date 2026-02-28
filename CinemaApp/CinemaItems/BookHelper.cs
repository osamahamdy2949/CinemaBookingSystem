using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CinemaApp.CinemaItems
{
    public static class BookHelper
    {
        static private int _bookingCounter = 0;
        public static double CalcGroupDiscount(int numberOfTickets, double pricePerTicket)
        {
            double total = numberOfTickets * pricePerTicket;

            if (numberOfTickets >= 5)
            {
                total -= total * 0.10;
            }

            return total;
        }

        public static string GenerateBookingReference()
        {
            _bookingCounter++;
            return $"BK-{_bookingCounter}";
        }
    }
}
