int o, sumapar = 0, sumaimpar = 0; // variables para almacenar las sumas

for (int i = 1; i <= 200; i++)// bucle para iterar desde 1 hasta 199
{
    if (i % 2 == 0) // si el número es par
    {
        sumapar = sumapar + i; // sumar a la suma de pares en bucle
    }
    else
    {
        sumaimpar = sumaimpar + i; // sumar a la suma de impares en bucle
    }
}

Console.WriteLine("Suma de pares: " + sumapar);// imprimir
Console.WriteLine("Suma de impares: " + sumaimpar);
