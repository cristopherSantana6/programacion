Console.WriteLine("Escriba su edad: ");
string edad = Console.ReadLine();
int edadN = Convert.ToInt32(edad);

switch (edadN)
{
    case int n when n > 0 && n <= 12:
        Console.WriteLine("eres un niño");
        break;
    case int n when n > 12 && n <= 17:
        Console.WriteLine("eres un adolescente");
        break;
    case int n when n > 17 && n < 59:
        Console.WriteLine("eres un adulto");
        break;
    case int n when n >= 60 && n <= 120:
        Console.WriteLine("eres un adulto mayor");
        break;
    default:
        Console.WriteLine("edad no valida");
        break;
}