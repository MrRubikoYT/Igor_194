using System;

namespace Igor_193
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Random random = new Random();
            int[,] вагоны = new int[18, 36];

            for (int i = 0; i < 18; i++)
            {
                for (int j = 0; j < 36; j++)
                {
                    вагоны[i, j] = random.Next(0, 2);
                    Console.Write(вагоны[i, j]);
                }
                Console.WriteLine();
            }
            Console.WriteLine("Выберите номер вагона от 1 до 36 в который хотите купить билет");
            int НомерВагона = Convert.ToInt32(Console.ReadLine());
            int
            for (int i = 0; i < 18; i++)
            {
                if (вагоны[i , НомерВагона] == 0)
                {

                }
            }
            Console.ReadKey();
        }
        
    }
}
