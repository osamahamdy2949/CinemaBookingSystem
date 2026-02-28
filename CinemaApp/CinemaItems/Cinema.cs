using CinemaApp.TicketsItems;
using System;
using System.Collections.Generic;

namespace CinemaApp.CinemaItems
{
    public class Cinema
    {
        private List<Ticket> _tickets;

        //Constructor
        public Cinema()
        {
            _tickets = new List<Ticket>();
        }

        // Indexer by number
        public Ticket this[int index]
        {
            get
            {
                if (index < 0 || index >= _tickets.Count)
                    throw new IndexOutOfRangeException("Invalid ticket index.");

                return _tickets[index];
            }
            set
            {
                if (index < 0 || index >= _tickets.Count)
                    throw new IndexOutOfRangeException("Invalid ticket index.");

                _tickets[index] = value;
            }
        }

        // Indexer by movie name
        public Ticket? this[string movieName]
        {
            get
            {
                return _tickets.FirstOrDefault(t => t.MovieName == movieName);
            }
        }

        public bool AddTicket(Ticket ticket)
        {
            _tickets.Add(ticket);
            return true;
        }

        public void ReadTicketsFromUser(int length)
        {
            for (int i = 0; i < length; i++)
            {
                Console.WriteLine($"\nEnter data for Ticket {i + 1}:");

                // Movie Name
                string? movieName;
                do
                {
                    Console.Write("Enter Movie Name: ");
                    movieName = Console.ReadLine();
                }
                while (string.IsNullOrWhiteSpace(movieName));

                // Ticket Type
                TicketType ticketType;
                while (true)
                {
                    Console.Write("Enter Ticket Type (0 = Standard, 1 = VIP, 2 = IMAX): ");
                    if (int.TryParse(Console.ReadLine(), out int typeValue) &&
                        Enum.IsDefined(typeof(TicketType), typeValue))
                    {
                        ticketType = (TicketType)typeValue;
                        break;
                    }
                    Console.WriteLine("Invalid Ticket Type. Try again.");
                }

                // Seat Row
                char row;
                while (true)
                {
                    Console.Write("Enter Seat Row (A-Z): ");
                    string? input = Console.ReadLine();

                    if (!string.IsNullOrWhiteSpace(input) &&
                        input.Length == 1 &&
                        char.IsLetter(input[0]))
                    {
                        row = char.ToUpper(input[0]);
                        break;
                    }

                    Console.WriteLine("Invalid Row. Enter one letter only.");
                }

                // Seat Number
                int chair;
                while (true)
                {
                    Console.Write("Enter Seat Number: ");
                    if (int.TryParse(Console.ReadLine(), out chair) && chair > 0)
                        break;

                    Console.WriteLine("Invalid Seat Number.");
                }

                // Price
                decimal price;
                while (true)
                {
                    Console.Write("Enter Price: ");
                    if (decimal.TryParse(Console.ReadLine(), out price) && price > 0)
                        break;

                    Console.WriteLine("Invalid Price.");
                }

                Ticket ticket = new Ticket(
                    movieName,
                    ticketType,
                    new Seat(row, chair),
                    price,
                    0m);

                AddTicket(ticket);

                Console.WriteLine("-> Ticket Added Successfully :)");
            }
        }

        public void PrintAllTickets()
        {
            Console.Clear();
            Console.WriteLine("========== All Tickets ==========");

            foreach (var ticket in _tickets)
            {
                ticket.PrintTicket();
            }
        }
    }
}