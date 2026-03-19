namespace AppCalculations
{
  class Program
  {
    static void Main(string[] args)
    {
      Console.WriteLine("=== Calculadora de Descontos ===");

      while (true)
      {
        Console.Write("Digite o valor para calcular (ou 'sair'): ");
        var input = Console.ReadLine();

        if (input?.ToLower() == "sair") break;

        if (double.TryParse(input, out double valor))
        {
          var calculo = new DiscountCalculator();
          var resultado = calculo.Calculate(valor);

          Console.WriteLine($"O valor digitado foi: {valor}");
          Console.WriteLine($"Valor final: {resultado}");
        }
        else
        {
          Console.WriteLine("Por favor, digite um número válido.");
        }
      }
    }
  }
}