using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace hirachical
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Create an object of the Dog class
            dog dog = new dog();
            Console.WriteLine("Dog class functionality:");
            dog.Eat(); // Access base class method
            dog.Sleep(); // Access base class method
            dog.Bark(); // Access derived class method

            Console.WriteLine();

            // Create an object of the Cat class
            cat cat = new cat();
            Console.WriteLine("Cat class functionality:");
            cat.Eat(); // Access base class method
            cat.Sleep(); // Access base class method
            cat.Meow(); // Access derived class method

            animal animalobj = new animal();

            animalobj.Sleep();
            //animalobj.bark();//it does not contain in animal


            //B obj = new A();//casting error
            A obj1 = new B();
            A obj2 = new C();
            

        }
    }
}
    

