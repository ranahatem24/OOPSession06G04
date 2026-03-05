using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPSession06G04.Abstraction.Example_01
{
    internal class Rectangle : Shape
    {
        public Rectangle(double width, double height)
        {
            Width = width;
            Height = height;
        }

        public double Width { get; set; }
        public double Height { get; set; }
        public override double Area() => Width * Height;


        public override double Primeter() => 2 * (Width + Height);
       
    }
}
