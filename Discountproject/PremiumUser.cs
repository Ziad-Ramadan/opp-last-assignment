using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Discountproject
{
    public class PremiumUser : User
    {
        public PremiumUser() { name = "Premium User"; }
        public override Discount Discount()
        {
            return new FlatDiscount(100);
        }
    }
}
