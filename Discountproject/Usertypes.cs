using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Discountproject
{
    public class Usertypes
    {
        public static User GetUser()
        {
            Console.WriteLine("select the type");
            Console.WriteLine("1-regular");
            Console.WriteLine("2-permuim");
            Console.WriteLine("3-guest");
            string type = Console.ReadLine();
            switch (type)
            {
                case "1":
                    return new RegularUser();
                case "2":
                    return new PremiumUser();
                case "3":
                    return new GuestUser();
                default:
                    Console.WriteLine("invaild type");
                    return new GuestUser();
            }
        }
    }
}
