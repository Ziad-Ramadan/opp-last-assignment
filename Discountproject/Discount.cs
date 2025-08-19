using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Discountproject
{
    public abstract class Discount
    {
        public string name { get; set; }
        public abstract decimal calculatediscount(decimal price, decimal quantity);
    }
}
