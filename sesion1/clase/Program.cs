internal class Program
{
    private static void Main(string[] args)
    {
        int x, y, suma;
        Console.WriteLine("Hola Mundo");
        Console.WriteLine("programa elaborado por: cristopher");
        Console.Write("digita un numero: ");
        x = Convert.ToInt32(Console.ReadLine());
        Console.Write("digita otro numero: ");
        y = Convert.ToInt32(Console.ReadLine());
        suma = x + y;
        Console.WriteLine("La suma es: " + suma);
    }
}