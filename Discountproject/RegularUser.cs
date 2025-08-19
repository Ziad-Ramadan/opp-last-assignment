using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Discountproject
{
    public class RegularUser : User
    {
        public RegularUser() 
        {
            name = "RegularUser";
        }
        public override Discount Discount()
        {
            return new PercentageDiscount(5);
        }
    }
}
