using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    public class Flight
    {
        private string[] strings;

        public string flightNumber { get; set; } 
        public string destination { get; set; }
        public string airline { get; set; } 
        public int passengers { get; set; } 
        public int delayMinutes { get; set; } 


        public Flight(string flightNumber, string destination, string airline, int passengers, int delayMinutes)
        {
            this.flightNumber = flightNumber;
            this.destination = destination;
            this.airline = airline;
            this.passengers = passengers;
            this.delayMinutes = delayMinutes;
        }

        public Flight(string[] strings)
        {
            this.strings = strings;
        }

        public override string ToString()
        {
            return $"{flightNumber}-{destination}-{airline}-{passengers}-{delayMinutes}";
        }

        public void AddDelay(int minutes) 
        {
            delayMinutes =+ minutes;
        }




    }
}
