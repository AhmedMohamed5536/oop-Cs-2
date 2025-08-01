using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oop_Cs_2
{
    internal class Types
    {

        class Type_A
        {
            public int A { get; set; }

           

            public void Fun01()
            {
                Console.WriteLine("Fun01 from TypeA ");

            }
            public void Fun02()
            {
                Console.WriteLine($"A : {A} ");

            }
        }

        class Type_B : Type_A
        {
            public int B { get; set; }



            public void Fun01()
            {
                Console.WriteLine("Fun01 from TypeB ");

            }
            public  override void Fun02()
            {
                Console.WriteLine($"A : {A} , B:{B} ");

            }

            class Type_C : Type_B
            {
                public int C { get; set; }



                public void Fun01()
                {
                    Console.WriteLine("Fun01 from TypeC ");

                }
                public override void Fun02()
                {
                    Console.WriteLine($"A : {A} , B:{B} , C : {C}");

                }
            }

            class Type_D : Type_C
            {
                public int D { get; set; }



                public void Fun01()
                {
                    Console.WriteLine("Fun01 from TypeD ");

                }
                public override void Fun02()
                {
                    Console.WriteLine($"A : {A} , B:{B} , C : {C} , D :{D}");

                }
            }

        }

    }
}
