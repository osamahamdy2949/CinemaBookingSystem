using CinemaApp.CinemaItems;
using CinemaApp.TicketsItems;

namespace CinemaApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int length;
            while (true)
            {
                Console.Write("How Many Ticket ? : ");
                if (int.TryParse(Console.ReadLine(), out length))
                    break;

                Console.WriteLine("Invalid Number.");
            };

            Console.WriteLine();

            Console.WriteLine("========== Ticket Booking ==========");
            Cinema cinema = new Cinema();

            cinema.ReadTicketsFromUser(length);

            cinema.PrintAllTickets();

            //Search By Movie Name
            Console.WriteLine();
            Console.WriteLine("========== Search by Movie ==========");
            Console.Write("Enter movie name to search: ");
            string? movieSearch = Console.ReadLine();
            Ticket? foundTicket = cinema[movieSearch!];
            if (foundTicket != null)
            {
                foundTicket.PrintTicket();
            }
            else
            {
                Console.WriteLine("Ticket not found.");
            }

            Console.WriteLine();
            Console.WriteLine("========== Statistics ==========");
            Console.WriteLine($"Total Tickets Sold: {Ticket.GetTotalTicketsSold()}");

            string BookRef01 = BookHelper.GenerateBookingReference();
            string BookRef02 = BookHelper.GenerateBookingReference();
            Console.WriteLine($"Booking Reference 1: {BookRef01}");
            Console.WriteLine($"Booking Reference 1: {BookRef02}");

            int numberOfTicket = 5;
            double pricePerTicket = 80;
            double priceAfterDiscount = BookHelper.CalcGroupDiscount(numberOfTicket, pricePerTicket);
            string discountText = numberOfTicket >= 5 ? "10%" : "0%";

            Console.WriteLine($"Group Discount ({numberOfTicket} tickets x {pricePerTicket} EGP): {priceAfterDiscount} EGP ({discountText} off applied)");
        }
    }
}
