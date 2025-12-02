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
            public void PrintFraction()
            {
                Console.WriteLine($"{Numerator}/{Denominator}");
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
        }

        static void Main(string[] args)
        {
            var fraction1 = new Fraction(1, 2);
            fraction1.PrintFraction();
            var fraction2 = new Fraction(1, 3);
            fraction2.PrintFraction();

            var result = fraction1.Sum(fraction2);
            result.PrintFraction();

            result = fraction1.Difference(fraction2);
            result.PrintFraction();

            result = fraction1.Multiply(fraction2);
            result.PrintFraction();

            result = fraction1.Divide(fraction2);
            result.PrintFraction();
        }
    }
}
