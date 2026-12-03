using System.Globalization;
using Tyuiu.RakhimzyanovDI.Sprint4.Task6.V2.Lib;

namespace Tyuiu.RakhimzyanovDI.Sprint4.Task6.V2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #4                                                               *");
            Console.WriteLine("* Тема: Класс Array                                                       *");
            Console.WriteLine("* Задание #6                                                              *");
            Console.WriteLine("* Вариант #2                                                              *");
            Console.WriteLine("* Выполнил: Рахимзянов Данис Илдусович | ИИПб-26-1                        *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* УСЛОВИЕ:                                                                *");
            Console.WriteLine("* Дан строковый массив данных [\"Белый\", \"Черный\", \"Зеленый\",        *");
            Console.WriteLine("* \"Синий\", \"Красный\", \"Желтый\", \"Фиолетовый\"], используя класс    *");
            Console.WriteLine("* Array, выведите элементы массива, длина которых больше 5 символов.      *");
            Console.WriteLine("*                                                                         *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
            Console.WriteLine("***************************************************************************");

            var color = new string[] { "Белый", "Черный", "Зеленый", "Синий", "Красный", "Желтый", "Фиолетовый" };

            Console.WriteLine("Исходный массив: ");
            for (int i = 0; i <= color.Length - 1; i++)
            {
                Console.WriteLine(color[i]);
            }

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Результат                                                               *");
            Console.WriteLine("***************************************************************************");


            string[] nums = ds.Calculate(color);

            

            Console.WriteLine("Элементы, длина которых больше 5 символов:");
            foreach (string n in nums)
            {
                Console.WriteLine(n);
            }

            Console.ReadKey();
       
        }
    }
}
