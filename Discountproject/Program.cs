using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Discountproject
{
    public class Program
    {
        public static void Main(string[] args)
        {
            User user = Usertypes.GetUser();
            Console.WriteLine($"user type : { user.name }");
            Console.WriteLine("enter the price");
            decimal price = decimal.Parse(Console.ReadLine());
            Console.WriteLine("enter the quantity");
            decimal quantity = int.Parse(Console.ReadLine());
            Discount discount = user.Discount();
            decimal Discountamount = discount.calculatediscount(price, quantity);
            decimal originalprice = price * quantity;
            decimal priceafterdiscount = originalprice - Discountamount;
            Console.WriteLine(price);
            Console.WriteLine(quantity);
            Console.WriteLine(originalprice);
            Console.WriteLine(discount.name);
            Console.WriteLine(priceafterdiscount);
        }
    }
}
