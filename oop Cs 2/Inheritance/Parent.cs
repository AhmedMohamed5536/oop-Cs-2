using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oop_Cs_2.Inheritance
{
    internal class Parent
    {
        public int x { get; set; }
        public int y { get; set; }

        public void Fun1()
        {
            Console.WriteLine(" I am parent [Base]");
        }

        public void Fun02()
        {
            Console.WriteLine($"X:{x} , B:{y}");
        }

        public Parent(int x,int y)
        {
            this.x = x;
            this.y = y;
        }
        public override string ToString()
        {
            return $"x:{x}, Y:{y}";
        }
    }
}
