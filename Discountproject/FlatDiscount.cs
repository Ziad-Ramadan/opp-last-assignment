using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Discountproject
{
    public class FlatDiscount : Discount
    {
        private decimal Amount;
        public FlatDiscount(decimal amount)
        {
            this.Amount = amount;
            name = "Flat Discount";
        }
        public override decimal calculatediscount(decimal price, decimal quantity)
        {
            return (price * quantity) - Amount;
        }

    }
}
