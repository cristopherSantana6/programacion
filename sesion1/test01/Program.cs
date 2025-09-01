int[] numeros = { 23, 24, 25, 26, 27, 28 };
Console.WriteLine(numeros[0]);

List<int> numerosL = new List<int> { 23, 24, 25, 26, 27, 28 };
Console.WriteLine(string.Join(",", numerosL));

Dictionary<int, string> jugadores = new Dictionary<int, string>();
jugadores.Add(10, "messi");
jugadores.Add(7, "Cristiano");
Console.WriteLine(jugadores[10]);
Console.WriteLine(jugadores[7]);

const float pi = 3.14159f;
Console.WriteLine(pi);

Console.WriteLine(4 == 4);

bool autorizado = false;
if (autorizado)
{
    Console.WriteLine("puede ingresar");
}
else
{
    Console.WriteLine("no puede ingresar");
}

int sumar(int primero, int segundo)
{
    return primero + segundo;
}

int resultado = sumar(3, 4);
Console.WriteLine(resultado);

string[] animales = { "perro", "gato", "tigre" };

foreach (string animal in animales)
{
    Console.WriteLine(animal);
}

void multiplicar(int primero, int segundo)
{
    Console.WriteLine(primero * segundo);
}

int[] numerosM = { 23, 45, 16, 37, 3, 99, 22 };

foreach (int numero in numerosM)
{
    multiplicar(numero, 2);
}

int entero = 1;
int emergencia = 9;

while (entero <= emergencia)
{
    Console.WriteLine(entero);
    entero++;
}