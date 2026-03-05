using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPSession06G04.Abstraction.Example_02
{
    internal class Dog:Animal
    {
        public Dog(string _Name, int _Age) : base(_Name, _Age)
        {

        }

        public override string MakeSound() => "Woof";
        public override string Move() => "Running On 4 Legs";
       
      
    }
}
