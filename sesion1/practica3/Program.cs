internal class Program
{
    private static void Main(string[] args)
    {
        int numero;
        Console.Write("ingrese un numero: ");
        numero = Convert.ToInt32(Console.ReadLine());
        if (numero < 0)
        {
            Console.WriteLine("el numero es negativo");
            return;
        }
        if (numero % 2 == 0)
        {
            Console.WriteLine("el numero es par");
        }
        else
        {
            Console.WriteLine("el numero es impar");
        }
      
    }
}