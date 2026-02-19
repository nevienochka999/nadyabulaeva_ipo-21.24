using System;

namespace MyLibrary
{
    public class AdvancedMath
    {
        public double Add(double x, double y)
        {
            return x + y;
        }

        public double Subtract(double x, double y)
        {
            return x - y;
        }

        public double Multiply(double x, double y)
        {
            return x * y;
        }

        public double Divide(double x, double y)
        {
            if (y == 0)
                throw new Exception("Деление на ноль невозможно!");

            return x / y;
        }

        public double Power(double x, double y)
        {
            return Math.Pow(x, y);
        }

        public double Modulus(double x, double y)
        {
            if (y == 0)
                throw new Exception("Деление на ноль невозможно!");

            return x % y;
        }
    }
}