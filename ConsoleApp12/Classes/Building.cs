using Medvedev;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp12.Classes
{
    class Building
    {
        private int number; //уникальный номер
        private double height; //высота 
        private int floors; //этажность
        private int apartments; //количество кваритир
        private int entrances; //количество подьездов

        private static int lastNumber = 0;

        private static int GetNextNumber()
        {
            lastNumber++;
            return lastNumber;
        }

        internal Building()
        {
            number = GetNextNumber();
        }

        internal Building(double height, int floors) : this()
        {
            Height = height;
            Floors = floors;
        }

        internal Building(double height, int floors, int apartments, int entrances) : this()
        {
            Height = height;
            Floors = floors;
            Apartments = apartments;
            Entrances = entrances;
        }

        public int Number 
        {
            get { return number; }
        }

        public double Height
        {
            get { return height; }
            set { if (value > 0) height = value; }
        }

        public int Floors
        {
            get { return floors; }
            set { if (value > 0) floors = value; }
        }

        public int Apartments
        {
            get { return apartments; }
            set { if (value > 0) apartments = value; }
        }

        public int Entrances
        {
            get { return entrances; }
            set { if (value > 0) entrances = value; }
        }

        public double FloorHeight()
        {
            if(floors == 0) return 0;
            return height / floors;
        }

        public double ApartmentsPerEntrance()
        {
            if (entrances == 0) return 0;
            return (double)apartments / entrances;
        }

        public double ApartmentsPerFloor()
        {
            if (floors == 0) return 0;
            return (double)apartments / floors;
        }
        

        //Печать
        public void Print()
        {
            Console.WriteLine($"Номер здания: {number}");
            Console.WriteLine($"Высота: {height}");
            Console.WriteLine($"Этажность: {floors}");
            Console.WriteLine($"Квартир: {apartments}");
            Console.WriteLine($"Подьездов: {entrances}");
            Console.WriteLine($"Высота этажа: {FloorHeight():F3}");
            Console.WriteLine($"Количество квартир на одном этаже: {ApartmentsPerFloor():F1}");
            Console.WriteLine($"Количество кварир в подьезде: {ApartmentsPerEntrance():F1}");
        }
    }
}