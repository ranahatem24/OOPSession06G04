using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPSession06G04.ExtensionMethod
{
    internal class Invoice : IPrintable
    {
        public void Print(string Text)
        {
            Console.WriteLine($"Print Invoice:{Text}");
        }

        public void GetInfo(string Text)
        {
            Console.WriteLine("Invoice Class");
            Print(Text);
        }
    }
}
