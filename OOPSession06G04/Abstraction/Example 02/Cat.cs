using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPSession06G04.Abstraction.Example_02
{
    internal class Cat:Animal
    {
        public Cat (string _Name, int _Age):base(_Name, _Age)
        {

        }

        public override string MakeSound() => "Meow";
        public override string Move() => "Walking";
      
       
    }
}
