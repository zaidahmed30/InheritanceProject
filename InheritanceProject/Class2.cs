using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


// When the instance of child class is created the child class constructor will implicitely
// call the parent class constructor.

namespace InheritanceProject
{
    public class Class2 : Class1
    {
        public Class2(int a) : base(a)
        {
            Console.WriteLine("Class 2 constructor is called.");
        }
        public void Test3()
        {
            Console.WriteLine("Method 3");
        }
        static void Main()
        {
            //Class2 c = new Class2();
            //c.Test1();
            //c.Test2();
            //c.Test3();

            //Class1 p; //p is the variable of Class1
            //Class2 c = new Class2(); //c is the instance of Class2
            //p = c; //p is reference of parent class created by using child class instance
            //p.Test1();
            //p.Test2();

            //Object obj = new Object(); //This is the root class in our system namespace
            //Console.WriteLine(obj.GetType());
            //Class1 c1 = new Class1();
            //Console.WriteLine(c1.GetType());
            //Class2 c2 = new Class2();
            //Console.WriteLine(c2.GetType());

            Class2 c = new Class2(50);

        }
    }
}
