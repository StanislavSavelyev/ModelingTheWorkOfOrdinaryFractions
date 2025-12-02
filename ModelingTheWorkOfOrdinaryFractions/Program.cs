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
        }

        static void Main(string[] args)
        {
        }
    }
}
