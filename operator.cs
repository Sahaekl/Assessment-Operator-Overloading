using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp26
{
    internal class Program
    {
        class Point
        {
            public int X { get; set; }
            public int Y { get; set; }

        
            public static Point operator +(Point A, Point B)
            {
                return new Point
                {
                    X = A.X + B.X,
                    Y = A.Y + B.Y
                };
            }

            public static bool operator >(Point A, Point B)
            {
                return (A.X * A.X + A.Y * A.Y) >
                       (B.X * B.X + B.Y * B.Y);
            }

           
            public static bool operator <(Point A, Point B)
            {
                return (A.X * A.X + A.Y * A.Y) <
                       (B.X * B.X + B.Y * B.Y);
            }

           
            public static bool operator <=(Point A, Point B)
            {
                return (A.X * A.X + A.Y * A.Y) <=
                       (B.X * B.X + B.Y * B.Y);
            }

            public static bool operator >=(Point A, Point B)
            {
                return (A.X * A.X + A.Y * A.Y) >=
                       (B.X * B.X + B.Y * B.Y);
            }
        }


        static void Main(string[] args)
        {
            Point A = new Point
            {
                X = 3,
                Y = 4
            };

            Point B = new Point
            {
                X = 1,
                Y = 2
            };

            Point C = A + B;

            Console.WriteLine($"A + B = ({C.X}, {C.Y})");

            Console.WriteLine($"A > B  : {A > B}");
            Console.WriteLine($"A <= B : {A <= B}");
        }
    }
}
