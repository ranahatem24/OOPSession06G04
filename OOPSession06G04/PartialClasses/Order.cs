using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPSession06G04.PartialClasses
{
    internal partial class Order
    {
        public Order(int id, decimal amount, string product)
        {
            Id = id;
            Amount = amount;
            Product = product;
            OnOrderCreated();
        }

        public int Id { get; set; }
        public decimal Amount { get; set; }
        public string Product { get; set; }
      public partial  int OnOrderCreated();
    }
}
