using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace OOP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            bool isOpen = true;
            Table[] tables = { new Table(1, 4), new Table(2, 8), new Table(3, 10) };



            while (isOpen)
            {
                Console.WriteLine($"Здравствуйте, мы рады приветствовать вас " +
                    $"в нашем ресторане. \nНа данный момент у нас свободны следующие столы:");

                for (int i = 0; i < tables.Length; i++)
                {
                    tables[i].ShowInfo();

                }


                Console.Write("На каком из столов вы хотели бы заказать место: ");
                int num = Convert.ToInt32(Console.ReadLine()) - 1;
                Console.Write("Сколько мест вы хотели бы заказать: ");
                int numPlases = Convert.ToInt32(Console.ReadLine());

                bool isDigit = tables[num].ReserveATable(numPlases);

                if (isDigit )
                {
                    Console.WriteLine("Места успешно зарезервированы!");
                }
                else
                {
                    Console.WriteLine("На этом столе недостаточно мест!");
                }




                Console.ReadKey();
                Console.Clear();
            }
        }
    }

    class Table
    {
        public int Number;
        public int MaxPlaces;
        public int FreePlaces;

        public Table(int number, int maxPlaeces)
        {
            Number = number;
            MaxPlaces = maxPlaeces;
            FreePlaces = maxPlaeces;
        }

        public void ShowInfo()
        {
            Console.WriteLine($"Стол № {Number}, на котором свободно мест: {FreePlaces} из {MaxPlaces}");

        }
        public bool ReserveATable(int numPlases)
        {
            if (FreePlaces >= numPlases)
            {
                FreePlaces -= numPlases;
                return true;
            }
            else
            {
                return false;
            }


        }

    }


}
