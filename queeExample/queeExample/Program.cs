using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace queeExample
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Queue<string> queue = new Queue<string>();
            queue.Enqueue("A");
            queue.Enqueue("B");
            queue.Enqueue("C");
            queue.Enqueue("D");
            queue.Enqueue("E");
            queue.Enqueue("F");

            Console.WriteLine(queue.Count);
            queue.Peek();
            Console.ReadLine();



            foreach (var item in queue)
            {
                Console.WriteLine("quee Element" + item);
            }
            Console.ReadLine();
        }
    }
}
