Console.WriteLine("Ingresa un año: ");
string año = Console.ReadLine();
int añoN = Convert.ToInt32(año);

if (añoN % 4 == 0 && (añoN % 100 != 0 || añoN % 400 == 0))
{
    Console.WriteLine("El año " + añoN + " es bisiesto.");
}
else
{
    Console.WriteLine("El año " + añoN + " no es bisiesto.");
}