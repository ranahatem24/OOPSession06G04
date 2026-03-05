using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Common;

namespace OOPSession06G04.ExtensionMethod
{
    internal static class ProductExtensions
    {
        public static decimal ApplyDiscount(this Product product,decimal Prec)
        {
            return product.Price * (1 - Prec / 100);

        }
        public static decimal ApplyTax(this Product product,decimal Prec)
        {
            return product.Price * (1 + Prec / 100);
        }
    }
}
