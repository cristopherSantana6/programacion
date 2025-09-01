int calificacion;
Console.WriteLine("ingrese su calificacion");
calificacion = Convert.ToInt32(Console.ReadLine());

if (calificacion >= 70 && calificacion <= 100)
{
    Console.WriteLine("Aprobado");
}
else if (calificacion >= 50 && calificacion <= 69)
{
    Console.WriteLine("recuperacion");
}
else if (calificacion < 50)
{
    Console.WriteLine("Reprobado");
}
