using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CinemaApp.TicketsItems
{
    public class Ticket
    {
        //Field
        private string? _movieName;
        private TicketType _ticketType;
        private Seat _seat;
        private decimal _price;
        private decimal _discountAmount;
        //static Field 
        public static int ticketCounter = 0;

        //proberity
        public int TicketId { get; }
        public string? MovieName
        {
            get { return _movieName; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    _movieName = value;
            }
        }
        public TicketType TicketType { get; set; }
        public Seat Seat { get; set; }
        public decimal Price
        {
            get { return _price; }
            set
            {
                if (value > 0)
                    _price = value;
            }
        }
        public decimal DiscountAmount
        {
            get { return _discountAmount; }
            set
            {
                if (value >= 0 && value <= Price)
                    _discountAmount = value;
            }
        }

        //Constructors
        public Ticket(string? movieName, TicketType ticketType, Seat seat, decimal price, decimal discountAmount)
        {
            MovieName = movieName;
            TicketType = ticketType;
            Seat = seat;
            Price = price;
            DiscountAmount = discountAmount;

            ticketCounter++;
            TicketId = ticketCounter;
        }

        public Ticket(string movieName) : this(movieName, TicketType.Standard, new Seat('A', 1), 50, 0)
        {
            ticketCounter++;
            TicketId = ticketCounter;
        }

        //Methods
        public decimal CalcTotal(decimal taxPercent)
        {
            decimal taxAmount = Price * (taxPercent / 100);
            decimal total = Price + taxAmount;

            return total;
        }
        private bool IsDiscountAvailable(decimal discountAmount)
        {
            if (DiscountAmount > 0 && DiscountAmount <= Price)
            {
                return true;
            }
            return false;
        }
        public void ApplyDiscount(ref decimal discountAmount)
        {
            if (IsDiscountAvailable(discountAmount))
            {
                Price -= discountAmount;
                discountAmount = 0;
            }
        }
        public void PrintTicket()
        {
            Console.WriteLine($"Ticket #{TicketId,-3} | {MovieName,-15} | {TicketType,-12} | Seat: {Seat,-4} | Price: {Price,-7} EGP | After Tax: {PriceAfterTax,-7} EGP");
            Console.WriteLine(new string('-', 100));
        }

        //Instead Of This (Computed Proberity)
        //public decimal PriceAfterTax
        //{
        //    get { return Price + (Price * 0.14m); }
        //}

        //We Can Use this (Computed proberity + Expretion Bodied)
        public decimal PriceAfterTax => Price + (Price * 0.14m);

        public static int GetTotalTicketsSold()
        {
            return ticketCounter;
        }
    }
}
