using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace w2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Stack<Wagon> train = new Stack<Wagon>();
            int choice = -1;

            while (choice != 0)
            {
                Console.WriteLine("\n \n ===== TRAIN MANAGEMENT MENU =====");
                Console.WriteLine("1. Add new wagon");
                Console.WriteLine("2. Remove last wagon");
                Console.WriteLine("3. Show all wagons and passengers");
                Console.WriteLine("4. Add passenger to a wagon");
                Console.WriteLine("5. Serve (remove) first passenger from a wagon");
                Console.WriteLine("6. Exit");
                Console.Write("Enter choice: ");
                string input;
                do
                {
                    input = Console.ReadLine();
                    if (!int.TryParse(input, out choice))
                    {
                        Console.WriteLine("Invalid input!");
                    }
                }
                while (!int.TryParse(input, out choice));

                if (choice == 1)
                {
                    Console.Write("Enter wagon number: ");
                    if (!int.TryParse(Console.ReadLine(), out int number))
                    {
                        Console.WriteLine("Invalid number!");
                        continue;
                    }
                    Console.Write("Enter type (passenger/sleeping/luggage): ");
                    string type = Console.ReadLine();
                    Wagon newWagon = new Wagon(number, type);
                    train.Push(newWagon);
                    Console.WriteLine("Wagon " + number + " added to the train.");
                }
                else if (choice == 2)
                {
                    if (train.Count == 0)
                    {
                        Console.WriteLine("No wagons to remove.");
                    }
                    else
                    {
                        Wagon removed = train.Pop();
                        Console.WriteLine("Wagon " + removed.Number + " removed from the train.");
                    }
                }
                else if (choice == 3)
                {
                    if (train.Count == 0)
                    {
                        Console.WriteLine("The train has no wagons.");
                    }
                    else
                    {
                        Console.WriteLine("Current wagons and passengers:");
                        foreach (Wagon w in train)
                        {
                            Console.WriteLine(" - " + w.Info());
                            if (w.Passengers.Count == 0)
                            {
                                Console.WriteLine("No passengers in this wagon.");
                            }
                            else
                            {
                                foreach (Passenger p in w.Passengers)
                                {
                                    Console.WriteLine("    • " + p.Info());
                                }
                            }
                        }
                    }
                }
                else if (choice == 4)
                {
                    if (train.Count == 0)
                    {
                        Console.WriteLine("There are no wagons to add passengers to!");
                        continue;
                    }

                    Console.Write("Enter wagon number: ");
                    if (!int.TryParse(Console.ReadLine(), out int number))
                    {
                        Console.WriteLine("Invalid number!");
                        continue;
                    }

                    bool found = false;
                    foreach (Wagon w in train)
                    {
                        if (w.Number == number)
                        {
                            Console.Write("Enter passenger name: ");
                            string name = Console.ReadLine() ?? "";
                            Console.Write("Enter ticket number: ");
                            string ticket = Console.ReadLine() ?? "";

                            w.Passengers.Enqueue(new Passenger(name, ticket));
                            Console.WriteLine("Passenger " + name + " added to wagon " + number + ".");
                            found = true;
                            break;
                        }
                    }

                    if (!found)
                    {
                        Console.WriteLine("Wagon not found.");
                    }  
                }
                else if (choice == 5)
                {
                    Console.Write("Enter wagon number: ");
                    if (!int.TryParse(Console.ReadLine(), out int number))
                    {
                        Console.WriteLine("Invalid number!");
                        continue;
                    }

                    bool found = false;
                    foreach (Wagon w in train)
                    {
                        if (w.Number == number)
                        {
                            found = true;
                            if (w.Passengers.Count > 0)
                            {
                                Passenger served = w.Passengers.Dequeue();
                                Console.WriteLine("Passenger " + served.Name + " has left wagon " + number + ".");
                            }
                            else
                            {
                                Console.WriteLine("No passengers in this wagon.");
                            }
                            break;
                        }
                    }

                    if (!found)
                        Console.WriteLine("Wagon not found.");
                }
                else if (choice == 6)
                {
                    Console.WriteLine("Exiting program...");
                    break;
                }
                else
                {
                    Console.WriteLine("Invalid option!");
                }
            }
        }
    }
}
