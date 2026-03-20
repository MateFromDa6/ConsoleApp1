using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    public class FileManagger
    {
        public static List<Flight> Manager(string fileName) 
        {
            List<Flight> list = new List<Flight>();
            try
            {
                foreach (var line in File.ReadAllLines(fileName, Encoding.UTF8).Skip(1) ) 
                {
                    list.Add(new Flight(line.Split(";")));
                }
            }
            catch (Exception e)
            {

                Console.WriteLine(e.Message);
            }

            return list;
        }
    }
}
