using System;

namespace Fraction_Calculator
{
    internal class Fraction
    {
        public int Numerator { get; }
        public int Denominator { get; }

        // Constructor for integer inputs
        public Fraction(int numerator = 0, int denominator = 1)
        {
            if (denominator == 0)
                throw new ArgumentException("Denominator cannot be zero.");

            Numerator = numerator;
            Denominator = denominator;
        }

        // Constructor for string inputs
        public Fraction(string numerator, string denominator)
        {
            if (int.TryParse(numerator, out int num) && int.TryParse(denominator, out int denom))
            {
                if (denom == 0)
                    throw new ArgumentException("Denominator cannot be zero.");

                Numerator = num;
                Denominator = denom;
            }
            else
            {
                throw new ArgumentException("Invalid input. Please enter numeric values.");
            }
        }

        // Addition operator overload
        public static Fraction operator +(Fraction a, Fraction b)
            => new Fraction(a.Numerator * b.Denominator + b.Numerator * a.Denominator,
                           a.Denominator * b.Denominator).Simplify();

        // Subtraction operator overload
        public static Fraction operator -(Fraction a, Fraction b)
            => new Fraction(a.Numerator * b.Denominator - b.Numerator * a.Denominator,
                           a.Denominator * b.Denominator).Simplify();

        // Multiplication operator overload
        public static Fraction operator *(Fraction a, Fraction b)
            => new Fraction(a.Numerator * b.Numerator, a.Denominator * b.Denominator).Simplify();

        // Division operator overload
        public static Fraction operator /(Fraction a, Fraction b)
        {
            if (b.Numerator == 0)
                throw new DivideByZeroException("Cannot divide by zero.");

            return new Fraction(a.Numerator * b.Denominator, a.Denominator * b.Numerator).Simplify();
        }

        // Simplify the fraction
        public Fraction Simplify()
        {
            int gcd = GCD(Numerator, Denominator);
            return new Fraction(Numerator / gcd, Denominator / gcd);
        }

        // Calculate the greatest common divisor
        private int GCD(int a, int b)
        {
            while (b != 0)
            {
                int temp = b;
                b = a % b;
                a = temp;
            }
            return a;
        }
        public override string ToString()
        {
            if (Numerator == 0)
                return "0";
            if (Denominator < 0)
                return $"{-Numerator}/{-Denominator}";
            return $"{Numerator}/{Denominator}";
        }
        // Deconstructor
        public void Deconstruct(out string numerator, out string denominator)
            => (numerator, denominator) = ($"{Numerator}", $"{Denominator}");
    }
}