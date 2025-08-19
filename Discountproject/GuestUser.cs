using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Discountproject
{
    public class GuestUser : User
    {
        public GuestUser() { name = "Guest User"; }
        public override Discount Discount()
        {
            return new Nodiscount();
        }
    }
}
