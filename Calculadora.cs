namespace Calculadora2
{
    public class Calculadora
    {
        public Calculadora(double primeiroNumero, double segundoNumero)
        {
            PrimeiroNumero = primeiroNumero;
            SegundoNumero = segundoNumero;
        }

        public double PrimeiroNumero { get; }
        public double SegundoNumero { get; }

        public double Somar()
        {
            return PrimeiroNumero + SegundoNumero;
        }

        public double Subtrair()
        {
            return PrimeiroNumero - SegundoNumero;
        }

        public double Multiplicar()
        {
            return PrimeiroNumero * SegundoNumero;
        }

        public double Dividir()
        {
            return PrimeiroNumero / SegundoNumero;
        }
    }
}
