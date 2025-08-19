using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _3d_point_project
{
    class Program
    {
        public static void Main(string[] args) 
        {
            #region part two 
            //Point3d P = new Point3d(10, 10, 10);
            //Console.WriteLine(P.ToString());
            #endregion
            #region part three
            //Console.WriteLine("enter point one");
            //Point3d pointone = Point3d.newpoint3d();
            //Console.WriteLine("enter point two");
            //Point3d pointtwo = Point3d.newpoint3d();
            //Console.WriteLine($"point one ={pointone}");
            //Console.WriteLine($"point two ={pointtwo}");
            #endregion
            #region part four
            //if (pointone == pointtwo)
            //    Console.WriteLine("pointone = pointtwo");
            //else
            //    Console.WriteLine("pointone != pointtwo");
            #endregion
            #region part five
            //int size;
            //do
            //{
            //    Console.WriteLine("enter size");
            //}
            //while (!int.TryParse(Console.ReadLine(), out size));
            //Point3d[] pointsarray = new Point3d[size];
            //for (int i = 0; i < pointsarray.Length; i++)
            //{
            //    Console.WriteLine($"Enter Coordinates of Point{i + 1}");
            //    pointsarray[i] = Point3d.newpoint3d();
            //}
            //Point3d.sortarr(pointsarray);
            //Point3d.printarray(pointsarray);
            #endregion
            #region part six
            Point3d firstone = new Point3d(12, 11, 1);
            Point3d secondone = (Point3d)firstone.Clone();

            Console.WriteLine($"firstone:{firstone}");
            Console.WriteLine($"secondone:{secondone}");
            #endregion
        }
    }
}