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
        }

        static void Main(string[] args)
        {
            var fraction1 = new Fraction(1, 2);
            fraction1.PrintFraction();
            var fraction2 = new Fraction(1, 3);
            fraction2.PrintFraction();
        }
    }
}
