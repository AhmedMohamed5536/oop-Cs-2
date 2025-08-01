using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oop_Cs_2.Binding
{
    internal class FullTimeEmployee
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public string Email { get; set; }

        public string Address { get; set; }

        public double salary { get; set; }


        public void Fun01()
        {
            Console.WriteLine("I am Full Time Employee : ");
        }
        public void Fun02()
        {
            Console.WriteLine($"salary : {salary} ");
        }
    }
}

class program
{
      
}
