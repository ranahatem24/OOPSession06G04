using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPSession06G04.ExtensionMethod
{
    internal static class PrintableExtension
    {
        public static void GetInfo(this IPrintable printable, string Text)
        {
            Console.WriteLine(printable.GetType().Name);
            printable.Print(Text);
        }
    }
}
