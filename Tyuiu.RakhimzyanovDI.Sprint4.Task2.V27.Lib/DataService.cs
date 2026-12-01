using tyuiu.cources.programming.interfaces.Sprint4;

namespace Tyuiu.RakhimzyanovDI.Sprint4.Task2.V27.Lib
{
    public class DataService : ISprint4Task2V27
    {
        public int Calculate(int[] arry)
        {
            int sumArry = 0;

            for (int i = 0; i < arry.Length; i++)
            {
                if (arry[i] % 2 == 0)
                    sumArry += arry[i];
            }
            return sumArry;
        }
    }
}
