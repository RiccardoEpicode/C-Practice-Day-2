using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day_2
{
    internal class Program
    {
        
        static void Main(string[] args)
        {
            Person person = new Person();

            person.FirstName = "Riccardo";
            person.LastName = "Reali";
            person.Age = 34;

            Console.WriteLine(person.GetFirstName());
            Console.WriteLine(person.GetLastName());
            Console.WriteLine(person.GetAge());
            Console.Write(person.GetDetails());
            Console.ReadKey();  
        }
    }
}
