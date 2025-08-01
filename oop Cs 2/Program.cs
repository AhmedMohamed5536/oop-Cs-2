using oop_Cs_2.Inheritance;
using oop_Cs_2.overriding;

namespace oop_Cs_2
{
    class order
    {
         public Item[] items { get; set; }
    }
    class Item
    {
         
    }
    class Room
    {
         public Wall wall { get; set; }

        public Chair []? chair { get; set; }
    }
    class Chair
    {

    }
    class Wall
    { 
    
    }

    internal class Program
    {
        static int Sum(int x, int y, int z)
        {
            return x + y + z;
        }
        static int Sum(int x, int y)
        {
            return x + y;
        }

        static double Sum( double x, double y)
        {
            return x + y;
        }
        static void Main(string[] args)
        {
            #region class Vs Struct
            // class Vs Struct
            #endregion

            #region Inheritance

            //// 2. Inheritance : 
            //// x----> y
            //// DRY 

            //Parent parent = new Parent(1, 2);
            ////Console.WriteLine(parent);


            ////parent.Fun1();
            ////parent.Fun02();

            //Child child = new Child(x: 1, y: 2, z: 3);

            //child.Fun1();
            //child.Fun02();

            #endregion

            #region Relationshipe Between classes

            // Relationshipe Between classes



            // 1. Inheritance  :  is a Relationship { fullTimeEmployee is a Employee  -- Dog is a Animal  }
            // 2. Aggregation  :  has a Relationship [ order has item ]

            // 2.1 Compositation : order has a item , Room has a wall
            // 2.2  Association  : 

            #endregion


            #region Polymorphism

            // 3. Polymorphism

            // 3.1. polymorphism Methods (functions) overloading
            // There are more than one function ( in the same scope [class - struct]) these have the same Name but with different signature 
            // ( count - type - order ) parameters

            // 3.2. polymorphism Methods (functions) overriding



            // console.writline()


            //Sum(x: 1, y: 2);
            //Sum(x: 1.3, y: 2.3);

            // sum (1.3, 3.4);

            #endregion

            #region Polymorphism Methods (functions) overriding

            // 3.2. Polymorphism Methods (functions) overriding
            // There are more than one functions [ in different class ] these have the same name and
            // the same signature but with behaviour

            Type_B type_B = new Type_B() { A = 12, B = 13 };

            // type_B.A = 12;
            // type_B.B = 13;

            Console.WriteLine(type_B.A);
            Console.WriteLine(type_B.B);

            type_B.Fun01();
            type_B.Fun02();

            #endregion

            #region What is Binding ?

            // Binding 
            // What is Binding ?

            // REferenceFromParent --> objectChild

            Type_A Ref;

            Ref = new Type_A();
            //Ref = new Type_B();

            //  child is a parent 
            // Type_B is a Type_A

            // Ref = new Type_B();

            Ref.A = 12;
            // Ref.B = 13;

            Ref.Fun01();  //static Binding Methods
            Ref.Fun02();

            #endregion

            #region Not Biniding


            // Binding 
            // Refparent --> objchild

            // Type_A Ref = new Type_A();
            Ref = new Type_B();     // Binding

            //Type_B Ref = new Type_B();
            Ref = new Type_A();

            // child is a parent

            // Animal --> Dog : Dog is a animal
            // Dog --> (Dog) Animal : Animal is a Dog

            //Type_A Ref = new Type_A();
            Ref = new Type_B();

            Type_B type_b = (Type_B)Ref;     // Not Binding 



            #endregion


            // What U Need Binding ??

            // FullTimeEmployee  :  Id , Name, Address , Email , Salary

            //Type_A type_A;

            //type_A = new Type_A();
            //type_B = new Type_B();
            //type_C = new Type_C();
            //type_D = new Type_D();



        }
    }
}
