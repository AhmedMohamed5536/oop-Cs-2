using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oop_Cs_2.overriding
{
    internal class Type_A
    {
        public int A { get; set; }

        public void Fun01()
        {
            Console.WriteLine(" Fun01 from Type A");
        }
        public void Fun02()
        {
            Console.WriteLine($"A : {A}");
        }
    }
}
