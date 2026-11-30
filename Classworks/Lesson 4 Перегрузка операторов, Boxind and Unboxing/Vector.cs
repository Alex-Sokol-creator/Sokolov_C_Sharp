using System;
using System.Collections.Generic;
using System.Text;

namespace Lesson_4_Перегрузка_операторов__Boxind_and_Unboxing
{
    internal class Vector
    {
        public double X { get; set; }
        public double Y { get; set; }

        public Vector() { }
        public Vector(double x, double y)
        {
            X = x;
            Y = y;
        }

        public void PrintVector()
        {
            Console.WriteLine($"{X}, {Y}");
        }

        // Operators
        public static Vector operator-(Vector v)
        {
            return new Vector() { X = -v.X, Y = -v.Y };
        }
        public static Vector operator+(Vector left, Vector right)
        {
            return new Vector() 
            {
                X = left.X + right.X,
                Y = left.Y + right.Y
            };
        }

        public static Vector operator*(Vector v, double scalar)
        {
            return new Vector()
            {
                X = v.X * scalar,
                Y = v.Y * scalar
            };
        }
        public static Vector operator*(double scalar, Vector v)
        {
            return new Vector()
            {
                X = v.X * scalar,
                Y = v.Y * scalar
            };
        }
        //public static Vector operator *(double scalar, Vector v)
        //{
        //    return v * scalar;
        //}

        public static bool operator ==(Vector left,  Vector right)
        {
            return (left.X == right.X && left.Y == right.Y);
        }
        public static bool operator !=(Vector left,  Vector right)
        {
            return (left.X != right.X || left.Y != right.Y);
        }

        public static explicit operator double(Vector v)
        {
            return Math.Sqrt(v.X * v.X + v.Y * v.Y);
        }

        public static implicit operator Vector(double value)
        {
            return new Vector { X = value, Y = value };
        }

        public override string ToString()
        {
            return $"({X}, {Y})";
        }
    }
}
