Console.WriteLine("escribe una letra: ");
string letra = Console.ReadLine();

switch (letra)
{
    case "a":
    case "e":
    case "i":
    case "o":
    case "u":
        Console.WriteLine("Es una Vocal");
        break;
    default:
        Console.WriteLine("No es una Vocal");
        break;
}