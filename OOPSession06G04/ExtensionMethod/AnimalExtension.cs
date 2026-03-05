using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OOPSession06G04.Abstraction.Example_02;

namespace OOPSession06G04.ExtensionMethod
{
    internal static  class AnimalExtension
    {
        public static void GetAnimalType(this Animal animal)
        {
            Console.WriteLine(animal.GetType().Name);
        }
    }
}
