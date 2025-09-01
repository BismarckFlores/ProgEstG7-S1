internal class Program
{
    private static void Main(string[] args)
    {
        int x, y, suma;
        Console.WriteLine("\nHola Mundo!");
        Console.WriteLine("Programa elaborado por: Bismarck\n");
        Console.WriteLine("Ingrese el primer numero:");

        x = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("\nIngrese el segundo numero:");
        y = Convert.ToInt32(Console.ReadLine());

        suma = x + y;
        Console.WriteLine("La suma de " + x + " + " + y + " = " + suma);
    }
}