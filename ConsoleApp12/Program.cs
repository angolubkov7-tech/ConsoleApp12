using ConsoleApp12.Classes;
using System;

namespace Medvedev
{
    using ConsoleApp12.Classes.Medvedev;
    using System;

    namespace Medvedev
    {
        class Program
        {
            public static void Main()
            {
                Console.OutputEncoding = System.Text.Encoding.UTF8;

                int n1 = Creator.CreateBuild();
                int n2 = Creator.CreateBuild(15, 5, 60, 2);
                int n3 = Creator.CreateBuild(30, 10, 120, 4);

                Building b3 = Creator.GetBuilding(n3);
                b3.Height = 45.5;
                b3.Floors = 15;
                b3.Apartments = 180;
                b3.Entrances = 3;

                Building b1 = Creator.GetBuilding(n1);
                Building b2 = Creator.GetBuilding(n2);

                b1.Print();
                Console.WriteLine();
                b2.Print();
                Console.WriteLine();
                b3.Print();
                Console.WriteLine();

                Console.WriteLine($"Всего зданий: {Creator.Count}");

                Console.WriteLine($"\nУдаляем здание с номером №{n2}");
                bool remove = Creator.RemoveBuilding(n2);
                Console.WriteLine(remove ? "Удалено" : "Здание не найдено");
            }
        }
    }
}