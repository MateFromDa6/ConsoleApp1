using System.Globalization;
using System.Net.Security;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
           List<Flight> list = FileManagger.Manager("flights.txt");
            foreach (Flight flight in list) 
            {
                Console.WriteLine(flight);
            }
            Console.WriteLine("---------------------");
            Console.WriteLine(list.Count);
            Console.WriteLine("--------------------------------");
            foreach (Flight flight in list) 
            {
                if (flight.airline == "Ryanair") 
                {
                    Console.WriteLine(flight);
                }
            }
            Console.WriteLine("--------------------------------");
            foreach (Flight flight in list) 
            {
                if (flight.delayMinutes > 0) 
                {
                    Console.WriteLine(flight);
                } 
            }
            Console.WriteLine("--------------------------------");
            Flight legtobbutas = list.First();
            foreach (Flight flight in list) 
            {
                if (flight.passengers > legtobbutas.passengers) 
                {
                    legtobbutas = flight;
                }
            }
            Console.WriteLine(legtobbutas);
            Console.WriteLine("--------------------------------");
            Flight legkissebKeses = list.First();
            foreach (Flight flight in list) 
            {
                if(flight.delayMinutes < legkissebKeses.delayMinutes)
                    legkissebKeses = flight;
            }
            Console.WriteLine(legkissebKeses);
            Console.WriteLine("--------------------------------");
            legtobbutas.AddDelay(50);
            Random rnd = new Random();
            int inde = rnd.Next(0, list.Count);
            Console.WriteLine(list[inde]);
            Console.WriteLine("--------------------------------");
            //List<Flight> uticel = new List<Flight>();
            //Flight test = list[0];
            //for (int i = 0; i < list.Count; i++) 
            //{
                //if (uticel[i].destination == test.destination)
                //{
                 //   test = list[i];
                //}
                //else 
                //{
                //    uticel.Add(list[i]);
                //}
            //}
            
            Console.WriteLine("--------------------------------");
            int sum = 0;
            foreach (Flight f in list) 
            {
                sum += f.passengers;    
            }
            Console.WriteLine(sum/list.Count);
            Console.WriteLine("--------------------------------");
            Flight legnagyobbKeses = list.First();
            foreach (Flight flight in list)
            {
                if (flight.delayMinutes > legnagyobbKeses.delayMinutes)
                    legnagyobbKeses = flight;
            }
            Console.WriteLine(legnagyobbKeses);
            Console.WriteLine("--------------------------------");
            //list.Sort();
            Console.WriteLine("--------------------------------");
            list.Add(new Flight("AC1592", "ChiTown", "AirCanada", 666, 0));
            foreach (Flight flight in list)
            {
                Console.WriteLine(flight);
            }
            Console.WriteLine("--------------------------------");
            int osszkeses = 0;
            foreach (Flight f in list) 
            {
                osszkeses += f.delayMinutes;
            }
            Console.WriteLine( osszkeses);
            
        }
    }
    
}
