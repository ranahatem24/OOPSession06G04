using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPSession06G04.PartialClasses
{
    internal partial class Employee
    {
        public void DisplayInfo()
        {
            Console.WriteLine($"Employee:{Name}:Salary:{Salary}:Department:{Department}");
        }
    }
}
