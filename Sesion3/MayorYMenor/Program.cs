public class Program
{
    public static void Main(string[] args)
    {
        List<int> numbers = new List<int>();
        int max, min;
        int tempMax = 0;
        int tempMin = 0;
        int num = 0;

        while (num != -99)
        {
            Console.WriteLine("Digite cualquier numero (para terminar, ingrese -99):");
            num = Convert.ToInt32(Console.ReadLine());
            numbers.Add(num);
        }
        numbers.Remove(-99);
        foreach (int i in numbers)
        {
            tempMax = i > tempMax ? i : tempMax;
            tempMin = i < tempMin ? i : tempMin;
        }
        max = tempMax;
        min = tempMin;
        Console.WriteLine($"El numero maximo es: {max}");
        Console.WriteLine($"El numero minimo es: {min}");
    }
}