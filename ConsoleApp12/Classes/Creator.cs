using Medvedev;
using System;
using System.Collections;

namespace ConsoleApp12.Classes
{
    using System.Collections;

    namespace Medvedev
    {
        class Creator
        {
            private static Hashtable buildings = new Hashtable();

            private Creator() { }

            public static int CreateBuild()
            {
                Building b = new Building();
                buildings[b.Number] = b;
                return b.Number;
            }

            public static int CreateBuild(double height, int floors)
            {
                Building b = new Building(height, floors);
                buildings[b.Number] = b;
                return b.Number;
            }

            public static int CreateBuild(double height, int floors, int apartments, int entrances)
            {
                Building b = new Building(height, floors, apartments, entrances);
                buildings[b.Number] = b;
                return b.Number;
            }

            public static Building GetBuilding(int number)
            {
                return buildings[number] as Building;
            }

            public static bool RemoveBuilding(int number)
            {
                if (!buildings.ContainsKey(number))
                    return false;

                buildings.Remove(number);
                return true;
            }

            public static int Count
            {
                get { return buildings.Count; }
            }
        }
    }
}
