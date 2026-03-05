using System.Net.Http.Headers;
using Common;
using OOPSession06G04.Abstraction.Example_01;
using OOPSession06G04.Abstraction.Example_02;
using OOPSession06G04.ExtensionMethod;
using OOPSession06G04.PartialClasses;

namespace OOPSession06G04
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Abstraction
            #region Example 01
            #region Part 01
            //// Shape shape = new Shape();Invalid
            //Circle circle = new Circle(5);
            //circle.Color = "Red";
            //Console.WriteLine(circle.Area());
            //Console.WriteLine(circle.Primeter());

            //Rectangle rectangle = new Rectangle(10, 15);
            //rectangle.Color = "Red";
            //Console.WriteLine(rectangle.Area());
            //Console.WriteLine(rectangle.Primeter()); 
            #endregion
            #region Part 02
            //Shape[] Shapes =
            //{
            //    new Circle(5),
            //    new Rectangle(4,3),
            //    new Circle(5)
            //};
            //double TotalArea = 0;
            //foreach(Shape shape in Shapes)
            //{
            //    Console.WriteLine($"{shape.GetType().Name}::{shape.Area()}");
            //    TotalArea += shape.Area();
            //}
            //Console.WriteLine($"Total Area:{TotalArea}");
            #endregion
            #endregion
            #region Example 02
            //Dog animal01 = new Dog("Dog01", 3);
            //Cat animal02 = new Cat("Cat01", 4);
            //DefineAnimal(animal01);
            //DefineAnimal(animal02);
            #endregion
            #endregion
            #region Partial Class
            //Employee employee = new Employee(1, "Rana", "Cs", 4000);
            //Console.WriteLine(employee.Id);
            //Console.WriteLine(employee.Salary);
            //Console.WriteLine(employee.Department);
            //Console.WriteLine(employee.Name);
            //employee.DisplayInfo();
            #endregion
            #region PartialMethod
            // Order order = new Order(10, 1000, "Laptop");


            #endregion
            #region Extension Method
            //int Number = 100;
            //IntHelper.IsEven(Number);
            //Number.IsEven();
            //Product product = new Product("LapTop", 20000M);
            //decimal PriceAfterDiscount = product.ApplyDiscount(20);
            //Console.WriteLine($"Price After Discount:={PriceAfterDiscount}");
            //Console.WriteLine($"Price After Tax:{product.ApplyDiscount(14)}");
            //-------------------------
            //Cat cat = new Cat("Cat01", 1);
            //cat.GetAnimalType();
            //Dog dog = new Dog("Dog01", 2);
            //dog.GetAnimalType();
            //Documentation documentation = new Documentation();
            //documentation.GetInfo("Hello");
            //Invoice invoice = new Invoice();
            //invoice.GetInfo("Hello");
            #endregion

            
        }
        public static void DefineAnimal(Animal animal)
        {
            Console.WriteLine($"{animal.GetType().Name}");
            Console.WriteLine($"Name:{animal.Name}");
            Console.WriteLine($"Age:{animal.Age}");
            Console.WriteLine($"Sound:{animal.MakeSound()}");
            Console.WriteLine($"Move:{animal.Move()}");
            Console.WriteLine($"Information:{animal.GetInfo()}");
        }
    }
}
