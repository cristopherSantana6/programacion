int numero;
Console.WriteLine("programa para saber si un numero es positivo");
Console.WriteLine("ingrese un numero:");
numero = Convert.ToInt32(Console.ReadLine());
// leer con (Console.ReadLine()) y convertir a entero con Convert.ToInt32()
{
    if (numero == 0)
    {
        Console.WriteLine("el numero es cero");
    }
    else if (numero > 0)
    {
        Console.WriteLine("el numero es positivo");
    }
    else
    {
        Console.WriteLine("el numero es negativo");
    }

}