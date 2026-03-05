using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPSession06G04.Abstraction.Example_01
{
    internal abstract class Shape
    {
        public string Color { get; set; } = "Color";
        public void Display()
        {
            Console.WriteLine($"Color:{Color}");
        }
        public abstract double Area();
        public abstract double Primeter();
    }
}
