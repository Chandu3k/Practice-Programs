using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter your name:");
            String name = Console.ReadLine();
            Console.WriteLine("Enter your Age:");
            int age = int.Parse(Console.ReadLine());

            Console.WriteLine("Hello " + name + "," + "you will be " +(age+1) + " next year");

        }
    }
}
