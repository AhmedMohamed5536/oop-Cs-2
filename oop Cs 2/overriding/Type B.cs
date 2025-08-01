using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oop_Cs_2.overriding
{
    internal class Type_B : Type_A
    {
        public int B { get; set; }

        // override or hide
        // apply override
        // 1. Apply override using 'new' Keyword
        // 2. Apply override using 'override' Keyword

        // static Binding
        // complier will Bind functions call Based on Reference Type  Not The object Type 
        // At compilation
        public new void Fun01()    // using override keyword
        {
            Console.WriteLine("Fun01 from Type_B");

        }

        // Must be not private and virtual


        //public new void Fun02()    // using override keyword 
        //{
        //    Console.WriteLine($"A : {A} , B : {B}");
        //}

        ///// Dynamic Binding
        ///   Clr will Bind the function call Based on object Type not the reference type
        ///   Rutitme 

        //public override void Fun02()
        //{
        //    Console.WriteLine($"A : {A} , B : {B}");

        //}




    }
}
