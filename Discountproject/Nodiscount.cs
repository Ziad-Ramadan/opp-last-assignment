using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Discountproject
{
    public class Nodiscount : Discount
    {
        public Nodiscount() { name = "no discount"; }
        public override decimal calculatediscount(decimal price, decimal quantity)
        {
            return 0;
        }
    }
}
