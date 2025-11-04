using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day_2
{
   
    internal class Person
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public int Age { get; set; }

        //Constructor
        public Person()
        {
            Console.WriteLine("Oggetto Person creato con successo!");
        }
        public string GetFirstName()
        {
            return FirstName;
        }

        public string GetLastName()
        {
            return LastName;
        }

        public int GetAge()
        {
            return Age;
        }

        public string GetDetails()
        {
            return $"Name: {FirstName}, Last Name: {LastName}, Age: {Age}";
        }
    }
}
