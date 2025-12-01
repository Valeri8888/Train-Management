using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace w1
{
    public class Wagon
    {
        public int Number;
        public string Type;
        public Queue<Passenger> Passengers; 

        public Wagon(int number, string type)
        {
            Number = number;
            Type = type ?? "";
            Passengers = new Queue<Passenger>(); 
        }

        public string Info()
        {
            return "Wagon No" + Number + " (" + Type + ") - " + Passengers.Count + " passengers";
        }
    }
}
