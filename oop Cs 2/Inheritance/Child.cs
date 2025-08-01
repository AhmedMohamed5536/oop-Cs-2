using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oop_Cs_2.Inheritance
{
    internal class Child : Parent
    {
        public int z { get; set; }

        public Child(int x,int y,int z) : base (x:1,y:2)
        {
            this.z = z;
        }

        // override or hide 
        public void Fun01() 
        {
            Console.WriteLine("I am child [overived]");
        }
        public void Fun02()
        {
            Console.WriteLine ($"x:{x} , y:{y} , z :{z}");
        }

        public override string ToString()
        {
            return $"x: {x} , y : {y}"; 
        }

    }
}
