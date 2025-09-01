Console.WriteLine("Digite un numero");
string numero = Console.ReadLine();

if (string.IsNullOrEmpty(numero))
{
    Console.WriteLine("No se ingreso un numero");
    return;
}

int numeroC = Convert.ToInt32(numero);

switch (numeroC)
{
    case int n when n > 70 && n <= 100:
        Console.WriteLine("aprobado");
        break;
    case int n when n > 50 && n <= 70:
        Console.WriteLine("recuperacion");
        break;
    case int n when n <= 50:
        Console.WriteLine("reprobado");
        break;
    default:
        Console.WriteLine("numero no valido");
        break;
}
