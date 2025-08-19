using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _3d_point_project
{
    internal class Point3d : IComparable<Point3d> , ICloneable
    {
        #region part one
        private int x;
        private int y;
        private int z;
        public int X
        {
            get { return x; }
            set { x = value; }
        }
        public int Y
        {
            get { return y; }
            set { y = value; }
        }
        public int Z
        {
            get { return z; }
            set { z = value; }
        }
        public Point3d(int _x, int _y, int _z)
        {
            X = _x;
            Y = _y;
            Z = _z;
        }
        public Point3d()
        {
            x = y = z = 0;
        }
        public Point3d(Point3d point)
        {
            X = point.X;
            Y = point.Y;
            Z = point.Z;
        }
        public Point3d(int _x, int _y) : this(_x, _y, 0) { }
        public Point3d(int _x) : this(_x, 0, 0) { }
        #endregion
        #region part two
        public override string ToString()
        {
            return $"Point Coordinates: ({X}, {Y}, {Z})";
        }
        #endregion
        #region part three 
        public static Point3d newpoint3d()
        {
            int x = Readint("X= ");
            int y = Readint("Y= ");
            int z = Readint("Z= ");

            return new Point3d(x, y, z);
        }
        private static int Readint(string s)
        {
            while (true)
            {
                Console.Write(s);
                string input = Console.ReadLine();
                if (int.TryParse(input, out int value)) return value;
                try
                {
                    return int.Parse(input);
                }
                catch
                {
                    try
                    {
                        return Convert.ToInt32(input);
                    }
                    catch
                    {
                        Console.WriteLine("can't take this input");
                    }
                }
            }
        }
            #endregion
            #region part four
            // it will never work bec matching operator needs to "!=" to also be defined to handle the cases to the two points cases
            public static bool operator ==(Point3d pointone, Point3d pointtwo)
            {
                return pointone.x == pointtwo.x && pointone.y == pointtwo.y && pointone.z == pointtwo.z;
            }
            public static bool operator !=(Point3d pointone, Point3d pointtwo)
            {
                return pointone.x != pointtwo.x || pointone.y != pointtwo.y || pointone.z != pointtwo.z;
            }
        #endregion
        #region part five
            public int CompareTo(Point3d other)
            {
                if (X != other.X) return X.CompareTo(other.X);
                if (Y != other.Y) return Y.CompareTo(other.Y);
                return Z.CompareTo(other.Z);
            }
            public static void printarray(Point3d[] pointarray)
            {
                if(pointarray == null) return;
                for ( int i = 0; i < pointarray.Length; i++ )
                    Console.WriteLine(pointarray[i]);
            }
            public static void sortarr(Point3d[] pointarray)
            {
                Array.Sort(pointarray);
            }
        #endregion
        #region part six
        public object Clone()
        {
            return new Point3d(this);
        }
        #endregion
    }
}