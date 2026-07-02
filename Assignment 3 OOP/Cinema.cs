using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_3_OOP
{

    internal class Projector
    {
        public void StartProjector()
        {
            Console.WriteLine("Projector started.");
        }
        public void StopProjector()
        {
            Console.WriteLine("\nProjector stopped.");
        }
    }

    internal class Cinema
    {
        public string CinemaName { get; set; }
        private Projector Projector = new Projector();
        private Ticket[] Tickets = new Ticket[20];

        public Cinema(string cinemaName)
        {
            CinemaName = cinemaName;
        }

        public void AddTicket(Ticket ticket) { 
            for (int i = 0; i < Tickets.Length; i++)
            {
                if (Tickets[i] == null)
                {
                    Tickets[i] = ticket;
                    return;
                }
            }
        }

        public void PrintAllTickets()
        {
            Console.WriteLine("\n========== All Tickets ==========");
            foreach (var ticket in Tickets)
            {
                if (ticket != null)
                {
                    Console.WriteLine(ticket.ToString());
                }
            }
        }

        public void OpenCinema()
        {
            Console.WriteLine("========== Cinema Opened ==========");
            Projector.StartProjector();
        }
        public void CloseCinema()
        {
            Projector.StopProjector();
            Console.WriteLine("========== Cinema Closed ==========");
        }
    }
}
