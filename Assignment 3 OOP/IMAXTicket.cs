using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_3_OOP
{
    internal class IMAXTicket:Ticket
    {
        public bool Is3D { get; set; }
        public IMAXTicket(string movieName, decimal price, bool is3D) : base(movieName, price)
        {
            Is3D = is3D;
            if (Is3D)
            {
                Price += 30m;
            }
        }
        public override string ToString()
        {
            return $"{base.ToString()} | IMAX 3D: {(Is3D ? "Yes" : "No")}";
        }

    }
}
