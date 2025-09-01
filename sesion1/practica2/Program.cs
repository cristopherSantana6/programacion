internal class Program
{
    private static void Main(String[] args)
    {
        int edad, Fedad;
        Console.Write("ingrese su edad: ");
        edad = Convert.ToInt32(Console.ReadLine());
        Fedad = edad + 10;
        Console.WriteLine("En 10 años tendra: " + Fedad);
    }
}