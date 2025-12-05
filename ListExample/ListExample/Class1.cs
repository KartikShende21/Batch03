using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ListExample
{
    public class Class1
    {
        static void Main(string[] args)
        {
            Employee obj = new Employee();
            obj.Name = "Rohit";
            obj.Salary = 1000;
            obj.Email = "rp@gmail.com";

            Employee obj1 = new Employee();
            obj1.Name = "Anirudhha";
            obj1.Salary = 10000;
            obj1.Email = "an@gamil.com";

            List<Employee> list = new List<Employee>(); 
            list.Add(obj1);
            list.Add(obj);

            if(list.Count > 0) {
                foreach (var empObj in list)
                {
                    Console.WriteLine(empObj.Name);
                    Console.WriteLine(empObj.Salary);
                    Console.WriteLine(empObj.Email);
                }
            }
            
            Console.WriteLine(list.Count);

        }

    }
}
