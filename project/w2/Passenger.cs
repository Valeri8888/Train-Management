using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace w2
{
    class Passenger
    {
        public string Name;
        public string Ticket;

        public Passenger(string name, string ticket)
        {
            Name = name ?? "";
            Ticket = ticket ?? "";
        }

        public string Info()
        {
            return Name + " (Ticket: " + Ticket + ")";
        }
    }
}
