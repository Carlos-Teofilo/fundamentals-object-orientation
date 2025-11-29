using System;
using System.Data.Common;

namespace Payments
{
    class Program
    {
        static void Main(string[] args)
        {
            var a = new Fraction(2, 2);
            var b = new Fraction(3, 3);
            var c = a.Multiplied(b);
            Console.WriteLine(c.ToString());
        }
    }

    public class Fraction
    {
        public double Numerador { get; private set; }
        public double Denominador { get; private set; }

        public Fraction(double numerador, double denominador)
        {
            Numerador = numerador;
            Denominador = denominador == 0 ? 1 : denominador;
        }

        public Fraction(int numerador, int denominador)
        {
            Numerador = numerador;
            Denominador = denominador == 0 ? 1 : denominador;
        }

        public Fraction Multiplied(Fraction fraction)
        {
            return new Fraction(
                Numerador * fraction.Numerador,
                Denominador * fraction.Denominador
            );
        }

        public Fraction Divided(Fraction fraction)
        {
            return Multiplied(
                new Fraction(
                    fraction.Denominador,
                    fraction.Numerador
                )
            );
        }

        public override string ToString() => $"{Numerador}/{Denominador}";
    }
}
