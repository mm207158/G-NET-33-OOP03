using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_3_OOP
{
    internal class Ticket
    {
        private static int ticketCounter = 0;
        public int TicketId { get; }
        public string MovieName { get; set; }
        private decimal price;
        public decimal Price
        {
            get { return price; }
            set{ if (value > 0) { price = value; }}
        }
        public decimal PriceAfterTax { get { return Price * 1.14m; } }
        public Ticket(string movieName, decimal price)
        {
            ticketCounter++;
            TicketId = ticketCounter;
            MovieName = movieName;
            Price = price;
        }
        public override string ToString()
        {
            return $"Ticket #{TicketId} | {MovieName} | Price: {Price} EGP | After Tax: {PriceAfterTax} EGP";
        }
        public static string GetTotalTickets()
        {
            return $"Total Tickets Created: {ticketCounter}" ;
        }

    }
}
