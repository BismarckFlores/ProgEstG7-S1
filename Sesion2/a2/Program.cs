public class Program
{
    public static void Main(string[] args)
    {
            Console.WriteLine("Porfavor digite su nota");
            int grade = Convert.ToInt32(Console.ReadLine());

            if (grade <= 100 && grade >= 70)
            {
                Console.WriteLine("Aprobado");
            }
            else if (grade <= 69 && grade >= 50)
            {
                Console.WriteLine("Recuperación");
            }
            else if (grade < 50 && grade >= 0)
            {
                Console.WriteLine("Reprobado");
            }
            else
            {
                Console.WriteLine("Nota inválida");
            }
    }
}