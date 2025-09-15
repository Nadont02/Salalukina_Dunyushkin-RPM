namespace Salalukina_Dunyushkin
{
    class Sphere
    {
        public double r;

        public void PrintInfo()
        {
            Console.WriteLine("=== Информация о шаре ===");

            Console.WriteLine($"Радиус:  {r}" );

            double d = r * 2;
            Console.WriteLine($"Диаметр: {d}");

            double volume = (4.0 / 3.0) * 3.14 * r * r * r;
            Console.WriteLine($"Объем: {volume}");

            double s = 4 * 3.14 * r * r;
            Console.WriteLine($"Площадь поверхности: {s}");

        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Sphere ball = new Sphere();
            Console.Write("Введите радиус: ");
            ball.r = Convert.ToInt32(Console.ReadLine());
            ball.PrintInfo();
        }
    }
}




