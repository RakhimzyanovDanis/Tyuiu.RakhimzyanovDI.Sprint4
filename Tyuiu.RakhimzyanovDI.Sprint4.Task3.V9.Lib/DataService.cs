using System.Reflection.Metadata.Ecma335;
using System.Security.Cryptography.X509Certificates;
using tyuiu.cources.programming.interfaces.Sprint4;

namespace Tyuiu.RakhimzyanovDI.Sprint4.Task3.V9.Lib
{
    public class DataService : ISprint4Task3V9
    {
        public int Calculate(int[,] array)
        {
            int rows = array.GetUpperBound(0) + 1; 
            int columns = array.Length / rows; 
            int sum = 0;
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < columns; j++)
                {
                    if (j == 1)
                    {
                        sum += array[i, j];
                    }
                }
            }

            return sum;
        }
    }
}
