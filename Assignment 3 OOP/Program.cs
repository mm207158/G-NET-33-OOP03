namespace Assignment_3_OOP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Part1

            #region Q1
            /*
             * A- Composition
             * B- Association
             * C- Inheritance
             * D- Aggregation
             * E- Dependency
            */
            #endregion

            #region Q2
            /*
             * A)
             * Yes, a child class in a different assembly can access the protected field through inheritance.
             * However, an object instance from outside cannot access the protected field directly.
             * 
             * B) 
             * protected internal: Accessible anywhere in the same assembly (like internal) OR in derived classes in other assemblies (like protected).
             * private protected: Accessible in the containing class OR derived classes in the same assembly only.
             * 
             * C) 
             * Sealed Class : A sealed class is a class that cannot be inherited. It stops the inheritance chain completely.
             * Sealed Method : A method can be sealed inside a derived class to prevent further overriding down the chain.
             * 
             * D)
             * Yes, Because sealed only prevents inheritance, not object creation.
            */
            #endregion

            #endregion

            #region Part2
            Cinema cinema = new Cinema("Cinema1");
            cinema.OpenCinema();
            StandardTicket ticket1 = new StandardTicket("Inception", 120, "A-5");
            cinema.AddTicket(ticket1);
            VIPTicket ticket2 = new VIPTicket("Avengers", 200, true);
            cinema.AddTicket(ticket2);
            IMAXTicket ticket3 = new IMAXTicket("Dune", 180, false);
            cinema.AddTicket(ticket3);

            cinema.PrintAllTickets();

            Console.WriteLine("\n========== Statistics ==========");
            Console.WriteLine(Ticket.GetTotalTickets());

            cinema.CloseCinema();
            #endregion
        }
    }
}
