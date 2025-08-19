using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Discountproject
{
    public class BuyOneGetOneDiscount : Discount
    {
        public BuyOneGetOneDiscount() 
        {
            name = "Buy One Get One Discount";
        }


        public override decimal calculatediscount(decimal price, decimal quantity)
        {
            return (price * quantity) / 2;
        }
    }
}
