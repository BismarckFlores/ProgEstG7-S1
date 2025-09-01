public class Program
{
    public static void Main(string[] args)
    {
        int num, sumaPar, sumaImpar;

        for (num = 1, sumaImpar = 0, sumaPar = 0; num <= 100; num++)
        {
            if (num % 2 == 0) { sumaPar += num; } else { sumaImpar += num; }
        }

        Console.WriteLine($"La suma de los numeros pares es: {sumaPar}");
        Console.WriteLine($"La suma de los numeros impares es: {sumaImpar}");
    }
}