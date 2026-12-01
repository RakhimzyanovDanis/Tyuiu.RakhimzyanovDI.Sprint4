using Tyuiu.RakhimzyanovDI.Sprint4.Task3.V9.Lib;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Tyuiu.RakhimzyanovDI.Sprint4.Task3.V9
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[,] mtrx = new int[5,5] { { 9, 6, 4, 5, 3 },
                                          { 7, 4, 7, 5, 3 },
                                          { 8, 5, 9, 9, 3 },
                                          { 7, 8, 7, 9, 3 },
                                          { 3, 7, 3, 7, 7 } };

            int rows = mtrx.GetUpperBound(0) + 1;
            int columns = mtrx.Length / rows;

            DataService ds = new DataService();

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #4                                                               *");
            Console.WriteLine("* Тема: Двумерные массивы. (статический ввод)                             *");
            Console.WriteLine("* Задание #3                                                              *");
            Console.WriteLine("* Вариант #9                                                              *");
            Console.WriteLine("* Выполнил: Рахимзянов Данис Илдусович | ИИПб-26-1                        *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* УСЛОВИЕ:                                                                *");
            Console.WriteLine("* Дан двумерный целочисленный массив 5 на 5 элементов, заполненный        *");
            Console.WriteLine("* статическими значениями в диапазоне от 3 до 9. Найдите сумму элементов  *");
            Console.WriteLine("* во втором столбце массива.                                              *");
            Console.WriteLine("*                                                                         *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("Массив: ");
            for (int i = 0; i < rows; i++)
            {
                for(int j = 0; j < columns; j++)
                {
                    Console.Write($"{mtrx[i, j]} \t");
                }

                Console.WriteLine();
            }
            Console.WriteLine();
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
            Console.WriteLine("***************************************************************************");
            int res = ds.Calculate(mtrx);

            Console.WriteLine("Сумма элементов второго столбца = " + res);
            Console.ReadKey();
        }
    }
}
