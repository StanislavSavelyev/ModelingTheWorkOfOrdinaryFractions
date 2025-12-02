namespace ModelingTheWorkOfOrdinaryFractions
{
    internal class Program
    {
        public class Fraction
        {
            /// <summary>
            /// Числитель
            /// </summary>
            public int Numerator {  get; set; }
            /// <summary>
            /// Знаменатель
            /// </summary>
            public int Denominator { get; set; }
            public Fraction(int numerator, int denominator)
            {
                Numerator = numerator;
                Denominator = denominator;
            }
            public Fraction(int numerator)
            {
                Numerator = numerator;
                Denominator = 1;
            }
            public void PrintFraction()
            {
                if (Numerator > Denominator)
                {
                    Console.WriteLine(Numerator / Denominator);
                }
                else if (Denominator > Numerator) 
                {
                    while (Numerator % 2 == 0 && Denominator % 2 == 0)
                    {
                        Numerator /= 2;
                        Denominator /= 2;
                    }
                    Console.WriteLine($"{Numerator}/{Denominator}");
                }
            }

            public Fraction Sum(Fraction otherFraction)
            {
                int commonDenominator = Denominator * otherFraction.Denominator;
                int commonNumerator = Numerator * otherFraction.Denominator + otherFraction.Numerator * Denominator;
                return new Fraction(commonNumerator, commonDenominator);
            }

            public Fraction Difference(Fraction otherFraction)
            {
                int commonDenominator = Denominator * otherFraction.Denominator;
                int commonNumerator = Numerator * otherFraction.Denominator - otherFraction.Numerator * Denominator;
                return new Fraction(commonNumerator, commonDenominator);
            }
            public Fraction Multiply(Fraction otherFraction)
            {
                return new Fraction(Numerator * otherFraction.Numerator, Denominator * otherFraction.Denominator);
            }
            public Fraction Divide(Fraction otherFraction)
            {
                return new Fraction(Numerator * otherFraction.Denominator, Denominator * otherFraction.Numerator);
            }

            public Fraction Sum(int number)
            {
                Fraction otherFraction = new Fraction(number, 1);

                Fraction result = Sum(otherFraction);
                return result;
            }
            public Fraction Difference(int number)
            {
                Fraction otherFraction = new Fraction(number, 1);

                Fraction result = Difference(otherFraction);
                return result;
            }
            public Fraction Multiply(int number)
            {
                Fraction otherFraction = new Fraction(number, 1);

                Fraction result = Multiply(otherFraction);
                return result;
            }
            public Fraction Divide(int number)
            {
                Fraction otherFraction = new Fraction(number, 1);

                Fraction result = Divide(otherFraction);
                return result;
            }
        }

        static void Main(string[] args)
        {
            var fraction1 = new Fraction(8, 2);
            fraction1.PrintFraction();
            var fraction2 = new Fraction(4, 8);
            fraction2.PrintFraction();

            var result = fraction1.Sum(fraction2);
            result.PrintFraction();

            result = fraction1.Difference(fraction2);
            result.PrintFraction();

            result = fraction1.Multiply(fraction2);
            result.PrintFraction();

            result = fraction1.Divide(fraction2);
            result.PrintFraction();

            result = fraction1.Sum(1);
            result.PrintFraction(); 

            result = fraction1.Difference(1);
            result.PrintFraction();

            result = fraction1.Multiply(2);
            result.PrintFraction();

            result = fraction1.Divide(2);
            result.PrintFraction();
        }
    }
}
