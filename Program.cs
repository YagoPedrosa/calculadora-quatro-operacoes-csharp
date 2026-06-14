using System.Globalization;

namespace Calculadora2
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Calculadora de quatro operacoes");
            Console.WriteLine();

            double primeiroNumero = LerNumero("Digite o primeiro numero: ");
            double segundoNumero = LerNumero("Digite o segundo numero: ");

            Calculadora calculadora = new(primeiroNumero, segundoNumero);

            Console.WriteLine();
            Console.WriteLine($"Soma: {calculadora.Somar():F2}");
            Console.WriteLine($"Subtracao: {calculadora.Subtrair():F2}");
            Console.WriteLine($"Multiplicacao: {calculadora.Multiplicar():F2}");

            if (segundoNumero == 0)
            {
                Console.WriteLine("Divisao: nao e possivel dividir por zero.");
            }
            else
            {
                Console.WriteLine($"Divisao: {calculadora.Dividir():F2}");
            }
        }

        static double LerNumero(string mensagem)
        {
            while (true)
            {
                Console.Write(mensagem);
                string? entrada = Console.ReadLine();

                bool numeroValido = double.TryParse(
                    entrada?.Replace(',', '.'),
                    NumberStyles.Number,
                    CultureInfo.InvariantCulture,
                    out double numero
                );

                if (numeroValido)
                {
                    return numero;
                }

                Console.WriteLine("Informe um numero valido.");
            }
        }
    }
}
