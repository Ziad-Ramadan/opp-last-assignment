using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Discountproject
{
    public class PercentageDiscount : Discount
    {
        private decimal Percentage;
        public PercentageDiscount(decimal Percentage)
        {
            this.Percentage = Percentage;
            name = "percentage discount";
        }
        public override decimal calculatediscount(decimal price, decimal quantity)
        {
            return(price * quantity)*(Percentage/100);
        }
    }
}
