internal class Program
{
    private static void Main(string[] args)
    {
        int x, y, suma;
        Console.Write("Ingrese el primer numero: ");
        x = Convert.ToInt32(Console.ReadLine());
        Console.Write("Ingrese el segundo numero: ");
        y = Convert.ToInt32(Console.ReadLine());
        suma = x + y;
        Console.WriteLine("la suma es: " + suma);
    }
}