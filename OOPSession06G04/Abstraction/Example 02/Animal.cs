using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPSession06G04.Abstraction.Example_02
{
    internal abstract class Animal
    {
        public Animal(string name, int age)
        {
            Name = name;
            Age = age;
        }

        public string Name { get; set; }
        public int Age { get; set; }
        public abstract string MakeSound();
        public virtual string Move() => "Moving ...";
        public string GetInfo() => $"{Name}Is {Age} Years Old";
    }
}

