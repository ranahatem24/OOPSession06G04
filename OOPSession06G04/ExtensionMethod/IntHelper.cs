using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPSession06G04.ExtensionMethod
{
    internal static class IntHelper
    {
        //Extension Method
        //Call As Static  Method
        //Call As Object Member Method
        public static bool IsEven( this int Number) => Number % 2 == 0;
        public static  bool IsOdd(int Number) => Number % 2 != 0;
    }
}
