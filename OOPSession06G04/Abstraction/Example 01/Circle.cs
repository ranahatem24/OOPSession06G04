using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPSession06G04.Abstraction.Example_01
{
    internal class Circle : Shape
    {
        public Circle(double redius)
        {
            Redius = redius;
        }

        public double Redius { get; set; }
        public override double Area() => Math.PI * Redius * Redius;


        public override double Primeter() => 2 * Math.PI * Redius;
      
    }
}
