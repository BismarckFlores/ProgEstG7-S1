int num;

Console.WriteLine("Ingrese un numero y se vera si es mayor, menor o igual a 0");
num = Convert.ToInt32(Console.ReadLine());
if (num > 0)
{
    Console.WriteLine("El numero es mayor a 0");
}
else if (num < 0)
{
    Console.WriteLine("El numero es menor a 0");
}
else
{
    Console.WriteLine("El numero es igual a 0");
}